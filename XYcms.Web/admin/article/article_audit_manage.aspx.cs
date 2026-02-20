using System;
using System.Text;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using XYcms.Common;

namespace XYcms.Web.admin.article
{
    public partial class article_audit_manage : Web.UI.ManagePage
    {
        protected int totalCount;
        protected int page;
        protected int pageSize;

        protected int user_id;
        protected string keywords = string.Empty;

        protected Guid id;
        BLL.audit_option bll = new BLL.audit_option();

        protected void Page_Load(object sender, EventArgs e)
        {
            this.keywords = this.txtKeywords.Text.Trim();
            this.pageSize = GetPageSize(6); //每页数量
            if (!Page.IsPostBack)
            {
                RptBind();
            }
        }


        #region 数据绑定=================================
        private void RptBind()
        {
            this.user_id = GetAdminInfo().id;
            string _strWhere = " 1=1 " + CombSqlTxt(user_id, keywords);
            string _orderby = "sort_id asc,update_time desc";

            this.page = XYRequest.GetQueryInt("page", 1);
            txtKeywords.Text = this.keywords;
            this.rptList.DataSource = bll.GetList(this.pageSize, this.page, _strWhere, _orderby, out this.totalCount);
            this.rptList.DataBind();

            //绑定页码
            // txtPageNum.Text = this.pageSize.ToString();
            string pageUrl = Utils.CombUrlTxt("article_audit_manage.aspx", "user_id={0}&keywords={1}&page={2}", this.user_id.ToString(), this.keywords, "__id__");
            PageContent.InnerHtml = Utils.OutPageList(this.pageSize, this.page, this.totalCount, pageUrl, 8);

        }
        #endregion

        #region 组合SQL查询语句==========================
        protected string CombSqlTxt(int _user_id, string _keywords)
        {
            StringBuilder strTemp = new StringBuilder();
            if (_user_id > 0)
            {
                strTemp.Append(" and user_id=" + _user_id);
            }
            _keywords = _keywords.Replace("'", "");
            if (!string.IsNullOrEmpty(_keywords))
            {
                strTemp.Append(" and (comment like  '%" + _keywords + "%' )");
            }

            return strTemp.ToString();
        }
        #endregion

        #region 返回每页数量=============================
        private int GetPageSize(int _default_size)
        {
            int _pagesize;
            if (int.TryParse(Utils.CookieGet("audit_page_size", "XYcmsPage"), out _pagesize))
            {
                if (_pagesize > 0)
                {
                    return _pagesize;
                }
            }
            return _default_size;
        }
        #endregion

        //关健字查询
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            RptBind();
        }

        //设置分页数量
        protected void txtPageNum_TextChanged(object sender, EventArgs e)
        {
            //int _pagesize;
            //if (int.TryParse(txtPageNum.Text.Trim(), out _pagesize))
            //{
            //    if (_pagesize > 0)
            //    {
            //        Utils.WriteCookie("audit_page_size", "XYcmsPage", _pagesize.ToString(), 14400);
            //    }
            //}
            //Response.Redirect(Utils.CombUrlTxt("article_audit_manage.aspx", "user_id={0}&keywords={1}", this.user_id.ToString(), this.keywords));
        }

