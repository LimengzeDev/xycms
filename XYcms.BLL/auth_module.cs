using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using XYcms.Common;
using XYcms.DBUtility;
using XYcms.Model;

namespace XYcms.BLL
{
    //菜单模块表
    public partial class auth_module
    {
        public auth_module() { }


        #region   扩展方法 
        /// <summary>
        /// 获取新增模块ID
        /// </summary>
        /// <param name="parentModuleId"></param>
        /// <returns></returns>
        public int GetModuleId(string parentModuleId)
        {
            StringBuilder strSql = new StringBuilder();
            SqlParameter[] parameters = {
                    new SqlParameter("@ParentModuleId", SqlDbType.NVarChar,50)
            };
            parameters[0].Value = parentModuleId;

            strSql.Append("select isnull(max(ModuleId),0)+1 from auth_module where ParentModuleId=@ParentModuleId");
            object obj = DbHelperSQL.GetSingle(strSql.ToString(), parameters);
            if (obj == null)
            {
                return 1;
            }
            else
            {
                return (int)obj;
            }

        }

        /// <summary>
        /// 获得数据列表
        /// </summary>
        public DataSet GetList(string ParentId, string strWhere)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select  ModuleId, ModuleName, ModuleUrl, ParentModuleId, ModulePath, ModuleDepth, ModuleIcon, ModuleType, IsShow, OrderId, ButtonID,case when ModuleType=1 then 1 else 0 end as isParent  from auth_module ");
            strSql.Append(" where 1=1 ");
            if (strWhere.Trim() != "")
            {
                strSql.Append(DataSecurity.FilteSQLStr(strWhere));
            }
            strSql.Append(" order by OrderId,ModuleId  ");
            return DbHelperSQL.Query(strSql.ToString());
        }

        /// <summary>
        /// 获得子列表
        /// </summary>
        public DataSet GetListChild(string ParentId, string strWhere)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select  ModuleId, ModuleName, ModuleUrl, ParentModuleId, ModulePath, ModuleDepth, ModuleIcon, ModuleType, IsShow, OrderId, ButtonID,case when ModuleType=1 then 1 else 0 end as isParent  from auth_module ");
            strSql.Append(" where ParentModuleId=@ParentId ");
            if (strWhere.Trim() != "")
            {
                strSql.Append(" and " + DataSecurity.FilteSQLStr(strWhere));
            }
            strSql.Append(" order by OrderId,ModuleId  ");

            SqlParameter[] parameters = {
                    new SqlParameter("@ParentId", SqlDbType.NVarChar,50)
            };
            parameters[0].Value = ParentId;

