using System;
using System.Text;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Security.Cryptography;
using XYcms.Common;
using System.Text.RegularExpressions;
using System.Data;
using System.Web.Script.Serialization;



namespace XYcms.Web.admin
{
    public partial class login : System.Web.UI.Page
    {
        //protected override void OnLoad(EventArgs e)
        //{
        //    if (Session["Token"] != null)
        //    {
        //        //分站凭证存在
        //        Response.Write("恭喜!!，分站凭证存在，您被授权访问该页面！");


        //    }
        //    else
        //    {
        //        //令牌验证结果
        //        if (Request.QueryString["Token"] != null)
        //        {
        //            if (Request.QueryString["Token"] != "$Token$")
        //            {
        //                //持有令牌
        //                string tokenValue = Request.QueryString["Token"];
        //                //调用WebService获取主站凭证
        //                SSO.TokenService tokenService = new SSO.TokenService();
        //                object o = tokenService.TokenGetCredence(tokenValue);
        //                if (o != null)
        //                {
        //                    //令牌正确
        //                    Session["Token"] = o;
        //                    Response.Write("恭喜，令牌存在，您被授权访问该页面！");
        //                    //Response.Redirect(this.replaceToken());



        //                    string userName = o.ToString();

        //                    BLL.manager bll = new BLL.manager();
        //                    Model.manager model = bll.GetModel(userName);
        //                    if (model == null)
        //                    {
        //                        if (Session["AdminLoginSun"] == null)
        //                        {
        //                            Session["AdminLoginSun"] = 1;
        //                        }
        //                        else
        //                        {
        //                            Session["AdminLoginSun"] = Convert.ToInt32(Session["AdminLoginSun"]) + 1;
        //                        }
        //                        //判断登录错误次数
        //                        if (Session["AdminLoginSun"] != null && Convert.ToInt32(Session["AdminLoginSun"]) > 5)
        //                        {
        //                            msgtip.InnerHtml = "错误超过5次，关闭浏览器重新登录！";
        //                        }
        //                        else
        //                        {
        //                            msgtip.InnerHtml = "用户名或密码有误，请重试！";
        //                        }
        //                        return;
        //                    }
        //                    Session[XYKeys.SESSION_ADMIN_INFO] = model;
        //                    Session.Timeout = 45;
        //                    //写入登录日志
        //                    //Model.siteconfig siteConfig = new BLL.siteconfig().loadConfig();
        //                    Model.sites siteConfig = new BLL.sites().GetModelCache(); //获得站点配置信息
        //                    if (siteConfig.logstatus > 0)
        //                    {
        //                        Session["AdminLoginSun"] = null;
        //                        new BLL.manager_log().Add(model.id, model.user_name, XYEnums.ActionEnum.Login.ToString(), "用户登录");
        //                    }
        //                    //写入Cookies
        //                    Utils.WriteCookie("XYRememberName", model.user_name, 14400);
        //                    Utils.WriteCookie("AdminName", "XYcms", model.user_name);
        //                    Utils.WriteCookie("AdminPwd", "XYcms", model.password);
        //                    Utils.WriteCookie("UserSiteIds", "XYcms", model.site_ids);
        //                    Response.Redirect("index.aspx");


        //                }
        //                else
        //                {
        //                    //令牌错误
        //                    Response.Redirect(this.replaceToken());
        //                }
        //            }
        //            else
        //            {
        //                //未持有令牌
        //                Response.Redirect(this.replaceToken());
        //            }
        //        }
        //        //未进行令牌验证，去主站验证
        //        else
        //        {
        //            Response.Redirect(this.getTokenURL());
        //        }
        //    }

        //    base.OnLoad(e);
        //}

        /// <summary>
        /// 获取带令牌请求的URL
        /// </summary>
        /// <returns></returns>
        private string getTokenURL()
        {
            string url = Request.Url.AbsoluteUri;
            Regex reg = new Regex(@"^.*\?.+=.+$");
            if (reg.IsMatch(url))
                url += "&Token=$Token$";
            else
                url += "?Token=$Token$";

            return "http://www.passport.com/gettoken.aspx?BackURL=" + Server.UrlEncode(url);
        }

        /// <summary>
        /// 去掉URL中的令牌
        /// </summary>
        /// <returns></returns>
        private string replaceToken()
        {
            string url = Request.Url.AbsoluteUri;
            url = Regex.Replace(url, @"(\?|&)Token=.*", "", RegexOptions.IgnoreCase);
            return "http://www.passport.com/login.aspx?BackURL=" + Server.UrlEncode(url);
        }




        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                txtUserName.Text = DESEncrypt.Decrypt(Utils.CookieGet("RememberName", "XYcms"));
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            string userName = txtUserName.Text.Trim();
            string userPwd = txtPassword.Text.Trim();

