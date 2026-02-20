using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.SessionState;
using XYcms.Common;
using XYcms.Web.UI;

namespace XYcms.Web.tools
{
    /// <summary>
    /// submit_ajax 的摘要说明
    /// </summary>
    public class submit_ajax : IHttpHandler, IRequiresSessionState
    {
        //Model.siteconfig siteConfig = new BLL.siteconfig().loadConfig();
        Model.sites siteConfig = new BLL.sites().GetModelCache(); //系统配置信息
        Model.userconfig userConfig = new BLL.userconfig().loadConfig();

        public void ProcessRequest(HttpContext context)
        {
            //取得处事类型
            string action = XYRequest.GetQueryString("action");

            switch (action)
            {
                case "article"://获取文章
                    article(context);
                    break;
                case "article_list"://获取文章列表
                    article_list(context);
                    break;
                case "article_add"://提交文章
                    article_add(context);
                    break;
                case "comment_add": //提交评论
                    comment_add(context);
                    break;
                case "comment_list": //评论列表
                    comment_list(context);
                    break;
                case "article_msg_list"://获取文章消息列表(临时)
                    article_msg_list(context);
                    break;
                case "article_msg_read"://更新消息为已读(临时)
                    article_msg_read(context);
                    break;
                case "admin_login": //后台管理登录
                    admin_login(context);
                    break;
                case "admin_logout": //后台管理退出
                    admin_logout(context);
                    break;
                case "admin_check_login": //检查管理员是否登录
                    admin_check_login(context);
                    break;
                case "validate_username": //验证用户名
                    validate_username(context);
                    break;
                case "user_login": //用户登录
                    user_login(context);
                    break;
                case "user_check_login": //检查用户是否登录
                    user_check_login(context);
                    break;
                case "user_oauth_bind": //绑定第三方登录账户
                    user_oauth_bind(context);
                    break;
                case "user_oauth_register": //注册第三方登录账户
                    user_oauth_register(context);
                    break;
                case "user_register": //用户注册
                    user_register(context);
                    break;
                case "user_verify_smscode": //发送手机短信验证码
                    user_verify_smscode(context);
                    break;
                case "user_verify_email": //发送注册验证邮件
                    user_verify_email(context);
                    break;
                case "user_info_edit": //修改用户资料
                    user_info_edit(context);
                    break;
                case "user_avatar_crop": //确认裁剪用户头像
                    user_avatar_crop(context);
                    break;
                case "user_password_edit": //修改密码
                    user_password_edit(context);
                    break;
                case "user_getpassword": //用户取回密码
                    user_getpassword(context);
                    break;
                case "user_repassword": //用户重设密码
                    user_repassword(context);
                    break;
                case "user_invite_code": //申请邀请码
                    user_invite_code(context);
                    break;
                case "user_point_convert": //用户兑换积分
                    user_point_convert(context);
                    break;
                case "user_amount_recharge": //用户在线充值
                    user_amount_recharge(context);
                    break;
                case "user_message_add": //发布站内短消息
                    user_message_add(context);
                    break;
                case "user_point_delete": //删除用户积分明细
                    user_point_delete(context);
                    break;
                case "user_amount_delete": //删除用户收支明细
                    user_amount_delete(context);
                    break;
                case "user_recharge_delete": //删除用户充值记录
                    user_recharge_delete(context);
                    break;
                case "user_message_delete": //删除短信息
                    user_message_delete(context);
                    break;
                case "cart_goods_add": //加入结帐商品
                    cart_goods_add(context);
                    break;
                case "cart_goods_buy": //购物车结账商品
                    cart_goods_buy(context);
                    break;
                case "cart_goods_update": //购物车修改商品
                    cart_goods_update(context);
                    break;
                case "cart_goods_delete": //购物车删除商品
                    cart_goods_delete(context);
                    break;
                case "order_save": //保存购物订单
                    order_save(context);
                    break;
                case "order_cancel": //用户取消订单
                    order_cancel(context);
                    break;
                case "view_article_click": //统计及输出阅读次数
                    view_article_click(context);
                    break;
                case "view_comment_count": //输出评论总数
                    view_comment_count(context);
                    break;
                case "view_attach_count": //输出附件下载总数
                    view_attach_count(context);
                    break;
                case "view_cart_count": //输出当前购物车总数
                    view_cart_count(context);
                    break;
            }
        }

        #region 取得文章方法=============================
        private void article(HttpContext context)
        {
            DataResult result = new DataResult();
            result.code = (int)CodeTable.ResultCode.Succeed;
            result.msg = "";
            try
            {
                int id = XYRequest.GetQueryInt("id");

                Model.article model = new Model.article();
                BLL.article bll = new BLL.article();

                result.data = bll.GetModel(id);
            }
            catch (Exception ex)
            {
                result.code = (int)CodeTable.ResultCode.Error;
                result.msg = "发生错误：" + ex.Message;
            }
            context.Response.Write(JsonHelper.SerializeObject(result));

        }
        #endregion

        #region 取得文章列表方法=============================
        private void article_list(HttpContext context)
        {
            int column_id = XYRequest.GetQueryInt("column_id");
            int article_id = XYRequest.GetQueryInt("article_id");
            int page_index = XYRequest.GetQueryInt("page_index");
            int page_size = XYRequest.GetQueryInt("page_size");
            int totalcount;
            StringBuilder strTxt = new StringBuilder();

            if (article_id == 0 || page_size == 0)
            {
                context.Response.Write("获取失败，传输参数有误！");
                return;
            }

            BLL.article_comment bll = new BLL.article_comment();
            DataSet ds = bll.GetList(page_size, page_index, string.Format("is_lock=0 and article_id={0}", article_id.ToString()), "a.add_time asc", out totalcount);
            //如果记录存在
            if (ds.Tables[0].Rows.Count > 0)
            {
                strTxt.Append("[");
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    DataRow dr = ds.Tables[0].Rows[i];
                    strTxt.Append("{");
                    strTxt.Append("\"user_id\":" + dr["user_id"]);
                    strTxt.Append(",\"user_name\":\"" + dr["user_name"] + "\"");
                    if (Convert.ToInt32(dr["user_id"]) > 0)
                    {
                        Model.users userModel = new BLL.users().GetModel(Convert.ToInt32(dr["user_id"]));
                        if (userModel != null)
                        {
                            strTxt.Append(",\"avatar\":\"" + userModel.avatar + "\"");
                        }
                    }
                    strTxt.Append("");
                    strTxt.Append(",\"content\":\"" + Microsoft.JScript.GlobalObject.escape(dr["content"]) + "\"");
                    strTxt.Append(",\"add_time\":\"" + dr["add_time"] + "\"");
                    strTxt.Append(",\"is_reply\":" + dr["is_reply"]);
                    if (Convert.ToInt32(dr["is_reply"]) == 1)
                    {
                        strTxt.Append(",\"reply_content\":\"" + Microsoft.JScript.GlobalObject.escape(dr["reply_content"]) + "\"");
                        strTxt.Append(",\"reply_time\":\"" + dr["reply_time"] + "\"");
                    }
                    strTxt.Append("}");
                    //是否加逗号
                    if (i < ds.Tables[0].Rows.Count - 1)
                    {
                        strTxt.Append(",");
                    }

                }
                strTxt.Append("]");
            }
            context.Response.Write(strTxt.ToString());
        }
        #endregion

        #region 提交文章的处理方法===========================
        private void article_add(HttpContext context)
        {
            StringBuilder strTxt = new StringBuilder();
            BLL.sites bll_sites = new BLL.sites();


            //admin_login(context);

            //检查用户是否登录
            int user_id = 0;
            string user_name = "匿名用户";
            Model.manager userModel = new Web.UI.ManagePage().GetAdminInfo();
            if (userModel != null)
            {
                user_id = userModel.id;
                user_name = userModel.user_name;

                Model.article model = new Model.article();
                BLL.article bll = new BLL.article();

                model.site_id = XYRequest.GetFormInt("site_id");
                model.channel_id = XYRequest.GetFormInt("channel_id");
                model.category_id = XYRequest.GetFormInt("category_id");
                model.call_index = XYRequest.GetFormString("call_index");
                model.title = XYRequest.GetFormString("title");
                model.color = XYRequest.GetFormString("color");
                model.link_url = XYRequest.GetFormString("link_url");
                model.img_url = XYRequest.GetFormString("img_url");
                model.seo_title = XYRequest.GetFormString("seo_title");
                model.seo_keywords = XYRequest.GetFormString("seo_keywords");
                model.seo_description = XYRequest.GetFormString("seo_description");

                //内容摘要提取内容前255个字符
                if (string.IsNullOrEmpty(XYRequest.GetFormString("zhaiyao")))
                {
                    model.zhaiyao = Utils.DropHTML(XYRequest.GetFormString("content"), 255);
                }
                else
                {
                    model.zhaiyao = Utils.DropHTML(XYRequest.GetFormString("zhaiyao"), 255);
                }
                model.title = bll_sites.FilterSensitiveWords(siteConfig, model.title, "1");
                model.zhaiyao = bll_sites.FilterSensitiveWords(siteConfig, model.zhaiyao, "1");
                model.content = bll_sites.FilterSensitiveWords(siteConfig, XYRequest.GetFormString("content"), "1");

                model.sort_id = XYRequest.GetFormInt("sort_id", 99);
                model.click = XYRequest.GetFormInt("click");

                model.status = XYRequest.GetFormInt("status", 0);

                model.publish_type = XYRequest.GetFormInt("publish_type", 1);
                model.is_msg = XYRequest.GetFormInt("is_msg", 0);
                model.is_top = XYRequest.GetFormInt("is_top", 0);
                model.is_red = XYRequest.GetFormInt("is_red", 0);
                model.is_hot = XYRequest.GetFormInt("is_hot", 0);
                model.is_slide = XYRequest.GetFormInt("is_slide", 0);

                model.is_sys = 0; //管理员发布
                model.user_id = user_id; //获得当前登录用户Id
                model.user_name = user_name; //获得当前登录用户名
                model.add_time = Utils.StrToDateTime(XYRequest.GetFormString("add_time"));
                model.fields = SetFieldValues(model.channel_id); //扩展字段赋值

                if (model.site_id == 0 || model.channel_id == 0 || model.category_id == 0 || model.title == "")
                {
                    context.Response.Write("{\"status\": 0, \"msg\": \"对不起，参数错误！\"}");
                    return;
                }
                else if (bll.Add(model) > 0)
                {
                    //记录日志
                    new BLL.manager_log().Add(user_id, user_name, XYEnums.ActionEnum.Add.ToString(), "添加 channel_id：" + model.channel_id + "文章内容:" + model.title, model.site_id);
                    context.Response.Write("{\"status\": 1, \"msg\": \"提交成功！\"}");
                    return;
                }
            }
            else
            {
                context.Response.Write("{\"status\": 0, \"msg\": \"对不起，请登录后操作！\"}");
                return;
            }
            context.Response.Write("{\"status\": 0, \"msg\": \"对不起，保存过程中发生错误！\"}");
            return;
        }

        #region 扩展字段赋值=============================
        private Dictionary<string, string> SetFieldValues(int _channel_id)
        {
            DataTable dt = new BLL.attribute_field().GetList(_channel_id, "").Tables[0];
            Dictionary<string, string> dic = new Dictionary<string, string>();
            foreach (DataRow dr in dt.Rows)
            {
                //查找相应的控件
                switch (dr["control_type"].ToString())
                {
                    case "single-text": //单行文本
                        dic.Add(dr["name"].ToString(), "");
                        break;
                    case "multi-text": //多行文本
                        goto case "single-text";
                    case "editor": //编辑器
                        dic.Add(dr["name"].ToString(), "");
                        break;
                    case "images": //图片上传
                        goto case "single-text";
                    case "video": //视频上传
                        goto case "single-text";
                    case "number": //数字
                        goto case "single-text";
                    case "checkbox": //复选框
                        dic.Add(dr["name"].ToString(), "1");
                        break;
                    case "multi-radio": //多项单选
                        dic.Add(dr["name"].ToString(), "1");
                        break;
                    case "multi-checkbox": //多项多选
                        dic.Add(dr["name"].ToString(), "");
                        break;
                }
            }
            return dic;
        }
        #endregion

        #endregion

