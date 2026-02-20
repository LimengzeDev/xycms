using System;
using System.Data;
using System.Text;
using System.Data.SqlClient;
using XYcms.DBUtility;
using XYcms.Common;

namespace XYcms.DAL
{
    /// <summary>
    /// 数据访问类:zd_type
    /// </summary>
    public partial class zd_type
    {
        public zd_type()
        { }
        #region  BasicMethod
        /// <summary>
        /// 是否存在该记录
        /// </summary>
        public bool Exists(int id)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select count(1) from xy_zd_type");
            strSql.Append(" where id=@id");
            SqlParameter[] parameters = {
                    new SqlParameter("@id", SqlDbType.Int,4)
            };
            parameters[0].Value = id;

            return DbHelperSQL.Exists(strSql.ToString(), parameters);
        }
        /// <summary>
        /// 是否存在该记录
        /// </summary>
        public bool ExistsChild(int id)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select count(1) from xy_zd_value");
            strSql.Append(" where type_id=@id");
            SqlParameter[] parameters = {
                    new SqlParameter("@id", SqlDbType.Int,4)
            };
            parameters[0].Value = id;

            return DbHelperSQL.Exists(strSql.ToString(), parameters);
        }
        /// <summary>
        /// 是否存在该记录
        /// </summary>
        public bool ExistsByName(string type_name)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select count(1) from xy_zd_type");
            strSql.Append(" where type_name=@type_name");
            SqlParameter[] parameters = {
                    new SqlParameter("@type_name", SqlDbType.NVarChar,50)
            };
            parameters[0].Value = type_name;

            return DbHelperSQL.Exists(strSql.ToString(), parameters);
        }
        /// <summary>
        /// 是否存在该记录
        /// </summary>
        public bool ExistsByName(string type_name,string old_type_name)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select count(1) from xy_zd_type");
            strSql.Append(" where type_name=@type_name and type_name<>@old_type_name");
            SqlParameter[] parameters = {
                    new SqlParameter("@type_name", SqlDbType.NVarChar,50),
                    new SqlParameter("@old_type_name", SqlDbType.NVarChar,50)
            };
            parameters[0].Value = type_name;
            parameters[1].Value = old_type_name;

            return DbHelperSQL.Exists(strSql.ToString(), parameters);
        }
        /// <summary>
        /// 是否存在该记录
        /// </summary>
        public bool ExistsByIndex(string call_index)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select count(1) from xy_zd_type");
            strSql.Append(" where call_index=@call_index");
            SqlParameter[] parameters = {
                    new SqlParameter("@call_index", SqlDbType.NVarChar,50)
            };
            parameters[0].Value = call_index;

            return DbHelperSQL.Exists(strSql.ToString(), parameters);
        }
        /// <summary>
        /// 是否存在该记录
        /// </summary>
        public bool ExistsByIndex(string call_index,string old_call_index)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select count(1) from xy_zd_type");
            strSql.Append(" where call_index=@call_index and call_index<>@old_call_index");
            SqlParameter[] parameters = {
                    new SqlParameter("@call_index", SqlDbType.NVarChar,50),
                    new SqlParameter("@old_call_index", SqlDbType.NVarChar,50)
            };
            parameters[0].Value = call_index;
            parameters[1].Value = old_call_index;

            return DbHelperSQL.Exists(strSql.ToString(), parameters);
        }


        /// <summary>
        /// 增加一条数据
        /// </summary>
        public int Add(XYcms.Model.zd_type model)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("insert into xy_zd_type(");
            strSql.Append("type_name,call_index,sort_id,add_time,add_user_id,last_update_time,last_update_user_id)");
            strSql.Append(" values (");
            strSql.Append("@type_name,@call_index,@sort_id,@add_time,@add_user_id,@last_update_time,@last_update_user_id)");
            strSql.Append(";select @@IDENTITY");
            SqlParameter[] parameters = {
                    new SqlParameter("@type_name", SqlDbType.NVarChar,50),
                    new SqlParameter("@call_index", SqlDbType.NVarChar,50),
                    new SqlParameter("@sort_id", SqlDbType.Int,4),
                    new SqlParameter("@add_time", SqlDbType.DateTime),
                    new SqlParameter("@add_user_id", SqlDbType.Int,4),
                    new SqlParameter("@last_update_time", SqlDbType.DateTime),
                    new SqlParameter("@last_update_user_id", SqlDbType.Int,4)};
            parameters[0].Value = model.type_name;
            parameters[1].Value = model.call_index;
            parameters[2].Value = model.sort_id;
            parameters[3].Value = model.add_time;
            parameters[4].Value = model.add_user_id;
            parameters[5].Value = model.last_update_time;
            parameters[6].Value = model.last_update_user_id;

            object obj = DbHelperSQL.GetSingle(strSql.ToString(), parameters);
            if (obj == null)
            {
                return 0;
            }
            else
            {
                return Convert.ToInt32(obj);
            }
        }
        /// <summary>
        /// 更新一条数据
        /// </summary>
        public bool Update(XYcms.Model.zd_type model)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("update xy_zd_type set ");
            strSql.Append("type_name=@type_name,");
            strSql.Append("call_index=@call_index,");
            strSql.Append("sort_id=@sort_id,");
            strSql.Append("add_time=@add_time,");
            strSql.Append("add_user_id=@add_user_id,");
            strSql.Append("last_update_time=@last_update_time,");
            strSql.Append("last_update_user_id=@last_update_user_id");
            strSql.Append(" where id=@id");
            SqlParameter[] parameters = {
                    new SqlParameter("@type_name", SqlDbType.NVarChar,50),
                    new SqlParameter("@call_index", SqlDbType.NVarChar,50),
                    new SqlParameter("@sort_id", SqlDbType.Int,4),
                    new SqlParameter("@add_time", SqlDbType.DateTime),
                    new SqlParameter("@add_user_id", SqlDbType.Int,4),
                    new SqlParameter("@last_update_time", SqlDbType.DateTime),
                    new SqlParameter("@last_update_user_id", SqlDbType.Int,4),
                    new SqlParameter("@id", SqlDbType.Int,4)};
            parameters[0].Value = model.type_name;
            parameters[1].Value = model.call_index;
            parameters[2].Value = model.sort_id;
            parameters[3].Value = model.add_time;
            parameters[4].Value = model.add_user_id;
            parameters[5].Value = model.last_update_time;
            parameters[6].Value = model.last_update_user_id;
            parameters[7].Value = model.id;

            int rows = DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);
            if (rows > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 删除一条数据
        /// </summary>
        public bool Delete(int id)
        {

            StringBuilder strSql = new StringBuilder();
            strSql.Append("delete from xy_zd_type ");
            strSql.Append(" where id=@id");
            SqlParameter[] parameters = {
                    new SqlParameter("@id", SqlDbType.Int,4)
            };
            parameters[0].Value = id;

            int rows = DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);
            if (rows > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        /// <summary>
        /// 批量删除数据
        /// </summary>
        public bool DeleteList(string idlist)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("delete from xy_zd_type ");
            strSql.Append(" where id in (" + idlist + ")  ");
            int rows = DbHelperSQL.ExecuteSql(strSql.ToString());
            if (rows > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }


        /// <summary>
        /// 得到一个对象实体
        /// </summary>
        public XYcms.Model.zd_type GetModel(int id)
        {

            StringBuilder strSql = new StringBuilder();
            strSql.Append("select  top 1 id,type_name,call_index,sort_id,add_time,add_user_id,last_update_time,last_update_user_id from xy_zd_type ");
            strSql.Append(" where id=@id");
            SqlParameter[] parameters = {
                    new SqlParameter("@id", SqlDbType.Int,4)
            };
            parameters[0].Value = id;

            XYcms.Model.zd_type model = new XYcms.Model.zd_type();
            DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters);
            if (ds.Tables[0].Rows.Count > 0)
            {
                return DataRowToModel(ds.Tables[0].Rows[0]);
            }
            else
            {
                return null;
            }
        }


        /// <summary>
        /// 得到一个对象实体
        /// </summary>
        public XYcms.Model.zd_type DataRowToModel(DataRow row)
        {
            XYcms.Model.zd_type model = new XYcms.Model.zd_type();
            if (row != null)
            {
                if (row["id"] != null && row["id"].ToString() != "")
                {
                    model.id = int.Parse(row["id"].ToString());
                }
                if (row["type_name"] != null)
                {
                    model.type_name = row["type_name"].ToString();
                }
                if (row["call_index"] != null)
                {
                    model.call_index = row["call_index"].ToString();
                }
                if (row["sort_id"] != null && row["sort_id"].ToString() != "")
                {
                    model.sort_id = int.Parse(row["sort_id"].ToString());
                }
                if (row["add_time"] != null && row["add_time"].ToString() != "")
                {
                    model.add_time = DateTime.Parse(row["add_time"].ToString());
                }
                if (row["add_user_id"] != null && row["add_user_id"].ToString() != "")
                {
                    model.add_user_id = int.Parse(row["add_user_id"].ToString());
                }
                if (row["last_update_time"] != null && row["last_update_time"].ToString() != "")
                {
                    model.last_update_time = DateTime.Parse(row["last_update_time"].ToString());
                }
                if (row["last_update_user_id"] != null && row["last_update_user_id"].ToString() != "")
                {
                    model.last_update_user_id = int.Parse(row["last_update_user_id"].ToString());
                }
            }
            return model;
        }

        /// <summary>
        /// 获得数据列表
        /// </summary>
        public DataSet GetList(string strWhere)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select id,type_name,call_index,sort_id,add_time,add_user_id,last_update_time,last_update_user_id ");
            strSql.Append(" FROM xy_zd_type ");
            if (strWhere.Trim() != "")
            {
                strSql.Append(" where " + strWhere);
            }
            return DbHelperSQL.Query(strSql.ToString());
        }

        /// <summary>
        /// 获得前几行数据
        /// </summary>
        public DataSet GetList(int Top, string strWhere, string filedOrder)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select ");
            if (Top > 0)
            {
                strSql.Append(" top " + Top.ToString());
            }
            strSql.Append(" id,type_name,call_index,sort_id,add_time,add_user_id,last_update_time,last_update_user_id ");
            strSql.Append(" FROM xy_zd_type ");
            if (strWhere.Trim() != "")
            {
                strSql.Append(" where " + strWhere);
            }
            strSql.Append(" order by " + filedOrder);
            return DbHelperSQL.Query(strSql.ToString());
        }

        /// <summary>
        /// 获取记录总数
        /// </summary>
        public int GetRecordCount(string strWhere)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select count(1) FROM xy_zd_type ");
            if (strWhere.Trim() != "")
            {
                strSql.Append(" where " + strWhere);
            }
            object obj = DbHelperSQL.GetSingle(strSql.ToString());
            if (obj == null)
            {
                return 0;
            }
            else
            {
                return Convert.ToInt32(obj);
            }
        }
        /// <summary>
        /// 分页获取数据列表
        /// </summary>
        public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("SELECT * FROM ( ");
            strSql.Append(" SELECT ROW_NUMBER() OVER (");
            if (!string.IsNullOrEmpty(orderby.Trim()))
            {
                strSql.Append("order by T." + orderby);
            }
            else
            {
                strSql.Append("order by T.id desc");
            }
            strSql.Append(")AS Row, T.*  from xy_zd_type T ");
            if (!string.IsNullOrEmpty(strWhere.Trim()))
            {
                strSql.Append(" WHERE " + strWhere);
            }
            strSql.Append(" ) TT");
            strSql.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
            return DbHelperSQL.Query(strSql.ToString());
        }

        /*
		/// <summary>
		/// 分页获取数据列表
		/// </summary>
		public DataSet GetList(int PageSize,int PageIndex,string strWhere)
		{
			SqlParameter[] parameters = {
					new SqlParameter("@tblName", SqlDbType.VarChar, 255),
					new SqlParameter("@fldName", SqlDbType.VarChar, 255),
					new SqlParameter("@PageSize", SqlDbType.Int),
					new SqlParameter("@PageIndex", SqlDbType.Int),
					new SqlParameter("@IsReCount", SqlDbType.Bit),
					new SqlParameter("@OrderType", SqlDbType.Bit),
					new SqlParameter("@strWhere", SqlDbType.VarChar,1000),
					};
			parameters[0].Value = "xy_zd_type";
			parameters[1].Value = "id";
			parameters[2].Value = PageSize;
			parameters[3].Value = PageIndex;
			parameters[4].Value = 0;
			parameters[5].Value = 0;
			parameters[6].Value = strWhere;	
			return DbHelperSQL.RunProcedure("UP_GetRecordByPage",parameters,"ds");
		}*/

        #endregion  BasicMethod
        #region  ExtensionMethod

        /// <summary>
        /// 获得查询分页数据
        /// </summary>
        public DataSet GetList(int pageSize, int pageIndex, string strWhere, string filedOrder, out int recordCount)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select id, [type_name], call_index, sort_id, add_time, add_user_id, last_update_time, last_update_user_id FROM  xy_zd_type");
            if (strWhere.Trim() != "")
            {
                strSql.Append(" where " + strWhere);
            }
            recordCount = Convert.ToInt32(DbHelperSQL.GetSingle(PagingHelper.CreateCountingSql(strSql.ToString())));
            return DbHelperSQL.Query(PagingHelper.CreatePagingSql(recordCount, pageSize, pageIndex, strSql.ToString(), filedOrder));
        }

        /// <summary>
        /// 修改一列数据
        /// </summary>
        public bool UpdateField(int id, string strValue)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("update xy_zd_type set " + strValue);
            strSql.AppendFormat(" where id={0}", id);
            int obj = DbHelperSQL.ExecuteSql(strSql.ToString());
            if (obj > 0)
                return true;
            else
                return false;
        }
        #endregion  ExtensionMethod
    }
}

