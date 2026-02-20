using System;
using System.Data;
using System.Text;
using System.Collections.Generic;
using System.Data.SqlClient;
using XYcms.DBUtility;
using XYcms.Common;

namespace XYcms.DAL
{
    /// <summary>
    /// 数据访问类:xy_column_user_auth
    /// </summary>
    public partial class column_user_auth
    {
        public column_user_auth()
        { }
        #region  BasicMethod
        /// <summary>
        /// 是否存在该记录
        /// </summary>
        public bool Exists(Guid id)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select count(1) from xy_column_user_auth");
            strSql.Append(" where id=@id");
            SqlParameter[] parameters = {
					new SqlParameter("@id", SqlDbType.UniqueIdentifier,16)
			};
            parameters[0].Value = id;

            return DbHelperSQL.Exists(strSql.ToString(), parameters);
        }

        /// <summary>
        /// 是否存在该记录
        /// </summary>
        public bool Exists(int user_id)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select count(1) from xy_column_user_auth");
            strSql.Append(" where user_id=@user_id");
            SqlParameter[] parameters = {
					new SqlParameter("@user_id", SqlDbType.Int,4)
			};
            parameters[0].Value = user_id;

            return DbHelperSQL.Exists(strSql.ToString(), parameters);
        }


        /// <summary>
        /// 增加一条数据
        /// </summary>
        public bool Add(XYcms.Model.column_user_auth model)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("insert into xy_column_user_auth(");
            strSql.Append("id,user_id,site_id,channel_id,column_ids,last_update_time)");
            strSql.Append(" values (");
            strSql.Append("@id,@user_id,@site_id,@channel_id,@column_ids,@last_update_time)");

            SqlParameter[] parameters = {
					new SqlParameter("@user_id", SqlDbType.Int,4),
					new SqlParameter("@site_id", SqlDbType.Int,4),
					new SqlParameter("@channel_id", SqlDbType.Int,4),
					new SqlParameter("@column_ids", SqlDbType.NVarChar,-1),
					new SqlParameter("@last_update_time", SqlDbType.DateTime),
					new SqlParameter("@id", SqlDbType.UniqueIdentifier,16)
                                        };
            parameters[0].Value = model.user_id;
            parameters[1].Value = model.site_id;
            parameters[2].Value = model.channel_id;
            parameters[3].Value = model.column_ids;
            parameters[4].Value = model.last_update_time;
            parameters[5].Value = model.id;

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
        /// 更新一条数据
        /// </summary>
        public bool Update(XYcms.Model.column_user_auth model)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("update xy_column_user_auth set ");
            strSql.Append("site_id=@site_id,");
            strSql.Append("channel_id=@channel_id,");
            strSql.Append("column_ids=@column_ids,");
            strSql.Append("last_update_time=@last_update_time");
            strSql.Append(" where user_id=@user_id");
            SqlParameter[] parameters = {
					new SqlParameter("@user_id", SqlDbType.Int,4),
					new SqlParameter("@site_id", SqlDbType.Int,4),
					new SqlParameter("@channel_id", SqlDbType.Int,4),
					new SqlParameter("@column_ids", SqlDbType.NVarChar,-1),
					new SqlParameter("@last_update_time", SqlDbType.DateTime)
                                        };
            parameters[0].Value = model.user_id;
            parameters[1].Value = model.site_id;
            parameters[2].Value = model.channel_id;
            parameters[3].Value = model.column_ids;
            parameters[4].Value = model.last_update_time;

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
        public bool Delete(Guid id)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("delete from xy_column_user_auth ");
            strSql.Append(" where id=@id");
            SqlParameter[] parameters = {
					new SqlParameter("@id", SqlDbType.UniqueIdentifier,16)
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
            strSql.Append("delete from xy_column_user_auth ");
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
        public XYcms.Model.column_user_auth GetModel(Guid id)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select  top 1 id,user_id,site_id,channel_id,column_ids,last_update_time from xy_column_user_auth ");
            strSql.Append(" where id=@id");
            SqlParameter[] parameters = {
					new SqlParameter("@id", SqlDbType.UniqueIdentifier,16)
			};
            parameters[0].Value = id;
             
            DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters);
            if (ds != null && ds.Tables[0].Rows.Count > 0)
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
        public XYcms.Model.column_user_auth GetModel(int user_id)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select  top 1 id,user_id,site_id,channel_id,column_ids,last_update_time from xy_column_user_auth ");
            strSql.Append(" where user_id=@user_id");
            SqlParameter[] parameters = {
					new SqlParameter("@user_id", SqlDbType.Int,4)
			};
            parameters[0].Value = user_id;

            DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters);
            if (ds!=null && ds.Tables[0].Rows.Count > 0)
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
        public XYcms.Model.column_user_auth DataRowToModel(DataRow row)
        {
            XYcms.Model.column_user_auth model = new XYcms.Model.column_user_auth();
            if (row != null)
            {
                if (row["id"] != null && row["id"].ToString() != "")
                {
                    model.id = new Guid(row["id"].ToString());
                }
                if (row["user_id"] != null && row["user_id"].ToString() != "")
                {
                    model.user_id = int.Parse(row["user_id"].ToString());
                }
                if (row["site_id"] != null && row["site_id"].ToString() != "")
                {
                    model.site_id = int.Parse(row["site_id"].ToString());
                }
                if (row["channel_id"] != null && row["channel_id"].ToString() != "")
                {
                    model.channel_id = int.Parse(row["channel_id"].ToString());
                }
                if (row["column_ids"] != null)
                {
                    model.column_ids = row["column_ids"].ToString();
                }
                if (row["last_update_time"] != null && row["last_update_time"].ToString() != "")
                {
                    model.last_update_time = DateTime.Parse(row["last_update_time"].ToString());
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
            strSql.Append("select id,user_id,site_id,channel_id,column_ids,last_update_time ");
            strSql.Append(" FROM xy_column_user_auth ");
            if (strWhere.Trim() != "")
            {
                strSql.Append(" where " + strWhere);
            }
            return DbHelperSQL.Query(strSql.ToString());
        }

        /// <summary>
        /// 获得用户栏目权限数据列表
        /// </summary>
        public DataSet GetUserColumnList(int user_id)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.AppendLine("declare @column_ids nvarchar(max),@sql nvarchar(max) ");
            strSql.AppendLine("SELECT @column_ids=column_ids FROM xy_column_user_auth WHERE  user_id = @user_id ");
            strSql.AppendLine(" if (isnull(@column_ids,'')='')  begin set @column_ids='-1' end ");
            strSql.AppendLine("set @sql='SELECT site_id,channel_id,id AS column_id FROM   xy_article_category WHERE id IN ('+@column_ids+')' ");
            strSql.Append("exec (@sql) "); 
            SqlParameter[] parameters = {
					new SqlParameter("@user_id", SqlDbType.Int,4)
			                        };
            parameters[0].Value = user_id;
            return DbHelperSQL.Query(strSql.ToString(), parameters);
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
            strSql.Append(" id,user_id,site_id,channel_id,column_ids,last_update_time ");
            strSql.Append(" FROM xy_column_user_auth ");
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
            strSql.Append("select count(1) FROM xy_column_user_auth ");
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
            strSql.Append(")AS Row, T.*  from xy_column_user_auth T ");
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
            parameters[0].Value = "xy_column_user_auth";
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

        #endregion  ExtensionMethod
    }
}