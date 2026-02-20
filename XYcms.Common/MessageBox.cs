using System;
using System.Text;

namespace XYcms.Common
{
    /// <summary>
    /// 显示消息提示对话框。
    /// 
    /// 
    /// </summary>
    public class MessageBox
    {
        private MessageBox()
        {
        }

        /// <summary>
        /// 显示消息提示对话框
        /// </summary>
        /// <param name="page">当前页面指针，一般为this</param>
        /// <param name="msg">提示信息</param>
        public static void Show(System.Web.UI.Page page, string msg)
        {
            page.ClientScript.RegisterStartupScript(page.GetType(), "message", "<script language='javascript' defer>alert('" + msg.Replace("'", "").Replace("\r\n", "") + "');</script>");
        }

        /// <summary>
        /// 控件点击 消息确认提示框
        /// </summary>
        /// <param name="page">当前页面指针，一般为this</param>
        /// <param name="msg">提示信息</param>
        public static void ShowConfirm(System.Web.UI.WebControls.WebControl Control, string msg)
        {
            //Control.Attributes.Add("onClick","if (!window.confirm('"+msg+"')){return false;}");
            Control.Attributes.Add("onclick", "return confirm('" + msg + "');");
        }
        /// <summary>
        /// 显示消息提示对话框，并进行页面跳转
        /// </summary>
        /// <param name="page">当前页面指针，一般为this</param>
        /// <param name="msg">提示信息</param>
        /// <param name="url">跳转的目标URL</param>
        public static void ShowConfirmAndRedirect(System.Web.UI.Page page, string msg, string url)
        {
            //StringBuilder Builder=new StringBuilder();
            //Builder.Append("<script language='javascript' defer>");
            //Builder.AppendFormat("alert('{0}');",msg);
            //Builder.AppendFormat("window.location='{0}'",url);
            //Builder.Append("</script>");
            //page.ClientScript.RegisterStartupScript(page.GetType(), "message", Builder.ToString());
            page.ClientScript.RegisterStartupScript(page.GetType(), "message", "<script language='javascript' defer>if(confirm('" + msg + "')){window.location=\"" + url + "\";}</script>");

        }
        /// <summary>
        /// 显示消息提示对话框，并进行页面跳转
        /// </summary>
        /// <param name="page">当前页面指针，一般为this</param>
        /// <param name="msg">提示信息</param>
        /// <param name="url">跳转的目标URL</param>
        public static void ShowAndRedirect(System.Web.UI.Page page, string msg, string url)
        {
            //StringBuilder Builder=new StringBuilder();
            //Builder.Append("<script language='javascript' defer>");
            //Builder.AppendFormat("alert('{0}');",msg);
            //Builder.AppendFormat("window.location='{0}'",url);
            //Builder.Append("</script>");
            //page.ClientScript.RegisterStartupScript(page.GetType(), "message", Builder.ToString());
            page.ClientScript.RegisterStartupScript(page.GetType(), "message", "<script language='javascript' defer>alert('" + msg + "');window.location=\"" + url + "\"</script>");

        }

        /// <summary>
        /// 显示消息提示对话框，并进行页面跳转
        /// </summary>
        /// <param name="page">当前页面指针，一般为this</param>
        /// <param name="msg">提示信息</param>
        /// <param name="url">跳转的目标URL</param>
        public static void ShowAndRedirect(System.Web.UI.Page page, string msg, string url, bool newWindowOpen)
        {
            StringBuilder Builder = new StringBuilder();
            Builder.Append("<script language='javascript' defer>");
            Builder.AppendFormat("alert('{0}');", msg);
            if (newWindowOpen)
                Builder.AppendFormat("top.location.href='{0}'", url);
            else
                Builder.AppendFormat("location.href='{0}'", url);
            Builder.Append("</script>");
            page.ClientScript.RegisterStartupScript(page.GetType(), "message", Builder.ToString());

        }

        /// <summary>
        /// 显示消息提示对话框，并进行页面跳转
        /// </summary>
        /// <param name="page">当前页面指针，一般为this</param>
        /// <param name="msg">提示信息</param>
        /// <param name="url">跳转的目标URL</param>
        public static void ShowAndRedirect(System.Web.UI.Page page, string url, bool newWindowOpen)
        {
            StringBuilder Builder = new StringBuilder();
            Builder.Append("<script language='javascript' defer>");
            if (newWindowOpen)
                Builder.AppendFormat("top.location.href='{0}'", url);
            else
                Builder.AppendFormat("location.href='{0}'", url);
            Builder.Append("</script>");
            page.ClientScript.RegisterStartupScript(page.GetType(), "message", Builder.ToString());

        }

        /// <summary>
        /// 输出自定义脚本信息
        /// </summary>
        /// <param name="page">当前页面指针，一般为this</param>
        /// <param name="script">输出脚本</param>
        public static void ResponseScript(System.Web.UI.Page page, string script)
        {
            //page.ClientScript.RegisterStartupScript(page.GetType(), "message", "<script language=JavaScript>CloseColorbox();</script>");
            page.ClientScript.RegisterStartupScript(page.GetType(), "refresh", "<script language='javascript'>" + script + "</script>");

        }

        /// <summary>
        /// 输出自定义脚本信息,updatepanel专用
        /// </summary>
        /// <param name="page">当前页面指针，一般为this</param>
        /// <param name="script">输出脚本</param>
        public static void ResponseScript(System.Web.UI.Page page, System.Web.UI.Control control, string script)
        {
            System.Web.UI.ScriptManager.RegisterStartupScript(control, page.GetType(), "MyScript", script, true);
        }
    }
}
