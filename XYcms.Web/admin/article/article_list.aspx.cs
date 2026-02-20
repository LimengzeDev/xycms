using System;
using System.Text;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using XYcms.Common;

namespace XYcms.Web.admin.article
{
    public partial class article_list : Web.UI.ManagePage
    {
        protected int site_id;
        protected int channel_id;
        protected int totalCount;
        protected int page;
        protected int pageSize;

        protected int category_id;
        protected int category_is_audit;
        protected string channel_name = string.Empty; //频道名称
        protected string nav_channel_name = string.Empty;//导航名称
        protected string property = string.Empty;
        protected string keywords = string.Empty;
        protected string publish_type = string.Empty;
        protected string prolistview = string.Empty;

        protected string urlrewrite_key = string.Empty;//URL重写KEY

        protected void Page_Load(object sender, EventArgs e)
        {
            this.site_id = XYRequest.GetQueryInt("site_id");
            this.channel_id = XYRequest.GetQueryInt("channel_id");
            this.category_id = XYRequest.GetQueryInt("category_id");
            this.keywords = XYRequest.GetQueryString("keywords");
            this.property = XYRequest.GetQueryString("property");
            this.publish_type = XYRequest.GetQueryString("publish_type");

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
            this.channel_name = new BLL.channel().GetChannelName(this.channel_id); //取得频道名称
            this.nav_channel_name = string.Format("channel_{0}_{1}_list", this.site_id, this.channel_name); //取得导航名称
            this.pageSize = GetPageSize(10); //每页数量
            this.prolistview = Utils.CookieGet("article_list_view"); //显示方式

            //文章查看功能用到的参数
            var dt_urlconfigs = new BLL.url_config().GetList($" a.site_id={this.site_id} and channel_id={this.channel_id} and [type]='detail' ").Tables[0];
            if (dt_urlconfigs.Rows.Count > 0)
                this.urlrewrite_key = dt_urlconfigs.Rows[0]["name"].ToString();

            //检查功能权限
            ChkAdminLevel(this.nav_channel_name, XYEnums.ActionEnum.View.ToString());
            //检查栏目数据权限
            ChkUserColumnAuth();
            //检查审核权限
            if (ChkHasAuth(this.nav_channel_name, XYEnums.ActionEnum.Audit.ToString()))
            {
                this.btnAudit.Enabled = true;
                this.btnAudit.Visible = true;
            }
            if (!Page.IsPostBack)
            {
                //绑定类别
                TreeBind(this.channel_id);
                //绑定文章数据
                RptBind(this.channel_id, this.category_id, " id>0 " + CombSqlTxt(this.keywords, this.property, this.publish_type), "sort_id asc,add_time desc,id desc");
                //if (user_enabled_column_auth)
                //    RptBind(this.channel_id, this.category_id, "id>0 and category_id in (" + user_column_auth + ") " + CombSqlTxt(this.keywords, this.property, this.publish_type), "sort_id asc,add_time desc,id desc");
                //else
                //    RptBind(this.channel_id, this.category_id, "id>0" + CombSqlTxt(this.keywords, this.property, this.publish_type), "sort_id asc,add_time desc,id desc");
            }
        }

