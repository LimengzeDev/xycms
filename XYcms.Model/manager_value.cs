using System;
namespace XYcms.Model
{
    /// <summary>
    /// 权限表
    /// </summary>
    [Serializable]
    public partial class manager_value
    {
        public manager_value()
        { }
        #region Model
        private Guid _id;
        private int _obj_id;
        private string _nav_name;
        private string _action_type;
        private int _channel_id;
        private int _site_id;
        private string _site_path;


        /// <summary>
        /// 自增ID
        /// </summary>
        public Guid id
        {
            set { _id = value; }
            get { return _id; }
        }
        /// <summary>
        /// 对象ID
        /// </summary>
        public int obj_id
        {
            set { _obj_id = value; }
            get { return _obj_id; }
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