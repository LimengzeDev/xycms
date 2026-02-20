using System;
using System.Data;
using System.Text;
using System.Data.SqlClient;
using XYcms.DBUtility;
using XYcms.Common;//Please add references
namespace XYcms.DAL
{
    /// <summary>
    /// 数据访问类:analyse
    /// </summary>
    public partial class analyse
    {
        public analyse()
        { }
        #region  BasicMethod

        /// <summary>
        /// 是否存在该记录
        /// </summary>
        public bool Exists(Guid id)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select count(1) from xy_analyse");
            strSql.Append(" where id=@id ");
            SqlParameter[] parameters = {
					new SqlParameter("@id", SqlDbType.UniqueIdentifier,16)			};
            parameters[0].Value = id;

            return DbHelperSQL.Exists(strSql.ToString(), parameters);
        }


        /// <summary>
        /// 增加一条数据
        /// </summary>
        public bool Add(XYcms.Model.analyse model)
        {
            int rows = 0;
            bool _flag = false;
            using (SqlConnection conn = new SqlConnection(DbHelperSQL.connectionString))
            {
                conn.Open();
                using (SqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        #region 添加主表数据====================
                        StringBuilder strSql = new StringBuilder();
                        strSql.Append("insert into xy_analyse(");
                        strSql.Append("id,site_id,report_code,report_name,report_sql,report_url,update_time,update_user,sort_id)");
                        strSql.Append(" values (");
                        strSql.Append("@id,@site_id,@report_code,@report_name,@report_sql,@report_url,@update_time,@update_user,@sort_id)");
                        SqlParameter[] parameters = {
					new SqlParameter("@id", SqlDbType.UniqueIdentifier,16),
					new SqlParameter("@site_id", SqlDbType.Int,4),
					new SqlParameter("@report_code", SqlDbType.NVarChar,50),
					new SqlParameter("@report_name", SqlDbType.NVarChar,256),
					new SqlParameter("@report_sql", SqlDbType.NVarChar,-1),
					new SqlParameter("@report_url", SqlDbType.NVarChar,256),
					new SqlParameter("@update_time", SqlDbType.DateTime),
					new SqlParameter("@update_user", SqlDbType.Int,4),
					new SqlParameter("@sort_id", SqlDbType.Int,4)};
                        parameters[0].Value = Guid.NewGuid();
                        parameters[1].Value = model.site_id;
                        parameters[2].Value = model.report_code;
                        parameters[3].Value = model.report_name;
                        parameters[4].Value = model.report_sql;
                        parameters[5].Value = model.report_url;
                        parameters[6].Value = model.update_time;
                        parameters[7].Value = model.update_user;
                        parameters[8].Value = model.sort_id;

                        rows = DbHelperSQL.ExecuteSql(conn, trans, strSql.ToString(), parameters);

                        #endregion

                        #region 保存URL配置
                        string strSql2 = @"declare @config_id int
                                                insert into xy_url_config (site_id,channel_id,name,[type],[page],inherit,templet,pagesize)
                                                values (@site_id,0,@UrlName,'plugin',@UrlName+'.aspx','XYcms.Web.Plugin.Analyse.analyse',@UrlName+'.html',null)

                                                set @config_id=@@identity
                                                insert into xy_url_param (site_id,channel_id,config_id,[path],pattern,querystring)
                                                values (@site_id,0,@config_id,@UrlName+'.aspx',@UrlName+'.aspx','')";


                        SqlParameter[] parameters1 = {
					                new SqlParameter("@site_id", SqlDbType.Int,4),
					                new SqlParameter("@UrlName", SqlDbType.NVarChar,100)};
                        parameters1[0].Value = model.site_id;
                        parameters1[1].Value = model.report_url.TrimStart('/').Split('.')[0];
                        rows = DbHelperSQL.ExecuteSql(conn, trans, strSql2, parameters1); //带事务
                        #endregion
                        if (rows > 0)
                            _flag = true;
                        trans.Commit();
                    }
                    catch
                    {
                        trans.Rollback();
                        _flag = false;
                    }
                }
            }
            return _flag;
        }
        /// <summary>
        /// 更新一条数据
        /// </summary>
        public bool Update(XYcms.Model.analyse model)
        {
            int rows = 0;
            bool _flag = false;
            using (SqlConnection conn = new SqlConnection(DbHelperSQL.connectionString))
            {
                conn.Open();
                using (SqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        #region 添加主表数据====================
                        StringBuilder strSql = new StringBuilder();
                        strSql.Append("update xy_analyse set ");
                        strSql.Append("site_id=@site_id,");
                        strSql.Append("report_code=@report_code,");
                        strSql.Append("report_name=@report_name,");
                        strSql.Append("report_sql=@report_sql,");
                        strSql.Append("report_url=@report_url,");
                        strSql.Append("update_time=@update_time,");
                        strSql.Append("update_user=@update_user,");
                        strSql.Append("sort_id=@sort_id");
                        strSql.Append(" where id=@id ");
                        SqlParameter[] parameters = {
					new SqlParameter("@site_id", SqlDbType.Int,4),
					new SqlParameter("@report_code", SqlDbType.NVarChar,50),
					new SqlParameter("@report_name", SqlDbType.NVarChar,256),
					new SqlParameter("@report_sql", SqlDbType.NVarChar,-1),
					new SqlParameter("@report_url", SqlDbType.NVarChar,256),
					new SqlParameter("@update_time", SqlDbType.DateTime),
					new SqlParameter("@update_user", SqlDbType.Int,4),
					new SqlParameter("@sort_id", SqlDbType.Int,4),
					new SqlParameter("@id", SqlDbType.UniqueIdentifier,16)};
                        parameters[0].Value = model.site_id;
                        parameters[1].Value = model.report_code;
                        parameters[2].Value = model.report_name;
                        parameters[3].Value = model.report_sql;
                        parameters[4].Value = model.report_url;
                        parameters[5].Value = model.update_time;
                        parameters[6].Value = model.update_user;
                        parameters[7].Value = model.sort_id;
                        parameters[8].Value = model.id;

                        rows = DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);
                        #endregion

                        #region 保存URL配置(如果有修改，手动修改URL配置)
                        //                        string strSql2 = @"declare @config_id int
                        //                                                insert into xy_url_config (site_id,channel_id,name,[type],[page],inherit,templet,pagesize)
                        //                                                values (@site_id,0,@UrlName,'other',@UrlName+'.aspx','XYcms.Web.Plugin.Analyse.analyse',@UrlName+'.html',null)
                        //
                        //                                                set @config_id=@@identity
                        //                                                insert into xy_url_param (site_id,channel_id,config_id,[path],pattern,querystring)
                        //                                                values (@site_id,0,@config_id,@UrlName+'.aspx',@UrlName+'.aspx','')";


                        //                        SqlParameter[] parameters1 = {
                        //                                    new SqlParameter("@site_id", SqlDbType.Int,4),
                        //                                    new SqlParameter("@UrlName", SqlDbType.NVarChar,100)};
                        //                        parameters1[0].Value = model.site_id;
                        //                        parameters1[1].Value = model.report_url.TrimStart('/');
                        //                        rows = DbHelperSQL.ExecuteSql(conn, trans, strSql2, parameters1); //带事务
                        #endregion


                        if (rows > 0)
                            _flag = true;
                        trans.Commit();
                    }
                    catch
                    {
                        trans.Rollback();
                        _flag = false;
                    }
                }
            }
            return _flag;
        }

        /// <summary>
        /// 删除一条数据
        /// </summary>
        public bool Delete(Guid id)
        {

            StringBuilder strSql = new StringBuilder();
            strSql.Append("delete from xy_analyse ");
            strSql.Append(" where id=@id ");
            SqlParameter[] parameters = {
					new SqlParameter("@id", SqlDbType.UniqueIdentifier,16)			};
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
            strSql.Append("delete from xy_analyse ");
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
        public XYcms.Model.analyse GetModel(Guid id)
        {

            StringBuilder strSql = new StringBuilder();
            strSql.Append("select  top 1 id,site_id,report_code,report_name,report_sql,report_url,update_time,update_user,sort_id from xy_analyse ");
            strSql.Append(" where id=@id ");
            SqlParameter[] parameters = {
					new SqlParameter("@id", SqlDbType.UniqueIdentifier,16)			};
            parameters[0].Value = id;

            XYcms.Model.analyse model = new XYcms.Model.analyse();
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
        public XYcms.Model.analyse DataRowToModel(DataRow row)
        {
            XYcms.Model.analyse model = new XYcms.Model.analyse();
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
                if (row["report_code"] != null)
                {
                    model.report_code = row["report_code"].ToString();
                }
                if (row["report_name"] != null)
                {
                    model.report_name = row["report_name"].ToString();
                }
                if (row["report_sql"] != null)
                {
                    model.report_sql = row["report_sql"].ToString();
                }
                if (row["report_url"] != null)
                {
                    model.report_url = row["report_url"].ToString();
                }
                if (row["update_time"] != null && row["update_time"].ToString() != "")
                {
                    model.update_time = DateTime.Parse(row["update_time"].ToString());
                }
                if (row["update_user"] != null && row["update_user"].ToString() != "")
                {
                    model.update_user = int.Parse(row["update_user"].ToString());
                }
                if (row["sort_id"] != null && row["sort_id"].ToString() != "")
                {
                    model.sort_id = int.Parse(row["sort_id"].ToString());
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
            strSql.Append("select id,site_id,report_code,report_name,report_sql,report_url,update_time,update_user,sort_id ");
            strSql.Append(" FROM xy_analyse ");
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
            strSql.Append(" id,site_id,report_code,report_name,report_sql,report_url,update_time,update_user,sort_id ");
            strSql.Append(" FROM xy_analyse ");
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
            strSql.Append("select count(1) FROM xy_analyse ");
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
            strSql.Append(")AS Row, T.*  from xy_analyse T ");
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
            parameters[0].Value = "xy_analyse";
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
            strSql.Append("select a.*,b.title as site_name FROM  xy_analyse a left join xy_sites b on a.site_id=b.id");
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
        public bool UpdateField(Guid id, string strValue)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("update xy_analyse set " + strValue);
            strSql.AppendFormat(" where id='{0}'", id);
            int obj = DbHelperSQL.ExecuteSql(strSql.ToString());
            if (obj > 0)
                return true;
            else
                return false;
        }

        #endregion  ExtensionMethod
    }
}