        #region 绑定类别=================================
        private void TreeBind(int _channel_id)
        {
            BLL.article_category bll = new BLL.article_category();

            string strWhere = " is_spc=0 ", strWhere2 = " is_spc=0 ";
            if (user_enabled_column_auth)
            {
                strWhere += string.Format(" and a.id in ({0}) ", user_column_auth);
                strWhere2 += string.Format(" and id in ({0}) ", user_column_auth);
            }

            DataTable dt = bll.GetAllList(0, site_id, strWhere);
            DataTable dt2 = bll.GetList(strWhere2, 0, _channel_id);

            this.ddlCategoryId.Items.Clear();
            this.ddlCategoryId.Items.Add(new ListItem("所有类别", ""));
            this.ddlMoveId.Items.Clear();
            this.ddlMoveId.Items.Add(new ListItem("批量移动到...", ""));
            this.ddlCopyId.Items.Clear();
            this.ddlCopyId.Items.Add(new ListItem("批量复制到...", ""));
            foreach (DataRow dr in dt2.Rows)
            {
                string Id = dr["id"].ToString();
                int ClassLayer = int.Parse(dr["class_layer"].ToString());
                string Title = dr["title"].ToString().Trim();

                if (ClassLayer == 1)
                {
                    this.ddlCategoryId.Items.Add(new ListItem(Title, Id));
                }
                else
                {
                    Title = "├ " + Title;
                    Title = Utils.StringOfChar(ClassLayer - 1, "　") + Title;
                    this.ddlCategoryId.Items.Add(new ListItem(Title, Id));
                }
            }

            //批量复制和移动要取当前网站所有的频道的栏目
            foreach (DataRow dr in dt.Rows)
            {
                string Id = dr["id"].ToString();
                int ClassLayer = int.Parse(dr["class_layer"].ToString());
                string Title = dr["title"].ToString().Trim() + "【" + dr["channel_title"] + "】";

                if (ClassLayer == 1)
                {
                    this.ddlMoveId.Items.Add(new ListItem(Title, Id));
                    this.ddlCopyId.Items.Add(new ListItem(Title, Id));
                }
                else
                {
                    Title = "├ " + Title;
                    Title = Utils.StringOfChar(ClassLayer - 1, "　") + Title;
                    this.ddlMoveId.Items.Add(new ListItem(Title, Id));
                    this.ddlCopyId.Items.Add(new ListItem(Title, Id));
                }
            }
        }
        #endregion

        #region 数据绑定=================================
        private void RptBind(int _channel_id, int _category_id, string _strWhere, string _orderby)
        {
            //栏目权限
            if (user_enabled_column_auth)
            {
                _strWhere = _strWhere + string.Format("  and  ( category_id in({0}) or (category_id in ({1}) and user_id={2})) ", user_column_limit_no, user_column_limit, GetAdminInfo().id);
                //_strWhere = "   category_id in (" + user_column_auth + ")   and " + _strWhere;
            }

            this.page = XYRequest.GetQueryInt("page", 1);
            if (this.category_id > 0)
            {
                this.ddlCategoryId.SelectedValue = _category_id.ToString();
            }
            this.ddlProperty.SelectedValue = this.property;
            this.ddlPublishType.SelectedValue = this.publish_type;
            this.txtKeywords.Text = this.keywords;

            //图表或列表显示
            BLL.article bll = new BLL.article();
            switch (this.prolistview)
            {
                case "Img":
                    this.rptList1.Visible = false;
                    this.rptList2.DataSource = bll.GetList(_channel_id, _category_id, this.pageSize, this.page, _strWhere, _orderby, out this.totalCount);
                    this.rptList2.DataBind();
                    break;
                default:
                    this.rptList2.Visible = false;
                    this.rptList1.DataSource = bll.GetList(_channel_id, _category_id, this.pageSize, this.page, _strWhere, _orderby, out this.totalCount);
                    this.rptList1.DataBind();
                    break;
            }
            //绑定页码
            txtPageNum.Text = this.pageSize.ToString();
            string pageUrl = Utils.CombUrlTxt("article_list.aspx", "site_id={0}&channel_id={1}&category_id={2}&keywords={3}&property={4}&publish_type={5}&page={6}",
               this.site_id.ToString(), _channel_id.ToString(), _category_id.ToString(), this.keywords, this.property, this.publish_type, "__id__");
            PageContent.InnerHtml = Utils.OutPageList(this.pageSize, this.page, this.totalCount, pageUrl, 8);
        }
        #endregion

        #region 组合SQL查询语句==========================
        protected string CombSqlTxt(string _keywords, string _property, string _publish_type)
        {
            StringBuilder strTemp = new StringBuilder();
            _keywords = _keywords.Replace("'", "");
            if (!string.IsNullOrEmpty(_keywords))
            {
                strTemp.Append(" and title like '%" + _keywords + "%'");
            }
            if (!string.IsNullOrEmpty(_property))
            {
                switch (_property)
                {
                    case "auditWait":
                        strTemp.Append(" and status=3");
                        break;
                    case "auditPass":
                        strTemp.Append(" and status=4");
                        break;
                    case "auditNo":
                        strTemp.Append(" and status=5");
                        break;
                    case "auditBack":
                        strTemp.Append(" and status=6");
                        break;
                    case "hide":
                        strTemp.Append(" and status=1");
                        break;
                    case "isMsg":
                        strTemp.Append(" and is_msg=1");
                        break;
                    case "isTop":
                        strTemp.Append(" and is_top=1");
                        break;
                    case "isRed":
                        strTemp.Append(" and is_red=1");
                        break;
                    case "isHot":
                        strTemp.Append(" and is_hot=1");
                        break;
                    case "isSlide":
                        strTemp.Append(" and is_slide=1");
                        break;
                }
            }
            if (!string.IsNullOrEmpty(_publish_type))
            {
                strTemp.Append(" and publish_type =" + _publish_type);
            }
            return strTemp.ToString();
        }
        #endregion

