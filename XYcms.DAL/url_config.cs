using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Data.SqlClient;
using XYcms.DBUtility;
using XYcms.Common;
using System.Collections;
using System.Xml;

namespace XYcms.DAL
{
    /// <summary>
    /// 数据访问类:URL配置
    /// </summary>
    public partial class url_config
    {
        private string databaseprefix; //数据库表名前缀
        public url_config(string _databaseprefix)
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
            strSql.AppendFormat("select count(1) from {0}url_config", databaseprefix);
            strSql.Append(" where id=@id");
            SqlParameter[] parameters = {
					new SqlParameter("@id", SqlDbType.Int,4)
			};
            parameters[0].Value = id;

            return DbHelperSQL.Exists(strSql.ToString(), parameters);
        }
        /// <summary>
        /// 是否存在该记录
        /// <param name="site_id">站点ID</param>
        /// <param name="name">调用名</param>
        /// <returns></returns>
        /// </summary>
        public bool Exists(int site_id, string name)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.AppendFormat("select count(1) from {0}url_config", databaseprefix);
            strSql.Append(" where site_id=@site_id and name=@name ");
            SqlParameter[] parameters = {
					new SqlParameter("@site_id", SqlDbType.Int,4),
					new SqlParameter("@name", SqlDbType.NVarChar,200)
			};
            parameters[0].Value = site_id;
            parameters[1].Value = name;

