using System;
using System.Data;
using System.Text;
using System.Data.SqlClient;
using XYcms.DBUtility;
using XYcms.Common;

namespace XYcms.DAL
{
    /// <summary>
    /// 数据访问类:zd_value
    /// </summary>
    public partial class zd_value
    {
        public zd_value()
        { }
        #region  BasicMethod
        /// <summary>
        /// 是否存在该记录
        /// </summary>
        public bool Exists(int id)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select count(1) from xy_zd_value");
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
        public bool ExistsByName(string type_id,string zd_name)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select count(1) from xy_zd_value");
            strSql.Append(" where type_id=@type_id and zd_name=@zd_name");
            SqlParameter[] parameters = {
                    new SqlParameter("@type_id", SqlDbType.NVarChar,50),
                    new SqlParameter("@zd_name", SqlDbType.NVarChar,50)
            };
            parameters[0].Value = type_id;
            parameters[1].Value = zd_name;

            return DbHelperSQL.Exists(strSql.ToString(), parameters);
        }
        /// <summary>
        /// 是否存在该记录
        /// </summary>
        public bool ExistsByName(string type_id, string zd_name, string old_zd_name)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select count(1) from xy_zd_value");
            strSql.Append(" where type_id=@type_id and zd_name=@zd_name and zd_name<>@old_zd_name");
            SqlParameter[] parameters = {
                    new SqlParameter("@type_id", SqlDbType.NVarChar,50),
                    new SqlParameter("@zd_name", SqlDbType.NVarChar,50),
                    new SqlParameter("@old_zd_name", SqlDbType.NVarChar,50)
            };
            parameters[0].Value = type_id;
            parameters[1].Value = zd_name;
            parameters[2].Value = old_zd_name;

