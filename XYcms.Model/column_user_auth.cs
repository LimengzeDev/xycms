using System;
namespace XYcms.Model
{
    /// <summary>
    /// xy_column_user_auth:实体类(属性说明自动提取数据库字段的描述信息)
    /// </summary>
    [Serializable]
    public partial class column_user_auth
    {
        public column_user_auth()
        { }
        #region Model
        private Guid _id;
        private int? _user_id;
        private int? _site_id;
        private int? _channel_id;
        private string _column_ids;
        private DateTime? _last_update_time;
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
        public int? user_id
        {
            set { _user_id = value; }
            get { return _user_id; }
        }
        /// <summary>
        /// 站点ID
        /// </summary>
        public int? site_id
        {
            set { _site_id = value; }
            get { return _site_id; }
        }
        /// <summary>
        /// 频道ID
        /// </summary>
        public int? channel_id
        {
            set { _channel_id = value; }
            get { return _channel_id; }
        }
        /// <summary>
        /// 栏目ID，逗号分开
        /// </summary>
        public string column_ids
        {
            set { _column_ids = value; }
            get { return _column_ids; }
        } 
        /// <summary>
        /// 最后更新时间
        /// </summary>
        public DateTime? last_update_time
        {
            set { _last_update_time = value; }
            get { return _last_update_time; }
        }
        #endregion Model

    }
}