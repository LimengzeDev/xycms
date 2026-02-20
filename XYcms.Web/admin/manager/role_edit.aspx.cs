using System;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using XYcms.Common;

namespace XYcms.Web.admin.manager
{
    public partial class role_edit : Web.UI.ManagePage
    {
        private string action = XYEnums.ActionEnum.Add.ToString(); //操作类型
        private int id = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            string _action = XYRequest.GetQueryString("action");
            this.id = XYRequest.GetQueryInt("id");

            if (!string.IsNullOrEmpty(_action) && _action == XYEnums.ActionEnum.Edit.ToString())
            {
                this.action = XYEnums.ActionEnum.Edit.ToString();//修改类型
                if (this.id == 0)
                {
                    JscriptMsg("传输参数不正确！", "back");
                    return;
                }
                if (!new BLL.manager_role().Exists(this.id))
                {
                    JscriptMsg("角色不存在或已被删除！", "back");
                    return;
                }
            }
            if (!Page.IsPostBack)
            {
                ChkAdminLevel("manager_role", XYEnums.ActionEnum.View.ToString()); //检查权限
                RoleTypeBind(); //绑定角色类型
                //NavBind(); //绑定导航

                //取当前登录的管理员
                this.hid_SiteIds.Value = _UserSiteIds;

                if (action == XYEnums.ActionEnum.Edit.ToString()) //修改
                {
                    ShowInfo(this.id);
                }
            }
        }

        #region 角色类型=================================
        private void RoleTypeBind()
        {
            Model.manager model = GetAdminInfo();
            ddlRoleType.Items.Clear();
            BLL.zd_value bll = new BLL.zd_value();
            this.ddlRoleType.DataSource = bll.GetList($" zd_code >={model.role_type} and type_id=(select id from xy_zd_type where call_index='RoleType')");
            this.ddlRoleType.DataTextField = "zd_name";
            this.ddlRoleType.DataValueField = "zd_code";
            this.ddlRoleType.DataBind();

            ddlRoleType.Items.Insert(0,new ListItem("请选择类型...", ""));
        }
        #endregion

        #region 导航菜单=================================
        //private void NavBind()
        //{
        //    BLL.navigation bll = new BLL.navigation();
        //    DataTable dt = bll.GetList(0, XYEnums.NavigationEnum.System.ToString());
        //    this.rptList.DataSource = dt;
        //    this.rptList.DataBind();
        //}
        #endregion

        #region 赋值操作=================================
        private void ShowInfo(int _id)
        {
            BLL.manager_role bll = new BLL.manager_role();
            Model.manager_role model = bll.GetModel(_id);
            txtRoleName.Text = model.role_name;
            txtCallIndex.Text = model.call_index;
            ddlRoleType.SelectedValue = model.role_type.ToString();
            this.hid_RoleId.Value = model.id.ToString();
            //管理权限
            //if (model.manager_role_values != null)
            //{
            //    for (int i = 0; i < rptList.Items.Count; i++)
            //    {
            //        string navName = ((HiddenField)rptList.Items[i].FindControl("hidName")).Value;
            //        CheckBoxList cblActionType = (CheckBoxList)rptList.Items[i].FindControl("cblActionType");
            //        for (int n = 0; n < cblActionType.Items.Count; n++)
            //        {
            //            Model.manager_role_value modelt = model.manager_role_values.Find(p => p.nav_name == navName && p.action_type == cblActionType.Items[n].Value);
            //            if (modelt != null)
            //            {
            //                cblActionType.Items[n].Selected = true;
            //            }
            //        }
            //    }
            //}
        }
        #endregion

