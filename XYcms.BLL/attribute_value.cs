using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace XYcms.BLL
{
    /// <summary>
    /// 扩展属性表
    /// </summary>
    public partial class attribute_value
    {
        private readonly Model.sys_config sys_config = new BLL.sys_config().loadConfig(); //获得系统配置信息
        private readonly DAL.attribute_value dal;
        public attribute_value()
        {
            dal = new DAL.attribute_value(sys_config.sysdatabaseprefix);
        }
        #region  BasicMethod

        /// <summary>
        /// 得到最大ID
        /// </summary>
        public int GetMaxId()
        {
            return dal.GetMaxId();
        }

        /// <summary>
        /// 是否存在该记录
        /// </summary>
        public bool Exists(int article_id)
        {
            return dal.Exists(article_id);
        }
        /// <summary>
        /// 是否存在该记录
        /// </summary>
        public bool Exists(int site_id, int article_id)
        {
            return dal.Exists(site_id, article_id);
        }
        
        /// <summary>
        /// 删除一条数据
        /// </summary>
        public bool Delete(int site_id, int article_id)
        {

            return dal.Delete(site_id, article_id);
        }

        /// <summary>
        /// 获得数据列表
        /// </summary>
        public DataSet GetList(string strWhere)
        {
            return dal.GetList(strWhere);
        }
        /// <summary>
        /// 获得前几行数据
        /// </summary>
        public DataSet GetList(int Top, string strWhere, string filedOrder)
        {
            return dal.GetList(Top, strWhere, filedOrder);
        }
       
        /// <summary>
        /// 获得数据列表
        /// </summary>
        public DataSet GetAllList()
        {
            return GetList("");
        }

        /// <summary>
        /// 分页获取数据列表
        /// </summary>
        public int GetRecordCount(string strWhere)
        {
            return dal.GetRecordCount(strWhere);
        }
        /// <summary>
        /// 分页获取数据列表
        /// </summary>
        public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
        {
            return dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
        }
        /// <summary>
        /// 分页获取数据列表
        /// </summary>
        //public DataSet GetList(int PageSize,int PageIndex,string strWhere)
        //{
        //return dal.GetList(PageSize,PageIndex,strWhere);
        //}

        #endregion  BasicMethod
        #region  ExtensionMethod

        #endregion  ExtensionMethod
    }
}
