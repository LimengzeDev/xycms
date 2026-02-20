using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Web.UI.WebControls;

namespace XYcms.Common
{
    /// <summary>
    /// 常用数据
    /// </summary>
    public class CodeTable
    {
        #region 系统加密KEY
        /// <summary>
        /// 一般加密码（常用的普通加密）
        /// </summary>
        public const string EncryptKeyNormal = "XY&-cms";
        /// <summary>
        /// 一般加密（通常不用或很少用到）
        /// </summary>
        public const string EncryptKeyNormal2 = "xu1*Y-crns";
        /// <summary>
        /// 密码加密
        /// </summary>
        public const string EncryptKeyPwd = "xy@ocms#888~";
        /// <summary>
        /// 系统加密（针对配置类的信息加密）
        /// </summary>
        public const string EncryptKeySys = "Xue@Yun%|66";


        public const string EncryptKeyXYSys = "Xue@Yun%66";
        public const string EncryptKeyXYNormal = "taozhi";
        #endregion
        
        #region 学期名称
        /// <summary>
        /// 学期名称
        /// </summary>
        public enum TermName
        {
            /// <summary>
            /// 第一学期
            /// </summary> 
            [EnumDescription("第一学期")]
            FirstTerm = 1,
            /// <summary>
            /// 第二学期
            /// </summary>
            [EnumDescription("第二学期")]
            SecondTerm = 2
        }
        #endregion
         
        #region 消息优先级
        /// <summary>
        /// 消息优先级
        /// </summary>
        public enum MessageLevel
        {
            /// <summary>
            /// 普通
            /// </summary> 
            [EnumDescription("普通")]
            Normal = 1,
            /// <summary>
            /// 紧急
            /// </summary>
            [EnumDescription("紧急")]
            Fast = 2,
            /// <summary>
            /// 非常紧急
            /// </summary>
            [EnumDescription("非常紧急")]
            VeryFast = 3
        }
        #endregion 

        #region 文件类型
        /// <summary>
        /// 文件类型
        /// </summary>
        public enum FileType
        {
            /// <summary>
            /// 图片
            /// </summary> 
            [EnumDescription("images")]
            images = 1,
            /// <summary>
            /// flashs
            /// </summary>
            [EnumDescription("flashs")]
            flashs = 2,
            /// <summary>
            /// 文件
            /// </summary>
            [EnumDescription("files")]
            files = 3,
            /// <summary>
            /// 视频
            /// </summary>
            [EnumDescription("videos")]
            videos = 4,
            /// <summary>
            /// 音频
            /// </summary>
            [EnumDescription("audios")]
            audios = 5,
            /// <summary>
            /// 其它类型
            /// </summary>
            [EnumDescription("others")]
            others = 6
        }
        #endregion

        #region 文件大小单位
        /// <summary>
        /// 文件大小单位
        /// </summary>
        public enum FileUnit
        {
            /// <summary>
            /// B
            /// </summary> 
            [EnumDescription("B")]
            B = 1,
            /// <summary>
            /// KB
            /// </summary>
            [EnumDescription("KB")]
            KB = 2,
            /// <summary>
            /// MB
            /// </summary>
            [EnumDescription("MB")]
            MB = 3,
            /// <summary>
            /// GB
            /// </summary>
            [EnumDescription("GB")]
            GB = 4,
            /// <summary>
            /// TB
            /// </summary>
            [EnumDescription("TB")]
            TB = 5
        }
        #endregion

        #region 操作类型
        /// <summary>
        /// 操作类型
        /// </summary>
        public enum ActionType
        {
            /// <summary>
            /// 增加
            /// </summary> 
            [EnumDescription("增加")]
            Add = 1,
            /// <summary>
            /// 编辑
            /// </summary>
            [EnumDescription("编辑")]
            Edit = 2,
            /// <summary>
            /// 查看
            /// </summary>
            [EnumDescription("查看")]
            View = 3,
            /// <summary>
            /// 删除
            /// </summary>
            [EnumDescription("删除")]
            Delete = 4,
            /// <summary>
            /// 审核
            /// </summary>
            [EnumDescription("审核")]
            Audit = 5
        }
        #endregion

