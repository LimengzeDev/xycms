using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Routing;

namespace XYcms.Web
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // 1. 启用 Web API 路由
            config.MapHttpAttributeRoutes();// 启用特性路由（推荐优先使用）
            
            // 2. 配置默认路由（传统路由，备用）
            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",//格式：api/控制器名/参数
                defaults: new { id = RouteParameter.Optional } // id 可选
             );

            // 3. 可选：修改 JSON 序列化配置（解决日期格式、循环引用等问题）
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

            //  4. 可选：禁用默认的 XML 格式化器,移除 XML 格式化器，只保留 JSON
            config.Formatters.Remove(config.Formatters.XmlFormatter);
             
        }
    }
     
}