            return DbHelperSQL.Exists(strSql.ToString(), parameters);
        }


        /// <summary>
        /// 增加一条数据
        /// </summary>
        public int Add(XYcms.Model.url_config model)
        {
            //插入配置表数据==========================
            StringBuilder strSql = new StringBuilder();
            strSql.AppendFormat("insert into {0}url_config", databaseprefix);
            strSql.Append("(site_id,channel_id,name,type,page,inherit,templet,pagesize)");
            strSql.Append(" values (");
            strSql.Append("@site_id,@channel_id,@name,@type,@page,@inherit,@templet,@pagesize)");
            strSql.Append(";select @@IDENTITY");
            SqlParameter[] parameters = {
					new SqlParameter("@site_id", SqlDbType.Int,4),
					new SqlParameter("@channel_id", SqlDbType.Int,4),
					new SqlParameter("@name", SqlDbType.NVarChar,200),
					new SqlParameter("@type", SqlDbType.NVarChar,100),
					new SqlParameter("@page", SqlDbType.NVarChar,100),
					new SqlParameter("@inherit", SqlDbType.NVarChar,100),
					new SqlParameter("@templet", SqlDbType.NVarChar,500),
					new SqlParameter("@pagesize", SqlDbType.Int,4)};
            parameters[0].Value = model.site_id;
            parameters[1].Value = model.channel_id;
            parameters[2].Value = model.name;
            parameters[3].Value = model.type;
            parameters[4].Value = model.page;
            parameters[5].Value = model.inherit;
            parameters[6].Value = model.templet;
            parameters[7].Value = model.pagesize;

            object obj = DbHelperSQL.GetSingle(strSql.ToString(), parameters);
            if (obj == null)
            {
                return 0;
            }
            else
            {
                int _id = Convert.ToInt32(obj);

                //循环插入配置参数表
                foreach (Model.url_param model_param in model.url_param)
                {
                    model_param.site_id = model.site_id;
                    model_param.channel_id = model.channel_id;
                    model_param.config_id = _id;
                    DAL.url_param dal_param = new url_param(databaseprefix);
                    dal_param.Add(model_param);
                }

                return _id;
            }

        }
        /// <summary>
        /// 更新一条数据
        /// </summary>
        public bool Update(XYcms.Model.url_config model)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.AppendFormat("update {0}url_config set ", databaseprefix);
            strSql.Append("site_id=@site_id,");
            strSql.Append("channel_id=@channel_id,");
            strSql.Append("name=@name,");
            strSql.Append("type=@type,");
            strSql.Append("page=@page,");
            strSql.Append("inherit=@inherit,");
            strSql.Append("templet=@templet,");
            strSql.Append("pagesize=@pagesize");
            strSql.Append(" where id=@id");
            SqlParameter[] parameters = {
					new SqlParameter("@site_id", SqlDbType.Int,4),
					new SqlParameter("@channel_id", SqlDbType.Int,4),
					new SqlParameter("@name", SqlDbType.NVarChar,200),
					new SqlParameter("@type", SqlDbType.NVarChar,100),
					new SqlParameter("@page", SqlDbType.NVarChar,100),
					new SqlParameter("@inherit", SqlDbType.NVarChar,100),
					new SqlParameter("@templet", SqlDbType.NVarChar,500),
					new SqlParameter("@pagesize", SqlDbType.Int,4),
					new SqlParameter("@id", SqlDbType.Int,4)};
            parameters[0].Value = model.site_id;
            parameters[1].Value = model.channel_id;
            parameters[2].Value = model.name;
            parameters[3].Value = model.type;
            parameters[4].Value = model.page;
            parameters[5].Value = model.inherit;
            parameters[6].Value = model.templet;
            parameters[7].Value = model.pagesize;
            parameters[8].Value = model.id;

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
            using (SqlConnection conn = new SqlConnection(DbHelperSQL.connectionString))
            {
                conn.Open();
                using (SqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        #region 删除配置表数据==========================
                        StringBuilder strSql = new StringBuilder();
                        strSql.AppendFormat("delete from {0}url_config", databaseprefix);
                        strSql.Append(" where id=@id");
                        SqlParameter[] parameters = {
					            new SqlParameter("@id", SqlDbType.Int,4)
			            };
                        parameters[0].Value = id;
                        DbHelperSQL.ExecuteSql(conn, trans, strSql.ToString(), parameters);
                        #endregion

                        #region 删除参数表数据==========================
                        StringBuilder strSql2 = new StringBuilder();
                        strSql2.AppendFormat("delete from {0}url_param", databaseprefix);
                        strSql2.Append(" where config_id=@id");
                        SqlParameter[] parameters2 = {
					            new SqlParameter("@id", SqlDbType.Int,4)
			            };
                        parameters2[0].Value = id;

                        DbHelperSQL.ExecuteSql(conn, trans, strSql2.ToString(), parameters2);
                        #endregion

                        trans.Commit();
                    }
                    catch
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
        public bool Delete(int site_id, int channel_id)
        {
            using (SqlConnection conn = new SqlConnection(DbHelperSQL.connectionString))
            {
                conn.Open();
                using (SqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        #region 删除配置表数据==========================
                        StringBuilder strSql = new StringBuilder();
                        strSql.AppendFormat("delete from {0}url_config", databaseprefix);
                        strSql.Append(" where site_id=@site_id and channel_id=@channel_id");
                        SqlParameter[] parameters = {
					            new SqlParameter("@site_id", SqlDbType.Int,4),
					            new SqlParameter("@channel_id", SqlDbType.Int,4)
			            };
                        parameters[0].Value = site_id;
                        parameters[1].Value = channel_id;
                        DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);
                        #endregion

                        #region 删除参数表数据==========================
                        StringBuilder strSql2 = new StringBuilder();
                        strSql2.AppendFormat("delete from {0}url_param", databaseprefix);
                        strSql2.Append(" where  site_id=@site_id and channel_id=@channel_id ");
                        SqlParameter[] parameters2 = {
					            new SqlParameter("@site_id", SqlDbType.Int,4),
					            new SqlParameter("@channel_id", SqlDbType.Int,4)
			            };
                        parameters2[0].Value = site_id;
                        parameters2[1].Value = channel_id;

                        DbHelperSQL.ExecuteSql(strSql2.ToString(), parameters2);
                        #endregion

                        trans.Commit();
                    }
                    catch
                    {
                        trans.Rollback();
                        return false;
                    }
                }
            }
            return true;
        }
        /// <summary>
        /// 批量删除数据
        /// </summary>
        public bool DeleteList(string idlist)
        {
            //StringBuilder strSql = new StringBuilder();
            //strSql.AppendFormat("delete from {0}url_config", databaseprefix);
            //strSql.AppendFormat(" where id in ({0})  ", idlist);
            //int rows = DbHelperSQL.ExecuteSql(strSql.ToString());
            //if (rows > 0)
            //{
            //    return true;
            //}
            //else
            //{
            //    return false;
            //}

            using (SqlConnection conn = new SqlConnection(DbHelperSQL.connectionString))
            {
                conn.Open();
                using (SqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        #region 删除配置表数据==========================
                        StringBuilder strSql = new StringBuilder();
                        strSql.AppendFormat("delete from {0}url_config", databaseprefix);
                        strSql.AppendFormat(" where id in ({0})  ", idlist);
                        DbHelperSQL.ExecuteSql(conn, trans, strSql.ToString());
                        #endregion

                        #region 删除参数表数据==========================
                        StringBuilder strSql2 = new StringBuilder();
                        strSql2.AppendFormat("delete from {0}url_param", databaseprefix);
                        strSql2.AppendFormat(" where config_id in ({0})  ", idlist);
                        DbHelperSQL.ExecuteSql(conn, trans, strSql2.ToString());
                        #endregion

                        trans.Commit();
                    }
                    catch
                    {
                        trans.Rollback();
                        return false;
                    }
                }
            }
            return true;
        }


        /// <summary>
        /// 得到一个对象实体
        /// </summary>
        public XYcms.Model.url_config GetModel(int id)
        {

            StringBuilder strSql = new StringBuilder();
            strSql.AppendFormat("select  top 1  a.*,b.name channel  from {0}url_config a left join {0}channel b on a.channel_id=b.id", databaseprefix);
            strSql.Append(" where a.id=@id");
            SqlParameter[] parameters = {
					new SqlParameter("@id", SqlDbType.Int,4)
			};
            parameters[0].Value = id;

            XYcms.Model.url_config model = new XYcms.Model.url_config();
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
        /// 得到一个对象实体(根据站点名+调用名)
        /// </summary>
        public Model.url_config GetModel(int site_id, string name)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.AppendFormat("select  top 1  a.*,b.name channel  from {0}url_config a left join {0}channel b on a.channel_id=b.id", databaseprefix);
            strSql.Append(" where a.site_id=@site_id and a.name=@name");
            SqlParameter[] parameters = {
					new SqlParameter("@site_id", SqlDbType.Int,4),
					new SqlParameter("@name", SqlDbType.NVarChar,200)
			};
            parameters[0].Value = site_id;
            parameters[1].Value = name.ToLower();

            Model.url_config model = new Model.url_config();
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
        public XYcms.Model.url_config DataRowToModel(DataRow row)
        {
            XYcms.Model.url_config model = new XYcms.Model.url_config();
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
                if (row["name"] != null)
                {
                    model.name = row["name"].ToString();
                }
                if (row["type"] != null)
                {
                    model.type = row["type"].ToString();
                }
                if (row["page"] != null)
                {
                    model.page = row["page"].ToString();
                }
                if (row["inherit"] != null)
                {
                    model.inherit = row["inherit"].ToString();
                }
                if (row["templet"] != null)
                {
                    model.templet = row["templet"].ToString();
                }
                if (row["pagesize"] != null && row["pagesize"].ToString() != "")
                {
                    model.pagesize = int.Parse(row["pagesize"].ToString());
                }
                if (row["channel"] != null)
                {
                    model.channel = row["channel"].ToString();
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
            strSql.Append("select a.id, a.site_id, a.channel_id, a.name, a.type, a.page, a.inherit, a.templet, isnull(a.pagesize,'0') pagesize,b.name channel ");
            strSql.AppendFormat(" FROM {0}url_config a left join {0}channel b on a.channel_id=b.id", databaseprefix);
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
            strSql.Append(" id,site_id,channel_id,name,type,page,inherit,templet,pagesize ");
            strSql.AppendFormat(" FROM {0}url_config", databaseprefix);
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
            strSql.AppendFormat("select count(1) FROM {0}url_config", databaseprefix);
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
            strSql.AppendFormat(")AS Row, T.*  from {0}url_config T ", databaseprefix);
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
            strSql.AppendFormat("select * FROM {0}url_config", databaseprefix);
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
            parameters[0].Value = "xy_url_config";
            parameters[1].Value = "id";
            parameters[2].Value = PageSize;
            parameters[3].Value = PageIndex;
            parameters[4].Value = 0;
            parameters[5].Value = 0;
            parameters[6].Value = strWhere;	
            return DbHelperSQL.RunProcedure("UP_GetRecordByPage",parameters,"ds");
        }*/




        /// <summary>
        /// 删除节点
        /// </summary>
        public bool Remove(int site_id, string attrName, string attrValue)
        {
            string filePath = Utils.GetXmlMapPath(XYKeys.FILE_URL_XML_CONFING);
            XmlDocument doc = new XmlDocument();
            doc.Load(filePath);
            XmlNode xn = doc.SelectSingleNode("urls");
            XmlNodeList xnList = xn.ChildNodes;
            if (xnList.Count > 0)
            {
                for (int i = xnList.Count - 1; i >= 0; i--)
                {
                    XmlElement xe = (XmlElement)xnList.Item(i);
                    if (xe.Attributes[attrName] != null && xe.Attributes[attrName].Value.ToLower() == attrValue.ToLower())
                    {
                        xn.RemoveChild(xe);
                    }
                }
                doc.Save(filePath);
                return true;
            }
            return false;
        }

        /// <summary>
        /// 批量删除节点
        /// </summary>
        public bool Remove(int site_id, XmlNodeList xnList)
        {
            try
            {
                foreach (XmlElement xe in xnList)
                {
                    if (xe.NodeType != XmlNodeType.Comment && xe.Name.ToLower() == "rewrite")
                    {
                        string _name = xe.Attributes["name"].Value.ToLower();
                        StringBuilder strSql = new StringBuilder();
                        strSql.AppendFormat(@" declare @config_id INT
                                            select @config_id=id from {0}url_config where site_id=0 and channel_id=0 and type='plugin' and name=@name 
                                            delete from {0}url_config where id=@config_id
                                            delete from {0}url_param where config_id=@config_id ", databaseprefix);

                        SqlParameter[] parameters = {
					            new SqlParameter("@name", SqlDbType.NVarChar,100)
			                                    };
                        parameters[0].Value = _name;

                        DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);
                    }
                }

                #region XML文件的方法
                //string filePath = Utils.GetXmlMapPath(XYKeys.FILE_URL_XML_CONFING);
                //XmlDocument doc = new XmlDocument();
                //doc.Load(filePath);
                //XmlNode xn = doc.SelectSingleNode("urls");
                //foreach (XmlElement xe in xnList)
                //{
                //    for (int i = xn.ChildNodes.Count - 1; i >= 0; i--)
                //    {
                //        XmlElement xe2 = (XmlElement)xn.ChildNodes.Item(i);
                //        if (xe2.Attributes["name"].Value.ToLower() == xe.Attributes["name"].Value.ToLower())
                //        {
                //            xn.RemoveChild(xe2);
                //        }
                //    }
                //}
                //doc.Save(filePath);
                //return true; 
                #endregion

                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 导入节点
        /// </summary>
        public bool Import(int site_id, XmlNodeList xnList)
        {
            try
            {
                foreach (XmlElement xe in xnList)
                {
                    if (xe.NodeType != XmlNodeType.Comment && xe.Name.ToLower() == "rewrite")
                    {
                        Model.url_config model_config = new Model.url_config();
                        model_config.site_id = site_id;
                        model_config.channel_id = 0;

                        if (xe.Attributes["name"] != null)
                            model_config.name = xe.Attributes["name"].Value;
                        if (xe.Attributes["type"] != null)
                            model_config.type = xe.Attributes["type"].Value;
                        if (xe.Attributes["page"] != null)
                            model_config.page = xe.Attributes["page"].Value;
                        if (xe.Attributes["inherit"] != null)
                            model_config.inherit = xe.Attributes["inherit"].Value;
                        if (xe.Attributes["templet"] != null)
                            model_config.templet = xe.Attributes["templet"].Value;
                        if (xe.Attributes["pagesize"] != null)
                            model_config.pagesize = Utils.ObjToInt(xe.Attributes["pagesize"].Value, 0);

                        //URL配置参数
                        List<Model.url_param> ls_param = new List<Model.url_param>();
                        XmlNodeList xnl = xe.SelectNodes("item");
                        foreach (XmlElement xe_param in xnl)
                        {
                            Model.url_param model_param = new Model.url_param();
                            model_param.site_id = site_id;
                            model_param.channel_id = 0;

                            if (xe_param.Attributes["path"] != null)
                                model_param.path = xe_param.Attributes["path"].Value;
                            if (xe_param.Attributes["pattern"] != null)
                                model_param.pattern = xe_param.Attributes["pattern"].Value;
                            if (xe_param.Attributes["querystring"] != null)
                                model_param.querystring = xe_param.Attributes["querystring"].Value;
                            ls_param.Add(model_param);
                        }
                        model_config.url_param = ls_param;
                        int result = Add(model_config);

                        /*有多条重写时要注释下面，下面写法只会读第一条就跳出*/
                        //if (result > 0)
                        //    return true;
                        //else
                        //    return false;

                    }
                }
                return true;
            }
            catch
            {
                return false;
            }
        }


        #endregion
        #region  扩展方法===========================
        /// <summary>
        /// 取得节点配制信息(站点ID+调用名)
        /// </summary>
        /// <param name="site_id">站点ID</param>
        /// <param name="name">调用名</param>
        /// <returns></returns>
        public Model.url_config GetInfo(int site_id, string name)
        {
            Model.url_config model = new Model.url_config();
            url_param dal_param = new url_param(databaseprefix);

            model = GetModel(site_id, name);
            if (model != null)
            {
                DataSet ds = dal_param.GetList(string.Format(" config_id={0} ", model.id));
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    StringBuilder urlRewriteString = new StringBuilder();
                    List<Model.url_param> lsItems = new List<Model.url_param>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        if (dr != null)
                        {
                            Model.url_param item = new Model.url_param();
                            item.id = (int)dr["id"];
                            item.site_id = (int)dr["site_id"];
                            item.channel_id = (int)dr["channel_id"];
                            item.config_id = (int)dr["config_id"];
                            item.path = dr["path"].ToString();
                            item.pattern = dr["pattern"].ToString();
                            item.querystring = dr["querystring"].ToString();
                            urlRewriteString.Append(item.path + "," + item.pattern + "," + item.querystring + "&"); //组合成字符串
                            lsItems.Add(item);
                        }
                    }
                    model.url_rewrite_str = Utils.DelLastChar(urlRewriteString.ToString(), "&");
                    model.url_param = lsItems;
                    return model;
                }
            }
            return null;
        }

        /// <summary>
        /// 取得URL配制列表（站点ID）
        /// </summary>
        /// <param name="site_id">站点ID</param>
        /// <returns></returns>
        public Hashtable GetList(int site_id)
        {
            Hashtable ht = new Hashtable();
            List<Model.url_config> ls = GetList(site_id, "");

            foreach (Model.url_config model in ls)
            {
                if (!ht.Contains(model.name))
                {
                    if (model.url_param != null)
                    {
                        foreach (Model.url_param item in model.url_param)
                        {
                            item.querystring = item.querystring.Replace("^", "&");
                        }
                        ht.Add(model.name, model);
                    }
                    else  //cjf 2016-10-31 url重写规则不存在时也返回数据
                    {
                        ht.Add(model.name, model);
                    }
                }
            }
            return ht;
        }

        /// <summary>
        /// 取得URL配制列表（站点ID+频道调用名）
        /// </summary>
        /// <param name="site_id">站点ID</param>
        /// <param name="channel">频道调用名</param>
        /// <returns></returns>
        public List<Model.url_config> GetList(int site_id, string channel)
        {
            List<Model.url_config> ls = new List<Model.url_config>();

            Model.url_config model_config = new Model.url_config();
            url_param dal_param = new url_param(databaseprefix);
            //string strWhere = string.Format(" (a.site_id={0} or a.site_id=0) ", site_id);
            //if (!string.IsNullOrEmpty(channel))
            //{
            //    strWhere = string.Format(" (a.site_id={0} or a.site_id=0) and b.name='{1}' ", site_id, channel.ToLower());
            //}

            string strWhere = string.Format(" (a.site_id={0}) ", site_id);
            if (!string.IsNullOrEmpty(channel))
            {
                strWhere = string.Format(" (a.site_id={0} ) and b.name='{1}' ", site_id, channel.ToLower());
            }

            DataSet ds_config = GetList(strWhere);
            if (ds_config != null && ds_config.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr_config in ds_config.Tables[0].Rows)
                {
                    model_config = DataRowToModel(dr_config);
                    DataSet ds_param = dal_param.GetList(string.Format(" config_id={0} ", dr_config["id"]));
                    if (ds_param != null && ds_param.Tables[0].Rows.Count > 0)
                    {
                        StringBuilder urlRewriteString = new StringBuilder();
                        List<Model.url_param> lsItems = new List<Model.url_param>();
                        foreach (DataRow dr_param in ds_param.Tables[0].Rows)
                        {
                            if (dr_param != null)
                            {
                                Model.url_param item = new Model.url_param();
                                item.id = (int)dr_param["id"];
                                item.site_id = (int)dr_param["site_id"];
                                item.channel_id = (int)dr_param["channel_id"];
                                item.config_id = (int)dr_param["config_id"];
                                item.path = dr_param["path"].ToString();
                                item.pattern = dr_param["pattern"].ToString();
                                item.querystring = dr_param["querystring"].ToString().Replace("^", "&"); ;
                                urlRewriteString.Append(item.path + "," + item.pattern + "," + item.querystring + "&"); //组合成字符串
                                lsItems.Add(item);
                            }
                        }
                        model_config.url_rewrite_str = Utils.DelLastChar(urlRewriteString.ToString(), "&");
                        model_config.url_param = lsItems;
                    }
                    else  //cjf 2016-10-31 url重写规则不存在时也返回数据
                    {
                        model_config.url_rewrite_str = "";
                        model_config.url_param = null;
                    }
                    ls.Add(model_config);
                }
            }

            return ls;
        }
        
        /// <summary>
        /// 复制URL配置到站点
        /// </summary>
        public void CopyUrlToSite(int site_id, int config_id)
        {
            SqlParameter[] parameters = {
					new SqlParameter("@site_id", SqlDbType.Int,4),
                    new SqlParameter("@config_id", SqlDbType.Int,4)  }
                                        ;
            parameters[0].Value = site_id;
            parameters[1].Value = config_id;
            DbHelperSQL.RunProcedure("up_xy_copy_url", parameters);
        }
        #endregion
    }
}