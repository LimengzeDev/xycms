using System;
using System.Collections.Generic;

namespace XYcms.Model
{
    /// <summary>
    /// 文章主实体类
    /// </summary>
    [Serializable]
    public partial class article
    {
        public article()
        { }
        #region Model
        private int _id;
        private int _site_id;
        private int _channel_id = 0;
        private int _category_id = 0;
        private string _call_index = string.Empty;
        private string _title;
        private string _link_url = string.Empty;
        private string _img_url = string.Empty;
        private string _seo_title = string.Empty;
        private string _seo_keywords = string.Empty;
        private string _seo_description = string.Empty;
        private string _tags = string.Empty;
        private string _zhaiyao = string.Empty;
        private string _content;
        private int _sort_id = 99;
        private int _click = 0;
        private int _status = 0;
        private int _is_msg = 0;
        private int _is_top = 0;
        private int _is_red = 0;
        private int _is_hot = 0;
        private int _is_slide = 0;
        private int _is_sys = 0;
        private int _user_id;
        private string _user_name;
        private DateTime _add_time = DateTime.Now;
        private DateTime? _update_time;
        private int _publish_type = 1;
        private string _color = string.Empty;
        private string _update_user_name = string.Empty;
        private int _update_user_id;
        private int _audit_user_id;
        private string _audit_user_name = string.Empty;
        private DateTime? _audit_time;
        private string _audit_comment = string.Empty;
        private int _vote_up = 0;//赞
        private int _vote_down = 0;//踩

        /// <summary>
        /// 文章发布类型：1原文2推送
        /// </summary>
        public int publish_type
        {
            set { _publish_type = value; }
            get { return _publish_type; }
        }

        /// <summary>
        /// 标题颜色
        /// </summary>
        public string color
        {
            set { _color = value; }
            get { return _color; }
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
        /// 类别ID
        /// </summary>
        public int category_id
        {
            set { _category_id = value; }
            get { return _category_id; }
        }
        /// <summary>
        /// 调用别名
        /// </summary>
        public string call_index
        {
            set { _call_index = value; }
            get { return _call_index; }
        }
        /// <summary>
        /// 标题
        /// </summary>
        public string title
        {
            set { _title = value; }
            get { return _title; }
        }
        /// <summary>
        /// 外部链接
        /// </summary>
        public string link_url
        {
            set { _link_url = value; }
            get { return _link_url; }
        }
        /// <summary>
        /// 图片地址
        /// </summary>
        public string img_url
        {
            set { _img_url = value; }
            get { return _img_url; }
        }
        /// <summary>
        /// SEO标题
        /// </summary>
        public string seo_title
        {
            set { _seo_title = value; }
            get { return _seo_title; }
        }
        /// <summary>
        /// SEO关健字
        /// </summary>
        public string seo_keywords
        {
            set { _seo_keywords = value; }
            get { return _seo_keywords; }
        }
        /// <summary>
        /// SEO描述
        /// </summary>
        public string seo_description
        {
            set { _seo_description = value; }
            get { return _seo_description; }
        }
        /// <summary>
        /// 标签（逗号分隔）
        /// </summary>
        public string tags
        {
            set { _tags = value; }
            get { return _tags; }
        }
        /// <summary>
        /// 内容摘要
        /// </summary>
        public string zhaiyao
        {
            set { _zhaiyao = value; }
            get { return _zhaiyao; }
        }
        /// <summary>
        /// 详细内容
        /// </summary>
        public string content
        {
            set { _content = value; }
            get { return _content; }
        }
        /// <summary>
        /// 排序
        /// </summary>
        public int sort_id
        {
            set { _sort_id = value; }
            get { return _sort_id; }
        }
        /// <summary>
        /// 浏览次数
        /// </summary>
        public int click
        {
            set { _click = value; }
            get { return _click; }
        }
        /// <summary>
        /// 状态：0正常（无需审核）1不显示3待审核4审核通过5审核不通过6退稿 2删除
        /// </summary>
        public int status
        {
            set { _status = value; }
            get { return _status; }
        }
        /// <summary>
        /// 是否允许评论
        /// </summary>
        public int is_msg
        {
            set { _is_msg = value; }
            get { return _is_msg; }
        }
        /// <summary>
        /// 是否置顶
        /// </summary>
        public int is_top
        {
            set { _is_top = value; }
            get { return _is_top; }
        }
        /// <summary>
        /// 是否推荐
        /// </summary>
        public int is_red
        {
            set { _is_red = value; }
            get { return _is_red; }
        }
        /// <summary>
        /// 是否热门
        /// </summary>
        public int is_hot
        {
            set { _is_hot = value; }
            get { return _is_hot; }
        }
        /// <summary>
        /// 是否幻灯片
        /// </summary>
        public int is_slide
        {
            set { _is_slide = value; }
            get { return _is_slide; }
        }
        /// <summary>
        /// 是否管理员发布0不是1是
        /// </summary>
        public int is_sys
        {
            set { _is_sys = value; }
            get { return _is_sys; }
        }
        /// <summary>
        /// 用户id
        /// </summary>
        public int user_id
        {
            set { _user_id = value; }
            get { return _user_id; }
        }
        /// <summary>
        /// 用户名
        /// </summary>
        public string user_name
        {
            set { _user_name = value; }
            get { return _user_name; }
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
        /// 修改时间
        /// </summary>
        public DateTime? update_time
        {
            set { _update_time = value; }
            get { return _update_time; }
        }

        /// <summary>
        /// 扩展字段字典
        /// </summary>
        private Dictionary<string, string> _fields;
        public Dictionary<string, string> fields
        {
            get { return _fields; }
            set { _fields = value; }
        }

        /// <summary>
        /// 图片相册
        /// </summary>
        private List<article_albums> _albums;
        public List<article_albums> albums
        {
            set { _albums = value; }
            get { return _albums; }
        }

        /// <summary>
        /// 内容附件
        /// </summary>
        private List<article_attach> _attach;
        public List<article_attach> attach
        {
            set { _attach = value; }
            get { return _attach; }
        }

        private List<user_group_price> _group_price;
        /// <summary>
        /// 会员组价格
        /// </summary>
        public List<user_group_price> group_price
        {
            set { _group_price = value; }
            get { return _group_price; }
        }

        /// <summary>
        /// 最后更新人
        /// </summary>
        public string update_user_name
        {
            set { _update_user_name = value; }
            get { return _update_user_name; }
        }
        /// <summary>
        /// 最后更新人
        /// </summary>
        public int update_user_id
        {
            set { _update_user_id = value; }
            get { return _update_user_id; }
        }
        /// <summary>
        /// 审核人
        /// </summary>
        public int audit_user_id
        {
            set { _audit_user_id = value; }
            get { return _audit_user_id; }
        }
        /// <summary>
        /// 审核人
        /// </summary>
        public string audit_user_name
        {
            set { _audit_user_name = value; }
            get { return _audit_user_name; }
        }
        /// <summary>
        /// 审核时间
        /// </summary>
        public DateTime? audit_time
        {
            set { _audit_time = value; }
            get { return _audit_time; }
        }
        /// <summary>
        /// 审核意见
        /// </summary>
        public string audit_comment
        {
            set { _audit_comment = value; }
            get { return _audit_comment; }
        }
        /// <summary>
        /// 赞
        /// </summary>
        public int vote_up
        {
            set { _vote_up = value; }
            get { return _vote_up; }
        }
        /// <summary>
        /// 踩
        /// </summary>
        public int vote_down
        {
            set { _vote_down = value; }
            get { return _vote_down; }
        }
        #endregion Model

    }
}