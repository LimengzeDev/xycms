using System;
using System.Text;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Data;
using XYcms.Common;
using XYcms.DBUtility;

namespace XYcms.DAL
{
    //xy_article_tag 	
    public partial class article_tag
    {
        public article_tag() { }

        #region  基本方法

        public bool Exists(Guid id)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select count(1) from xy_article_tag");
            strSql.Append(" where ");
            strSql.Append(" id = @id  ");
            SqlParameter[] parameters = {
                    new SqlParameter("@id", SqlDbType.UniqueIdentifier,16)          };
            parameters[0].Value = id;

            return DbHelperSQL.Exists(strSql.ToString(), parameters);
        }


        /// <summary>
        /// 增加一条数据
        /// </summary>
        public bool Add(Model.article_tag model)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("insert into xy_article_tag(");
            strSql.Append("id,site_id,channel_id,article_id,tag");
            strSql.Append(") values (");
            strSql.Append("@id,@site_id,@channel_id,@article_id,@tag");
            strSql.Append(") ");

            SqlParameter[] parameters = {
                        new SqlParameter("@id", SqlDbType.UniqueIdentifier,16) ,
                        new SqlParameter("@site_id", SqlDbType.Int,4) ,
                        new SqlParameter("@channel_id", SqlDbType.Int,4) ,
                        new SqlParameter("@article_id", SqlDbType.Int,4) ,
                        new SqlParameter("@tag", SqlDbType.NVarChar,50)

            };

            parameters[0].Value = Guid.NewGuid();
            parameters[1].Value = model.site_id;
            parameters[2].Value = model.channel_id;
            parameters[3].Value = model.article_id;
            parameters[4].Value = model.tag;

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
        public bool Update(Model.article_tag model)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("update xy_article_tag set ");

            strSql.Append(" id = @id , ");
            strSql.Append(" site_id = @site_id , ");
            strSql.Append(" channel_id = @channel_id , ");
            strSql.Append(" article_id = @article_id , ");
            strSql.Append(" tag = @tag  ");
            strSql.Append(" where id=@id  ");

            SqlParameter[] parameters = {
                        new SqlParameter("@id", SqlDbType.UniqueIdentifier,16) ,
                        new SqlParameter("@site_id", SqlDbType.Int,4) ,
                        new SqlParameter("@channel_id", SqlDbType.Int,4) ,
                        new SqlParameter("@article_id", SqlDbType.Int,4) ,
                        new SqlParameter("@tag", SqlDbType.NVarChar,50)

            };

            parameters[0].Value = model.id;
            parameters[1].Value = model.site_id;
            parameters[2].Value = model.channel_id;
            parameters[3].Value = model.article_id;
            parameters[4].Value = model.tag;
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
            strSql.Append("delete from xy_article_tag ");
            strSql.Append(" where id=@id ");
            SqlParameter[] parameters = {
                    new SqlParameter("@id", SqlDbType.UniqueIdentifier,16)          };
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
        /// 得到一个对象实体
        /// </summary>
        public Model.article_tag GetModel(Guid id)
        {

            StringBuilder strSql = new StringBuilder();
            strSql.Append("select id, site_id, channel_id, article_id, tag  ");
            strSql.Append("  from xy_article_tag ");
            strSql.Append(" where id=@id ");
            SqlParameter[] parameters = {
                    new SqlParameter("@id", SqlDbType.UniqueIdentifier,16)          };
            parameters[0].Value = id;


            Model.article_tag model = new Model.article_tag();
            DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters);

