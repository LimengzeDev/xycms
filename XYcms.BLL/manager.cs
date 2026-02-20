using System;
using System.Data;
using System.Collections.Generic;
using XYcms.Common;

namespace XYcms.BLL
{
    /// <summary>
    /// 管理员信息表
    /// </summary>
    public partial class manager
    {
        private readonly Model.sys_config sys_config = new BLL.sys_config().loadConfig(); //获得系统配置信息
        private readonly DAL.manager dal;
        public manager()
        {
            dal = new DAL.manager(sys_config.sysdatabaseprefix);
        }

        #region 基本方法=============================
        /// <summary>
        /// 是否存在该记录
        /// </summary>
        public bool Exists(int id)
        {
            return dal.Exists(id);
        }

        /// <summary>
        /// 查询用户名是否存在
        /// </summary>
        public bool Exists(string user_name)
        {
            return dal.Exists(user_name);
        }
        /// <summary>
        /// 检查是否有权限
        /// </summary>
        public bool Exists(int user_id, string nav_name, string action_type)
        {
            Model.manager model = dal.GetModel(user_id);
            if (model != null)
            {
                if (model.manager_user_values != null && model.manager_user_values.Count > 0)
                {
                    Model.manager_user_value modelt = model.manager_user_values.Find(p => p.nav_name == nav_name && p.action_type == action_type);
                    if (modelt != null)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// 根据用户名取得Salt
        /// </summary>
        public string GetSalt(string user_name)
        {
            return dal.GetSalt(user_name);
        }

        /// <summary>
        /// 增加一条数据
        /// </summary>
        public int Add(Model.manager model)
        {
            return dal.Add(model);
        }

        /// <summary>
        /// 更新一条数据
        /// </summary>
        public bool Update(Model.manager model)
        {
            return dal.Update(model);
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
        public Model.manager GetModel(int id)
        {
            return dal.GetModel(id);
        }

        /// <summary>
        /// 根据用户名密码返回一个实体
        /// </summary>
        public Model.manager GetModel(string user_name, string password)
        {
            return dal.GetModel(user_name, password);
        }

        /// <summary>
        /// 根据用户名返回一个实体
        /// </summary>
        public Model.manager GetModel(string user_name)
        {
            return dal.GetModel(user_name);
        }

        /// <summary>
        /// 根据用户名密码返回一个实体
        /// </summary>
        public Model.manager GetModel(string user_name, string password, bool is_encrypt)
        {
            //检查一下是否需要加密
            if (is_encrypt)
            {
                //先取得该用户的随机密钥
                string salt = dal.GetSalt(user_name);
                if (string.IsNullOrEmpty(salt))
                {
                    return null;
                }
                //把明文进行加密重新赋值
                password = DESEncrypt.Encrypt(password, salt);
            }
            return dal.GetModel(user_name, password);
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

        /// <summary>
        /// 获取用户拥有的站点数
        /// </summary>
        /// <param name="user_id"></param>
        public string GetSiteIds(int user_id)
        {
            return dal.GetSiteIds(user_id);
        }

        /// <summary>
        /// 获取用户拥有的所有频道
        /// </summary>
        /// <param name="user_id"></param>
        /// <param name="site_id">默认为0表示取所有站点</param>
        public string GetChannelIds(int user_id, int site_id = 0)
        {
            return dal.GetChannelIds(user_id, site_id);
        }

        /// <summary>
        /// 更新用户拥有的站点数
        /// </summary>
        /// <param name="user_id"></param>
        public void UpdateSiteIds(int user_id)
        {
            dal.UpdateSiteIds(user_id);
        }

        /// <summary>
        /// 打开/关闭栏目权限
        /// </summary>
        /// <param name="user_id">用户ID</param>
        /// <returns></returns>
        public bool SetColumnAuth(int user_id)
        {
            return dal.SetColumnAuth(user_id);
        }


        /// <summary>
        /// 获取用户拥有的所有权限
        /// </summary>
        /// <param name="user_id">用户ID</param>
        /// <returns></returns>
        public DataSet GetUserAllAuth(int user_id)
        {
            return dal.GetUserAllAuth(user_id);
        }

        /// <summary>
        /// 获取用户权限
        /// </summary>
        /// <param name="user_id">用户ID</param>
        /// <returns></returns>
        public DataSet GetUserAuth(int user_id)
        {
            return dal.GetUserAuth(user_id);
        }
        #endregion
    }
}