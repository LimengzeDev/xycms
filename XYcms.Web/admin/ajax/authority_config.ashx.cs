using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using XYcms.Common;
using XYcms.Web.UI;

namespace XYcms.Web.admin.ajax
{
    /// <summary>
    /// authority_config 的摘要说明
    /// </summary>
    public class authority_config : IHttpHandler, System.Web.SessionState.IRequiresSessionState
    {

        public void ProcessRequest(HttpContext context)
        {
            switch (context.Request.QueryString["Action"])
            {
                case "GetModuleList":
                    GetModuleList(context);
                    break;
                case "GetColumnList":
                    GetColumnList(context);
                    break;
                case "GetAuthority":
                    GetAuthority(context);
                    break;
                case "GetColumnAuthority":
                    GetColumnAuthority(context);
                    break;
            }
        }

        #region 功能树数据
        /// <summary>
        /// 功能树数据
        /// </summary>
        /// <param name="context"></param>
        private void GetModuleList(HttpContext context)
        {
            Model.manager adminModel = context.Session[XYKeys.SESSION_ADMIN_INFO] as Model.manager; ; //获得当前登录管理员信息
            string _UserSiteIds = context.Request.QueryString["UserSiteIds"];

            _UserSiteIds = _UserSiteIds.TrimEnd(',');
            string strWhere = "";

            //超级管理员
            if (adminModel.role_type == 1)
            {
                //超级管理员\没有站点
                if (string.IsNullOrWhiteSpace(_UserSiteIds) || _UserSiteIds == "0")
                {
                    strWhere = "";
                }
                //选中站点
                else
                {
                    strWhere = string.Format(" (site_id=0 or site_id in ({0}))    ", _UserSiteIds);
                }
            }
            else
            {
                //超级管理员
                if (_UserSiteIds == "0")
                {
                    strWhere = "";
                }
                //没有站点
                else if (string.IsNullOrWhiteSpace(_UserSiteIds))
                {
                    strWhere = string.Format("  (site_id=0 or site_id in ({0})) and name in ( select nav_name   from xy_manager_user_value where user_id={1}  union all  select nav_name  from xy_manager_role_value where role_id={2}  ) ", -999, adminModel.id, adminModel.role_id);
                }
                //选中站点
                else
                {
                    strWhere = string.Format(" (site_id=0 or site_id in ({0}))  and name in ( select nav_name   from xy_manager_user_value where user_id={1}  union all  select nav_name  from xy_manager_role_value where role_id={2}  ) ", _UserSiteIds, adminModel.id, adminModel.role_id);
                }
            }

            BLL.navigation bll_module = new BLL.navigation();
            DataSet ds = bll_module.GetModuleTree(strWhere);

            if (ds != null && ds.Tables.Count > 0)
            {

                DataTable dt_new = new DataTable();
                dt_new.Columns.Add("id", Type.GetType("System.Int32"));
                dt_new.Columns.Add("pId", Type.GetType("System.Int32"));
                dt_new.Columns.Add("open", Type.GetType("System.String"));
                dt_new.Columns.Add("channel_id", Type.GetType("System.Int32"));
                dt_new.Columns.Add("nav_type", Type.GetType("System.String"));
                dt_new.Columns.Add("index_name", Type.GetType("System.String"));
                dt_new.Columns.Add("name", Type.GetType("System.String"));
                dt_new.Columns.Add("sub_title", Type.GetType("System.String"));
                dt_new.Columns.Add("icon_url", Type.GetType("System.String"));
                dt_new.Columns.Add("link_url", Type.GetType("System.String"));
                dt_new.Columns.Add("sort_id", Type.GetType("System.Int32"));
                dt_new.Columns.Add("is_lock", Type.GetType("System.Int32"));
                dt_new.Columns.Add("remark", Type.GetType("System.String"));
                dt_new.Columns.Add("action_type", Type.GetType("System.String"));
                dt_new.Columns.Add("is_sys", Type.GetType("System.Int32"));
                dt_new.Columns.Add("isParent", Type.GetType("System.String"));
                dt_new.Columns.Add("iconSkin", Type.GetType("System.String"));
                dt_new.Columns.Add("site_id", Type.GetType("System.Int32"));
                dt_new.Columns.Add("site_path", Type.GetType("System.String"));


                DataTable dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    DataRow dr_new = dt_new.NewRow();

                    dr_new["id"] = dr["id"];
                    dr_new["pId"] = dr["pId"];
                    dr_new["open"] = dr["open"];
                    dr_new["channel_id"] = dr["channel_id"];
                    dr_new["nav_type"] = dr["nav_type"];
                    dr_new["index_name"] = dr["index_name"];
                    dr_new["name"] = dr["name"];
                    dr_new["sub_title"] = dr["sub_title"];
                    dr_new["icon_url"] = dr["icon_url"];
                    dr_new["link_url"] = dr["link_url"];
                    dr_new["sort_id"] = dr["sort_id"];
                    dr_new["is_lock"] = dr["is_lock"];
                    dr_new["remark"] = dr["remark"];
                    dr_new["action_type"] = "Show";
                    dr_new["is_sys"] = dr["is_sys"];
                    dr_new["isParent"] = "true";
                    dr_new["site_id"] = dr["site_id"];
                    dr_new["site_path"] = dr["site_path"];

                    //设置自定义图标
                    if (dr["index_name"].ToString() == "sys_contents")
                    {
                        dr_new["open"] = "true";
                        dr_new["iconSkin"] = "pIcon01";
                    }
                    else if (dr["index_name"].ToString() == "sys_orders")
                    {
                        dr_new["iconSkin"] = "pIcon02";
                    }
                    else if (dr["index_name"].ToString() == "sys_users")
                    {
                        dr_new["iconSkin"] = "pIcon05";
                    }
                    else if (dr["index_name"].ToString() == "sys_application")
                    {
                        dr_new["iconSkin"] = "pIcon00";
                    }
                    else if (dr["index_name"].ToString() == "sys_controller")
                    {
                        dr_new["iconSkin"] = "pIcon09";
                    }
                    else if (dr["index_name"].ToString() == "sys_controller")
                    {
                        dr_new["iconSkin"] = "pIcon03";
                    }
                    dt_new.Rows.Add(dr_new);

                    string[] actions = dr["action_type"].ToString().TrimEnd(',').Split(',');
                    int _index = 1;
                    foreach (string action in actions)
                    {
                        if (action.ToLower() != "show")
                        {
                            DataRow dr_child = dt_new.NewRow();
                            //dr_child = dr;
                            dr_child["id"] = dr["id"].ToString() + _index.ToString().PadLeft(3, '0');
                            dr_child["pId"] = dr["id"];
                            dr_child["open"] = dr["open"];
                            dr_child["channel_id"] = dr["channel_id"];
                            dr_child["nav_type"] = dr["nav_type"];
                            dr_child["index_name"] = dr["index_name"];
                            dr_child["name"] = Utils.ActionType()[action];
                            dr_child["sub_title"] = dr["sub_title"];
                            dr_child["icon_url"] = dr["icon_url"];
                            dr_child["link_url"] = dr["link_url"];
                            dr_child["sort_id"] = dr["sort_id"];
                            dr_child["is_lock"] = dr["is_lock"];
                            dr_child["remark"] = dr["remark"];
                            dr_child["action_type"] = action;
                            dr_child["is_sys"] = dr["is_sys"];
                            dr_child["isParent"] = "false";
                            dr_child["site_id"] = dr["site_id"];
                            dr_child["site_path"] = dr["site_path"];
                            dt_new.Rows.Add(dr_child);
                            _index++;
                        }
                    }
                }


                string resultStr = "";
                resultStr = Json.Json.DataTableToJSON(dt_new, "dt");

                context.Response.Write(resultStr.Replace("}{", ","));
            }

        }
        #endregion