        #region 返回图文每页数量=========================
        private int GetPageSize(int _default_size)
        {
            int _pagesize;
            if (int.TryParse(Utils.CookieGet("article_page_size", "XYcmsPage"), out _pagesize))
            {
                if (_pagesize > 0)
                {
                    return _pagesize;
                }
            }
            return _default_size;
        }
        #endregion

        //设置操作
        protected void rptList_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            ChkAdminLevel(this.nav_channel_name, XYEnums.ActionEnum.Edit.ToString()); //检查权限
            int id = Convert.ToInt32(((HiddenField)e.Item.FindControl("hidId")).Value);
            BLL.article bll = new BLL.article();
            Model.article model = bll.GetModel(id);
            switch (e.CommandName)
            {
                case "lbtnIsMsg":
                    if (model.is_msg == 1)
                        bll.UpdateField(id, "is_msg=0");
                    else
                        bll.UpdateField(id, "is_msg=1");
                    break;
                case "lbtnIsTop":
                    if (model.is_top == 1)
                        bll.UpdateField(id, "is_top=0");
                    else
                        bll.UpdateField(id, "is_top=1");
                    break;
                case "lbtnIsRed":
                    if (model.is_red == 1)
                        bll.UpdateField(id, "is_red=0");
                    else
                        bll.UpdateField(id, "is_red=1");
                    break;
                case "lbtnIsHot":
                    if (model.is_hot == 1)
                        bll.UpdateField(id, "is_hot=0");
                    else
                        bll.UpdateField(id, "is_hot=1");
                    break;
                case "lbtnIsSlide":
                    if (model.is_slide == 1)
                        bll.UpdateField(id, "is_slide=0");
                    else
                        bll.UpdateField(id, "is_slide=1");
                    break;
            }
            this.RptBind(this.channel_id, this.category_id, "id>0" + CombSqlTxt(this.keywords, this.property, this.publish_type), "sort_id asc,add_time desc,id desc");
        }

