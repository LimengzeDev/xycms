using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Web;
using System.Web.Caching;
using XYcms.Common;

namespace XYcms.BLL
{
    public partial class sys_config
    {
        private readonly DAL.sys_config dal = new DAL.sys_config();

        /// <summary>
        ///  读取配置文件
        /// </summary>
        public Model.sys_config loadConfig()
        {
            Model.sys_config model = CacheHelper.Get<Model.sys_config>(XYKeys.CACHE_SYS_CONFIG);
            if (model == null)
            {
                CacheHelper.Insert(XYKeys.CACHE_SYS_CONFIG, dal.loadConfig(Utils.GetXmlMapPath(XYKeys.FILE_SYS_XML_CONFING)),
                    Utils.GetXmlMapPath(XYKeys.FILE_SYS_XML_CONFING));
                model = CacheHelper.Get<Model.sys_config>(XYKeys.CACHE_SYS_CONFIG);
            }
            return model;
        }

        /// <summary>
        ///  保存配置文件
        /// </summary>
        public Model.sys_config saveConifg(Model.sys_config model)
        {
            return dal.saveConifg(model, Utils.GetXmlMapPath(XYKeys.FILE_SYS_XML_CONFING));
        }

    }
}
