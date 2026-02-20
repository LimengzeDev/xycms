using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Web;
using System.Web.Http;
using System.Web.SessionState;
using XYcms.Common;

namespace XYcms.Web.Controllers
{
    public class ApiBaseController : ApiController, IRequiresSessionState
    {
        protected internal Model.sites siteConfig;//后台管理员要获取到的配置，如是后台管理不应该根据域名来获取，应该通过site_id自行获取
        protected string _UserSiteIds, _strIdInListWhere = "", _strSiteIdInListWhere;
        protected bool user_enabled_column_auth = false;  //当前用户是否开启栏目权限
        protected string user_column_auth = "0";  //当前用户的栏目，逗号分开
        protected string user_column_limit = "0";//当前用户的栏目(启用用户限制的栏目)，逗号分开
        protected string user_column_limit_no = "0";//当前用户的栏目(未启用用户限制的栏目)，逗号分开

        HttpContext context = System.Web.HttpContext.Current;

        public ApiBaseController()
        {
            siteConfig = new BLL.sites().GetModelCache(); //获得站点配置信息（从缓存中获取的根据域名而来的）

            //获得管理员登录的cookie值UserSiteIds
            _UserSiteIds = DESEncrypt.Decrypt(Utils.CookieGet("UserSiteIds", "XYcms"));
            if (string.IsNullOrWhiteSpace(_UserSiteIds) || _UserSiteIds == "0")
            {
                _UserSiteIds = "";
                _strIdInListWhere = "";
                _strSiteIdInListWhere = "";
            }
            else
            {
                _UserSiteIds = _UserSiteIds.TrimEnd(',');
                _strIdInListWhere = string.Format(" id in ({0}) ", _UserSiteIds);
                _strSiteIdInListWhere = string.Format(" site_id in ({0}) ", _UserSiteIds);
            }
        }

        /// <summary>
        /// 控制器初始化时执行登录验证（所有Action执行前触发）
        /// </summary>
        /// <param name="controllerContext">控制器上下文</param>
        protected override void Initialize(System.Web.Http.Controllers.HttpControllerContext controllerContext)
        {
            base.Initialize(controllerContext);
            DataResult result = new DataResult();

            try
            {
                // ========== 登录验证逻辑 ==========
                if (!int.TryParse(DESEncrypt.Decrypt(Utils.CookieGet("UserId", "XYcms")), out int _UserId))
                {
                    Clear();

                    result.code = (int)CodeTable.ResultCode.UnAuth;
                    result.msg = "没有登录";

                    //直接操作底层响应
                    var context = System.Web.HttpContext.Current;
                    context.Response.Write(JsonConvert.SerializeObject(result, Formatting.None));
                    context.Response.ContentType = "application/json";
                    context.Response.End();
                }
            }
            catch (Exception ex)
            {
                result.code = (int)CodeTable.ResultCode.Error;
                result.msg = "发生错误：" + ex.Message;
                //直接操作底层响应
                var context = System.Web.HttpContext.Current;
                context.Response.Write(JsonConvert.SerializeObject(result, Formatting.None));
                context.Response.ContentType = "application/json";
                context.Response.End();
            }
        }

        #region 清除登录信息
        /// <summary>
        /// 清除登录信息
        /// </summary>
        /// <param name="context"></param>
        private void Clear()
        {
            HttpContext context = HttpContext.Current;
            //清除Session
            context.Session?.Clear();
            context.Session?.Abandon();

            //清除cookie
            HttpCookie aCookie;
            string cookieName;
            int limit = context.Request.Cookies.Count;
            for (int i = 0; i < limit; i++)
            {
                cookieName = context.Request.Cookies[i].Name;

                aCookie = new HttpCookie(cookieName);
                aCookie.Value = "";
                aCookie.Expires = DateTime.Now.AddDays(-1);
                context.Response.Cookies.Add(aCookie);
            }
        }
        #endregion