        #region 获取功能权限数据
        /// <summary>
        /// 获取功能权限数据
        /// </summary>
        /// <param name="context"></param>
        private void GetAuthority(HttpContext context)
        {
            string _type = context.Request.QueryString["Type"];

            if (_type == "role")
            {
                int role_id = Utils.StrToInt(context.Request.QueryString["role_id"], 0);
                BLL.manager_role_value bll = new BLL.manager_role_value();
                DataSet ds = bll.GetList(string.Format(" role_id={0} ", role_id));
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    string ModuleStr = "";
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        ModuleStr += dr["nav_name"].ToString() + "&" + dr["action_type"].ToString() + "|";
                    }
                    ModuleStr = ModuleStr.TrimEnd();
                    context.Response.Write(ModuleStr);
                }
                else
                    context.Response.Write("");
            }
            //用户的权限包括角色的权限
            else if (_type == "user")
            {
                int user_id = Utils.StrToInt(context.Request.QueryString["user_id"], 0);
                BLL.manager bll = new BLL.manager();
                DataSet ds = bll.GetUserAllAuth(user_id);
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    string ModuleStr = "";
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        ModuleStr += dr["nav_name"].ToString() + "&" + dr["action_type"].ToString() + "|";
                    }
                    ModuleStr = ModuleStr.TrimEnd();
                    context.Response.Write(ModuleStr);
                }
                else
                    context.Response.Write("");
            }

        }
        #endregion

        #region 栏目树数据（根据用户拥有的功能权限）
        /// <summary>
        /// 栏目树数据（根据用户拥有的功能权限）
        /// </summary>
        /// <param name="context"></param>
        private void GetColumnList(HttpContext context)
        {
            int _UserId = XYRequest.GetQueryInt("UserId");

            BLL.manager bll_manager = new BLL.manager();
            string _UserSiteIds = bll_manager.GetSiteIds(_UserId);
            _UserSiteIds = _UserSiteIds.TrimEnd(',');
            string strWhere = "";

            if (string.IsNullOrWhiteSpace(_UserSiteIds) || _UserSiteIds == "0")
            {
                strWhere = "";
            }
            else
            {
                strWhere = string.Format(" (id in ({0})) ", _UserSiteIds);
            }

            BLL.sites bll_site = new BLL.sites();
            DataSet ds_site = bll_site.GetList(0, strWhere, "sort_id");

            if (ds_site != null && ds_site.Tables.Count > 0)
            {
                DataTable dt_new = new DataTable();
                dt_new.Columns.Add("id", Type.GetType("System.String"));
                dt_new.Columns.Add("pId", Type.GetType("System.String"));
                dt_new.Columns.Add("open", Type.GetType("System.String"));
                dt_new.Columns.Add("site_id", Type.GetType("System.Int32"));
                dt_new.Columns.Add("channel_id", Type.GetType("System.Int32"));
                dt_new.Columns.Add("column_id", Type.GetType("System.Int32"));
                dt_new.Columns.Add("name", Type.GetType("System.String"));
                dt_new.Columns.Add("iconSkin", Type.GetType("System.String"));
                dt_new.Columns.Add("sort_id", Type.GetType("System.Int32"));
                dt_new.Columns.Add("isParent", Type.GetType("System.String"));


                DataTable dt_site = ds_site.Tables[0];
                foreach (DataRow dr_site in dt_site.Rows)
                {
                    DataRow dr_new_site = dt_new.NewRow();

                    dr_new_site["id"] = dr_site["id"];
                    dr_new_site["pId"] = 0;
                    dr_new_site["open"] = "true";
                    dr_new_site["site_id"] = (int)dr_site["id"];
                    dr_new_site["channel_id"] = 0;
                    dr_new_site["column_id"] = 0;
                    dr_new_site["name"] = dr_site["title"];
                    dr_new_site["iconSkin"] = "pIcon01";
                    dr_new_site["sort_id"] = dr_site["sort_id"];
                    dr_new_site["isParent"] = "true";
                    dt_new.Rows.Add(dr_new_site);

                    //获取站点下面的频道
                    string _channel_ids = bll_manager.GetChannelIds(_UserId, (int)dr_site["id"]);
                    if (!string.IsNullOrWhiteSpace(_channel_ids))
                    {
                        BLL.channel bll_channel = new BLL.channel();
                        DataSet ds_channel = bll_channel.GetList(0, string.Format(" site_id={0} and id in({1}) ", dr_site["id"], _channel_ids), "sort_id");

                        if (ds_channel != null && ds_channel.Tables[0].Rows.Count > 0)
                        {
                            DataTable dt_channel = ds_channel.Tables[0];
                            foreach (DataRow dr_channel in dt_channel.Rows)
                            {
                                DataRow dr_new_channel = dt_new.NewRow();
                                dr_new_channel["id"] = dr_site["id"].ToString() + "-" + dr_channel["id"].ToString();
                                dr_new_channel["pId"] = dr_site["id"];
                                dr_new_channel["open"] = "false";
                                dr_new_channel["site_id"] = (int)dr_site["id"];
                                dr_new_channel["channel_id"] = (int)dr_channel["id"];
                                dr_new_channel["column_id"] = 0;
                                dr_new_channel["name"] = dr_channel["title"];
                                dr_new_channel["iconSkin"] = "pIcon03";
                                dr_new_channel["sort_id"] = dr_channel["sort_id"];
                                dr_new_channel["isParent"] = "true";
                                dt_new.Rows.Add(dr_new_channel);

                                //递归取栏目
                                GetColumnList((int)dr_site["id"], (int)dr_channel["id"], 0, ref dt_new);
                            }
                        }

                    }
                }
                string resultStr = "";
                resultStr = Json.Json.DataTableToJSON(dt_new, "dt");

                context.Response.Write(resultStr.Replace("}{", ","));
            }

        }
        //递归取栏目
        private void GetColumnList(int dr_site_id, int dr_channel_id, int Column_pId, ref DataTable dt_new)
        {
            BLL.article_category bll_column = new BLL.article_category();

            DataSet ds_column = bll_column.GetList(dr_site_id, 0, string.Format(" channel_id={0} and parent_id={1} ", dr_channel_id, Column_pId), "sort_id,id");
            if (ds_column != null && ds_column.Tables[0].Rows.Count > 0)
            {
                DataTable dt_column = ds_column.Tables[0];
                foreach (DataRow dr_column in dt_column.Rows)
                {
                    DataRow dr_new_column = dt_new.NewRow();
                    dr_new_column["id"] = dr_site_id.ToString() + "-" + dr_channel_id.ToString() + "-" + dr_column["id"].ToString();
                    if (Column_pId == 0)
                        dr_new_column["pId"] = dr_site_id.ToString() + "-" + dr_channel_id.ToString();
                    else
                        dr_new_column["pId"] = dr_site_id.ToString() + "-" + dr_channel_id.ToString() + "-" + Column_pId.ToString();

                    dr_new_column["open"] = "false";
                    dr_new_column["site_id"] = dr_site_id;
                    dr_new_column["channel_id"] = dr_channel_id;
                    dr_new_column["column_id"] = (int)dr_column["id"];
                    dr_new_column["name"] = dr_column["title"];
                    dr_new_column["sort_id"] = dr_column["sort_id"];
                    dr_new_column["isParent"] = "true";
                    dt_new.Rows.Add(dr_new_column);

                    //判断是否存在子栏目
                    if (bll_column.IsHasNode((int)dr_column["id"]))
                    {
                        //递归调用
                        GetColumnList(dr_site_id, dr_channel_id, (int)dr_column["id"], ref dt_new);
                    }
                }
            }
        }
        #endregion

        #region 获取栏目权限数据
        /// <summary>
        /// 获取栏目权限数据
        /// </summary>
        /// <param name="context"></param>
        private void GetColumnAuthority(HttpContext context)
        {
            string _type = "user";

            if (_type == "role")
            {
                int role_id = Utils.StrToInt(context.Request.QueryString["role_id"], 0);
                BLL.manager_role_value bll = new BLL.manager_role_value();
                DataSet ds = bll.GetList(string.Format(" role_id={0} ", role_id));
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    string ModuleStr = "";
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        ModuleStr += dr["nav_name"].ToString() + "&" + dr["action_type"].ToString() + "|";
                    }
                    ModuleStr = ModuleStr.TrimEnd();
                    context.Response.Write(ModuleStr);
                }
                else
                    context.Response.Write("");
            }
            else if (_type == "user")
            {
                int user_id = Utils.StrToInt(context.Request.QueryString["user_id"], 0);
                BLL.column_user_auth bll = new BLL.column_user_auth();
                if (bll.Exists(user_id))
                {
                    DataSet ds = bll.GetUserColumnList(user_id);
                    if (ds != null && ds.Tables[0].Rows.Count > 0)
                    {
                        string ModuleStr = "";
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            ModuleStr += dr["site_id"].ToString() + "&" + dr["channel_id"].ToString() + "&" + dr["column_id"].ToString() + "|";
                        }
                        ModuleStr = ModuleStr.TrimEnd('|');
                        context.Response.Write(ModuleStr);
                    }
                    else
                        context.Response.Write("");
                }
                else
                    context.Response.Write("");

            }

        }
        #endregion

        public bool IsReusable
        {
            get
            {
                return false;
            }
        }
    }
}