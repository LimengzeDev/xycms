using System;
namespace XYcms.Model
{
    /// <summary>
    /// 微信公众平台账户
    /// </summary>
    [Serializable]
    public partial class weixin_account
    {
        public weixin_account()
        { }
        #region Model
        private int _id;
        private string _name;
        private string _originalid;
        private string _wxcode;
        private string _token;
        private string _appid;
        private string _appsecret;
        private int _is_push = 0;
        private int _sort_id = 99;
        private DateTime _add_time = DateTime.Now;
        private int _site_id;
        private string _access_token;
        private int _expires_in;
        private DateTime? _expires_time;
        private string _menus;

        /// <summary>
        /// 站点ID
        /// </summary>
        public int site_id
        {
            get { return _site_id; }
            set { _site_id = value; }
        }

        /// <summary>
        /// 自增ID
        /// </summary>
        public int id
        {
            set { _id = value; }
            get { return _id; }
        }
        /// <summary>
        /// 公众号名称
        /// </summary>
        public string name
        {
            set { _name = value; }
            get { return _name; }
        }
        /// <summary>
        /// 公众号原始ID
        /// </summary>
        public string originalid
        {
            set { _originalid = value; }
            get { return _originalid; }
        }
        /// <summary>
        /// 微信号
        /// </summary>
        public string wxcode
        {
            set { _wxcode = value; }
            get { return _wxcode; }
        }
        /// <summary>
        /// 令牌必须与微信平台对应
        /// </summary>
        public string token
        {
            set { _token = value; }
            get { return _token; }
        }
        /// <summary>
        /// appid(仅用于高级接口)
        /// </summary>
        public string appid
        {
            set { _appid = value; }
            get { return _appid; }
        }
        /// <summary>
        /// appsecret(仅用于高级接口)
        /// </summary>
        public string appsecret
        {
            set { _appsecret = value; }
            get { return _appsecret; }
        }
        /// <summary>
        /// 是否支持网站内容推送
        /// </summary>
        public int is_push
        {
            set { _is_push = value; }
            get { return _is_push; }
        }
        /// <summary>
        /// 排序号
        /// </summary>
        public int sort_id
        {
            set { _sort_id = value; }
            get { return _sort_id; }
        }
        /// <summary>
        /// 添加时间
        /// </summary>
        public DateTime add_time
        {
            set { _add_time = value; }
            get { return _add_time; }
        }

        /// <summary>
        /// 公众号的凭证
        /// </summary>
        public string access_token
        {
            set { _access_token = value; }
            get { return _access_token; }
        }
        /// <summary>
        /// 凭证有效时间(秒)
        /// </summary>
        public int expires_in
        {
            set { _expires_in = value; }
            get { return _expires_in; }
        }
        /// <summary>
        /// 凭证过期时间
        /// </summary>
        public DateTime? expires_time
        {
            set { _expires_time = value; }
            get { return _expires_time; }
        }
        /// <summary>
        /// 自定义菜单
        /// </summary>
        public string menus
        {
            set { _menus = value; }
            get { return _menus; }
        }
        #endregion Model

    }
}