            return DbHelperSQL.Query(strSql.ToString(), parameters);
        }

        /// <summary>
        /// 上移
        /// </summary>
        /// <param name="ModuleId"></param>
        /// <returns></returns>
        public object MoveUp(string ModuleId)
        {
            SqlParameter[] parameter = { new SqlParameter("@ModuleId", ModuleId) };
            return DbHelperSQL.RunProcedure("UP_Module_moveup", parameter);
        }

        /// <summary>
        /// 下移
        /// </summary>
        /// <param name="ModuleId"></param>
        /// <returns></returns>
        public object MoveDown(string ModuleId)
        {
            SqlParameter[] parameter = { new SqlParameter("@ModuleId", ModuleId) };
            return DbHelperSQL.RunProcedure("UP_Module_movedown", parameter);
        }

        /// <summary>
        /// 删除一条数据
        /// </summary>
        public bool DeleteProcedure(string MenuId)
        {
            int rowsAffected = 0;
            SqlParameter[] parameters = {
                    new SqlParameter("@ModuleId", SqlDbType.NVarChar,50)            };
            parameters[0].Value = MenuId;

            DbHelperSQL.RunProcedure("UP_Module_Delete", parameters, out rowsAffected);
            if (rowsAffected > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 获得菜单树
        /// </summary>
        public DataSet GetModuleTree(string strWhere, int Top = 0)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select ");
            if (Top > 0)
            {
                strSql.Append(" top " + Top.ToString());
            }
            strSql.Append(" ModuleId as id,ParentModuleId as pId,ModuleUrl,ModuleName as name");
            strSql.Append(" FROM auth_module ");
            if (strWhere.Trim() != "")
            {
                strSql.Append(" where " + strWhere);
            }
            strSql.Append(" order by  OrderId ");

            return DbHelperSQL.Query(strSql.ToString());
        }

        /// <summary>
        /// 获得权限树-PC端
        /// </summary>
        public List<auth_module_tree> GetAuthTree(string ParentModuleId, string UserAuthStr)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select ModuleId as id,ParentModuleId as parentId,ModuleName as title,'T'+ModuleId as field, ModuleDepth as depth,ModuleUrl as href");
            strSql.Append($" from auth_module where ParentModuleId='{ParentModuleId}'  ");
            if (UserAuthStr != null)
            {
                strSql.Append($"  and charindex(convert(varchar(50),'|'+ModuleId +'|'),'{UserAuthStr}')>0 ");
            }

            strSql.Append(" order by  OrderId ");
            DataSet ds = DbHelperSQL.Query(strSql.ToString());
            string json = JsonHelper.SerializeObject(ds.Tables[0]);
            List<auth_module_tree> modelList = JsonHelper.DeserializeObject<List<auth_module_tree>>(json);
            for (int i = 0; i < modelList.Count; i++)
            {
                auth_module_tree model = modelList[i];
                //递归获取子级节点
                model.children = GetAuthTree(model.id, UserAuthStr);
                //第1个节点默认展开
                if (i == 0)
                    model.spread = true;
            }
            return modelList;
        }

        /// <summary>
        /// 获得权限树-移动端
        /// </summary>
        public List<auth_module_tree> GetAuthTreeM(string ParentModuleId, string UserAuthMStr)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select zd_code as id,parent_code as parentId,zd_name as title,'T'+zd_name as field, 0 as depth,[description] as href");
            strSql.Append($" from xy_zd_value a inner join xy_zd_type b on a.[type_id]=b.id where b.call_index='AuthorityM' and parent_code='{ParentModuleId}' ");
            if (UserAuthMStr != null)
            {
                strSql.Append($" and charindex(convert(varchar(50),'|'+zd_code +'|'),'{UserAuthMStr}')>0 ");
            }

            strSql.Append(" order by  a.sort_id ");
            DataSet ds = DbHelperSQL.Query(strSql.ToString());
            string json = JsonHelper.SerializeObject(ds.Tables[0]);
            List<auth_module_tree> modelList = JsonHelper.DeserializeObject<List<auth_module_tree>>(json);
            for (int i = 0; i < modelList.Count; i++)
            {
                auth_module_tree model = modelList[i];
                //递归获取子级节点
                model.children = GetAuthTreeM(model.id, UserAuthMStr);
                //第1个节点默认展开
                if (i == 0)
                    model.spread = true;
            }
            return modelList;
        }

        /// <summary>
        /// 获得菜单树
        /// </summary>
        public List<auth_module_menu> GetMenuTree(string ParentId, Model.manager UserInfo, int depth = 1)
        {
            bool isAdmin = false;
            //超管不加任何条件
            if (string.IsNullOrWhiteSpace(UserInfo.site_ids) || UserInfo.site_ids == "0")
            {
                isAdmin = true;
            }

            StringBuilder strSql = new StringBuilder();
            if (!isAdmin)
            {
                //角色权限+用户权限
                strSql.Append($@"with manager_value(nav_name,action_type) 
                                as (
                                    select nav_name,action_type  from xy_manager_user_value where [user_id]=3
                                    union all  
                                    select nav_name,action_type  from xy_manager_role_value where role_id=4
                                )  ");
            }


            strSql.Append($@"select  a.id,a.parent_id as parentId,a.site_id,a.channel_id,a.name,a.title
                                ,{depth} as depth,a.icon_url as icon,a.link_url as href
                                ,case when isnull(a.link_url,'')!='' then 1 else 0 end type
                                from xy_navigation a ");

            if (!isAdmin)
            {
                //匹配角色权限+用户权限
                strSql.Append($@"inner join (
                                    select nav_name,
                                      STUFF((select '|' + action_type from manager_value t2
                                                where t2.nav_name = t1.nav_name 
                                                for xml path(''), type
                                            ).value('.', 'nvarchar(max)'),1, 1, '') AS action_types 
                                    from manager_value t1
                                    group by t1.nav_name
                                    ) as b on a.name=b.nav_name and charindex('Show',b.action_types)>-1 ");
            }

            strSql.Append($" where nav_type='system' and a.is_lock=0 and parent_id={ParentId} ");
            strSql.Append(" order by a.sort_id asc, a.id ");
            DataSet ds = DbHelperSQL.Query(strSql.ToString());
            string json = JsonHelper.SerializeObject(ds.Tables[0]);
            List<auth_module_menu> modelList = JsonHelper.DeserializeObject<List<auth_module_menu>>(json);
            for (int i = 0; i < modelList.Count; i++)
            {
                auth_module_menu model = modelList[i];

                if (model.depth > 1 && string.IsNullOrEmpty(model.icon))
                {
                    model.icon = "layui-icon layui-icon-folder";
                    if (!string.IsNullOrEmpty(model.href))
                    {
                        model.icon = "layui-icon layui-icon-file";
                        if (model.depth > 2)
                            model.icon = "";
                    }
                }
                if (!string.IsNullOrEmpty(model.href) && model.channel_id > 0)
                {
                    if (model.href.Contains("article_list.aspx") || model.href.Contains("category_list.aspx") || model.href.Contains("comment_list.aspx"))
                        model.href = model.href + $"?site_id={model.site_id}&channel_id={model.channel_id}";
                }
                //递归获取子级节点
                model.children = GetMenuTree(model.id, UserInfo, depth + 1);
            }
            return modelList;
        }
        #endregion  扩展方法

        #region  分页(三种分页的原理相同，都是根据RowID分页)
        /// <summary>
        /// 分页获取数据列表(sql语句，不返回数据总数)
        /// </summary>
        /// <param name="startIndex">起始数据序号</param>
        /// <param name="endIndex">结束数据序号</param>
        /// <param name="filedOrder">以逗号分隔的排序字段列表</param>
        /// <param name="strWhere">查询条件</param>
        /// <param name="filedShow">以逗号分隔的要显示的字段列表</param>
        /// <returns>DataSet</returns>
        public DataSet GetList(int startIndex, int endIndex, string filedOrder, string strWhere = "", string filedShow = "*")
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append($"select {filedShow} from ( ");
            strSql.Append(" select row_number() over (");
            strSql.Append("order by T." + filedOrder.Trim());
            strSql.Append(")as RowId, T.*  from auth_module T ");
            if (!string.IsNullOrEmpty(strWhere.Trim()))
            {
                strSql.Append(" where " + DataSecurity.FilteSQLStr(strWhere));
            }
            strSql.Append(" ) TT");
            strSql.AppendFormat(" where TT.RowId between {0} and {1}", startIndex, endIndex);
            return DbHelperSQL.Query(strSql.ToString());
        }

        /// <summary>
        /// 获得查询分页数据(sql语句)
        /// </summary>
        /// <param name="pageSize">每页的大小</param>
        /// <param name="pageIndex">当前要显示的页码</param>
        /// <param name="filedOrder">以逗号分隔的排序字段列表</param>
        /// <param name="recordCount">返回数据总数，out类型</param>
        /// <param name="strWhere">查询条件</param>
        /// <param name="filedShow">以逗号分隔的要显示的字段列表</param>
        /// <param name="tbName">表名</param>
        /// <returns>DataSet</returns>
        public DataSet GetListPage(int pageSize, int pageIndex, string filedOrder, out int recordCount, string strWhere = "", string filedShow = "*", string tbName = "auth_module")
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append($"select {filedShow} from  {tbName} ");
            if (strWhere.Trim() != "")
            {
                strSql.Append(" where " + DataSecurity.FilteSQLStr(strWhere));
            }
            recordCount = Convert.ToInt32(DbHelperSQL.GetSingle(PagingHelper.CreateCountingSql(strSql.ToString())));
            return DbHelperSQL.Query(PagingHelper.CreatePagingSql(recordCount, pageSize, pageIndex, strSql.ToString(), filedOrder));
        }

        /// <summary>
        /// 获得查询分页数据(存储过程)
        /// </summary>
        /// <param name="pageSize">每页的大小</param>
        /// <param name="pageIndex">当前要显示的页码</param>
        /// <param name="filedOrder">以逗号分隔的排序字段列表</param>
        /// <param name="strWhere">查询条件</param>
        /// <param name="filedShow">以逗号分隔的要显示的字段列表</param>
        /// <param name="tbName">表名</param>
        /// <returns>DataSet返回2个table，第1个为数据列表，第2个为数据总数</returns>
        public DataSet GetListPage(int pageSize, int pageIndex, string filedOrder, string strWhere = "", string filedShow = "*", string tbName = "auth_module")
        {
            SqlParameter[] parameters = {
                    new SqlParameter("@tbName", SqlDbType.NVarChar, -1),
                    new SqlParameter("@pageSize", SqlDbType.Int),
                    new SqlParameter("@pageIndex", SqlDbType.Int),
                    new SqlParameter("@filedOrder", SqlDbType.NVarChar,1000),
                    new SqlParameter("@strWhere", SqlDbType.NVarChar,-1),
                    new SqlParameter("@filedShow", SqlDbType.NVarChar,-1)
                    };
            parameters[0].Value = tbName;
            parameters[1].Value = pageSize;
            parameters[2].Value = pageIndex;
            parameters[3].Value = filedOrder;
            parameters[4].Value = DataSecurity.FilteSQLStr(strWhere);
            parameters[5].Value = filedShow;
            return DbHelperSQL.RunProcedure("UP_GetListByPage", parameters, "auth_module", 360);
        }
        #endregion  分页
    }
}
