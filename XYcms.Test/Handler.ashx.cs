using Senparc.Weixin.MP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Security;

namespace XYcms.Test
{
    /// <summary>
    /// Handler 的摘要说明
    /// </summary>
    public class Handler : IHttpHandler
    {
        /// <summary>
        /// 要与基本配置中的Token一致
        /// </summary>
        public string Token = "weixin";

        public void ProcessRequest(HttpContext context)
        {
            string signature = context.Request["signature"];
            string timestamp = context.Request["timestamp"];
            string nonce = context.Request["nonce"];
            string echostr = context.Request["echostr"];


            if (context.Request.HttpMethod == "GET")
            {
                //get method - 仅在微信后台填写URL验证时触发
                if (CheckSignature.Check(signature, timestamp, nonce, Token))
                {
                    context.Response.Write(echostr); //返回随机字符串则表示验证通过
                }
                else
                {
                    context.Response.Write("failed:" + signature + "," + CheckSignature.GetSignature(timestamp, nonce, Token));
                }
            }
            else if (context.Request.HttpMethod == "POST")
            {
                //判断Post方式请求
            }
        }

        #region 验证微信签名 保持默认即可
        //private bool CheckSignature(HttpContext context)
        //{
        //    string signature = context.Request.QueryString["signature"].ToString();
        //    string timestamp = context.Request.QueryString["timestamp"].ToString();
        //    string nonce = context.Request.QueryString["nonce"].ToString();
        //    string[] ArrTmp = { Token, timestamp, nonce };
        //    Array.Sort(ArrTmp);     //字典排序
        //    string tmpStr = string.Join("", ArrTmp);

        //    //已过时，弃用
        //    //tmpStr = FormsAuthentication.HashPasswordForStoringInConfigFile(tmpStr, "SHA1");
        //    using (var sha1 = SHA1.Create())
        //    {
        //        var result = sha1.ComputeHash(Encoding.UTF8.GetBytes(tmpStr));
        //        var strResult = BitConverter.ToString(result);
        //        tmpStr = strResult.Replace("-", "").ToUpper();
        //    }

        //    if (tmpStr == signature)
        //    {
        //        return true;
        //    }
        //    else
        //    {
        //        return false;
        //    }
        //}
        #endregion

        public bool IsReusable
        {
            get
            {
                return false;
            }
        }
    }
}