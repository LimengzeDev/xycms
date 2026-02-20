using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace XYcms.Model
{
    /// <summary>
    /// URL配置
    /// </summary>
    [Serializable]
    public partial class url_config
    {
        public url_config()
        { }
        #region Model
        private int _id;
        private int _site_id;
        private int _channel_id;
        private string _name;
        private string _type;
        private string _page;
        private string _inherit;
        private string _templet;
        private int? _pagesize;
        private string _channel;
        private string _url_rewrite_str = string.Empty;
        private List<url_param> _url_param;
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
        /// 调用名称
        /// </summary>
        public string name
        {
            set { _name = value; }
            get { return _name; }
        }
        /// <summary>
        /// 页面类型
        /// </summary>
        public string type
        {
            set { _type = value; }
            get { return _type; }
        }
        /// <summary>
        /// 生成文件名
        /// </summary>
        public string page
        {
            set { _page = value; }
            get { return _page; }
        }
        /// <summary>
        /// 继承类名
        /// </summary>
        public string inherit
        {
            set { _inherit = value; }
            get { return _inherit; }
        }
        /// <summary>
        /// 模板文件名
        /// </summary>
        public string templet
        {
            set { _templet = value; }
            get { return _templet; }
        }
        /// <summary>
        /// 分页大小
        /// </summary>
        public int? pagesize
        {
            set { _pagesize = value; }
            get { return _pagesize; }
        }
        /// <summary>
        /// 频道名
        /// </summary>
        public string channel
        {
            set { _channel = value; }
            get { return _channel; }
        }
        /// <summary>
        /// URL重写表达式连接字符串，后台编辑用到
        /// </summary>
        public string url_rewrite_str
        {
            get { return _url_rewrite_str; }
            set { _url_rewrite_str = value; }
        }
        /// <summary>
        /// URL参数
        /// </summary>
        public List<url_param> url_param
        {
            set { _url_param = value; }
            get { return _url_param; }
        }
        #endregion Model

    }
}