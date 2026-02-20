using System;
using System.Data;
using System.Collections.Generic;
using XYcms.Common;
using System.Data.SqlClient;
using System.Text;
using System.Linq;

namespace XYcms.BLL
{
    /// <summary>
    /// 文章内容
    /// </summary>
    public partial class article
    {
        private readonly Model.sys_config sys_config = new BLL.sys_config().loadConfig(); //获得系统配置信息
        protected internal Model.sites config = new BLL.sites().GetModelCache(); //获得站点配置信息
        private readonly DAL.article dal;

        public article()
        {
            dal = new DAL.article(sys_config.sysdatabaseprefix);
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
        public bool Exists(int site_id, string call_index)
        {
            return dal.Exists(site_id, call_index);
        }

        /// <summary>
        /// 增加一条数据
        /// </summary>
        public int Add(Model.article model)
        {
            return dal.Add(model);
        }

        /// <summary>
        /// 更新一条数据
        /// </summary>
        public bool Update(Model.article model)
        {
            return dal.Update(model);
        }

        /// <summary>
        /// 删除一条数据
        /// </summary>
        public bool Delete(int id)
        {
            //是否软删除
            if (config.is_soft_delete == 1)
            {
                dal.UpdateField(id, " status=2 ");
                //更新栏目文章数
                DAL.article_category _dalCate = new DAL.article_category(sys_config.sysdatabaseprefix);
                _dalCate.UpdateField(dal.GetModel(id).category_id, " num= (select count(*) from xy_article where xy_article.category_id=xy_article_category.id and xy_article.[status]<>2) ");
                return true;
            }
            else
            {
                bool result = false;
                Model.article model = GetModel(id);
                if (model != null)
                {
                    //string cover_url = dal.GetCover(id);//获取封面图片
                    //string content = dal.GetContent(id); //获取信息内容

                    string cover_url = model.img_url;//获取封面图片
                    string content = model.content; //获取信息内容

                    //删除文章，除封面相册和附件
                    result = dal.DeleteArticel(id);

                    //删除封面相册附件
                    if (result && config.is_delete_articewithimg == 1)
                    {
                        //只关联删除原文的文章附件图片,推送的文章不关联删除
                        if (model.publish_type == 1)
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
                                Utils.DeleteContentPic(content, config.webpath + config.filepath); 

                            //取得相册
                            article_albums bll_article_albums = new article_albums();
                            List<Model.article_albums> albumsList = bll_article_albums.GetList(id);
                            bll_article_albums.DeleteFile(albumsList); //删除相册

                            //取得附件
                            article_attach bll_article_attach = new article_attach();
                            List<Model.article_attach> attachList = bll_article_attach.GetList(id);
                            bll_article_attach.DeleteFile(attachList); //删除附件

                        }
                    }
                }
                return result;
            }
        }

        /// <summary>
        /// 得到一个对象实体
        /// </summary>
        public Model.article GetModel(int id)
        {
            return dal.GetModel(id);
        }

        /// <summary>
        /// 得到一个对象实体
        /// </summary>
        public Model.article GetModel(int site_id, string call_index)
        {
            return dal.GetModel(site_id, call_index);
        }

        /// <summary>
        /// 获得前几行数据
        /// </summary>
        public DataSet GetList(int Top, string strWhere, string filedOrder)
        {
            return dal.GetList(Top, strWhere, filedOrder);
        }

        /// <summary>
        /// 获得查询分页数据
        /// </summary>
        public DataSet GetList(int channel_id, int category_id, int pageSize, int pageIndex, string strWhere, string filedOrder, out int recordCount)
        {
            return dal.GetList(channel_id, category_id, pageSize, pageIndex, strWhere, filedOrder, out recordCount);
        }

        #endregion

        #region 扩展方法================================
        /// <summary>
        /// 是否存在标题
        /// </summary>
        public bool ExistsTitle(int site_id, string title)
        {
            return dal.ExistsTitle(site_id, title);
        }
        /// <summary>
        /// 是否存在标题
        /// </summary>
        public bool ExistsTitle(string title, int category_id)
        {
            return dal.ExistsTitle(title, category_id);
        }

        /// <summary>
        /// 返回信息标题
        /// </summary>
        public string GetTitle(int id)
        {
            return dal.GetTitle(id);
        }

        /// <summary>
        /// 获取阅读次数
        /// </summary>
        public int GetClick(int id)
        {
            return dal.GetClick(id);
        }

        /// <summary>
        /// 返回数据总数
        /// </summary>
        public int GetCount(string strWhere)
        {
            return dal.GetCount(strWhere);
        }

        /// <summary>
        /// 返回商品库存数量
        /// </summary>
        public int GetStockQuantity(int id)
        {
            return dal.GetStockQuantity(id);
        }

