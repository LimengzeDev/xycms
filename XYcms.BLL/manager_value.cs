using System;
using System.Data;
using System.Collections.Generic;
using XYcms.Common;
using System.Data.SqlClient;

namespace XYcms.BLL
{
    /// <summary>
    /// 管理角色权限表
    /// </summary>
    public partial class manager_value
    { 
        private readonly DAL.manager_value dal=new DAL.manager_value();
        public manager_value()
        {
             
        }


        #region  BasicMethod
        /// <summary>
        /// 是否存在该记录
        /// </summary>
        public bool Exists(Guid id)
        {
            return dal.Exists(id);
        }

        /// <summary>
        /// 增加一条数据
        /// </summary>
        public bool Add(XYcms.Model.manager_value model)
        {
            return dal.Add(model);
        }

        /// <summary>
        /// 更新一条数据
        /// </summary>
        public bool Update(XYcms.Model.manager_value model)
        {
            return dal.Update(model);
        }

        /// <summary>
        /// 删除一条数据
        /// </summary>
        public bool Delete(Guid id)
        {

            return dal.Delete(id);
        }
        /// <summary>
        /// 删除一条数据
        /// </summary>
        public bool DeleteList(string idlist)
        {
            return dal.DeleteList(PageValidate.SafeLongFilter(idlist, 0));
        }

        /// <summary>
        /// 得到一个对象实体
        /// </summary>
        public XYcms.Model.manager_value GetModel(Guid id)
        {

            return dal.GetModel(id);
        }

        /// <summary>
        /// 得到一个对象实体，从缓存中
        /// </summary>
        public XYcms.Model.manager_value GetModelByCache(Guid id)
        {

            string CacheKey = "manager_valueModel-" + id;
            object objModel = DataCache.GetCache(CacheKey);
            if (objModel == null)
            {
                try
                {
                    objModel = dal.GetModel(id);
                    if (objModel != null)
                    {
                        int ModelCache = ConfigHelper.GetConfigInt("ModelCache");
                        DataCache.SetCache(CacheKey, objModel, DateTime.Now.AddMinutes(ModelCache), TimeSpan.Zero);
                    }
                }
                catch { }
            }
            return (XYcms.Model.manager_value)objModel;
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
        public List<XYcms.Model.manager_value> GetModelList(string strWhere)
        {
            DataSet ds = dal.GetList(strWhere);
            return DataTableToList(ds.Tables[0]);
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

        /// <summary>
        /// 得到一个对象实体
        /// </summary>
        public XYcms.Model.manager_value DataRowToModel(DataRow row)
        {
            XYcms.Model.manager_value model = new XYcms.Model.manager_value();
            if (row != null)
            {
                if (row["id"] != null && row["id"].ToString() != "")
                {
                    model.id =new Guid(row["id"].ToString());
                }
                if (row["obj_id"] != null && row["obj_id"].ToString() != "")
                {
                    model.obj_id = int.Parse(row["obj_id"].ToString());
                }
                if (row["nav_name"] != null)
                {
                    model.nav_name = row["nav_name"].ToString();
                }
                if (row["action_type"] != null)
                {
                    model.action_type = row["action_type"].ToString();
                }
                if (row["channel_id"] != null && row["channel_id"].ToString() != "")
                {
                    model.channel_id = int.Parse(row["channel_id"].ToString());
                }
                if (row["site_id"] != null && row["site_id"].ToString() != "")
                {
                    model.site_id = int.Parse(row["site_id"].ToString());
                }
                if (row["site_path"] != null)
                {
                    model.site_path = row["site_path"].ToString();
                }
            }
            return model;
        }
         

        /// <summary>
        /// 获得数据列表
        /// </summary>
        public List<XYcms.Model.manager_value> DataTableToList(DataTable dt)
        {
            List<XYcms.Model.manager_value> modelList = new List<XYcms.Model.manager_value>();
            int rowsCount = dt.Rows.Count;
            if (rowsCount > 0)
            {
                XYcms.Model.manager_value model;
                for (int n = 0; n < rowsCount; n++)
                {
                    model = DataRowToModel(dt.Rows[n]);
                    if (model != null)
                    {
                        modelList.Add(model);
                    }
                }
            }
            return modelList;
        }
         

        #endregion  BasicMethod
        #region  ExtensionMethod
        /// <summary>
        /// 获得数据列表
        /// </summary>
        public DataSet GetList(int role_id, int user_id)
        {
            return dal.GetList(role_id, user_id);
            
        }
        #endregion  ExtensionMethod
    }
}