        #region 提交评论的处理方法===========================
        private void comment_add(HttpContext context)
        {
            StringBuilder strTxt = new StringBuilder();
            BLL.sites bll_sites = new BLL.sites();
            BLL.article_comment bll = new BLL.article_comment();
            Model.article_comment model = new Model.article_comment();

            string code = XYRequest.GetFormString("txtCode");
            int article_id = XYRequest.GetQueryInt("article_id");
            string _content = XYRequest.GetFormString("txtContent");
            int _site_id = XYRequest.GetQueryInt("site_id");
            //校检验证码
            string result = verify_code(context, code);
            if (result != "success")
            {
                context.Response.Write(result);
                return;
            }
            if (article_id == 0)
            {
                context.Response.Write("{\"status\": 0, \"msg\": \"对不起，参数传输有误！\"}");
                return;
            }
            if (string.IsNullOrEmpty(_content))
            {
                context.Response.Write("{\"status\": 0, \"msg\": \"对不起，请输入评论内容！\"}");
                return;
            }
            //检查该文章是否存在
            Model.article artModel = new BLL.article().GetModel(article_id);
            if (artModel == null)
            {
                context.Response.Write("{\"status\": 0, \"msg\": \"对不起，文章不存在或已删除！\"}");
                return;
            }
            //检查用户是否登录
            int user_id = 0;
            string user_name = "匿名用户";
            Model.users userModel = new Web.UI.BasePage().GetUserInfo();
            if (userModel != null)
            {
                user_id = userModel.id;
                user_name = userModel.user_name;
            }
            model.channel_id = artModel.channel_id;
            model.article_id = artModel.id;
            model.column_id = artModel.category_id;
            model.content = bll_sites.FilterSensitiveWords(siteConfig, Utils.ToHtml(_content), "2");
            model.user_id = user_id;
            model.user_name = user_name;
            model.user_ip = XYRequest.GetIP();
            model.is_lock = siteConfig.commentstatus; //审核开关
            model.add_time = DateTime.Now;
            model.is_reply = 0;
            model.site_id = _site_id;

            if (bll.Add(model) > 0)
            {
                context.Response.Write("{\"status\": 1, \"msg\": \"恭喜您，提交成功！\"}");
                return;
            }
            context.Response.Write("{\"status\": 0, \"msg\": \"对不起，保存过程中发生错误！\"}");
            return;
        }
        #endregion

