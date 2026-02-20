using System;
using System.Text;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using XYcms.Common;

namespace XYcms.Web.admin.manager
{
    public partial class manager_list : Web.UI.ManagePage
    {
        protected int totalCount;
        protected int page;
        protected int pageSize;
        Model.manager model;

        protected string keywords = string.Empty;
        protected string roleType = string.Empty;
        protected string roleId = string.Empty;
        protected int site_id=0;

        protected void Page_Load(object sender, EventArgs e)
        {
            model = GetAdminInfo();//取得当前管理员信息
            this.keywords = XYRequest.GetQueryString("keywords");
            this.roleType = XYRequest.GetQueryString("roleType");
            this.roleId = XYRequest.GetQueryString("roleId");
            this.site_id = XYRequest.GetQueryInt("site_id");

            this.pageSize = GetPageSize(10); //每页数量
            if (!Page.IsPostBack)
            {
                ChkAdminLevel("manager_list", XYEnums.ActionEnum.View.ToString()); //检查权限
                SitesBind();
                RoleTypeBind();
                RoleBind();

                if (string.IsNullOrWhiteSpace(_UserSiteIds))
                    RptBind("role_type>=" + model.role_type + CombSqlTxt(site_id,roleType, roleId, keywords), "add_time desc,id desc");
                else
                    RptBind("role_type>=" + model.role_type + " and charindex(','+site_ids+',','," + _UserSiteIds + ",')>0" + CombSqlTxt(site_id,roleType, roleId, keywords), "add_time desc,id desc");
            }
        }

        #region 绑定站点=================================
        private void SitesBind()
        {
            BLL.sites bll = new BLL.sites();
            DataTable dt = bll.GetList(0, _strIdInListWhere, "sort_id asc,id desc").Tables[0];

            this.ddlSites.Items.Clear();

            this.ddlSites.Items.Add(new ListItem("所有站点", "0"));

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

            this.ddlSites.SelectedValue = site_id.ToString();

        }
        #endregion

        #region 角色类型=================================
        private void RoleTypeBind()
        {
            ddlRoleType.Items.Clear();
            BLL.zd_value bll = new BLL.zd_value();
            this.ddlRoleType.DataSource = bll.GetList($" zd_code >={model.role_type} and type_id=(select id from xy_zd_type where call_index='RoleType')");
            this.ddlRoleType.DataTextField = "zd_name";
            this.ddlRoleType.DataValueField = "zd_code";
            this.ddlRoleType.DataBind();

            ddlRoleType.Items.Insert(0, new ListItem("所有类型...", ""));
        }
        #endregion

        #region 角色=================================
        private void RoleBind()
        {
            BLL.manager_role bll = new BLL.manager_role();
            DataTable dt = bll.GetList($" role_type>={model.role_type} ").Tables[0];

            this.ddlRole.Items.Clear();
            this.ddlRole.Items.Add(new ListItem("所有角色...", ""));

            foreach (DataRow dr in dt.Rows)
            {
                ddlRole.Items.Add(new ListItem(dr["role_name"].ToString() + $"({dr["role_type_name"].ToString()})", dr["id"].ToString()));
            }
        }
        #endregion

        #region 数据绑定=================================
        private void RptBind(string _strWhere, string _orderby)
        {
            this.page = XYRequest.GetQueryInt("page", 1);
            this.txtKeywords.Text = this.keywords;
            this.ddlRoleType.SelectedValue = this.roleType.ToString();
            this.ddlRole.SelectedValue = this.roleId.ToString();

            BLL.manager bll = new BLL.manager();
            this.rptList.DataSource = bll.GetList(this.pageSize, this.page, _strWhere, _orderby, out this.totalCount);
            this.rptList.DataBind();

            //绑定页码
            txtPageNum.Text = this.pageSize.ToString();
            string pageUrl = Utils.CombUrlTxt("manager_list.aspx", "roleType={0}&roleId={1}&keywords={2}&page={3}", this.roleType, this.roleId, this.keywords, "__id__");
            PageContent.InnerHtml = Utils.OutPageList(this.pageSize, this.page, this.totalCount, pageUrl, 8);
        }
        #endregion

