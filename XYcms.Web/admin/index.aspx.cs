using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using XYcms.Common;

namespace XYcms.Web.admin
{
    public partial class index : Web.UI.ManagePage
    {
        protected Model.manager admin_info; //管理员信息

        BLL.sites bll_config = new BLL.sites();
        //当前访问域名，默认http://localhost
        string _domain = "localhost";

        protected void Page_Load(object sender, EventArgs e)
        {
            _domain = Request.Url.Authority.ToLower();

            //检查授权码（针对无外网访问api的验证，如：堡垒机）
            //CheckRegisterCode();

            //检查配置信息（ 针对能外网访问api的验证）
            //CheckConfig();

            if (!Page.IsPostBack)
            {
                admin_info = GetAdminInfo();
            }
        }


        #region 针对无外网访问api的验证，如：堡垒机（只验证加密过的授权码，到期则更换授权码）
        /// <summary>
        /// 检查授权码
        /// </summary>
        private void CheckRegisterCode()
        {
            try
            {
                //优先读取当前机构
                Model.sites model_config = bll_config.GetModelByDomain(_domain);
                if (model_config != null)
                {
                    //验证授权码
                    try
                    {
                        string _RegisterCode = DESEncrypt.Decrypt(model_config.RegisterCode, CodeTable.EncryptKeyXYSys + "*" + CodeTable.EncryptKeyXYNormal);
                        JavaScriptSerializer js = new JavaScriptSerializer();
                        Model.RegisterCode model_RC = js.Deserialize<Model.RegisterCode>(_RegisterCode);
                        //验证授权码中的域名
                        if (model_RC.Domain.ToLower().Trim() != _domain.ToLower().Trim())
                        {
                            ShowMsg("消息", "网站授权码不匹配！", true);
                        }
                        else
                        {
                            if (DateTime.Now > model_RC.ExpireTime) //过期
                            {
                                if (model_RC.ExpireDo == 2) //过期仍可使用
                                {
                                    ShowMsg("服务过期提醒", model_RC.ExpireContent, false);
                                }
                                else if (model_RC.ExpireDo == 1)  //过期不可使用
                                {
                                    ShowMsg("服务过期提醒", model_RC.ExpireContent, true);
                                }
                            }
                            else if (DateTime.Now > (model_RC.ExpireTime.AddDays(-model_RC.PromptDays))) //未过期，到了提醒时间
                            {
                                ShowMsg("服务将要到期提醒", model_RC.PromptContent, false);
                            }
                        }
                    }
                    catch
                    {
                        ShowMsg("消息", "网站授权码不正确！", true);
                    }
                }
                else
                {
                    ShowMsg("消息", "网站配置信息不存在或错误！", true);
                }
            }
            catch (Exception ex)
            {
                ShowMsg("消息", string.Format("错误：{0}", ex.Message.Replace("\r\n", "")), true);
                return;
            }
        }
        #endregion

        #region 针对能外网访问api的验证，检查配置信息
        /// <summary>
        /// 检查配置信息
        /// </summary>
        private void CheckConfig()
        {
            //优先读取当前机构
            Model.sites model_config = bll_config.GetModelByDomain(_domain);
            if (model_config != null)
            {
                CheckAuthResult(model_config);
            }
            else
            {
                ShowMsg("消息", "配置信息不存在或错误！", true);
            }
        }

        //处理认证结果信息
        private void CheckAuthResult(Model.sites model_config)
        {
            try
            {
                string _authResult = DESEncrypt.Decrypt(model_config.AuthResult, CodeTable.EncryptKeyXYSys);
                if (!string.IsNullOrWhiteSpace(_authResult))
                {
                    JavaScriptSerializer js = new JavaScriptSerializer();
                    Model.AuthResult model_AR = js.Deserialize<Model.AuthResult>(_authResult);
                    if (model_AR.IsExpire == 1) //过期
                    {
                        if (model_AR.ExpireDo == 2) //过期仍可使用
                        {
                            ShowMsg("服务过期提醒", model_AR.ExpireContent, false);
                        }
                        else if (model_AR.ExpireDo == 1)  //过期不可使用
                        {
                            ShowMsg("服务过期提醒", model_AR.ExpireContent, true);
                        }
                    }
                    else if (model_AR.IsPrompt == 1) //将要过期
                    {
                        ShowMsg("服务将要到期提醒", model_AR.PromptContent, false);
                    }
                }
                else
                {
                    Response.Redirect("/admin/logout.aspx");
                }
            }
            catch
            {
                Response.Redirect("/admin/logout.aspx");
            }
        }
        #endregion

        #region layer弹出框消息
        /// <summary>
        /// layer弹出框消息
        /// </summary>
        /// <param name="title">弹出框标题</param>
        /// <param name="content">弹出框内容</param>
        /// <param name="isLogout">点击确定按钮是否退出系统</param>
        private void ShowMsg(string title, string content, bool isLogout)
        {
            if (isLogout)
            {
                MessageBox.ResponseScript(this, string.Format(@"layer.open({{
                    type: 0,
                    title: '{0}',
                    shadeClose: false,
                    closeBtn: false,
                    btn:['知道了'],
                    yes: function(index, layero){{
                            window.location.href='/admin/logout.aspx';
                    }},
                    anim:5,
                    shade:[1,'#458ACB'],
                    offset: '80px',
                    zIndex:{1},
                    content: '{2}'
                }});", title, DateTime.Now.ToString("yyyyMMdd"), content));
            }
            else
            {
                MessageBox.ResponseScript(this, string.Format(@"layer.open({{
                    type: 0,
                    title: '{0}',
                    shadeClose: false,
                    closeBtn: false,
                    btn:'知道了',
                    anim:5,
                    shade:[1,'#458ACB'],
                    offset: '80px',
                    zIndex:{1},
                    content: '{2}'
                }});", title, DateTime.Now.ToString("yyyyMMdd"), content));
            }
        }
        #endregion

        #region 安全退出
        protected void lbtnExit_Click(object sender, EventArgs e)
        {
            //更新一下站点信息缓存
            CacheHelper.Remove(XYKeys.CACHE_SITE_INFO_F(siteConfig.id));

            //清除Session
            Session[XYKeys.SESSION_ADMIN_INFO] = null;
            Session.Clear();
            Session.Abandon();
            //Utils.WriteCookie("UserName", "XYcms", -14400);

            //清除cookie
            HttpCookie aCookie;
            string cookieName;
            int limit = Request.Cookies.Count;
            for (int i = 0; i < limit; i++)
            {
                cookieName = Request.Cookies[i].Name;
                //article_list_view（内容显示方式）的cookie不清除
                if (cookieName != "article_list_view")
                {
                    aCookie = new HttpCookie(cookieName);
                    aCookie.Value = "";
                    aCookie.Expires = DateTime.Now.AddDays(-1);
                    Response.Cookies.Add(aCookie);
                }
            }
            Response.Redirect("/admin/login.html");
        } 
        #endregion

    }
}