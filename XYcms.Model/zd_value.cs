using System;
namespace XYcms.Model
{
    /// <summary>
    /// 字典信息表
    /// </summary>
    [Serializable]
    public partial class zd_value
    {
        public zd_value()
        { }
        #region Model
        private int _id;
        private int _type_id;
        private string _zd_name;
        private string _zd_code;
        private string _description;
        private string _parent_code;
        private int? _sort_id;
        private DateTime _add_time;
        private int _add_user_id;
        private DateTime? _last_update_time;
        private int? _last_update_user_id;
        /// <summary>
        /// 
        /// </summary>
        public int id
        {
            set { _id = value; }
            get { return _id; }
        }
        /// <summary>
        /// 类型id
        /// </summary>
        public int type_id
        {
            set { _type_id = value; }
            get { return _type_id; }
        }
        /// <summary>
        /// 字典名称
        /// </summary>
        public string zd_name
        {
            set { _zd_name = value; }
            get { return _zd_name; }
        }
        /// <summary>
        /// 字典自定义值
        /// </summary>
        public string zd_code
        {
            set { _zd_code = value; }
            get { return _zd_code; }
        }
        /// <summary>
        /// 字典描述
        /// </summary>
        public string description
        {
            set { _description = value; }
            get { return _description; }
        }
        /// <summary>
        /// 
        /// </summary>
        public string parent_code
        {
            set { _parent_code = value; }
            get { return _parent_code; }
        }
        /// <summary>
        /// 排序 id
        /// </summary>
        public int? sort_id
        {
            set { _sort_id = value; }
            get { return _sort_id; }
        }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime add_time
        {
            set { _add_time = value; }
            get { return _add_time; }
        }
        /// <summary>
        /// 创建人 id
        /// </summary>
        public int add_user_id
        {
            set { _add_user_id = value; }
            get { return _add_user_id; }
        }
        /// <summary>
        /// 最后修改时间
        /// </summary>
        public DateTime? last_update_time
        {
            set { _last_update_time = value; }
            get { return _last_update_time; }
        }
        /// <summary>
        /// 最后修改人 id
        /// </summary>
        public int? last_update_user_id
        {
            set { _last_update_user_id = value; }
            get { return _last_update_user_id; }
        }
        #endregion Model

    }
}