        #region 增加操作=================================
        private bool DoAdd()
        {
            bool result = false;
            Model.manager_role model = new Model.manager_role();
            BLL.manager_role bll = new BLL.manager_role();

            model.role_name = txtRoleName.Text.Trim();
            model.call_index = txtCallIndex.Text.Trim();
            model.role_type = int.Parse(ddlRoleType.SelectedValue);

            if (bll.Exists(model.call_index))
            {
                JscriptMsg("别名重复，请重新输入！", "");
                return false;
            }

            //管理权限
            List<Model.manager_role_value> ls = new List<Model.manager_role_value>();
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

                    ls.Add(new Model.manager_role_value { nav_name = navName, action_type = navActionType, channel_id = navChannel_id, site_id = navSite_id, site_path = navSite_path });
                }
            }

            model.manager_role_values = ls;

            ////管理权限
            //List<Model.manager_role_value> ls = new List<Model.manager_role_value>();
            //for (int i = 0; i < rptList.Items.Count; i++)
            //{
            //    string navName = ((HiddenField)rptList.Items[i].FindControl("hidName")).Value;
            //    CheckBoxList cblActionType = (CheckBoxList)rptList.Items[i].FindControl("cblActionType");
            //    for (int n = 0; n < cblActionType.Items.Count; n++)
            //    {
            //        if (cblActionType.Items[n].Selected == true)
            //        {
            //            ls.Add(new Model.manager_role_value { nav_name = navName, action_type = cblActionType.Items[n].Value });
            //        }
            //    }
            //}
            //model.manager_role_values = ls;

            if (bll.Add(model) > 0)
            {
                AddAdminLog(XYEnums.ActionEnum.Add.ToString(), "添加管理角色:" + model.role_name); //记录日志
                result = true;
            }
            return result;
        }
        #endregion

        #region 修改操作=================================
        private bool DoEdit(int _id)
        {
            bool result = false;
            BLL.manager_role bll = new BLL.manager_role();
            Model.manager_role model = bll.GetModel(_id);

            string old_call_index = model.call_index;
            model.role_name = txtRoleName.Text.Trim();
            model.call_index = txtCallIndex.Text.Trim();
            model.role_type = int.Parse(ddlRoleType.SelectedValue);

            if (bll.Exists(model.call_index, old_call_index))
            {
                JscriptMsg("别名重复，请重新输入！", "");
                return false;
            }

            //管理权限
            List<Model.manager_role_value> ls = new List<Model.manager_role_value>();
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

                    ls.Add(new Model.manager_role_value { nav_name = navName, action_type = navActionType, channel_id = navChannel_id, site_id = navSite_id, site_path = navSite_path });
                }
            }

            model.manager_role_values = ls;


            ////管理权限
            //List<Model.manager_role_value> ls = new List<Model.manager_role_value>();
            //for (int i = 0; i < rptList.Items.Count; i++)
            //{
            //    string navName = ((HiddenField)rptList.Items[i].FindControl("hidName")).Value;
            //    CheckBoxList cblActionType = (CheckBoxList)rptList.Items[i].FindControl("cblActionType");
            //    for (int n = 0; n < cblActionType.Items.Count; n++)
            //    {
            //        if (cblActionType.Items[n].Selected == true)
            //        {
            //            ls.Add(new Model.manager_role_value { role_id = _id, nav_name = navName, action_type = cblActionType.Items[n].Value });
            //        }
            //    }
            //}
            //model.manager_role_values = ls;

            if (bll.Update(model))
            {
                AddAdminLog(XYEnums.ActionEnum.Edit.ToString(), "修改管理角色:" + model.role_name); //记录日志
                result = true;
            }
            return result;
        }
        #endregion

        //美化列表
        //protected void rptList_ItemDataBound(object sender, RepeaterItemEventArgs e)
        //{
        //    if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        //    {
        //        //美化导航树结构
        //        Literal LitFirst = (Literal)e.Item.FindControl("LitFirst");
        //        HiddenField hidLayer = (HiddenField)e.Item.FindControl("hidLayer");
        //        string LitStyle = "<span style=\"display:inline-block;width:{0}px;\"></span>{1}{2}";
        //        string LitImg1 = "<span class=\"folder-open\"></span>";
        //        string LitImg2 = "<span class=\"folder-line\"></span>";

        //        int classLayer = Convert.ToInt32(hidLayer.Value);
        //        if (classLayer == 1)
        //        {
        //            LitFirst.Text = LitImg1;
        //        }
        //        else
        //        {
        //            LitFirst.Text = string.Format(LitStyle, (classLayer - 2) * 24, LitImg2, LitImg1);
        //        }
        //        //绑定导航权限资源
        //        string[] actionTypeArr = ((HiddenField)e.Item.FindControl("hidActionType")).Value.Split(',');
        //        CheckBoxList cblActionType = (CheckBoxList)e.Item.FindControl("cblActionType");
        //        cblActionType.Items.Clear();
        //        for (int i = 0; i < actionTypeArr.Length; i++)
        //        {
        //            if (Utils.ActionType().ContainsKey(actionTypeArr[i]))
        //            {
        //                cblActionType.Items.Add(new ListItem(" " + Utils.ActionType()[actionTypeArr[i]] + " ", actionTypeArr[i]));
        //            }
        //        }
        //    }
        //}

        //保存
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (action == XYEnums.ActionEnum.Edit.ToString()) //修改
            {
                ChkAdminLevel("manager_role", XYEnums.ActionEnum.Edit.ToString()); //检查权限
                if (!DoEdit(this.id))
                {
                    JscriptMsg("保存过程中发生错误！", "");
                    return;
                }
                JscriptMsg("修改管理角色成功！", "role_list.aspx");
            }
            else //添加
            {
                ChkAdminLevel("manager_role", XYEnums.ActionEnum.Add.ToString()); //检查权限
                if (!DoAdd())
                {
                    JscriptMsg("保存过程中发生错误！", "");
                    return;
                }
                JscriptMsg("添加管理角色成功！", "role_list.aspx");
            }
        }

    }
}