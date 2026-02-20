using System;
using System.Text;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using XYcms.Common;

namespace XYcms.Web.admin.settings
{
    public partial class url_rewrite_edit : Web.UI.ManagePage
    {
        private string action = XYEnums.ActionEnum.Add.ToString(); //操作类型
        protected int backn = -1;
        private int id = 0;
        protected int site_id;

        protected void Page_Load(object sender, EventArgs e)
        {
            string _action = XYRequest.GetQueryString("action");
            this.site_id = XYRequest.GetQueryInt("site_id");

            this.backn = Utils.StrToInt(this.hidBackN.Value, -1);

            if (this.site_id == 0)
            {
                //JscriptMsg("站点参数不正确！", "back");
                //return;
            }
            if (!string.IsNullOrEmpty(_action) && _action == XYEnums.ActionEnum.Edit.ToString())
            {
                this.action = XYEnums.ActionEnum.Edit.ToString();//修改类型
                this.id = XYRequest.GetQueryInt("id");

                if (this.id == 0)
                {
                    JscriptMsg("传输参数不正确！", "back");
                    return;
                }
            }
            if (!Page.IsPostBack)
            {
                ChkAdminLevel("sys_url_rewrite", XYEnums.ActionEnum.View.ToString()); //检查权限
                SitesBind(); //绑定站点
                TreeBind(); //绑定频道
                if (action == XYEnums.ActionEnum.Edit.ToString()) //修改
                {
                    ShowInfo(id);
                }
                else
                {
                    //txtName.Attributes.Add("ajaxurl", "../../tools/admin_ajax.ashx?action=urlrewrite_name_validate");
                }
            }
        }
        #region 绑定站点=================================
        private void SitesBind()
        {
            BLL.sites bll = new BLL.sites();
            DataTable dt = bll.GetList(0, _strIdInListWhere, "sort_id asc,id desc").Tables[0];

            this.ddlSites.Items.Clear();
            this.ddlSites.Items.Add(new ListItem("公共URL", "0"));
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
            if (!string.IsNullOrWhiteSpace(site_id.ToString()))
                this.ddlSites.SelectedValue = site_id.ToString();
        }
        #endregion

        #region 绑定频道=================================

        protected void ddlSites_SelectedIndexChanged(object sender, EventArgs e)
        {
            backn--;
            this.hidBackN.Value = backn.ToString();
            TreeBind(); //绑定频道
        }

        private void TreeBind()
        {
            BLL.channel bll = new BLL.channel();
            DataTable dt = bll.GetList(0, " site_id=" + this.ddlSites.SelectedValue, "sort_id asc,id desc").Tables[0];

            this.ddlChannel.Items.Clear();
            this.ddlChannel.Items.Add(new ListItem("不属于频道", "0"));
            foreach (DataRow dr in dt.Rows)
            {
                this.ddlChannel.Items.Add(new ListItem(dr["title"].ToString(), dr["id"].ToString()));
            }
        }

        //页面类型选项变化事件
        protected void ddlType_SelectedIndexChanged(object sender, EventArgs e)
        {
            backn--;
            this.hidBackN.Value = backn.ToString();
            this.txtInherit.Text = CodeTable.GetInherit(this.ddlType.SelectedValue);
        }
        #endregion

        #region 赋值操作=================================
        private void ShowInfo(int _id)
        {
            BLL.url_config bll = new BLL.url_config();
            Model.url_config model = bll.GetModel(_id);

            txtName.Text = model.name;
            //txtName.ReadOnly = true;
            this.hid_old_name.Value = model.name;
            this.ddlSites.SelectedValue = model.site_id.ToString();

            //this.ddlSites_SelectedIndexChanged(this, null);
            TreeBind(); //绑定频道

            ddlType.SelectedValue = model.type;
            ddlChannel.SelectedValue = model.channel_id.ToString();
            txtPage.Text = model.page;
            txtInherit.Text = model.inherit;
            txtTemplet.Text = model.templet;
            txtPageSize.Text = model.pagesize.ToString();


            //绑定URL配置列表
            BLL.url_param bll_url_param = new BLL.url_param();
            rptList.DataSource = bll_url_param.GetList(string.Format("config_id={0}", _id));
            rptList.DataBind();
        }
        #endregion