        #region 组合SQL查询语句==========================
        protected string CombSqlTxt(int site_id,string roleType, string roleId, string _keywords)
        {
            StringBuilder strTemp = new StringBuilder();
            _keywords = _keywords.Replace("'", "");
            if (site_id>0)
            {
                strTemp.Append($" and charindex(',{site_id},',','+site_ids+',')>0 ");
            }
            if (!string.IsNullOrEmpty(roleType))
            {
                strTemp.Append($" and role_type={roleType} ");
            }
            if (!string.IsNullOrEmpty(roleId))
            {
                strTemp.Append($" and role_id={roleId} ");
            }
            if (!string.IsNullOrEmpty(_keywords))
            {
                strTemp.Append(" and (user_name like  '%" + _keywords + "%' or real_name like '%" + _keywords + "%' or email like '%" + _keywords + "%')");
            }

            return strTemp.ToString();
        }
        #endregion

        #region 返回每页数量=============================
        private int GetPageSize(int _default_size)
        {
            int _pagesize;
            if (int.TryParse(Utils.CookieGet("manager_page_size", "XYcmsPage"), out _pagesize))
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
            Response.Redirect(Utils.CombUrlTxt("manager_list.aspx", "roleType={0}&roleId={1}&keywords={2}", this.roleType, this.roleId, this.txtKeywords.Text));
        }

        //设置分页数量
        protected void txtPageNum_TextChanged(object sender, EventArgs e)
        {
            int _pagesize;
            if (int.TryParse(txtPageNum.Text.Trim(), out _pagesize))
            {
                if (_pagesize > 0)
                {
                    Utils.CookieWrite("manager_page_size", "XYcmsPage", _pagesize.ToString(), 14400);
                }
            }
            Response.Redirect(Utils.CombUrlTxt("manager_list.aspx", "roleType={0}&roleId={1}&keywords={2}", this.roleType, this.roleId, this.keywords));
        }

        //批量删除
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            ChkAdminLevel("manager_list", XYEnums.ActionEnum.Delete.ToString()); //检查权限
            int sucCount = 0;
            int errorCount = 0;
            BLL.manager bll = new BLL.manager();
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
            AddAdminLog(XYEnums.ActionEnum.Delete.ToString(), "删除管理员" + sucCount + "条，失败" + errorCount + "条"); //记录日志
            JscriptMsg("删除成功" + sucCount + "条，失败" + errorCount + "条！", Utils.CombUrlTxt("manager_list.aspx", "roleType={0}&roleId={1}&keywords={2}", this.roleType, this.roleId, this.keywords));
        }

        //栏目权限开关
        protected void rptList_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int _user_id = int.Parse(e.CommandArgument.ToString());
            if (e.CommandName == "column_auth")
            {
                BLL.manager bll = new BLL.manager();
                if (bll.SetColumnAuth(_user_id))
                {
                    JscriptMsg("操作成功！", Utils.CombUrlTxt("manager_list.aspx", "roleType={0}&roleId={1}&keywords={2}", this.roleType, this.roleId, this.keywords));
                    //更新用户信息缓存
                    //Session[XYKeys.SESSION_ADMIN_INFO] = bll.GetModel(_user_id);
                }
                else
                    JscriptMsg("操作失败！", Utils.CombUrlTxt("manager_list.aspx", "roleType={0}&roleId={1}&keywords={2}", this.roleType, this.roleId, this.keywords));
            }
        }

        //筛选站点
        protected void ddlSites_SelectedIndexChanged(object sender, EventArgs e)
        {
            Response.Redirect(Utils.CombUrlTxt("manager_list.aspx", "site_id={0}&roleType={1}&roleId={2}&keywords={3}", this.ddlSites.SelectedValue, this.roleType, this.roleId, this.keywords));
        }
        protected void ddlRoleType_SelectedIndexChanged(object sender, EventArgs e)
        {
            Response.Redirect(Utils.CombUrlTxt("manager_list.aspx", "site_id={0}&roleType={1}&roleId={2}&keywords={3}", this.site_id.ToString(), this.ddlRoleType.SelectedValue, this.roleId, this.keywords));
        }

        protected void ddlRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            Response.Redirect(Utils.CombUrlTxt("manager_list.aspx", "site_id={0}&roleType={1}&roleId={2}&keywords={3}", this.site_id.ToString(), this.roleType, this.ddlRole.SelectedValue, this.keywords));
        }
    }
}