            if (userName.Equals("") || userPwd.Equals(""))
            {
                msgtip.InnerHtml = "请输入用户名或密码";
                return;
            }
            //判断登录错误次数
            if (Session["AdminLoginSun"] != null && Convert.ToInt32(Session["AdminLoginSun"]) > 5)
            {
                msgtip.InnerHtml = "错误超过5次，关闭浏览器重新登录！";
                return;
            }

            BLL.manager bll = new BLL.manager();
            Model.manager model = bll.GetModel(userName, userPwd, true);
            if (model == null)
            {
                if (Session["AdminLoginSun"] == null)
                {
                    Session["AdminLoginSun"] = 1;
                }
                else
                {
                    Session["AdminLoginSun"] = Convert.ToInt32(Session["AdminLoginSun"]) + 1;
                }
                //判断登录错误次数
                if (Session["AdminLoginSun"] != null && Convert.ToInt32(Session["AdminLoginSun"]) > 5)
                {
                    msgtip.InnerHtml = "错误超过5次，关闭浏览器重新登录！";
                }
                else
                {
                    msgtip.InnerHtml = "用户名或密码有误，请重试！";
                }
                return;
            }




            //域名
            BLL.sites bll_sites = new BLL.sites();
            string _domain = Request.Url.Authority.ToLower();
            Model.sites siteConfig = bll_sites.GetModelByDomain(_domain);

            //用户所在的站点不包括当前域名所属站点时，禁止登录
            if (model.site_ids != "0" && !model.site_ids.Contains(siteConfig.id.ToString()))
            {
                msgtip.InnerHtml = "温馨提示：用户名不存在，请重试！";
                return;
            } 


            Session[XYKeys.SESSION_ADMIN_INFO] = model;
            Session.Timeout = 480;


            #region 远程认证LicenseKey
            /*
           try
           {
               //读取系统配置
               bool _isNeedAuth = false;//是否需要认证
               string _authResult = "";//本地认证结果
               if (siteConfig != null)
               {
                   if (string.IsNullOrWhiteSpace(siteConfig.AuthResult))
                       _isNeedAuth = true;
                   else
                   {
                       _authResult = DESEncrypt.Decrypt(siteConfig.AuthResult, CodeTable.EncryptKeyXYSys);
                       if (string.IsNullOrWhiteSpace(_authResult))
                           _isNeedAuth = true;
                       else
                       {
                           JavaScriptSerializer js = new JavaScriptSerializer();
                           Model.AuthResult model_AR = js.Deserialize<Model.AuthResult>(_authResult);
                           //检查认证下次时间
                           if (DateTime.Now > model_AR.NextAuthTime)
                           {
                               _isNeedAuth = true;
                           }
                       }
                   }
               }
               else
               {
                   //未找到授权配置
                   throw new Exception("配置信息不存在或错误");
               }

               //验证授权码
               try
               {
                   if (siteConfig.RegisterCode.Length == 80)
                   {
                       DESEncrypt.Decrypt(siteConfig.RegisterCode, CodeTable.EncryptKeyXYSys + "*" + CodeTable.EncryptKeyXYNormal);
                   }
                   else
                   {
                       throw new Exception("网站授权码不正确！");
                   }
               }
               catch
               {
                   throw new Exception("网站授权码不正确！");
               }

               //认证LicenseKey
               if (_isNeedAuth)
               {
                   string _returnStr = "";//认证返回的结果

                   RequestHelper request = new RequestHelper();
                   string _postUrl = "http://api.jxncxy.com/api/auth.ashx";
                   string _postData = string.Format("action=AuthLicense&DomainName={0}&LicenseKey={1}&UserIP={2}&UserName={3}&Remarks={4}", DESEncrypt.Encrypt(_domain, CodeTable.EncryptKeyXYSys), siteConfig.RegisterCode, Request.UserHostAddress, model.user_name, "");
                   _returnStr = request.RequestWithPost(_postUrl, _postData);

                   siteConfig.AuthResult = _returnStr;
                   bll_sites.Update(siteConfig);//更新验证结果
               }

               //系统状态：正常，停用，维护
               _authResult = DESEncrypt.Decrypt(siteConfig.AuthResult, CodeTable.EncryptKeyXYSys);
               if (!string.IsNullOrWhiteSpace(_authResult))
               {
                   JavaScriptSerializer js = new JavaScriptSerializer();
                   Model.AuthResult model_AR = js.Deserialize<Model.AuthResult>(_authResult);

                   switch (model_AR.status)
                   {
                       case "1":
                           //正常
                           break;
                       case "2":
                           //停用
                           throw new Exception("已暂停服务");
                           break;
                       case "3":
                           //维护
                           throw new Exception(model_AR.Remarks);
                           break;
                       default:
                           //认证错误
                           throw new Exception(model_AR.msg);
                           break;
                   }
               }
               else
               {
                   throw new Exception("获取LicenseKey认证失败");
               }
           }
           catch (Exception ex)
           {
               msgtip.InnerHtml = string.Format("<div style=\"color:#f96464;\">登录错误：{0}</div>", ex.Message);
               return;
           }
           */
            #endregion

