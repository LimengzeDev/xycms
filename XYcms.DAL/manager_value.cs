using System;
using System.Data;
using System.Text;
using System.Data.SqlClient;
using XYcms.DBUtility;
using XYcms.Common;

namespace XYcms.DAL
{
    /// <summary>
    /// 数据访问类:manager_value
    /// </summary>
    public partial class manager_value
    {
        public manager_value()
        {

        }
        #region  BasicMethod
        /// <summary>
        /// 是否存在该记录
        /// </summary>
        public bool Exists(Guid id)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select count(1) from manager_value");
            strSql.Append(" where id=@id");
            SqlParameter[] parameters = {
					new SqlParameter("@id", SqlDbType.UniqueIdentifier,16)
			};
            parameters[0].Value = id;

            return DbHelperSQL.Exists(strSql.ToString(), parameters);
        }


        /// <summary>
        /// 增加一条数据
        /// </summary>
        public bool Add(XYcms.Model.manager_value model)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("insert into manager_value(");
            strSql.Append("obj_id,nav_name,action_type)");
            strSql.Append(" values (");
            strSql.Append("@obj_id,@nav_name,@action_type)");
            SqlParameter[] parameters = {
					new SqlParameter("@obj_id", SqlDbType.Int,4),
					new SqlParameter("@nav_name", SqlDbType.NVarChar,100),
					new SqlParameter("@action_type", SqlDbType.NVarChar,50),
					new SqlParameter("@channel_id", SqlDbType.Int,4),
					new SqlParameter("@site_id", SqlDbType.Int,4),
					new SqlParameter("@site_path", SqlDbType.NVarChar,100),
                    new SqlParameter("@id",SqlDbType.UniqueIdentifier,16)
                                        };
            parameters[0].Value = model.obj_id;
            parameters[1].Value = model.nav_name;
            parameters[2].Value = model.action_type;
            parameters[3].Value = model.channel_id;
            parameters[4].Value = model.site_id;
            parameters[5].Value = model.site_path;
            parameters[6].Value = model.id;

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
        public bool Update(XYcms.Model.manager_value model)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("update manager_value set ");
            strSql.Append("obj_id=@obj_id,");
            strSql.Append("nav_name=@nav_name,");
            strSql.Append("action_type=@action_type,");
            strSql.Append("channel_id=@channel_id,");
            strSql.Append("site_id=@site_id,");
            strSql.Append("site_path=@site_path");
            strSql.Append(" where id=@id");
            SqlParameter[] parameters = {
					new SqlParameter("@obj_id", SqlDbType.Int,4),
					new SqlParameter("@nav_name", SqlDbType.NVarChar,100),
					new SqlParameter("@action_type", SqlDbType.NVarChar,50),
					new SqlParameter("@id", SqlDbType.UniqueIdentifier,16),
					new SqlParameter("@channel_id", SqlDbType.Int,4),
					new SqlParameter("@site_id", SqlDbType.Int,4),
					new SqlParameter("@site_path", SqlDbType.NVarChar,100)
                                        };
            parameters[0].Value = model.obj_id;
            parameters[1].Value = model.nav_name;
            parameters[2].Value = model.action_type;
            parameters[3].Value = model.id;
            parameters[4].Value = model.channel_id;
            parameters[5].Value = model.site_id;
            parameters[6].Value = model.site_path;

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
            strSql.Append("delete from manager_value ");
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
            strSql.Append("delete from manager_value ");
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
        public XYcms.Model.manager_value GetModel(Guid id)
        {

            StringBuilder strSql = new StringBuilder();
            strSql.Append("select  top 1 id,obj_id,nav_name,action_type from manager_value ");
            strSql.Append(" where id=@id");
            SqlParameter[] parameters = {
					new SqlParameter("@id", SqlDbType.UniqueIdentifier,16)
			};
            parameters[0].Value = id;

            XYcms.Model.manager_value model = new XYcms.Model.manager_value();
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
        public DataSet GetList(string strWhere)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select id,obj_id,nav_name,action_type,channel_id,site_id,site_path ");
            strSql.Append(" FROM manager_value ");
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
            strSql.Append(" id,obj_id,nav_name,action_type,channel_id,site_id,site_path ");
            strSql.Append(" FROM manager_value ");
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
            strSql.Append("select count(1) FROM manager_value,channel_id,site_id,site_path ");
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
            strSql.Append(")AS Row, T.*  from manager_value T ");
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
            parameters[0].Value = "manager_value";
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
        /// 获得数据列表
        /// </summary>
        public DataSet GetList(int role_id, int user_id)
        {
            string strSql = @"select id,role_id as obj_id, nav_name, action_type,channel_id,site_id,site_path from xy_manager_role_value where role_id=@role_id
                                union all
                            select id, user_id as obj_id, nav_name, action_type,channel_id,site_id,site_path from xy_manager_user_value where user_id=@user_id";

            SqlParameter[] parameters = {
					new SqlParameter("@role_id", SqlDbType.Int,4),
					new SqlParameter("@user_id", SqlDbType.Int,4)};
            parameters[0].Value = role_id;
            parameters[1].Value = user_id;

            DataSet ds = DbHelperSQL.Query(strSql, parameters);
            return ds;
        }
        #endregion  ExtensionMethod
    }
}