        //保存排序
        protected void btnSave_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < rptList.Items.Count; i++)
            {
                Guid id = Guid.Parse(((HiddenField)rptList.Items[i].FindControl("hidId")).Value);
                int sortId;
                if (!int.TryParse(((TextBox)rptList.Items[i].FindControl("txtSortId")).Text.Trim(), out sortId))
                {
                    sortId = 99;
                }
                bll.UpdateField(id, " sort_id=" + sortId.ToString());
            }
            AddAdminLog(XYEnums.ActionEnum.Edit.ToString(), "保存审核意见排序"); //记录日志
            //JscriptMsg("保存排序成功！", Utils.CombUrlTxt("channel_list.aspx", "site_id={0}&keywords={1}", this.site_id.ToString(), this.keywords), "parent.loadMenuTree");
            //JscriptMsg("保存排序成功！", "", "parent.loadMenuTree");
            RptBind();
            System.Web.UI.ScriptManager.RegisterStartupScript(this.UpdatePanel1, this.GetType(), "MyScript", "parent.jsprint('保存排序成功！', '');", true);
        }

        //批量删除
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            int sucCount = 0;
            int errorCount = 0;

            for (int i = 0; i < rptList.Items.Count; i++)
            {
                Guid id = Guid.Parse(((HiddenField)rptList.Items[i].FindControl("hidId")).Value);
                CheckBox cb = (CheckBox)rptList.Items[i].FindControl("chkId");
                if (cb.Checked)
                {
                    if (bll.Delete(id))
                    {
                        sucCount += 1;
                    }
                    else
                    {
                        errorCount += 1;
                    }
                }
            }
            AddAdminLog(XYEnums.ActionEnum.Delete.ToString(), "删除审核意见成功" + sucCount + "条，失败" + errorCount + "条"); //记录日志
            //JscriptMsg("删除成功" + sucCount + "条，失败" + errorCount + "条！",Utils.CombUrlTxt("channel_list.aspx", "site_id={0}&keywords={1}", this.site_id.ToString(), this.keywords), "parent.loadMenuTree");
            //JscriptMsg("删除成功" + sucCount + "条，失败" + errorCount + "条！", "", "parent.loadMenuTree");

            System.Web.UI.ScriptManager.RegisterStartupScript(this.UpdatePanel1, this.GetType(), "MyScript", "parent.jsprint('删除成功" + +sucCount + "条，失败" + errorCount + "条！', '');", true);
            RptBind();
        }

        //新增
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            string _comment = this.txtComment.Text.Trim();
            string _sortId = this.txtSortId.Text.Trim();

            if (string.IsNullOrWhiteSpace(_comment))
            {
                System.Web.UI.ScriptManager.RegisterStartupScript(this.UpdatePanel1, this.GetType(), "MyScript", "parent.jsprint('审核意见不能为空！', '');", true);
            }
            else
            {
                if (string.IsNullOrWhiteSpace(_sortId))
                {
                    _sortId = "99";
                }
                Model.audit_option model = new Model.audit_option();
                model.user_id = GetAdminInfo().id;
                model.comment = _comment;
                model.update_time = DateTime.Now;
                model.sort_id = int.Parse(_sortId);
                bll.Add(model);
                RptBind();
                this.txtComment.Text = "";
                this.txtSortId.Text = "99";
            }
        }

        protected void rptList_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "Edit")
            {
                ((Panel)e.Item.FindControl("plItem")).Visible = false;
                ((Panel)e.Item.FindControl("plEdit")).Visible = true;
            }
            else if (e.CommandName == "Cancel")
            {
                ((Panel)e.Item.FindControl("plItem")).Visible = true;
                ((Panel)e.Item.FindControl("plEdit")).Visible = false;
                RptBind();
            }
            else if (e.CommandName == "Update")
            {
                id = Guid.Parse(e.CommandArgument.ToString());
                string _comment = ((TextBox)this.rptList.Items[e.Item.ItemIndex].FindControl("Edit_Comment")).Text.Trim();
                string _sortId = ((TextBox)this.rptList.Items[e.Item.ItemIndex].FindControl("Edit_SortId")).Text.Trim();

                Model.audit_option model = bll.GetModel(id);
                if (model != null)
                {
                    if (string.IsNullOrWhiteSpace(_comment))
                    {
                        System.Web.UI.ScriptManager.RegisterStartupScript(this.UpdatePanel1, this.GetType(), "MyScript", "parent.jsprint('审核意见不能为空！', '');$('.ltable tr:nth-child(odd)').addClass('odd_bg');", true);
                    }
                    else if (string.IsNullOrWhiteSpace(_sortId))
                    {
                        System.Web.UI.ScriptManager.RegisterStartupScript(this.UpdatePanel1, this.GetType(), "MyScript", "parent.jsprint('排序不能为空！', '');$('.ltable tr:nth-child(odd)').addClass('odd_bg');", true);
                    }
                    else
                    {
                        if (string.IsNullOrWhiteSpace(_sortId))
                        {
                            _sortId = "99";
                        }
                        model.comment = _comment;
                        model.sort_id = int.Parse(_sortId);
                        model.update_time = DateTime.Now;
                        bll.Update(model);
                        RptBind();

                        ((Panel)e.Item.FindControl("plItem")).Visible = true;
                        ((Panel)e.Item.FindControl("plEdit")).Visible = false;
                        System.Web.UI.ScriptManager.RegisterStartupScript(this.UpdatePanel1, this.GetType(), "MyScript", "parent.jsprint('修改成功！', '');$('.ltable tr:nth-child(odd)').addClass('odd_bg');", true);
                    }
                }

            }

            System.Web.UI.ScriptManager.RegisterStartupScript(this.UpdatePanel1, this.GetType(), "MyScript", "$('.ltable tr:nth-child(odd)').addClass('odd_bg');", true);
        }

    }
}