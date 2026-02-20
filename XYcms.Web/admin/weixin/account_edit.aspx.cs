using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using XYcms.Common;

namespace XYcms.Web.admin.weixin
{
    public partial class account_edit : Web.UI.ManagePage
    {
        private string action = XYEnums.ActionEnum.Add.ToString(); //操作类型
        private int id = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            string _action = XYRequest.GetQueryString("action");

            if (!string.IsNullOrEmpty(_action) && _action == XYEnums.ActionEnum.Edit.ToString())
            {
                this.action = XYEnums.ActionEnum.Edit.ToString();//修改类型
                this.id = XYRequest.GetQueryInt("id");
                if (this.id == 0)
                {
                    JscriptMsg("传输参数不正确！", "back");
                    return;
                }
                if (!new BLL.weixin_account().Exists(this.id))
                {
                    JscriptMsg("记录不存在或已删除！", "back");
                    return;
                }
            }
            if (!Page.IsPostBack)
            {
                ChkAdminLevel("weixin_account_manage", XYEnums.ActionEnum.View.ToString()); //检查权限
                SitesBind(); //绑定站点
                if (action == XYEnums.ActionEnum.Edit.ToString()) //修改
                {
                    ShowInfo(this.id);
                }
            }
        }
        #region 绑定站点=================================
        private void SitesBind()
        {
            BLL.sites bll = new BLL.sites();
            DataTable dt = bll.GetList(0, _strIdInListWhere, "sort_id asc,id desc").Tables[0];

            this.ddlSites.Items.Clear();
            this.ddlSites.Items.Add(new ListItem("请选择站点...", ""));
            foreach (DataRow dr in dt.Rows)
            {
                string Id = dr["id"].ToString();
                int site_layer = int.Parse(dr["site_layer"].ToString());
                string Title = dr["title"].ToString().Trim();

                if (site_layer == 1)
                {
                    this.ddlSites.Items.Add(new ListItem(Title, Id));
                }
                else
                {
                    Title = "├ " + Title;
                    Title = Utils.StringOfChar(site_layer - 1, "　") + Title;
                    this.ddlSites.Items.Add(new ListItem(Title, Id));
                }
            }
        }
        #endregion

        #region 赋值操作=================================
        private void ShowInfo(int _id)
        {
            BLL.weixin_account bll = new BLL.weixin_account();
            Model.weixin_account model = bll.GetModel(_id);

            txtName.Text = model.name;
            txtOriginalId.Text = model.originalid;
            txtWxCode.Text = model.wxcode;
            txtToKen.Text = model.token;
            txtAppId.Text = model.appid;
            txtAppSecret.Text = model.appsecret;
            this.ddlSites.SelectedValue = model.site_id.ToString();
            this.ddlSites.Enabled = false;
            //if (model.is_push == 1)
            //{
            //    cbIsPush.Checked = true;
            //}
            //else
            //{
            //    cbIsPush.Checked = false;
            //}
            txtSortId.Text = model.sort_id.ToString();
        }
        #endregion

        #region 增加操作=================================

        private bool DoAdd()
        {
            bool result = false;
            Model.weixin_account model = new Model.weixin_account();
            BLL.weixin_account bll = new BLL.weixin_account();

            model.name = txtName.Text.Trim();
            model.originalid = txtOriginalId.Text.Trim();
            model.wxcode = txtWxCode.Text.Trim();
            model.token = txtToKen.Text.Trim();
            model.appid = txtAppId.Text.Trim();
            model.appsecret = txtAppSecret.Text.Trim();
            model.site_id = int.Parse(this.ddlSites.SelectedValue);
            //if (cbIsPush.Checked == true)
            //{
            //    model.is_push = 1;
            //}
            //else
            //{
            //    model.is_push = 0;
            //}
            model.sort_id = Utils.StrToInt(txtSortId.Text.Trim(), 99);

            if (bll.Add(model) > 0)
            {
                AddAdminLog(XYEnums.ActionEnum.Add.ToString(), "新增公众号:" + model.name); //记录日志
                result = true;
            }
            return result;
        }
        #endregion

        #region 修改操作=================================
        private bool DoEdit(int _id)
        {
            bool result = false;
            BLL.weixin_account bll = new BLL.weixin_account();
            Model.weixin_account model = bll.GetModel(_id);

            model.name = txtName.Text.Trim();
            model.originalid = txtOriginalId.Text.Trim();
            model.wxcode = txtWxCode.Text.Trim();
            model.token = txtToKen.Text.Trim();
            model.appid = txtAppId.Text.Trim();
            model.appsecret = txtAppSecret.Text.Trim();
            model.site_id = int.Parse(this.ddlSites.SelectedValue);
            //if (cbIsPush.Checked == true)
            //{
            //    model.is_push = 1;
            //}
            //else
            //{
            //    model.is_push = 0;
            //}
            model.sort_id = Utils.StrToInt(txtSortId.Text.Trim(), 99);

            if (bll.Update(model))
            {
                AddAdminLog(XYEnums.ActionEnum.Edit.ToString(), "修改公众号:" + model.name); //记录日志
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
                ChkAdminLevel("weixin_account_manage", XYEnums.ActionEnum.Edit.ToString()); //检查权限
                if (!DoEdit(this.id))
                {
                    JscriptMsg("保存过程中发生错误！", string.Empty);
                    return;
                }
                JscriptMsg("修改公众账号成功！", "account_list.aspx");
            }
            else //添加
            {
                ChkAdminLevel("weixin_account_manage", XYEnums.ActionEnum.Add.ToString()); //检查权限
                if (!DoAdd())
                {
                    JscriptMsg("保存过程中发生错误！", string.Empty);
                    return;
                }
                JscriptMsg("新增公众号成功！", "account_list.aspx");
            }
        }

    }
}