        /// <summary>
        /// 修改一列数据
        /// </summary>
        public void UpdateField(int id, string strValue)
        {
            dal.UpdateField(id, strValue);
        }
        /// <summary>
        /// 批量移动
        /// </summary>
        /// <param name="id">文章ID</param>
        /// <param name="strValue">目标类别ID</param>
        public void MoveArticle(int id, int toCateId)
        {
            dal.MoveArticle(id, toCateId);
        }
        /// <summary>
        /// 批量复制
        /// </summary>
        /// <param name="id">文章ID</param>
        /// <param name="strValue">目标类别ID</param>
        public void CopyArticle(int id, int toCateId)
        {
            dal.CopyArticle(id, toCateId);
        }
        #endregion

        #region 前台模板调用方法========================
        /// <summary>
        /// 根据视图显示前几条数据
        /// </summary>
        public DataSet GetList(int site_id, string channel_name, int Top, string strWhere, string filedOrder)
        {
            return dal.GetList(site_id, channel_name, Top, strWhere, filedOrder);
        }

        /// <summary>
        /// 根据视图显示前几条数据
        /// </summary>
        public DataSet GetList(int site_id, string channel_name, int category_id, int Top, string strWhere, string filedOrder)
        {
            return dal.GetList(site_id, channel_name, category_id, Top, strWhere, filedOrder);
        }
        /// <summary>
        /// 根据视图显示前几条数据
        /// </summary>
        /// <param name="site_id"></param>
        /// <param name="channel_name"></param>
        /// <param name="category_index">栏目调用名</param>
        /// <param name="Top"></param>
        /// <param name="strWhere"></param>
        /// <param name="filedOrder"></param>
        /// <returns></returns>
        public DataSet GetList(int site_id, string channel_name, string category_index, int Top, string strWhere, string filedOrder)
        {
            //int category_id = new BLL.article_category().GetModel(site_id, category_index).id;            
            Model.article_category model = new BLL.article_category().GetModel(site_id, category_index);
            if (model != null)
            {
                int category_id = model.id;
                return dal.GetList(site_id, channel_name, category_id, Top, strWhere, filedOrder);
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// 根据视图获得查询分页数据
        /// </summary>
        public DataSet GetList(int site_id, string channel_name, int category_id, int pageSize, int pageIndex, string strWhere, string filedOrder, out int recordCount)
        {
            return dal.GetList(site_id, channel_name, category_id, pageSize, pageIndex, strWhere, filedOrder, out recordCount);
        }

        /// <summary>
        /// 根据视图获得查询分页数据
        /// </summary>
        /// <param name="site_id"></param>
        /// <param name="channel_name"></param>
        /// <param name="category_id">栏目调用名</param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <param name="strWhere"></param>
        /// <param name="filedOrder"></param>
        /// <param name="recordCount"></param>
        /// <returns></returns>
        public DataSet GetList(int site_id, string channel_name, string category_index, int pageSize, int pageIndex, string strWhere, string filedOrder, out int recordCount)
        {
            //int category_id = new BLL.article_category().GetModel(site_id, category_index).id;            
            Model.article_category model = new BLL.article_category().GetModel(site_id, category_index);
            if (model != null)
            {
                int category_id = model.id;
                return dal.GetList(site_id, channel_name, category_id, pageSize, pageIndex, strWhere, filedOrder, out recordCount);
            }
            else
            {
                recordCount = 0;
                return null;
            }
        }

        /// <summary>
        /// 根据视图获取总记录数
        /// </summary>
        public int GetCount(int site_id, string channel_name, int category_id, string strWhere)
        {
            return dal.GetCount(site_id, channel_name, category_id, strWhere);
        }

        /// <summary>
        /// 根据视图获取总记录数
        /// </summary>
        /// <param name="site_id"></param>
        /// <param name="channel_name"></param>
        /// <param name="category_id">栏目调用名</param>
        /// <param name="strWhere"></param>
        /// <returns></returns>
        public int GetCount(int site_id, string channel_name, string category_index, string strWhere)
        {
            //int category_id = new BLL.article_category().GetModel(site_id, category_index).id;
            Model.article_category model = new BLL.article_category().GetModel(site_id, category_index);
            if (model != null)
            {
                int category_id = model.id;
                return dal.GetCount(site_id, channel_name, category_id, strWhere);
            }
            else
            {
                return 0;
            }
        }

        /// <summary>
        /// 获得关健字查询分页数据(搜索用到)
        /// </summary>
        public DataSet GetSearch(int site_id, string channel_name, int pageSize, int pageIndex, string strWhere, string filedOrder, out int recordCount)
        {
            return dal.GetSearch(site_id, channel_name, pageSize, pageIndex, strWhere, filedOrder, out recordCount);
        }
        #endregion

    }
}