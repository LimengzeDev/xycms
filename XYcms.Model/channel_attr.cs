using System;
namespace XYcms.Model
{
    /// <summary>
    /// 频道属性表
    /// </summary>
    [Serializable]
    public partial class channel_attr
    {
        public channel_attr()
        { }
        #region Model
        private int _id;
        private int _site_id;
        private int _channel_id;
        private int _field_id;
        /// <summary>
        /// 自增ID
        /// </summary>
        public int id
        {
            set { _id = value; }
            get { return _id; }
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
        /// 频道ID
        /// </summary>
        public int channel_id
        {
            set { _channel_id = value; }
            get { return _channel_id; }
        }
        /// <summary>
        /// 字段ID
        /// </summary>
        public int field_id
        {
            set { _field_id = value; }
            get { return _field_id; }
        }
        #endregion Model

    }
}