            //写入登录日志
            //Model.siteconfig siteConfig = new BLL.siteconfig().loadConfig();
            ////更新一下站点信息缓存
            //int site_id = Utils.ObjToInt(DESEncrypt.Decrypt(Utils.GetCookie(DESEncrypt.Encrypt("SiteId"))), 0);
            //CacheHelper.Remove(XYKeys.CACHE_SITE_INFO_F(site_id));
            ////获得站点配置信息
            //Model.sites siteConfig = new BLL.sites().GetModelCache(); 
            if (siteConfig.logstatus > 0)
            {
                Session["AdminLoginSun"] = null;
                new BLL.manager_log().Add(model.id, model.user_name, XYEnums.ActionEnum.Login.ToString(), "用户登录", siteConfig.id);
            }

            //写入Cookies
            int expires = 480;//过期时间，分钟
            Utils.CookieWrite("RememberName", "XYcms", DESEncrypt.Encrypt(model.user_name), expires);
            Utils.CookieWrite("UserName", "XYcms", DESEncrypt.Encrypt(model.user_name), expires);
            Utils.CookieWrite("UserId", "XYcms", DESEncrypt.Encrypt(model.id.ToString()), expires);
            Utils.CookieWrite("UserSiteIds", "XYcms", DESEncrypt.Encrypt(model.site_ids), expires);




            //获得用户信息：是否设置栏目权限及具体的栏目权限
            string user_enabled_column_auth = "0";  //当前用户是否开启栏目权限
            string user_column_auth = "0";  //当前用户的栏目(拥有的所有栏目权限)，逗号分开
            string user_column_limit = "0";//当前用户的栏目(启用用户限制的栏目)，逗号分开
            string user_column_limit_no = "0";//当前用户的栏目(未启用用户限制的栏目)，逗号分开

            user_enabled_column_auth = model.is_enabled_column_auth.ToString();
            if (model.is_enabled_column_auth == 1)
            {
                BLL.column_user_auth bll_column_user_auth = new BLL.column_user_auth();
                Model.column_user_auth model_column_user_auth = bll_column_user_auth.GetModel(model.id);
                if (model_column_user_auth != null && !string.IsNullOrWhiteSpace(model_column_user_auth.column_ids))
                    user_column_auth = model_column_user_auth.column_ids;

                BLL.article_category bll_cate = new BLL.article_category();
                DataSet ds = bll_cate.GetList(string.Format(" id in ({0}) ", user_column_auth));

                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        if (dr["is_limit_user"].ToString() == "1")
                        {
                            user_column_limit += dr["id"].ToString() + ",";
                        }
                        else if (dr["is_limit_user"].ToString() == "0")
                        {
                            user_column_limit_no += dr["id"].ToString() + ",";
                        }
                    }
                    user_column_limit = user_column_limit.TrimEnd(',');
                    user_column_limit_no = user_column_limit_no.TrimEnd(',');
                }
            }

            Utils.CookieWrite("user_enabled_column_auth", "XYcms", DESEncrypt.Encrypt(user_enabled_column_auth), expires);
            Utils.CookieWrite("user_column_auth", "XYcms", DESEncrypt.Encrypt(user_column_auth), expires);
            Utils.CookieWrite("user_column_limit", "XYcms", DESEncrypt.Encrypt(user_column_limit), expires);
            Utils.CookieWrite("user_column_limit_no", "XYcms", DESEncrypt.Encrypt(user_column_limit_no), expires);


            Response.Redirect("index.aspx");
            return;
        }

    }
}