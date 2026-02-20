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
    public partial class comment_list : Web.UI.ManagePage
    {
        protected int site_id;
        protected int channel_id;
        protected int totalCount;
        protected int page;
        protected int pageSize;

        protected string channel_name = string.Empty; //频道名称
        protected string nav_channel_name = string.Empty;//导航名称
        protected string property = string.Empty;
        protected string keywords = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            this.channel_id = XYRequest.GetQueryInt("channel_id");
            this.site_id = XYRequest.GetQueryInt("site_id");
            this.channel_name = new BLL.channel().GetChannelName(this.channel_id); //取得频道名称
            this.nav_channel_name = string.Format("channel_{0}_{1}_comment", this.site_id, this.channel_name); //取得导航名称

            this.property = XYRequest.GetQueryString("property");
            this.keywords = XYRequest.GetQueryString("keywords");

            if (this.site_id == 0)
            {
                JscriptMsg("站点参数不正确！", "back");
                return;
            }
            if (channel_id == 0)
            {
                JscriptMsg("频道参数不正确！", "back");
                return;
            }
            //每页数量
            this.pageSize = GetPageSize(10);
            //检查功能权限
            ChkAdminLevel(this.nav_channel_name, XYEnums.ActionEnum.View.ToString()); 
            //检查栏目数据权限
            ChkUserColumnAuth();     

            if (!Page.IsPostBack)
            {   
                if (user_enabled_column_auth)
                    RptBind(" a.site_id=" + this.site_id + " and a.channel_id=" + this.channel_id + " and a.column_id in (" + user_column_auth + ")" + CombSqlTxt(this.keywords, this.property), "a.add_time desc");
                else
                    RptBind(" a.site_id=" + this.site_id + " and a.channel_id=" + this.channel_id + CombSqlTxt(this.keywords, this.property), "a.add_time desc");
            }
        }

        #region 数据绑定=================================
        private void RptBind(string _strWhere, string _orderby)
        {
            this.page = XYRequest.GetQueryInt("page", 1);
            this.ddlProperty.SelectedValue = this.property;
            this.txtKeywords.Text = this.keywords;
            BLL.article_comment bll = new BLL.article_comment();
            this.rptList.DataSource = bll.GetList(this.pageSize, this.page, _strWhere, _orderby, out this.totalCount);
            this.rptList.DataBind();

            //绑定页码
            txtPageNum.Text = this.pageSize.ToString();
            string pageUrl = Utils.CombUrlTxt("comment_list.aspx", "site_id={0}&channel_id={1}&keywords={2}&property={3}&page={4}",
               this.site_id.ToString(), this.channel_id.ToString(), this.keywords, this.property, "__id__");
            PageContent.InnerHtml = Utils.OutPageList(this.pageSize, this.page, this.totalCount, pageUrl, 8);
        }
        #endregion

        #region 组合SQL查询语句==========================
        protected string CombSqlTxt(string _keywords, string _property)
        {
            StringBuilder strTemp = new StringBuilder();
            _keywords = _keywords.Replace("'", "");
            if (!string.IsNullOrEmpty(_keywords))
            {
                strTemp.Append(" and (a.user_name like '%" + _keywords + "%' or a.content like '%" + _keywords + "%')");
            }
            if (!string.IsNullOrEmpty(_property))
            {
                strTemp.Append(" and a.is_lock=" + _property); 
            }
            return strTemp.ToString();
        }
        #endregion

        #region 返回评论每页数量=========================
        private int GetPageSize(int _default_size)
        {
            int _pagesize;
            if (int.TryParse(Utils.CookieGet("article_comment_page_size", "XYcmsPage"), out _pagesize))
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
            Response.Redirect(Utils.CombUrlTxt("comment_list.aspx", "site_id={0}&channel_id={1}&keywords={2}&property={3}",
               this.site_id.ToString(), this.channel_id.ToString(), txtKeywords.Text, this.property));
        }

        //筛选属性
        protected void ddlProperty_SelectedIndexChanged(object sender, EventArgs e)
        {
            Response.Redirect(Utils.CombUrlTxt("comment_list.aspx", "site_id={0}&channel_id={1}&keywords={2}&property={3}",
               this.site_id.ToString(), this.channel_id.ToString(), this.keywords, ddlProperty.SelectedValue));
        }

        //设置分页数量
        protected void txtPageNum_TextChanged(object sender, EventArgs e)
        {
            int _pagesize;
            if (int.TryParse(txtPageNum.Text.Trim(), out _pagesize))
            {
                if (_pagesize > 0)
                {
                    Utils.CookieWrite("article_comment_page_size", "XYcmsPage", _pagesize.ToString(), 14400);
                }
            }
            Response.Redirect(Utils.CombUrlTxt("comment_list.aspx", "site_id={0}&channel_id={1}&keywords={2}&property={3}",
           this.site_id.ToString(), this.channel_id.ToString(), this.keywords, this.property));
        }

        //审核
        protected void btnAudit_Click(object sender, EventArgs e)
        {
            ChkAdminLevel(this.nav_channel_name, XYEnums.ActionEnum.Audit.ToString()); //检查权限

            string eventArgumentValue = Request.Params.Get("__EVENTARGUMENT");
            string eventArgumentText = "";
            switch (eventArgumentValue)
            {
                case "0":
                    eventArgumentText = "通过";
                    break;
                case "2":
                    eventArgumentText = "不通过";
                    break;
            }

            BLL.article_comment bll_comment = new BLL.article_comment();
            for (int i = 0; i < rptList.Items.Count; i++)
            {
                int id = Convert.ToInt32(((HiddenField)rptList.Items[i].FindControl("hidId")).Value);
                CheckBox cb = (CheckBox)rptList.Items[i].FindControl("chkId");
                if (cb.Checked)
                {
                    BLL.article bll_article = new BLL.article();
                    Model.article_comment model_comment = bll_comment.GetModel(id);
                    Model.article model_article = bll_article.GetModel(model_comment.article_id);
                    bll_comment.UpdateField(id, "is_lock=" + eventArgumentValue);
                    AddAdminLog(XYEnums.ActionEnum.Audit.ToString(), string.Format("审核评论：【{0}】{1}", eventArgumentText, model_article.title)); //记录日志
                }
            }
            //AddAdminLog(XYEnums.ActionEnum.Audit.ToString(), "审核" + this.channel_name + "频道评论信息"); //记录日志
            JscriptMsg("操作成功！", Utils.CombUrlTxt("comment_list.aspx", "site_id={0}&channel_id={1}&keywords={2}&property={3}",
               this.site_id.ToString(), this.channel_id.ToString(), this.keywords, this.property));
        }

        //批量删除
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            ChkAdminLevel(this.nav_channel_name, XYEnums.ActionEnum.Delete.ToString()); //检查权限
            int sucCount = 0;
            int errorCount = 0;
            BLL.article_comment bll = new BLL.article_comment();
            for (int i = 0; i < rptList.Items.Count; i++)
            {
                int id = Convert.ToInt32(((HiddenField)rptList.Items[i].FindControl("hidId")).Value);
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
            AddAdminLog(XYEnums.ActionEnum.Delete.ToString(), "删除" + this.channel_name + "频道评论成功" + sucCount + "条，失败" + errorCount + "条"); //记录日志
            JscriptMsg("删除成功" + sucCount + "条，失败" + errorCount + "条！",
                Utils.CombUrlTxt("comment_list.aspx", "site_id={0}&channel_id={1}&keywords={2}&property={3}", this.site_id.ToString(), this.channel_id.ToString(), this.keywords, this.property));
        }

    }
}