        #region 功能模块类型
        /// <summary>
        /// 功能模块类型
        /// </summary>
        public enum ModuleType
        {
            /// <summary>
            /// 管理后台菜单
            /// </summary> 
            [EnumDescription("管理后台菜单")]
            SystemMenu = 1,
            /// <summary>
            /// 县区引导菜单
            /// </summary>
            [EnumDescription("县区引导菜单")]
            WelcomeMenu = 2,
            /// <summary>
            /// 智慧校园引导菜单
            /// </summary>
            [EnumDescription("智慧校园引导菜单")]
            WelcomeSchoolMenu = 3
        }
        #endregion

        #region 管理员角色级别
        /// <summary>
        /// 管理员角色级别
        /// </summary>
        public enum AdminRoleLevel
        {
            /// <summary>
            /// 普通管理员
            /// </summary>
            [EnumDescription("普通管理员")]
            NormalAdmin = 0,
            /// <summary>
            /// 省级管理员
            /// </summary> 
            [EnumDescription("省级管理员")]
            ProvinceAdmin = 1,
            /// <summary>
            /// 市级管理员
            /// </summary>
            [EnumDescription("市级管理员")]
            CityAdmin = 2,
            /// <summary>
            /// 县级管理员
            /// </summary>
            [EnumDescription("县级管理员")]
            CountyAdmin = 3,
            /// <summary>
            /// 校级管理员
            /// </summary>
            [EnumDescription("校级管理员")]
            SchoolAdmin = 4,
            /// <summary>
            /// 教师
            /// </summary>
            [EnumDescription("教师级别")]
            Teacher = 6,
            /// <summary>
            /// 学生
            /// </summary>
            [EnumDescription("学生级别")]
            Students = 7,
            /// <summary>
            /// 家长
            /// </summary>
            [EnumDescription("家长级别")]
            Parents = 8,
            /// <summary>
            /// 其它
            /// </summary>
            [EnumDescription("其它角色")]
            Other = 9
        }
        #endregion
        
        #region 返回页面的类型===========================
        public static string GetPageTypeTxt(string type_name)
        {
            string result = "";
            switch (type_name)
            {
                case "index":
                    result = "首页";
                    break;
                case "channel":
                    result = "频道首页";
                    break;
                case "category":
                    result = "栏目页";
                    break;
                case "list":
                    result = "列表页";
                    break;
                case "detail":
                    result = "详细页";
                    break;
                case "plugin":
                    result = "插件页";
                    break;
                case "other":
                    result = "其它页";
                    break;
            }
            return result;
        }
        #endregion

        #region 返回页面继承类===========================
        public static string GetInherit(string page_type)
        {
            string result = "";
            switch (page_type)
            {
                case "index":
                    result = "XYcms.Web.UI.Page.index";
                    break;
                case "channel":
                    result = "XYcms.Web.UI.Page.article";
                    break;
                case "category":
                    result = "XYcms.Web.UI.Page.category";
                    break;
                case "list":
                    result = "XYcms.Web.UI.Page.article_list";
                    break;
                case "detail":
                    result = "XYcms.Web.UI.Page.article_show";
                    break;
            }
            return result;
        }
        #endregion
        
