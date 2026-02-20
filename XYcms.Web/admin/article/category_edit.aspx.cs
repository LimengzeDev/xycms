using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using XYcms.Common;

namespace XYcms.Web.admin.article
{
    public partial class category_edit : Web.UI.ManagePage
    {
        private string action = XYEnums.ActionEnum.Add.ToString(); //操作类型
        protected int site_id;
        protected int channel_id;
        protected string channel_name = string.Empty; //频道名称
        protected string nav_channel_name = string.Empty;//导航名称
        private int id = 0;


        BLL.sites bll_sites = new BLL.sites();

        protected void Page_Load(object sender, EventArgs e)
        {
            string _action = XYRequest.GetQueryString("action");
            this.channel_id = XYRequest.GetQueryInt("channel_id");
            this.site_id = XYRequest.GetQueryInt("site_id");
            this.id = XYRequest.GetQueryInt("id");

            siteConfig = bll_sites.GetModelCache(this.site_id);//当前站点的信息

            //检查栏目数据权限
            ChkUserColumnAuth();


            if (this.site_id == 0)
            {
                JscriptMsg("站点参数不正确！", "back");
                return;
            }
            if (this.channel_id == 0)
            {
                JscriptMsg("频道参数不正确！", "back");
                return;
            }
            this.channel_name = new BLL.channel().GetChannelName(this.channel_id); //取得频道名称
            this.nav_channel_name = string.Format("channel_{0}_{1}_category", this.site_id, this.channel_name); //取得导航名称

            if (!string.IsNullOrEmpty(_action) && _action == XYEnums.ActionEnum.Edit.ToString())
            {
                //检查栏目数据权限
                if (user_enabled_column_auth && !("," + user_column_auth + ",").Contains("," + id.ToString() + ","))
                {
                    JscriptMsg("没有权限！", "back");
                    return;
                }

                this.action = XYEnums.ActionEnum.Edit.ToString();//修改类型
                if (this.id == 0)
                {
                    JscriptMsg("传输参数不正确！", "back");
                    return;
                }
                if (!new BLL.article_category().Exists(this.id))
                {
                    JscriptMsg("类别不存在或已被删除！", "back");
                    return;
                }
            }


            if (!Page.IsPostBack)
            {
                ChkAdminLevel(this.nav_channel_name, XYEnums.ActionEnum.View.ToString()); //检查权限
                TreeBind(this.channel_id); //绑定类别
                if (action == XYEnums.ActionEnum.Edit.ToString()) //修改
                {
                    ShowInfo(this.id);
                }
                else
                {
                    if (this.id > 0)
                    {
                        this.ddlParentId.SelectedValue = this.id.ToString();
                    }
                }
            }
        }

        #region 绑定类别=================================
        private void TreeBind(int _channel_id)
        {
            BLL.article_category bll = new BLL.article_category();
            string strWhere = "";
            if (user_enabled_column_auth)
                strWhere = string.Format(" id in ({0}) ", user_column_auth);
            DataTable dt = bll.GetList(strWhere, 0, _channel_id);

            this.ddlParentId.Items.Clear();
            this.ddlParentId.Items.Add(new ListItem("无父级分类", "0"));
            foreach (DataRow dr in dt.Rows)
            {
                string Id = dr["id"].ToString();
                int ClassLayer = int.Parse(dr["class_layer"].ToString());
                string Title = dr["title"].ToString().Trim();

                if (ClassLayer == 1)
                {
                    this.ddlParentId.Items.Add(new ListItem(Title, Id));
                }
                else
                {
                    Title = "├ " + Title;
                    Title = Utils.StringOfChar(ClassLayer - 1, "　") + Title;
                    this.ddlParentId.Items.Add(new ListItem(Title, Id));
                }
            }
        }
        #endregion

        #region 赋值操作=================================
        private void ShowInfo(int _id)
        {
            BLL.article_category bll = new BLL.article_category();
            Model.article_category model = bll.GetModel(_id);

            ddlParentId.SelectedValue = model.parent_id.ToString();
            txtCallIndex.Text = model.call_index;
            this.hid_old_CallIndex.Value = model.call_index;
            txtTitle.Text = model.title;
            rblnav.SelectedValue = model.is_nav.ToString();
            rblaudit.SelectedValue = model.is_audit.ToString();
            rbllimituser.SelectedValue = model.is_limit_user.ToString();
            rblspc.SelectedValue = model.is_spc.ToString();
            txtSortId.Text = model.sort_id.ToString();
            txtSeoTitle.Text = model.seo_title;
            txtSeoKeywords.Text = model.seo_keywords;
            txtSeoDescription.Text = model.seo_description;
            txtLinkUrl.Text = model.link_url;
            txtImgUrl.Text = model.img_url;
            txtContent.Value = model.content;
        }
        #endregion

