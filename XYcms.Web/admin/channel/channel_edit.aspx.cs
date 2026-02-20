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
    public partial class channel_edit : Web.UI.ManagePage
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
                if (!new BLL.channel().Exists(this.id))
                {
                    JscriptMsg("记录不存在或已删除！", "back");
                    return;
                }
            }
            if (!Page.IsPostBack)
            {
                ChkAdminLevel("sys_channel_manage", XYEnums.ActionEnum.View.ToString()); //检查权限
                SitesBind(); //绑定站点
                FieldBind(); //绑定扩展字段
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

        #region 返回页面的类型===========================
        protected string GetPageTypeTxt(string type_name)
        {
            string result = "";
            switch (type_name)
            {
                case "channel":
                    result = "频道首页";
                    break;
                case "category":
                    result = "栏目页";
                    break;
                case "list":
                    result = "列表页";
                    break;
                case "detail":
                    result = "详细页";
                    break;
            }
            return result;
        }
        #endregion

        #region 返回页面继承类===========================
        private string GetInherit(string page_type)
        {
            string result = "";
            switch (page_type)
            {
                case "channel":
                    result = "XYcms.Web.UI.Page.article";
                    break;
                case "category":
                    result = "XYcms.Web.UI.Page.category";
                    break;
                case "list":
                    result = "XYcms.Web.UI.Page.article_list";
                    break;
                case "detail":
                    result = "XYcms.Web.UI.Page.article_show";
                    break;
            }
            return result;
        }
        #endregion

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
        }
        #endregion

        #region 绑定扩展字段=============================
        private void FieldBind()
        {
            BLL.attribute_field bll = new BLL.attribute_field();
            DataTable dt = bll.GetList(0, "", "sort_id asc,id desc").Tables[0];

            this.cblAttributeField.Items.Clear();
            foreach (DataRow dr in dt.Rows)
            {
                this.cblAttributeField.Items.Add(new ListItem(dr["title"].ToString(), dr["name"].ToString() + "," + dr["id"].ToString()));
            }
        }
        #endregion

        #region 赋值操作=================================
        private void ShowInfo(int _id)
        {
            BLL.channel bll = new BLL.channel();
            Model.channel model = bll.GetModel(_id);

            txtTitle.Text = model.title;
            txtName.Text = model.name;
            hid_old_channel_name.Value = model.name;
            //txtName.Focus(); //设置焦点，防止JS无法提交
            //txtName.Attributes.Add("ajaxurl", "../../tools/admin_ajax.ashx?action=channel_name_validate&old_channel_name=" + Utils.UrlEncode(model.name) + "&site_id=" + model.site_id);
            ddlSites.SelectedValue = model.site_id.ToString();

            ddlSites.Enabled = false;

            if (model.is_albums == 1)
            {
                cbIsAlbums.Checked = true;
            }
            if (model.is_attach == 1)
            {
                cbIsAttach.Checked = true;
            }
            //if (model.is_spec == 1)
            //{
            //    cbIsSpec.Checked = true;
            //}
            txtSortId.Text = model.sort_id.ToString();

            //赋值扩展字段
            if (model.channel_attrs != null)
            {
                for (int i = 0; i < cblAttributeField.Items.Count; i++)
                {
                    string[] fieldIdArr = cblAttributeField.Items[i].Value.Split(','); //分解出ID值
                    Model.channel_attr modelt = model.channel_attrs.Find(p => p.field_id == int.Parse(fieldIdArr[1])); //查找对应的字段ID
                    if (modelt != null)
                    {
                        cblAttributeField.Items[i].Selected = true;
                    }
                }
            }


            //绑定URL配置列表
            rptList.DataSource = new BLL.url_config().GetList(_id);
            rptList.DataBind();
        }
        #endregion

        #region 增加操作=================================
        private bool DoAdd()
        {
            Model.channel model = new Model.channel();
            BLL.channel bll = new BLL.channel();

            int _site_id = Utils.StrToInt(ddlSites.SelectedValue, 0);

            if (_site_id == 0)
            {
                JscriptMsg("请选择站点！", "");
                return false;
            }

            model.site_id = _site_id;
            model.name = txtName.Text.Trim();
            model.title = txtTitle.Text.Trim();
            if (cbIsAlbums.Checked == true)
            {
                model.is_albums = 1;
            }
            if (cbIsAttach.Checked == true)
            {
                model.is_attach = 1;
            }
            //if (cbIsSpec.Checked == true)
            //{
            //    model.is_spec = 1;
            //}
            model.sort_id = Utils.StrToInt(txtSortId.Text.Trim(), 99);

            //添加频道扩展字段
            List<Model.channel_attr> ls = new List<Model.channel_attr>();
            for (int i = 0; i < cblAttributeField.Items.Count; i++)
            {
                if (cblAttributeField.Items[i].Selected)
                {
                    string[] fieldIdArr = cblAttributeField.Items[i].Value.Split(','); //分解出ID值
                    ls.Add(new Model.channel_attr { field_id = Utils.StrToInt(fieldIdArr[1], 0) });
                }
            }
            model.channel_attrs = ls;

            if (model.site_id == 0)
            {
                JscriptMsg("请选择站点！", "");
                return false;
            }
            if (string.IsNullOrWhiteSpace(model.title))
            {
                JscriptMsg("频道标题不能为空！", "");
                return false;
            }
            if (string.IsNullOrWhiteSpace(model.name))
            {
                JscriptMsg("调用名称不能为空！", "");
                return false;
            }

            int _channel_id = bll.Add(model);
            if (_channel_id < 1)
            {
                return false;
            }

            #region 保存URL配置
            BLL.url_config urlBll = new BLL.url_config();

            //先删除配置
            urlBll.Delete(_site_id, _channel_id);

            string[] itemTypeArr = Request.Form.GetValues("item_type");
            string[] itemNameArr = Request.Form.GetValues("item_name");
            string[] itemPageArr = Request.Form.GetValues("item_page");
            string[] itemTempletArr = Request.Form.GetValues("item_templet");
            string[] itemPageSizeArr = Request.Form.GetValues("item_pagesize");
            string[] itemRewriteArr = Request.Form.GetValues("item_rewrite");

            if (itemTypeArr != null && itemNameArr != null && itemPageArr != null && itemTempletArr != null && itemPageSizeArr != null && itemRewriteArr != null)
            {
                if ((itemTypeArr.Length == itemNameArr.Length) && (itemNameArr.Length == itemPageArr.Length) && (itemPageArr.Length == itemTempletArr.Length)
                    && (itemTempletArr.Length == itemPageSizeArr.Length) && (itemPageSizeArr.Length == itemRewriteArr.Length))
                {
                    for (int i = 0; i < itemTypeArr.Length; i++)
                    {
                        Model.url_config urlModel = new Model.url_config();
                        urlModel.name = itemNameArr[i].Trim();
                        urlModel.type = itemTypeArr[i].Trim();
                        urlModel.page = itemPageArr[i].Trim();
                        urlModel.inherit = GetInherit(urlModel.type);
                        urlModel.templet = itemTempletArr[i].Trim();
                        if (Utils.StrToInt(itemPageSizeArr[i].Trim(), 0) > 0)
                        {
                            urlModel.pagesize = int.Parse(itemPageSizeArr[i].Trim());
                        }
                        urlModel.channel = model.name;

                        urlModel.site_id = _site_id;
                        urlModel.channel_id = _channel_id;


                        List<Model.url_param> itemLs = new List<Model.url_param>();
                        string[] urlRewriteArr = itemRewriteArr[i].Split('&'); //分解URL重写字符串
                        for (int j = 0; j < urlRewriteArr.Length; j++)
                        {
                            string[] urlItemArr = urlRewriteArr[j].Split(',');
                            if (urlItemArr.Length == 3)
                            {
                                itemLs.Add(new Model.url_param { path = urlItemArr[0], pattern = urlItemArr[1], querystring = urlItemArr[2] });
                            }
                        }
                        urlModel.url_param = itemLs;
                        urlBll.Add(urlModel);
                    }
                }
            }
            #endregion

            AddAdminLog(XYEnums.ActionEnum.Add.ToString(), "添加频道" + model.title); //记录日志
            return true;
        }
        #endregion

        #region 修改操作=================================
        /// <summary>
        /// 为了保证与频道相关的数据正确性，修改是不可变更站点，否则将导致严重的数据错误
        /// </summary>
        /// <param name="_id"></param>
        /// <returns></returns>
        private bool DoEdit(int _id)
        {
            BLL.channel bll = new BLL.channel();
            Model.channel model = bll.GetModel(_id);

            //int _site_id = Utils.StrToInt(ddlSites.SelectedValue, 0);

            int _site_id = model.site_id;
            int _channel_id = _id;

            //if (_site_id == 0)
            //{
            //    JscriptMsg("请选择站点！", "");
            //    return false;
            //}

            string old_name = model.name;
            //model.site_id = _site_id;
            model.name = txtName.Text.Trim();
            model.title = txtTitle.Text.Trim();
            model.is_albums = 0;
            model.is_attach = 0;
            model.is_spec = 0;
            if (cbIsAlbums.Checked == true)
            {
                model.is_albums = 1;
            }
            if (cbIsAttach.Checked == true)
            {
                model.is_attach = 1;
            }
            //if (cbIsSpec.Checked == true)
            //{
            //    model.is_spec = 1;
            //}
            model.sort_id = Utils.StrToInt(txtSortId.Text.Trim(), 99);

            //添加频道扩展字段
            List<Model.channel_attr> ls = new List<Model.channel_attr>();
            for (int i = 0; i < cblAttributeField.Items.Count; i++)
            {
                if (cblAttributeField.Items[i].Selected)
                {
                    string[] fieldIdArr = cblAttributeField.Items[i].Value.Split(','); //分解出ID值
                    ls.Add(new Model.channel_attr { site_id = _site_id, channel_id = model.id, field_id = Utils.StrToInt(fieldIdArr[1], 0) });
                }
            }
            model.channel_attrs = ls;

            //if (model.site_id == 0)
            //{
            //    JscriptMsg("请选择站点！", "");
            //    return false;
            //}
            if (string.IsNullOrWhiteSpace(model.title))
            {
                JscriptMsg("频道标题不能为空！", "");
                return false;
            }
            if (string.IsNullOrWhiteSpace(model.name))
            {
                JscriptMsg("调用名称不能为空！", "");
                return false;
            }

            if (!bll.Update(model))
            {
                return false;
            }

            #region 保存URL配置
            BLL.url_config urlBll = new BLL.url_config();
            //先删除配置
            urlBll.Delete(_site_id, _channel_id);

            string[] itemTypeArr = Request.Form.GetValues("item_type");
            string[] itemNameArr = Request.Form.GetValues("item_name");
            string[] itemPageArr = Request.Form.GetValues("item_page");
            string[] itemTempletArr = Request.Form.GetValues("item_templet");
            string[] itemPageSizeArr = Request.Form.GetValues("item_pagesize");
            string[] itemRewriteArr = Request.Form.GetValues("item_rewrite");

            if (itemTypeArr != null && itemNameArr != null && itemPageArr != null && itemTempletArr != null && itemPageSizeArr != null && itemRewriteArr != null)
            {
                if ((itemTypeArr.Length == itemNameArr.Length) && (itemNameArr.Length == itemPageArr.Length) && (itemPageArr.Length == itemTempletArr.Length)
                    && (itemTempletArr.Length == itemPageSizeArr.Length) && (itemPageSizeArr.Length == itemRewriteArr.Length))
                {
                    for (int i = 0; i < itemTypeArr.Length; i++)
                    {
                        Model.url_config urlModel = new Model.url_config();
                        urlModel.name = itemNameArr[i].Trim();
                        urlModel.type = itemTypeArr[i].Trim();
                        urlModel.page = itemPageArr[i].Trim();
                        urlModel.inherit = GetInherit(urlModel.type);
                        urlModel.templet = itemTempletArr[i].Trim();
                        if (Utils.StrToInt(itemPageSizeArr[i].Trim(), 0) > 0)
                        {
                            urlModel.pagesize = int.Parse(itemPageSizeArr[i].Trim());
                        }
                        urlModel.channel = model.name;

                        urlModel.site_id = _site_id;
                        urlModel.channel_id = _channel_id;


                        List<Model.url_param> itemLs = new List<Model.url_param>();
                        string[] urlRewriteArr = itemRewriteArr[i].Split('&'); //分解URL重写字符串
                        for (int j = 0; j < urlRewriteArr.Length; j++)
                        {
                            string[] urlItemArr = urlRewriteArr[j].Split(',');
                            if (urlItemArr.Length == 3)
                            {
                                itemLs.Add(new Model.url_param { path = urlItemArr[0], pattern = urlItemArr[1], querystring = urlItemArr[2] });
                            }
                        }
                        urlModel.url_param = itemLs;
                        urlBll.Add(urlModel);
                    }
                }
            }
            #endregion

            AddAdminLog(XYEnums.ActionEnum.Edit.ToString(), "修改频道" + model.title); //记录日志
            return true;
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
                ChkAdminLevel("sys_channel_manage", XYEnums.ActionEnum.Edit.ToString()); //检查权限
                if (!DoEdit(this.id))
                {
                    JscriptMsg("保存过程中发生错误！", "");
                    return;
                }
                JscriptMsg("修改频道成功！", "channel_list.aspx", "parent.loadMenuTree");
            }
            else //添加
            {
                ChkAdminLevel("sys_channel_manage", XYEnums.ActionEnum.Add.ToString()); //检查权限
                if (!DoAdd())
                {
                    JscriptMsg("保存过程中发生错误！", "");
                    return;
                }
                JscriptMsg("添加频道成功！", "channel_list.aspx", "parent.loadMenuTree");
            }
        }

    }
}