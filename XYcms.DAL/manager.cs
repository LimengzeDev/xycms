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
    /// 数据访问类:管理员
    /// </summary>
    public partial class manager
    {
        private string databaseprefix; //数据库表名前缀
        public manager(string _databaseprefix)
        {
            databaseprefix = _databaseprefix;
        }

        #region 基本方法=============================
        /// <summary>
        /// 是否存在该记录
        /// </summary>
        public bool Exists(int id)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select count(1) from " + databaseprefix + "manager");
            strSql.Append(" where id=@id ");
            SqlParameter[] parameters = {
                    new SqlParameter("@id", SqlDbType.Int,4)};
            parameters[0].Value = id;

            return DbHelperSQL.Exists(strSql.ToString(), parameters);
        }

        /// <summary>
        /// 查询用户名是否存在
        /// </summary>
        public bool Exists(string user_name)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select count(1) from " + databaseprefix + "manager");
            strSql.Append(" where user_name=@user_name ");
            SqlParameter[] parameters = {
                    new SqlParameter("@user_name", SqlDbType.NVarChar,100)};
            parameters[0].Value = user_name;

            return DbHelperSQL.Exists(strSql.ToString(), parameters);
        }

        /// <summary>
        /// 根据用户名取得Salt
        /// </summary>
        public string GetSalt(string user_name)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select top 1 salt from " + databaseprefix + "manager");
            strSql.Append(" where user_name=@user_name");
            SqlParameter[] parameters = {
                    new SqlParameter("@user_name", SqlDbType.NVarChar,100)};
            parameters[0].Value = user_name;
            string salt = Convert.ToString(DbHelperSQL.GetSingle(strSql.ToString(), parameters));
            if (string.IsNullOrEmpty(salt))
            {
                return "";
            }
            return salt;
        }

        /// <summary>
        /// 增加一条数据
        /// </summary>
        public int Add(Model.manager model)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("insert into " + databaseprefix + "manager(");
            strSql.Append("site_ids,role_id,role_type,user_name,password,salt,real_name,telephone,email,is_lock,add_time,is_enabled_column_auth)");
            strSql.Append(" values (");
            strSql.Append("@site_ids,@role_id,@role_type,@user_name,@password,@salt,@real_name,@telephone,@email,@is_lock,@add_time,@is_enabled_column_auth)");
            strSql.Append(";set @ReturnValue= @@IDENTITY");
            SqlParameter[] parameters = {
                    new SqlParameter("@role_id", SqlDbType.Int,4),
                    new SqlParameter("@role_type", SqlDbType.Int,4),
                    new SqlParameter("@user_name", SqlDbType.NVarChar,100),
                    new SqlParameter("@password", SqlDbType.NVarChar,100),
                    new SqlParameter("@salt", SqlDbType.NVarChar,20),
                    new SqlParameter("@real_name", SqlDbType.NVarChar,50),
                    new SqlParameter("@telephone", SqlDbType.NVarChar,30),
                    new SqlParameter("@email", SqlDbType.NVarChar,30),
                    new SqlParameter("@is_lock", SqlDbType.Int,4),
                    new SqlParameter("@add_time", SqlDbType.DateTime),
                    new SqlParameter("@is_enabled_column_auth", SqlDbType.Int,4),
                    new SqlParameter("@site_ids", SqlDbType.NVarChar,-1),
                    new SqlParameter("@ReturnValue",SqlDbType.Int)};
            parameters[0].Value = model.role_id;
            parameters[1].Value = model.role_type;
            parameters[2].Value = model.user_name;
            parameters[3].Value = model.password;
            parameters[4].Value = model.salt;
            parameters[5].Value = model.real_name;
            parameters[6].Value = model.telephone;
            parameters[7].Value = model.email;
            parameters[8].Value = model.is_lock;
            parameters[9].Value = model.add_time;
            parameters[10].Value = model.is_enabled_column_auth;
            parameters[11].Value = model.site_ids;
            parameters[12].Direction = ParameterDirection.Output;

            List<CommandInfo> sqllist = new List<CommandInfo>();
            CommandInfo cmd = new CommandInfo(strSql.ToString(), parameters);
            sqllist.Add(cmd);

            StringBuilder strSql2;
            if (model.manager_user_values != null)
            {
                foreach (Model.manager_user_value modelt in model.manager_user_values)
                {
                    strSql2 = new StringBuilder();
                    strSql2.Append("insert into " + databaseprefix + "manager_user_value(");
                    strSql2.Append("user_id,nav_name,action_type,channel_id,site_id,site_path)");
                    strSql2.Append(" values (");
                    strSql2.Append("@user_id,@nav_name,@action_type,@channel_id,@site_id,@site_path)");
                    SqlParameter[] parameters2 = {
                            new SqlParameter("@user_id", SqlDbType.Int,4),
                            new SqlParameter("@nav_name", SqlDbType.NVarChar,100),
                            new SqlParameter("@action_type", SqlDbType.NVarChar,50),
                            new SqlParameter("@channel_id", SqlDbType.Int,4),
                            new SqlParameter("@site_id", SqlDbType.Int,4),
                            new SqlParameter("@site_path", SqlDbType.NVarChar,100)
                                                 };
                    parameters2[0].Direction = ParameterDirection.InputOutput;
                    parameters2[1].Value = modelt.nav_name;
                    parameters2[2].Value = modelt.action_type;
                    parameters2[3].Value = modelt.channel_id;
                    parameters2[4].Value = modelt.site_id;
                    parameters2[5].Value = modelt.site_path;

                    cmd = new CommandInfo(strSql2.ToString(), parameters2);
                    sqllist.Add(cmd);
                }
            }
            DbHelperSQL.ExecuteSqlTranWithIndentity(sqllist);
            return (int)parameters[12].Value;

            //object obj = DbHelperSQL.GetSingle(strSql.ToString(), parameters);
            //if (obj == null)
            //{
            //    return 0;
            //}
            //else
            //{
            //    return Convert.ToInt32(obj);
            //}
        }

        /// <summary>
        /// 更新一条数据
        /// </summary>
        public bool Update(Model.manager model)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("update " + databaseprefix + "manager set ");
            strSql.Append("role_id=@role_id,");
            strSql.Append("role_type=@role_type,");
            strSql.Append("user_name=@user_name,");
            strSql.Append("password=@password,");
            strSql.Append("real_name=@real_name,");
            strSql.Append("telephone=@telephone,");
            strSql.Append("email=@email,");
            strSql.Append("site_ids=@site_ids,");
            strSql.Append("is_lock=@is_lock,");
            strSql.Append("is_enabled_column_auth=@is_enabled_column_auth,");
            strSql.Append("add_time=@add_time");
            strSql.Append(" where id=@id");
            SqlParameter[] parameters = {
                    new SqlParameter("@id", SqlDbType.Int,4),
                    new SqlParameter("@role_id", SqlDbType.Int,4),
                    new SqlParameter("@role_type", SqlDbType.Int,4),
                    new SqlParameter("@user_name", SqlDbType.NVarChar,100),
                    new SqlParameter("@password", SqlDbType.NVarChar,100),
                    new SqlParameter("@real_name", SqlDbType.NVarChar,50),
                    new SqlParameter("@telephone", SqlDbType.NVarChar,30),
                    new SqlParameter("@email", SqlDbType.NVarChar,30),
                    new SqlParameter("@is_lock", SqlDbType.Int,4),
                    new SqlParameter("@add_time", SqlDbType.DateTime),
                    new SqlParameter("@is_enabled_column_auth", SqlDbType.Int,4),
                    new SqlParameter("@site_ids", SqlDbType.NVarChar,-1)};
            parameters[0].Value = model.id;
            parameters[1].Value = model.role_id;
            parameters[2].Value = model.role_type;
            parameters[3].Value = model.user_name;
            parameters[4].Value = model.password;
            parameters[5].Value = model.real_name;
            parameters[6].Value = model.telephone;
            parameters[7].Value = model.email;
            parameters[8].Value = model.is_lock;
            parameters[9].Value = model.add_time;
            parameters[10].Value = model.is_enabled_column_auth;
            parameters[11].Value = model.site_ids;


            List<CommandInfo> sqllist = new List<CommandInfo>();
            CommandInfo cmd = new CommandInfo(strSql.ToString(), parameters);
            sqllist.Add(cmd);

            //先删除用户所有权限
            StringBuilder strSql2 = new StringBuilder();
            strSql2.Append("delete from " + databaseprefix + "manager_user_value where user_id=@user_id ");
            SqlParameter[] parameters2 = {
                    new SqlParameter("@user_id", SqlDbType.Int,4)};
            parameters2[0].Value = model.id;
            cmd = new CommandInfo(strSql2.ToString(), parameters2);
            sqllist.Add(cmd);

            //添加权限
            if (model.manager_user_values != null)
            {
                StringBuilder strSql3;
                foreach (Model.manager_user_value modelt in model.manager_user_values)
                {
                    strSql3 = new StringBuilder();
                    strSql3.Append("insert into " + databaseprefix + "manager_user_value(");
                    strSql3.Append("user_id,nav_name,action_type,channel_id,site_id,site_path)");
                    strSql3.Append(" values (");
                    strSql3.Append("@user_id,@nav_name,@action_type,@channel_id,@site_id,@site_path)");
                    SqlParameter[] parameters3 = {
                            new SqlParameter("@user_id", SqlDbType.Int,4),
                            new SqlParameter("@nav_name", SqlDbType.NVarChar,100),
                            new SqlParameter("@action_type", SqlDbType.NVarChar,50),
                            new SqlParameter("@channel_id", SqlDbType.Int,4),
                            new SqlParameter("@site_id", SqlDbType.Int,4),
                            new SqlParameter("@site_path", SqlDbType.NVarChar,100)
                                                 };
                    parameters3[0].Value = model.id;
                    parameters3[1].Value = modelt.nav_name;
                    parameters3[2].Value = modelt.action_type;
                    parameters3[3].Value = modelt.channel_id;
                    parameters3[4].Value = modelt.site_id;
                    parameters3[5].Value = modelt.site_path;

                    cmd = new CommandInfo(strSql3.ToString(), parameters3);
                    sqllist.Add(cmd);
                }
            }

            int rowsAffected = DbHelperSQL.ExecuteSqlTran(sqllist);
            if (rowsAffected > 0)
            {
                return true;
            }
            else
            {
                return false;
            }


            //int rows = DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);
            //if (rows > 0)
            //{
            //    return true;
            //}
            //else
            //{
            //    return false;
            //}
        }

        /// <summary>
        /// 删除一条数据
        /// </summary>
        public bool Delete(int id)
        {
            List<CommandInfo> sqllist = new List<CommandInfo>();
            //删除管理员权限
            StringBuilder strSql = new StringBuilder();
            strSql.Append("delete from " + databaseprefix + "manager_user_value ");
            strSql.Append(" where user_id=@user_id");
            SqlParameter[] parameters = {
                    new SqlParameter("@user_id", SqlDbType.Int,4)};
            parameters[0].Value = id;
            CommandInfo cmd = new CommandInfo(strSql.ToString(), parameters);
            sqllist.Add(cmd);

            //删除管理员扩展权限
            StringBuilder strSql1 = new StringBuilder();
            strSql1.Append("delete from " + databaseprefix + "manager_ext_auth ");
            strSql1.Append(" where user_id=@user_id");
            SqlParameter[] parameters1 = {
                    new SqlParameter("@user_id", SqlDbType.Int,4)};
            parameters1[0].Value = id;
            cmd = new CommandInfo(strSql1.ToString(), parameters1);
            sqllist.Add(cmd);

            //删除管理员栏目权限
            StringBuilder strSql2 = new StringBuilder();
            strSql2.Append("delete from " + databaseprefix + "column_user_auth ");
            strSql2.Append(" where user_id=@user_id");
            SqlParameter[] parameters2 = {
                    new SqlParameter("@user_id", SqlDbType.Int,4)};
            parameters2[0].Value = id;
            cmd = new CommandInfo(strSql2.ToString(), parameters2);
            sqllist.Add(cmd);

            //删除管理员
            StringBuilder strSql3 = new StringBuilder();
            strSql3.Append("delete from " + databaseprefix + "manager ");
            strSql3.Append(" where id=@id");
            SqlParameter[] parameters3 = {
                    new SqlParameter("@id", SqlDbType.Int,4)};
            parameters3[0].Value = id;
            cmd = new CommandInfo(strSql3.ToString(), parameters3);
            sqllist.Add(cmd);

            int rows = DbHelperSQL.ExecuteSqlTran(sqllist);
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
        public Model.manager GetModel(int id)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select  top 1 site_ids,a.id,a.role_id,a.role_type,user_name,password,salt,real_name,telephone,email,is_lock,add_time,is_enabled_column_auth,b.role_name,b.call_index,b.is_sys from " + databaseprefix + "manager a left join  " + databaseprefix + "manager_role b on a.role_id=b.id ");
            strSql.Append(" where a.id=@id");
            SqlParameter[] parameters = {
                    new SqlParameter("@id", SqlDbType.Int,4)};
            parameters[0].Value = id;

            Model.manager model = new Model.manager();
            DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters);
            if (ds.Tables[0].Rows.Count > 0)
            {
                if (ds.Tables[0].Rows[0]["id"].ToString() != "")
                {
                    model.id = int.Parse(ds.Tables[0].Rows[0]["id"].ToString());
                }
                if (ds.Tables[0].Rows[0]["role_id"].ToString() != "")
                {
                    model.role_id = int.Parse(ds.Tables[0].Rows[0]["role_id"].ToString());
                }
                if (ds.Tables[0].Rows[0]["role_type"].ToString() != "")
                {
                    model.role_type = int.Parse(ds.Tables[0].Rows[0]["role_type"].ToString());
                }
                model.user_name = ds.Tables[0].Rows[0]["user_name"].ToString();
                model.password = ds.Tables[0].Rows[0]["password"].ToString();
                model.salt = ds.Tables[0].Rows[0]["salt"].ToString();
                model.real_name = ds.Tables[0].Rows[0]["real_name"].ToString();
                model.telephone = ds.Tables[0].Rows[0]["telephone"].ToString();
                model.email = ds.Tables[0].Rows[0]["email"].ToString();
                if (ds.Tables[0].Rows[0]["is_lock"].ToString() != "")
                {
                    model.is_lock = int.Parse(ds.Tables[0].Rows[0]["is_lock"].ToString());
                }
                if (ds.Tables[0].Rows[0]["is_enabled_column_auth"].ToString() != "")
                {
                    model.is_enabled_column_auth = int.Parse(ds.Tables[0].Rows[0]["is_enabled_column_auth"].ToString());
                }
                if (ds.Tables[0].Rows[0]["add_time"].ToString() != "")
                {
                    model.add_time = DateTime.Parse(ds.Tables[0].Rows[0]["add_time"].ToString());
                }
                model.site_ids = ds.Tables[0].Rows[0]["site_ids"].ToString();

                //角色
                model.role_call_index = ds.Tables[0].Rows[0]["call_index"].ToString();


                #region 子表信息
                StringBuilder strSql2 = new StringBuilder();
                strSql2.Append("select id,user_id,nav_name,action_type from " + databaseprefix + "manager_user_value ");
                strSql2.Append(" where user_id=@user_id");
                SqlParameter[] parameters2 = {
                    new SqlParameter("@user_id", SqlDbType.Int,4)};
                parameters2[0].Value = id;
                DataSet ds2 = DbHelperSQL.Query(strSql2.ToString(), parameters2);
                if (ds2.Tables[0].Rows.Count > 0)
                {
                    List<Model.manager_user_value> models = new List<Model.manager_user_value>();
                    Model.manager_user_value modelt;
                    foreach (DataRow dr in ds2.Tables[0].Rows)
                    {
                        modelt = new Model.manager_user_value();
                        if (dr["id"].ToString() != "")
                        {
                            modelt.id = new Guid(dr["id"].ToString());
                        }
                        if (dr["user_id"].ToString() != "")
                        {
                            modelt.user_id = int.Parse(dr["user_id"].ToString());
                        }
                        modelt.nav_name = dr["nav_name"].ToString();
                        modelt.action_type = dr["action_type"].ToString();
                        models.Add(modelt);
                    }
                    model.manager_user_values = models;
                }
                #endregion

                return model;
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// 根据用户名密码返回一个实体
        /// </summary>
        public Model.manager GetModel(string user_name, string password)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select id from " + databaseprefix + "manager");
            strSql.Append(" where user_name=@user_name and password=@password and is_lock=0");
            SqlParameter[] parameters = {
                    new SqlParameter("@user_name", SqlDbType.NVarChar,100),
                    new SqlParameter("@password", SqlDbType.NVarChar,100)};
            parameters[0].Value = user_name;
            parameters[1].Value = password;

            object obj = DbHelperSQL.GetSingle(strSql.ToString(), parameters);
            if (obj != null)
            {
                return GetModel(Convert.ToInt32(obj));
            }
            return null;
        }

        /// <summary>
        /// 根据用户名返回一个实体
        /// </summary>
        public Model.manager GetModel(string user_name)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select id from " + databaseprefix + "manager");
            strSql.Append(" where user_name=@user_name and is_lock=0");
            SqlParameter[] parameters = {
                    new SqlParameter("@user_name", SqlDbType.NVarChar,100)};
            parameters[0].Value = user_name;

            object obj = DbHelperSQL.GetSingle(strSql.ToString(), parameters);
            if (obj != null)
            {
                return GetModel(Convert.ToInt32(obj));
            }
            return null;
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
            strSql.Append(" site_ids,id,role_id,role_type,user_name,password,salt,real_name,telephone,email,is_lock,add_time,is_enabled_column_auth ");
            strSql.Append(" FROM " + databaseprefix + "manager ");
            if (strWhere.Trim() != "")
            {
                strSql.Append(" where " + strWhere);
            }
            strSql.Append(" order by " + filedOrder);
            return DbHelperSQL.Query(strSql.ToString());
        }

        /// <summary>
        /// 获得查询分页数据
        /// </summary>
        public DataSet GetList(int pageSize, int pageIndex, string strWhere, string filedOrder, out int recordCount)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select * ");
            strSql.Append(",(select role_name from xy_manager_role where id=role_id) as role_name ");
            strSql.Append(",(select zd_name from xy_zd_value where zd_code = convert(nvarchar(50), role_type) and type_id = (select id from xy_zd_type where call_index = 'RoleType')) as role_type_name ");
            strSql.Append(" FROM " + databaseprefix + "manager");
            if (strWhere.Trim() != "")
            {
                strSql.Append(" where " + strWhere);
            }
            recordCount = Convert.ToInt32(DbHelperSQL.GetSingle(PagingHelper.CreateCountingSql(strSql.ToString())));
            return DbHelperSQL.Query(PagingHelper.CreatePagingSql(recordCount, pageSize, pageIndex, strSql.ToString(), filedOrder));
        }

        /// <summary>
        /// 获取用户拥有的站点数
        /// </summary>
        /// <param name="user_id"></param>
        public string GetSiteIds(int user_id)
        {
            string site_ids = "";
            string strSql = @"
                                        declare @role_id int,@role_type int
                                        select @role_id=role_id,@role_type=role_type from xy_manager where id=@user_id
                                        select distinct site_id,role_type from (
                                        select site_id,@role_type as role_type from xy_manager_role_value where role_id=@role_id and isnull(site_id,0)>0
                                        union all
                                        select site_id,@role_type as role_type from xy_manager_user_value where user_id=@user_id and isnull(site_id,0)>0
                                        ) a ";
            SqlParameter[] parameters = {
                    new SqlParameter("@user_id", SqlDbType.Int,4)
                                        };
            parameters[0].Value = user_id;

            DataSet ds = DbHelperSQL.Query(strSql, parameters);
            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    site_ids += dr[0].ToString() + ",";
                }
            }
            return site_ids.TrimEnd(',');
        }
        /// <summary>
        /// 获取用户拥有的所有频道
        /// </summary>
        /// <param name="user_id"></param>
        /// <param name="site_id">默认为0表示取所有站点</param>
        public string GetChannelIds(int user_id, int site_id = 0)
        {
            string channel_ids = "";
            string site_ids_where = "";
            if (site_id > 0)
                site_ids_where = " and site_id=" + site_id;

            string strSql = string.Format(@"
                                        declare @role_id int
                                        select @role_id=role_id  from xy_manager where id=@user_id
                                        select distinct channel_id from (
                                        select channel_id from xy_manager_role_value where role_id=@role_id  {0} and isnull(channel_id,0)>0
                                        union all
                                        select channel_id from xy_manager_user_value where user_id=@user_id  {0}  and isnull(channel_id,0)>0
                                        ) a ", site_ids_where);
            SqlParameter[] parameters = {
                    new SqlParameter("@user_id", SqlDbType.Int,4),
                    new SqlParameter("@site_id", SqlDbType.Int,4)
                                        };
            parameters[0].Value = user_id;
            parameters[1].Value = site_id;

            DataSet ds = DbHelperSQL.Query(strSql, parameters);
            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    channel_ids += dr[0].ToString() + ",";
                }
            }
            return channel_ids.TrimEnd(',');
        }

        /// <summary>
        /// 更新用户拥有的站点数
        /// </summary>
        /// <param name="user_id"></param>
        public void UpdateSiteIds(int user_id)
        {
            string site_ids = GetSiteIds(user_id);
            string strSql = @"update xy_manager set site_ids = @site_ids where id=@user_id";
            SqlParameter[] parameters = {
                    new SqlParameter("@user_id", SqlDbType.Int,4),
                    new SqlParameter("@site_ids", SqlDbType.NVarChar,255)
                                        };
            parameters[0].Value = user_id;
            parameters[1].Value = site_ids;

            DbHelperSQL.ExecuteSql(strSql, parameters);
        }

        /// <summary>
        /// 打开/关闭栏目权限
        /// </summary>
        /// <param name="user_id">用户ID</param>
        /// <returns></returns>
        public bool SetColumnAuth(int user_id)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append(@"declare @is_column_auth INT
                        select @is_column_auth= is_enabled_column_auth from xy_manager where id=@user_id
                        if @is_column_auth=1
	                        update xy_manager set is_enabled_column_auth = 0 where id=@user_id
                        else
	                        update xy_manager set is_enabled_column_auth = 1 where id=@user_id");

            SqlParameter[] parameters = {
                    new SqlParameter("@user_id", SqlDbType.Int,4)};
            parameters[0].Value = user_id;

            int returnResult = DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);
            if (returnResult > 0)
                return true;
            else
                return false;

        }

        /// <summary>
        /// 获取用户拥有的所有权限
        /// </summary>
        /// <param name="user_id">用户ID</param>
        /// <returns></returns>
        public DataSet GetUserAllAuth(int user_id)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append(@"declare @role_id INT
                        select @role_id=role_id from xy_manager where id=@user_id
                       select nav_name,action_type,channel_id,site_id,site_path from xy_manager_user_value where user_id=@user_id
	                    union all  
                       select nav_name,action_type,channel_id,site_id,site_path   from xy_manager_role_value where role_id=@role_id ");

            SqlParameter[] parameters = {
                    new SqlParameter("@user_id", SqlDbType.Int,4)};
            parameters[0].Value = user_id;

            return DbHelperSQL.Query(strSql.ToString(), parameters);
        }

        /// <summary>
        /// 获取用户权限
        /// </summary>
        /// <param name="user_id">用户ID</param>
        /// <returns></returns>
        public DataSet GetUserAuth(int user_id)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select * from xy_manager_user_value where user_id=@user_id");
            SqlParameter[] parameters = {
                    new SqlParameter("@user_id", SqlDbType.Int,4)};
            parameters[0].Value = user_id;

            return DbHelperSQL.Query(strSql.ToString(), parameters);
        }
        #endregion
    }
}