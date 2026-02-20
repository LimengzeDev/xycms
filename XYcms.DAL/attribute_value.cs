using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using XYcms.DBUtility;

namespace XYcms.DAL
{	
    /// <summary>
    /// 数据访问类:attribute_value
    /// </summary>
    public partial class attribute_value
    {
        private string databaseprefix; //数据库表名前缀
        public attribute_value(string _databaseprefix)
        {
            databaseprefix = _databaseprefix;
        }
        #region  BasicMethod

        /// <summary>
        /// 得到最大ID
        /// </summary>
        public int GetMaxId()
        {
            return DbHelperSQL.GetMaxID("site_id", "xy_attribute_value");
        }

        /// <summary>
        /// 是否存在该记录
        /// </summary>
        public bool Exists(int article_id)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select count(1) from xy_attribute_value");
            strSql.Append(" where article_id=@article_id ");
            SqlParameter[] parameters = {
					new SqlParameter("@article_id", SqlDbType.Int,4)	};
            parameters[0].Value = article_id;

            return DbHelperSQL.Exists(strSql.ToString(), parameters);
        } 
        /// <summary>
        /// 是否存在该记录
        /// </summary>
        public bool Exists(int site_id, int article_id)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select count(1) from xy_attribute_value");
            strSql.Append(" where site_id=@site_id and article_id=@article_id ");
            SqlParameter[] parameters = {
					new SqlParameter("@site_id", SqlDbType.Int,4),
					new SqlParameter("@article_id", SqlDbType.Int,4)			};
            parameters[0].Value = site_id;
            parameters[1].Value = article_id;

            return DbHelperSQL.Exists(strSql.ToString(), parameters);
        } 

        /// <summary>
        /// 删除一条数据
        /// </summary>
        public bool Delete(int site_id, int article_id)
        {

            StringBuilder strSql = new StringBuilder();
            strSql.Append("delete from xy_attribute_value ");
            strSql.Append(" where site_id=@site_id and article_id=@article_id ");
            SqlParameter[] parameters = {
					new SqlParameter("@site_id", SqlDbType.Int,4),
					new SqlParameter("@article_id", SqlDbType.Int,4)			};
            parameters[0].Value = site_id;
            parameters[1].Value = article_id;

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
        /// 获得数据列表
        /// </summary>
        public DataSet GetList(string strWhere)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select site_id,article_id,sub_title,source,author,goods_no,stock_quantity,market_price,sell_price,point,video_src ");
            strSql.Append(" FROM xy_attribute_value ");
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
            strSql.Append(" site_id,article_id,sub_title,source,author,goods_no,stock_quantity,market_price,sell_price,point,video_src ");
            strSql.Append(" FROM xy_attribute_value ");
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
            strSql.Append("select count(1) FROM xy_attribute_value ");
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
                strSql.Append("order by T.article_id desc");
            }
            strSql.Append(")AS Row, T.*  from xy_attribute_value T ");
            if (!string.IsNullOrEmpty(strWhere.Trim()))
            {
                strSql.Append(" WHERE " + strWhere);
            }
            strSql.Append(" ) TT");
            strSql.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
            return DbHelperSQL.Query(strSql.ToString());
        }
         

        #endregion  BasicMethod
        #region  ExtensionMethod

        #endregion  ExtensionMethod
    }
}