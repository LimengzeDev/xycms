using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Xml;
using XYcms.Common;

namespace XYcms.BLL
{
    /// <summary>
    /// URL配置
    /// </summary>
    public partial class url_config
    {
        private readonly Model.sys_config sys_config = new BLL.sys_config().loadConfig(); //获得系统配置信息
        private readonly DAL.url_config dal;
        public url_config()
        {
            dal = new DAL.url_config(sys_config.sysdatabaseprefix);
        }

        #region  基本方法===========================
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
        public bool Exists(int site_id, string name)
        {
            return dal.Exists(site_id, name);
        }

        /// <summary>
        /// 增加一条数据
        /// </summary>
        public int Add(XYcms.Model.url_config model)
        {
            return dal.Add(model);
        }

        /// <summary>
        /// 更新一条数据
        /// </summary>
        public bool Update(XYcms.Model.url_config model)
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
        public bool Delete(int site_id, int channel_id)
        {
            return dal.Delete(site_id, channel_id);
        }
        /// <summary>
        /// 批量删除数据
        /// </summary>
        public bool DeleteList(string idlist)
        {
            return dal.DeleteList(XYcms.Common.PageValidate.SafeLongFilter(idlist, 0));
        }

        /// <summary>
        /// 得到一个对象实体
        /// </summary>
        public XYcms.Model.url_config GetModel(int id)
        {

            return dal.GetModel(id);
        }

        /// <summary>
        /// 得到一个对象实体(根据站点名+调用名)
        /// </summary>
        public Model.url_config GetModel(int site_id, string name)
        {
            return dal.GetModel(site_id, name);
        }

        /// <summary>
        /// 得到一个对象实体，从缓存中
        /// </summary>
        public XYcms.Model.url_config GetModelByCache(int id)
        {

            string CacheKey = "url_configModel-" + id;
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
            return (XYcms.Model.url_config)objModel;
        }

        /// <summary>
        /// 得到一个对象实体
        /// </summary>
        public Model.url_config DataRowToModel(DataRow row)
        {
            return dal.DataRowToModel(row);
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
        public List<XYcms.Model.url_config> GetModelList(string strWhere)
        {
            DataSet ds = dal.GetList(strWhere);
            return DataTableToList(ds.Tables[0]);
        }
        /// <summary>
        /// 获得数据列表
        /// </summary>
        public List<XYcms.Model.url_config> DataTableToList(DataTable dt)
        {
            List<XYcms.Model.url_config> modelList = new List<XYcms.Model.url_config>();
            int rowsCount = dt.Rows.Count;
            if (rowsCount > 0)
            {
                XYcms.Model.url_config model;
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
        /// 获得查询分页数据
        /// </summary>
        public DataSet GetList(int pageSize, int pageIndex, string strWhere, string filedOrder, out int recordCount)
        {
            return dal.GetList(pageSize, pageIndex, strWhere, filedOrder, out recordCount);
        }
        /// <summary>
        /// 分页获取数据列表
        /// </summary>
        //public DataSet GetList(int PageSize,int PageIndex,string strWhere)
        //{
        //return dal.GetList(PageSize,PageIndex,strWhere);
        //}



        /// <summary>
        /// 删除节点
        /// </summary>
        public bool Remove(int site_id, string attrName, string attrValue)
        {
            return dal.Remove(site_id,attrName, attrValue);
        }

        /// <summary>
        /// 批量删除节点
        /// </summary>
        public bool Remove(int site_id,XmlNodeList xnList)
        {
            return dal.Remove(site_id,xnList);
        }
        #endregion

        #region  扩展方法===========================

        /// <summary>
        /// 取得URL配制列表
        /// </summary>
        public List<Model.url_config> GetList(int channel_id)
        {
            List<Model.url_config> ls = new List<Model.url_config>();

            DataSet ds = GetList(string.Format(" channel_id={0} ", channel_id));
            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    Model.url_config model = dal.DataRowToModel(dr);
                    ;
                    //再次遍历子节点
                    StringBuilder urlRewriteString = new StringBuilder();
                    List<Model.url_param> lsItems = new List<Model.url_param>();

                    BLL.url_param bll_url_param = new BLL.url_param();
                    DataSet ds_param = bll_url_param.GetList(string.Format(" config_id={0} ", dr["id"]));
                    if (ds_param != null && ds_param.Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow dr_param in ds_param.Tables[0].Rows)
                        {
                            Model.url_param item = bll_url_param.GetModel(Utils.ObjToInt(dr_param["id"], 0));
                            urlRewriteString.Append(dr_param["path"] + "," + dr_param["pattern"] + "," + dr_param["querystring"] + "&"); //组合成字符串
                            lsItems.Add(item);
                        }
                    }
                    model.url_rewrite_str = Utils.DelLastChar(urlRewriteString.ToString(), "&");
                    model.url_param = lsItems;
                    ls.Add(model);
                }
            }
            return ls;
        }

