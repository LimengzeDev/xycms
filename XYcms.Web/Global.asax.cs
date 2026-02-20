using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Routing;
using System.Web.Security;
//using System.Web.SessionState;

namespace XYcms.Web
{
    public class Global : System.Web.HttpApplication
    {

        protected void Application_Start(object sender, EventArgs e)
        {
            // 注册 Web API 配置（单独在WebApiConfig配置时必须）
            GlobalConfiguration.Configure(WebApiConfig.Register);

            /*
            #region Web API 2配置(直接在Global，也可以单独在WebApiConfig配置)
            // 在应用程序启动时运行的代码
            var config = GlobalConfiguration.Configuration;

            // Web API 特性路由（放在前面，优先级更高）
            config.MapHttpAttributeRoutes();


            //传统路由
            #region Api控制器
            RouteTable.Routes.MapHttpRoute(
               name: "DataSyncApi",
               routeTemplate: "sync/{controller}/{action}/{id}",
               defaults: new
               {
                   action = RouteParameter.Optional,
                   id = RouteParameter.Optional
               }
            );

            RouteTable.Routes.MapHttpRoute(
               name: "DefaultApi",
               routeTemplate: "api/{controller}/{action}/{id}",
               defaults: new
               {
                   action = RouteParameter.Optional,
                   id = RouteParameter.Optional
               }
            );

            #endregion


            //配置 Newtonsoft.Json 全局时间格式
            // 获取 Web API 默认的 JSON 格式化器（Newtonsoft.Json）
            var jsonFormatter = config.Formatters.JsonFormatter;
            // 设置全局序列化配置
            jsonFormatter.SerializerSettings = new JsonSerializerSettings
            {
                DateFormatString = "yyyy-MM-dd HH:mm:ss", // 时间格式
                DateTimeZoneHandling = DateTimeZoneHandling.Local, // 时区处理（Local/Utc）
                //可选：忽略循环引用
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore
            };

            // 禁用默认的 XML 格式化器,移除 XML 格式化器，只保留 JSON
            config.Formatters.Remove(config.Formatters.XmlFormatter);

            config.EnsureInitialized(); 
            #endregion

            */

        }
        // Web API 2启用Session核心：在 PostAuthenticateRequest 事件中设置 Session 状态（时机正确）
        protected void Application_PostAuthenticateRequest()
        {
            //局部启用： 仅对 Web API 请求启用 Session（可选：也可全局启用）
            if (HttpContext.Current.Request.AppRelativeCurrentExecutionFilePath.StartsWith("~/api"))
            {
                // 设置为 Required：强制启用 Session 支持
                HttpContext.Current.SetSessionStateBehavior(System.Web.SessionState.SessionStateBehavior.Required);
            }

            //全局启用： 设置为 Required：强制启用 Session 支持（注意：全局启用可能导致程序请求阻塞）
            //HttpContext.Current.SetSessionStateBehavior(System.Web.SessionState.SessionStateBehavior.Required);
        }

        protected void Session_Start(object sender, EventArgs e)
        {

        }
        /// <summary>
        /// 隐藏 Response Header 中的Server节点（IIS版本信息）
        /// </summary>
        //protected void Application_PreSendRequestHeaders(object sender, EventArgs e)
        //{
        //    HttpApplication application = sender as HttpApplication;
        //    if (application != null && application.Context != null)
        //    {
        //        application.Context.Response.Headers.Remove("Server");

        //    }
        //}
        protected void Application_BeginRequest(object sender, EventArgs e)
        {

        }

        protected void Application_AuthenticateRequest(object sender, EventArgs e)
        {

        }

        protected void Application_Error(object sender, EventArgs e)
        {

        }

        protected void Session_End(object sender, EventArgs e)
        {

        }

        protected void Application_End(object sender, EventArgs e)
        {

        }
    }
}