        #region 增加操作=================================
        private bool DoAdd()
        {
            try
            {
                Model.article_category model = new Model.article_category();
                BLL.article_category bll = new BLL.article_category();
                model.channel_id = this.channel_id;
                model.call_index = txtCallIndex.Text.Trim();
                model.title = txtTitle.Text.Trim();
                model.parent_id = int.Parse(ddlParentId.SelectedValue);
                model.sort_id = int.Parse(txtSortId.Text.Trim());
                model.is_nav = Utils.StrToInt(rblnav.SelectedValue, 0);
                model.is_audit = Utils.StrToInt(rblaudit.SelectedValue, 0);
                model.is_limit_user = Utils.StrToInt(rbllimituser.SelectedValue, 1);
                model.is_spc = Utils.StrToInt(rblspc.SelectedValue, 0);

                model.seo_title = txtSeoTitle.Text;
                model.seo_keywords = txtSeoKeywords.Text;
                model.seo_description = txtSeoDescription.Text;
                model.link_url = txtLinkUrl.Text.Trim();
                model.img_url = txtImgUrl.Text.Trim();
                model.content = bll_sites.FilterSensitiveWords(siteConfig, txtContent.Value, "1");
                model.site_id = this.site_id;
                model.add_time = DateTime.Now;
                model.add_user_id=GetAdminInfo().id;
                model.last_update_time = DateTime.Now;
                model.last_update_user_id= GetAdminInfo().id;

                if (bll.Add(model) > 0)
                {
                    AddAdminLog(XYEnums.ActionEnum.Add.ToString(), "站点ID:" + this.site_id + "添加" + this.channel_name + "频道栏目分类:" + model.title); //记录日志
                    return true;
                }
            }
            catch
            {
                return false;
            }
            return false;
        }
        #endregion

        #region 修改操作=================================
        private bool DoEdit(int _id)
        {
            try
            {
                BLL.article_category bll = new BLL.article_category();
                Model.article_category model = bll.GetModel(_id);

                int parentId = int.Parse(ddlParentId.SelectedValue);
                model.channel_id = this.channel_id;
                model.call_index = txtCallIndex.Text.Trim();
                model.title = txtTitle.Text.Trim();
                //如果选择的父ID不是自己,则更改
                if (parentId != model.id)
                {
                    model.parent_id = parentId;
                }
                model.sort_id = int.Parse(txtSortId.Text.Trim());
                model.is_nav = Utils.StrToInt(rblnav.SelectedValue, 0);
                model.is_audit = Utils.StrToInt(rblaudit.SelectedValue, 0);
                model.is_limit_user = Utils.StrToInt(rbllimituser.SelectedValue, 1);
                model.is_spc = Utils.StrToInt(rblspc.SelectedValue, 0);

                model.seo_title = txtSeoTitle.Text;
                model.seo_keywords = txtSeoKeywords.Text;
                model.seo_description = txtSeoDescription.Text;
                model.link_url = txtLinkUrl.Text.Trim();
                model.img_url = txtImgUrl.Text.Trim();
                model.content = bll_sites.FilterSensitiveWords(siteConfig, txtContent.Value, "1");
                model.last_update_user_id = GetAdminInfo().id;
                model.last_update_time = DateTime.Now;

                if (bll.Update(model))
                {
                    AddAdminLog(XYEnums.ActionEnum.Edit.ToString(), "站点ID:" + this.site_id + "修改" + this.channel_name + "频道栏目分类:" + model.title); //记录日志
                    return true;
                }
            }
            catch
            {
                return false;
            }
            return false;
        }
        #endregion

        //保存类别
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (action == XYEnums.ActionEnum.Edit.ToString()) //修改
            {
                ChkAdminLevel(this.nav_channel_name, XYEnums.ActionEnum.Edit.ToString()); //检查权限
                if (!DoEdit(this.id))
                {

                    JscriptMsg("保存过程中发生错误！", "");
                    return;
                }
                JscriptMsg("修改类别成功！", "category_list.aspx?site_id=" + site_id + "&channel_id=" + channel_id);
            }
            else //添加
            {
                ChkAdminLevel(this.nav_channel_name, XYEnums.ActionEnum.Add.ToString()); //检查权限
                if (!DoAdd())
                {
                    JscriptMsg("保存过程中发生错误！", "");
                    return;
                }
                JscriptMsg("添加类别成功！", "category_list.aspx?site_id=" + site_id + "&channel_id=" + channel_id);
            }
        }

    }
}