using System;
namespace XYcms.Model
{
    /// <summary>
    /// xy_sys_sensitive:实体类(属性说明自动提取数据库字段的描述信息)
    /// </summary>
    [Serializable]
    public partial class sys_sensitive
    {
        public sys_sensitive()
        { }
        #region Model
        private Guid _id;
        private int? _sensitivetype;
        private string _sensitiveword;
        private DateTime? _updatetime = DateTime.Now;
        /// <summary>
        /// 
        /// </summary>
        public Guid Id
        {
            set { _id = value; }
            get { return _id; }
        }
        /// <summary>
        /// 敏感词类型：1暴恐2反动3色情4贪腐5民生99其它
        /// </summary>
        public int? SensitiveType
        {
            set { _sensitivetype = value; }
            get { return _sensitivetype; }
        }
        /// <summary>
        /// 
        /// </summary>
        public string SensitiveWord
        {
            set { _sensitiveword = value; }
            get { return _sensitiveword; }
        }
        /// <summary>
        /// 
        /// </summary>
        public DateTime? UpdateTime
        {
            set { _updatetime = value; }
            get { return _updatetime; }
        }
        #endregion Model

    }
}

