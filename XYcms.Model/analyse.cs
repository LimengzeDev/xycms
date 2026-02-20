using System;
namespace XYcms.Model
{
    /// <summary>
    /// analyse:实体类(属性说明自动提取数据库字段的描述信息)
    /// </summary>
    [Serializable]
    public partial class analyse
    {
        public analyse()
        { }
        #region Model
        private Guid _id;
        private int _site_id;
        private string _report_code;
        private string _report_name;
        private string _report_sql;
        private string _report_url;
        private DateTime _update_time = DateTime.Now;
        private int _update_user;
        private int? _sort_id = 99;
        /// <summary>
        /// 
        /// </summary>
        public Guid id
        {
            set { _id = value; }
            get { return _id; }
        }
        /// <summary>
        /// 站点
        /// </summary>
        public int site_id
        {
            set { _site_id = value; }
            get { return _site_id; }
        }
        /// <summary>
        /// 报表编号
        /// </summary>
        public string report_code
        {
            set { _report_code = value; }
            get { return _report_code; }
        }
        /// <summary>
        /// 报表名称
        /// </summary>
        public string report_name
        {
            set { _report_name = value; }
            get { return _report_name; }
        }
        /// <summary>
        /// 查询sql
        /// </summary>
        public string report_sql
        {
            set { _report_sql = value; }
            get { return _report_sql; }
        }
        /// <summary>
        /// 报表展示页面链接(html模板)
        /// </summary>
        public string report_url
        {
            set { _report_url = value; }
            get { return _report_url; }
        }
        /// <summary>
        /// 最后修改时间
        /// </summary>
        public DateTime update_time
        {
            set { _update_time = value; }
            get { return _update_time; }
        }
        /// <summary>
        /// 最后修改人
        /// </summary>
        public int update_user
        {
            set { _update_user = value; }
            get { return _update_user; }
        }
        /// <summary>
        /// 排序
        /// </summary>
        public int? sort_id
        {
            set { _sort_id = value; }
            get { return _sort_id; }
        }
        #endregion Model

    }
}