            return DbHelperSQL.Exists(strSql.ToString(), parameters);
        }
        /// <summary>
        /// 是否存在该记录
        /// </summary>
        public bool ExistsByCode(string type_id,string zd_code)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select count(1) from xy_zd_value");
            strSql.Append(" where type_id=@type_id and zd_code=@zd_code");
            SqlParameter[] parameters = {
                    new SqlParameter("@type_id", SqlDbType.NVarChar,50),
                    new SqlParameter("@zd_code", SqlDbType.NVarChar,50)
            };
            parameters[0].Value = type_id;
            parameters[1].Value = zd_code;

            return DbHelperSQL.Exists(strSql.ToString(), parameters);
        }
        /// <summary>
        /// 是否存在该记录
        /// </summary>
        public bool ExistsByCode(string type_id, string zd_code, string old_zd_code)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select count(1) from xy_zd_value");
            strSql.Append(" where type_id=@type_id and zd_code=@zd_code and zd_code<>@old_zd_code");
            SqlParameter[] parameters = {
                    new SqlParameter("@type_id", SqlDbType.NVarChar,50),
                    new SqlParameter("@zd_code", SqlDbType.NVarChar,50),
                    new SqlParameter("@old_zd_code", SqlDbType.NVarChar,50)
            };
            parameters[0].Value = type_id;
            parameters[1].Value = zd_code;
            parameters[2].Value = old_zd_code;

            return DbHelperSQL.Exists(strSql.ToString(), parameters);
        }


        /// <summary>
        /// 增加一条数据
        /// </summary>
        public int Add(XYcms.Model.zd_value model)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("insert into xy_zd_value(");
            strSql.Append("type_id,zd_name,zd_code,description,parent_code,sort_id,add_time,add_user_id,last_update_time,last_update_user_id)");
            strSql.Append(" values (");
            strSql.Append("@type_id,@zd_name,@zd_code,@description,@parent_code,@sort_id,@add_time,@add_user_id,@last_update_time,@last_update_user_id)");
            strSql.Append(";select @@IDENTITY");
            SqlParameter[] parameters = {
                    new SqlParameter("@type_id", SqlDbType.Int,4),
                    new SqlParameter("@zd_name", SqlDbType.NVarChar,50),
                    new SqlParameter("@zd_code", SqlDbType.NVarChar,50),
                    new SqlParameter("@description", SqlDbType.NVarChar,-1),
                    new SqlParameter("@parent_code", SqlDbType.NVarChar,50),
                    new SqlParameter("@sort_id", SqlDbType.Int,4),
                    new SqlParameter("@add_time", SqlDbType.DateTime),
                    new SqlParameter("@add_user_id", SqlDbType.Int,4),
                    new SqlParameter("@last_update_time", SqlDbType.DateTime),
                    new SqlParameter("@last_update_user_id", SqlDbType.Int,4)};
            parameters[0].Value = model.type_id;
            parameters[1].Value = model.zd_name;
            parameters[2].Value = model.zd_code;
            parameters[3].Value = model.description;
            parameters[4].Value = model.parent_code;
            parameters[5].Value = model.sort_id;
            parameters[6].Value = model.add_time;
            parameters[7].Value = model.add_user_id;
            parameters[8].Value = model.last_update_time;
            parameters[9].Value = model.last_update_user_id;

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
        public bool Update(XYcms.Model.zd_value model)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("update xy_zd_value set ");
            strSql.Append("type_id=@type_id,");
            strSql.Append("zd_name=@zd_name,");
            strSql.Append("zd_code=@zd_code,");
            strSql.Append("description=@description,");
            strSql.Append("parent_code=@parent_code,");
            strSql.Append("sort_id=@sort_id,");
            strSql.Append("add_time=@add_time,");
            strSql.Append("add_user_id=@add_user_id,");
            strSql.Append("last_update_time=@last_update_time,");
            strSql.Append("last_update_user_id=@last_update_user_id");
            strSql.Append(" where id=@id");
            SqlParameter[] parameters = {
                    new SqlParameter("@type_id", SqlDbType.Int,4),
                    new SqlParameter("@zd_name", SqlDbType.NVarChar,50),
                    new SqlParameter("@zd_code", SqlDbType.NVarChar,50),
                    new SqlParameter("@description", SqlDbType.NVarChar,-1),
                    new SqlParameter("@parent_code", SqlDbType.NVarChar,50),
                    new SqlParameter("@sort_id", SqlDbType.Int,4),
                    new SqlParameter("@add_time", SqlDbType.DateTime),
                    new SqlParameter("@add_user_id", SqlDbType.Int,4),
                    new SqlParameter("@last_update_time", SqlDbType.DateTime),
                    new SqlParameter("@last_update_user_id", SqlDbType.Int,4),
                    new SqlParameter("@id", SqlDbType.Int,4)};
            parameters[0].Value = model.type_id;
            parameters[1].Value = model.zd_name;
            parameters[2].Value = model.zd_code;
            parameters[3].Value = model.description;
            parameters[4].Value = model.parent_code;
            parameters[5].Value = model.sort_id;
            parameters[6].Value = model.add_time;
            parameters[7].Value = model.add_user_id;
            parameters[8].Value = model.last_update_time;
            parameters[9].Value = model.last_update_user_id;
            parameters[10].Value = model.id;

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
            strSql.Append("delete from xy_zd_value ");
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
            strSql.Append("delete from xy_zd_value ");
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
        public XYcms.Model.zd_value GetModel(int id)
        {

            StringBuilder strSql = new StringBuilder();
            strSql.Append("select  top 1 id,type_id,zd_name,zd_code,description,parent_code,sort_id,add_time,add_user_id,last_update_time,last_update_user_id from xy_zd_value ");
            strSql.Append(" where id=@id");
            SqlParameter[] parameters = {
                    new SqlParameter("@id", SqlDbType.Int,4)
            };
            parameters[0].Value = id;

            XYcms.Model.zd_value model = new XYcms.Model.zd_value();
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
        public XYcms.Model.zd_value DataRowToModel(DataRow row)
        {
            XYcms.Model.zd_value model = new XYcms.Model.zd_value();
            if (row != null)
            {
                if (row["id"] != null && row["id"].ToString() != "")
                {
                    model.id = int.Parse(row["id"].ToString());
                }
                if (row["type_id"] != null && row["type_id"].ToString() != "")
                {
                    model.type_id = int.Parse(row["type_id"].ToString());
                }
                if (row["zd_name"] != null)
                {
                    model.zd_name = row["zd_name"].ToString();
                }
                if (row["zd_code"] != null)
                {
                    model.zd_code = row["zd_code"].ToString();
                }
                if (row["description"] != null)
                {
                    model.description = row["description"].ToString();
                }
                if (row["parent_code"] != null)
                {
                    model.parent_code = row["parent_code"].ToString();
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
            strSql.Append("select id,type_id,zd_name,zd_code,description,parent_code,sort_id,add_time,add_user_id,last_update_time,last_update_user_id ");
            strSql.Append(" FROM xy_zd_value ");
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
            strSql.Append(" id,type_id,zd_name,zd_code,description,parent_code,sort_id,add_time,add_user_id,last_update_time,last_update_user_id ");
            strSql.Append(" FROM xy_zd_value ");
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
            strSql.Append("select count(1) FROM xy_zd_value ");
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
            strSql.Append(")AS Row, T.*  from xy_zd_value T ");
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
			parameters[0].Value = "xy_zd_value";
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
            strSql.Append("select a.*,b.type_name,b.call_index FROM  xy_zd_value a left join xy_zd_type b on a.type_id=b.id");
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
            strSql.Append("update xy_zd_value set " + strValue);
            strSql.AppendFormat(" where id={0}", id);
            int obj = DbHelperSQL.ExecuteSql(strSql.ToString());
            if (obj > 0)
                return true;
            else
                return false;
        }

        /// <summary>
        /// 获取字典取值
        /// </summary>
        public string GetZdCode(int type_id)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select isnull(max(zd_code),100)+1 zd_code from xy_zd_value  where [type_id]=@type_id ");
            SqlParameter[] parameters = {
                    new SqlParameter("@type_id", SqlDbType.Int,4)
            };
            parameters[0].Value = type_id;

            object obj = DbHelperSQL.GetSingle(strSql.ToString(),parameters);
            if (obj == null)
            {
                return "";
            }
            else
            {
                return obj.ToString();
            }
        }

        #endregion  ExtensionMethod
    }
}

