using System;
using System.Collections.Generic;
using System.Text;
using XYcms.Common;

namespace XYcms.DAL
{
    /// <summary>
    /// 数据访问类:站点配置
    /// </summary>
    public partial class sys_config
    {
        private static object lockHelper = new object();

        /// <summary>
        ///  读取站点配置文件
        /// </summary>
        public Model.sys_config loadConfig(string configFilePath)
        {
            return (Model.sys_config)SerializationHelper.Load(typeof(Model.sys_config), configFilePath);
        }

        /// <summary>
        /// 写入站点配置文件
        /// </summary>
        public Model.sys_config saveConifg(Model.sys_config model, string configFilePath)
        {
            lock (lockHelper)
            {
                SerializationHelper.Save(model, configFilePath);
            }
            return model;
        }

    }
}
