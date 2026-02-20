using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using XYcms.Common;

namespace XYcms.Web.Controllers
{
    [RoutePrefix("api/config")]
    public class ConfigController : ApiBaseController
    {
        #region 获取系统配置信息

        //默认路由
        public IHttpActionResult GetConfig()
        {
            DataResult result = new DataResult();
            result.code = (int)CodeTable.ResultCode.Succeed;
            result.msg = "成功";
            try
            {
                //用户头像
                string _avatar = "/admin/images/avatar.jpg";
                //if (Utils.FileExists(AdminInfo..Avatar))
                //    _avatar = UserInfo.Avatar;

                //Logo
                string _logo = "/admin/images/logo.png";
                if (Utils.FileExists(siteConfig.logo))
                    _logo = siteConfig.logo;

                var _config = new
                {
                    info = new
                    {
                        title = "后台管理系统", // siteConfig.name,
                        company = siteConfig.company,
                        website = "http://" + siteConfig.domain,
                        logo = _logo,
                        realName="您好，"+AdminInfo.real_name,
                        roleName= new XYcms.BLL.manager_role().GetTitle(AdminInfo.role_id),
                        avatar = _avatar,
                    },
                    menu = new
                    {
                        data = "/api/menu/GetMenuTree",
                        method = "GET",
                        accordion = true,
                        collapse = false,
                        control = true,
                        select = "0",//默认选择哪个选项卡id
                        async = true

                    },
                    tab = new
                    {
                        enable = true,
                        keepState = true,
                        session = true,
                        preload = false,
                        max = "30",
                        index = new
                        {
                            id = "0",
                            href = "/admin/center.aspx",
                            title = "首页"
                        }
                    },
                    theme = new
                    {
                        defaultColor = "1",
                        defaultMenu = "dark-theme",
                        defaultHeader = "light-theme",
                        allowCustom = true,
                        banner = false

                    },
                    colors = new[]
                    {
                           new {
                                id="1",
                                color= "#2d8cf0",
                                second= "#ecf5ff"
                            },
                            new{
                                id="2",
                                color= "#36b368",
                                second= "#f0f9eb"
                            },
                            new{
                                id= "3",
                                color="#f6ad55",
                                second= "#fdf6ec"
                            },
                            new{
                                id= "4",
                                color= "#f56c6c",
                                second= "#fef0f0"
                            },
                            new{
                                id= "5",
                                color= "#3963bc",
                                second= "#ecf5ff"
                            }
                    },
                    other = new
                    {
                        keepLoad = "1200",
                        autoHead = false,
                        footer = false
                    },
                    header = new
                    {
                        message = ""
                    }
                };

                result.data = _config;
            }
            catch (Exception ex)
            {
                result.code = (int)CodeTable.ResultCode.Error;
                result.msg = "发生错误：" + ex.Message;
            }
            return Ok(result);
        }
        #endregion
    }
}
