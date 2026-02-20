using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Data.SqlClient;
using XYcms.DBUtility;
using XYcms.Common;

namespace XYcms.DAL
{
    /// <summary>
    /// 数据访问类:URL配置参数
    /// </summary>
    public partial class url_param
    {
        private string databaseprefix; //数据库表名前缀
        public url_param(string _databaseprefix)
        {
            databaseprefix = _databaseprefix;
        }

        #region  基本方法===========================
        /// <summary>
        /// 是否存在该记录
        /// </summary>
        public bool Exists(int id)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.AppendFormat("select count(1) from {0}url_param", databaseprefix);
            strSql.Append(" where id=@id");
            SqlParameter[] parameters = {
					new SqlParameter("@id", SqlDbType.Int,4)
			};
            parameters[0].Value = id;

            return DbHelperSQL.Exists(strSql.ToString(), parameters);
        }


        /// <summary>
        /// 增加一条数据
        /// </summary>
        public int Add(XYcms.Model.url_param model)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.AppendFormat("insert into {0}url_param(", databaseprefix);
            strSql.Append("site_id,channel_id,config_id,path,pattern,querystring)");
            strSql.Append(" values (");
            strSql.Append("@site_id,@channel_id,@config_id,@path,@pattern,@querystring)");
            strSql.Append(";select @@IDENTITY");
            SqlParameter[] parameters = {
					new SqlParameter("@site_id", SqlDbType.Int,4),
					new SqlParameter("@channel_id", SqlDbType.Int,4),
					new SqlParameter("@config_id", SqlDbType.Int,4),
					new SqlParameter("@path", SqlDbType.NVarChar,100),
					new SqlParameter("@pattern", SqlDbType.NVarChar,100),
					new SqlParameter("@querystring", SqlDbType.NVarChar,100)};
            parameters[0].Value = model.site_id;
            parameters[1].Value = model.channel_id;
            parameters[2].Value = model.config_id;
            parameters[3].Value = model.path;
            parameters[4].Value = model.pattern;
            parameters[5].Value = model.querystring;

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
        public bool Update(XYcms.Model.url_param model)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.AppendFormat("update {0}url_param set ", databaseprefix);
            strSql.Append("site_id=@site_id,");
            strSql.Append("channel_id=@channel_id,");
            strSql.Append("config_id=@config_id,");
            strSql.Append("path=@path,");
            strSql.Append("pattern=@pattern,");
            strSql.Append("querystring=@querystring");
            strSql.Append(" where id=@id");
            SqlParameter[] parameters = {
					new SqlParameter("@site_id", SqlDbType.Int,4),
					new SqlParameter("@channel_id", SqlDbType.Int,4),
					new SqlParameter("@config_id", SqlDbType.Int,4),
					new SqlParameter("@path", SqlDbType.NVarChar,100),
					new SqlParameter("@pattern", SqlDbType.NVarChar,100),
					new SqlParameter("@querystring", SqlDbType.NVarChar,100),
					new SqlParameter("@id", SqlDbType.Int,4)};
            parameters[0].Value = model.site_id;
            parameters[1].Value = model.channel_id;
            parameters[2].Value = model.config_id;
            parameters[3].Value = model.path;
            parameters[4].Value = model.pattern;
            parameters[5].Value = model.querystring;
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
        /// 删除一条数据
        /// </summary>
        public bool Delete(int id)
        {

            StringBuilder strSql = new StringBuilder();
            strSql.AppendFormat("delete from {0}url_param ", databaseprefix);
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
        /// 删除一条数据
        /// </summary>
        public bool Delete(int site_id, int config_id)
        {

            StringBuilder strSql = new StringBuilder();
            strSql.AppendFormat("delete from {0}url_param ", databaseprefix);
            strSql.Append(" where site_id=@site_id and config_id=@config_id");
            SqlParameter[] parameters = {
					new SqlParameter("@site_id", SqlDbType.Int,4),
					new SqlParameter("@config_id", SqlDbType.Int,4)
			};
            parameters[0].Value = site_id;
            parameters[1].Value = config_id;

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
            strSql.AppendFormat("delete from {0}url_param ", databaseprefix);
            strSql.AppendFormat(" where id in ({0})  ", idlist);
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
        public XYcms.Model.url_param GetModel(int id)
        {

            StringBuilder strSql = new StringBuilder();
            strSql.AppendFormat("select  top 1 id,site_id,channel_id,config_id,path,pattern,querystring from {0}url_param ", databaseprefix);
            strSql.Append(" where id=@id");
            SqlParameter[] parameters = {
					new SqlParameter("@id", SqlDbType.Int,4)
			};
            parameters[0].Value = id;

            XYcms.Model.url_param model = new XYcms.Model.url_param();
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
        public XYcms.Model.url_param DataRowToModel(DataRow row)
        {
            XYcms.Model.url_param model = new XYcms.Model.url_param();
            if (row != null)
            {
                if (row["id"] != null && row["id"].ToString() != "")
                {
                    model.id = int.Parse(row["id"].ToString());
                }
                if (row["site_id"] != null && row["site_id"].ToString() != "")
                {
                    model.site_id = int.Parse(row["site_id"].ToString());
                }
                if (row["channel_id"] != null && row["channel_id"].ToString() != "")
                {
                    model.channel_id = int.Parse(row["channel_id"].ToString());
                }
                if (row["config_id"] != null && row["config_id"].ToString() != "")
                {
                    model.config_id = int.Parse(row["config_id"].ToString());
                }
                if (row["path"] != null)
                {
                    model.path = row["path"].ToString();
                }
                if (row["pattern"] != null)
                {
                    model.pattern = row["pattern"].ToString();
                }
                if (row["querystring"] != null)
                {
                    model.querystring = row["querystring"].ToString();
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
            strSql.Append("select id,site_id,channel_id,config_id,path,pattern,querystring ");
            strSql.AppendFormat(" FROM {0}url_param ", databaseprefix);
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
            strSql.Append(" id,site_id,channel_id,config_id,path,pattern,querystring ");
            strSql.AppendFormat(" FROM {0}url_param ", databaseprefix);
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
            strSql.AppendFormat("select count(1) FROM {0}url_param ", databaseprefix);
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
            strSql.AppendFormat(")AS Row, T.*  from {0}url_param T ", databaseprefix);
            if (!string.IsNullOrEmpty(strWhere.Trim()))
            {
                strSql.Append(" WHERE " + strWhere);
            }
            strSql.Append(" ) TT");
            strSql.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
            return DbHelperSQL.Query(strSql.ToString());
        }

        /// <summary>
        /// 获得查询分页数据
        /// </summary>
        public DataSet GetList(int pageSize, int pageIndex, string strWhere, string filedOrder, out int recordCount)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.AppendFormat("select * FROM {0}url_param", databaseprefix);
            if (strWhere.Trim() != "")
            {
                strSql.Append(" where " + strWhere);
            }
            recordCount = Convert.ToInt32(DbHelperSQL.GetSingle(PagingHelper.CreateCountingSql(strSql.ToString())));
            return DbHelperSQL.Query(PagingHelper.CreatePagingSql(recordCount, pageSize, pageIndex, strSql.ToString(), filedOrder));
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
            parameters[0].Value = "xy_url_param";
            parameters[1].Value = "id";
            parameters[2].Value = PageSize;
            parameters[3].Value = PageIndex;
            parameters[4].Value = 0;
            parameters[5].Value = 0;
            parameters[6].Value = strWhere;	
            return DbHelperSQL.RunProcedure("UP_GetRecordByPage",parameters,"ds");
        }*/

        #endregion

        #region  扩展方法===========================

        #endregion
    }
}