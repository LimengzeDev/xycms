using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace XYcms.Model
{
    /// <summary>
    /// 管理角色权限表
    /// </summary>
    [Serializable]
    public partial class manager_user_value
    {
        public manager_user_value()
        { }
        #region Model
        private Guid _id;
        private int _user_id;
        private string _nav_name;
        private string _action_type;
        private int _channel_id;
        private int _site_id;
        private string _site_path;

        /// <summary>
        /// 标识ID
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
        /// 导航名称
        /// </summary>
        public string nav_name
        {
            set { _nav_name = value; }
            get { return _nav_name; }
        }
        /// <summary>
        /// 权限类型
        /// </summary>
        public string action_type
        {
            set { _action_type = value; }
            get { return _action_type; }
        }
        /// <summary>
        /// 频道ID
        /// </summary>
        public int channel_id
        {
            set { _channel_id = value; }
            get { return _channel_id; }
        }
        /// <summary>
        /// 站点ID
        /// </summary>
        public int site_id
        {
            set { _site_id = value; }
            get { return _site_id; }
        }
        /// <summary>
        /// 站点路径
        /// </summary>
        public string site_path
        {
            set { _site_path = value; }
            get { return _site_path; }
        }
        #endregion Model

    }
}
