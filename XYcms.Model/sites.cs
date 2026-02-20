using System;
namespace XYcms.Model
{
    /// <summary>
    /// 站点信息
    /// </summary>
    [Serializable]
    public partial class sites
    {
        public sites()
        { }
        #region Model
        private int _id;
        private string _title;
        private string _build_path = "";
        private string _templet_path = "";
        private string _domain = "";
        private string _name;
        private string _logo;
        private string _company;
        private string _address;
        private string _tel;
        private string _fax;
        private string _email;
        private string _crod;
        private string _copyright;
        private string _seo_title;
        private string _seo_keyword;
        private string _seo_description;
        private int _is_default = 0;
        private int _sort_id = 99;
        private int _parent_id;
        private string _site_path;
        private int _site_layer;
        private string _webpath;
        private string _webmanagepath;
        private int _staticstatus;
        private string _staticextension;
        private int _memberstatus;
        private int _commentstatus;
        private int _logstatus;
        private int _webstatus;
        private string _webclosereason;
        private string _webcountcode;
        private string _smsapiurl;
        private string _smsusername;
        private string _smspassword;
        private string _emailsmtp;
        private int _emailssl;
        private int _emailport;
        private string _emailfrom;
        private string _emailusername;
        private string _emailpassword;
        private string _emailnickname;
        private string _filepath;
        private int _filesave;
        private string _fileextension;
        private string _videoextension;
        private int _attachsize;
        private int _videosize;
        private int _imgsize;
        private int _imgmaxheight;
        private int _imgmaxwidth;
        private int _thumbnailheight;
        private int _thumbnailwidth;
        private int _watermarktype;
        private int _watermarkposition;
        private int _watermarkimgquality;
        private string _watermarkpic;
        private int _watermarktransparency;
        private string _watermarktext;
        private string _watermarkfont;
        private int _watermarkfontsize;
        private int _is_parent_data;

        private string _MaskWords;
        private string _MaskRang;
        private string _UseSystemMask;
        private int _is_Mask;

        private string _registercode;
        private string _AuthResult;

        private DateTime? _CreateTime;
        private int? _CreateUserId;
        private DateTime? _LastUpdateTime;
        private int? _LastUpdateUserId;

        private int _is_delete_articewithimg;

        private int _is_soft_delete;


