using System;
using System.Data;
using System.Text;
using System.Data.SqlClient;
using XYcms.DBUtility;
using XYcms.Common;
using System.Collections.Generic;

namespace XYcms.DAL
{
    /// <summary>
    /// 数据访问类:内容类别
    /// </summary>
    public partial class article_category
    {
        private string databaseprefix; //数据库表名前缀
        public article_category(string _databaseprefix)
        {
            databaseprefix = _databaseprefix;
        }

        #region 基本方法================================

        /// <summary>
        /// 是否存在该记录
        /// </summary>
        public bool Exists(int id)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select count(1) from " + databaseprefix + "article_category");
            strSql.Append(" where id=@id");
            SqlParameter[] parameters = {
                    new SqlParameter("@id", SqlDbType.Int,4)};
            parameters[0].Value = id;
            return DbHelperSQL.Exists(strSql.ToString(), parameters);
        }
        /// <summary>
        /// 是否存在该记录
        /// </summary>
        public bool Exists(int site_id, int id)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select count(1) from " + databaseprefix + "article_category");
            strSql.Append(" where site_id=@site_id and id=@id");
            SqlParameter[] parameters = {
                    new SqlParameter("@id", SqlDbType.Int,4),
                    new SqlParameter("@site_id", SqlDbType.Int,4)};
            parameters[0].Value = id;
            parameters[1].Value = site_id;
            return DbHelperSQL.Exists(strSql.ToString(), parameters);
        }
        /// <summary>
        /// 是否存在该记录
        /// </summary>
        public bool Exists(int site_id, string category_index)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select count(1) from " + databaseprefix + "article_category");
            strSql.Append(" where site_id=@site_id and call_index=@call_index");
            SqlParameter[] parameters = {
                    new SqlParameter("@call_index", SqlDbType.NVarChar,50),
                    new SqlParameter("@site_id", SqlDbType.Int,4)};
            parameters[0].Value = category_index;
            parameters[1].Value = site_id;
            return DbHelperSQL.Exists(strSql.ToString(), parameters);
        }

        /// <summary>
        /// 返回类别名称
        /// </summary>
        public string GetTitle(int id)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select top 1 title from " + databaseprefix + "article_category");
            strSql.Append(" where id=@id ");
            SqlParameter[] parameters = {
                    new SqlParameter("@id", SqlDbType.Int,4)};
            parameters[0].Value = id;
            string title = Convert.ToString(DbHelperSQL.GetSingle(strSql.ToString(), parameters));
            if (string.IsNullOrEmpty(title))
            {
                return "";
            }
            return title;
        }

        /// <summary>
        /// 返回类别名称
        /// </summary>
        public string GetTitle(int site_id, string category_index)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select top 1 title from " + databaseprefix + "article_category");
            strSql.Append(" where site_id=@site_id and call_index=@call_index");
            SqlParameter[] parameters = {
                    new SqlParameter("@call_index", SqlDbType.NVarChar,50),
                    new SqlParameter("@site_id", SqlDbType.Int,4)};
            parameters[0].Value = category_index;
            parameters[1].Value = site_id;
            string title = Convert.ToString(DbHelperSQL.GetSingle(strSql.ToString(), parameters));
            if (string.IsNullOrEmpty(title))
            {
                return "";
            }
            return title;
        }

        /// <summary>
        /// 返回类别封面图
        /// </summary>
        public string GetImgURL(int id)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select top 1 img_url from " + databaseprefix + "article_category");
            strSql.Append(" where id=@id ");
            SqlParameter[] parameters = {
                    new SqlParameter("@id", SqlDbType.Int,4)};
            parameters[0].Value = id;
            string img_url = Convert.ToString(DbHelperSQL.GetSingle(strSql.ToString(), parameters));
            if (string.IsNullOrEmpty(img_url))
            {
                return "";
            }
            return img_url;
        }

        /// <summary>
        /// 返回类别封面图
        /// </summary>
        public string GetImgURL(int site_id, string category_index)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select top 1 img_url from " + databaseprefix + "article_category");
            strSql.Append(" where site_id=@site_id and call_index=@call_index");
            SqlParameter[] parameters = {
                    new SqlParameter("@call_index", SqlDbType.NVarChar,50),
                    new SqlParameter("@site_id", SqlDbType.Int,4)};
            parameters[0].Value = category_index;
            parameters[1].Value = site_id;
            string img_url = Convert.ToString(DbHelperSQL.GetSingle(strSql.ToString(), parameters));
            if (string.IsNullOrEmpty(img_url))
            {
                return "";
            }
            return img_url;
        }

        /// <summary>
        /// 增加一条数据
        /// </summary>
        public int Add(Model.article_category model)
        {
            using (SqlConnection conn = new SqlConnection(DbHelperSQL.connectionString))
            {
                conn.Open();
                using (SqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        StringBuilder strSql = new StringBuilder();
                        strSql.Append("insert into " + databaseprefix + "article_category(");
                        strSql.Append("site_id,channel_id,title,call_index,parent_id,class_list,class_layer,sort_id,link_url,img_url,content,seo_title,seo_keywords,seo_description,is_nav,is_audit,is_limit_user,num,is_spc,add_time,add_user_id,last_update_time,last_update_user_id)");
                        strSql.Append(" values (");
                        strSql.Append("@site_id,@channel_id,@title,@call_index,@parent_id,@class_list,@class_layer,@sort_id,@link_url,@img_url,@content,@seo_title,@seo_keywords,@seo_description,@is_nav,@is_audit,@is_limit_user,@num,@is_spc,@add_time,@add_user_id,@last_update_time,@last_update_user_id)");
                        strSql.Append(";select @@IDENTITY");
                        SqlParameter[] parameters = {
                                new SqlParameter("@channel_id", SqlDbType.Int,4),
                                new SqlParameter("@title", SqlDbType.NVarChar,100),
                                new SqlParameter("@call_index", SqlDbType.NVarChar,50),
                                new SqlParameter("@parent_id", SqlDbType.Int,4),
                                new SqlParameter("@class_list", SqlDbType.NVarChar,500),
                                new SqlParameter("@class_layer", SqlDbType.Int,4),
                                new SqlParameter("@sort_id", SqlDbType.Int,4),
                                new SqlParameter("@link_url", SqlDbType.NVarChar,255),
                                new SqlParameter("@img_url", SqlDbType.NVarChar,255),
                                new SqlParameter("@content", SqlDbType.NVarChar, -1),
                                new SqlParameter("@seo_title", SqlDbType.NVarChar,255),
                                new SqlParameter("@seo_keywords", SqlDbType.NVarChar,255),
                                new SqlParameter("@seo_description", SqlDbType.NVarChar,255),
                                new SqlParameter("@site_id", SqlDbType.Int,4),
                                new SqlParameter("@is_nav", SqlDbType.Int,4),
                                new SqlParameter("@is_audit", SqlDbType.Int,4),
                                new SqlParameter("@is_limit_user", SqlDbType.Int,4),
                                new SqlParameter("@num", SqlDbType.Int,4),
                                new SqlParameter("@is_spc", SqlDbType.Int,4),
                                new SqlParameter("@add_time", SqlDbType.DateTime),
                                new SqlParameter("@add_user_id", SqlDbType.Int,4),
                                new SqlParameter("@last_update_time", SqlDbType.DateTime),
                                new SqlParameter("@last_update_user_id", SqlDbType.Int,4)};

                        parameters[0].Value = model.channel_id;
                        parameters[1].Value = model.title;
                        parameters[2].Value = model.call_index;
                        parameters[3].Value = model.parent_id;
                        parameters[4].Value = model.class_list;
                        parameters[5].Value = model.class_layer;
                        parameters[6].Value = model.sort_id;
                        parameters[7].Value = model.link_url;
                        parameters[8].Value = model.img_url;
                        parameters[9].Value = model.content;
                        parameters[10].Value = model.seo_title;
                        parameters[11].Value = model.seo_keywords;
                        parameters[12].Value = model.seo_description;
                        parameters[13].Value = model.site_id;
                        parameters[14].Value = model.is_nav;
                        parameters[15].Value = model.is_audit;
                        parameters[16].Value = model.is_limit_user;
                        parameters[17].Value = model.num;
                        parameters[18].Value = model.is_spc;
                        parameters[19].Value = model.add_time;
                        parameters[20].Value = model.add_user_id;
                        parameters[21].Value = model.last_update_time;
                        parameters[22].Value = model.last_update_user_id;

                        object obj = DbHelperSQL.GetSingle(conn, trans, strSql.ToString(), parameters); //带事务
                        model.id = Convert.ToInt32(obj);

                        if (model.parent_id > 0)
                        {
                            Model.article_category model2 = GetModel(conn, trans, model.parent_id); //带事务
                            model.class_list = model2.class_list + model.id + ",";
                            model.class_layer = model2.class_layer + 1;
                        }
                        else
                        {
                            model.class_list = "," + model.id + ",";
                            model.class_layer = 1;
                        }
                        //修改节点列表和深度
                        DbHelperSQL.ExecuteSql(conn, trans, "update " + databaseprefix + "article_category set class_list='" + model.class_list + "', class_layer=" + model.class_layer + " where id=" + model.id); //带事务
                        trans.Commit();
                    }
                    catch
                    {
                        trans.Rollback();
                        return 0;
                    }
                }
            }
            return model.id;
        }

        /// <summary>
        /// 修改一列数据
        /// </summary>
        public void UpdateField(int id, string strValue)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("update " + databaseprefix + "article_category set " + strValue);
            strSql.Append(" where id=" + id);
            DbHelperSQL.ExecuteSql(strSql.ToString());
        }

        /// <summary>
        /// 更新一条数据
        /// </summary>
        public bool Update(Model.article_category model)
        {
            using (SqlConnection conn = new SqlConnection(DbHelperSQL.connectionString))
            {
                conn.Open();
                using (SqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        //先判断选中的父节点是否被包含
                        if (IsContainNode(model.id, model.parent_id))
                        {
                            //查找旧数据
                            Model.article_category oldModel = GetModel(model.id);
                            //查找旧父节点数据
                            string class_list = "," + model.parent_id + ",";
                            int class_layer = 1;
                            if (oldModel.parent_id > 0)
                            {
                                Model.article_category oldParentModel = GetModel(conn, trans, oldModel.parent_id); //带事务
                                class_list = oldParentModel.class_list + model.parent_id + ",";
                                class_layer = oldParentModel.class_layer + 1;
                            }
                            //先提升选中的父节点
                            DbHelperSQL.ExecuteSql(conn, trans, "update " + databaseprefix + "article_category set parent_id=" + oldModel.parent_id + ",class_list='" + class_list + "', class_layer=" + class_layer + " where id=" + model.parent_id); //带事务
                            UpdateChilds(conn, trans, model.parent_id); //带事务
                        }
                        //更新子节点
                        if (model.parent_id > 0)
                        {
                            Model.article_category model2 = GetModel(conn, trans, model.parent_id); //带事务
                            model.class_list = model2.class_list + model.id + ",";
                            model.class_layer = model2.class_layer + 1;
                        }
                        else
                        {
                            model.class_list = "," + model.id + ",";
                            model.class_layer = 1;
                        }


                        StringBuilder strSql = new StringBuilder();
                        strSql.Append("update " + databaseprefix + "article_category set ");
                        strSql.Append("channel_id=@channel_id,");
                        strSql.Append("title=@title,");
                        strSql.Append("call_index=@call_index,");
                        strSql.Append("parent_id=@parent_id,");
                        strSql.Append("class_list=@class_list,");
                        strSql.Append("class_layer=@class_layer,");
                        strSql.Append("sort_id=@sort_id,");
                        strSql.Append("link_url=@link_url,");
                        strSql.Append("img_url=@img_url,");
                        strSql.Append("content=@content,");
                        strSql.Append("seo_title=@seo_title,");
                        strSql.Append("seo_keywords=@seo_keywords,");
                        strSql.Append("seo_description=@seo_description,");
                        strSql.Append("is_nav=@is_nav,");
                        strSql.Append("is_audit=@is_audit,");
                        strSql.Append("is_limit_user=@is_limit_user,");
                        strSql.Append("is_spc=@is_spc,");
                        strSql.Append("num=@num,");
                        strSql.Append("add_time=@add_time,");
                        strSql.Append("add_user_id=@add_user_id,");
                        strSql.Append("last_update_time=@last_update_time,");
                        strSql.Append("last_update_user_id=@last_update_user_id ");
                        strSql.Append(" where id=@id");
                        SqlParameter[] parameters = {
                                new SqlParameter("@channel_id", SqlDbType.Int,4),
                                new SqlParameter("@title", SqlDbType.NVarChar,100),
                                new SqlParameter("@call_index", SqlDbType.NVarChar,50),
                                new SqlParameter("@parent_id", SqlDbType.Int,4),
                                new SqlParameter("@class_list", SqlDbType.NVarChar,500),
                                new SqlParameter("@class_layer", SqlDbType.Int,4),
                                new SqlParameter("@sort_id", SqlDbType.Int,4),
                                new SqlParameter("@link_url", SqlDbType.NVarChar,255),
                                new SqlParameter("@img_url", SqlDbType.NVarChar,255),
                                new SqlParameter("@content", SqlDbType.NVarChar, -1),
                                new SqlParameter("@seo_title", SqlDbType.NVarChar,255),
                                new SqlParameter("@seo_keywords", SqlDbType.NVarChar,255),
                                new SqlParameter("@seo_description", SqlDbType.NVarChar,255),
                                new SqlParameter("@id", SqlDbType.Int,4),
                                new SqlParameter("@is_nav", SqlDbType.Int,4),
                                new SqlParameter("@is_audit", SqlDbType.Int,4),
                                new SqlParameter("@is_limit_user", SqlDbType.Int,4),
                                new SqlParameter("@num", SqlDbType.Int,4),
                                new SqlParameter("@is_spc", SqlDbType.Int,4),
                                new SqlParameter("@add_time", SqlDbType.DateTime),
                                new SqlParameter("@add_user_id", SqlDbType.Int,4),
                                new SqlParameter("@last_update_time", SqlDbType.DateTime),
                                new SqlParameter("@last_update_user_id", SqlDbType.Int,4)};

                        parameters[0].Value = model.channel_id;
                        parameters[1].Value = model.title;
                        parameters[2].Value = model.call_index;
                        parameters[3].Value = model.parent_id;
                        parameters[4].Value = model.class_list;
                        parameters[5].Value = model.class_layer;
                        parameters[6].Value = model.sort_id;
                        parameters[7].Value = model.link_url;
                        parameters[8].Value = model.img_url;
                        parameters[9].Value = model.content;
                        parameters[10].Value = model.seo_title;
                        parameters[11].Value = model.seo_keywords;
                        parameters[12].Value = model.seo_description;
                        parameters[13].Value = model.id;
                        parameters[14].Value = model.is_nav;
                        parameters[15].Value = model.is_audit;
                        parameters[16].Value = model.is_limit_user;
                        parameters[17].Value = model.num;
                        parameters[18].Value = model.is_spc;
                        parameters[19].Value = model.add_time;
                        parameters[20].Value = model.add_user_id;
                        parameters[21].Value = model.last_update_time;
                        parameters[22].Value = model.last_update_user_id;

                        DbHelperSQL.ExecuteSql(conn, trans, strSql.ToString(), parameters);

                        //更新子节点
                        UpdateChilds(conn, trans, model.id);
                        trans.Commit();
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        return false;
                    }
                }
            }
            return true;
        }

        /// <summary>
        /// 删除一条数据
        /// </summary>
        public bool Delete(int id)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append($"delete from {databaseprefix}article_category where class_list like '%,{id},%' ");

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
        /// 返回数据总数
        /// </summary>
        public int GetCount(string strWhere)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select count(*) as H ");
            strSql.Append(" from " + databaseprefix + "article_category");
            if (strWhere.Trim() != "")
            {
                strSql.Append(" where " + strWhere);
            }
            return Convert.ToInt32(DbHelperSQL.GetSingle(strSql.ToString()));
        }

        /// <summary>
        /// 得到一个对象实体
        /// </summary>
        public Model.article_category GetModel(int id)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select  top 1 is_spc,is_nav,is_audit,is_limit_user,num,id,site_id,channel_id,title,call_index,parent_id,class_list,class_layer,sort_id,link_url,img_url,content,seo_title,seo_keywords,seo_description,add_time,add_user_id,last_update_time,last_update_user_id");
            strSql.Append(" from " + databaseprefix + "article_category ");
            strSql.Append(" where id=@id");
            SqlParameter[] parameters = {
                    new SqlParameter("@id", SqlDbType.Int,4)};
            parameters[0].Value = id;

            Model.article_category model = new Model.article_category();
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
        public Model.article_category GetModel(int site_id, string category_index)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select  top 1 is_spc,is_nav,is_audit,is_limit_user,num,id,site_id,channel_id,title,call_index,parent_id,class_list,class_layer,sort_id,link_url,img_url,content,seo_title,seo_keywords,seo_description,add_time,add_user_id,last_update_time,last_update_user_id");
            strSql.Append(" from " + databaseprefix + "article_category ");
            strSql.Append(" where site_id=@site_id and call_index=@call_index");
            SqlParameter[] parameters = {
                    new SqlParameter("@call_index", SqlDbType.NVarChar,50),
                    new SqlParameter("@site_id", SqlDbType.Int,4)};
            parameters[0].Value = category_index;
            parameters[1].Value = site_id;

            Model.article_category model = new Model.article_category();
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
        public Model.article_category GetModel(int site_id, int id)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select  top 1 is_spc,is_nav,is_audit,is_limit_user,num,id,site_id,channel_id,title,call_index,parent_id,class_list,class_layer,sort_id,link_url,img_url,content,seo_title,seo_keywords,seo_description,add_time,add_user_id,last_update_time,last_update_user_id");
            strSql.Append(" from " + databaseprefix + "article_category ");
            strSql.Append(" where site_id=@site_id and id=@id");
            SqlParameter[] parameters = {
                    new SqlParameter("@id", SqlDbType.Int,4),
                    new SqlParameter("@site_id", SqlDbType.Int,4)};
            parameters[0].Value = id;
            parameters[1].Value = site_id;

            Model.article_category model = new Model.article_category();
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
        /// 得到一个对象实体(重载，带事务)
        /// </summary>
        public Model.article_category GetModel(SqlConnection conn, SqlTransaction trans, int id)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select top 1 is_spc,is_nav,is_audit,is_limit_user,num, id,site_id,channel_id,title,call_index,parent_id,class_list,class_layer,sort_id,link_url,img_url,content,seo_title,seo_keywords,seo_description,add_time,add_user_id,last_update_time,last_update_user_id");
            strSql.Append(" from " + databaseprefix + "article_category ");
            strSql.Append(" where id=@id");
            SqlParameter[] parameters = {
                    new SqlParameter("@id", SqlDbType.Int,4)};
            parameters[0].Value = id;

            Model.article_category model = new Model.article_category();
            DataSet ds = DbHelperSQL.Query(conn, trans, strSql.ToString(), parameters);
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
        /// 取得指定类别下的列表
        /// </summary>
        /// <param name="parent_id">父ID</param>
        /// <param name="channel_id">频道ID</param>
        /// <param name="Top">取前几条数据（可选）</param>
        /// <param name="strWhere">查询 条件（可选）</param>
        /// <param name="filedOrder">排序（可选）</param>
        /// <returns></returns>
        public DataTable GetChildList(int parent_id, int channel_id, int Top = 0, string strWhere = "", string filedOrder = " sort_id,id ")
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select ");
            if (Top > 0)
            {
                strSql.Append(" top " + Top.ToString());
            }
            strSql.Append("  is_spc,is_nav,is_audit,is_limit_user,num, id,site_id,channel_id,title,call_index,parent_id,class_list,class_layer,sort_id,link_url,img_url,content,seo_title,seo_keywords,seo_description,add_time,add_user_id,last_update_time,last_update_user_id");
            strSql.Append(" from " + databaseprefix + "article_category");
            strSql.Append(" where channel_id=" + channel_id + " and parent_id=" + parent_id);
            if (strWhere.Trim() != "")
            {
                strSql.Append(" and " + strWhere);
            }
            if (filedOrder.Trim() != "")
            {
                strSql.Append(" order by " + filedOrder);
            }
            DataSet ds = DbHelperSQL.Query(strSql.ToString());
            return ds.Tables[0];
        }

        /// <summary>
        /// 取得所有类别列表
        /// </summary>
        /// <param name="parent_id">父ID</param>
        /// <param name="channel_id">频道ID</param>
        /// <returns></returns>
        public DataTable GetList(int parent_id, int channel_id)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select is_spc,is_nav,is_audit,is_limit_user,num, id,site_id,channel_id,title,call_index,parent_id,class_list,class_layer,sort_id,link_url,img_url,content,seo_title,seo_keywords,seo_description,add_time,add_user_id,last_update_time,last_update_user_id");
            strSql.Append(" from " + databaseprefix + "article_category");
            strSql.Append(" where channel_id=" + channel_id + " order by sort_id asc,id");
            DataSet ds = DbHelperSQL.Query(strSql.ToString());
            DataTable oldData = ds.Tables[0] as DataTable;
            if (oldData == null)
            {
                return null;
            }
            //复制结构
            DataTable newData = oldData.Clone();
            //调用迭代组合成DAGATABLE
            GetChilds(oldData, newData, parent_id, channel_id);
            return newData;
        }

        /// <summary>
        /// 取得指定站点下所有类别列表
        /// </summary>
        /// <param name="parent_id">父ID</param>
        /// <param name="site_id">站点ID</param>
        /// <returns></returns>
        public DataTable GetAllList(int parent_id, int site_id)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select is_spc,is_nav,is_audit,is_limit_user,num, id,site_id,channel_id,title,call_index,parent_id,class_list,class_layer,sort_id,link_url,img_url,content,seo_title,seo_keywords,seo_description,add_time,add_user_id,last_update_time,last_update_user_id");
            strSql.Append(" from " + databaseprefix + "article_category");
            strSql.Append(" where site_id=" + site_id + " order by sort_id asc,id");
            DataSet ds = DbHelperSQL.Query(strSql.ToString());
            DataTable oldData = ds.Tables[0] as DataTable;
            if (oldData == null)
            {
                return null;
            }
            //复制结构
            DataTable newData = oldData.Clone();
            //调用迭代组合成DAGATABLE
            GetChilds(oldData, newData, parent_id, site_id);
            return newData;
        }
        /// <summary>
        /// 取得指定站点下所有类别列表
        /// </summary>
        /// <param name="parent_id">父ID</param>
        /// <param name="site_id">站点ID</param>
        /// <returns></returns>
        public DataTable GetAllList(int parent_id, int site_id, string strWhere)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append(" select b.name channel_name, b.title channel_title,a.* ");
            strSql.Append(" from xy_article_category a inner join xy_channel b on a.channel_id=b.id ");
            strSql.Append(" where a.site_id=" + site_id);
            if (strWhere.Trim() != "")
            {
                strSql.Append(" and " + strWhere);
            }
            strSql.Append("  order by a.sort_id asc,a.id ");
            DataSet ds = DbHelperSQL.Query(strSql.ToString());
            DataTable oldData = ds.Tables[0] as DataTable;
            if (oldData == null)
            {
                return null;
            }
            //复制结构
            DataTable newData = oldData.Clone();
            //调用迭代组合成DAGATABLE
            GetChildsWithChannel(oldData, newData, parent_id, site_id);
            return newData;
        }
        #endregion

        #region 扩展方法================================
        /// <summary>
        /// 获得父节点ID
        /// </summary>
        /// <param name="id">当前栏目ID</param>
        /// <returns></returns>
        public int GetParentId(int id)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select top 1 parent_id from " + databaseprefix + "article_category");
            strSql.Append(" where id=@id ");
            SqlParameter[] parameters = {
                    new SqlParameter("@id", SqlDbType.Int,4)};
            parameters[0].Value = id;

            return Convert.ToInt32(DbHelperSQL.GetSingle(strSql.ToString(), parameters));
        }
        /// <summary>
        /// 获得父节点ID
        /// </summary>
        /// <param name="site_id">站点ID</param>
        /// <param name="category_index">当前栏目的调用名</param>
        /// <returns></returns>
        public int GetParentId(int site_id, string category_index)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select top 1 parent_id from " + databaseprefix + "article_category");
            strSql.Append(" where site_id=@site_id and call_index=@call_index");
            SqlParameter[] parameters = {
                    new SqlParameter("@call_index", SqlDbType.NVarChar,50),
                    new SqlParameter("@site_id", SqlDbType.Int,4)};
            parameters[0].Value = category_index;
            parameters[1].Value = site_id;

            return Convert.ToInt32(DbHelperSQL.GetSingle(strSql.ToString(), parameters));
        }

        /// <summary>
        /// 获得父节点ID（通过父栏目调用名）
        /// </summary>
        /// <param name="site_id">站点ID</param>
        /// <param name="parent_category_index">父栏目的调用名</param>
        /// <returns></returns>
        public int GetParentIdByParentIndex(int site_id, string parent_category_index)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select top 1 ID from " + databaseprefix + "article_category");
            strSql.Append(" where site_id=@site_id and call_index=@call_index");
            SqlParameter[] parameters = {
                    new SqlParameter("@call_index", SqlDbType.NVarChar,50),
                    new SqlParameter("@site_id", SqlDbType.Int,4)};
            parameters[0].Value = parent_category_index;
            parameters[1].Value = site_id;

            return Convert.ToInt32(DbHelperSQL.GetSingle(strSql.ToString(), parameters));
        }

        /// <summary>
        /// 设置/取消导航
        /// </summary>
        public bool SetNav(int id)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append(@"declare @isnav INT
                        select @isnav= is_nav from xy_article_category where id=@id
                        if @isnav=1
	                        update xy_article_category set is_nav = 0 where id=@id
                        else
	                        update xy_article_category set is_nav = 1 where id=@id");

            SqlParameter[] parameters = {
                    new SqlParameter("@id", SqlDbType.Int,4)};
            parameters[0].Value = id;

            int returnResult = DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);
            if (returnResult > 0)
                return true;
            else
                return false;

        }
        /// <summary>
        /// 启用/关闭审核
        /// </summary>
        public bool SetAudit(int id)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append(@"declare @is_audit int
                        select @is_audit= is_audit from xy_article_category where id=@id
                        if @is_audit=1
	                        update xy_article_category set is_audit = 0 where id=@id
                        else
	                        update xy_article_category set is_audit = 1 where id=@id");

            SqlParameter[] parameters = {
                    new SqlParameter("@id", SqlDbType.Int,4)};
            parameters[0].Value = id;

            int returnResult = DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);
            if (returnResult > 0)
                return true;
            else
                return false;

        }

        /// <summary>
        /// 启用/关闭用户限制
        /// </summary>
        public bool SetLimit(int id)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append(@"declare @is_limit_user int
                        select @is_limit_user= is_limit_user from xy_article_category where id=@id
                        if @is_limit_user=1
	                        update xy_article_category set is_limit_user = 0 where id=@id
                        else
	                        update xy_article_category set is_limit_user = 1 where id=@id");

            SqlParameter[] parameters = {
                    new SqlParameter("@id", SqlDbType.Int,4)};
            parameters[0].Value = id;

            int returnResult = DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);
            if (returnResult > 0)
                return true;
            else
                return false;

        }
        /// <summary>
        /// 启用/关闭单页内容
        /// </summary>
        public bool SetSPC(int id)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append(@"declare @is_spc int
                        select @is_spc= is_spc from xy_article_category where id=@id
                        if @is_spc=1
	                        update xy_article_category set is_spc = 0 where id=@id
                        else
	                        update xy_article_category set is_spc = 1 where id=@id");

            SqlParameter[] parameters = {
                    new SqlParameter("@id", SqlDbType.Int,4)};
            parameters[0].Value = id;

            int returnResult = DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);
            if (returnResult > 0)
                return true;
            else
                return false;

        }

        /// <summary>
        /// 导入测试数据
        /// </summary>
        public bool ImportTestData(int site_id, int channel_id, int category_id, Dictionary<string, string> fields)
        {
            try
            {
                string strSql = string.Format(@"select top 12 id,{0} site_id,{1} channel_id,{2} category_id,*  from xy_article_test order by newid() ", site_id, channel_id, category_id);

                DataTable dt = DbHelperSQL.Query(strSql).Tables[0];

                foreach (DataRow dr in dt.Rows)
                {
                    DAL.article dal_article = new article(databaseprefix);
                    Model.article model_article = dal_article.DataRowToModel(dr);
                    model_article.fields = fields;
                    model_article.publish_type = 2;
                    model_article.add_time = DateTime.Now;
                    model_article.update_time = null;
                    object obj = dal_article.Add(model_article);
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        /// <summary>
        /// 获得数据列表
        /// </summary>
        public DataSet GetList(int site_id, string strWhere)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select is_spc,is_nav,is_audit,is_limit_user,num, id,site_id,channel_id,title,call_index,parent_id,class_list,class_layer,sort_id,link_url,img_url,content,seo_title,seo_keywords,seo_description,add_time,add_user_id,last_update_time,last_update_user_id  from xy_article_category");
            strSql.AppendFormat(" where site_id={0} ", site_id);
            if (strWhere.Trim() != "")
            {
                strSql.Append(" and " + strWhere);
            }
            strSql.Append(" order by sort_id asc,id ");

            return DbHelperSQL.Query(strSql.ToString());
        }


        /// <summary>
        /// 获得数据列表
        /// </summary>
        public DataSet GetList(string strWhere)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select is_spc,is_nav,is_audit,is_limit_user,num, id,site_id,channel_id,title,call_index,parent_id,class_list,class_layer,sort_id,link_url,img_url,content,seo_title,seo_keywords,seo_description,add_time,add_user_id,last_update_time,last_update_user_id  from xy_article_category");

            if (strWhere.Trim() != "")
            {
                strSql.Append(" where " + strWhere);
            }
            strSql.Append(" order by sort_id asc,id ");

            return DbHelperSQL.Query(strSql.ToString());
        }


        /// <summary>
        /// 获得前几行数据
        /// </summary>
        public DataSet GetList(int site_id, int Top, string strWhere, string filedOrder)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select ");
            if (Top > 0)
            {
                strSql.Append(" top " + Top.ToString());
            }
            strSql.Append(" is_spc,is_nav,is_audit,is_limit_user,num, id,site_id,channel_id,title,call_index,parent_id,class_list,class_layer,sort_id,link_url,img_url,content,seo_title,seo_keywords,seo_description,add_time,add_user_id,last_update_time,last_update_user_id  from xy_article_category");
            strSql.AppendFormat(" where site_id={0} ", site_id);
            if (strWhere.Trim() != "")
            {
                strSql.Append(" and " + strWhere);
            }
            if (filedOrder.Trim() != "")
            {
                strSql.Append(" order by " + filedOrder);
            }
            return DbHelperSQL.Query(strSql.ToString());
        }
        /// <summary>
        /// 获得数据列表
        /// </summary>
        public DataSet GetList(int site_id, int Top, string channle_name, string strWhere, string filedOrder)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select ");
            if (Top > 0)
            {
                strSql.Append(" top " + Top.ToString());
            }
            strSql.Append(" b.name,is_spc,is_nav,is_audit,is_limit_user,num, a.id,a.site_id,channel_id,a.title,call_index,parent_id,class_list,class_layer,a.sort_id,link_url,img_url,content,seo_title,seo_keywords,seo_description,add_time,add_user_id,last_update_time,last_update_user_id ");
            strSql.AppendFormat(" from xy_article_category a inner join xy_channel b on a.channel_id=b.id and b.name='{0}' ", channle_name);
            strSql.AppendFormat(" where a.site_id={0} ", site_id);
            if (strWhere.Trim() != "")
            {
                strSql.Append(" and " + strWhere);
            }
            if (filedOrder.Trim() != "")
            {
                strSql.Append(" order by " + filedOrder);
            }

            return DbHelperSQL.Query(strSql.ToString());
        }

        /// <summary>
        /// 取得所有类别列表
        /// </summary>
        /// <param name="parent_id">父ID</param>
        /// <param name="channel_id">频道ID</param>
        /// <returns></returns>
        public DataTable GetList(int parent_id, int channel_id, string strWhere)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select ");
            strSql.Append("  is_spc,is_nav,is_audit,is_limit_user,num, id,site_id,channel_id,title,call_index,parent_id,class_list,class_layer,sort_id,link_url,img_url,content,seo_title,seo_keywords,seo_description,add_time,add_user_id,last_update_time,last_update_user_id");
            strSql.Append(" from " + databaseprefix + "article_category");
            strSql.Append(" where channel_id=" + channel_id);
            if (strWhere.Trim() != "")
            {
                strSql.Append(" and " + strWhere);
            }
            strSql.Append(" order by sort_id asc,id ");
            DataSet ds = DbHelperSQL.Query(strSql.ToString());
            DataTable oldData = ds.Tables[0] as DataTable;
            if (oldData == null)
            {
                return null;
            }
            //复制结构
            DataTable newData = oldData.Clone();
            //调用迭代组合成DAGATABLE
            GetChilds(oldData, newData, parent_id, channel_id);
            return newData;
        }
        #endregion

        #region 私有方法================================
        /// <summary>
        /// 将对象转换为实体
        /// </summary>
        public Model.article_category DataRowToModel(DataRow row)
        {
            Model.article_category model = new Model.article_category();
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
                if (row["title"] != null)
                {
                    model.title = row["title"].ToString();
                }
                if (row["call_index"] != null)
                {
                    model.call_index = row["call_index"].ToString();
                }
                if (row["parent_id"] != null && row["parent_id"].ToString() != "")
                {
                    model.parent_id = int.Parse(row["parent_id"].ToString());
                }
                if (row["class_list"] != null)
                {
                    model.class_list = row["class_list"].ToString();
                }
                if (row["class_layer"] != null && row["class_layer"].ToString() != "")
                {
                    model.class_layer = int.Parse(row["class_layer"].ToString());
                }
                if (row["sort_id"] != null && row["sort_id"].ToString() != "")
                {
                    model.sort_id = int.Parse(row["sort_id"].ToString());
                }
                if (row["link_url"] != null)
                {
                    model.link_url = row["link_url"].ToString();
                }
                if (row["img_url"] != null)
                {
                    model.img_url = row["img_url"].ToString();
                }
                if (row["content"] != null)
                {
                    model.content = row["content"].ToString();
                }
                if (row["seo_title"] != null)
                {
                    model.seo_title = row["seo_title"].ToString();
                }
                if (row["seo_keywords"] != null)
                {
                    model.seo_keywords = row["seo_keywords"].ToString();
                }
                if (row["seo_description"] != null)
                {
                    model.seo_description = row["seo_description"].ToString();
                }
                if (row["is_nav"] != null && row["is_nav"].ToString() != "")
                {
                    model.is_nav = int.Parse(row["is_nav"].ToString());
                }
                if (row["is_audit"] != null && row["is_audit"].ToString() != "")
                {
                    model.is_audit = int.Parse(row["is_audit"].ToString());
                }
                if (row["is_limit_user"] != null && row["is_limit_user"].ToString() != "")
                {
                    model.is_limit_user = int.Parse(row["is_limit_user"].ToString());
                }
                if (row["num"] != null && row["num"].ToString() != "")
                {
                    model.num = int.Parse(row["num"].ToString());
                }
                if (row["is_spc"] != null && row["is_spc"].ToString() != "")
                {
                    model.is_spc = int.Parse(row["is_spc"].ToString());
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
        /// 从内存中取得所有下级类别列表（自身迭代）
        /// </summary>
        private void GetChilds(DataTable oldData, DataTable newData, int parent_id, int channel_id)
        {
            DataRow[] dr = oldData.Select("parent_id=" + parent_id);
            for (int i = 0; i < dr.Length; i++)
            {
                //添加一行数据
                DataRow row = newData.NewRow();
                row["id"] = int.Parse(dr[i]["id"].ToString());
                row["site_id"] = int.Parse(dr[i]["site_id"].ToString());
                row["channel_id"] = int.Parse(dr[i]["channel_id"].ToString());
                row["title"] = dr[i]["title"].ToString();
                row["call_index"] = dr[i]["call_index"].ToString();
                row["parent_id"] = int.Parse(dr[i]["parent_id"].ToString());
                row["class_list"] = dr[i]["class_list"].ToString();
                row["class_layer"] = int.Parse(dr[i]["class_layer"].ToString());
                row["sort_id"] = int.Parse(dr[i]["sort_id"].ToString());
                row["link_url"] = dr[i]["link_url"].ToString();
                row["img_url"] = dr[i]["img_url"].ToString();
                row["content"] = dr[i]["content"].ToString();
                row["seo_title"] = dr[i]["seo_title"].ToString();
                row["seo_keywords"] = dr[i]["seo_keywords"].ToString();
                row["seo_description"] = dr[i]["seo_description"].ToString();
                row["is_nav"] = int.Parse(dr[i]["is_nav"].ToString());
                row["is_audit"] = int.Parse(dr[i]["is_audit"].ToString());
                row["is_limit_user"] = int.Parse(dr[i]["is_limit_user"].ToString());
                row["num"] = int.Parse(dr[i]["num"].ToString());
                row["is_spc"] = int.Parse(dr[i]["is_spc"].ToString());

                row["add_time"] = DateTime.Parse(dr[i]["add_time"].ToString());
                row["add_user_id"] = int.Parse(dr[i]["add_user_id"].ToString());
                row["last_update_time"] = DateTime.Parse(dr[i]["last_update_time"].ToString());
                row["last_update_user_id"] = int.Parse(dr[i]["last_update_user_id"].ToString());


                newData.Rows.Add(row);
                //调用自身迭代
                this.GetChilds(oldData, newData, int.Parse(dr[i]["id"].ToString()), channel_id);
            }
        }

        /// <summary>
        /// 从内存中取得所有下级类别列表（自身迭代）
        /// </summary>
        private void GetChildsWithChannel(DataTable oldData, DataTable newData, int parent_id, int channel_id)
        {
            DataRow[] dr = oldData.Select("parent_id=" + parent_id);
            for (int i = 0; i < dr.Length; i++)
            {
                //添加一行数据
                DataRow row = newData.NewRow();
                row["id"] = int.Parse(dr[i]["id"].ToString());
                row["site_id"] = int.Parse(dr[i]["site_id"].ToString());
                row["channel_id"] = int.Parse(dr[i]["channel_id"].ToString());
                row["title"] = dr[i]["title"].ToString();
                row["call_index"] = dr[i]["call_index"].ToString();
                row["parent_id"] = int.Parse(dr[i]["parent_id"].ToString());
                row["class_list"] = dr[i]["class_list"].ToString();
                row["class_layer"] = int.Parse(dr[i]["class_layer"].ToString());
                row["sort_id"] = int.Parse(dr[i]["sort_id"].ToString());
                row["link_url"] = dr[i]["link_url"].ToString();
                row["img_url"] = dr[i]["img_url"].ToString();
                row["content"] = dr[i]["content"].ToString();
                row["seo_title"] = dr[i]["seo_title"].ToString();
                row["seo_keywords"] = dr[i]["seo_keywords"].ToString();
                row["seo_description"] = dr[i]["seo_description"].ToString();
                row["is_nav"] = int.Parse(dr[i]["is_nav"].ToString());
                row["is_audit"] = int.Parse(dr[i]["is_audit"].ToString());
                row["is_limit_user"] = int.Parse(dr[i]["is_limit_user"].ToString());
                row["num"] = int.Parse(dr[i]["num"].ToString());
                row["is_spc"] = int.Parse(dr[i]["is_spc"].ToString());
                row["add_time"] = DateTime.Parse(dr[i]["add_time"].ToString());
                row["add_user_id"] = int.Parse(dr[i]["add_user_id"].ToString());
                row["last_update_time"] = DateTime.Parse(dr[i]["last_update_time"].ToString());
                row["last_update_user_id"] = int.Parse(dr[i]["last_update_user_id"].ToString());

                row["channel_name"] = dr[i]["channel_name"].ToString();
                row["channel_title"] = dr[i]["channel_title"].ToString();

                newData.Rows.Add(row);
                //调用自身迭代
                this.GetChildsWithChannel(oldData, newData, int.Parse(dr[i]["id"].ToString()), channel_id);
            }
        }

        /// <summary>
        /// 修改子节点的ID列表及深度（自身迭代）
        /// </summary>
        /// <param name="parent_id"></param>
        private void UpdateChilds(SqlConnection conn, SqlTransaction trans, int parent_id)
        {
            //查找父节点信息
            Model.article_category model = GetModel(conn, trans, parent_id);
            if (model != null)
            {
                //查找子节点
                string strSql = "select id from " + databaseprefix + "article_category where parent_id=" + parent_id;
                DataSet ds = DbHelperSQL.Query(conn, trans, strSql); //带事务
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    //修改子节点的ID列表及深度
                    int id = int.Parse(dr["id"].ToString());
                    string class_list = model.class_list + id + ",";
                    int class_layer = model.class_layer + 1;
                    DbHelperSQL.ExecuteSql(conn, trans, "update " + databaseprefix + "article_category set class_list='" + class_list + "', class_layer=" + class_layer + " where id=" + id); //带事务

                    //调用自身迭代
                    this.UpdateChilds(conn, trans, id); //带事务
                }
            }
        }

        /// <summary>
        /// 验证节点是否被包含
        /// </summary>
        /// <param name="id">待查询的节点</param>
        /// <param name="parent_id">父节点</param>
        /// <returns></returns>
        public bool IsContainNode(int id, int parent_id)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select count(1) from " + databaseprefix + "article_category ");
            strSql.Append(" where class_list like '%," + id + ",%' and id=" + parent_id);
            return DbHelperSQL.Exists(strSql.ToString());
        }
        /// <summary>
        /// 验证节点是否有子节点
        /// </summary>
        /// <param name="id">待查询的节点</param>
        /// <returns></returns>
        public bool IsHasNode(int id)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select count(1) from " + databaseprefix + "article_category ");
            strSql.Append(" where class_list like '%,'+convert(nvarchar(10),@id)+',%' and id<>@id");
            SqlParameter[] parameters = {
                    new SqlParameter("@id", SqlDbType.Int,4)};
            parameters[0].Value = id;
            return DbHelperSQL.Exists(strSql.ToString(), parameters);
        }

        /// <summary>
        /// 是否存在直接子栏目
        /// </summary>
        public bool IsHasNode(int id, string strWhere)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select count(1) from " + databaseprefix + "article_category");
            strSql.Append(" where parent_id=@id ");
            if (!string.IsNullOrEmpty(strWhere))
            {
                strSql.Append(" and " + strWhere);
            }
            SqlParameter[] parameters = {
                    new SqlParameter("@id", SqlDbType.Int,4)};
            parameters[0].Value = id;
            return DbHelperSQL.Exists(strSql.ToString(), parameters);
        }


        /// <summary>
        /// 创建站点时，创建默认栏目
        /// </summary>
        public int add_default_category(Model.article_category model)
        {
            SqlParameter[] parameters = {
                    new SqlParameter("@site_id", SqlDbType.Int,4),
                    new SqlParameter("@title", SqlDbType.NVarChar,100),
                    new SqlParameter("@call_index", SqlDbType.NVarChar,50),
                    new SqlParameter("@parent_id", SqlDbType.Int,4),
                    new SqlParameter("@class_layer", SqlDbType.Int,4),
                    new SqlParameter("@is_nav", SqlDbType.Int,4),
                    new SqlParameter("@add_user_id", SqlDbType.Int,4)
                                        };
            parameters[0].Value = model.site_id;
            parameters[1].Value = model.title;
            parameters[2].Value = model.call_index;
            parameters[3].Value = model.parent_id;
            parameters[4].Value = model.class_layer;
            parameters[5].Value = model.is_nav;
            parameters[6].Value = model.add_user_id;

            int rowsAffected;
            return DbHelperSQL.RunProcedure("up_xy_add_default_category", parameters, out rowsAffected);
        }
        #endregion
    }
}