using System;
using System.Collections.Generic;
using System.Text;
using System.Data;

namespace XYcms.Web.UI
{
    public partial class BasePage : System.Web.UI.Page
    {
        /// <summary>
        /// 是否存在子栏目
        /// </summary>
        /// <param name="category_id">类别ID</param>
        /// <returns>String</returns>
        protected bool IsHasNode(int category_id,string strWhere="")
        {
            BLL.article_category bll = new BLL.article_category();
            if (bll.IsHasNode(category_id, strWhere))
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// 返回当前类别名称
        /// </summary>
        /// <param name="category_id">类别ID</param>
        /// <returns>String</returns>
        protected string get_category_title(int category_id, string default_value = "")
        {
            BLL.article_category bll = new BLL.article_category();
            if (bll.Exists(category_id))
            {
                return bll.GetTitle(category_id);
            }
            return default_value;
        }

        /// <summary>
        /// 返回当前类别名称
        /// </summary>
        /// <param name="category_index">类别调用名</param>
        /// <returns>String</returns>
        protected string get_category_title(string category_index, string default_value = "")
        {
            BLL.article_category bll = new BLL.article_category();
            if (bll.Exists(site_id, category_index))
            {
                return bll.GetTitle(site_id, category_index);
            }
            return default_value;
        }

        /// <summary>
        /// 返回当前类别封面图路径
        /// </summary>
        /// <param name="category_id">类别ID</param>
        /// <returns>String</returns>
        protected string get_category_img_url(int category_id, string default_value="")
        {
            BLL.article_category bll = new BLL.article_category();
            if (bll.Exists(category_id))
            {
                return bll.GetImgURL(category_id);
            }
            return default_value;
        }

        /// <summary>
        /// 返回当前类别封面图路径
        /// </summary>
        /// <param name="category_index">类别调用名</param>
        /// <returns>String</returns>
        protected string get_category_img_url(string category_index, string default_value="")
        {
            BLL.article_category bll = new BLL.article_category();
            if (bll.Exists(site_id, category_index))
            {
                return bll.GetImgURL(site_id, category_index);
            }
            return default_value;
        }

        /// <summary>
        /// 返回类别一个实体类
        /// </summary>
        /// <param name="category_id">类别ID</param>
        /// <returns>Model.category</returns>
        protected Model.article_category get_category_model(int category_id)
        {
            return new BLL.article_category().GetModel(category_id);
        }

        /// <summary>
        /// 返回类别一个实体类
        /// </summary>
        /// <param name="category_index">类别调用名</param>
        /// <returns>Model.category</returns>
        protected Model.article_category get_category_model(string category_index)
        {
            return new BLL.article_category().GetModel(site_id, category_index);
        }

        /// <summary>
        /// 返回类别导航面包屑
        /// </summary>
        /// <param name="urlKey">URL重写Name</param>
        /// <param name="category_id">类别ID</param>
        /// <returns>String</returns>
        protected string get_category_menu(string urlKey, int category_id)
        {
            StringBuilder strTxt = new StringBuilder();
            if (category_id > 0)
            {
                LoopChannelMenu(strTxt, urlKey, category_id);
            }
            return strTxt.ToString();
        }

        /// <summary>
        /// 返回类别导航面包屑
        /// </summary>
        /// <param name="urlKey">URL重写Name</param>
        /// <param name="category_index">类别调用名</param>
        /// <returns>String</returns>
        protected string get_category_menu(string urlKey, string category_index)
        {
            StringBuilder strTxt = new StringBuilder();
            if (!string.IsNullOrWhiteSpace(category_index))
            {
                LoopChannelMenu(strTxt, urlKey, category_index);
            }
            return strTxt.ToString();
        }

        /// <summary>
        /// 返回类别列表
        /// </summary>
        /// <param name="channel_name">频道名称</param>
        /// <param name="parent_id">父类别ID</param>
        /// <returns>DataTable</returns>
        protected DataTable get_category_list(string channel_name, int parent_id)
        {
            return new BLL.article_category().GetList(site_id, parent_id, channel_name);
        }

        /// <summary>
        /// 返回类别列表
        /// </summary>
        /// <param name="channel_name">频道名称</param>
        /// <param name="parent_category_index">父栏目调用名</param>
        /// <returns>DataTable</returns>
        protected DataTable get_category_list(string channel_name, string parent_category_index)
        {
            return new BLL.article_category().GetList(site_id, parent_category_index, channel_name);
        }


        /// <summary>
        /// 返回类别列表
        /// </summary>
        /// <param name="strWhere">条件</param>
        /// <param name="parent_id">父ID</param>
        /// <param name="channel_name">频道名称</param>
        /// <returns>DataTable</returns>
        protected DataTable get_category_list(string strWhere, int parent_id, string channel_name)
        {
            return new BLL.article_category().GetList(strWhere, site_id, parent_id, channel_name);
        }


        /// <summary>
        /// 返回类别列表
        /// </summary>
        /// <param name="strWhere">条件</param>
        /// <param name="parent_category_index">父栏目调用名</param>
        /// <param name="channel_name">频道名称</param>
        /// <returns>DataTable</returns>
        protected DataTable get_category_list(string strWhere, string parent_category_index, string channel_name)
        {
            return new BLL.article_category().GetList(strWhere, site_id, parent_category_index, channel_name);
        }


        /// <summary>
        /// 返回指定类别下列表(一层)
        /// </summary>
        /// <param name="channel_name">频道名称</param>
        /// <param name="parent_id">父类别ID</param>
        /// <param name="Top">取前几条数据（可选）</param>
        /// <param name="strWhere">查询条件（可选）</param>
        /// <param name="filedOrder">排序（可选）</param>
        /// <returns>DataTable</returns>
        protected DataTable get_category_child_list(string channel_name, int parent_id, int Top = 0, string strWhere = "", string filedOrder = " sort_id,id ")
        {
            return new BLL.article_category().GetChildList(site_id, parent_id, channel_name, Top, strWhere, filedOrder);
        }

        /// <summary>
        /// 返回指定类别下列表(一层)
        /// </summary>
        /// <param name="channel_name">频道名称</param>
        /// <param name="parent_category_index">父栏目调用名</param>
        /// <param name="Top">取前几条数据（可选）</param>
        /// <param name="strWhere">查询 条件（可选）</param>
        /// <param name="filedOrder">排序（可选）</param>
        /// <returns>DataTable</returns>
        protected DataTable get_category_child_list(string channel_name, string parent_category_index, int Top = 0, string strWhere = "", string filedOrder = " sort_id,id ")
        {
            return new BLL.article_category().GetChildList(site_id, parent_category_index, channel_name, Top, strWhere, filedOrder);
        }

        #region 私有方法===========================================
        /// <summary>
        /// 递归找到父节点
        /// </summary>
        /// <param name="strTxt"></param>
        /// <param name="urlKey"></param>
        /// <param name="category_id">栏目ID</param>
        private void LoopChannelMenu(StringBuilder strTxt, string urlKey, int category_id)
        {
            BLL.article_category bll = new BLL.article_category();
            int parentId = bll.GetParentId(category_id);
            if (parentId > 0)
            {
                this.LoopChannelMenu(strTxt, urlKey, parentId);
            }
            strTxt.Append("&nbsp;&gt;&nbsp;<a href=\"" + linkurl(urlKey, category_id, 1) + "\">" + bll.GetTitle(category_id) + "</a>");
        }

        /// <summary>
        /// 递归找到父节点
        /// </summary>
        /// <param name="strTxt"></param>
        /// <param name="urlKey"></param>
        /// <param name="category_index">栏目调用名</param>
        private void LoopChannelMenu(StringBuilder strTxt, string urlKey, string category_index)
        {
            BLL.article_category bll = new BLL.article_category();
            int parentId = bll.GetParentId(site_id, category_index);
            int category_id = bll.GetModel(site_id, category_index).id;
            if (parentId > 0)
            {
                this.LoopChannelMenu(strTxt, urlKey, parentId);
            }
            strTxt.Append("&nbsp;&gt;&nbsp;<a href=\"" + linkurl(urlKey, category_id, 1) + "\">" + bll.GetTitle(site_id, category_index) + "</a>");
        }
        #endregion
    }
}
