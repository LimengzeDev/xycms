using System;
namespace XYcms.Model
{
    /// <summary>
    /// 管理员扩展权限表
    /// </summary>
    [Serializable]
    public partial class manager_ext_auth
    {
        public manager_ext_auth()
        { }
        #region Model
        private Guid _id;
        private int _user_id;
        private int? _site_id;
        private string _zd_auth_type;
        private string _auth_ids;
        private DateTime _last_update_time = DateTime.Now;
        /// <summary>
        /// 
        /// </summary>
        public Guid id
        {
            set { _id = value; }
            get { return _id; }
        }
        /// <summary>
        /// 用户ID
        /// </summary>
        public int user_id
        {
            set { _user_id = value; }
            get { return _user_id; }
        }
        /// <summary>
        /// 站点ID(可以不用填，不一定用的上)
        /// </summary>
        public int? site_id
        {
            set { _site_id = value; }
            get { return _site_id; }
        }
        /// <summary>
        /// 权限类别
        /// </summary>
        public string zd_auth_type
        {
            set { _zd_auth_type = value; }
            get { return _zd_auth_type; }
        }
        /// <summary>
        /// 扩展权限ID，逗号分开
        /// </summary>
        public string auth_ids
        {
            set { _auth_ids = value; }
            get { return _auth_ids; }
        }
        /// <summary>
        /// 最后更新时间
        /// </summary>
        public DateTime last_update_time
        {
            set { _last_update_time = value; }
            get { return _last_update_time; }
        }
        #endregion Model

    }
}

