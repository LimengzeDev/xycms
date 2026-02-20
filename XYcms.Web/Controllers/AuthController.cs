using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using XYcms.Common;
using XYcms.Web.UI;
using static System.Collections.Specialized.BitVector32;
using static System.Runtime.CompilerServices.RuntimeHelpers;

namespace XYcms.Web.Controllers
{
    [RoutePrefix("api/auth")]
    public class AuthController : ApiController
    {
        #region 用户登录
        [HttpPost]
        [Route("Login")]
        public IHttpActionResult Login([FromBody] JObject obj)
        {
            DataResult result = new DataResult();
            result.code = (int)CodeTable.ResultCode.Failed;
            result.msg = "失败";
            try
            {
                string username = obj["txtUserName"].ToString();
                string password = obj["txtPassword"].ToString();
                string code = obj["txtCode"].ToString().ToLower();

                HttpContext context = HttpContext.Current;

                //检查验证码
                if (string.IsNullOrEmpty(code))
                {
                    result.msg = "温馨提示：请输入验证码！";
                    return Ok(result);
                }
                if (code != DESEncrypt.Decrypt(Utils.CookieGet(XYKeys.SESSION_CODE, "XYcms")).ToLower())
                {
                    result.msg = "温馨提示：验证码错误！";
                    return Ok(result);
                }

                //检查用户名密码
                if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                {
                    result.msg = "温馨提示：请输入用户名或密码！";
                    return Ok(result);
                }


                //判断登录错误次数
                if (context.Session["AdminLoginSun"] != null && Convert.ToInt32(context.Session["AdminLoginSun"]) > 5)
                {
                    result.msg = "温馨提示：错误超过5次，关闭浏览器重新登录！";
                    return Ok(result);
                }

                BLL.manager bll = new BLL.manager();
                Model.manager model = bll.GetModel(username, password, true);
                if (model == null)
                {
                    if (context.Session["AdminLoginSun"] == null)
                    {
                        context.Session["AdminLoginSun"] = 1;
                    }
                    else
                    {
                        context.Session["AdminLoginSun"] = Convert.ToInt32(context.Session["AdminLoginSun"]) + 1;
                    }
                    //判断登录错误次数
                    if (context.Session["AdminLoginSun"] != null && Convert.ToInt32(context.Session["AdminLoginSun"]) > 5)
                    {
                        result.msg = "温馨提示：错误超过5次，关闭浏览器重新登录！";
                    }
                    else
                    {
                        result.msg = "温馨提示：用户名或密码有误，请重试！";
                    }
                    return Ok(result);
                }





                //域名限制
                BLL.sites bll_sites = new BLL.sites();
                string _domain = context.Request.Url.Authority.ToLower();
                Model.sites siteConfig = bll_sites.GetModelByDomain(_domain);

                //用户所在的站点不包括当前域名所属站点时，禁止登录
                if (model.site_ids != "0" && !model.site_ids.Contains(siteConfig.id.ToString()))
                {
                    result.msg = "温馨提示：用户名不存在，请重试！";
                    return Ok(result);
                }

                //用户session
                context.Session[XYKeys.SESSION_ADMIN_INFO] = model;
                context.Session.Timeout = 480;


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
                            throw new Exception("授权码不合法！");
                        }
                    }
                    catch
                    {
                        throw new Exception("授权码不合法！");
                    }

                    //认证LicenseKey
                    if (_isNeedAuth)
                    {
                        string _returnStr = "";//认证返回的结果

                        RequestHelper request = new RequestHelper();
                        string _postUrl = "http://api.jxncxy.com/api/auth.ashx";
                        string _postData = string.Format("action=AuthLicense&DomainName={0}&LicenseKey={1}&UserIP={2}&UserName={3}&Remarks={4}", DESEncrypt.Encrypt(_domain, CodeTable.EncryptKeyXYSys), siteConfig.RegisterCode, context.Request.UserHostAddress, model.user_name, "");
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
                    context.Response.Write("{\"status\": 0, \"msg\": \"登录错误：" + ex.Message + "！\"}");
                    context.Response.End();
                }
                */
                #endregion

                //写入登录日志
                //Model.siteconfig siteConfig = new BLL.siteconfig().loadConfig();
                //Model.sites siteConfig = new BLL.sites().GetModelCache(); //获得站点配置信息
                if (siteConfig.logstatus > 0)
                {
                    context.Session["AdminLoginSun"] = null;
                    new BLL.manager_log().Add(model.id, model.user_name, XYEnums.ActionEnum.Login.ToString(), "用户登录", siteConfig.id);
                }

                //写入Cookies
                int expires = 480;//过期时间，分钟
                Utils.CookieWrite("SiteId", "XYcms", DESEncrypt.Encrypt(siteConfig.id.ToString()), expires);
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

                result.code = (int)CodeTable.ResultCode.Succeed;
                result.msg = "登录成功！";
            }
            catch (Exception ex)
            {
                result.code = (int)CodeTable.ResultCode.Error;
                result.msg = "发生错误：" + ex.Message;
            }
            return Ok(result);
        }
        #endregion

        #region 退出登录
        [HttpPost]
        [Route("Logout")]
        public IHttpActionResult Logout()
        {
            DataResult result = new DataResult();
            result.code = (int)CodeTable.ResultCode.Succeed;
            result.msg = "成功";
            try
            {
                //更新一下站点信息缓存
                CacheHelper.Remove(XYKeys.CACHE_SITE_INFO_F(DESEncrypt.Decrypt(Utils.CookieGet("SiteId", "XYcms"))));

                //清除Session
                HttpContext.Current.Session[XYKeys.SESSION_ADMIN_INFO] = null;
                HttpContext.Current.Session.Clear();
                HttpContext.Current.Session.Abandon();
                //Utils.WriteCookie("UserName", "XYcms", -14400);

                //清除cookie
                HttpCookie aCookie;
                string cookieName;
                int limit = HttpContext.Current.Request.Cookies.Count;
                for (int i = 0; i < limit; i++)
                {
                    cookieName = HttpContext.Current.Request.Cookies[i].Name;
                    //article_list_view（内容显示方式）的cookie不清除
                    if (cookieName != "article_list_view")
                    {
                        aCookie = new HttpCookie(cookieName);
                        aCookie.Value = "";
                        aCookie.Expires = DateTime.Now.AddDays(-1);
                        HttpContext.Current.Response.Cookies.Add(aCookie);
                    }
                }
            }
            catch (Exception ex)
            {
                result.code = (int)CodeTable.ResultCode.Error;
                result.msg = "发生错误：" + ex.Message;
            }
            return Ok(result);
        }
        #endregion
    }
}
