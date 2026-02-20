using System;
using System.Text;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using XYcms.Common;
using System.Data;
using System.Collections;
using Codeplex.Data;
using Newtonsoft.Json;

namespace XYcms.Web.admin.weixin
{
    public partial class user_list : Web.UI.ManagePage
    {
        protected int totalCount;
        protected int page;
        protected int pageSize;

        private int id = 0; //公众账户ID

        protected string keywords = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            this.keywords = XYRequest.GetQueryString("keywords");

            this.pageSize = GetPageSize(10); //每页数量
            if (!Page.IsPostBack)
            {
                ChkAdminLevel("weixin_account_manage", XYEnums.ActionEnum.View.ToString()); //检查权限

                TreeBind(); //绑定公众账户

                this.id = int.Parse(this.ddlAccountId.SelectedValue);
                this.id = 2;
                string _strWhere = "  id>0  " + CombSqlTxt(this.keywords);
                if (!string.IsNullOrWhiteSpace(_strSiteIdInListWhere))
                    _strWhere = _strWhere + " and " + _strSiteIdInListWhere;

                RptBind(_strWhere, "sort_id asc,id desc");
            }
        }

        #region 绑定公众账户=============================
        private void TreeBind()
        {
            BLL.weixin_account bll = new BLL.weixin_account();
            DataTable dt = bll.GetList(0, _strSiteIdInListWhere, "sort_id asc,id desc").Tables[0];

            this.ddlAccountId.Items.Clear();
            //this.ddlAccountId.Items.Add(new ListItem("请选择公众账户", ""));
            foreach (DataRow dr in dt.Rows)
            {
                this.ddlAccountId.Items.Add(new ListItem(dr["name"].ToString(), dr["id"].ToString()));
            }
        }
        #endregion
        #region 数据绑定=================================
        private void RptBind(string _strWhere, string _orderby)
        {
            //this.page = XYRequest.GetQueryInt("page", 1);
            //this.txtKeywords.Text = this.keywords;
            //BLL.weixin_account bll = new BLL.weixin_account();
            //this.rptList.DataSource = bll.GetList(this.pageSize, this.page, _strWhere, _orderby, out this.totalCount);
            //this.rptList.DataBind();

            ////绑定页码
            //txtPageNum.Text = this.pageSize.ToString();
            //string pageUrl = Utils.CombUrlTxt("account_list.aspx", "keywords={0}&page={1}", this.keywords, "__id__");
            //PageContent.InnerHtml = Utils.OutPageList(this.pageSize, this.page, this.totalCount, pageUrl, 8);



            //CRMComm cpp = new CRMComm(); //获取AccessToKen类
            //string error = string.Empty;
            //string accessToken = cpp.GetAccessToken(this.id, out error);

            //if (!string.IsNullOrEmpty(error))
            //{
            //    JscriptMsg(error, string.Empty);
            //    return;
            //}

            //dynamic result = UserAdminAPI.GetSubscribes(accessToken, "");
            //string[] openids = (string[])result.data.openid;

            ////建立表数据
            //DataTable dt = new DataTable();
            //DataRow dr;
            ////建立Column例，可以指明例的类型,这里用的是默认的string
            //dt.Columns.Add(new DataColumn("openid"));
            //for (int i = 0; i < openids.Length; i++)
            //{
            //    dr = dt.NewRow();
            //    dr[0] = openids[0];
            //    dt.Rows.Add(dr);
            //}


            //this.rptList.DataSource = dt;
            //this.rptList.DataBind();

        }
        protected void rptList_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            //BLL.sites bll = new BLL.sites();
            //Model.sites model = new Model.sites();
            //if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            //{
            //    HiddenField hidOpenid = (HiddenField)e.Item.FindControl("hidOpenid");
            //    Label lblnickname = (Label)e.Item.FindControl("lblnickname");
            //    Label lblsex = (Label)e.Item.FindControl("lblsex");
            //    Label lblprovince = (Label)e.Item.FindControl("lblprovince");
            //    Label lblcity = (Label)e.Item.FindControl("lblcity");
            //    Label lblgroupid = (Label)e.Item.FindControl("lblgroupid");
            //    Label lblremark = (Label)e.Item.FindControl("lblremark");
            //    Label lblsubscribe_time = (Label)e.Item.FindControl("lblsubscribe_time");
            //    Image imgheadimgurl = (Image)e.Item.FindControl("imgheadimgurl");


