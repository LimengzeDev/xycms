using System;
using System.Collections.Generic;
using System.Text;

namespace XYcms.Model
{
    /// <summary>
    /// 系统配置实体类
    /// </summary>
    [Serializable]
    public class sys_config
    {
        public sys_config()
        { }


        private string _categorys;
        private string _sysdatabaseprefix = "xy_";
        private string _sysencryptstring = "XYcms";

        #region 默认栏目设置==================================
        /// <summary>
        /// 默认栏目
        /// </summary>
        public string categorys
        {
            get { return _categorys; }
            set { _categorys = value; }
        }
        #endregion

        #region 安装初始化设置================================
        /// <summary>
        /// 数据库表前缀
        /// </summary>
        public string sysdatabaseprefix
        {
            get { return _sysdatabaseprefix; }
            set { _sysdatabaseprefix = value; }
        }
        /// <summary>
        /// 加密字符串
        /// </summary>
        public string sysencryptstring
        {
            get { return _sysencryptstring; }
            set { _sysencryptstring = value; }
        }
        #endregion
    }
}