            if (ds.Tables[0].Rows.Count > 0)
            {

                if (ds.Tables[0].Rows[0]["id"].ToString() != "")
                {
                    model.id = new Guid(ds.Tables[0].Rows[0]["id"].ToString());
                }

                if (ds.Tables[0].Rows[0]["site_id"].ToString() != "")
                {
                    model.site_id = int.Parse(ds.Tables[0].Rows[0]["site_id"].ToString());
                }

                if (ds.Tables[0].Rows[0]["channel_id"].ToString() != "")
                {
                    model.channel_id = int.Parse(ds.Tables[0].Rows[0]["channel_id"].ToString());
                }

                if (ds.Tables[0].Rows[0]["article_id"].ToString() != "")
                {
                    model.article_id = int.Parse(ds.Tables[0].Rows[0]["article_id"].ToString());
                }

                model.tag = ds.Tables[0].Rows[0]["tag"].ToString();

                return model;
            }
            else
            {
                return null;
            }
        }


        /// <summary>
        /// 获得数据列表
        /// </summary>
        public DataSet GetList(string strWhere)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select * ");
            strSql.Append(" FROM xy_article_tag ");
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
            strSql.Append(" * ");
            strSql.Append(" FROM xy_article_tag ");
            if (strWhere.Trim() != "")
            {
                strSql.Append(" where " + strWhere);
            }
            strSql.Append(" order by " + filedOrder);
            return DbHelperSQL.Query(strSql.ToString());
        }


        /// <summary>
        /// 获取记录数
        /// </summary>
        public int GetRecordCount(string strWhere)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select count(1) FROM xy_article_tag ");
            if (strWhere.Trim() != "")
            {
                strSql.Append(" where " + DataSecurity.FilteSQLStr(strWhere));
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
        #endregion  基本方法

        #region   扩展方法 
        #endregion  扩展方法

        #region  分页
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
                strSql.Append("order by T.Id desc");
            }
            strSql.Append(")AS Row, T.*  from xy_article_tag T ");
            if (!string.IsNullOrEmpty(strWhere.Trim()))
            {
                strSql.Append(" WHERE " + DataSecurity.FilteSQLStr(strWhere));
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
            strSql.Append("select * FROM  xy_article_tag ");
            if (strWhere.Trim() != "")
            {
                strSql.Append(" where " + DataSecurity.FilteSQLStr(strWhere));
            }
            recordCount = Convert.ToInt32(DbHelperSQL.GetSingle(PagingHelper.CreateCountingSql(strSql.ToString())));
            return DbHelperSQL.Query(PagingHelper.CreatePagingSql(recordCount, pageSize, pageIndex, strSql.ToString(), filedOrder));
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
            SqlParameter[] parameters = {
                    new SqlParameter("@tblName", SqlDbType.NVarChar, 4000),
                    new SqlParameter("@PageSize", SqlDbType.Int),
                    new SqlParameter("@PageIndex", SqlDbType.Int),
                    new SqlParameter("@ShowField", SqlDbType.NVarChar,1000),
                    new SqlParameter("@OrderField", SqlDbType.NVarChar,1000),
                    new SqlParameter("@strWhere", SqlDbType.NVarChar,1000)
                    };
            parameters[0].Value = "xy_article_tag";
            parameters[1].Value = PageSize;
            parameters[2].Value = PageIndex;
            parameters[3].Value = ShowField;
            parameters[4].Value = OrderField;
            parameters[5].Value = strWhere;
            return DbHelperSQL.RunProcedure("UP_GetListByPage", parameters, "xy_article_tag", 3600);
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
            SqlParameter[] parameters = {
                    new SqlParameter("@tbName", SqlDbType.NVarChar, 255),
                    new SqlParameter("@FieldKey", SqlDbType.NVarChar, 1000),
                    new SqlParameter("@PageSize", SqlDbType.Int),
                    new SqlParameter("@PageCurrent", SqlDbType.Int),
                    new SqlParameter("@FieldShow", SqlDbType.NVarChar,1000),
                    new SqlParameter("@FieldOrder", SqlDbType.NVarChar,1000),
                    new SqlParameter("@Where", SqlDbType.NVarChar,1000)
                    };
            parameters[0].Value = "xy_article_tag";
            parameters[1].Value = pkFieldName == "" ? "id" : pkFieldName;
            parameters[2].Value = PageSize;
            parameters[3].Value = PageIndex;
            parameters[4].Value = FieldShow;
            parameters[5].Value = orderConditon;
            parameters[6].Value = strWhere;
            return DbHelperSQL.RunProcedure("UP_GetRecordByPageOrder", parameters, "xy_article_tag", 3600);
        }
        #endregion  分页


    }
}