        #region 增加操作=================================
        private bool DoAdd()
        {
            BLL.url_config bll = new BLL.url_config();
            Model.url_config model = new Model.url_config();

            int _site_id = Utils.StrToInt(ddlSites.SelectedValue, 0);

            model.site_id = _site_id;
            model.name = txtName.Text.Trim();
            model.type = ddlType.SelectedValue;
            model.channel_id = int.Parse(ddlChannel.SelectedValue);
            model.page = txtPage.Text.Trim();
            model.inherit = txtInherit.Text.Trim();
            model.templet = txtTemplet.Text.Trim();
            if (!string.IsNullOrEmpty(txtPageSize.Text.Trim()))
            {
                model.pagesize = int.Parse(txtPageSize.Text.Trim());
            }
            //添加URL重写节点
            //List<Model.url_rewrite_item> items = new List<Model.url_rewrite_item>();
            //string[] idArr = Request.Form.GetValues("id");
            //string[] itemPathArr = Request.Form.GetValues("itemPath");
            //string[] itemPatternArr = Request.Form.GetValues("itemPattern");
            //string[] itemQuerystringArr = Request.Form.GetValues("itemQuerystring");
            //if (itemPathArr != null && itemPatternArr != null && itemQuerystringArr != null)
            //{
            //    for (int i = 0; i < itemPathArr.Length; i++)
            //    {
            //        items.Add(new Model.url_rewrite_item { path = itemPathArr[i], pattern = itemPatternArr[i], querystring = itemQuerystringArr[i] });
            //    }
            //}
            //model.url_rewrite_items = items;

            //添加URL重写节点
            List<Model.url_param> itemLs = new List<Model.url_param>();
            BLL.url_param bll_url_param = new BLL.url_param();
            string[] itemPathArr = Request.Form.GetValues("itemPath");
            string[] itemPatternArr = Request.Form.GetValues("itemPattern");
            string[] itemQuerystringArr = Request.Form.GetValues("itemQuerystring");
            if (itemPathArr != null && itemPatternArr != null && itemQuerystringArr != null)
            {
                for (int i = 0; i < itemPathArr.Length; i++)
                {
                    itemLs.Add(new Model.url_param { path = itemPathArr[i], pattern = itemPatternArr[i], querystring = itemQuerystringArr[i] });
                }
            }
            model.url_param = itemLs;

            int _config_id = bll.Add(model);
            if (_config_id > 0)
            {
                AddAdminLog(XYEnums.ActionEnum.Add.ToString(), "添加URL配置信息:" + model.name); //记录日志
                return true;
            }
            return false;
        }
        #endregion

        #region 修改操作=================================
        private bool DoEdit(int _id)
        {
            BLL.url_config bll = new BLL.url_config();
            Model.url_config model = bll.GetModel(_id);

            int _site_id = Utils.StrToInt(ddlSites.SelectedValue, 0);
            model.site_id = _site_id;
            model.name = txtName.Text.Trim();
            model.type = ddlType.SelectedValue;
            model.channel_id = int.Parse(ddlChannel.SelectedValue);
            model.page = txtPage.Text.Trim();
            model.inherit = txtInherit.Text.Trim();
            model.templet = txtTemplet.Text.Trim();
            if (!string.IsNullOrEmpty(txtPageSize.Text.Trim()))
            {
                model.pagesize = int.Parse(txtPageSize.Text.Trim());
            }
            //添加URL重写节点
            //List<Model.url_rewrite_item> items = new List<Model.url_rewrite_item>();
            //string[] itemPathArr = Request.Form.GetValues("itemPath");
            //string[] itemPatternArr = Request.Form.GetValues("itemPattern");
            //string[] itemQuerystringArr = Request.Form.GetValues("itemQuerystring");
            //if (itemPathArr != null && itemPatternArr != null && itemQuerystringArr != null)
            //{
            //    for (int i = 0; i < itemPathArr.Length; i++)
            //    {
            //        items.Add(new Model.url_rewrite_item { path = itemPathArr[i], pattern = itemPatternArr[i], querystring = itemQuerystringArr[i] });
            //    }
            //}
            //model.url_rewrite_items = items;


            if (bll.Update(model))
            {
                BLL.url_param bll_url_param = new BLL.url_param();
                //先删除URL重写节点(site_id为修改前的)
                bll_url_param.Delete(this.site_id, _id);

                //添加URL重写节点 
                string[] itemPathArr = Request.Form.GetValues("itemPath");
                string[] itemPatternArr = Request.Form.GetValues("itemPattern");
                string[] itemQuerystringArr = Request.Form.GetValues("itemQuerystring");
                if (itemPathArr != null && itemPatternArr != null && itemQuerystringArr != null)
                {
                    for (int i = 0; i < itemPathArr.Length; i++)
                    {
                        bll_url_param.Add(new Model.url_param { site_id = model.site_id, channel_id = model.channel_id, config_id = _id, path = itemPathArr[i], pattern = itemPatternArr[i], querystring = itemQuerystringArr[i] });
                    }
                }
                AddAdminLog(XYEnums.ActionEnum.Edit.ToString(), "修改URL配置信息:" + model.name); //记录日志
                return true;
            }
            return false;
        }
        #endregion

        //保存
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            //清除缓存
            int _site_id = Utils.StrToInt(ddlSites.SelectedValue, 0);
            CacheHelper.Remove(XYKeys.CACHE_SITE_HTTP_MODULE_F(_site_id));
            CacheHelper.Remove(XYKeys.CACHE_SITE_URLS_F(_site_id));
            CacheHelper.Remove(XYKeys.CACHE_SITE_URLS_LIST_F(_site_id));

            if (action == XYEnums.ActionEnum.Edit.ToString()) //修改
            {
                ChkAdminLevel("sys_url_rewrite", XYEnums.ActionEnum.Edit.ToString()); //检查权限
                if (!DoEdit(this.id))
                {
                    JscriptMsg("保存过程中发生错误！", "");
                    return;
                }

                //JscriptMsg("修改配置成功！", "url_rewrite_list.aspx?siteId=" + site_id);
                JscriptMsg("修改配置成功！", $"go({backn - 1})");
            }
            else //添加
            {
                ChkAdminLevel("sys_url_rewrite", XYEnums.ActionEnum.Add.ToString()); //检查权限
                if (!DoAdd())
                {
                    JscriptMsg("保存过程中发生错误！", "");
                    return;
                }
                //JscriptMsg("添加配置成功！", "url_rewrite_list.aspx?siteId="+site_id);
                JscriptMsg("添加配置成功！", $"go({backn - 1})");
            }
        }

    }
}