using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using XYcms.Common;

namespace XYcms.Web.admin.ajax
{
    /// <summary>
    /// GetPinYin 的摘要说明
    /// </summary>
    public class GetPinYin : IHttpHandler
    {

        public void ProcessRequest(HttpContext context)
        {
            try
            {
                if (Utils.CookieGet("UserName") != "")
                {
                    string _chars = context.Request.QueryString["chars"];
                    int _first = XYRequest.GetQueryInt("first", 0);//0全拼，大于0首字母
                    if (_first > 0)
                        context.Response.Write(PinYin.GetPinYinFirst(_chars).ToLower());
                    else
                        context.Response.Write(PinYin.GetPinYin(_chars).ToLower());
                }
                else
                {
                    throw new Exception("登录过期");
                }
            }
            catch
            {
                context.Response.Write("");
            }
        }

        public bool IsReusable
        {
            get
            {
                return false;
            }
        }
    }
}