        //关健字查询
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            Response.Redirect(Utils.CombUrlTxt("article_list.aspx", "site_id={0}&channel_id={1}&category_id={2}&keywords={3}&property={4}&publish_type={5}",
               this.site_id.ToString(), this.channel_id.ToString(), this.category_id.ToString(), txtKeywords.Text, this.property, this.publish_type));
        }

        //筛选类别
        protected void ddlCategoryId_SelectedIndexChanged(object sender, EventArgs e)
        {
            //cjf 2018.1.24：选择栏目时，判断是否文章审核，是则默认显示待审核文章 
            //BLL.article_category bll_category = new BLL.article_category();
            //Model.article_category model_category = new Model.article_category();
            //model_category = bll_category.GetModel(Utils.StrToInt(ddlCategoryId.SelectedValue, 0));
            //if (model_category != null && model_category.is_audit == 1)
            //{
            //    category_is_audit = model_category.is_audit;
            //    this.property = "auditWait";
            //}
            //else
            //{
            //    category_is_audit = 0;
            //    this.property = "";
            //}

            Response.Redirect(Utils.CombUrlTxt("article_list.aspx", "site_id={0}&channel_id={1}&category_id={2}&keywords={3}&property={4}&publish_type={5}",
               this.site_id.ToString(), this.channel_id.ToString(), ddlCategoryId.SelectedValue, this.keywords, this.property, this.publish_type));
        }

        //筛选属性
        protected void ddlProperty_SelectedIndexChanged(object sender, EventArgs e)
        {
            Response.Redirect(Utils.CombUrlTxt("article_list.aspx", "site_id={0}&channel_id={1}&category_id={2}&keywords={3}&property={4}&publish_type={5}",
              this.site_id.ToString(), this.channel_id.ToString(), this.category_id.ToString(), this.keywords, ddlProperty.SelectedValue, this.publish_type));
        }

        //筛选发布类型
        protected void ddlPublishType_SelectedIndexChanged(object sender, EventArgs e)
        {
            Response.Redirect(Utils.CombUrlTxt("article_list.aspx", "site_id={0}&channel_id={1}&category_id={2}&keywords={3}&property={4}&publish_type={5}",
              this.site_id.ToString(), this.channel_id.ToString(), this.category_id.ToString(), this.keywords, this.property, this.ddlPublishType.SelectedValue));
        }

        //设置文字列表显示
        protected void lbtnViewTxt_Click(object sender, EventArgs e)
        {
            Utils.CookieWrite("article_list_view", "Txt", 14400);
            Response.Redirect(Utils.CombUrlTxt("article_list.aspx", "site_id={0}&channel_id={1}&category_id={2}&keywords={3}&property={4}&publish_type={5}&page={6}",
               this.site_id.ToString(), this.channel_id.ToString(), this.category_id.ToString(), this.keywords, this.property, this.publish_type, this.page.ToString()));
        }

        //设置图文列表显示
        protected void lbtnViewImg_Click(object sender, EventArgs e)
        {
            Utils.CookieWrite("article_list_view", "Img", 14400);
            Response.Redirect(Utils.CombUrlTxt("article_list.aspx", "site_id={0}&channel_id={1}&category_id={2}&keywords={3}&property={4}&publish_type={5}&page={6}",
               this.site_id.ToString(), this.channel_id.ToString(), this.category_id.ToString(), this.keywords, this.property, this.publish_type, this.page.ToString()));
        }

        //设置分页数量
        protected void txtPageNum_TextChanged(object sender, EventArgs e)
        {
            int _pagesize;
            if (int.TryParse(txtPageNum.Text.Trim(), out _pagesize))
            {
                if (_pagesize > 0)
                {
                    Utils.CookieWrite("article_page_size", "XYcmsPage", _pagesize.ToString(), 43200);
                }
            }
            Response.Redirect(Utils.CombUrlTxt("article_list.aspx", "site_id={0}&channel_id={1}&category_id={2}&keywords={3}&property={4}&publish_type={5}",
               this.site_id.ToString(), this.channel_id.ToString(), this.category_id.ToString(), this.keywords, this.property, this.publish_type));
        }

        //保存排序
        protected void btnSave_Click(object sender, EventArgs e)
        {
            ChkAdminLevel(this.nav_channel_name, XYEnums.ActionEnum.Edit.ToString()); //检查权限
            BLL.article bll = new BLL.article();
            Repeater rptList = new Repeater();
            switch (this.prolistview)
            {
                case "Img":
                    rptList = this.rptList2;
                    break;
                default:
                    rptList = this.rptList1;
                    break;
            }
            for (int i = 0; i < rptList.Items.Count; i++)
            {
                int id = Convert.ToInt32(((HiddenField)rptList.Items[i].FindControl("hidId")).Value);
                int sortId;
                if (!int.TryParse(((TextBox)rptList.Items[i].FindControl("txtSortId")).Text.Trim(), out sortId))
                {
                    sortId = 99;
                }
                bll.UpdateField(id, "sort_id=" + sortId.ToString());
            }
            AddAdminLog(XYEnums.ActionEnum.Edit.ToString(), "保存" + this.channel_name + "频道内容排序"); //记录日志
            JscriptMsg("保存排序成功！", Utils.CombUrlTxt("article_list.aspx", "site_id={0}&channel_id={1}&category_id={2}&keywords={3}&property={4}&publish_type={5}",
               this.site_id.ToString(), this.channel_id.ToString(), this.category_id.ToString(), this.keywords, this.property, this.publish_type));
        }
        //批量复制
        protected void ddlCopyId_SelectedIndexChanged(object sender, EventArgs e)
        {
            ChkAdminLevel(this.nav_channel_name, XYEnums.ActionEnum.Edit.ToString()); //检查权限
            int sucCount = 0; //成功数量
            if (ddlCopyId.SelectedValue == "")
            {
                ddlCopyId.SelectedIndex = 0;
                JscriptMsg("请选择要复制的类别！", string.Empty);
                return;
            }
            BLL.article bll = new BLL.article();
            Repeater rptList = new Repeater();
            switch (this.prolistview)
            {
                case "Img":
                    rptList = this.rptList2;
                    break;
                default:
                    rptList = this.rptList1;
                    break;
            }
            for (int i = 0; i < rptList.Items.Count; i++)
            {
                int id = Convert.ToInt32(((HiddenField)rptList.Items[i].FindControl("hidId")).Value);
                CheckBox cb = (CheckBox)rptList.Items[i].FindControl("chkId");
                if (cb.Checked)
                {
                    sucCount++;
                    bll.CopyArticle(id, int.Parse(ddlCopyId.SelectedValue));
                }
            }
            AddAdminLog(XYEnums.ActionEnum.Edit.ToString(), "批量复制到" + this.channel_name + "频道内容分类"); //记录日志
            JscriptMsg("批量复制成功" + sucCount + "条", Utils.CombUrlTxt("article_list.aspx", "site_id={0}&channel_id={1}&category_id={2}&keywords={3}&property={4}&publish_type={5}",
               this.site_id.ToString(), this.channel_id.ToString(), this.category_id.ToString(), this.keywords, this.property, this.publish_type));
        }
        //批量移动
        protected void ddlMoveId_SelectedIndexChanged(object sender, EventArgs e)
        {
            ChkAdminLevel(this.nav_channel_name, XYEnums.ActionEnum.Edit.ToString()); //检查权限
            int sucCount = 0; //成功数量
            if (ddlMoveId.SelectedValue == "")
            {
                ddlMoveId.SelectedIndex = 0;
                JscriptMsg("请选择要移动的类别！", string.Empty);
                return;
            }
            BLL.article bll = new BLL.article();
            Repeater rptList = new Repeater();
            switch (this.prolistview)
            {
                case "Img":
                    rptList = this.rptList2;
                    break;
                default:
                    rptList = this.rptList1;
                    break;
            }
            for (int i = 0; i < rptList.Items.Count; i++)
            {
                int id = Convert.ToInt32(((HiddenField)rptList.Items[i].FindControl("hidId")).Value);
                CheckBox cb = (CheckBox)rptList.Items[i].FindControl("chkId");
                if (cb.Checked)
                {
                    sucCount++;
                    //bll.UpdateField(id, "category_id=" + ddlMoveId.SelectedValue);
                    bll.MoveArticle(id, int.Parse(ddlMoveId.SelectedValue));
                }
            }
            AddAdminLog(XYEnums.ActionEnum.Edit.ToString(), "批量移动到" + this.channel_name + "频道内容分类"); //记录日志
            JscriptMsg("批量移动成功" + sucCount + "条", Utils.CombUrlTxt("article_list.aspx", "site_id={0}&channel_id={1}&category_id={2}&keywords={3}&property={4}&publish_type={5}",
               this.site_id.ToString(), this.channel_id.ToString(), this.category_id.ToString(), this.keywords, this.property, this.publish_type));
        }

        //批量审核-状态：0正常（无需审核）1不显示3待审核4审核通过5审核不通过6退稿
        protected void btnAudit_Click(object sender, EventArgs e)
        {
            ChkAdminLevel(this.nav_channel_name, XYEnums.ActionEnum.Audit.ToString()); //检查权限
            string[] _aIds = null;
            string _comment = this.hidAuditComment.Value;
            string _isSave = this.hidIsSave.Value;
            string eventArgumentValue = Request.Params.Get("__EVENTARGUMENT");
            string eventArgumentText = "";
            switch (eventArgumentValue)
            {
                case "4":
                    eventArgumentText = "通过";
                    break;
                case "5":
                    eventArgumentText = "不通过";
                    break;
                case "6":
                    eventArgumentText = "退稿";
                    break;
            }

            if (!string.IsNullOrWhiteSpace(this.hidAIds.Value))
                _aIds = this.hidAIds.Value.Split(',');

            if (_aIds != null && _aIds.Length > 0)
            {
                BLL.article bll = new BLL.article();
                Model.article model = null;

                for (int i = 0, len = _aIds.Length; i < len; i++)
                {
                    int id = int.Parse(_aIds[i]);
                    model = bll.GetModel(id);
                    //状态0正常1不显示 6退稿 不参与审核
                    if (model != null && model.status >= 3 && model.status < 6)
                    {
                        bll.UpdateField(id, string.Format(" status={0}, audit_user_id={1},audit_user_name='{2}',audit_time='{3}',audit_comment='{4}' ", eventArgumentValue, GetAdminInfo().id, GetAdminInfo().user_name, DateTime.Now, _comment));
                        AddAdminLog(XYEnums.ActionEnum.Audit.ToString(), string.Format("审核内容：【{0}】{1}", eventArgumentText, model.title)); //记录日志
                    }
                }
                JscriptMsg("批量审核成功！", Request.Url.PathAndQuery);
                //保存到快速选择
                if (int.Parse(_isSave) == 1 && !string.IsNullOrWhiteSpace(_comment))
                {
                    BLL.audit_option bll_audit_option = new BLL.audit_option();
                    Model.audit_option model_audit_option = new Model.audit_option();
                    model_audit_option.user_id = GetAdminInfo().id;
                    model_audit_option.comment = _comment;
                    model_audit_option.update_time = DateTime.Now;
                    model_audit_option.sort_id = 99;
                    bll_audit_option.Add(model_audit_option);
                }
            }
            else
            {
                //请选择要操作的数据
                JscriptMsg("请选择要操作的数据！", "");
            }

            #region 旧方法（不使用）
            //BLL.article bll = new BLL.article();
            //Model.article model = null;
            //Repeater rptList = new Repeater();
            //switch (this.prolistview)
            //{
            //    case "Img":
            //        rptList = this.rptList2;
            //        break;
            //    default:
            //        rptList = this.rptList1;
            //        break;
            //}
            //for (int i = 0; i < rptList.Items.Count; i++)
            //{
            //    int id = Convert.ToInt32(((HiddenField)rptList.Items[i].FindControl("hidId")).Value);
            //    model = bll.GetModel(id);
            //    //状态0正常1不显示 6退稿 不参与审核
            //    if (model != null && model.status >= 3 && model.status < 6)
            //    {
            //        CheckBox cb = (CheckBox)rptList.Items[i].FindControl("chkId");
            //        if (cb.Checked)
            //        {
            //            bll.UpdateField(id, string.Format(" status={0}, audit_user_id={1},audit_user_name='{2}',audit_time='{3}' ", eventArgumentValue, GetAdminInfo().id, GetAdminInfo().user_name, DateTime.Now));
            //            AddAdminLog(XYEnums.ActionEnum.Audit.ToString(), string.Format("审核内容：【{0}】{1}", eventArgumentText, model.title)); //记录日志
            //        }
            //    }
            //}

            //JscriptMsg("批量操作成功！", Utils.CombUrlTxt("article_list.aspx", "site_id={0}&channel_id={1}&category_id={2}&keywords={3}&property={4}&publish_type={5}",
            //   this.site_id.ToString(), this.channel_id.ToString(), this.category_id.ToString(), this.keywords, this.property, this.publish_type));

            #endregion

        }

        //批量删除
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            ChkAdminLevel(this.nav_channel_name, XYEnums.ActionEnum.Delete.ToString()); //检查权限
            int sucCount = 0; //成功数量
            int errorCount = 0; //失败数量
            BLL.article bll = new BLL.article();
            Repeater rptList = new Repeater();
            switch (this.prolistview)
            {
                case "Img":
                    rptList = this.rptList2;
                    break;
                default:
                    rptList = this.rptList1;
                    break;
            }
            for (int i = 0; i < rptList.Items.Count; i++)
            {
                int id = Convert.ToInt32(((HiddenField)rptList.Items[i].FindControl("hidId")).Value);
                CheckBox cb = (CheckBox)rptList.Items[i].FindControl("chkId");
                if (cb.Checked)
                {
                    if (bll.Delete(id))
                    {
                        sucCount++;
                    }
                    else
                    {
                        errorCount++;
                    }
                }
            }
            AddAdminLog(XYEnums.ActionEnum.Delete.ToString(), "删除" + this.channel_name + "频道内容成功" + sucCount + "条，失败" + errorCount + "条"); //记录日志
            JscriptMsg("删除成功" + sucCount + "条，失败" + errorCount + "条！", Utils.CombUrlTxt("article_list.aspx", "site_id={0}&channel_id={1}&category_id={2}&keywords={3}&property={4}&publish_type={5}",
               this.site_id.ToString(), this.channel_id.ToString(), this.category_id.ToString(), this.keywords, this.property, this.publish_type));
        }

    }
}