        /// <summary>
        /// 自增ID
        /// </summary>
        public int id
        {
            set { _id = value; }
            get { return _id; }
        }
        /// <summary>
        /// 
        /// </summary>
        public string title
        {
            set { _title = value; }
            get { return _title; }
        }
        /// <summary>
        /// 生成目录名
        /// </summary>
        public string build_path
        {
            set { _build_path = value; }
            get { return _build_path; }
        }
        /// <summary>
        /// 模板目录名
        /// </summary>
        public string templet_path
        {
            set { _templet_path = value; }
            get { return _templet_path; }
        }
        /// <summary>
        /// 绑定域名
        /// </summary>
        public string domain
        {
            set { _domain = value; }
            get { return _domain; }
        }
        /// <summary>
        /// 网站名称
        /// </summary>
        public string name
        {
            set { _name = value; }
            get { return _name; }
        }
        /// <summary>
        /// 网站LOGO
        /// </summary>
        public string logo
        {
            set { _logo = value; }
            get { return _logo; }
        }
        /// <summary>
        /// 公司名称
        /// </summary>
        public string company
        {
            set { _company = value; }
            get { return _company; }
        }
        /// <summary>
        /// 通讯地址
        /// </summary>
        public string address
        {
            set { _address = value; }
            get { return _address; }
        }
        /// <summary>
        /// 联系电话
        /// </summary>
        public string tel
        {
            set { _tel = value; }
            get { return _tel; }
        }
        /// <summary>
        /// 传真号码
        /// </summary>
        public string fax
        {
            set { _fax = value; }
            get { return _fax; }
        }
        /// <summary>
        /// 电子邮箱
        /// </summary>
        public string email
        {
            set { _email = value; }
            get { return _email; }
        }
        /// <summary>
        /// 备案号
        /// </summary>
        public string crod
        {
            set { _crod = value; }
            get { return _crod; }
        }
        /// <summary>
        /// 版权信息
        /// </summary>
        public string copyright
        {
            set { _copyright = value; }
            get { return _copyright; }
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
        public string seo_keyword
        {
            set { _seo_keyword = value; }
            get { return _seo_keyword; }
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
        /// 是否默认
        /// </summary>
        public int is_default
        {
            set { _is_default = value; }
            get { return _is_default; }
        }
        /// <summary>
        /// 排序数字
        /// </summary>
        public int sort_id
        {
            set { _sort_id = value; }
            get { return _sort_id; }
        }
        /// <summary>
        /// 上级站点ID（默认0）
        /// </summary>
        public int parent_id
        {
            set { _parent_id = value; }
            get { return _parent_id; }
        }
        /// <summary>
        /// 站点路径
        /// </summary>
        public string site_path
        {
            set { _site_path = value; }
            get { return _site_path; }
        }
        /// <summary>
        /// 站点深度
        /// </summary>
        public int site_layer
        {
            set { _site_layer = value; }
            get { return _site_layer; }
        }
        /// <summary>
        /// 网站安装目录
        /// </summary>
        public string webpath
        {
            set { _webpath = value; }
            get { return _webpath; }
        }
        /// <summary>
        /// 后台管理目录
        /// </summary>
        public string webmanagepath
        {
            set { _webmanagepath = value; }
            get { return _webmanagepath; }
        }
        /// <summary>
        /// URL重写开关
        /// </summary>
        public int staticstatus
        {
            set { _staticstatus = value; }
            get { return _staticstatus; }
        }
        /// <summary>
        /// 静态URL后缀
        /// </summary>
        public string staticextension
        {
            set { _staticextension = value; }
            get { return _staticextension; }
        }
        /// <summary>
        /// 开启会员功能
        /// </summary>
        public int memberstatus
        {
            set { _memberstatus = value; }
            get { return _memberstatus; }
        }
        /// <summary>
        /// 开启评论审核
        ///
        /// </summary>
        public int commentstatus
        {
            set { _commentstatus = value; }
            get { return _commentstatus; }
        }
        /// <summary>
        /// 开启管理日志
        /// </summary>
        public int logstatus
        {
            set { _logstatus = value; }
            get { return _logstatus; }
        }
        /// <summary>
        /// 是否开启网站
        ///
        /// </summary>
        public int webstatus
        {
            set { _webstatus = value; }
            get { return _webstatus; }
        }
        /// <summary>
        /// 网站关闭原因
        ///
        /// </summary>
        public string webclosereason
        {
            set { _webclosereason = value; }
            get { return _webclosereason; }
        }
        /// <summary>
        /// 网站统计代码
        /// </summary>
        public string webcountcode
        {
            set { _webcountcode = value; }
            get { return _webcountcode; }
        }
        /// <summary>
        /// 短信API地址
        /// </summary>
        public string smsapiurl
        {
            set { _smsapiurl = value; }
            get { return _smsapiurl; }
        }
        /// <summary>
        /// 短信平台登录账户
        /// </summary>
        public string smsusername
        {
            set { _smsusername = value; }
            get { return _smsusername; }
        }
        /// <summary>
        /// 短信平台登录密码
        /// </summary>
        public string smspassword
        {
            set { _smspassword = value; }
            get { return _smspassword; }
        }
        /// <summary>
        /// SMTP服务器
        ///
        /// </summary>
        public string emailsmtp
        {
            set { _emailsmtp = value; }
            get { return _emailsmtp; }
        }
        /// <summary>
        /// SSL加密连接
        ///
        /// </summary>
        public int emailssl
        {
            set { _emailssl = value; }
            get { return _emailssl; }
        }
        /// <summary>
        /// SMTP端口
        /// </summary>
        public int emailport
        {
            set { _emailport = value; }
            get { return _emailport; }
        }
        /// <summary>
        /// 发件人地址
        /// </summary>
        public string emailfrom
        {
            set { _emailfrom = value; }
            get { return _emailfrom; }
        }
        /// <summary>
        /// 邮箱账号
        /// </summary>
        public string emailusername
        {
            set { _emailusername = value; }
            get { return _emailusername; }
        }
        /// <summary>
        /// 邮箱密码
        /// </summary>
        public string emailpassword
        {
            set { _emailpassword = value; }
            get { return _emailpassword; }
        }
        /// <summary>
        /// 发件人昵称
        ///
        /// </summary>
        public string emailnickname
        {
            set { _emailnickname = value; }
            get { return _emailnickname; }
        }
        /// <summary>
        /// 文件上传目录
        ///
        /// </summary>
        public string filepath
        {
            set { _filepath = value; }
            get { return _filepath; }
        }
        /// <summary>
        /// 文件保存方式
        /// </summary>
        public int filesave
        {
            set { _filesave = value; }
            get { return _filesave; }
        }
        /// <summary>
        /// 文件上传类型
        ///
        /// </summary>
        public string fileextension
        {
            set { _fileextension = value; }
            get { return _fileextension; }
        }
        /// <summary>
        /// 视频上传类型
        /// </summary>
        public string videoextension
        {
            set { _videoextension = value; }
            get { return _videoextension; }
        }
        /// <summary>
        /// 附件上传大小
        ///
        /// </summary>
        public int attachsize
        {
            set { _attachsize = value; }
            get { return _attachsize; }
        }
        /// <summary>
        /// 视频上传大小
        /// </summary>
        public int videosize
        {
            set { _videosize = value; }
            get { return _videosize; }
        }
        /// <summary>
        /// 图片上传大小
        /// </summary>
        public int imgsize
        {
            set { _imgsize = value; }
            get { return _imgsize; }
        }
        /// <summary>
        /// 图片最大尺寸(高)
        /// </summary>
        public int imgmaxheight
        {
            set { _imgmaxheight = value; }
            get { return _imgmaxheight; }
        }
        /// <summary>
        /// 图片最大尺寸(宽)
        /// </summary>
        public int imgmaxwidth
        {
            set { _imgmaxwidth = value; }
            get { return _imgmaxwidth; }
        }
        /// <summary>
        /// 缩略图生成尺寸(高)
        /// </summary>
        public int thumbnailheight
        {
            set { _thumbnailheight = value; }
            get { return _thumbnailheight; }
        }
        /// <summary>
        /// 缩略图生成尺寸(宽)
        /// </summary>
        public int thumbnailwidth
        {
            set { _thumbnailwidth = value; }
            get { return _thumbnailwidth; }
        }
        /// <summary>
        /// 图片水印类型
        ///
        /// </summary>
        public int watermarktype
        {
            set { _watermarktype = value; }
            get { return _watermarktype; }
        }
        /// <summary>
        /// 图片水印位置
        ///
        /// </summary>
        public int watermarkposition
        {
            set { _watermarkposition = value; }
            get { return _watermarkposition; }
        }
        /// <summary>
        /// 图片生成质量
        /// </summary>
        public int watermarkimgquality
        {
            set { _watermarkimgquality = value; }
            get { return _watermarkimgquality; }
        }
        /// <summary>
        /// 图片水印文件
        /// </summary>
        public string watermarkpic
        {
            set { _watermarkpic = value; }
            get { return _watermarkpic; }
        }
        /// <summary>
        /// 水印透明度
        ///
        /// </summary>
        public int watermarktransparency
        {
            set { _watermarktransparency = value; }
            get { return _watermarktransparency; }
        }
        /// <summary>
        /// 水印文字
        /// </summary>
        public string watermarktext
        {
            set { _watermarktext = value; }
            get { return _watermarktext; }
        }
        /// <summary>
        /// 文字字体
        ///
        /// </summary>
        public string watermarkfont
        {
            set { _watermarkfont = value; }
            get { return _watermarkfont; }
        }
        /// <summary>
        /// 文字大小
        /// </summary>
        public int watermarkfontsize
        {
            set { _watermarkfontsize = value; }
            get { return _watermarkfontsize; }
        }
        /// <summary>
        /// 是否取父级数据
        /// </summary>
        public int is_parent_data
        {
            set { _is_parent_data = value; }
            get { return _is_parent_data; }
        }


        /// <summary>
        /// 网站自定义敏感词(使用英文竖线 | 分隔)
        /// </summary>
        public string MaskWords
        {
            set { _MaskWords = value; }
            get { return _MaskWords; }
        }

        /// <summary>
        /// 敏感词作用范围(格式：1|2|3|4,1文章2评论等)
        /// </summary>
        public string MaskRang
        {
            set { _MaskRang = value; }
            get { return _MaskRang; }
        }

        /// <summary>
        /// 使用系统敏感词库(格式：1|2|3|4,1暴恐2反动等)
        /// </summary>
        public string UseSystemMask
        {
            set { _UseSystemMask = value; }
            get { return _UseSystemMask; }
        }

        /// <summary>
        /// 是否启用敏感词过滤(0不启用1启用)
        /// </summary>
        public int is_Mask
        {
            set { _is_Mask = value; }
            get { return _is_Mask; }
        }


        /// <summary>
        /// 注册码
        /// </summary>
        public string RegisterCode
        {
            set { _registercode = value; }
            get { return _registercode; }
        }

        /// <summary>
        /// 认证结果
        /// </summary>
        public string AuthResult
        {
            set { _AuthResult = value; }
            get { return _AuthResult; }
        }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? CreateTime
        {
            set { _CreateTime = value; }
            get { return _CreateTime; }
        }
        /// <summary>
        /// 创建人
        /// </summary>
        public int? CreateUserId
        {
            set { _CreateUserId = value; }
            get { return _CreateUserId; }
        }
        /// <summary>
        /// 最近修改时间
        /// </summary>
        public DateTime? LastUpdateTime
        {
            set { _LastUpdateTime = value; }
            get { return _LastUpdateTime; }
        }
        /// <summary>
        /// 最近修改人
        /// </summary>
        public int? LastUpdateUserId
        {
            set { _LastUpdateUserId = value; }
            get { return _LastUpdateUserId; }
        }

        /// <summary>
        /// 删除文章同时删除图片
        /// </summary>
        public int is_delete_articewithimg
        {
            set { _is_delete_articewithimg = value; }
            get { return _is_delete_articewithimg; }
        }

        /// <summary>
        /// 软删除文章
        /// </summary>
        public int is_soft_delete
        {
            set { _is_soft_delete = value; }
            get { return _is_soft_delete; }
        }
        #endregion Model

    }
}

