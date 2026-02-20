using System;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using XYcms.Common;
using System.Text;

namespace XYcms.Web.admin.channel
{
    public partial class report_edit : Web.UI.ManagePage
    {
        private string action = XYEnums.ActionEnum.Add.ToString(); //操作类型
        protected Guid id = Guid.Empty;
        protected int page;
        protected int site_id = 0;
        protected string keywords = string.Empty;

        BLL.analyse bll_analyse = new BLL.analyse();
        protected void Page_Load(object sender, EventArgs e)
        {
            string _action = XYRequest.GetQueryString("action");
            this.site_id = XYRequest.GetQueryInt("site_id", 0);
            this.keywords = XYRequest.GetQueryString("keywords");
            this.page = XYRequest.GetQueryInt("page");

            if (!string.IsNullOrEmpty(_action) && _action == XYEnums.ActionEnum.Edit.ToString())
            {
                this.action = XYEnums.ActionEnum.Edit.ToString();//修改类型
                if (!Guid.TryParse(XYRequest.GetQueryString("id"), out this.id))
                {
                    JscriptMsg("传输参数不正确！", "back");
                    return;
                }
                if (!bll_analyse.Exists(this.id))
                {
                    JscriptMsg("记录不存在或已删除！", "back");
                    return;
                }
            }
            if (!Page.IsPostBack)
            {
                ChkAdminLevel("sys_report_manage", XYEnums.ActionEnum.View.ToString()); //检查权限
                SitesBind(); //绑定站点
                if (action == XYEnums.ActionEnum.Edit.ToString()) //修改
                {
                    ShowInfo(this.id);
                }
                else
                {
                    //txtName.Attributes.Add("ajaxurl", "../../tools/admin_ajax.ashx?action=channel_name_validate");
                }
            }
        }
        
        #region 绑定站点=================================
        private void SitesBind()
        {
            BLL.sites bll = new BLL.sites();
            DataTable dt = bll.GetList(0, _strIdInListWhere, "sort_id asc,id desc").Tables[0];

            this.ddlSites.Items.Clear();
            //this.ddlSites.Items.Add(new ListItem("请选择站点...", ""));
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
            if (this.site_id > 0)
                this.ddlSites.SelectedValue = this.site_id.ToString();
        }
        #endregion

        #region 赋值操作=================================
        private void ShowInfo(Guid _id)
        {
            Model.analyse model = bll_analyse.GetModel(_id);

            this.ddlSites.SelectedValue = model.site_id.ToString();
            this.txtReport_code.Text = model.report_code;
            this.txtReport_name.Text = model.report_name;
            this.txtReport_url.Text = model.report_url;
            this.txtReport_sql.Text = model.report_sql;
            this.txtSort_id.Text = model.sort_id.ToString();
        }
        #endregion

        #region 增加操作=================================
        private bool DoAdd()
        {
            Model.analyse model = new Model.analyse();

            int _site_id = Utils.StrToInt(ddlSites.SelectedValue, 0);

            if (_site_id == 0)
            {
                JscriptMsg("请选择站点！", "");
                return false;
            }

            model.site_id = _site_id;
            model.report_code = this.txtReport_code.Text.Trim();
            model.report_name = this.txtReport_name.Text.Trim();
            model.report_sql = this.txtReport_sql.Text.Trim();
            model.report_url = this.txtReport_url.Text.Trim();
            model.sort_id = Utils.StrToInt(this.txtSort_id.Text.Trim(), 99);
            model.update_time = DateTime.Now;
            model.update_user = GetAdminInfo().id;

            if (model.site_id == 0)
            {
                JscriptMsg("请选择站点！", "");
                return false;
            }
            if (string.IsNullOrWhiteSpace(model.report_code))
            {
                JscriptMsg("报表编号不能为空！", "");
                return false;
            }
            if (string.IsNullOrWhiteSpace(model.report_name))
            {
                JscriptMsg("报表名称不能为空！", "");
                return false;
            }
            if (string.IsNullOrWhiteSpace(model.report_url))
            {
                JscriptMsg("报表URL不能为空！", "");
                return false;
            }
            if (!model.report_url.StartsWith("/"))
            {
                JscriptMsg("报表URL格式不正确！", "");
                return false;
            }

            if (bll_analyse.Add(model))
            {
                AddAdminLog(XYEnums.ActionEnum.Add.ToString(), "添加报表：" + model.report_name); //记录日志
                return true;
            }
            else
                return false;
        }
        #endregion

        #region 修改操作=================================
        private bool DoEdit(Guid _id)
        {
            Model.analyse model = bll_analyse.GetModel(_id);

            int _site_id = Utils.StrToInt(ddlSites.SelectedValue, 0);


            if (_site_id == 0)
            {
                JscriptMsg("请选择站点！", "");
                return false;
            }


            model.site_id = _site_id;
            model.report_code = this.txtReport_code.Text.Trim();
            model.report_name = this.txtReport_name.Text.Trim();
            model.report_sql = this.txtReport_sql.Text.Trim();
            model.report_url = this.txtReport_url.Text.Trim();
            model.sort_id = Utils.StrToInt(this.txtSort_id.Text.Trim(), 99);
            model.update_time = DateTime.Now;
            model.update_user = GetAdminInfo().id;

            if (model.site_id == 0)
            {
                JscriptMsg("请选择站点！", "");
                return false;
            }
            if (string.IsNullOrWhiteSpace(model.report_code))
            {
                JscriptMsg("报表编号不能为空！", "");
                return false;
            }
            if (string.IsNullOrWhiteSpace(model.report_name))
            {
                JscriptMsg("报表名称不能为空！", "");
                return false;
            }
            if (string.IsNullOrWhiteSpace(model.report_url))
            {
                JscriptMsg("报表URL不能为空！", "");
                return false;
            }
            if (!model.report_url.StartsWith("/"))
            {
                JscriptMsg("报表URL格式不正确！", "");
                return false;
            }

            if (!bll_analyse.Update(model))
            {
                return false;
            }
            AddAdminLog(XYEnums.ActionEnum.Edit.ToString(), "修改报表：" + model.report_name); //记录日志
            return true;
        }
        #endregion

        //保存
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            this.site_id = Utils.StrToInt(this.ddlSites.SelectedValue, 0);
            if (action == XYEnums.ActionEnum.Edit.ToString()) //修改
            {
                ChkAdminLevel("sys_report_manage", XYEnums.ActionEnum.Edit.ToString()); //检查权限
                if (!DoEdit(this.id))
                {
                    JscriptMsg("保存过程中发生错误！", "");
                    return;
                }
                JscriptMsg("修改报表成功！", "report_list.aspx?site_id=" + this.site_id.ToString() + "&keywords=" + this.keywords + "&page=" + this.page.ToString());
            }
            else //添加
            {
                ChkAdminLevel("sys_report_manage", XYEnums.ActionEnum.Add.ToString()); //检查权限
                if (!DoAdd())
                {
                    JscriptMsg("保存过程中发生错误！", "");
                    return;
                }
                JscriptMsg("添加报表成功！", "report_list.aspx?site_id=" + this.site_id.ToString() + "&keywords=" + this.keywords);
            }
        }

    }
}