        #region 写入系统日志表
        /// <summary>
        /// 写入系统日志表
        /// </summary>
        /// <param name="actionName">操作名称</param>
        /// <param name="remark">操作说明</param>
        /// <param name="stausCode">状态码</param>
        public void WriteSysLog(string actionName, string remark, int stausCode)
        {
            try
            {
                //HttpContext context = HttpContext.Current;
                //BLL.sys_log bll = new BLL.sys_log();
                //Model.sys_log model = new Model.sys_log();
                //model.user_id = UserInfo.Id;
                //model.user_cname = UserInfo.Cname;
                //string _ip = context.Request.UserHostAddress;
                //model.user_ip = _ip == "::1" ? "127.0.0.1" : _ip;
                ////model.browser = $"{context.Request.Browser.Browser} v{context.Request.Browser.Version}";
                //model.browser = Utils.GetBrowserByUserAgent(context.Request.UserAgent);
                //model.OS = Utils.GetOSNameByUserAgent(context.Request.UserAgent);
                //model.add_time = DateTime.Now;

                //model.UrlReferrer = context.Request.UrlReferrer?.AbsoluteUri;
                ////model.UrlReferrer = context.Request.UrlReferrer.AbsolutePath;
                ////model.UrlReferrerArgs = context.Request.UrlReferrer.Query;

                //model.CallMethod = context.Request.Url.AbsolutePath;
                //model.CallMethodArgs = context.Request.Url.Query.TrimStart('?');

                //model.RequestType = context.Request.HttpMethod;
                //model.module_id = "";
                //model.action_name = actionName;
                //model.remark = remark;
                //model.StausText = EnumDescription.GetDescription((CodeTable.ResultCode)stausCode);
                //model.ColumnId = ColumnId;
                //model.ColumnPath = ColumnPath;

                //bll.Add(model);
            }
            catch (Exception ex)
            {
                log4net.ILog _log = log4net.LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
                _log.Error($"写入日志方法发生错误:WriteSysLog({actionName},{ex.Message},{500});");
            }
        }
        #endregion


        #region 公共属性

        #region 取得管理员信息
        /// <summary>
        /// 取得管理员信息
        /// </summary>
        public Model.manager AdminInfo
        {
            get
            {
                if (IsAdminLogin())
                {
                    Model.manager model = HttpContext.Current.Session[XYKeys.SESSION_ADMIN_INFO] as Model.manager;
                    return model;
                }
                else
                    throw new Exception("登录超时，请重新登录！");
            }
        }
        #endregion

        #region 获得当前用户UserId
        /// <summary>
        /// 得到当前用户ID
        /// </summary>
        public int UserId
        {
            get
            {
                if (int.TryParse(DESEncrypt.Decrypt(Utils.CookieGet("UserId", "XYcms")), out int _userId))
                    return _userId;
                else
                    throw new Exception("登录超时，请重新登录！");
            }
        }
        #endregion

        #region 获得当前用户UserName
        /// <summary>
        /// 得到当前用户ID
        /// </summary>
        public string UserName
        {
            get
            {
                if (Utils.CookieGet("UserName", "XYcms") != null)
                    return DESEncrypt.Decrypt(Utils.CookieGet("UserName", "XYcms"));
                else
                    throw new Exception("登录超时，请重新登录！");
            }
        }
        #endregion


        /// <summary>
        /// 系统配置Model
        /// </summary>
        public Model.sys_config ConfigInfo
        {
            get
            {
                if (Utils.CookieGet("auth_ConfigInfo") != null)
                    return JsonHelper.DeserializeObject<Model.sys_config>(DESEncrypt.Decrypt(Utils.CookieGet("auth_ConfigInfo")));
                else
                    throw new Exception("登录超时，请重新登录！");
            }
        }

        #endregion

        #region 公共方法

        #region 判断管理员是否已经登录(解决Session超时问题)============================================
        /// <summary>
        /// 判断管理员是否已经登录(解决Session超时问题)
        /// </summary>
        public bool IsAdminLogin()
        {
            //如果Session为Null
            if (context.Session[XYKeys.SESSION_ADMIN_INFO] != null)
            {
                return true;
            }
            else
            {
                //检查Cookies
                string _userName = Utils.CookieGet("UserName", "XYcms");
                string _userId = Utils.CookieGet("UserId", "XYcms");
                if (_userName != "" && _userId != "")
                {
                    BLL.manager bll = new BLL.manager();
                    Model.manager model = bll.GetModel(_userName);
                    if (model != null)
                    {
                        context.Session[XYKeys.SESSION_ADMIN_INFO] = model;
                        return true;
                    }
                }
            }
            return false;
        }
        #endregion

