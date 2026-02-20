using System;
using System.Data;
using System.Collections.Generic;
using XYcms.Common;
using XYcms.Model;

namespace XYcms.BLL
{
    /// <summary>
    /// 字典信息表
    /// </summary>
    public partial class zd_value
    {
        private readonly XYcms.DAL.zd_value dal = new XYcms.DAL.zd_value();
        public zd_value()
        { }
        #region  BasicMethod
        /// <summary>
        /// 是否存在该记录
        /// </summary>
        public bool Exists(int id)
        {
            return dal.Exists(id);
        }
        /// <summary>
        /// 是否存在该记录
        /// </summary>
        public bool ExistsByName(string type_id, string zd_name)
        {
            return dal.ExistsByName(type_id, zd_name);
        }
        /// <summary>
        /// 是否存在该记录
        /// </summary>
        public bool ExistsByName(string type_id, string zd_name, string old_zd_name)
        {
            return dal.ExistsByName(type_id, zd_name, old_zd_name);
        }
        /// <summary>
        /// 是否存在该记录
        /// </summary>
        public bool ExistsByCode(string type_id, string zd_code)
        {
            return dal.ExistsByCode(type_id, zd_code);
        }
        /// <summary>
        /// 是否存在该记录
        /// </summary>
        public bool ExistsByCode(string type_id, string zd_code, string old_zd_code)
        {
            return dal.ExistsByCode(type_id, zd_code, old_zd_code);
        }

        /// <summary>
        /// 增加一条数据
        /// </summary>
        public int Add(XYcms.Model.zd_value model)
        {
            return dal.Add(model);
        }

        /// <summary>
        /// 更新一条数据
        /// </summary>
        public bool Update(XYcms.Model.zd_value model)
        {
            return dal.Update(model);
        }

        /// <summary>
        /// 删除一条数据
        /// </summary>
        public bool Delete(int id)
        {

            return dal.Delete(id);
        }
        /// <summary>
        /// 删除一条数据
        /// </summary>
        public bool DeleteList(string idlist)
        {
            return dal.DeleteList(XYcms.Common.PageValidate.SafeLongFilter(idlist, 0));
        }

        /// <summary>
        /// 得到一个对象实体
        /// </summary>
        public XYcms.Model.zd_value GetModel(int id)
        {

            return dal.GetModel(id);
        }

        /// <summary>
        /// 得到一个对象实体，从缓存中
        /// </summary>
        public XYcms.Model.zd_value GetModelByCache(int id)
        {

            string CacheKey = "zd_valueModel-" + id;
            object objModel = XYcms.Common.DataCache.GetCache(CacheKey);
            if (objModel == null)
            {
                try
                {
                    objModel = dal.GetModel(id);
                    if (objModel != null)
                    {
                        int ModelCache = XYcms.Common.ConfigHelper.GetConfigInt("ModelCache");
                        XYcms.Common.DataCache.SetCache(CacheKey, objModel, DateTime.Now.AddMinutes(ModelCache), TimeSpan.Zero);
                    }
                }
                catch { }
            }
            return (XYcms.Model.zd_value)objModel;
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
        public List<XYcms.Model.zd_value> GetModelList(string strWhere)
        {
            DataSet ds = dal.GetList(strWhere);
            return DataTableToList(ds.Tables[0]);
        }
        /// <summary>
        /// 获得数据列表
        /// </summary>
        public List<XYcms.Model.zd_value> DataTableToList(DataTable dt)
        {
            List<XYcms.Model.zd_value> modelList = new List<XYcms.Model.zd_value>();
            int rowsCount = dt.Rows.Count;
            if (rowsCount > 0)
            {
                XYcms.Model.zd_value model;
                for (int n = 0; n < rowsCount; n++)
                {
                    model = dal.DataRowToModel(dt.Rows[n]);
                    if (model != null)
                    {
                        modelList.Add(model);
                    }
                }
            }
            return modelList;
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

        /// <summary>
        /// 获得查询分页数据
        /// </summary>
        public DataSet GetList(int pageSize, int pageIndex, string strWhere, string filedOrder, out int recordCount)
        {
            return dal.GetList(pageSize, pageIndex, strWhere, filedOrder, out recordCount);
        }


        /// <summary>
        /// 修改一列数据
        /// </summary>
        public void UpdateField(int id, string strValue)
        {
            dal.UpdateField(id, strValue);
        }

        /// <summary>
        /// 保存排序
        /// </summary>
        public bool UpdateSort(int id, int sort_id)
        {
            return dal.UpdateField(id, "sort_id=" + sort_id);
        }
        /// <summary>
        /// 获取字典取值
        /// </summary>
        public string GetZdCode(int type_id)
        {
            return dal.GetZdCode(type_id);
        }
        #endregion  ExtensionMethod
    }
}

