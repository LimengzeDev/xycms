using System;
using System.Text;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using XYcms.Common;

namespace XYcms.Web.admin.channel
{
    public partial class channel_list : Web.UI.ManagePage
    {
        protected int totalCount;
        protected int page;
        protected int pageSize;

        protected int site_id;
        protected string keywords = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            //this.site_id = XYRequest.GetQueryInt("site_id");
            this.keywords = XYRequest.GetQueryString("keywords");
            this.pageSize = GetPageSize(10); //每页数量
            if (!Page.IsPostBack)
            {
                ChkAdminLevel("sys_channel_manage", XYEnums.ActionEnum.View.ToString()); //检查权限
                SitesBind(); //绑定站点
                RptBind();
            }
        }

        #region 绑定站点=================================
        private void SitesBind()
        {
            BLL.sites bll = new BLL.sites();
            DataTable dt = bll.GetList(0, _strIdInListWhere, "sort_id asc,id desc").Tables[0];

            this.ddlSites.Items.Clear();
            //this.ddlSites.Items.Add(new ListItem("所有站点", "0"));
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

        #region 数据绑定=================================
        private void RptBind()
        {
            this.site_id = Utils.StrToInt(this.ddlSites.SelectedValue, 0);
            this.keywords = this.txtKeywords.Text.Trim();
            string _strWhere = "id>0" + CombSqlTxt(site_id, keywords);
            string _orderby = "sort_id asc";

            this.page = XYRequest.GetQueryInt("page", 1);
            //ddlSites.SelectedValue = this.site_id.ToString();
            txtKeywords.Text = this.keywords;
            BLL.channel bll = new BLL.channel();
            this.rptList.DataSource = bll.GetList(this.pageSize, this.page, _strWhere, _orderby, out this.totalCount);
            this.rptList.DataBind();

            //绑定页码
            txtPageNum.Text = this.pageSize.ToString();
            string pageUrl = Utils.CombUrlTxt("channel_list.aspx", "site_id={0}&keywords={1}&page={2}", this.site_id.ToString(), this.keywords, "__id__");
            PageContent.InnerHtml = Utils.OutPageList(this.pageSize, this.page, this.totalCount, pageUrl, 8);
        }
        #endregion

        #region 组合SQL查询语句==========================
        protected string CombSqlTxt(int _site_id, string _keywords)
        {
            StringBuilder strTemp = new StringBuilder();
            if (_site_id > 0)
            {
                strTemp.Append(" and site_id=" + _site_id);
            }
            _keywords = _keywords.Replace("'", "");
            if (!string.IsNullOrEmpty(_keywords))
            {
                strTemp.Append(" and (name like  '%" + _keywords + "%' or title like '%" + _keywords + "%')");
            }

            return strTemp.ToString();
        }
        #endregion

        #region 返回每页数量=============================
        private int GetPageSize(int _default_size)
        {
            int _pagesize;
            if (int.TryParse(Utils.CookieGet("channel_page_size", "XYcmsPage"), out _pagesize))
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

        //筛选类型
        protected void ddlSites_SelectedIndexChanged(object sender, EventArgs e)
        {
            RptBind();
        }

        //设置分页数量
        protected void txtPageNum_TextChanged(object sender, EventArgs e)
        {
            int _pagesize;
            if (int.TryParse(txtPageNum.Text.Trim(), out _pagesize))
            {
                if (_pagesize > 0)
                {
                    Utils.CookieWrite("channel_page_size", "XYcmsPage", _pagesize.ToString(), 14400);
                }
            }
            //Response.Redirect(Utils.CombUrlTxt("channel_list.aspx", "site_id={0}&keywords={1}", this.site_id.ToString(), this.keywords));
        }

        //保存排序
        protected void btnSave_Click(object sender, EventArgs e)
        {
            ChkAdminLevel("sys_channel_manage", XYEnums.ActionEnum.Edit.ToString()); //检查权限
            BLL.channel bll = new BLL.channel();
            for (int i = 0; i < rptList.Items.Count; i++)
            {
                int id = Convert.ToInt32(((HiddenField)rptList.Items[i].FindControl("hidId")).Value);
                int sortId;
                if (!int.TryParse(((TextBox)rptList.Items[i].FindControl("txtSortId")).Text.Trim(), out sortId))
                {
                    sortId = 99;
                }
                bll.UpdateSort(id, sortId);
            }
            AddAdminLog(XYEnums.ActionEnum.Edit.ToString(), "保存频道排序"); //记录日志
            //JscriptMsg("保存排序成功！", Utils.CombUrlTxt("channel_list.aspx", "site_id={0}&keywords={1}", this.site_id.ToString(), this.keywords), "parent.loadMenuTree");
            JscriptMsg("保存排序成功！", "", "parent.loadMenuTree");
        }

        //批量删除
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            ChkAdminLevel("sys_channel_manage", XYEnums.ActionEnum.Delete.ToString()); //检查权限
            int sucCount = 0;
            int errorCount = 0;
            BLL.channel bll = new BLL.channel();
            for (int i = 0; i < rptList.Items.Count; i++)
            {
                int id = Convert.ToInt32(((HiddenField)rptList.Items[i].FindControl("hidId")).Value);
                int _site_id = Convert.ToInt32(((HiddenField)rptList.Items[i].FindControl("hidSiteId")).Value);
                CheckBox cb = (CheckBox)rptList.Items[i].FindControl("chkId");
                if (cb.Checked)
                {
                    //检查该频道下是否还有栏目
                    int categoryCount = new BLL.article_category().GetCount("channel_id=" + id);
                    if (categoryCount > 0)
                    {
                        errorCount += 1;
                        continue;
                    }
                    //检查该频道下是否还有文章
                    int articleCount = new BLL.article().GetCount("channel_id=" + id);
                    if (articleCount > 0)
                    {
                        errorCount += 1;
                        continue;
                    }
                    //Model.channel model = bll.GetModel(id);
                    if (bll.Delete(id))
                    {
                        sucCount += 1;

                        //清除缓存
                        CacheHelper.Remove(XYKeys.CACHE_SITE_HTTP_MODULE_F(_site_id));
                        CacheHelper.Remove(XYKeys.CACHE_SITE_URLS_F(_site_id));
                        CacheHelper.Remove(XYKeys.CACHE_SITE_URLS_LIST_F(_site_id));

                        //删除URL配置
                        //new BLL.url_rewrite().Remove("channel", model.name);
                    }
                    else
                    {
                        errorCount += 1;
                    }
                }
            }
            AddAdminLog(XYEnums.ActionEnum.Delete.ToString(), "删除频道成功" + sucCount + "条，失败" + errorCount + "条"); //记录日志
            //JscriptMsg("删除成功" + sucCount + "条，失败" + errorCount + "条！",Utils.CombUrlTxt("channel_list.aspx", "site_id={0}&keywords={1}", this.site_id.ToString(), this.keywords), "parent.loadMenuTree");
            JscriptMsg("删除成功" + sucCount + "条，失败" + errorCount + "条！", "", "parent.loadMenuTree");
            RptBind();
        }

    }
}