        #region 取得评论列表方法=============================
        private void comment_list(HttpContext context)
        {
            int article_id = XYRequest.GetQueryInt("article_id");
            int page_index = XYRequest.GetQueryInt("page_index");
            int page_size = XYRequest.GetQueryInt("page_size");
            int totalcount;
            StringBuilder strTxt = new StringBuilder();

            if (article_id == 0 || page_size == 0)
            {
                context.Response.Write("获取失败，传输参数有误！");
                return;
            }

            BLL.article_comment bll = new BLL.article_comment();
            DataSet ds = bll.GetList(page_size, page_index, string.Format("is_lock=0 and article_id={0}", article_id.ToString()), "a.add_time asc", out totalcount);
            //如果记录存在
            if (ds.Tables[0].Rows.Count > 0)
            {
                strTxt.Append("[");
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    DataRow dr = ds.Tables[0].Rows[i];
                    strTxt.Append("{");
                    strTxt.Append("\"user_id\":" + dr["user_id"]);
                    strTxt.Append(",\"user_name\":\"" + dr["user_name"] + "\"");
                    if (Convert.ToInt32(dr["user_id"]) > 0)
                    {
                        Model.users userModel = new BLL.users().GetModel(Convert.ToInt32(dr["user_id"]));
                        if (userModel != null)
                        {
                            strTxt.Append(",\"avatar\":\"" + userModel.avatar + "\"");
                        }
                    }
                    strTxt.Append("");
                    strTxt.Append(",\"content\":\"" + Microsoft.JScript.GlobalObject.escape(dr["content"]) + "\"");
                    strTxt.Append(",\"add_time\":\"" + dr["add_time"] + "\"");
                    strTxt.Append(",\"is_reply\":" + dr["is_reply"]);
                    if (Convert.ToInt32(dr["is_reply"]) == 1)
                    {
                        strTxt.Append(",\"reply_content\":\"" + Microsoft.JScript.GlobalObject.escape(dr["reply_content"]) + "\"");
                        strTxt.Append(",\"reply_time\":\"" + dr["reply_time"] + "\"");
                    }
                    strTxt.Append("}");
                    //是否加逗号
                    if (i < ds.Tables[0].Rows.Count - 1)
                    {
                        strTxt.Append(",");
                    }

                }
                strTxt.Append("]");
            }
            context.Response.Write(strTxt.ToString());
        }
        #endregion

        #region 取得文章消息列表方法(临时)=============================
        private void article_msg_list(HttpContext context)
        {
            DataResultMore result = new DataResultMore();
            result.code = (int)CodeTable.ResultCode.Succeed;
            result.msg = "";
            try
            {
                //int id = XYRequest.GetQueryInt("id");

                BLL.user_message bll = new BLL.user_message();
                DataTable dt = bll.GetList(0, " ", "is_read,post_time desc").Tables[0];

                //dt.Select("type=1").CopyToDataTable();//此写法，select有数据时问题，无数据是会报错“ 数据源中没有 DataRow”
                result.data1 = dt.AsEnumerable().Where(i => i["type"].ToString() == "1").AsDataView().ToTable();
                result.data2 = dt.AsEnumerable().Where(i => i["type"].ToString() == "2").AsDataView().ToTable();
                result.data3 = dt.AsEnumerable().Where(i => i["type"].ToString() == "3").AsDataView().ToTable();
                result.data4 = dt.AsEnumerable().Where(i => i["type"].ToString() == "4").AsDataView().ToTable();
            }
            catch (Exception ex)
            {
                result.code = (int)CodeTable.ResultCode.Error;
                result.msg = "发生错误：" + ex.Message;
            }
            context.Response.Write(JsonHelper.SerializeObject(result));

        }
        #endregion

        #region 更新消息为已读(临时)=============================
        private void article_msg_read(HttpContext context)
        {
            DataResultMore result = new DataResultMore();
            result.code = (int)CodeTable.ResultCode.Succeed;
            result.msg = "";
            try
            {
                int id = XYRequest.GetFormInt("id");

                BLL.user_message bll = new BLL.user_message();
                Model.user_message model = new Model.user_message();
                model = bll.GetModel(id);
                if (model != null)
                {
                    model.is_read = 1;
                    model.read_time = DateTime.Now;
                    bll.Update(model);
                }
            }
            catch (Exception ex)
            {
                result.code = (int)CodeTable.ResultCode.Error;
                result.msg = "发生错误：" + ex.Message;
            }
            context.Response.Write(JsonHelper.SerializeObject(result));

        }
        #endregion

        #region 后台管理登录=====================================
        private void admin_login(HttpContext context)
        {
            string username = XYRequest.GetFormString("txtUserName").Trim();
            string password = XYRequest.GetFormString("txtPassword");
            string code = XYRequest.GetFormString("txtCode").Trim().ToLower();

            //检查验证码
            if (string.IsNullOrEmpty(code))
            {
                context.Response.Write("{\"status\": 0, \"msg\": \"温馨提示：请输入验证码！\"}");
                return;
            }
            if (code != context.Session[XYKeys.SESSION_CODE].ToString().ToLower())
            {
                context.Response.Write("{\"status\": 0, \"msg\": \"温馨提示：验证码错误！\"}");
                return;
            }

            //检查用户名密码
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                context.Response.Write("{\"status\": 0, \"msg\": \"温馨提示：请输入用户名或密码！\"}");
                return;
            }


            //判断登录错误次数
            if (context.Session["AdminLoginSun"] != null && Convert.ToInt32(context.Session["AdminLoginSun"]) > 5)
            {
                context.Response.Write("{\"status\": 0, \"msg\": \"温馨提示：错误超过5次，关闭浏览器重新登录！\"}");
                return;
            }

            BLL.manager bll = new BLL.manager();
            Model.manager model = bll.GetModel(username, password, true);
            if (model == null)
            {
                if (context.Session["AdminLoginSun"] == null)
                {
                    context.Session["AdminLoginSun"] = 1;
                }
                else
                {
                    context.Session["AdminLoginSun"] = Convert.ToInt32(context.Session["AdminLoginSun"]) + 1;
                }
                //判断登录错误次数
                if (context.Session["AdminLoginSun"] != null && Convert.ToInt32(context.Session["AdminLoginSun"]) > 5)
                {
                    context.Response.Write("{\"status\": 0, \"msg\": \"温馨提示：错误超过5次，关闭浏览器重新登录！\"}");
                }
                else
                {
                    context.Response.Write("{\"status\": 0, \"msg\": \"温馨提示：用户名或密码有误，请重试！\"}");
                }
                return;
            }





            //域名
            BLL.sites bll_sites = new BLL.sites();
            string _domain = context.Request.Url.Authority.ToLower();
            Model.sites siteConfig = bll_sites.GetModelByDomain(_domain);

            //用户所在的站点不包括当前域名所属站点时，禁止登录
            if (model.site_ids != "0" && !model.site_ids.Contains(siteConfig.id.ToString()))
            {
                context.Response.Write("{\"status\": 0, \"msg\": \"温馨提示：用户名不存在，请重试！\"}");
                return;
            }

            //用户session
            context.Session[XYKeys.SESSION_ADMIN_INFO] = model;
            context.Session.Timeout = 480;


            #region 远程认证LicenseKey
            /*
            try
            {
                //读取系统配置
                bool _isNeedAuth = false;//是否需要认证
                string _authResult = "";//本地认证结果
                if (siteConfig != null)
                {
                    if (string.IsNullOrWhiteSpace(siteConfig.AuthResult))
                        _isNeedAuth = true;
                    else
                    {
                        _authResult = DESEncrypt.Decrypt(siteConfig.AuthResult, CodeTable.EncryptKeyXYSys);
                        if (string.IsNullOrWhiteSpace(_authResult))
                            _isNeedAuth = true;
                        else
                        {
                            JavaScriptSerializer js = new JavaScriptSerializer();
                            Model.AuthResult model_AR = js.Deserialize<Model.AuthResult>(_authResult);
                            //检查认证下次时间
                            if (DateTime.Now > model_AR.NextAuthTime)
                            {
                                _isNeedAuth = true;
                            }
                        }
                    }
                }
                else
                {
                    //未找到授权配置
                    throw new Exception("配置信息不存在或错误");
                }

                //验证授权码
                try
                {
                    if (siteConfig.RegisterCode.Length == 80)
                    {
                        DESEncrypt.Decrypt(siteConfig.RegisterCode, CodeTable.EncryptKeyXYSys + "*" + CodeTable.EncryptKeyXYNormal);
                    }
                    else
                    {
                        throw new Exception("授权码不合法！");
                    }
                }
                catch
                {
                    throw new Exception("授权码不合法！");
                }

                //认证LicenseKey
                if (_isNeedAuth)
                {
                    string _returnStr = "";//认证返回的结果

                    RequestHelper request = new RequestHelper();
                    string _postUrl = "http://api.jxncxy.com/api/auth.ashx";
                    string _postData = string.Format("action=AuthLicense&DomainName={0}&LicenseKey={1}&UserIP={2}&UserName={3}&Remarks={4}", DESEncrypt.Encrypt(_domain, CodeTable.EncryptKeyXYSys), siteConfig.RegisterCode, context.Request.UserHostAddress, model.user_name, "");
                    _returnStr = request.RequestWithPost(_postUrl, _postData);

                    siteConfig.AuthResult = _returnStr;
                    bll_sites.Update(siteConfig);//更新验证结果
                }

                //系统状态：正常，停用，维护
                _authResult = DESEncrypt.Decrypt(siteConfig.AuthResult, CodeTable.EncryptKeyXYSys);
                if (!string.IsNullOrWhiteSpace(_authResult))
                {
                    JavaScriptSerializer js = new JavaScriptSerializer();
                    Model.AuthResult model_AR = js.Deserialize<Model.AuthResult>(_authResult);

                    switch (model_AR.status)
                    {
                        case "1":
                            //正常
                            break;
                        case "2":
                            //停用
                            throw new Exception("已暂停服务");
                            break;
                        case "3":
                            //维护
                            throw new Exception(model_AR.Remarks);
                            break;
                        default:
                            //认证错误
                            throw new Exception(model_AR.msg);
                            break;
                    }
                }
                else
                {
                    throw new Exception("获取LicenseKey认证失败");
                }
            }
            catch (Exception ex)
            {
                context.Response.Write("{\"status\": 0, \"msg\": \"登录错误：" + ex.Message + "！\"}");
                context.Response.End();
            }
            */
            #endregion

            //写入登录日志
            //Model.siteconfig siteConfig = new BLL.siteconfig().loadConfig();
            //Model.sites siteConfig = new BLL.sites().GetModelCache(); //获得站点配置信息
            if (siteConfig.logstatus > 0)
            {
                context.Session["AdminLoginSun"] = null;
                new BLL.manager_log().Add(model.id, model.user_name, XYEnums.ActionEnum.Login.ToString(), "用户登录", siteConfig.id);
            }

            //写入Cookies
            int expires = 480;//过期时间，分钟
            Utils.CookieWrite("RememberName", "XYcms", DESEncrypt.Encrypt(model.user_name), expires);
            Utils.CookieWrite("UserName", "XYcms", DESEncrypt.Encrypt(model.user_name), expires);
            Utils.CookieWrite("UserId", "XYcms", DESEncrypt.Encrypt(model.id.ToString()), expires);
            Utils.CookieWrite("UserSiteIds", "XYcms", DESEncrypt.Encrypt(model.site_ids), expires);




            //获得用户信息：是否设置栏目权限及具体的栏目权限
            string user_enabled_column_auth = "0";  //当前用户是否开启栏目权限
            string user_column_auth = "0";  //当前用户的栏目(拥有的所有栏目权限)，逗号分开
            string user_column_limit = "0";//当前用户的栏目(启用用户限制的栏目)，逗号分开
            string user_column_limit_no = "0";//当前用户的栏目(未启用用户限制的栏目)，逗号分开

            user_enabled_column_auth = model.is_enabled_column_auth.ToString();
            if (model.is_enabled_column_auth == 1)
            {
                BLL.column_user_auth bll_column_user_auth = new BLL.column_user_auth();
                Model.column_user_auth model_column_user_auth = bll_column_user_auth.GetModel(model.id);
                if (model_column_user_auth != null && !string.IsNullOrWhiteSpace(model_column_user_auth.column_ids))
                    user_column_auth = model_column_user_auth.column_ids;

                BLL.article_category bll_cate = new BLL.article_category();
                DataSet ds = bll_cate.GetList(string.Format(" id in ({0}) ", user_column_auth));

                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        if (dr["is_limit_user"].ToString() == "1")
                        {
                            user_column_limit += dr["id"].ToString() + ",";
                        }
                        else if (dr["is_limit_user"].ToString() == "0")
                        {
                            user_column_limit_no += dr["id"].ToString() + ",";
                        }
                    }
                    user_column_limit = user_column_limit.TrimEnd(',');
                    user_column_limit_no = user_column_limit_no.TrimEnd(',');
                }
            }

            Utils.CookieWrite("user_enabled_column_auth", "XYcms", DESEncrypt.Encrypt(user_enabled_column_auth), expires);
            Utils.CookieWrite("user_column_auth", "XYcms", DESEncrypt.Encrypt(user_column_auth), expires);
            Utils.CookieWrite("user_column_limit", "XYcms", DESEncrypt.Encrypt(user_column_limit), expires);
            Utils.CookieWrite("user_column_limit_no", "XYcms", DESEncrypt.Encrypt(user_column_limit_no), expires);

            context.Response.Write("{\"status\": 1, \"msg\": \"登录成功！\"}");
        }
        #endregion

        #region 后台管理退出=====================================
        private void admin_logout(HttpContext context)
        {
            if (string.IsNullOrWhiteSpace(Utils.CookieGet("UserName", "XYcms")))
            {
                //写入日志(后台日志出现"匿名",不合适)
                //new BLL.manager_log().Add(0, "匿名", XYEnums.ActionEnum.Logout.ToString(), "登录前清除本地数据", siteConfig.id);
            }

            //更新一下站点信息缓存
            CacheHelper.Remove(XYKeys.CACHE_SITE_INFO_F(siteConfig.id));

            //清除Session
            context.Session[XYKeys.SESSION_ADMIN_INFO] = null;
            context.Session.Clear();
            context.Session.Abandon();

            //清除cookie
            HttpCookie aCookie;
            string cookieName;
            int limit = context.Request.Cookies.Count;
            for (int i = 0; i < limit; i++)
            {
                cookieName = context.Request.Cookies[i].Name;
                //article_list_view（内容显示方式）、article_page_size（文章列表每页显示条数）的cookie不清除
                if (cookieName != "article_list_view" && cookieName != "article_page_size")
                {
                    aCookie = new HttpCookie(cookieName);
                    aCookie.Value = "";
                    aCookie.Expires = DateTime.Now.AddDays(-1);
                    context.Response.Cookies.Add(aCookie);
                }
            }
        }
        #endregion

        #region 检查管理员是否登录=============================
        private void admin_check_login(HttpContext context)
        {
            //检查用户是否登录
            Model.manager model = new ManagePage().GetAdminInfo();
            if (model == null)
            {
                context.Response.Write("{\"status\":0, \"username\":\"匿名用户\"}");
                return;
            }
            context.Response.Write("{\"status\":1, \"username\":\"" + model.user_name + "\"}");
        }
        #endregion

        #region 验证用户名是否可用===========================
        private void validate_username(HttpContext context)
        {
            string username = XYRequest.GetString("param");
            //如果为Null，退出
            if (string.IsNullOrEmpty(username))
            {
                context.Response.Write("{ \"info\":\"用户名不可为空\", \"status\":\"n\" }");
                return;
            }
            //过滤注册用户名字符
            string[] strArray = userConfig.regkeywords.Split(',');
            foreach (string s in strArray)
            {
                if (s.ToLower() == username.ToLower())
                {
                    context.Response.Write("{ \"info\":\"该用户名不可用\", \"status\":\"n\" }");
                    return;
                }
            }
            BLL.users bll = new BLL.users();
            //查询数据库
            if (!bll.Exists(username.Trim()))
            {
                context.Response.Write("{ \"info\":\"该用户名可用\", \"status\":\"y\" }");
                return;
            }
            context.Response.Write("{ \"info\":\"该用户名已被注册\", \"status\":\"n\" }");
            return;
        }
        #endregion

        #region 用户登录=====================================
        private void user_login(HttpContext context)
        {
            string sitepath = XYRequest.GetQueryString("site");
            string username = XYRequest.GetFormString("txtUserName");
            string password = XYRequest.GetFormString("txtPassword");
            string remember = XYRequest.GetFormString("chkRemember");
            //检查站点目录
            if (string.IsNullOrEmpty(sitepath))
            {
                context.Response.Write("{\"status\": 0, \"msg\": \"错误提示：站点传输参数不正确！\"}");
                return;
            }
            //检查用户名密码
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                context.Response.Write("{\"status\": 0, \"msg\": \"温馨提示：请输入用户名或密码！\"}");
                return;
            }

            BLL.users bll = new BLL.users();
            Model.users model = bll.GetModel(username, password, userConfig.emaillogin, userConfig.mobilelogin, true);
            if (model == null)
            {
                context.Response.Write("{\"status\":0, \"msg\":\"错误提示：用户名或密码错误，请重试！\"}");
                return;
            }
            //检查用户是否通过验证
            if (model.status == 1) //待验证
            {
                if (userConfig.regverify == 1)
                {
                    context.Response.Write("{\"status\":1, \"url\":\""
                        + new Web.UI.BasePage().getlink(sitepath, new Web.UI.BasePage().linkurl("register", "?action=sendmail&username=" + Utils.UrlEncode(model.user_name))) + "\", \"msg\":\"会员尚未通过验证！\"}");
                }
                else
                {
                    context.Response.Write("{\"status\":1, \"url\":\"" +
                        new Web.UI.BasePage().getlink(sitepath, new Web.UI.BasePage().linkurl("register", "?action=sendsms&username=" + Utils.UrlEncode(model.user_name))) + "\", \"msg\":\"会员尚未通过验证！\"}");
                }
                return;
            }
            else if (model.status == 2) //待审核
            {
                context.Response.Write("{\"status\":1, \"url\":\""
                    + new Web.UI.BasePage().getlink(sitepath, new Web.UI.BasePage().linkurl("register", "?action=verify&username=" + Utils.UrlEncode(model.user_name))) + "\", \"msg\":\"会员尚未通过审核！\"}");
                return;
            }
            //检查用户每天登录是否获得积分
            if (!new BLL.user_login_log().ExistsDay(model.user_name) && userConfig.pointloginnum > 0)
            {
                new BLL.user_point_log().Add(model.id, model.user_name, userConfig.pointloginnum, "每天登录获得积分", true); //增加用户登录积分
                model = bll.GetModel(username, password, userConfig.emaillogin, userConfig.mobilelogin, true); //更新一下用户信息
            }
            context.Session[XYKeys.SESSION_USER_INFO] = model;
            context.Session.Timeout = 45;
            //记住登录状态下次自动登录
            if (remember.ToLower() == "true")
            {
                Utils.CookieWrite(XYKeys.COOKIE_USER_NAME_REMEMBER, "XYcms", model.user_name, 43200);
                Utils.CookieWrite(XYKeys.COOKIE_USER_PWD_REMEMBER, "XYcms", model.password, 43200);
            }
            else
            {
                //防止Session提前过期
                Utils.CookieWrite(XYKeys.COOKIE_USER_NAME_REMEMBER, "XYcms", model.user_name);
                Utils.CookieWrite(XYKeys.COOKIE_USER_PWD_REMEMBER, "XYcms", model.password);
            }

            //写入登录日志
            new BLL.user_login_log().Add(model.id, model.user_name, "会员登录");
            //返回URL
            context.Response.Write("{\"status\":1, \"msg\":\"会员登录成功！\"}");
            return;
        }
        #endregion

        #region 检查用户是否登录=============================
        private void user_check_login(HttpContext context)
        {
            //检查用户是否登录
            Model.users model = new BasePage().GetUserInfo();
            if (model == null)
            {
                context.Response.Write("{\"status\":0, \"username\":\"匿名用户\"}");
                return;
            }
            context.Response.Write("{\"status\":1, \"username\":\"" + model.user_name + "\"}");
        }
        #endregion

        #region 绑定第三方登录账户===========================
        private void user_oauth_bind(HttpContext context)
        {
            //检查URL参数
            if (context.Session["oauth_name"] == null)
            {
                context.Response.Write("{\"status\": 0, \"msg\": \"错误提示：授权参数不正确！\"}");
                return;
            }
            //获取授权信息
            string result = Utils.UrlExecute(siteConfig.webpath + "api/oauth/" + context.Session["oauth_name"].ToString() + "/result_json.aspx");
            if (result.Contains("error"))
            {
                context.Response.Write("{\"status\": 0, \"msg\": \"错误提示：请检查URL是否正确！\"}");
                return;
            }
            //反序列化JSON
            Dictionary<string, object> dic = JsonHelper.DataRowFromJSON(result);
            if (dic["ret"].ToString() != "0")
            {
                context.Response.Write("{\"status\": 0, \"msg\": \"错误代码：" + dic["ret"] + "，描述：" + dic["msg"] + "\"}");
                return;
            }

            //检查用户名密码
            string username = XYRequest.GetString("txtUserName");
            string password = XYRequest.GetString("txtPassword");
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                context.Response.Write("{\"status\": 0, \"msg\": \"温馨提示：请输入用户名或密码！\"}");
                return;
            }
            BLL.users bll = new BLL.users();
            Model.users model = bll.GetModel(username, password, userConfig.emaillogin, userConfig.mobilelogin, true);
            if (model == null)
            {
                context.Response.Write("{\"status\":0, \"msg\":\"错误提示：用户名或密码错误！\"}");
                return;
            }
            //开始绑定
            Model.user_oauth oauthModel = new Model.user_oauth();
            oauthModel.oauth_name = dic["oauth_name"].ToString();
            oauthModel.user_id = model.id;
            oauthModel.user_name = model.user_name;
            oauthModel.oauth_access_token = dic["oauth_access_token"].ToString();
            oauthModel.oauth_openid = dic["oauth_openid"].ToString();
            int newId = new BLL.user_oauth().Add(oauthModel);
            if (newId < 1)
            {
                context.Response.Write("{\"status\":0, \"msg\":\"错误提示：绑定过程中出错，请重新获取！\"}");
                return;
            }
            context.Session[XYKeys.SESSION_USER_INFO] = model;
            context.Session.Timeout = 45;
            //记住登录状态，防止Session提前过期
            Utils.CookieWrite(XYKeys.COOKIE_USER_NAME_REMEMBER, "XYcms", model.user_name);
            Utils.CookieWrite(XYKeys.COOKIE_USER_PWD_REMEMBER, "XYcms", model.password);
            //写入登录日志
            new BLL.user_login_log().Add(model.id, model.user_name, "会员登录");
            //返回URL
            context.Response.Write("{\"status\":1, \"msg\":\"会员登录成功！\"}");
            return;
        }
        #endregion

        #region 注册第三方登录账户===========================
        private void user_oauth_register(HttpContext context)
        {
            //检查URL参数
            if (context.Session["oauth_name"] == null)
            {
                context.Response.Write("{\"status\": 0, \"msg\": \"错误提示：授权参数不正确！\"}");
                return;
            }
            //获取授权信息
            string result = Utils.UrlExecute(siteConfig.webpath + "api/oauth/" + context.Session["oauth_name"].ToString() + "/result_json.aspx");
            if (result.Contains("error"))
            {
                context.Response.Write("{\"status\": 0, \"msg\": \"错误提示：请检查URL是否正确！\"}");
                return;
            }
            string password = XYRequest.GetFormString("txtPassword").Trim();
            string email = Utils.ToHtml(XYRequest.GetFormString("txtEmail").Trim());
            string mobile = Utils.ToHtml(XYRequest.GetFormString("txtMobile").Trim());
            string userip = XYRequest.GetIP();
            //反序列化JSON
            Dictionary<string, object> dic = JsonHelper.DataRowFromJSON(result);
            if (dic["ret"].ToString() != "0")
            {
                context.Response.Write("{\"status\": 0, \"msg\": \"错误代码：" + dic["ret"] + "，" + dic["msg"] + "\"}");
                return;
            }
            BLL.users bll = new BLL.users();
            Model.users model = new Model.users();
            //如果开启手机登录要验证手机
            if (userConfig.mobilelogin == 1 && !string.IsNullOrEmpty(mobile))
            {
                if (bll.ExistsMobile(mobile))
                {
                    context.Response.Write("{\"status\":0, \"msg\":\"对不起，该手机号码已被使用！\"}");
                    return;
                }
            }
            //如果开启邮箱登录要验证邮箱
            if (userConfig.emaillogin == 1 && !string.IsNullOrEmpty(email))
            {
                if (bll.ExistsEmail(email))
                {
                    context.Response.Write("{\"status\":0, \"msg\":\"对不起，该电子邮箱已被使用！\"}");
                    return;
                }
            }
            //检查默认组别是否存在
            Model.user_groups modelGroup = new BLL.user_groups().GetDefault();
            if (modelGroup == null)
            {
                context.Response.Write("{\"status\":0, \"msg\":\"用户尚未分组，请联系管理员！\"}");
                return;
            }
            //保存注册信息
            model.group_id = modelGroup.id;
            model.user_name = bll.GetRandomName(10); //随机用户名
            model.salt = Utils.GetCheckCode(6); //获得6位的salt加密字符串
            model.password = DESEncrypt.Encrypt(password, model.salt);
            model.email = email;
            model.mobile = mobile;
            if (!string.IsNullOrEmpty(dic["nick"].ToString()))
            {
                model.nick_name = dic["nick"].ToString();
            }
            if (dic["avatar"].ToString().StartsWith("http://"))
            {
                model.avatar = dic["avatar"].ToString();
            }
            if (!string.IsNullOrEmpty(dic["sex"].ToString()))
            {
                model.sex = dic["sex"].ToString();
            }
            if (!string.IsNullOrEmpty(dic["birthday"].ToString()))
            {
                model.birthday = Utils.StrToDateTime(dic["birthday"].ToString());
            }
            model.reg_ip = userip;
            model.reg_time = DateTime.Now;
            model.status = 0; //设置为正常状态
            model.id = bll.Add(model); //保存数据
            if (model.id < 1)
            {
                context.Response.Write("{\"status\":0, \"msg\":\"注册失败，请联系网站管理员！\"}");
                return;
            }
            //赠送积分金额
            if (modelGroup.point > 0)
            {
                new BLL.user_point_log().Add(model.id, model.user_name, modelGroup.point, "注册赠送积分", false);
            }
            if (modelGroup.amount > 0)
            {
                new BLL.user_amount_log().Add(model.id, model.user_name, modelGroup.amount, "注册赠送金额");
            }
            //判断是否发送欢迎消息
            if (userConfig.regmsgstatus == 1) //站内短消息
            {
                new BLL.user_message().Add(1, "", model.user_name, "欢迎您成为本站会员", userConfig.regmsgtxt);
            }
            else if (userConfig.regmsgstatus == 2) //发送邮件
            {
                //取得邮件模板内容
                Model.mail_template mailModel = new BLL.mail_template().GetModel("welcomemsg");
                if (mailModel != null)
                {
                    //替换标签
                    string mailTitle = mailModel.maill_title;
                    mailTitle = mailTitle.Replace("{username}", model.user_name);
                    string mailContent = mailModel.content;
                    mailContent = mailContent.Replace("{webname}", siteConfig.name);
                    mailContent = mailContent.Replace("{weburl}", siteConfig.domain);
                    mailContent = mailContent.Replace("{webtel}", siteConfig.tel);
                    mailContent = mailContent.Replace("{username}", model.user_name);
                    //发送邮件
                    XYMail.sendMail(siteConfig.emailsmtp, siteConfig.emailssl, siteConfig.emailusername, siteConfig.emailpassword, siteConfig.emailnickname,
                        siteConfig.emailfrom, model.email, mailTitle, mailContent);
                }
            }
            else if (userConfig.regmsgstatus == 3 && mobile != "") //发送短信
            {
                Model.sms_template smsModel = new BLL.sms_template().GetModel("welcomemsg"); //取得短信内容
                if (smsModel != null)
                {
                    //替换标签
                    string msgContent = smsModel.content;
                    msgContent = msgContent.Replace("{webname}", siteConfig.name);
                    msgContent = msgContent.Replace("{weburl}", siteConfig.domain);
                    msgContent = msgContent.Replace("{webtel}", siteConfig.tel);
                    msgContent = msgContent.Replace("{username}", model.user_name);
                    //发送短信
                    string tipMsg = string.Empty;
                    new BLL.sms_message().Send(model.mobile, msgContent, 2, out tipMsg);
                }
            }
            //绑定到对应的授权类型
            Model.user_oauth oauthModel = new Model.user_oauth();
            oauthModel.oauth_name = dic["oauth_name"].ToString();
            oauthModel.user_id = model.id;
            oauthModel.user_name = model.user_name;
            oauthModel.oauth_access_token = dic["oauth_access_token"].ToString();
            oauthModel.oauth_openid = dic["oauth_openid"].ToString();
            new BLL.user_oauth().Add(oauthModel);

            context.Session[XYKeys.SESSION_USER_INFO] = model;
            context.Session.Timeout = 45;
            //记住登录状态，防止Session提前过期
            Utils.CookieWrite(XYKeys.COOKIE_USER_NAME_REMEMBER, "XYcms", model.user_name);
            Utils.CookieWrite(XYKeys.COOKIE_USER_PWD_REMEMBER, "XYcms", model.password);
            //写入登录日志
            new BLL.user_login_log().Add(model.id, model.user_name, "会员登录");
            //返回URL
            context.Response.Write("{\"status\":1, \"msg\":\"会员登录成功！\"}");
            return;
        }
        #endregion

        #region 用户注册=====================================
        private void user_register(HttpContext context)
        {
            string site = XYRequest.GetQueryString("site").Trim(); //当前站点
            string code = XYRequest.GetFormString("txtCode").Trim();
            string username = Utils.ToHtml(XYRequest.GetFormString("txtUserName").Trim());
            string password = XYRequest.GetFormString("txtPassword").Trim();
            string email = Utils.ToHtml(XYRequest.GetFormString("txtEmail").Trim());
            string mobile = Utils.ToHtml(XYRequest.GetFormString("txtMobile").Trim());
            string userip = XYRequest.GetIP();

            #region 验证各种参数信息
            //检查站点目录是否正确
            if (string.IsNullOrEmpty(site))
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，网站传输参数有误！\"}");
                return;
            }
            //检查是否开启会员功能
            if (siteConfig.memberstatus == 0)
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，会员功能已关闭，无法注册！\"}");
                return;
            }
            if (userConfig.regstatus == 0)
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，系统暂不允许注册新用户！\"}");
                return;
            }
            //检查用户输入信息是否为空
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，用户名和密码不能为空！\"}");
                return;
            }
            //如果开启手机注册则要验证手机
            if (userConfig.regstatus == 2 && string.IsNullOrEmpty(mobile))
            {
                context.Response.Write("{\"status\":0, \"msg\":\"错误：手机号码不能为空！\"}");
                return;
            }
            //如果开启邮箱注册则要验证邮箱
            if (userConfig.regstatus == 3 && string.IsNullOrEmpty(email))
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，电子邮箱不能为空！\"}");
                return;
            }
            //检查用户名
            BLL.users bll = new BLL.users();
            if (bll.Exists(username))
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，该用户名已经存在！\"}");
                return;
            }
            //如果开启手机登录要验证手机
            if (userConfig.mobilelogin == 1 && !string.IsNullOrEmpty(mobile))
            {
                if (bll.ExistsMobile(mobile))
                {
                    context.Response.Write("{\"status\":0, \"msg\":\"对不起，该手机号码已被使用！\"}");
                    return;
                }
            }
            //如果开启邮箱登录要验证邮箱
            if (userConfig.emaillogin == 1 && !string.IsNullOrEmpty(email))
            {
                if (bll.ExistsEmail(email))
                {
                    context.Response.Write("{\"status\":0, \"msg\":\"对不起，该电子邮箱已被使用！\"}");
                    return;
                }
            }
            //检查同一IP注册时隔
            if (userConfig.regctrl > 0)
            {
                if (bll.Exists(userip, userConfig.regctrl))
                {
                    context.Response.Write("{\"status\":0, \"msg\":\"对不起，同IP在" + userConfig.regctrl + "小时内禁止重复注册！\"}");
                    return;
                }
            }
            //检查默认组别是否存在
            Model.user_groups modelGroup = new BLL.user_groups().GetDefault();
            if (modelGroup == null)
            {
                context.Response.Write("{\"status\":0, \"msg\":\"用户尚未分组，请联系网站管理员！\"}");
                return;
            }
            //检查验证码是否正确
            switch (userConfig.regstatus)
            {
                case 1: //验证网页验证码
                    string result1 = verify_code(context, code);
                    if (result1 != "success")
                    {
                        context.Response.Write(result1);
                        return;
                    }
                    break;
                case 2: //验证手机验证码
                    string result2 = verify_sms_code(context, code);
                    if (result2 != "success")
                    {
                        context.Response.Write(result2);
                        return;
                    }
                    break;
                case 4: //验证邀请码
                    string result4 = verify_invite_reg(username, code);
                    if (result4 != "success")
                    {
                        context.Response.Write(result4);
                        return;
                    }
                    break;
            }
            #endregion

            #region 保存用户注册信息
            Model.users model = new Model.users();
            model.group_id = modelGroup.id;
            model.user_name = username;
            model.salt = Utils.GetCheckCode(6); //获得6位的salt加密字符串
            model.password = DESEncrypt.Encrypt(password, model.salt);
            model.email = email;
            model.mobile = mobile;
            model.reg_ip = userip;
            model.reg_time = DateTime.Now;
            //设置用户状态
            if (userConfig.regstatus == 3)
            {
                model.status = 1; //待验证
            }
            else if (userConfig.regverify == 1)
            {
                model.status = 2; //待审核
            }
            else
            {
                model.status = 0; //正常
            }
            //开始写入数据库
            model.id = bll.Add(model);
            if (model.id < 1)
            {
                context.Response.Write("{\"status\":0, \"msg\":\"系统故障，请联系网站管理员！\"}");
                return;
            }
            //检查用户组是否需要赠送积分
            if (modelGroup.point > 0)
            {
                new BLL.user_point_log().Add(model.id, model.user_name, modelGroup.point, "注册赠送积分", false);
            }
            //检查用户组是否需要赠送金额
            if (modelGroup.amount > 0)
            {
                new BLL.user_amount_log().Add(model.id, model.user_name, modelGroup.amount, "注册赠送金额");
            }
            #endregion

            #region 是否发送欢迎消息
            if (userConfig.regmsgstatus == 1) //站内短消息
            {
                new BLL.user_message().Add(1, string.Empty, model.user_name, "欢迎您成为本站会员", userConfig.regmsgtxt);
            }
            else if (userConfig.regmsgstatus == 2 && !string.IsNullOrEmpty(email)) //发送邮件
            {
                //取得邮件模板内容
                Model.mail_template mailModel = new BLL.mail_template().GetModel("welcomemsg");
                if (mailModel != null)
                {
                    //替换标签
                    string mailTitle = mailModel.maill_title;
                    mailTitle = mailTitle.Replace("{username}", model.user_name);
                    string mailContent = mailModel.content;
                    mailContent = mailContent.Replace("{webname}", siteConfig.name);
                    mailContent = mailContent.Replace("{weburl}", siteConfig.domain);
                    mailContent = mailContent.Replace("{webtel}", siteConfig.tel);
                    mailContent = mailContent.Replace("{username}", model.user_name);
                    //发送邮件
                    XYMail.sendMail(siteConfig.emailsmtp, siteConfig.emailssl, siteConfig.emailusername, siteConfig.emailpassword, siteConfig.emailnickname,
                        siteConfig.emailfrom, model.email, mailTitle, mailContent);
                }
            }
            else if (userConfig.regmsgstatus == 3 && !string.IsNullOrEmpty(mobile)) //发送短信
            {
                Model.sms_template smsModel = new BLL.sms_template().GetModel("welcomemsg"); //取得短信内容
                if (smsModel != null)
                {
                    //替换标签
                    string msgContent = smsModel.content;
                    msgContent = msgContent.Replace("{webname}", siteConfig.name);
                    msgContent = msgContent.Replace("{weburl}", siteConfig.domain);
                    msgContent = msgContent.Replace("{webtel}", siteConfig.tel);
                    msgContent = msgContent.Replace("{username}", model.user_name);
                    //发送短信
                    string tipMsg = string.Empty;
                    new BLL.sms_message().Send(model.mobile, msgContent, 2, out tipMsg);
                }
            }
            #endregion

            //需要Email验证
            if (userConfig.regstatus == 3)
            {
                string result2 = send_verify_email(site, model); //发送验证邮件
                if (result2 != "success")
                {
                    context.Response.Write(result2);
                    return;
                }
                context.Response.Write("{\"status\":1, \"msg\":\"注册成功，请进入邮箱验证激活账户！\", \"url\":\""
                    + new Web.UI.BasePage().getlink(site, new Web.UI.BasePage().linkurl("register", "?action=sendmail&username=" + Utils.UrlEncode(model.user_name))) + "\"}");
            }
            //需要人工审核
            else if (userConfig.regverify == 1)
            {
                context.Response.Write("{\"status\":1, \"msg\":\"注册成功，请等待审核通过！\", \"url\":\""
                    + new Web.UI.BasePage().getlink(site, new Web.UI.BasePage().linkurl("register", "?action=verify&username=" + Utils.UrlEncode(model.user_name))) + "\"}");
            }
            else
            {
                context.Session[XYKeys.SESSION_USER_INFO] = model;
                context.Session.Timeout = 45;
                //防止Session提前过期
                Utils.CookieWrite(XYKeys.COOKIE_USER_NAME_REMEMBER, "XYcms", model.user_name);
                Utils.CookieWrite(XYKeys.COOKIE_USER_PWD_REMEMBER, "XYcms", model.password);
                //写入登录日志
                new BLL.user_login_log().Add(model.id, model.user_name, "会员登录");
                context.Response.Write("{\"status\":1, \"msg\":\"注册成功，欢迎成为本站会员！\", \"url\":\""
                    + new Web.UI.BasePage().getlink(site, new Web.UI.BasePage().linkurl("usercenter", "index")) + "\"}");
            }
            return;
        }
        #endregion

        #region 发送手机短信验证码===========================
        private void user_verify_smscode(HttpContext context)
        {
            string mobile = Utils.ToHtml(XYRequest.GetString("mobile"));
            //检查手机
            if (string.IsNullOrEmpty(mobile))
            {
                context.Response.Write("{\"status\":0, \"msg\":\"发送失败，请填写手机号码！\"}");
            }
            string result = send_verify_sms_code(context, mobile);
            if (result != "success")
            {
                context.Response.Write(result);
                return;
            }
            context.Response.Write("{\"status\":1, \"time\":\"" + userConfig.regsmsexpired + "\", \"msg\":\"手机验证码发送成功！\"}");
            return;
        }
        #endregion

        #region 发送注册验证邮件=============================
        private void user_verify_email(HttpContext context)
        {
            string site = XYRequest.GetString("site");
            string username = Utils.ToHtml(XYRequest.GetFormString("username"));

            if (string.IsNullOrEmpty(site))
            {
                context.Response.Write("{\"status\":0, \"msg\":\"网站传输参数有误！\"}");
                return;
            }
            if (string.IsNullOrEmpty(username))
            {
                context.Response.Write("{\"status\":0, \"msg\":\"请检查用户名是否正确！\"}");
                return;
            }
            //检查邮件是否过快
            string cookie = Utils.CookieGet(XYKeys.COOKIE_USER_EMAIL);
            if (cookie == username)
            {
                context.Response.Write("{\"status\":0, \"msg\":\"邮件发送间隔为二十分钟，请稍候再提交吧！\"}");
                return;
            }
            Model.users model = new BLL.users().GetModel(username);
            if (model == null)
            {
                context.Response.Write("{\"status\":0, \"msg\":\"该用户不存在或已删除！\"}");
                return;
            }
            if (model.status != 1)
            {
                context.Response.Write("{\"status\":0, \"msg\":\"该用户不需要邮箱验证！\"}");
                return;
            }
            string result = send_verify_email(site, model);
            if (result != "success")
            {
                context.Response.Write(result);
                return;
            }
            context.Response.Write("{\"status\":1, \"msg\":\"邮件已发送，请进入邮箱查看！\"}");
            Utils.CookieWrite(XYKeys.COOKIE_USER_EMAIL, username, 20); //20分钟内无重复发送
            return;
        }
        #endregion

        #region 修改用户信息=================================
        private void user_info_edit(HttpContext context)
        {
            //检查用户是否登录
            Model.users model = new BasePage().GetUserInfo();
            if (model == null)
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，用户尚未登录或已超时！\"}");
                return;
            }
            string nick_name = Utils.ToHtml(XYRequest.GetFormString("txtNickName"));
            string sex = XYRequest.GetFormString("rblSex");
            string birthday = XYRequest.GetFormString("txtBirthday");
            string email = Utils.ToHtml(XYRequest.GetFormString("txtEmail"));
            string mobile = Utils.ToHtml(XYRequest.GetFormString("txtMobile"));
            string telphone = Utils.ToHtml(XYRequest.GetFormString("txtTelphone"));
            string qq = Utils.ToHtml(XYRequest.GetFormString("txtQQ"));
            string msn = Utils.ToHtml(XYRequest.GetFormString("txtMsn"));
            string province = Utils.ToHtml(XYRequest.GetFormString("txtProvince"));
            string city = Utils.ToHtml(XYRequest.GetFormString("txtCity"));
            string area = Utils.ToHtml(XYRequest.GetFormString("txtArea"));
            string address = Utils.ToHtml(context.Request.Form["txtAddress"]);
            //检查昵称
            if (string.IsNullOrEmpty(nick_name))
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，请输入您的姓名昵称！\"}");
                return;
            }
            //检查省市区
            if (string.IsNullOrEmpty(province) || string.IsNullOrEmpty(city) || string.IsNullOrEmpty(area))
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，请选择您所在的省市区！\"}");
                return;
            }
            BLL.users bll = new BLL.users();
            //检查手机，如开启手机注册或使用手机登录需要检查
            if (userConfig.regstatus == 2 || userConfig.mobilelogin == 1)
            {
                if (string.IsNullOrEmpty(mobile))
                {
                    context.Response.Write("{\"status\":0, \"msg\":\"对不起，请输入您的手机号码！\"}");
                    return;
                }
                if (model.mobile != mobile && bll.ExistsMobile(mobile))
                {
                    context.Response.Write("{\"status\":0, \"msg\":\"对不起，该手机号码已被使用！\"}");
                    return;
                }
            }
            //检查邮箱，如开启邮箱注册或使用邮箱登录需要检查
            if (userConfig.regstatus == 3 || userConfig.emaillogin == 1)
            {
                if (string.IsNullOrEmpty(email))
                {
                    context.Response.Write("{\"status\":0, \"msg\":\"对不起，请输入您的电子邮箱！\"}");
                    return;
                }
                if (model.email != email && bll.ExistsEmail(email))
                {
                    context.Response.Write("{\"status\":0, \"msg\":\"对不起，该电子邮箱已被使用！\"}");
                    return;
                }
            }

            //开始写入数据库
            model.nick_name = nick_name;
            model.sex = sex;
            DateTime _birthday;
            if (DateTime.TryParse(birthday, out _birthday))
            {
                model.birthday = _birthday;
            }
            model.email = email;
            model.mobile = mobile;
            model.telphone = telphone;
            model.qq = qq;
            model.msn = msn;
            model.area = province + "," + city + "," + area;
            model.address = address;

            bll.Update(model);
            context.Response.Write("{\"status\":1, \"msg\":\"账户资料已修改成功！\"}");
            return;
        }
        #endregion

        #region 确认裁剪用户头像=============================
        private void user_avatar_crop(HttpContext context)
        {
            //检查用户是否登录
            Model.users model = new BasePage().GetUserInfo();
            if (model == null)
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，用户尚未登录或已超时！\"}");
                return;
            }
            string fileName = XYRequest.GetFormString("hideFileName");

            int x1 = XYRequest.GetFormInt("hideX1");
            int y1 = XYRequest.GetFormInt("hideY1");
            int w = XYRequest.GetFormInt("hideWidth");
            int h = XYRequest.GetFormInt("hideHeight");
            //检查是否图片

            //检查参数
            if (!Utils.FileExists(fileName) || w == 0 || h == 0)
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，请先上传一张图片！\"}");
                return;
            }
            //取得保存的新文件名
            UpLoad upFiles = new UpLoad();
            bool result = upFiles.cropSaveAs(fileName, fileName, 180, 180, w, h, x1, y1);
            if (!result)
            {
                context.Response.Write("{\"status\": 0, \"msg\": \"图片裁剪过程中发生意外错误！\"}");
                return;
            }
            //删除原用户头像
            Utils.DeleteFile(model.avatar);
            model.avatar = fileName;
            //修改用户头像
            new BLL.users().UpdateField(model.id, "avatar='" + model.avatar + "'");
            context.Response.Write("{\"status\": 1, \"msg\": \"头像上传成功！\", \"avatar\": \"" + model.avatar + "\"}");
            return;
        }
        #endregion

        #region 修改登录密码=================================
        private void user_password_edit(HttpContext context)
        {
            //检查用户是否登录
            Model.users model = new BasePage().GetUserInfo();
            if (model == null)
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，用户尚未登录或已超时！\"}");
                return;
            }
            int user_id = model.id;
            string oldpassword = XYRequest.GetFormString("txtOldPassword");
            string password = XYRequest.GetFormString("txtPassword");
            //检查输入的旧密码
            if (string.IsNullOrEmpty(oldpassword))
            {
                context.Response.Write("{\"status\":0, \"msg\":\"请输入您的旧登录密码！\"}");
                return;
            }
            //检查输入的新密码
            if (string.IsNullOrEmpty(password))
            {
                context.Response.Write("{\"status\":0, \"msg\":\"请输入您的新登录密码！\"}");
                return;
            }
            //旧密码是否正确
            if (model.password != DESEncrypt.Encrypt(oldpassword, model.salt))
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，您输入的旧密码不正确！\"}");
                return;
            }
            //执行修改操作
            model.password = DESEncrypt.Encrypt(password, model.salt);
            new BLL.users().Update(model);
            context.Response.Write("{\"status\":1, \"msg\":\"您的密码已修改成功，请记住新密码！\"}");
            return;
        }
        #endregion

        #region 用户取回密码=================================
        private void user_getpassword(HttpContext context)
        {
            string site = XYRequest.GetQueryString("site");
            string code = XYRequest.GetFormString("txtCode");
            string type = XYRequest.GetFormString("txtType");
            string username = XYRequest.GetFormString("txtUserName").Trim();
            //检查站点目录
            if (string.IsNullOrEmpty(site))
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，网站传输参数有误！\"}");
                return;
            }
            //检查用户名
            if (string.IsNullOrEmpty(username))
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，用户名不可为空！\"}");
                return;
            }
            //检查取回密码类型
            if (string.IsNullOrEmpty(type))
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，请选择取回密码类型！\"}");
                return;
            }
            //校检验证码
            string result = verify_code(context, code);
            if (result != "success")
            {
                context.Response.Write(result);
                return;
            }
            //检查用户信息
            BLL.users bll = new BLL.users();
            Model.users model = bll.GetModel(username);
            if (model == null)
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，您输入的用户名不存在！\"}");
                return;
            }
            //发送取回密码的短信或邮件
            if (type.ToLower() == "mobile") //使用手机取回密码
            {
                #region 发送短信==================
                if (string.IsNullOrEmpty(model.mobile))
                {
                    context.Response.Write("{\"status\":0, \"msg\":\"您尚未绑定手机号码，无法取回密码！\"}");
                    return;
                }
                Model.sms_template smsModel = new BLL.sms_template().GetModel("usercode"); //取得短信内容
                if (smsModel == null)
                {
                    context.Response.Write("{\"status\":0, \"msg\":\"发送失败，短信模板不存在，请联系管理员！\"}");
                }
                string strcode = Utils.Number(4); //随机验证码
                //检查是否重复提交
                BLL.user_code codeBll = new BLL.user_code();
                Model.user_code codeModel;
                codeModel = codeBll.GetModel(username, XYEnums.CodeEnum.RegVerify.ToString(), "d");
                if (codeModel == null)
                {
                    codeModel = new Model.user_code();
                    //写入数据库
                    codeModel.user_id = model.id;
                    codeModel.user_name = model.user_name;
                    codeModel.type = XYEnums.CodeEnum.Password.ToString();
                    codeModel.str_code = strcode;
                    codeModel.eff_time = DateTime.Now.AddMinutes(userConfig.regsmsexpired);
                    codeModel.add_time = DateTime.Now;
                    codeBll.Add(codeModel);
                }
                //替换标签
                string msgContent = smsModel.content;
                msgContent = msgContent.Replace("{webname}", siteConfig.name);
                msgContent = msgContent.Replace("{weburl}", siteConfig.domain);
                msgContent = msgContent.Replace("{webtel}", siteConfig.tel);
                msgContent = msgContent.Replace("{code}", codeModel.str_code);
                msgContent = msgContent.Replace("{valid}", userConfig.regsmsexpired.ToString());
                //发送短信
                string tipMsg = string.Empty;
                bool result1 = new BLL.sms_message().Send(model.mobile, msgContent, 1, out tipMsg);
                if (!result1)
                {
                    context.Response.Write("{\"status\":0, \"msg\":\"发送失败，" + tipMsg + "\"}");
                    return;
                }
                context.Response.Write("{\"status\":1, \"msg\":\"手机验证码发送成功！\", \"url\":\""
                    + new BasePage().getlink(site, new BasePage().linkurl("repassword", "?action=mobile&username=" + Utils.UrlEncode(model.user_name))) + "\"}");
                return;
                #endregion
            }
            else if (type.ToLower() == "email") //使用邮箱取回密码
            {
                #region 发送邮件==================
                if (string.IsNullOrEmpty(model.email))
                {
                    context.Response.Write("{\"status\":0, \"msg\":\"您尚未绑定邮箱，无法取回密码！\"}");
                    return;
                }
                //生成随机码
                string strcode = Utils.GetCheckCode(20);
                //获得邮件内容
                Model.mail_template mailModel = new BLL.mail_template().GetModel("getpassword");
                if (mailModel == null)
                {
                    context.Response.Write("{\"status\":0, \"msg\":\"邮件发送失败，邮件模板内容不存在！\"}");
                    return;
                }
                //检查是否重复提交
                BLL.user_code codeBll = new BLL.user_code();
                Model.user_code codeModel;
                codeModel = codeBll.GetModel(username, XYEnums.CodeEnum.RegVerify.ToString(), "d");
                if (codeModel == null)
                {
                    codeModel = new Model.user_code();
                    //写入数据库
                    codeModel.user_id = model.id;
                    codeModel.user_name = model.user_name;
                    codeModel.type = XYEnums.CodeEnum.Password.ToString();
                    codeModel.str_code = strcode;
                    codeModel.eff_time = DateTime.Now.AddDays(userConfig.regemailexpired);
                    codeModel.add_time = DateTime.Now;
                    codeBll.Add(codeModel);
                }
                //替换模板内容
                string titletxt = mailModel.maill_title;
                string bodytxt = mailModel.content;
                titletxt = titletxt.Replace("{webname}", siteConfig.name);
                titletxt = titletxt.Replace("{username}", model.user_name);
                bodytxt = bodytxt.Replace("{webname}", siteConfig.name);
                bodytxt = bodytxt.Replace("{weburl}", siteConfig.domain);
                bodytxt = bodytxt.Replace("{webtel}", siteConfig.tel);
                bodytxt = bodytxt.Replace("{valid}", userConfig.regemailexpired.ToString());
                bodytxt = bodytxt.Replace("{username}", model.user_name);
                bodytxt = bodytxt.Replace("{linkurl}", "http://" + HttpContext.Current.Request.Url.Authority.ToLower()
                    + new BasePage().getlink(site, new BasePage().linkurl("repassword", "?action=email&code=" + codeModel.str_code)));
                //发送邮件
                try
                {
                    XYMail.sendMail(siteConfig.emailsmtp,
                        siteConfig.emailssl,
                        siteConfig.emailusername,
                        DESEncrypt.Decrypt(siteConfig.emailpassword),
                        siteConfig.emailnickname,
                        siteConfig.emailfrom,
                        model.email,
                        titletxt, bodytxt);
                }
                catch
                {
                    context.Response.Write("{\"status\":0, \"msg\":\"邮件发送失败，请联系本站管理员！\"}");
                    return;
                }
                context.Response.Write("{\"status\":1, \"msg\":\"邮件发送成功，请登录邮箱查看邮件！\"}");
                return;
                #endregion
            }
            context.Response.Write("{\"status\":0, \"msg\":\"发生未知错误，请检查参数是否正确！\"}");
            return;
        }
        #endregion

        #region 用户重设密码=================================
        private void user_repassword(HttpContext context)
        {
            string strcode = XYRequest.GetFormString("hideCode"); //取回密码字符串
            string password = XYRequest.GetFormString("txtPassword"); //重设后的密码

            //检查验证字符串
            if (string.IsNullOrEmpty(strcode))
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，校检码字符串不能为空！\"}");
                return;
            }
            //检查输入的新密码
            if (string.IsNullOrEmpty(password))
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，请输入您的新密码！\"}");
                return;
            }

            BLL.user_code codeBll = new BLL.user_code();
            Model.user_code codeModel = codeBll.GetModel(strcode);
            if (codeModel == null)
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，校检码不存在或已过期！\"}");
                return;
            }
            //验证用户是否存在
            BLL.users userBll = new BLL.users();
            if (!userBll.Exists(codeModel.user_id))
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，该用户不存在或已被删除！\"}");
                return;
            }
            Model.users userModel = userBll.GetModel(codeModel.user_id);
            //执行修改操作
            userModel.password = DESEncrypt.Encrypt(password, userModel.salt);
            userBll.Update(userModel);
            //更改验证字符串状态
            codeModel.count = 1;
            codeModel.status = 1;
            codeBll.Update(codeModel);
            context.Response.Write("{\"status\":1, \"msg\":\"修改密码成功，请记住新密码！\"}");
            return;
        }
        #endregion

        #region 申请邀请码===================================
        private void user_invite_code(HttpContext context)
        {
            //检查用户是否登录
            Model.users model = new BasePage().GetUserInfo();
            if (model == null)
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，用户尚未登录或已超时！\"}");
                return;
            }
            //检查是否开启邀请注册
            if (userConfig.regstatus != 4)
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，系统不允许通过邀请注册！\"}");
                return;
            }
            BLL.user_code codeBll = new BLL.user_code();
            //检查申请是否超过限制
            if (userConfig.invitecodenum > 0)
            {
                int result = codeBll.GetCount("user_name='" + model.user_name + "' and type='" + XYEnums.CodeEnum.Register.ToString() + "' and datediff(d,add_time,getdate())=0");
                if (result >= userConfig.invitecodenum)
                {
                    context.Response.Write("{\"status\":0, \"msg\":\"对不起，您申请邀请码的数量已超过每天限制！\"}");
                    return;
                }
            }
            //删除过期的邀请码
            codeBll.Delete("type='" + XYEnums.CodeEnum.Register.ToString() + "' and status=1 or datediff(d,eff_time,getdate())>0");
            //随机取得邀请码
            string str_code = Utils.GetCheckCode(8);
            Model.user_code codeModel = new Model.user_code();
            codeModel.user_id = model.id;
            codeModel.user_name = model.user_name;
            codeModel.type = XYEnums.CodeEnum.Register.ToString();
            codeModel.str_code = str_code;
            codeModel.user_ip = XYRequest.GetIP();
            if (userConfig.invitecodeexpired > 0)
            {
                codeModel.eff_time = DateTime.Now.AddDays(userConfig.invitecodeexpired);
            }
            else
            {
                codeModel.eff_time = DateTime.Now.AddDays(1);
            }
            codeBll.Add(codeModel);
            context.Response.Write("{\"status\":1, \"msg\":\"恭喜您，申请邀请码已成功！\"}");
            return;
        }
        #endregion

        #region 用户兑换积分=================================
        private void user_point_convert(HttpContext context)
        {
            //检查系统是否启用兑换积分功能
            if (userConfig.pointcashrate == 0)
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，网站未开启兑换积分功能！\"}");
                return;
            }
            //检查用户是否登录
            Model.users model = new BasePage().GetUserInfo();
            if (model == null)
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，用户尚未登录或已超时！\"}");
                return;
            }
            int amout = XYRequest.GetFormInt("txtAmount");
            string password = XYRequest.GetFormString("txtPassword");
            if (model.amount < 1)
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，您账户上的余额不足！\"}");
                return;
            }
            if (amout < 1)
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，最小兑换金额为1元！\"}");
                return;
            }
            if (amout > model.amount)
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，您兑换的金额大于账户余额！\"}");
                return;
            }
            if (password == "")
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，请输入您账户的密码！\"}");
                return;
            }
            //验证密码
            if (DESEncrypt.Encrypt(password, model.salt) != model.password)
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，您输入的密码不正确！\"}");
                return;
            }
            //计算兑换后的积分值
            int convertPoint = (int)(Convert.ToDecimal(amout) * userConfig.pointcashrate);
            //扣除金额
            int amountNewId = new BLL.user_amount_log().Add(model.id, model.user_name, amout * -1, "用户兑换积分");
            //增加积分
            if (amountNewId < 1)
            {
                context.Response.Write("{\"status\":0, \"msg\":\"转换过程中发生错误，请重新提交！\"}");
                return;
            }
            int pointNewId = new BLL.user_point_log().Add(model.id, model.user_name, convertPoint, "用户兑换积分", true);
            if (pointNewId < 1)
            {
                //返还金额
                new BLL.user_amount_log().Add(model.id, model.user_name, amout, "用户兑换积分失败，返还金额");
                context.Response.Write("{\"status\":0, \"msg\":\"转换过程中发生错误，请重新提交！\"}");
                return;
            }

            context.Response.Write("{\"status\":1, \"msg\":\"恭喜您，积分兑换成功！\"}");
            return;
        }
        #endregion

        #region 用户在线充值=================================
        private void user_amount_recharge(HttpContext context)
        {
            //检查用户是否登录
            Model.users model = new BasePage().GetUserInfo();
            if (model == null)
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，用户尚未登录或已超时！\"}");
                return;
            }
            string sitepath = XYRequest.GetQueryString("site"); //站点目录
            decimal amount = XYRequest.GetFormDecimal("order_amount", 0);
            int payment_id = XYRequest.GetFormInt("payment_id");
            //检查站点目录
            if (string.IsNullOrEmpty(sitepath))
            {
                context.Response.Write("{\"status\": 0, \"msg\": \"错误提示：站点传输参数不正确！\"}");
                return;
            }
            if (amount == 0)
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，请输入正确的充值金额！\"}");
                return;
            }
            if (payment_id == 0)
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，请选择正确的支付方式！\"}");
                return;
            }
            if (!new BLL.payment().Exists(payment_id))
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，支付方式不存在或已删除！\"}");
                return;
            }
            //生成订单号
            string order_no = "R" + Utils.GetOrderNumber(); //订单号R开头为充值订单
            new BLL.user_recharge().Add(model.id, model.user_name, order_no, payment_id, amount);
            //保存成功后返回订单号
            context.Response.Write("{\"status\":1, \"msg\":\"订单保存成功！\", \"url\":\""
                + new Web.UI.BasePage().getlink(sitepath, new Web.UI.BasePage().linkurl("payment", "?action=confirm&order_no=" + order_no)) + "\"}");
            return;

        }
        #endregion

        #region 发布站内短消息===============================
        private void user_message_add(HttpContext context)
        {
            //检查用户是否登录
            Model.users model = new BasePage().GetUserInfo();
            if (model == null)
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，用户尚未登录或已超时！\"}");
                return;
            }
            string code = context.Request.Form["txtCode"];
            string send_save = XYRequest.GetFormString("sendSave");
            string user_name = Utils.ToHtml(XYRequest.GetFormString("txtUserName"));
            string title = Utils.ToHtml(XYRequest.GetFormString("txtTitle"));
            string content = Utils.ToHtml(XYRequest.GetFormString("txtContent"));
            //校检验证码
            string result = verify_code(context, code);
            if (result != "success")
            {
                context.Response.Write(result);
                return;
            }
            //检查用户名
            if (string.IsNullOrEmpty(user_name) || !new BLL.users().Exists(user_name))
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，该用户不存在或已删除！\"}");
                return;
            }
            //检查标题
            if (string.IsNullOrEmpty(title))
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，请输入短消息标题！\"}");
                return;
            }
            //检查内容
            if (string.IsNullOrEmpty(content))
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，请输入短消息内容！\"}");
                return;
            }
            //保存数据
            Model.user_message modelMessage = new Model.user_message();
            modelMessage.type = 2;
            modelMessage.post_user_name = model.user_name;
            modelMessage.accept_user_name = user_name;
            modelMessage.title = title;
            modelMessage.content = Utils.ToHtml(content);
            new BLL.user_message().Add(modelMessage);
            if (send_save == "true") //保存到收件箱
            {
                modelMessage.type = 3;
                new BLL.user_message().Add(modelMessage);
            }
            context.Response.Write("{\"status\":1, \"msg\":\"发布短信息成功！\"}");
            return;
        }
        #endregion

        #region 删除用户积分明细=============================
        private void user_point_delete(HttpContext context)
        {
            //检查用户是否登录
            Model.users model = new BasePage().GetUserInfo();
            if (model == null)
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，用户尚未登录或已超时！\"}");
                return;
            }
            string check_id = XYRequest.GetFormString("checkId");
            if (string.IsNullOrEmpty(check_id))
            {
                context.Response.Write("{\"status\":0, \"msg\":\"删除失败，请检查传输参数！\"}");
                return;
            }
            string[] arrId = check_id.Split(',');
            for (int i = 0; i < arrId.Length; i++)
            {
                int id = Utils.StrToInt(arrId[i], 0);
                if (id > 0)
                {
                    new BLL.user_point_log().Delete(id, model.user_name);
                }
            }
            context.Response.Write("{\"status\":1, \"msg\":\"积分明细删除成功！\"}");
            return;
        }
        #endregion

        #region 删除用户收支明细=============================
        private void user_amount_delete(HttpContext context)
        {
            //检查用户是否登录
            Model.users model = new BasePage().GetUserInfo();
            if (model == null)
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，用户尚未登录或已超时！\"}");
                return;
            }
            string check_id = XYRequest.GetFormString("checkId");
            if (string.IsNullOrEmpty(check_id))
            {
                context.Response.Write("{\"status\":0, \"msg\":\"删除失败，请检查传输参数！\"}");
                return;
            }
            string[] arrId = check_id.Split(',');
            for (int i = 0; i < arrId.Length; i++)
            {
                int id = Utils.StrToInt(arrId[i], 0);
                if (id > 0)
                {
                    new BLL.user_amount_log().Delete(id, model.user_name);
                }
            }
            context.Response.Write("{\"status\":1, \"msg\":\"收支明细删除成功！\"}");
            return;
        }
        #endregion

        #region 删除用户充值记录=============================
        private void user_recharge_delete(HttpContext context)
        {
            //检查用户是否登录
            Model.users model = new BasePage().GetUserInfo();
            if (model == null)
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，用户尚未登录或已超时！\"}");
                return;
            }
            string check_id = XYRequest.GetFormString("checkId");
            if (string.IsNullOrEmpty(check_id))
            {
                context.Response.Write("{\"status\":0, \"msg\":\"删除失败，请检查传输参数！\"}");
                return;
            }
            string[] arrId = check_id.Split(',');
            for (int i = 0; i < arrId.Length; i++)
            {
                int id = Utils.StrToInt(arrId[i], 0);
                if (id > 0)
                {
                    new BLL.user_recharge().Delete(id, model.user_name);
                }
            }
            context.Response.Write("{\"status\":1, \"msg\":\"充值记录删除成功！\"}");
            return;
        }
        #endregion

        #region 删除短消息===================================
        private void user_message_delete(HttpContext context)
        {
            //检查用户是否登录
            Model.users model = new BasePage().GetUserInfo();
            if (model == null)
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，用户尚未登录或已超时！\"}");
                return;
            }
            string check_id = XYRequest.GetFormString("checkId");
            if (string.IsNullOrEmpty(check_id))
            {
                context.Response.Write("{\"status\":0, \"msg\":\"删除失败，请检查传输参数！\"}");
                return;
            }
            string[] arrId = check_id.Split(',');
            for (int i = 0; i < arrId.Length; i++)
            {
                int id = Utils.StrToInt(arrId[i], 0);
                if (id > 0)
                {
                    new BLL.user_message().Delete(id, model.user_name);
                }
            }
            context.Response.Write("{\"status\":1, \"msg\":\"删除短消息成功！\"}");
            return;
        }
        #endregion

        #region 购物车加入商品===============================
        private void cart_goods_add(HttpContext context)
        {
            int article_id = XYRequest.GetFormInt("article_id", 0);
            int goods_id = XYRequest.GetFormInt("goods_id", 0);
            int quantity = XYRequest.GetFormInt("quantity", 1);
            if (article_id == 0)
            {
                context.Response.Write("{\"status\":0, \"msg\":\"您提交的商品参数有误！\"}");
                return;
            }
            //查找会员组
            int group_id = 0;
            Model.users groupModel = new Web.UI.BasePage().GetUserInfo();
            if (groupModel != null)
            {
                group_id = groupModel.group_id;
            }
            //统计购物车
            Web.UI.ShopCart.Add(article_id, goods_id, quantity);
            Model.cart_total cartModel = Web.UI.ShopCart.GetTotal(group_id);
            context.Response.Write("{\"status\":1, \"msg\":\"商品已成功添加到购物车！\", \"quantity\":" + cartModel.total_quantity + ", \"amount\":" + cartModel.real_amount + "}");
            return;
        }
        #endregion

        #region 加入结账商品=================================
        private void cart_goods_buy(HttpContext context)
        {
            string jsonData = XYRequest.GetFormString("jsondata");
            if (string.IsNullOrEmpty(jsonData))
            {
                context.Response.Write("{\"status\":0, \"msg\":\"商品传输参数不正确！\"}");
                return;
            }
            List<Model.cart_keys> ls = (List<Model.cart_keys>)JsonHelper.JSONToObject<List<Model.cart_keys>>(jsonData);
            if (ls != null)
            {
                Utils.CookieWrite(XYKeys.COOKIE_SHOPPING_BUY, jsonData); //暂放在清单
                context.Response.Write("{\"status\":1, \"msg\":\"商品已成功加入购物清单！\"}");
                return;
            }
            context.Response.Write("{\"status\":0, \"msg\":\"商品数据传输不正确！\"}");
            return;
        }
        #endregion

        #region 修改购物车商品===============================
        private void cart_goods_update(HttpContext context)
        {
            int article_id = XYRequest.GetFormInt("article_id", 0);
            int goods_id = XYRequest.GetFormInt("goods_id", 0);
            int quantity = XYRequest.GetFormInt("quantity", 0);
            if (article_id == 0)
            {
                context.Response.Write("{\"status\":0, \"msg\":\"您提交的商品参数有误！\"}");
                return;
            }
            if (quantity == 0)
            {
                context.Response.Write("{\"status\":0, \"msg\":\"购买数量不能小于1！\"}");
                return;
            }
            Model.cart_keys model = Web.UI.ShopCart.Update(article_id, quantity);
            if (model != null)
            {
                context.Response.Write("{\"status\":1, \"msg\":\"商品数量修改成功！\", \"article_id\":" + model.article_id + ", \"quantity\":" + model.quantity + "}");
                return;
            }
            context.Response.Write("{\"status\":0, \"msg\":\"更新失败，请检查操作是否有误！\"}");
            return;
        }
        #endregion

        #region 删除购物车商品===============================
        private void cart_goods_delete(HttpContext context)
        {
            int clear = XYRequest.GetFormInt("clear", 0);
            int article_id = XYRequest.GetFormInt("article_id", 0);
            int goods_id = XYRequest.GetFormInt("goods_id", 0);
            if (clear == 1)
            {
                Web.UI.ShopCart.Clear(); //清空购物车
                context.Response.Write("{\"status\":1, \"msg\":\"购物车清空成功！\"}");
                return;
            }
            if (article_id == 0)
            {
                context.Response.Write("{\"status\":0, \"msg\":\"您提交的商品参数有误！\"}");
                return;
            }
            Web.UI.ShopCart.Clear(article_id, goods_id);
            context.Response.Write("{\"status\":1, \"msg\":\"商品移除成功！\"}");
            return;
        }
        #endregion

        #region 保存购物订单=================================
        private void order_save(HttpContext context)
        {
            //获取传参信息===================================
            string hideGoodsJson = Utils.CookieGet(XYKeys.COOKIE_SHOPPING_BUY); //获取商品JSON数据
            string sitepath = XYRequest.GetQueryString("site"); //站点目录
            int payment_id = XYRequest.GetFormInt("payment_id");
            int express_id = XYRequest.GetFormInt("express_id");
            int is_invoice = XYRequest.GetFormInt("is_invoice", 0);
            string accept_name = Utils.ToHtml(XYRequest.GetFormString("accept_name"));
            string province = Utils.ToHtml(XYRequest.GetFormString("province"));
            string city = Utils.ToHtml(XYRequest.GetFormString("city"));
            string area = Utils.ToHtml(XYRequest.GetFormString("area"));
            string address = Utils.ToHtml(XYRequest.GetFormString("address"));
            string telphone = Utils.ToHtml(XYRequest.GetFormString("telphone"));
            string mobile = Utils.ToHtml(XYRequest.GetFormString("mobile"));
            string email = Utils.ToHtml(XYRequest.GetFormString("email"));
            string post_code = Utils.ToHtml(XYRequest.GetFormString("post_code"));
            string message = Utils.ToHtml(XYRequest.GetFormString("message"));
            string invoice_title = Utils.ToHtml(XYRequest.GetFormString("invoice_title"));
            Model.orderconfig orderConfig = new BLL.orderconfig().loadConfig(); //获取订单配置

            //检查传参信息===================================
            if (string.IsNullOrEmpty(hideGoodsJson))
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，无法获取商品信息！\"}");
                return;
            }
            //检查站点目录
            if (string.IsNullOrEmpty(sitepath))
            {
                context.Response.Write("{\"status\": 0, \"msg\": \"错误提示：站点传输参数不正确！\"}");
                return;
            }
            if (express_id == 0)
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，请选择配送方式！\"}");
                return;
            }
            if (payment_id == 0)
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，请选择支付方式！\"}");
                return;
            }
            Model.express expModel = new BLL.express().GetModel(express_id);
            if (expModel == null)
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，配送方式不存在或已删除！\"}");
                return;
            }
            //检查支付方式
            Model.payment payModel = new BLL.payment().GetModel(payment_id);
            if (payModel == null)
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，支付方式不存在或已删除！\"}");
                return;
            }
            //检查收货人
            if (string.IsNullOrEmpty(accept_name))
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，请输入收货人姓名！\"}");
                return;
            }
            //检查手机和电话
            if (string.IsNullOrEmpty(telphone) && string.IsNullOrEmpty(mobile))
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，请输入收货人联系电话或手机！\"}");
                return;
            }
            //检查地区
            if (string.IsNullOrEmpty(province) && string.IsNullOrEmpty(city))
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，请选择您所在的省市区！\"}");
                return;
            }
            //检查地址
            if (string.IsNullOrEmpty(address))
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，请输入详细的收货地址！\"}");
                return;
            }
            //如果开启匿名购物则不检查会员是否登录
            int user_id = 0;
            int user_group_id = 0;
            string user_name = string.Empty;
            //检查用户是否登录
            Model.users userModel = new Web.UI.BasePage().GetUserInfo();
            if (userModel != null)
            {
                user_id = userModel.id;
                user_group_id = userModel.group_id;
                user_name = userModel.user_name;
            }
            if (orderConfig.anonymous == 0 && userModel == null)
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，用户尚未登录或已超时！\"}");
                return;
            }
            //获取商品信息==================================
            List<Model.cart_keys> iList = (List<Model.cart_keys>)JsonHelper.JSONToObject<List<Model.cart_keys>>(hideGoodsJson);
            List<Model.cart_items> goodsList = ShopCart.ToList(iList, user_group_id); //商品列表
            Model.cart_total goodsTotal = ShopCart.GetTotal(goodsList); //商品统计
            if (goodsList == null)
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，商品为空，无法结算！\"}");
                return;
            }
            //保存订单=======================================
            Model.orders model = new Model.orders();
            model.order_no = "B" + Utils.GetOrderNumber(); //订单号B开头为商品订单
            model.user_id = user_id;
            model.user_name = user_name;
            model.payment_id = payment_id;
            model.express_id = express_id;
            model.accept_name = accept_name;
            model.area = province + "," + city + "," + area; //省市区以逗号相隔
            model.address = address;
            model.telphone = telphone;
            model.mobile = mobile;
            model.message = message;
            model.email = email;
            model.post_code = post_code;
            model.is_invoice = is_invoice;
            model.payable_amount = goodsTotal.payable_amount;
            model.real_amount = goodsTotal.real_amount;
            model.express_status = 1;
            model.express_fee = expModel.express_fee; //物流费用
            //是否先款后货
            if (payModel.type == 1)
            {
                model.payment_status = 1; //标记未付款
                if (payModel.poundage_type == 1 && payModel.poundage_amount > 0) //百分比
                {
                    model.payment_fee = model.real_amount * payModel.poundage_amount / 100;
                }
                else //固定金额
                {
                    model.payment_fee = payModel.poundage_amount;
                }
            }
            //是否开具发票
            if (model.is_invoice == 1)
            {
                model.invoice_title = invoice_title;
                if (orderConfig.taxtype == 1 && orderConfig.taxamount > 0) //百分比
                {
                    model.invoice_taxes = model.real_amount * orderConfig.taxamount / 100;
                }
                else //固定金额
                {
                    model.invoice_taxes = orderConfig.taxamount;
                }
            }
            //订单总金额=实付商品金额+运费+支付手续费+税金
            model.order_amount = model.real_amount + model.express_fee + model.payment_fee + model.invoice_taxes;
            //购物积分,可为负数
            model.point = goodsTotal.total_point;
            model.add_time = DateTime.Now;
            //商品详细列表
            List<Model.order_goods> gls = new List<Model.order_goods>();
            foreach (Model.cart_items item in goodsList)
            {
                //检查库存数量
                if (new BLL.article().GetStockQuantity(item.article_id) < item.quantity)
                {
                    context.Response.Write("{\"status\":0, \"msg\":\"订单中某个商品库存不足，请修改重试！\"}");
                    return;
                }
                //添加进订单列表
                gls.Add(new Model.order_goods
                {
                    article_id = item.article_id,
                    goods_no = item.goods_no,
                    goods_title = item.title,
                    img_url = item.img_url,
                    spec_text = item.spec_text,
                    goods_price = item.sell_price,
                    real_price = item.user_price,
                    quantity = item.quantity,
                    point = item.point
                });
            }
            model.order_goods = gls;
            int result = new BLL.orders().Add(model);
            if (result < 1)
            {
                context.Response.Write("{\"status\":0, \"msg\":\"订单保存发生错误，请联系管理员！\"}");
                return;
            }
            //扣除积分
            if (model.point < 0)
            {
                new BLL.user_point_log().Add(model.user_id, model.user_name, model.point, "积分换购，订单号：" + model.order_no, false);
            }
            //删除购物车对应的商品
            Web.UI.ShopCart.Clear(iList);
            //清空结账清单
            Utils.CookieWrite(XYKeys.COOKIE_SHOPPING_BUY, "");
            //提交成功，返回URL
            context.Response.Write("{\"status\":1, \"url\":\""
                + new Web.UI.BasePage().getlink(sitepath, new Web.UI.BasePage().linkurl("payment", "?action=confirm&order_no=" + model.order_no)) + "\", \"msg\":\"恭喜您，订单已成功提交！\"}");
            return;
        }
        #endregion

        #region 用户取消订单=================================
        private void order_cancel(HttpContext context)
        {
            //检查用户是否登录
            Model.users userModel = new BasePage().GetUserInfo();
            if (userModel == null)
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，用户尚未登录或已超时！\"}");
                return;
            }
            //检查订单是否存在
            string order_no = XYRequest.GetQueryString("order_no");
            Model.orders orderModel = new BLL.orders().GetModel(order_no);
            if (order_no == "" || orderModel == null)
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，订单号不存在或已删除！\"}");
                return;
            }
            //检查是否自己的订单
            if (userModel.id != orderModel.user_id)
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，不能取消别人的订单状态！\"}");
                return;
            }
            //检查订单状态
            if (orderModel.status > 1)
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，订单不是生成状态，不能取消！\"}");
                return;
            }
            bool result = new BLL.orders().UpdateField(order_no, "status=4");
            if (!result)
            {
                context.Response.Write("{\"status\":0, \"msg\":\"对不起，操作过程中发生不可遇知的错误！\"}");
                return;
            }
            //如果是积分换购则返还积分
            if (orderModel.point < 0)
            {
                new BLL.user_point_log().Add(orderModel.user_id, orderModel.user_name, -1 * orderModel.point, "取消订单，返还换购积分，订单号：" + orderModel.order_no, false);
            }
            context.Response.Write("{\"status\":1, \"msg\":\"取消订单成功！\"}");
            return;
        }
        #endregion

        #region 统计及输出阅读次数===========================
        private void view_article_click(HttpContext context)
        {
            int article_id = XYRequest.GetInt("id", 0);
            int click = XYRequest.GetInt("click", 0);
            int hide = XYRequest.GetInt("hide", 0);
            int count = 0;
            if (article_id > 0)
            {
                BLL.article bll = new BLL.article();
                count = bll.GetClick(article_id);
                if (click > 0)
                {
                    bll.UpdateField(article_id, "click=click+1");
                }
            }
            if (hide == 0)
            {
                context.Response.Write("document.write('" + count + "');");
            }
        }
        #endregion

        #region 输出评论总数=================================
        private void view_comment_count(HttpContext context)
        {
            int article_id = XYRequest.GetInt("id", 0);
            int count = 0;
            if (article_id > 0)
            {
                count = new BLL.article_comment().GetCount("is_lock=0 and article_id=" + article_id);
            }
            context.Response.Write("document.write('" + count + "');");
        }
        #endregion

        #region 输出附件下载总数=============================
        private void view_attach_count(HttpContext context)
        {
            int id = XYRequest.GetInt("id", 0);
            string view = XYRequest.GetString("view");
            int count = 0;
            if (id > 0)
            {
                if (view.ToLower() == "count")
                {
                    count = new BLL.article_attach().GetCountNum(id);
                }
                else
                {
                    count = new BLL.article_attach().GetDownNum(id);
                }
            }
            context.Response.Write("document.write('" + count + "');");
        }
        #endregion

        #region 输出购物车总数===============================
        private void view_cart_count(HttpContext context)
        {
            context.Response.Write("document.write('" + Web.UI.ShopCart.GetQuantityCount() + "');");
        }
        #endregion

        #region 通用外理方法=================================

        #region 校检网站验证码===============================
        private string verify_code(HttpContext context, string strcode)
        {
            if (string.IsNullOrEmpty(strcode))
            {
                return "{\"status\":0, \"msg\":\"对不起，请输入验证码！\"}";
            }
            if (context.Session[XYKeys.SESSION_CODE] == null)
            {
                return "{\"status\":0, \"msg\":\"对不起，验证码超时或已过期！\"}";
            }
            if (strcode.ToLower() != (context.Session[XYKeys.SESSION_CODE].ToString()).ToLower())
            {
                return "{\"status\":0, \"msg\":\"您输入的验证码与系统的不一致！\"}";
            }
            context.Session[XYKeys.SESSION_CODE] = null;
            return "success";
        }
        #endregion

        #region 校检手机验证码===============================
        private string verify_sms_code(HttpContext context, string strcode)
        {
            if (string.IsNullOrEmpty(strcode))
            {
                return "{\"status\":0, \"msg\":\"对不起，请输入验证码！\"}";
            }
            if (context.Session[XYKeys.SESSION_SMS_CODE] == null)
            {
                return "{\"status\":0, \"msg\":\"对不起，验证码超时或已过期！\"}";
            }
            if (strcode.ToLower() != (context.Session[XYKeys.SESSION_SMS_CODE].ToString()).ToLower())
            {
                return "{\"status\":0, \"msg\":\"您输入的验证码与系统的不一致！\"}";
            }
            context.Session[XYKeys.SESSION_SMS_CODE] = null;
            return "success";
        }
        #endregion

        #region 邀请注册处理方法=============================
        private string verify_invite_reg(string user_name, string invite_code)
        {
            if (string.IsNullOrEmpty(invite_code))
            {
                return "{\"status\":0, \"msg\":\"邀请码不能为空！\"}";
            }
            BLL.user_code codeBll = new BLL.user_code();
            Model.user_code codeModel = codeBll.GetModel(invite_code);
            if (codeModel == null)
            {
                return "{\"status\":0, \"msg\":\"邀请码不正确或已过期！\"}";
            }
            if (userConfig.invitecodecount > 0)
            {
                if (codeModel.count >= userConfig.invitecodecount)
                {
                    codeModel.status = 1;
                    return "{\"status\":0, \"msg\":\"该邀请码已经被使用！\"}";
                }
            }
            //检查是否给邀请人增加积分
            if (userConfig.pointinvitenum > 0)
            {
                new BLL.user_point_log().Add(codeModel.user_id, codeModel.user_name, userConfig.pointinvitenum, "邀请用户【" + user_name + "】注册获得积分", true);
            }
            //更改邀请码状态
            codeModel.count += 1;
            codeBll.Update(codeModel);
            return "success";
        }
        #endregion

        #region 发送手机短信验证码===========================
        private string send_verify_sms_code(HttpContext context, string mobile)
        {
            //检查手机
            if (string.IsNullOrEmpty(mobile))
            {
                return "{\"status\":0, \"msg\":\"发送失败，请填写手机号码！\"}";
            }
            //检查是否过期
            string cookie = Utils.CookieGet(XYKeys.COOKIE_USER_MOBILE);
            if (cookie == mobile)
            {
                return "{\"status\":1, \"time\":\"" + userConfig.regsmsexpired + "\", \"msg\":\"已发送短信，" + userConfig.regsmsexpired + "分钟后再试！\"}";
            }
            Model.sms_template smsModel = new BLL.sms_template().GetModel("usercode"); //取得短信内容
            if (smsModel == null)
            {
                return "{\"status\":0, \"msg\":\"发送失败，短信模板不存在，请联系管理员！\"}";
            }
            string strcode = Utils.Number(4); //随机验证码
            //替换标签
            string msgContent = smsModel.content;
            msgContent = msgContent.Replace("{webname}", siteConfig.name);
            msgContent = msgContent.Replace("{weburl}", siteConfig.domain);
            msgContent = msgContent.Replace("{webtel}", siteConfig.tel);
            msgContent = msgContent.Replace("{code}", strcode);
            msgContent = msgContent.Replace("{valid}", userConfig.regsmsexpired.ToString());
            //发送短信
            string tipMsg = string.Empty;
            bool result = new BLL.sms_message().Send(mobile, msgContent, 1, out tipMsg);
            if (!result)
            {
                return "{\"status\":0, \"msg\":\"发送失败，" + tipMsg + "\"}";
            }
            //写入SESSION，保存验证码
            context.Session[XYKeys.SESSION_SMS_CODE] = strcode;
            Utils.CookieWrite(XYKeys.COOKIE_USER_MOBILE, mobile, userConfig.regsmsexpired); //规定时间内无重复发送
            return "success";
        }
        #endregion

        #region Email验证发送邮件============================
        private string send_verify_email(string site, Model.users userModel)
        {
            //生成随机码
            string strcode = Utils.GetCheckCode(20);
            BLL.user_code codeBll = new BLL.user_code();
            Model.user_code codeModel;
            //检查是否重复提交
            codeModel = codeBll.GetModel(userModel.user_name, XYEnums.CodeEnum.RegVerify.ToString(), "d");
            if (codeModel == null)
            {
                codeModel = new Model.user_code();
                codeModel.user_id = userModel.id;
                codeModel.user_name = userModel.user_name;
                codeModel.type = XYEnums.CodeEnum.RegVerify.ToString();
                codeModel.str_code = strcode;
                codeModel.eff_time = DateTime.Now.AddDays(userConfig.regemailexpired);
                codeModel.add_time = DateTime.Now;
                new BLL.user_code().Add(codeModel);
            }
            //获得邮件内容
            Model.mail_template mailModel = new BLL.mail_template().GetModel("regverify");
            if (mailModel == null)
            {
                return "{\"status\":0, \"msg\":\"邮件发送失败，邮件模板内容不存在！\"}";
            }
            //替换模板内容
            string titletxt = mailModel.maill_title;
            string bodytxt = mailModel.content;
            titletxt = titletxt.Replace("{webname}", siteConfig.name);
            titletxt = titletxt.Replace("{username}", userModel.user_name);
            bodytxt = bodytxt.Replace("{webname}", siteConfig.name);
            bodytxt = bodytxt.Replace("{webtel}", siteConfig.tel);
            bodytxt = bodytxt.Replace("{weburl}", siteConfig.domain);
            bodytxt = bodytxt.Replace("{username}", userModel.user_name);
            bodytxt = bodytxt.Replace("{valid}", userConfig.regemailexpired.ToString());
            bodytxt = bodytxt.Replace("{linkurl}", "http://" + HttpContext.Current.Request.Url.Authority.ToLower()
                + new Web.UI.BasePage().getlink(site, new Web.UI.BasePage().linkurl("register", "?action=checkmail&code=" + codeModel.str_code)));
            //发送邮件
            try
            {
                XYMail.sendMail(siteConfig.emailsmtp, siteConfig.emailssl,
                    siteConfig.emailusername,
                    DESEncrypt.Decrypt(siteConfig.emailpassword),
                    siteConfig.emailnickname,
                    siteConfig.emailfrom,
                    userModel.email,
                    titletxt, bodytxt);
            }
            catch
            {
                return "{\"status\":0, \"msg\":\"邮件发送失败，请联系本站管理员！\"}";
            }
            return "success";
        }
        #endregion

        #endregion END通用方法===============================

        public bool IsReusable
        {
            get
            {
                return false;
            }
        }
    }
}