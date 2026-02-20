using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using XYcms.Common;

namespace XYcms.Test.ajax
{
    /// <summary>
    /// wx 的摘要说明
    /// </summary>
    public class wx : IHttpHandler
    {
        string appId = "wxe1e9a8a3f18a05b0";
        string appSecret = "0929c3dccd9ab0da1d8974bbf8e79d72";

        public void ProcessRequest(HttpContext context)
        {
            string action = context.Request.QueryString["action"];
            switch (action)
            {
                case "GetRediredtUrl":
                    GetRediredtUrl(context);
                    break;
                case "GetOpenId":
                    GetOpenId(context);
                    break;
                case "SendTemplateMessage":
                    SendTemplateMessage(context);
                    break;
            }
        }

        private void GetRediredtUrl(HttpContext context)
        {
            string redirect_uri = context.Request.QueryString["url"];
            string url = "https://open.weixin.qq.com/connect/oauth2/authorize?appid=" + appId + "&redirect_uri=" + redirect_uri + "&response_type=code&scope=snsapi_base&state=wx#wechat_redirect";
            context.Response.Write(url);
        }

        private void GetOpenId(HttpContext context)
        {
            string code = context.Request.QueryString["code"];
            string url = "https://api.weixin.qq.com/sns/oauth2/access_token?appid=" + appId + "&secret=" + appSecret + "&code=" + code + "&grant_type=authorization_code";

            context.Response.Write(RequestHelper.RequestWithPost(url, ""));
        }

        private void SendTemplateMessage(HttpContext context)
        {
            string data = context.Request.Form["data"];

            JavaScriptSerializer jss = new JavaScriptSerializer();

            string access_token = jss.Deserialize<token>(GetAccessToken()).access_token;

            string url = $"https://api.weixin.qq.com/cgi-bin/message/template/send?access_token={access_token}";

            context.Response.Write(RequestHelper.RequestWithPost(url, data));
        }

        //重新获取AccessToken
        private string GetAccessToken()
        {
            string url = $"https://api.weixin.qq.com/cgi-bin/token?grant_type=client_credential&appid={appId}&secret={appSecret}";

            return RequestHelper.RequestWithGet(url);
        }

        //获取公众号配置
        private void GetAccountConfig(HttpContext context)
        {

        }


        public class token
        {
            public string access_token { get; set; }
            public string expires_in { get; set; }
        }


        /// <summary>  
        /// 定义模版中的字段属性（需与微信模版中的一致）  
        /// </summary>  
        public class TemplateMsgData
        {
            //接收者openid
            public string touser { get; set; }
            //模板ID

            public string template_id { get; set; }
            //跳小程序所需数据，不需跳小程序可不用传该数据
            public string miniprogram { get; set; }
            //模板跳转链接
            public string url { get; set; }
            //模板数据
            /* 数据结构
              {
                   "first": {
                       "value":"恭喜你购买成功！",
                       "color":"#173177"
                   },
                   "keyword1":{
                       "value":"巧克力",
                       "color":"#173177"
                   }
                }
             */
            public string data { get; set; }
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