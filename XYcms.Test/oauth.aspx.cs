using Senparc.Weixin.MP.AdvancedAPIs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace XYcms.Test
{
    public partial class oauth : System.Web.UI.Page
    {
        string appId = "wxe1e9a8a3f18a05b0";
        string appSecret = "0929c3dccd9ab0da1d8974bbf8e79d72";
        protected void Page_Load(object sender, EventArgs e)
        {
            string redirect_uri = "http://wx.jianfangkk.com/m/p/redirect.aspx";
            //state 也是下面的方法需要的参数，这个参数是可以自定义的
            string state = "wx" + DateTime.Now.Millisecond;
            string redirect = OAuthApi.GetAuthorizeUrl(appId, redirect_uri, state, Senparc.Weixin.MP.OAuthScope.snsapi_userinfo);
            Response.Redirect(redirect);
        }
    }
}