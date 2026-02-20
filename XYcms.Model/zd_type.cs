using System;
namespace XYcms.Model
{
    /// <summary>
    /// 字典类型表
    /// </summary>
    [Serializable]
    public partial class zd_type
    {
        public zd_type()
        { }
        #region Model
        private int _id;
        private string _type_name;
        private string _call_index;
        private int? _sort_id = 99;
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
        /// 字典类型名称
        /// </summary>
        public string type_name
        {
            set { _type_name = value; }
            get { return _type_name; }
        }
        /// <summary>
        /// 别名(默认name的全拼)
        /// </summary>
        public string call_index
        {
            set { _call_index = value; }
            get { return _call_index; }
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

