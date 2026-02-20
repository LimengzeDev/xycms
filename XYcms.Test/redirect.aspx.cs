using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Senparc.Weixin;
using Senparc.Weixin.MP.AdvancedAPIs;
using Senparc.Weixin.MP.AdvancedAPIs.OAuth;

namespace XYcms.Test
{
    public partial class redirect : System.Web.UI.Page
    {
        string appId = "wxe1e9a8a3f18a05b0";
        string appSecret = "0929c3dccd9ab0da1d8974bbf8e79d72";
        protected void Page_Load(object sender, EventArgs e)
        {
            //Response.Write(Request.QueryString["code"]);

            string code = Request.QueryString["code"];

            //获取网页授权access_token
            OAuthAccessTokenResult accessToken = OAuthApi.GetAccessToken(appId, appSecret, code);
            if (accessToken.errcode != ReturnCode.请求成功)
            {
                //重新转向授权界面
            }
            else
            {
                Session["oauthAccessToken"] = accessToken;//保存起来

                JavaScriptSerializer js = new JavaScriptSerializer();

                //Response.Write(js.Serialize(accessToken));

                //获取用户基本信息
                OAuthUserInfo userInfo = OAuthApi.GetUserInfo(accessToken.access_token, accessToken.openid);

                Response.Write(js.Serialize(userInfo));

            }


        }
    }
}