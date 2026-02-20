using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using XYcms.Common;

namespace XYcms.Web.admin
{
    public partial class logout : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            int site_id = Utils.ObjToInt(DESEncrypt.Decrypt(Utils.CookieGet(DESEncrypt.Encrypt("SiteId"))), 0);
            try
            {
                if (string.IsNullOrWhiteSpace(Utils.CookieGet("UserName", "XYcms")))
                {
                    //写入日志
                    new BLL.manager_log().Add(Utils.StrToInt(Utils.CookieGet("UserId", "XYcms"), 0), Utils.CookieGet("UserName", "XYcms"), XYEnums.ActionEnum.Logout.ToString(), "退出登录", site_id);
                }
            }
            catch (Exception ex)
            {
            }
            finally
            {
                //更新一下站点信息缓存
                CacheHelper.Remove(XYKeys.CACHE_SITE_INFO_F(site_id));

                //清除Session
                Session[XYKeys.SESSION_ADMIN_INFO] = null;
                Session.Clear();
                Session.Abandon();
                //Utils.WriteCookie("UserName", "XYcms", -14400);

                //清除cookie
                HttpCookie aCookie;
                string cookieName;
                int limit = Request.Cookies.Count;
                for (int i = 0; i < limit; i++)
                {
                    cookieName = Request.Cookies[i].Name;
                    //article_list_view（内容显示方式）、article_page_size（文章列表每页显示条数）的cookie不清除
                    if (cookieName != "article_list_view" && cookieName != "article_page_size")
                    {
                        aCookie = new HttpCookie(cookieName);
                        aCookie.Value = "";
                        aCookie.Expires = DateTime.Now.AddDays(-1);
                        Response.Cookies.Add(aCookie);
                    } 
                }
                //Response.Redirect("login.aspx");
                Response.Redirect("/admin/login.html");
            }
        }
    }
}