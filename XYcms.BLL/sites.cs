using System;
using System.IO;
using System.Data;
using System.Collections;
using System.Collections.Generic;
using XYcms.Common;
using System.Text.RegularExpressions;

namespace XYcms.BLL
{
    /// <summary>
    /// 站点管理
    /// </summary>
    public partial class sites
    {
        private readonly Model.sys_config sys_config = new BLL.sys_config().loadConfig(); //获得系统配置信息
        protected internal Model.sites config;//获得站点配置信息
        private readonly DAL.sites dal;
        public sites()
        {
            dal = new DAL.sites(sys_config.sysdatabaseprefix);
            config = GetModelCache(); //获得站点配置信息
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
        public bool ExistsDomain(string domain)
        {
            return dal.ExistsDomain(domain);
        }

        /// <summary>
        /// 查询生成目录名是否存在
        /// </summary>
        public bool Exists(int site_id, string build_path)
        {
            string webpath = "/";//网站安装目录，配置已弃用，这里直接用默认根目录，写死
            //与站点目录下的一级文件夹是否重名
            if (DirPathExists(webpath, build_path))
            {
                return true;
            }
            //与站点aspx目录下的一级文件夹是否重名
            if (DirPathExists(webpath + "/" + XYKeys.DIRECTORY_REWRITE_ASPX + "/", build_path))
            {
                return true;
            }
            //与频道名称是否重名
            if (new DAL.channel(sys_config.sysdatabaseprefix).Exists(site_id, build_path))
            {
                return true;
            }
            //与其它站点目录是否重名
            if (dal.Exists(build_path))
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// 增加一条数据
        /// </summary>
        public int Add(Model.sites model)
        {
            return dal.Add(model);
        }
        /// <summary>
        /// 生成默认频道与URL配置
        /// </summary>
        public int add_channel_url(int site_id)
        {
            return dal.add_channel_url(site_id);
        }
        /// <summary>
        /// 生成常用URL配置
        /// </summary>
        public int add_common_url(int site_id)
        {
            return dal.add_common_url(site_id);
        }
        /// <summary>
        /// 生成网站管理员账号
        /// </summary>
        public int create_site_account(int site_id)
        {
            return dal.create_site_account(site_id);
        }

        /// <summary>
        /// 配置网站管理员账号默认权限
        /// </summary>
        public int config_site_account_auth(int site_id)
        {
            return dal.config_site_account_auth(site_id);
        }


        /// <summary>
        /// 更新一条数据
        /// </summary>
        public bool Update(Model.sites model)
        {
            string old_build_path = dal.GetBuildPath(model.id);
            if (string.IsNullOrEmpty(old_build_path))
            {
                return false;
            }
            if (dal.Update(model, old_build_path))
            {
                if (old_build_path.ToLower() != model.build_path.ToLower())
                {
                    //更改频道分类对应的目录名称
                    Utils.MoveDirectory(model.webpath + XYKeys.DIRECTORY_REWRITE_ASPX + "/" + old_build_path,
                        model.webpath + XYKeys.DIRECTORY_REWRITE_ASPX + "/" + model.build_path);
                    Utils.MoveDirectory(model.webpath + XYKeys.DIRECTORY_REWRITE_HTML + "/" + old_build_path,
                        model.webpath + XYKeys.DIRECTORY_REWRITE_HTML + "/" + model.build_path);
                }
                return true;
            }
            return false;
        }

        /// <summary>
        /// 删除一条数据
        /// </summary>
        public bool Delete(int id)
        {
            return dal.Delete(id);
        }

        /// <summary>
        /// 得到一个对象实体
        /// </summary>
        public Model.sites GetModel(int id)
        {
            return dal.GetModel(id);
        }

        /// <summary>
        /// 根据域名得到一个对象实体
        /// </summary>
        public Model.sites GetModelByDomain(string domain)
        {
            return dal.GetModelByDomain(domain);
        }
        /// <summary>
        /// 得到一个对象实体
        /// </summary>
        public Model.sites GetModel(string build_path)
        {
            return dal.GetModel(build_path);
        }

        /// <summary>
        /// 得到一个对象实体
        /// </summary>
        public Model.sites GetModelCache(string domain)
        {
            Model.sites model = CacheHelper.Get<Model.sites>(XYKeys.CACHE_SITE_INFO_F(domain));
            if (model == null)
            {
                model = GetModelByDomain(domain);
                if (model != null)
                    CacheHelper.Insert(XYKeys.CACHE_SITE_INFO_F(domain), model);
            }
            return model;
        }
        /// <summary>
        /// 得到一个对象实体(默认根据当前域名获取)
        /// </summary>
        public Model.sites GetModelCache()
        {
            int site_id = Utils.ObjToInt(DESEncrypt.Decrypt(Utils.CookieGet(DESEncrypt.Encrypt("SiteId"))), 0);
            Model.sites model = CacheHelper.Get<Model.sites>(XYKeys.CACHE_SITE_INFO_F(site_id));
            if (model == null)
            {
                model = GetModel(site_id);
                if (model != null)
                    CacheHelper.Insert(XYKeys.CACHE_SITE_INFO_F(site_id), model);
            }
            return model;
        }
        /// <summary>
        /// 得到一个对象实体
        /// </summary>
        public Model.sites GetModelCache(int site_id)
        {
            Model.sites model = CacheHelper.Get<Model.sites>(XYKeys.CACHE_SITE_INFO_F(site_id));
            if (model == null)
            {
                model = GetModel(site_id);
                if (model != null)
                    CacheHelper.Insert(XYKeys.CACHE_SITE_INFO_F(site_id), model);
            }
            return model;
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
        public DataSet GetList(int pageSize, int pageIndex, string strWhere, string filedOrder, out int recordCount)
        {
            return dal.GetList(pageSize, pageIndex, strWhere, filedOrder, out recordCount);
        }
        #endregion

        #region 扩展方法================================
        /// <summary>
        /// 返回站点名称
        /// </summary>
        public string GetTitle(int id)
        {
            return dal.GetTitle(id);
        }

        /// <summary>
        /// 返回站点名称
        /// </summary>
        public string GetTitle(string build_path)
        {
            return dal.GetTitle(build_path);
        }

        /// <summary>
        /// 修改一列数据
        /// </summary>
        public bool UpdateField(int id, string strValue)
        {
            return dal.UpdateField(id, strValue);
        }

        /// <summary>
        /// 修改一列数据
        /// </summary>
        public bool UpdateField(string build_path, string strValue)
        {
            return dal.UpdateField(build_path, strValue);
        }

        /// <summary>
        /// 保存排序
        /// </summary>
        public bool UpdateSort(int id, int sort_id)
        {
            //取得站点的目录名
            string build_path = dal.GetBuildPath(id);
            if (build_path == string.Empty)
            {
                return false;
            }
            new BLL.navigation().UpdateField("channel_" + build_path, "sort_id=" + sort_id);
            dal.UpdateField(id, "sort_id=" + sort_id);
            return true;
        }

        /// <summary>
        /// 获得数据列表
        /// </summary>
        public List<Model.sites> GetModelList()
        {
            DataSet ds = dal.GetList(0, string.Empty, "sort_id asc,id desc");
            return DataTableToList(ds.Tables[0]);
        }
        #endregion

        #region 私有方法================================
        /// <summary>
        /// 获得数据列表
        /// </summary>
        private List<Model.sites> DataTableToList(DataTable dt)
        {
            List<Model.sites> modelList = new List<Model.sites>();
            int rowsCount = dt.Rows.Count;
            if (rowsCount > 0)
            {
                for (int n = 0; n < rowsCount; n++)
                {
                    modelList.Add(dal.DataRowToModel(dt.Rows[n]));
                }
            }
            return modelList;
        }

        /// <summary>
        /// 检查生成目录名与指定路径下的一级目录是否同名
        /// </summary>
        /// <param name="dirPath">指定的路径</param>
        /// <param name="build_path">生成目录名</param>
        /// <returns>bool</returns>
        private bool DirPathExists(string dirPath, string build_path)
        {
            DirectoryInfo dirInfo = new DirectoryInfo(Utils.GetMapPath(dirPath));
            foreach (DirectoryInfo dir in dirInfo.GetDirectories())
            {
                if (build_path.ToLower() == dir.Name.ToLower())
                {
                    return true;
                }
            }
            return false;
        }


        /// <summary>
        /// 上移
        /// </summary>
        public void MoveUp(int id)
        {
            dal.MoveUp(id);
        }

        /// <summary>
        /// 下移
        /// </summary>
        public void MoveDown(int id)
        {
            dal.MoveDown(id);
        }


        /// <summary>
        /// 过虑敏感词
        /// </summary>
        /// <param name="content">被过滤的内容</param>
        /// <param name="type">1文章2评论</param>
        /// <returns></returns>
        public string FilterSensitiveWords(Model.sites siteConfig, string content, string type)
        {
            return dal.FilterSensitiveWords(siteConfig, content, type);
        }
        #endregion
    }
}

