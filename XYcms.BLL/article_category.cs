using System;
using System.Data;
using System.Collections.Generic;
using XYcms.Common;
using System.Linq;

namespace XYcms.BLL
{
    /// <summary>
    /// 扩展属性表
    /// </summary>
    public partial class article_category
    {
        private readonly Model.sys_config sys_config = new BLL.sys_config().loadConfig(); //获得系统配置信息
        private readonly DAL.article_category dal;
        public article_category()
        {
            dal = new DAL.article_category(sys_config.sysdatabaseprefix);
        }

        #region 基本方法================================

        /// <summary>
        /// 是否存在该记录
        /// </summary>
        public bool Exists(int id)
        {
            return dal.Exists(id);
        }
        /// <summary>
        /// 是否存在该记录
        /// </summary>
        public bool Exists(int site_id, int id)
        {
            return dal.Exists(site_id, id);
        }

        /// <summary>
        /// 是否存在该记录
        /// </summary>
        public bool Exists(int site_id, string category_index)
        {
            return dal.Exists(site_id, category_index);
        }

        /// <summary>
        /// 返回类别名称
        /// </summary>
        public string GetTitle(int id)
        {
            return dal.GetTitle(id);
        }

        /// <summary>
        /// 返回类别名称
        /// </summary>
        public string GetTitle(int site_id, string category_index)
        {
            return dal.GetTitle(site_id, category_index);
        }

        /// <summary>
        /// 返回类别封面图
        /// </summary>
        public string GetImgURL(int id)
        {
            return dal.GetImgURL(id);
        }

        /// <summary>
        /// 返回类别封面图
        /// </summary>
        public string GetImgURL(int site_id, string category_index)
        {
            return dal.GetImgURL(site_id, category_index);
        }

        /// <summary>
        /// 增加一条数据
        /// </summary>
        public int Add(Model.article_category model)
        {
            return dal.Add(model);
        }

        /// <summary>
        /// 修改一列数据
        /// </summary>
        public void UpdateField(int id, string strValue)
        {
            dal.UpdateField(id, strValue);
        }

        /// <summary>
        /// 更新一条数据
        /// </summary>
        public bool Update(Model.article_category model)
        {
            return dal.Update(model);
        }

