using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using XYcms.Common;

namespace XYcms.Web.admin.dialog
{
    public partial class dialog_uploadTemplateFile : Web.UI.ManagePage
    {
        protected string path = string.Empty;
        string nav_name = string.Empty;
        protected string log = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            path = XYRequest.GetQueryString("path");
            nav_name = XYRequest.GetQueryString("nav");

            if (nav_name.Contains("plugin"))
            {
                log = $"插件[path:{path}]，上传模板文件";
            }
            else
            {
                log = $"站点[path:{path}]，上传模板文件";
            }

            if (!IsPostBack)
            {
                ChkAdminLevel(nav_name, XYEnums.ActionEnum.Add.ToString()); //检查权限
            }
        }
    }
}