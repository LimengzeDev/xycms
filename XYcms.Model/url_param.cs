using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace XYcms.Model
{
    /// <summary>
    /// URL配置参数
    /// </summary>
    [Serializable]
    public partial class url_param
    {
        public url_param()
        { }
        #region Model
        private int _id;
        private int? _site_id;
        private int? _channel_id;
        private int? _config_id;
        private string _path;
        private string _pattern;
        private string _querystring;
        /// <summary>
        /// 
        /// </summary>
        public int id
        {
            set { _id = value; }
            get { return _id; }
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
        /// url配置ID
        /// </summary>
        public int? config_id
        {
            set { _config_id = value; }
            get { return _config_id; }
        }
        /// <summary>
        /// 重写表达式
        /// </summary>
        public string path
        {
            set { _path = value; }
            get { return _path; }
        }
        /// <summary>
        /// 正式表达式
        /// </summary>
        public string pattern
        {
            set { _pattern = value; }
            get { return _pattern; }
        }
        /// <summary>
        /// 传输参数
        /// </summary>
        public string querystring
        {
            set { _querystring = value; }
            get { return _querystring; }
        }
        #endregion Model

    }
}