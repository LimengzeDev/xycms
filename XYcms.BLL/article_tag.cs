using System;
using System.Text;
using System.Collections.Generic;
using System.Data;
using XYcms.Common;

namespace XYcms.BLL
{
	//xy_article_tag	
	public partial class article_tag
	{

		private readonly DAL.article_tag dal = new DAL.article_tag();
		public article_tag()
		{ }

		#region     基本方法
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
		public bool Add(Model.article_tag model)
		{
			return dal.Add(model);
		}

		/// <summary>
		/// 更新一条数据
		/// </summary>
		public bool Update(Model.article_tag model)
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
		/// 得到一个对象实体
		/// </summary>
		public Model.article_tag GetModel(Guid id)
		{
			return dal.GetModel(id);
		}

		/// <summary>
		/// 得到一个对象实体，从缓存中
		/// </summary>
		public Model.article_tag GetModelByCache(Guid id)
		{
			string CacheKey = "xy_article_tag-Model-" + id;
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
			return (Model.article_tag)objModel;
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
		public List<Model.article_tag> GetModelList(string strWhere)
		{
			DataSet ds = dal.GetList(strWhere);
			return DataTableToList(ds.Tables[0]);
		}


		/// <summary>
		/// 获得数据列表
		/// </summary>
		public List<Model.article_tag> DataTableToList(DataTable dt)
		{
			List<Model.article_tag> modelList = new List<Model.article_tag>();
			int rowsCount = dt.Rows.Count;
			if (rowsCount > 0)
			{
				Model.article_tag model;
				for (int n = 0; n < rowsCount; n++)
				{
					model = DataRowToModel(dt.Rows[n]);
					modelList.Add(model);
				}
			}
			return modelList;
		}

		/// <summary>
		/// 得到一个对象实体
		/// </summary>
		public Model.article_tag DataRowToModel(DataRow row)
		{
			Model.article_tag model = new Model.article_tag();
			if (row != null)
			{

				if (row["id"] != null && row["id"].ToString() != "")
				{
					model.id = new Guid(row["id"].ToString());
				}

				if (row["site_id"] != null && row["site_id"].ToString() != "")
				{
					model.site_id = int.Parse(row["site_id"].ToString());
				}

				if (row["channel_id"] != null && row["channel_id"].ToString() != "")
				{
					model.channel_id = int.Parse(row["channel_id"].ToString());
				}

				if (row["article_id"] != null && row["article_id"].ToString() != "")
				{
					model.article_id = int.Parse(row["article_id"].ToString());
				}

				model.tag = row["tag"].ToString();

			}
			return model;
		}

		/// <summary>
		/// 获得数据列表
		/// </summary>
		public DataSet GetAllList()
		{
			return GetList("");
		}


		/// <summary>
		/// 获取记录数
		/// </summary>
		public int GetRecordCount(string strWhere)
		{
			return dal.GetRecordCount(strWhere);
		}
		#endregion  基本方法

		#region   扩展方法 
		#endregion  扩展方法

		#region  分页
		/// <summary>
		/// 分页获取数据列表
		/// </summary>
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		/// <summary>
		/// 获得查询分页数据
		/// </summary>
		public DataSet GetList(int pageSize, int pageIndex, string strWhere, string filedOrder, out int recordCount)
		{
			return GetList(pageSize, pageIndex, strWhere, filedOrder, out recordCount);
		}

		/// <summary>
		/// 分页获取数据列表
		/// </summary>
		/// <param name="PageSize">每页的大小</param>
		/// <param name="PageIndex">当前要显示的页码</param>
		/// <param name="FieldShow">以逗号分隔的要显示的字段列表,如果为空,则显示所有字段</param>
		/// <param name="strWhere">查询条件</param>
		/// <param name="orderConditon">以逗号分隔的排序字段列表</param>
		/// <returns>DataSet</returns>
		/// <summary> 
		/// 根据RowID分页
		/// </summary>
		public DataSet GetList(int PageSize, int PageIndex, string ShowField, string strWhere, string OrderField)
		{
			return GetList(PageSize, PageIndex, ShowField, strWhere, OrderField);
		}

		/// <summary>
		/// 分页获取数据列表
		/// </summary>
		/// <param name="pkFieldName">主键(惟一键)字段</param>
		/// <param name="PageSize">每页的大小</param>
		/// <param name="PageIndex">当前要显示的页码</param>
		/// <param name="FieldShow">以逗号分隔的要显示的字段列表,如果为空,则显示所有字段</param>
		/// <param name="strWhere">查询条件</param>
		/// <param name="orderConditon">以逗号分隔的排序字段列表</param>
		/// <returns>DataSet</returns>
		/// <summary>
		/// (最新)分页获取数据列表,主键为非int
		/// </summary>
		public DataSet GetList(string pkFieldName, int PageSize, int PageIndex, string FieldShow, string strWhere, string orderConditon)
		{
			return GetList(pkFieldName, PageSize, PageIndex, FieldShow, strWhere, orderConditon);
		}
		#endregion  分页


	}
}