        /// <summary>
        /// 删除一条数据
        /// </summary>
        public void Delete(int id)
        {
            Model.article_category model = GetModel(id);

            string cover_url = "", content = "";
            if (model != null)
            {
                cover_url = model.img_url;//获取封面图片
                content = model.content; //获取信息内容
            }

            if (dal.Delete(id))
            {
                //删除封面图片
                if (!string.IsNullOrEmpty(cover_url))
                {
                    Utils.DeleteFile(cover_url);

                    //删除封面图片缩略图
                    string cover_url_name = cover_url.Split('/').Last();
                    string cover_url_thumb = cover_url.Replace(cover_url_name, "thumb_" + cover_url_name);//获取封面图片缩略图                                
                    if (!string.IsNullOrEmpty(cover_url_thumb))
                        Utils.DeleteFile(cover_url_thumb);

                }

                //删除内容图片
                if (!string.IsNullOrEmpty(content))
                    Utils.DeleteContentPic(content, "/upload");


                // 同时将软删除的文章也一起删除(实际就是全删)
                DAL.article _dalArticle = new DAL.article(sys_config.sysdatabaseprefix);
                DataSet ds = _dalArticle.GetList(0, $" category_id={id} ", "");
                if (ds != null)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        _dalArticle.Delete((int)dr["id"]);
                    }
                }
            }
        }

        /// <summary>
        /// 返回数据总数
        /// </summary>
        public int GetCount(string strWhere)
        {
            return dal.GetCount(strWhere);
        }

        /// <summary>
        /// 得到一个对象实体
        /// </summary>
        public Model.article_category GetModel(int id)
        {
            return dal.GetModel(id);
        }
        /// <summary>
        /// 得到一个对象实体
        /// </summary>
        public Model.article_category GetModel(int site_id, string category_index)
        {
            return dal.GetModel(site_id, category_index);
        }


        /// <summary>
        /// 得到一个对象实体
        /// </summary>
        public Model.article_category GetModel(int site_id, int id)
        {
            return dal.GetModel(site_id, id);
        }

        /// <summary>
        /// 取得该频道指定类别下的列表
        /// </summary>
        /// <param name="parent_id">父ID</param>
        /// <param name="channel_id">频道ID</param>
        /// <returns></returns>
        public DataTable GetChildList(int parent_id, int channel_id)
        {
            return dal.GetChildList(parent_id, channel_id);
        }

        /// <summary>
        /// 取得该频道指定类别下的列表
        /// </summary>
        /// <param name="parent_id"></param>
        /// <param name="channel_name"></param>
        /// <returns></returns>
        public DataTable GetChildList(int site_id, int parent_id, string channel_name, int Top = 0, string strWhere = "", string filedOrder = " sort_id,id ")
        {
            int channel_id = new BLL.channel().GetChannelId(site_id, channel_name);
            return dal.GetChildList(parent_id, channel_id, Top, strWhere, filedOrder);
        }
        /// <summary>
        /// 取得该频道指定类别下的列表
        /// </summary>
        /// <param name="parent_category_index">父栏目调用名</param>
        /// <param name="channel_name"></param>
        /// <returns></returns>
        public DataTable GetChildList(int site_id, string parent_category_index, string channel_name, int Top = 0, string strWhere = "", string filedOrder = " sort_id,id ")
        {
            int channel_id = new BLL.channel().GetChannelId(site_id, channel_name);
            int parent_id = GetParentIdByParentIndex(site_id, parent_category_index);
            return dal.GetChildList(parent_id, channel_id, Top, strWhere, filedOrder);
        }

        /// <summary>
        /// 取得该频道下所有类别列表
        /// </summary>
        /// <param name="parent_id">父ID</param>
        /// <param name="channel_id">频道ID</param>
        /// <returns>DataTable</returns>
        public DataTable GetList(int parent_id, int channel_id)
        {
            return dal.GetList(parent_id, channel_id);
        }
        /// <summary>
        /// 取得该站点下所有类别列表
        /// </summary>
        /// <param name="parent_id">父ID</param>
        /// <param name="site_id">站点ID</param>
        /// <returns>DataTable</returns>
        public DataTable GetAllList(int parent_id, int site_id)
        {
            return dal.GetAllList(parent_id, site_id);
        }
        /// <summary>
        /// 取得该站点下所有类别列表
        /// </summary>
        /// <param name="parent_id">父ID</param>
        /// <param name="site_id">站点ID</param>
        /// <returns>DataTable</returns>
        public DataTable GetAllList(int parent_id, int site_id, string strWhere)
        {
            return dal.GetAllList(parent_id, site_id, strWhere);
        }
        /// <summary>
        /// 取得该频道下所有类别列表
        /// </summary>
        /// <param name="parent_id">父ID</param>
        /// <param name="channel_id">频道ID</param>
        /// <returns>DataTable</returns>
        public DataTable GetList(string strWhere, int parent_id, int channel_id)
        {
            return dal.GetList(parent_id, channel_id, strWhere);
        }

        /// <summary>
        /// 取得该频道下所有类别列表
        /// </summary>
        /// <param name="site_id">站点ID</param>
        /// <param name="parent_id">父ID</param>
        /// <param name="channel_name">频道名称</param>
        /// <returns>DataTable</returns>
        public DataTable GetList(int site_id, int parent_id, string channel_name)
        {
            int channel_id = new BLL.channel().GetChannelId(site_id, channel_name);
            return dal.GetList(parent_id, channel_id);
        }

        /// <summary>
        /// 取得该频道下所有类别列表
        /// </summary>
        /// <param name="site_id">站点ID</param>
        /// <param name="parent_category_index">父栏目调用名</param>
        /// <param name="channel_name">频道名称</param>
        /// <returns>DataTable</returns>
        public DataTable GetList(int site_id, string parent_category_index, string channel_name)
        {
            int channel_id = new BLL.channel().GetChannelId(site_id, channel_name);
            int parent_id = GetParentIdByParentIndex(site_id, parent_category_index);
            return dal.GetList(parent_id, channel_id);
        }



        /// <summary>
        /// 取得该频道下所有类别列表
        /// </summary>
        /// <param name="parent_id">父ID</param>
        /// <param name="channel_name">频道名称</param>
        /// <returns>DataTable</returns>
        public DataTable GetList(string strWhere, int site_id, int parent_id, string channel_name)
        {
            int channel_id = new BLL.channel().GetChannelId(site_id, channel_name);
            return dal.GetList(parent_id, channel_id, strWhere);
        }

        /// <summary>
        /// 取得该频道下所有类别列表
        /// </summary>
        /// <param name="strWhere">条件</param>
        /// <param name="site_id">站点ID</param>
        /// <param name="parent_category_index">父栏目调用名</param>
        /// <param name="channel_name">频道名称</param>
        /// <returns>DataTable</returns>
        public DataTable GetList(string strWhere, int site_id, string parent_category_index, string channel_name)
        {
            int channel_id = new BLL.channel().GetChannelId(site_id, channel_name);
            int parent_id = GetParentIdByParentIndex(site_id, parent_category_index);
            return dal.GetList(parent_id, channel_id, strWhere);
        }

        /// <summary>
        /// 获得数据列表
        /// </summary>
        public DataSet GetList(int site_id, string strWhere)
        {
            return dal.GetList(site_id, strWhere);
        }

        /// <summary>
        /// 获得数据列表
        /// </summary>
        public DataSet GetList(string strWhere)
        {
            return dal.GetList(strWhere);
        }

        /// <summary>
        /// 获得前几行数据
        /// </summary>
        public DataSet GetList(int site_id, int Top, string strWhere, string filedOrder)
        {
            return dal.GetList(site_id, Top, strWhere, filedOrder);
        }
        /// <summary>
        /// 获得数据列表
        /// </summary>
        public DataSet GetList(int site_id, int Top, string channle_name, string strWhere, string filedOrder)
        {
            return dal.GetList(site_id, Top, channle_name, strWhere, filedOrder);
        }
        #endregion

        #region 扩展方法================================
        /// <summary>
        /// 取得父节点的ID
        /// </summary>
        /// <param name="id">当前栏目ID</param>
        /// <returns></returns>
        public int GetParentId(int id)
        {
            return dal.GetParentId(id);
        }

        /// <summary>
        /// 取得父节点的ID
        /// </summary>
        /// <param name="site_id">站点ID</param>
        /// <param name="category_index">当前栏目调用名</param>
        /// <returns></returns>
        public int GetParentId(int site_id, string category_index)
        {
            return dal.GetParentId(site_id, category_index);
        }

        /// <summary>
        /// 获得父节点ID（通过父栏目调用名）
        /// </summary>
        /// <param name="site_id">站点ID</param>
        /// <param name="parent_category_index">父栏目的调用名</param>
        /// <returns></returns>
        public int GetParentIdByParentIndex(int site_id, string parent_category_index)
        {
            return dal.GetParentIdByParentIndex(site_id, parent_category_index);
        }


        /// <summary>
        /// 设置/取消导航
        /// </summary>
        public bool SetNav(int id)
        {
            return dal.SetNav(id);
        }

        /// <summary>
        /// 启用/关闭审核
        /// </summary>
        public bool SetAudit(int id)
        {
            return dal.SetAudit(id);
        }

        /// <summary>
        /// 启用/关闭用户限制
        /// </summary>
        public bool SetLimit(int id)
        {
            return dal.SetLimit(id);
        }

        /// <summary>
        /// 启用/关闭单页内容
        /// </summary>
        public bool SetSPC(int id)
        {
            return dal.SetSPC(id);
        }

        /// <summary>
        /// 导入测试数据
        /// </summary>
        public bool ImportTestData(int site_id, int channel_id, int category_id, Dictionary<string, string> fields)
        {
            return dal.ImportTestData(site_id, channel_id, category_id, fields);
        }
        /// <summary>
        /// 验证节点是否被包含
        /// </summary>
        /// <param name="id">待查询的节点</param>
        /// <param name="parent_id">父节点</param>
        /// <returns></returns>
        public bool IsContainNode(int id, int parent_id)
        {
            return dal.IsContainNode(id, parent_id);
        }
        /// <summary>
        /// 验证节点是否有子节点
        /// </summary>
        /// <param name="id">待查询的节点</param>
        /// <returns></returns>
        public bool IsHasNode(int id)
        {
            return dal.IsHasNode(id);
        }

        /// <summary>
        /// 是否存在子栏目
        /// </summary>
        public bool IsHasNode(int id, string strWhere)
        {
            return dal.IsHasNode(id, strWhere);
        }

        /// <summary>
        /// 创建站点时，创建默认栏目
        /// </summary>
        public int add_default_category(Model.article_category model)
        {
            return dal.add_default_category(model);
        }
        #endregion
    }
}

