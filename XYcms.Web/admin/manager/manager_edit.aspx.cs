using System;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using XYcms.Common;

namespace XYcms.Web.admin.manager
{
    public partial class manager_edit : Web.UI.ManagePage
    {
        string defaultpassword = "0|0|0|0"; //默认显示密码
        private string action = XYEnums.ActionEnum.Add.ToString(); //操作类型
        private int id = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            string _action = XYRequest.GetQueryString("action");
            if (!string.IsNullOrEmpty(_action) && _action == XYEnums.ActionEnum.Edit.ToString())
            {
                this.action = XYEnums.ActionEnum.Edit.ToString();//修改类型
                if (!int.TryParse(Request.QueryString["id"] as string, out this.id))
                {
                    JscriptMsg("传输参数不正确！", "back");
                    return;
                }
                if (!new BLL.manager().Exists(this.id))
                {
                    JscriptMsg("记录不存在或已被删除！", "back");
                    return;
                }
            }

            if (!Page.IsPostBack)
            {
                ChkAdminLevel("manager_list", XYEnums.ActionEnum.View.ToString()); //检查权限
                //SitesBind();

                Model.manager model = GetAdminInfo(); //取得管理员信息
                RoleBind(ddlRoleId, model.role_type);
                if (action == XYEnums.ActionEnum.Edit.ToString()) //修改
                {
                    ShowInfo(this.id);
                }
                else
                {
                    //取当前登录的管理员
                    this.hid_SiteIds.Value = _UserSiteIds;
                }
            }
        }
        #region 绑定站点=================================
        //private void SitesBind()
        //{
        //    BLL.sites bll = new BLL.sites();
        //    DataTable dt = bll.GetList(0, "", "sort_id asc,id desc").Tables[0];

        //    this.ddlSites.Items.Clear();
        //    this.ddlSites.Items.Add(new ListItem("全部站点", "0"));
        //    foreach (DataRow dr in dt.Rows)
        //    {
        //        string Id = dr["id"].ToString();
        //        int site_layer = int.Parse(dr["site_layer"].ToString());
        //        string Title = dr["title"].ToString().Trim();

        //        if (site_layer == 1)
        //        {
        //            this.ddlSites.Items.Add(new ListItem(Title, Id));
        //        }
        //        else
        //        {
        //            Title = "├ " + Title;
        //            Title = Utils.StringOfChar(site_layer - 1, "　") + Title;
        //            this.ddlSites.Items.Add(new ListItem(Title, Id));
        //        }
        //    }
        //}
        #endregion

        #region 角色=================================
        private void RoleBind(DropDownList ddl, int role_type)
        {
            BLL.manager_role bll = new BLL.manager_role();
            DataTable dt = bll.GetList("").Tables[0];

            ddl.Items.Clear();
            ddl.Items.Add(new ListItem("请选择角色...", ""));
            foreach (DataRow dr in dt.Rows)
            {
                if (Convert.ToInt32(dr["role_type"]) >= role_type)
                {
                    ddl.Items.Add(new ListItem(dr["role_name"].ToString()+$"({dr["role_type_name"].ToString()})", dr["id"].ToString()));
                }
            }
        }
        #endregion

        #region 赋值操作=================================
        private void ShowInfo(int _id)
        {
            BLL.manager bll = new BLL.manager();
            Model.manager model = bll.GetModel(_id);
            ddlRoleId.SelectedValue = model.role_id.ToString();
            if (model.is_lock == 0)
            {
                cbIsLock.Checked = true;
            }
            else
            {
                cbIsLock.Checked = false;
            }
            txtUserName.Text = model.user_name;
            txtUserName.ReadOnly = true;
            txtUserName.Attributes.Remove("ajaxurl");
            if (!string.IsNullOrEmpty(model.password))
            {
                txtPassword.Attributes["value"] = txtPassword1.Attributes["value"] = defaultpassword;
            }
            txtRealName.Text = model.real_name;
            txtTelephone.Text = model.telephone;
            txtEmail.Text = model.email;
            this.hid_SiteIds.Value = model.site_ids;
            //this.ddlSites.SelectedValue = model.site_id.ToString();
            this.hid_UserId.Value = model.id.ToString();
            this.hid_RoleId.Value = model.role_id.ToString();
        }
        #endregion

