using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace XYcms.Common
{
    /// <summary>
    /// HTTP请求帮助类
    /// </summary>
    public static class RequestHelper
    {
        /// <summary>
        /// 指定代理
        /// </summary>
        public static WebProxy SetProxy { get; set; }
        /// <summary>
        /// 指定编码方式
        /// </summary>
        public static Encoding RequestEncoding
        {
            get { return defaultCode; }
            set { defaultCode = value; }
        }

        private static Encoding defaultCode = Encoding.UTF8;
        /// <summary>
        /// 通过get方式发送请求
        /// </summary>
        /// <param name="url"></param>
        /// <returns></returns>
        public static string RequestWithGet(string url)
        {
            try
            {
                //开始发送
                var httpReq = (HttpWebRequest)WebRequest.Create(new Uri(url));
                if (SetProxy != null)
                {
                    ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
                    httpReq.Proxy = SetProxy;
                }
                httpReq.Method = "GET";
                var response = (HttpWebResponse)httpReq.GetResponse();
                var reader = new StreamReader(response.GetResponseStream());
                var str = reader.ReadToEnd();
                reader.Close();
                return str;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }


        /// <summary>
        /// 通过HttpRequest发送post请求
        /// </summary>
        /// <param name="url"></param>
        /// <param name="transData"></param>
        /// <param name="type">发送的类型一般为：application/x-www-form-urlencoded或者text/xml </param>
        /// <returns></returns>
        public static string RequestWithPost(string url, string transData, string type = "application/x-www-form-urlencoded")
        {
            try
            {
                // 不添加该行代码 ，.NET系统调用时出现服务器提交了协议冲突. 
                ServicePointManager.Expect100Continue = false;
                var requestUri = new Uri(url);
                if (requestUri.Scheme == "https")
                {
                    ServicePointManager.ServerCertificateValidationCallback = CheckValidationResult;
                }
                //开始发送
                var httpReq = (HttpWebRequest)WebRequest.Create(requestUri);
                if (SetProxy != null)
                {
                    ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
                    httpReq.Proxy = SetProxy;
                }
                httpReq.Method = "POST";
                //httpReq.AllowAutoRedirect = false;
                //httpReq.AllowWriteStreamBuffering = false;
                //httpReq.KeepAlive = false;
                httpReq.ContentType = type;
                var bytes = RequestEncoding.GetBytes(transData);
                httpReq.ContentLength = bytes.Length;
                var requestStream = httpReq.GetRequestStream();
                requestStream.Write(bytes, 0, bytes.Length);
                requestStream.Flush();
                var response = (HttpWebResponse)httpReq.GetResponse();
                var responseStream = response.GetResponseStream();
                var reader = new StreamReader(responseStream, RequestEncoding);
                string responseText = reader.ReadToEnd();
                return responseText;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }

        }

        private static bool CheckValidationResult(Object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
        {
            if ((sslPolicyErrors & SslPolicyErrors.RemoteCertificateNotAvailable) != SslPolicyErrors.RemoteCertificateNotAvailable)
                return true;
            throw new Exception("通讯异常");
        }
    }
}