        /// <summary>
        /// 检查管理员权限(无权限会弹出提示)
        /// </summary>
        /// <param name="nav_name">菜单名称</param>
        /// <param name="action_type">操作类型</param>
        public void ChkAdminLevel(string nav_name, string action_type)
        {
            //检查角色权限
            BLL.manager_role bll = new BLL.manager_role();
            bool result = bll.Exists(AdminInfo.role_id, nav_name, action_type);
            if (!result)
            {
                //检查用户权限
                BLL.manager bll_manager = new BLL.manager();
                result = bll_manager.Exists(AdminInfo.id, nav_name, action_type);
                if (!result)
                {
                    string msgbox = string.Format("parent.jsdialog(\"错误提示\", \"您没有该页面的 {0} 操作权限！\", \"back\")", XYEnums.GetActionTypeTxt(action_type));
                    context.Response.Write("<script type=\"text/javascript\">" + msgbox + "</script>");
                    context.Response.End();
                }
            }
        }

        /// <summary>
        /// 检查管理员权限(只作判断用)
        /// </summary>
        /// <param name="nav_name">菜单名称</param>
        /// <param name="action_type">操作类型</param>
        public bool ChkHasAuth(string nav_name, string action_type)
        {
            bool _flag = false;
            //检查角色权限
            BLL.manager_role bll = new BLL.manager_role();
            bool result = bll.Exists(AdminInfo.role_id, nav_name, action_type);
            _flag = result;
            if (!result)
            {
                //检查用户权限
                BLL.manager bll_manager = new BLL.manager();
                result = bll_manager.Exists(AdminInfo.id, nav_name, action_type);
                _flag = result;
            }
            return _flag;
        }

        /// <summary>
        /// 检查管理员栏目权限(给变量赋值，需要的时候调用)
        /// </summary>
        public void ChkUserColumnAuth()
        {
            #region old
            //获得用户信息：是否设置栏目权限及具体的栏目权限
            //Model.manager user_model = GetAdminInfo();
            //user_enabled_column_auth = user_model.is_enabled_column_auth == 1 ? true : false;
            //if (user_enabled_column_auth)
            //{
            //    BLL.column_user_auth bll_column_user_auth = new BLL.column_user_auth();
            //    Model.column_user_auth model_column_user_auth = bll_column_user_auth.GetModel(user_model.id);
            //    if (model_column_user_auth != null && !string.IsNullOrWhiteSpace(model_column_user_auth.column_ids))
            //        user_column_auth = model_column_user_auth.column_ids;
            //    else
            //    {
            //        string msgbox = "parent.jsdialog(\"错误提示\", \"如要启用栏目权限，至少需要勾选一个栏目！\", \"\")";
            //        Response.Write("<script type=\"text/javascript\">" + msgbox + "</script>");
            //        Response.End();
            //    }

            //} 
            #endregion

            #region new
            user_enabled_column_auth = DESEncrypt.Decrypt(Utils.CookieGet("user_enabled_column_auth", "XYcms")) == "1" ? true : false;
            user_column_auth = DESEncrypt.Decrypt(Utils.CookieGet("user_column_auth", "XYcms"));
            user_column_limit = DESEncrypt.Decrypt(Utils.CookieGet("user_column_limit", "XYcms"));
            user_column_limit_no = DESEncrypt.Decrypt(Utils.CookieGet("user_column_limit_no", "XYcms"));
            #endregion
        }

        /// <summary>
        /// 写入管理日志
        /// </summary>
        /// <param name="action_type"></param>
        /// <param name="remark"></param>
        /// <returns></returns>
        public bool AddAdminLog(string action_type, string remark)
        {
            if (siteConfig.logstatus > 0)
            {
                int site_id = Utils.ObjToInt(DESEncrypt.Decrypt(Utils.CookieGet(DESEncrypt.Encrypt("SiteId"))), 0);
                int newId = new BLL.manager_log().Add(UserId, UserName, action_type, remark, site_id);
                if (newId > 0)
                {
                    return true;
                }
            }
            return false;
        }

        #endregion
    }
}