        #region 增加操作=================================
        private bool DoAdd()
        {
            Model.manager model = new Model.manager();
            BLL.manager bll = new BLL.manager();
            model.role_id = int.Parse(ddlRoleId.SelectedValue);
            model.role_type = new BLL.manager_role().GetModel(model.role_id).role_type;
            if (cbIsLock.Checked == true)
            {
                model.is_lock = 0;
            }
            else
            {
                model.is_lock = 1;
            }
            //检测用户名是否重复
            if (bll.Exists(txtUserName.Text.Trim()))
            {
                return false;
            }
            model.user_name = txtUserName.Text.Trim();
            //获得6位的salt加密字符串
            model.salt = Utils.GetCheckCode(6);
            //以随机生成的6位字符串做为密钥加密
            model.password = DESEncrypt.Encrypt(txtPassword.Text.Trim(), model.salt);
            model.real_name = txtRealName.Text.Trim();
            model.telephone = txtTelephone.Text.Trim();
            model.email = txtEmail.Text.Trim();
            model.add_time = DateTime.Now;

            //超管的site_ids=0
            if (model.role_type == 1)
                model.site_ids = "0";
            else
                model.site_ids = this.hid_SiteIds.Value.TrimEnd(','); //Utils.StrToInt(this.ddlSites.SelectedValue, 0);

            //管理权限
            List<Model.manager_user_value> ls = new List<Model.manager_user_value>();
            string hidModuleStr = this.hid_ModuleStr.Value;
            if (!string.IsNullOrWhiteSpace(hidModuleStr))
            {
                hidModuleStr = hidModuleStr.TrimEnd('$');

                string[] ModuleStrs = hidModuleStr.Split('$');
                foreach (string ms in ModuleStrs)
                {
                    string[] navInfo = ms.Split('&');
                    string navName = navInfo[0];
                    string navActionType = navInfo[1];
                    int navChannel_id = int.Parse(navInfo[2]);
                    int navSite_id = int.Parse(navInfo[3]);
                    string navSite_path = navInfo[4];

                    ls.Add(new Model.manager_user_value { nav_name = navName, action_type = navActionType, channel_id = navChannel_id, site_id = navSite_id, site_path = navSite_path });
                }
            }
            model.manager_user_values = ls;
            int user_id = bll.Add(model);
            if (user_id > 0)
            {
                //超级管理员不更新SiteIds
                if (model.role_type != 1)
                {
                    bll.UpdateSiteIds(user_id);
                }
                AddAdminLog(XYEnums.ActionEnum.Add.ToString(), "添加管理员:" + model.user_name); //记录日志
                return true;
            }
            return false;
        }
        #endregion

        #region 修改操作=================================
        private bool DoEdit(int _id)
        {
            bool result = false;
            BLL.manager bll = new BLL.manager();
            Model.manager model = bll.GetModel(_id);

            model.role_id = int.Parse(ddlRoleId.SelectedValue);
            model.role_type = new BLL.manager_role().GetModel(model.role_id).role_type;
            if (cbIsLock.Checked == true)
            {
                model.is_lock = 0;
            }
            else
            {
                model.is_lock = 1;
            }
            //判断密码是否更改
            if (txtPassword.Text.Trim() != defaultpassword)
            {
                //获取用户已生成的salt作为密钥加密
                model.password = DESEncrypt.Encrypt(txtPassword.Text.Trim(), model.salt);
            }
            model.real_name = txtRealName.Text.Trim();
            model.telephone = txtTelephone.Text.Trim();
            model.email = txtEmail.Text.Trim();

            //超管的site_ids=0
            if (model.role_type == 1)
                model.site_ids = "0";
            else
                model.site_ids = this.hid_SiteIds.Value.TrimEnd(',');// Utils.StrToInt(this.ddlSites.SelectedValue, 0);

            //管理权限
            List<Model.manager_user_value> ls = new List<Model.manager_user_value>();
            string hidModuleStr = this.hid_ModuleStr.Value;
            if (!string.IsNullOrWhiteSpace(hidModuleStr))
                hidModuleStr = hidModuleStr.TrimEnd('$');

            string[] ModuleStrs = hidModuleStr.Split('$');
            foreach (string ms in ModuleStrs)
            {
                if (!string.IsNullOrWhiteSpace(ms))
                {
                    string[] navInfo = ms.Split('&');
                    string navName = navInfo[0];
                    string navActionType = navInfo[1];
                    int navChannel_id = int.Parse(navInfo[2]);
                    int navSite_id = int.Parse(navInfo[3]);
                    string navSite_path = navInfo[4];

                    ls.Add(new Model.manager_user_value { nav_name = navName, action_type = navActionType, channel_id = navChannel_id, site_id = navSite_id, site_path = navSite_path });
                }
            }

            model.manager_user_values = ls;

            if (bll.Update(model))
            {
                //非超管时，更新site_ids
                if (model.role_type > 1)
                    bll.UpdateSiteIds(_id);
                AddAdminLog(XYEnums.ActionEnum.Edit.ToString(), "修改管理员:" + model.user_name); //记录日志
                result = true;
            }

            return result;
        }
        #endregion

        //保存
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (action == XYEnums.ActionEnum.Edit.ToString()) //修改
            {
                ChkAdminLevel("manager_list", XYEnums.ActionEnum.Edit.ToString()); //检查权限
                if (!DoEdit(this.id))
                {
                    JscriptMsg("保存过程中发生错误！", "");
                    return;
                }
                JscriptMsg("修改管理员信息成功！", "manager_list.aspx");
            }
            else //添加
            {
                ChkAdminLevel("manager_list", XYEnums.ActionEnum.Add.ToString()); //检查权限
                if (!DoAdd())
                {
                    JscriptMsg("保存过程中发生错误！", "");
                    return;
                }
                JscriptMsg("添加管理员信息成功！", "manager_list.aspx");
            }
        }
    }
}