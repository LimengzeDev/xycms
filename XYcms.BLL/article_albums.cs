using System;
using System.Data;
using System.Collections.Generic;
using XYcms.Common;
using System.Data.SqlClient;

namespace XYcms.BLL
{    /// <summary>
     /// 相册
     /// </summary>
    internal class article_albums
    {
        private readonly Model.sys_config sys_config = new BLL.sys_config().loadConfig(); //获得系统配置信息
        private readonly DAL.article_albums dal;
        public article_albums()
        {
            dal = new DAL.article_albums(sys_config.sysdatabaseprefix);
        }

        #region 基本方法

        /// <summary>
        /// 获得数据列表
        /// </summary>
        public List<Model.article_albums> GetList(int article_id)
        {
            return dal.GetList(article_id);
        }

        /// <summary>
        /// 删除相册图片
        /// </summary>
        public void DeleteFile(List<Model.article_albums> models)
        {
            dal.DeleteFile(models);
        }

        #endregion
    }
}
