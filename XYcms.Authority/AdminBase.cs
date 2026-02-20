using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Security;
using XYcms.Common;

namespace XYcms.Authority
{
    public class AdminBase : System.Web.UI.Page
    {
        protected internal Model.sites siteConfig;//后台管理员要获取到的配置，如是后台管理不应该根据域名来获取，应该通过site_id自行获取
        protected string _UserSiteIds, _strIdInListWhere = "", _strSiteIdInListWhere;
        protected bool user_enabled_column_auth = false;  //当前用户是否开启栏目权限
        protected string user_column_auth = "0";  //当前用户的栏目，逗号分开
        protected string user_column_limit = "0";//当前用户的栏目(启用用户限制的栏目)，逗号分开
        protected string user_column_limit_no = "0";//当前用户的栏目(未启用用户限制的栏目)，逗号分开

        public AdminBase()
        {
            // 获取请求来源页面地址，可作页面权限判断
            //HttpContext.Current.Request.ServerVariables["HTTP_Referer"]

            this.PreInit += new EventHandler(AdminBase_PreInit);
            //this.Error += new EventHandler(AdminBase_Error);
            //this.PreRender += new EventHandler(AdminBase_PreRender);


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



        #region 页面的访问权限（登录判断）
        /// <summary>
        /// 权限验证
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void AdminBase_PreInit(object sender, EventArgs e)
        {
            //判断管理员是否登录
            if (!IsAdminLogin())
            {
                //Response.Write("<script>parent.location.href='/admin/login.html'</script>");
                //Response.End();
                throw new Exception("登录超时，请重新登录！");
            }
        }
        #endregion

        #region 用于错误处理
        /// <summary>
        /// 用于错误处理
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void AdminBase_Error(object sender, EventArgs e)
        {
            string _ErrStr = HttpContext.Current.Server.GetLastError().Message;
            HttpContext.Current.Session["SiteError"] = _ErrStr;
            HttpContext.Current.Server.ClearError();
            if (_ErrStr.Contains("登录超时") || _ErrStr.Contains("重新登录"))
            {
                FormsAuthentication.SignOut();//注消
                HttpContext.Current.Session["AuthorityStr"] = null;
                HttpContext.Current.Server.Transfer("/error.aspx?id=-1");
            }
            else if (_ErrStr.Contains("不存在") || _ErrStr.Contains("为空"))
            {
                HttpContext.Current.Server.Transfer("/error.aspx?id=-2");
            }
            else
                HttpContext.Current.Server.Transfer("/error.aspx");
            base.OnError(e);
        }
        #endregion

        #region 写入访问记录表
        /// <summary>
        /// 应用程序将要呈现Page对象
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void AdminBase_PreRender(object sender, EventArgs e)
        {
            //写入访问记录表
        }
        #endregion

        #region 当页面加载完成时触发
        /// <summary>
        /// 在页面加载结束后判断用户活动时间
        /// </summary>
        /// <param name="e"></param>
        protected override void OnLoadComplete(EventArgs e)
        {
            if (User.Identity.IsAuthenticated)
            {

            }

            base.OnLoadComplete(e);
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
                    Model.manager model = Session[XYKeys.SESSION_ADMIN_INFO] as Model.manager;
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
                if (int.TryParse(DESEncrypt.Decrypt(Utils.CookieGet("UserId")), out int _userId))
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
                if (Utils.CookieGet("UserName") != null)
                    return DESEncrypt.Decrypt(Utils.CookieGet("UserName"));
                else
                    throw new Exception("登录超时，请重新登录！");
            }
        }
        #endregion

        /// <summary>
        /// 用户权限字符串：|01|02|03|
        /// </summary>
        public string UserAuth
        {
            get
            {
                //if (HttpContext.Current.Session["auth_AuthorityStr"] != null)
                //    return DESEncrypt.Decrypt(HttpContext.Current.Session["auth_AuthorityStr"].ToString());
                if (Utils.CookieGet("auth_AuthorityStr") != null)
                    return DESEncrypt.Decrypt(Utils.CookieGet("auth_AuthorityStr"));
                else
                    throw new Exception("登录超时，请重新登录！");
            }
        }
        /// <summary>
        /// 移动端用户权限字符串：|01|02|03|
        /// </summary>
        public string UserAuthM
        {
            get
            {
                //if (HttpContext.Current.Session["auth_AuthorityMStr"] != null)
                //    return DESEncrypt.Decrypt(HttpContext.Current.Session["auth_AuthorityMStr"].ToString());
                if (Utils.CookieGet("auth_AuthorityMStr") != null)
                    return DESEncrypt.Decrypt(Utils.CookieGet("auth_AuthorityMStr"));
                else
                    throw new Exception("登录超时，请重新登录！");
            }
        }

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
            if (Session[XYKeys.SESSION_ADMIN_INFO] != null)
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
                        Session[XYKeys.SESSION_ADMIN_INFO] = model;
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
                    Response.Write("<script type=\"text/javascript\">" + msgbox + "</script>");
                    Response.End();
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