        #region 微信按钮类型===========================
        public static string WXButtonType(string button_type)
        {
            string result = "";
            switch (button_type)
            {
                case "点击推事件":
                    result = "click";
                    break;
                case "跳转URL":
                    result = "view";
                    break;
                case "扫码推事件":
                    result = "scancode_push";
                    break;
                case "扫码推事件且弹出“消息接收中”提示框":
                    result = "scancode_waitmsg";
                    break;
                case "弹出系统拍照发图":
                    result = "pic_sysphoto";
                    break;
                case "弹出微信相册发图器":
                    result = "pic_weixin";
                    break;
                case "弹出地理位置选择器":
                    result = "location_select";
                    break;
                case "下发消息（除文本消息）":
                    result = "media_id";
                    break;
                case "跳转图文消息URL":
                    result = "view_limited";
                    break;
            }
            return result;
        }
        #endregion


        #region 接口返回状态
        /// <summary>
        /// 接口返回状态
        /// </summary>
        public enum ResultCode
        {
            /// <summary>
            /// 成功
            /// </summary>
            [EnumDescription("成功")]
            Succeed = 200,

            /// <summary>
            /// 失败
            /// </summary>
            [EnumDescription("失败")]
            Failed = 400,

            /// <summary>
            /// 没有登录
            /// </summary>
            [EnumDescription("没有登录")]
            UnAuth = 401,

            /// <summary>
            /// 登录了，但没有权限访问
            /// </summary>
            [EnumDescription("无权限")]
            Forbidden = 403,

            /// <summary>
            /// 不存在
            /// </summary>
            [EnumDescription("不存在")]
            NotFound = 404,

            /// <summary>
            /// 错误
            /// </summary>
            [EnumDescription("错误")]
            Error = 500
        }
        #endregion


        /// <summary>
        /// 绑定下拉选项（绑定值为枚举值）
        /// </summary>
        /// <param name="ddlObject">下拉框</param>
        /// <param name="obj">CodeTable</param>
        public static void BindDropDownList(DropDownList ddlObject, Type obj)
        {
            ddlObject.DataSource = EnumDescription.GetFieldTexts(obj);
            ddlObject.DataValueField = "EnumValue";
            ddlObject.DataTextField = "EnumDisplayText";
            ddlObject.DataBind();
        }

        /// <summary>
        /// 绑定下拉选项（绑定值为枚举字段名）
        /// </summary>
        /// <param name="ddlObject">下拉框</param>
        /// <param name="obj">CodeTable</param>
        public static void BindDropDownListFieldName(DropDownList ddlObject, Type obj)
        {
            ddlObject.DataSource = EnumDescription.GetFieldTexts(obj);
            ddlObject.DataValueField = "FieldName";
            ddlObject.DataTextField = "EnumDisplayText";
            ddlObject.DataBind();
        }

        /// <summary>
        /// 获取临时目录
        /// </summary>
        /// <param name="columnPath">操作对象的机构路径</param>
        /// <param name="userName">当前操作的用户名</param>
        /// <param name="dirType">文件类型</param>
        /// <returns></returns>
        public static string GetDirectoryTemp(string columnPath, string userName, FileType fileType)
        {
            return string.Format("/temp/{0}/{1}/{2}/{3}/{4}/", columnPath.Replace('|', '/'), userName, fileType, DateTime.Now.ToString("yyyy"), DateTime.Now.ToString("MM"));
        }

        /// <summary>
        /// 获取正式目录
        /// </summary>
        /// <param name="columnPath">操作对象的机构路径</param>
        /// <param name="userName">当前操作的用户名</param>
        /// <param name="dirType">文件类型</param>
        /// <returns></returns>
        public static string GetDirectory(string columnPath, string userName, FileType fileType)
        {
            return string.Format("/userfiles/{0}/{1}/{2}/{3}/{4}/", columnPath.Replace('|', '/'), userName, fileType, DateTime.Now.ToString("yyyy"), DateTime.Now.ToString("MM"));
        }

        /*
         获取枚举字典的text：
            Enum.GetName(typeof(CodeTable.ModuleType), int.Parse(this.ddlModuleType.SelectedValue)));
        或
            EnumDescription.GetFieldText((CodeTable.AdminRoleLevel)Eval("ColumnDepth"))
         */
    }
}