        /****************************************************************/

        /// <summary>
        /// 取得节点配置信息（站点ID+调用名）
        /// <param name="site_id">站点ID</param>
        /// <param name="name">调用名</param>
        /// <returns></returns>
        /// </summary>
        public Model.url_config GetInfo(int site_id, string name)
        {
            return dal.GetInfo(site_id, name);
        }

        /// <summary>
        /// 返回一条URL映射（站点ID+频道调用名+类别）
        /// <param name="site_id">站点ID</param>
        /// <param name="channel">频道调用名</param>
        /// <param name="type">类别</param>
        /// <returns></returns>
        /// </summary>
        public Model.url_config GetInfo(int site_id, string channel, string type)
        {
            foreach (Model.url_config modelt in GetListAll(site_id))
            {
                if (channel != "" && channel != modelt.channel)
                {
                    continue;
                }
                if (type != "" && type != modelt.type)
                {
                    continue;
                }
                return modelt;
            }
            return null;
        }

        /// <summary>
        /// 据站点ID返回URL映射列表（有缓存）
        /// <param name="site_id">站点ID</param>
        /// </summary>
        public Hashtable GetModelList(int site_id)
        {
            //Hashtable ht = CacheHelper.Get<Hashtable>(XYKeys.CACHE_SITE_URLS);
            Hashtable ht = CacheHelper.Get<Hashtable>(XYKeys.CACHE_SITE_URLS_F(site_id));
            if (ht == null)
            {
                CacheHelper.Insert(XYKeys.CACHE_SITE_URLS_F(site_id), dal.GetList(site_id));
                ht = CacheHelper.Get<Hashtable>(XYKeys.CACHE_SITE_URLS_F(site_id));
            }
            return ht;
        }

        /// <summary>
        /// 根据站点ID返回URL映射列表(有缓存)
        /// <param name="site_id">站点ID</param>
        /// <returns></returns>
        /// </summary>
        public List<Model.url_config> GetListAll(int site_id)
        {
            //List<Model.url_config> ls = CacheHelper.Get<List<Model.url_config>>(XYKeys.CACHE_SITE_URLS_LIST);
            List<Model.url_config> ls = CacheHelper.Get<List<Model.url_config>>(XYKeys.CACHE_SITE_URLS_LIST_F(site_id));
            if (ls == null)
            {
                CacheHelper.Insert(XYKeys.CACHE_SITE_URLS_LIST_F(site_id), dal.GetList(site_id, ""));
                ls = CacheHelper.Get<List<Model.url_config>>(XYKeys.CACHE_SITE_URLS_LIST_F(site_id));
            }
            return ls;
        }

        /// <summary>
        /// 返回URL映射列表（站点ID+频道调用名）
        /// </summary>
        /// <param name="site_id">站点ID</param>
        /// <param name="channel">频道调用名</param>
        /// <returns></returns>
        public List<Model.url_config> GetModelList(int site_id, string channel)
        {
            List<Model.url_config> ls = GetListAll(site_id);
            if (channel == "")
            {
                return ls;
            }
            List<Model.url_config> nls = new List<Model.url_config>();
            foreach (Model.url_config modelt in ls)
            {
                if (modelt.channel == channel)
                {
                    nls.Add(modelt);
                }
            }
            return nls;
        }

        /// <summary>
        /// 返回URL映射列表（站点ID+频道调用名）
        /// </summary>
        /// <param name="site_id">站点ID</param>
        /// <param name="channel">频道调用名</param>
        /// <param name="type">类别</param>
        /// <returns></returns>
        public List<Model.url_config> GetModelList(int site_id, string channel, string type)
        {
            List<Model.url_config> nls = new List<Model.url_config>();
            foreach (Model.url_config modelt in GetListAll(site_id))
            {
                if (channel != "" && channel != modelt.channel)
                {
                    continue;
                }
                if (type != "" && type != modelt.type)
                {
                    continue;
                }

                //if (modelt.url_param != null)
                //{
                //    foreach (Model.url_param item in modelt.url_param)
                //    {
                //        item.querystring = item.querystring.Replace("^", "&");
                //    }
                //} 

                nls.Add(modelt);
            }
            return nls;
        }
        /// <summary>
        /// 复制URL配置到站点
        /// </summary>
        public void CopyUrlToSite(int site_id, int config_id)
        {
            dal.CopyUrlToSite(site_id, config_id);
        }
        #endregion
    }
}