            //    CRMComm cpp = new CRMComm(); //获取AccessToKen类
            //    string error = string.Empty;
            //    string accessToken = cpp.GetAccessToken(this.id, out error);

            //    if (!string.IsNullOrEmpty(error))
            //    {
            //        JscriptMsg(error, string.Empty);
            //        return;
            //    }
            //    dynamic result = UserAdminAPI.GetInfo(accessToken, hidOpenid.Value);
            //    lblnickname.Text = result.nickname;
            //    lblsex.Text = Convert.ToString(result.sex);
            //    lblprovince.Text = result.province;
            //    lblcity.Text = result.city;
            //    lblgroupid.Text = Convert.ToString(result.groupid);
            //    lblremark.Text = result.remark;
            //    lblsubscribe_time.Text = GetTime(Convert.ToString(result.subscribe_time)).ToString();
            //    imgheadimgurl.ImageUrl = result.headimgurl;

            //}
        }
        #endregion
        /// 时间戳转为C#格式时间
        /// </summary>
        /// <param name=”timeStamp”></param>
        /// <returns></returns>
        private DateTime GetTime(string timeStamp)
        {
            DateTime dtStart = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
            long lTime = long.Parse(timeStamp + "0000000");
            TimeSpan toNow = new TimeSpan(lTime); return dtStart.Add(toNow);
        }
        #region 组合SQL查询语句==========================
        protected string CombSqlTxt(string _keywords)
        {
            StringBuilder strTemp = new StringBuilder();
            _keywords = _keywords.Replace("'", "");
            if (!string.IsNullOrEmpty(_keywords))
            {
                strTemp.Append(" and (name like  '%" + _keywords + "%' or wxcode like '%" + _keywords + "%')");
            }
            return strTemp.ToString();
        }
        #endregion

        #region 返回每页数量=============================
        private int GetPageSize(int _default_size)
        {
            int _pagesize;
            if (int.TryParse(Utils.GetCookie("weixin_account_page_size", "XYcmsPage"), out _pagesize))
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
            Response.Redirect(Utils.CombUrlTxt("account_list.aspx", "keywords={0}", txtKeywords.Text));
        }

        //设置分页数量
        protected void txtPageNum_TextChanged(object sender, EventArgs e)
        {
            int _pagesize;
            if (int.TryParse(txtPageNum.Text.Trim(), out _pagesize))
            {
                if (_pagesize > 0)
                {
                    Utils.WriteCookie("weixin_account_page_size", "XYcmsPage", _pagesize.ToString(), 14400);
                }
            }
            Response.Redirect(Utils.CombUrlTxt("account_list.aspx", "keywords={0}", this.keywords));
        }

        //保存排序
        protected void btnSave_Click(object sender, EventArgs e)
        {
            ChkAdminLevel("weixin_account_manage", XYEnums.ActionEnum.Edit.ToString()); //检查权限
            BLL.weixin_account bll = new BLL.weixin_account();
            for (int i = 0; i < rptList.Items.Count; i++)
            {
                int id = Convert.ToInt32(((HiddenField)rptList.Items[i].FindControl("hidId")).Value);
                int sortId;
                if (!int.TryParse(((TextBox)rptList.Items[i].FindControl("txtSortId")).Text.Trim(), out sortId))
                {
                    sortId = 99;
                }
                bll.UpdateField(id, "sort_id=" + sortId);
            }
            AddAdminLog(XYEnums.ActionEnum.Edit.ToString(), "保存公众账户排序"); //记录日志
            JscriptMsg("保存排序成功！", Utils.CombUrlTxt("account_list.aspx", "keywords={0}", this.keywords));
        }

        protected void ddlAccountId_SelectedIndexChanged(object sender, EventArgs e)
        {
            Response.Redirect(Utils.CombUrlTxt("user_list.aspx", "id={0}", ddlAccountId.SelectedValue));
        }
        //批量删除
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            ChkAdminLevel("weixin_account_manage", XYEnums.ActionEnum.Delete.ToString()); //检查权限
            int sucCount = 0;
            int errorCount = 0;
            BLL.weixin_account bll = new BLL.weixin_account();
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
            AddAdminLog(XYEnums.ActionEnum.Delete.ToString(), "删除微信公众平台成功" + sucCount + "条，失败" + errorCount + "条"); //记录日志
            JscriptMsg("删除成功" + sucCount + "条，失败" + errorCount + "条！", Utils.CombUrlTxt("account_list.aspx", "keywords={0}", this.keywords));
        }



    }
}