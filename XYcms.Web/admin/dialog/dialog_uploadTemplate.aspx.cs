using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using XYcms.Common;

namespace XYcms.Web.admin.dialog
{
    public partial class dialog_uploadTemplate : Web.UI.ManagePage
    {
        protected string path = string.Empty;
        string nav_name = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            path = XYRequest.GetQueryString("path");
            nav_name = XYRequest.GetQueryString("nav");

            if (!IsPostBack)
            {
                ChkAdminLevel(nav_name, XYEnums.ActionEnum.Add.ToString()); //检查权限
            }
        }
    }
}