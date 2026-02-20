using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace XYcms.Web
{
    public partial class error : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.QueryString["id"] != null)
            {
                switch (Request.QueryString["id"].ToString())
                {
                    case "-1":
                        this.pl_action.Visible = true;
                        break;
                    case "-2":
                        this.pl_loginout.Visible = true;
                        break;
                    case "1":
                        ltlMessage.Text = "错误代码1：Url参数错误!";
                        break;
                    case "403":
                        ltlMessage.Text = "错误代码403";
                        break;
                    case "404":
                        ltlMessage.Text = "错误代码404";
                        break;
                    case "500":
                        ltlMessage.Text = "错误代码500";
                        break;
                    case "701":
                        ltlMessage.Text = "错误代码701:错误的密文！";
                        break;
                    case "101":
                        ltlMessage.Text = "错误代码101：错误的用户或密码！";
                        break;
                    default:
                        break;
                }
            }
            else
            {
            }
            if (Session["SiteError"] != null)
            {
                ltlMessage.Text = Session["SiteError"].ToString();
            }
            else
            {
                ltlMessage.Text = "错误页面！";
            }
        }
    }
}