using System;
using System.Collections.Generic;
using System.Text;
using System.Web;
using System.Web.UI.WebControls;
using XYcms.Common;

namespace XYcms.Web.UI
{
    public class ManagePage : System.Web.UI.Page
    {
        protected internal Model.sites siteConfig;//后台管理员要获取到的配置，如是后台管理不应该根据域名来获取，应该通过site_id自行获取
        protected string _UserSiteIds, _strIdInListWhere = "", _strSiteIdInListWhere;
        protected bool user_enabled_column_auth = false;  //当前用户是否开启栏目权限
        protected string user_column_auth = "0";  //当前用户的栏目，逗号分开
        protected string user_column_limit = "0";//当前用户的栏目(启用用户限制的栏目)，逗号分开
        protected string user_column_limit_no = "0";//当前用户的栏目(未启用用户限制的栏目)，逗号分开


        public ManagePage()
        {
            this.Load += new EventHandler(ManagePage_Load);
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

        private void ManagePage_Load(object sender, EventArgs e)
        {
            //判断管理员是否登录
            if (!IsAdminLogin())
            {
                //Response.Write("<script>parent.location.href='" + siteConfig.webpath + siteConfig.webmanagepath + "/login.aspx'</script>");
                Response.Write("<script>parent.location.href='/admin/login.html'</script>");
                Response.End();
            }
        }

        #region 管理员============================================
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

        /// <summary>
        /// 取得管理员信息
        /// </summary>
        public Model.manager GetAdminInfo()
        {
            if (IsAdminLogin())
            {
                Model.manager model = Session[XYKeys.SESSION_ADMIN_INFO] as Model.manager;
                if (model != null)
                {
                    return model;
                }
            }
            return null;
        }

        /// <summary>
        /// 检查管理员权限(无权限会弹出提示)
        /// </summary>
        /// <param name="nav_name">菜单名称</param>
        /// <param name="action_type">操作类型</param>
        public void ChkAdminLevel(string nav_name, string action_type)
        {
            Model.manager model = GetAdminInfo();
            //检查角色权限
            BLL.manager_role bll = new BLL.manager_role();
            bool result = bll.Exists(model.role_id, nav_name, action_type);
            if (!result)
            {
                //检查用户权限
                BLL.manager bll_manager = new BLL.manager();
                result = bll_manager.Exists(model.id, nav_name, action_type);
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
            Model.manager model = GetAdminInfo();
            //检查角色权限
            BLL.manager_role bll = new BLL.manager_role();
            bool result = bll.Exists(model.role_id, nav_name, action_type);
            _flag = result;
            if (!result)
            {
                //检查用户权限
                BLL.manager bll_manager = new BLL.manager();
                result = bll_manager.Exists(model.id, nav_name, action_type);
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
                Model.manager model = GetAdminInfo();
                int site_id = Utils.ObjToInt(DESEncrypt.Decrypt(Utils.CookieGet(DESEncrypt.Encrypt("SiteId"))), 0);
                int newId = new BLL.manager_log().Add(model.id, model.user_name, action_type, remark, site_id);
                if (newId > 0)
                {
                    return true;
                }
            }
            return false;
        }

        #endregion

        #region JS提示============================================
        /// <summary>
        /// 添加编辑删除提示
        /// </summary>
        /// <param name="msgtitle">提示文字</param>
        /// <param name="url">返回地址</param>
        protected void JscriptMsg(string msgtitle, string url)
        {
            string msbox = "parent.jsprint(\"" + msgtitle.Replace("\r\n", "") + "\", \"" + url + "\")";
            ClientScript.RegisterClientScriptBlock(Page.GetType(), "JsPrint", msbox, true);
        }
        /// <summary>
        /// 带回传函数的添加编辑删除提示
        /// </summary>
        /// <param name="msgtitle">提示文字</param>
        /// <param name="url">返回地址</param>
        /// <param name="callback">JS回调函数</param>
        protected void JscriptMsg(string msgtitle, string url, string callback)
        {
            string msbox = "parent.jsprint(\"" + msgtitle.Replace("\r\n", "") + "\", \"" + url + "\", " + callback + ")";
            ClientScript.RegisterClientScriptBlock(Page.GetType(), "JsPrint", msbox, true);
        }
        #endregion

    }
}
