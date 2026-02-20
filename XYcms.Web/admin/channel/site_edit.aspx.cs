using System;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using XYcms.Common;
using System.Data.SqlClient;
using System.Xml;
using System.Collections;

namespace XYcms.Web.admin.channel
{
    public partial class site_edit : Web.UI.ManagePage
    {
        private string action = XYEnums.ActionEnum.Add.ToString(); //操作类型
        private int id = 0;
        string defaultpassword = "0|0|0|0"; //默认显示密码
        Model.sys_config model_siteConfig = new BLL.sys_config().loadConfig(); //获得系统配置信息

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
                if (!new BLL.sites().Exists(this.id))
                {
                    JscriptMsg("记录不存在或已被删除！", "back");
                    return;
                }
            }
            if (!Page.IsPostBack)
            {
                ChkAdminLevel("sys_site_manage", XYEnums.ActionEnum.View.ToString()); //检查权限
                SitesBind(); //绑定频道
                ShowDefaultCategorys();//默认栏目
                if (action == XYEnums.ActionEnum.Edit.ToString()) //修改
                {
                    //编辑时，默认不勾选
                    this.chkTemplateDir.Checked = false;
                    this.chkDefaultChannel.Checked = false;
                    this.chkDefaultCate.Checked = false;
                    this.chkCommonURL.Checked = false;
                    this.chkSiteAccount.Checked = false;

                    ShowInfo(this.id);
                }
                else
                {
                    //txtBuildPath.Attributes.Add("ajaxurl", "../../tools/admin_ajax.ashx?action=sites_validate");
                }
            }
        }

        #region 绑定站点=================================
        private void SitesBind()
        {
            BLL.sites bll = new BLL.sites();
            DataTable dt = bll.GetList(0, _strIdInListWhere, "sort_id asc,id desc").Tables[0];

            this.ddlSites.Items.Clear();
            this.ddlSites.Items.Add(new ListItem("顶级站点", "0"));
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

        #region 赋值操作=================================

        /// <summary>
        /// 显示默认栏目信息
        /// </summary>
        private void ShowDefaultCategorys()
        {
            this.txt_categorys.Text = model_siteConfig.categorys;
        }

        private void ShowInfo(int _id)
        {
            BLL.sites bll = new BLL.sites();
            Model.sites model = bll.GetModel(_id);

            txtTitle.Text = model.title;
            txtBuildPath.Text = model.build_path;
            hid_old_BuildPath.Value = model.build_path;
            //txtBuildPath.Attributes.Add("ajaxurl", "../../tools/admin_ajax.ashx?action=sites_validate&old_build_path=" + Utils.UrlEncode(model.build_path));
            //txtBuildPath.Focus(); //设置焦点，防止JS无法提交
            txtDomain.Text = model.domain;
            hid_old_domain.Value = model.domain;
            txtRegisterCode.Text = model.RegisterCode;
            //txtDomain.Attributes.Add("ajaxurl", "../../tools/admin_ajax.ashx?action=domain_validate&old_domain=" + Utils.UrlEncode(model.domain));
            //txtSortId.Text = model.sort_id.ToString();
            //if (model.is_default == 1)
            //{
            //    cbIsDefault.Checked = true;
            //}
            //else
            //{
            //    cbIsDefault.Checked = false;
            //}
            txtName.Text = model.name;
            //txtLogo.Text = model.logo;
            txtCompany.Text = model.company;
            txtAddress.Text = model.address;
            txtTel.Text = model.tel;
            txtFax.Text = model.fax;
            txtEmail.Text = model.email;
            txtCrod.Text = model.crod;
            txtSeoTitle.Text = model.seo_title;
            txtSeoKeyword.Text = model.seo_keyword;
            txtSeoDescription.Text = model.seo_description;
            txtCopyright.Text = model.copyright;
            this.ddlSites.SelectedValue = model.parent_id.ToString();
            this.chk_is_parent_data.Checked = model.is_parent_data == 1 ? true : false;

            webpath.Text = model.webpath;
            webmanagepath.Text = model.webmanagepath;
            staticstatus.SelectedValue = model.staticstatus.ToString();
            staticextension.Text = model.staticextension;
            if (model.memberstatus == 1)
            {
                memberstatus.Checked = true;
            }
            else
            {
                memberstatus.Checked = false;
            }
            if (model.commentstatus == 1)
            {
                commentstatus.Checked = true;
            }
            else
            {
                commentstatus.Checked = false;
            }
            if (model.logstatus == 1)
            {
                logstatus.Checked = true;
            }
            else
            {
                logstatus.Checked = false;
            }
            if (model.webstatus == 1)
            {
                webstatus.Checked = true;
            }
            else
            {
                webstatus.Checked = false;
            }
            webclosereason.Text = model.webclosereason;
            webcountcode.Text = model.webcountcode;

            smsapiurl.Text = model.smsapiurl;
            smsusername.Text = model.smsusername;
            if (!string.IsNullOrEmpty(model.smspassword))
            {
                smspassword.Attributes["value"] = defaultpassword;
            }
            labSmsCount.Text = GetSmsCount(); //取得短信数量

            emailsmtp.Text = model.emailsmtp;
            if (model.emailssl == 1)
            {
                emailssl.Checked = true;
            }
            else
            {
                emailssl.Checked = false;
            }
            emailport.Text = model.emailport.ToString();
            emailfrom.Text = model.emailfrom;
            emailusername.Text = model.emailusername;
            if (!string.IsNullOrEmpty(model.emailpassword))
            {
                emailpassword.Attributes["value"] = defaultpassword;
            }
            emailnickname.Text = model.emailnickname;

            filepath.Text = model.filepath;
            filesave.SelectedValue = model.filesave.ToString();
            fileextension.Text = model.fileextension;
            videoextension.Text = model.videoextension;
            attachsize.Text = model.attachsize.ToString();
            videosize.Text = model.videosize.ToString();
            imgsize.Text = model.imgsize.ToString();
            imgmaxheight.Text = model.imgmaxheight.ToString();
            imgmaxwidth.Text = model.imgmaxwidth.ToString();
            thumbnailheight.Text = model.thumbnailheight.ToString();
            thumbnailwidth.Text = model.thumbnailwidth.ToString();

            chk_is_soft_delete.Checked = model.is_soft_delete == 0 ? false : true;
            chk_is_delete_articewithimg.Checked = model.is_delete_articewithimg == 0 ? false : true;

            watermarktype.SelectedValue = model.watermarktype.ToString();
            watermarkposition.Text = model.watermarkposition.ToString();
            watermarkimgquality.Text = model.watermarkimgquality.ToString();
            watermarkpic.Text = model.watermarkpic;
            watermarktransparency.Text = model.watermarktransparency.ToString();
            watermarktext.Text = model.watermarktext;
            watermarkfont.SelectedValue = model.watermarkfont;
            watermarkfontsize.Text = model.watermarkfontsize.ToString();

            txtMaskWords.Text = model.MaskWords;
            foreach (ListItem li in cblMaskRang.Items)
            {
                if (model.MaskRang.Contains(li.Value))
                    li.Selected = true;
                else
                    li.Selected = false;
            }
            foreach (ListItem li in cblUseSystemMask.Items)
            {
                if (model.UseSystemMask.Contains(li.Value))
                    li.Selected = true;
                else
                    li.Selected = false;
            }
            chk_is_Mask.Checked = model.is_Mask == 1 ? true : false;
        }
        #endregion

        #region 获取短信数量=================================
        private string GetSmsCount()
        {
            string code = string.Empty;
            int count = new BLL.sms_message().GetAccountQuantity(out code);
            if (code == "115")
            {
                return "查询出错：请完善账户信息";
            }
            else if (code != "100")
            {
                return "错误代码：" + code;
            }
            return count + " 条";
        }
        #endregion

        #region 增加操作=================================
        private bool DoAdd()
        {
            Model.sites model = new Model.sites();
            BLL.sites bll = new BLL.sites();

            model.title = txtTitle.Text.Trim();
            model.build_path = txtBuildPath.Text.Trim();
            model.templet_path = txtBuildPath.Text.Trim();
            model.domain = txtDomain.Text.Trim();
            model.RegisterCode = txtRegisterCode.Text.Trim();
            //model.sort_id = Utils.StrToInt(txtSortId.Text.Trim(), 99);

            //if (cbIsDefault.Checked == true)
            //{
            //    model.is_default = 1;
            //}
            //else
            //{
            //    model.is_default = 0;
            //}
            model.is_default = 0;
            model.name = txtName.Text.Trim();
            //model.logo = txtLogo.Text.Trim();
            model.logo = "";
            model.company = txtCompany.Text.Trim();
            model.address = txtAddress.Text.Trim();
            model.tel = txtTel.Text.Trim();
            model.fax = txtFax.Text.Trim();
            model.email = txtEmail.Text.Trim();
            model.crod = txtCrod.Text.Trim();
            model.seo_title = txtSeoTitle.Text.Trim();
            model.seo_keyword = txtSeoKeyword.Text.Trim();
            model.seo_description = Utils.DropHTML(txtSeoDescription.Text);
            model.copyright = txtCopyright.Text.Trim();
            model.parent_id = int.Parse(this.ddlSites.SelectedValue);
            model.is_parent_data = this.chk_is_parent_data.Checked ? 1 : 0;

            model.CreateTime = DateTime.Now;
            model.CreateUserId = GetAdminInfo().id;

            model.webpath = "/";// webpath.Text.Trim();
            model.webmanagepath = "admin";// webmanagepath.Text.Trim();
            model.staticstatus = Utils.StrToInt(staticstatus.SelectedValue, 0);
            model.staticextension = staticextension.Text;
            if (memberstatus.Checked == true)
            {
                model.memberstatus = 1;
            }
            else
            {
                model.memberstatus = 0;
            }
            if (commentstatus.Checked == true)
            {
                model.commentstatus = 1;
            }
            else
            {
                model.commentstatus = 0;
            }
            if (logstatus.Checked == true)
            {
                model.logstatus = 1;
            }
            else
            {
                model.logstatus = 0;
            }
            if (webstatus.Checked == true)
            {
                model.webstatus = 1;
            }
            else
            {
                model.webstatus = 0;
            }
            model.webclosereason = webclosereason.Text;
            model.webcountcode = webcountcode.Text;

            model.smsapiurl = smsapiurl.Text;
            model.smsusername = smsusername.Text;
            //判断密码是否更改
            if (smspassword.Text.Trim() != "" && smspassword.Text.Trim() != defaultpassword)
            {
                model.smspassword = Utils.MD5(smspassword.Text.Trim());
            }

            model.emailsmtp = emailsmtp.Text;
            if (emailssl.Checked == true)
            {
                model.emailssl = 1;
            }
            else
            {
                model.emailssl = 0;
            }
            model.emailport = Utils.StrToInt(emailport.Text.Trim(), 25);
            model.emailfrom = emailfrom.Text;
            model.emailusername = emailusername.Text;
            //判断密码是否更改
            if (emailpassword.Text.Trim() != defaultpassword)
            {
                model.emailpassword = DESEncrypt.Encrypt(emailpassword.Text, model_siteConfig.sysencryptstring);
            }
            model.emailnickname = emailnickname.Text;

            model.filepath = "upload";// filepath.Text.Trim();
            model.filesave = Utils.StrToInt(filesave.SelectedValue, 2);
            model.fileextension = fileextension.Text;
            model.videoextension = videoextension.Text;
            model.attachsize = Utils.StrToInt(attachsize.Text.Trim(), 0);
            model.videosize = Utils.StrToInt(videosize.Text.Trim(), 0);
            model.imgsize = Utils.StrToInt(imgsize.Text.Trim(), 0);
            model.imgmaxheight = Utils.StrToInt(imgmaxheight.Text.Trim(), 0);
            model.imgmaxwidth = Utils.StrToInt(imgmaxwidth.Text.Trim(), 0);
            model.thumbnailheight = Utils.StrToInt(thumbnailheight.Text.Trim(), 0);
            model.thumbnailwidth = Utils.StrToInt(thumbnailwidth.Text.Trim(), 0);

            model.is_soft_delete = chk_is_soft_delete.Checked ? 1 : 0;
            model.is_delete_articewithimg = chk_is_delete_articewithimg.Checked ? 1 : 0;

            model.watermarktype = Utils.StrToInt(watermarktype.SelectedValue, 0);
            model.watermarkposition = Utils.StrToInt(watermarkposition.Text.Trim(), 9);
            model.watermarkimgquality = Utils.StrToInt(watermarkimgquality.Text.Trim(), 80);
            model.watermarkpic = watermarkpic.Text;
            model.watermarktransparency = Utils.StrToInt(watermarktransparency.Text.Trim(), 5);
            model.watermarktext = watermarktext.Text;
            model.watermarkfont = watermarkfont.Text;
            model.watermarkfontsize = Utils.StrToInt(watermarkfontsize.Text.Trim(), 12);


            model.MaskWords = txtMaskWords.Text.Trim();
            string _strMaskRang = string.Empty;
            foreach (ListItem li in cblMaskRang.Items)
            {
                if (li.Selected == true)
                {
                    _strMaskRang += li.Value + "|";
                }
            }
            _strMaskRang.TrimEnd('|');
            model.MaskRang = _strMaskRang;

            string _strUseSystemMask = string.Empty;
            foreach (ListItem li in cblUseSystemMask.Items)
            {
                if (li.Selected == true)
                {
                    _strUseSystemMask += li.Value + "|";
                }
            }
            _strUseSystemMask.TrimEnd('|');
            model.UseSystemMask = _strUseSystemMask;
            model.is_Mask = chk_is_Mask.Checked ? 1 : 0;


            if (string.IsNullOrWhiteSpace(model.title))
            {
                JscriptMsg("站点名称不能为空！", "");
                return false;
            }
            if (string.IsNullOrWhiteSpace(model.build_path))
            {
                JscriptMsg("生成目录不能为空！", "");
                return false;
            }
            if (string.IsNullOrWhiteSpace(model.domain))
            {
                JscriptMsg("域名不能为空！", "");
                return false;
            }

            if (string.IsNullOrWhiteSpace(model.name))
            {
                JscriptMsg("网站名称不能为空！", "");
                return false;
            }
            if (string.IsNullOrWhiteSpace(model.webpath))
            {
                JscriptMsg("网站安装目录不能为空！", "");
                return false;
            }
            if (string.IsNullOrWhiteSpace(model.webmanagepath))
            {
                JscriptMsg("后台管理目录不能为空！", "");
                return false;
            }
            if (string.IsNullOrWhiteSpace(model.filepath))
            {
                JscriptMsg("文件上传目录不能为空！", "");
                return false;
            }
            int _site_id = bll.Add(model);
            if (_site_id > 0)
            {
                //创建模板目录名
                if (this.chkTemplateDir.Checked)
                {
                    string dir_templet = Server.MapPath("/templates/" + this.txtBuildPath.Text.Trim());
                    if (!Directory.Exists(dir_templet))
                        Directory.CreateDirectory(dir_templet);

                    string file_about = dir_templet + "/about.xml";
                    if (!File.Exists(file_about))
                    {
                        //生成配置文件
                        //首先创建 XmlDocument xml文档
                        XmlDocument xml = new XmlDocument();

                        xml.LoadXml("<?xml version=\"1.0\" encoding=\"utf-8\" ?><about><template name=\"" + model.title + "\"  author=\"" + DESEncrypt.Decrypt(Utils.CookieGet("UserName", "XYcms")) + "\"  createdate = \"" + DateTime.Now.ToString("yyyy-MM-dd") + "\"  version=\"4.0\"  fordntver=\"V4.0版本\" /></about>");

                        //最后将整个xml文件保存
                        xml.Save(file_about);
                    }
                }

                //创建默认频道及URL配置
                int _result = 0;
                if (this.chkDefaultChannel.Checked)
                {
                    _result = bll.add_channel_url(_site_id);

                    //生成默认栏目
                    if (_result > 0 && this.chkDefaultCatetorys.Checked)
                    {
                        int _parent_id = 0, _parent_id1 = 0, _parent_id2 = 0, _parent_id3 = 0, _parent_id4 = 0;

                        BLL.article_category bll_cate = new BLL.article_category();
                        Model.article_category model_cate;

                        string _cates = this.txt_categorys.Text;
                        string[] strCates = _cates.Split("\n".ToCharArray());
                        foreach (string cate in strCates)
                        {
                            if (!string.IsNullOrWhiteSpace(cate.Trim()))
                            {
                                string[] _arr_cate = cate.Trim().Split('$');
                                /*  
                                 一级栏目 以‘->’开头 
                                 二级栏目 以‘-->’开头 
                                 三级栏目 以‘--->’开头 
                                 四级栏目 以‘---->’开头 
                                 以此类推……
                                 *
                                 * 暂时最多扩展到5级菜单
                                 */

                                model_cate = new Model.article_category();
                                model_cate.add_user_id = GetAdminInfo().id;

                                if (_arr_cate[0] == "->") //一级菜单
                                {
                                    model_cate.site_id = _site_id;
                                    model_cate.title = _arr_cate[1];
                                    model_cate.call_index = _arr_cate[2];
                                    model_cate.parent_id = _parent_id;
                                    model_cate.class_layer = 1;
                                    model_cate.is_nav = int.Parse(_arr_cate[3]);
                                    _parent_id1 = bll_cate.add_default_category(model_cate);
                                }
                                else if (_arr_cate[0] == "-->") //二级菜单
                                {
                                    model_cate.site_id = _site_id;
                                    model_cate.title = _arr_cate[1];
                                    model_cate.call_index = _arr_cate[2];
                                    model_cate.parent_id = _parent_id1;
                                    model_cate.class_layer = 2;
                                    model_cate.is_nav = int.Parse(_arr_cate[3]);
                                    _parent_id2 = bll_cate.add_default_category(model_cate);
                                }
                                else if (_arr_cate[0] == "--->") //三级菜单
                                {
                                    model_cate.site_id = _site_id;
                                    model_cate.title = _arr_cate[1];
                                    model_cate.call_index = _arr_cate[2];
                                    model_cate.parent_id = _parent_id2;
                                    model_cate.class_layer = 3;
                                    model_cate.is_nav = int.Parse(_arr_cate[3]);
                                    _parent_id3 = bll_cate.add_default_category(model_cate);
                                }
                                else if (_arr_cate[0] == "---->") //四级菜单
                                {
                                    model_cate.site_id = _site_id;
                                    model_cate.title = _arr_cate[1];
                                    model_cate.call_index = _arr_cate[2];
                                    model_cate.parent_id = _parent_id3;
                                    model_cate.class_layer = 4;
                                    model_cate.is_nav = int.Parse(_arr_cate[3]);
                                    _parent_id4 = bll_cate.add_default_category(model_cate);
                                }
                                else if (_arr_cate[0] == "----->")  //五级菜单
                                {
                                    model_cate.site_id = _site_id;
                                    model_cate.title = _arr_cate[1];
                                    model_cate.call_index = _arr_cate[2];
                                    model_cate.parent_id = _parent_id4;
                                    model_cate.class_layer = 5;
                                    model_cate.is_nav = int.Parse(_arr_cate[3]);
                                    bll_cate.add_default_category(model_cate);
                                }
                            }
                        }
                    }
                }

                //创建常用URL配置
                if (this.chkCommonURL.Checked)
                {
                    bll.add_common_url(_site_id);
                }

                //生成网站管理员账号
                if (this.chkSiteAccount.Checked)
                {
                    bll.create_site_account(_site_id);

                    //配置网站管理员默认权限
                    if (_result > 0)
                    {
                        bll.config_site_account_auth(_site_id);
                    }
                }




                //更新一下域名缓存
                CacheHelper.Remove(XYKeys.CACHE_SITE_HTTP_DOMAIN);
                AddAdminLog(XYEnums.ActionEnum.Add.ToString(), "添加站点:" + model.title); //记录日志
                return true;
            }

            return false;
        }
        #endregion

        #region 修改操作=================================
        private bool DoEdit(int _id)
        {
            bool result = false;
            BLL.sites bll = new BLL.sites();
            Model.sites model = bll.GetModel(_id);

            model.title = txtTitle.Text.Trim();
            model.build_path = txtBuildPath.Text.Trim();
            model.templet_path = txtBuildPath.Text.Trim();
            model.domain = txtDomain.Text.Trim();
            model.RegisterCode = txtRegisterCode.Text.Trim();
            //model.sort_id = Utils.StrToInt(txtSortId.Text.Trim(), 99);

            //if (cbIsDefault.Checked == true)
            //{
            //    model.is_default = 1;
            //}
            //else
            //{
            //    model.is_default = 0;
            //}
            model.is_default = 0;
            model.name = txtName.Text.Trim();
            //model.logo = txtLogo.Text.Trim();
            model.logo = "";
            model.company = txtCompany.Text.Trim();
            model.address = txtAddress.Text.Trim();
            model.tel = txtTel.Text.Trim();
            model.fax = txtFax.Text.Trim();
            model.email = txtEmail.Text.Trim();
            model.crod = txtCrod.Text.Trim();
            model.seo_title = txtSeoTitle.Text.Trim();
            model.seo_keyword = txtSeoKeyword.Text.Trim();
            model.seo_description = Utils.DropHTML(txtSeoDescription.Text);
            model.copyright = txtCopyright.Text.Trim();
            model.parent_id = int.Parse(this.ddlSites.SelectedValue);
            model.is_parent_data = this.chk_is_parent_data.Checked ? 1 : 0;

            model.LastUpdateTime = DateTime.Now;
            model.LastUpdateUserId = GetAdminInfo().id;

            model.webpath = "/";// webpath.Text.Trim();
            model.webmanagepath = "admin";// webmanagepath.Text.Trim();
            model.staticstatus = Utils.StrToInt(staticstatus.SelectedValue, 0);
            model.staticextension = staticextension.Text;
            if (memberstatus.Checked == true)
            {
                model.memberstatus = 1;
            }
            else
            {
                model.memberstatus = 0;
            }
            if (commentstatus.Checked == true)
            {
                model.commentstatus = 1;
            }
            else
            {
                model.commentstatus = 0;
            }
            if (logstatus.Checked == true)
            {
                model.logstatus = 1;
            }
            else
            {
                model.logstatus = 0;
            }
            if (webstatus.Checked == true)
            {
                model.webstatus = 1;
            }
            else
            {
                model.webstatus = 0;
            }
            model.webclosereason = webclosereason.Text;
            model.webcountcode = webcountcode.Text;

            model.smsapiurl = smsapiurl.Text;
            model.smsusername = smsusername.Text;
            //判断密码是否更改
            if (smspassword.Text.Trim() != "" && smspassword.Text.Trim() != defaultpassword)
            {
                model.smspassword = Utils.MD5(smspassword.Text.Trim());
            }

            model.emailsmtp = emailsmtp.Text;
            if (emailssl.Checked == true)
            {
                model.emailssl = 1;
            }
            else
            {
                model.emailssl = 0;
            }
            model.emailport = Utils.StrToInt(emailport.Text.Trim(), 25);
            model.emailfrom = emailfrom.Text;
            model.emailusername = emailusername.Text;
            //判断密码是否更改
            if (emailpassword.Text.Trim() != defaultpassword)
            {
                model.emailpassword = DESEncrypt.Encrypt(emailpassword.Text, model_siteConfig.sysencryptstring);
            }
            model.emailnickname = emailnickname.Text;

            model.filepath = "upload";// filepath.Text.Trim();
            model.filesave = Utils.StrToInt(filesave.SelectedValue, 2);
            model.fileextension = fileextension.Text;
            model.videoextension = videoextension.Text;
            model.attachsize = Utils.StrToInt(attachsize.Text.Trim(), 0);
            model.videosize = Utils.StrToInt(videosize.Text.Trim(), 0);
            model.imgsize = Utils.StrToInt(imgsize.Text.Trim(), 0);
            model.imgmaxheight = Utils.StrToInt(imgmaxheight.Text.Trim(), 0);
            model.imgmaxwidth = Utils.StrToInt(imgmaxwidth.Text.Trim(), 0);
            model.thumbnailheight = Utils.StrToInt(thumbnailheight.Text.Trim(), 0);
            model.thumbnailwidth = Utils.StrToInt(thumbnailwidth.Text.Trim(), 0);

            model.is_soft_delete = chk_is_soft_delete.Checked ? 1 : 0;
            model.is_delete_articewithimg = chk_is_delete_articewithimg.Checked ? 1 : 0;

            model.watermarktype = Utils.StrToInt(watermarktype.SelectedValue, 0);
            model.watermarkposition = Utils.StrToInt(watermarkposition.Text.Trim(), 9);
            model.watermarkimgquality = Utils.StrToInt(watermarkimgquality.Text.Trim(), 80);
            model.watermarkpic = watermarkpic.Text;
            model.watermarktransparency = Utils.StrToInt(watermarktransparency.Text.Trim(), 5);
            model.watermarktext = watermarktext.Text;
            model.watermarkfont = watermarkfont.Text;
            model.watermarkfontsize = Utils.StrToInt(watermarkfontsize.Text.Trim(), 12);

            model.MaskWords = txtMaskWords.Text.Trim();
            string _strMaskRang = string.Empty;
            foreach (ListItem li in cblMaskRang.Items)
            {
                if (li.Selected == true)
                {
                    _strMaskRang += li.Value + "|";
                }
            }
            model.MaskRang = _strMaskRang.TrimEnd('|');

            string _strUseSystemMask = string.Empty;
            foreach (ListItem li in cblUseSystemMask.Items)
            {
                if (li.Selected == true)
                {
                    _strUseSystemMask += li.Value + "|";
                }
            }
            model.UseSystemMask = _strUseSystemMask.TrimEnd('|');
            model.is_Mask = chk_is_Mask.Checked ? 1 : 0;


            if (string.IsNullOrWhiteSpace(model.title))
            {
                JscriptMsg("站点名称不能为空！", "");
                return false;
            }
            if (string.IsNullOrWhiteSpace(model.build_path))
            {
                JscriptMsg("生成目录不能为空！", "");
                return false;
            }
            if (string.IsNullOrWhiteSpace(model.domain))
            {
                JscriptMsg("域名不能为空！", "");
                return false;
            }

            if (string.IsNullOrWhiteSpace(model.name))
            {
                JscriptMsg("网站名称不能为空！", "");
                return false;
            }
            if (string.IsNullOrWhiteSpace(model.webpath))
            {
                JscriptMsg("网站安装目录不能为空！", "");
                return false;
            }
            if (string.IsNullOrWhiteSpace(model.webmanagepath))
            {
                JscriptMsg("后台管理目录不能为空！", "");
                return false;
            }
            if (string.IsNullOrWhiteSpace(model.filepath))
            {
                JscriptMsg("文件上传目录不能为空！", "");
                return false;
            }



            if (bll.Update(model))
            {
                //创建模板目录名
                if (this.chkTemplateDir.Checked)
                {
                    string dir_templet = Server.MapPath("/templates/" + this.txtBuildPath.Text.Trim());
                    if (!Directory.Exists(dir_templet))
                        Directory.CreateDirectory(dir_templet);

                    string file_about = dir_templet + "/about.xml";
                    if (!File.Exists(file_about))
                    {
                        //生成配置文件
                        //首先创建 XmlDocument xml文档
                        XmlDocument xml = new XmlDocument();

                        xml.LoadXml("<?xml version=\"1.0\" encoding=\"utf-8\" ?><about><template name=\"" + model.title + "\"  author=\"" + DESEncrypt.Decrypt(Utils.CookieGet("UserName", "XYcms")) + "\"  createdate = \"" + DateTime.Now.ToString("yyyy-MM-dd") + "\"  version=\"4.0\"  fordntver=\"V4.0版本\" /></about>");

                        //最后将整个xml文件保存
                        xml.Save(file_about);
                    }
                }
                //创建默认频道及URL配置
                if (this.chkDefaultChannel.Checked)
                {
                    bll.add_channel_url(model.id);

                    //生成默认栏目
                    if (this.chkDefaultCatetorys.Checked)
                    {
                        int _parent_id = 0, _parent_id1 = 0, _parent_id2 = 0, _parent_id3 = 0, _parent_id4 = 0;
                        int _site_id = model.id;

                        BLL.article_category bll_cate = new BLL.article_category();
                        Model.article_category model_cate;

                        string _cates = this.txt_categorys.Text;
                        string[] strCates = _cates.Split("\n".ToCharArray());
                        foreach (string cate in strCates)
                        {
                            if (!string.IsNullOrWhiteSpace(cate.Trim()))
                            {
                                string[] _arr_cate = cate.Trim().Split('$');
                                /*  
                                 一级栏目 以‘->’开头 
                                 二级栏目 以‘-->’开头 
                                 三级栏目 以‘--->’开头 
                                 四级栏目 以‘---->’开头 
                                 以此类推……
                                 *
                                 * 暂时最多扩展到5级菜单
                                 */

                                model_cate = new Model.article_category();
                                model_cate.add_user_id = GetAdminInfo().id;

                                if (_arr_cate[0] == "->") //一级菜单
                                {
                                    model_cate.site_id = _site_id;
                                    model_cate.title = _arr_cate[1];
                                    model_cate.call_index = _arr_cate[2];
                                    model_cate.parent_id = _parent_id;
                                    model_cate.class_layer = 1;
                                    model_cate.is_nav = int.Parse(_arr_cate[3]);
                                    _parent_id1 = bll_cate.add_default_category(model_cate);
                                }
                                else if (_arr_cate[0] == "-->") //二级菜单
                                {
                                    model_cate.site_id = _site_id;
                                    model_cate.title = _arr_cate[1];
                                    model_cate.call_index = _arr_cate[2];
                                    model_cate.parent_id = _parent_id1;
                                    model_cate.class_layer = 2;
                                    model_cate.is_nav = int.Parse(_arr_cate[3]);
                                    _parent_id2 = bll_cate.add_default_category(model_cate);
                                }
                                else if (_arr_cate[0] == "--->") //三级菜单
                                {
                                    model_cate.site_id = _site_id;
                                    model_cate.title = _arr_cate[1];
                                    model_cate.call_index = _arr_cate[2];
                                    model_cate.parent_id = _parent_id2;
                                    model_cate.class_layer = 3;
                                    model_cate.is_nav = int.Parse(_arr_cate[3]);
                                    _parent_id3 = bll_cate.add_default_category(model_cate);
                                }
                                else if (_arr_cate[0] == "---->") //四级菜单
                                {
                                    model_cate.site_id = _site_id;
                                    model_cate.title = _arr_cate[1];
                                    model_cate.call_index = _arr_cate[2];
                                    model_cate.parent_id = _parent_id3;
                                    model_cate.class_layer = 4;
                                    model_cate.is_nav = int.Parse(_arr_cate[3]);
                                    _parent_id4 = bll_cate.add_default_category(model_cate);
                                }
                                else if (_arr_cate[0] == "----->")  //五级菜单
                                {
                                    model_cate.site_id = _site_id;
                                    model_cate.title = _arr_cate[1];
                                    model_cate.call_index = _arr_cate[2];
                                    model_cate.parent_id = _parent_id4;
                                    model_cate.class_layer = 5;
                                    model_cate.is_nav = int.Parse(_arr_cate[3]);
                                    bll_cate.add_default_category(model_cate);
                                }
                            }
                        }
                    }
                }

                //创建常用URL配置
                if (this.chkCommonURL.Checked)
                {
                    bll.add_common_url(model.id);
                }

                //生成网站管理员账号
                if (this.chkSiteAccount.Checked)
                {
                    bll.create_site_account(model.id);
                }

                //更新一下站点信息缓存
                CacheHelper.Remove(XYKeys.CACHE_SITE_INFO_F(id));

                //更新一下域名缓存
                CacheHelper.Remove(XYKeys.CACHE_SITE_HTTP_DOMAIN);
                AddAdminLog(XYEnums.ActionEnum.Edit.ToString(), "修改站点:" + model.title); //记录日志
                result = true;
            }

            return result;
        }
        #endregion

        //保存
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (action == XYEnums.ActionEnum.Edit.ToString()) //修改
            {
                ChkAdminLevel("sys_site_manage", XYEnums.ActionEnum.Edit.ToString()); //检查权限
                if (this.ddlSites.SelectedValue == this.id.ToString())
                {
                    JscriptMsg("当前站点不能作为父级站点！", "");
                    return;
                }
                if (!DoEdit(this.id))
                {
                    JscriptMsg("保存过程中发生错误！", "");
                    return;
                }
                JscriptMsg("修改站点信息成功！", "site_list.aspx", "parent.loadMenuTree");
            }
            else //添加
            {
                ChkAdminLevel("sys_site_manage", XYEnums.ActionEnum.Add.ToString()); //检查权限
                if (!DoAdd())
                {
                    JscriptMsg("保存过程中发生错误！", "");
                    return;
                }
                JscriptMsg("添加站点信息成功！", "site_list.aspx", "parent.loadMenuTree");
            }
        }

    }
}