using Senparc.Weixin;
using Senparc.Weixin.MP;
using Senparc.Weixin.MP.AdvancedAPIs;
using Senparc.Weixin.MP.AdvancedAPIs.TemplateMessage;
using Senparc.Weixin.MP.Containers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace XYcms.Test
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string appId = "wxe1e9a8a3f18a05b0";
            string appSecret = "0929c3dccd9ab0da1d8974bbf8e79d72";

            //根据appId判断获取
            if (!AccessTokenContainer.CheckRegistered(appId))    //检查是否已经注册    
            {
                AccessTokenContainer.RegisterAsync(appId, appSecret);    //如果没有注册则进行注册    
            }



            //获取普通access_token
            string access_token = AccessTokenContainer.GetAccessTokenResult(appId).access_token; //AccessToken  
            string openId = "o6LBp581ZZDkwVN886nwdPqRg9zg";   //用户openId  
            string templateId = "khG2pcwsp9ooX49GMTFCXFwewmllAWrRokBZKIwXpro";   //模版id  
            string linkUrl = "";    //点击详情后跳转后的链接地址，为空则不跳转  

            //为模版中的各属性赋值  
            var templateData = new ProductTemplateData()
            {
                first = new TemplateDataItem("您好，您的报名信息已审核！", "#000000"),
                keyword1 = new TemplateDataItem("幼升小信息采集", "#000000"),
                keyword2 = new TemplateDataItem("成功", "#000000"),
                remark = new TemplateDataItem(DateTime.Now.ToString(), "#000000")
            };


            SendTemplateMessageResult sendResult = TemplateApi.SendTemplateMessage(access_token, openId, templateId, linkUrl, templateData);

            //发送成功  
            if (sendResult.errcode == ReturnCode.请求成功)
            {
                Response.Write("发送成功");
            }
            else
            {
                Response.Write("出现错误：" + sendResult.errmsg);
            }
        }


        /// <summary>  
        /// 定义模版中的字段属性（需与微信模版中的一致）  
        /// </summary>  
        public class ProductTemplateData
        {
            public TemplateDataItem first { get; set; }
            public TemplateDataItem keyword1 { get; set; }
            public TemplateDataItem keyword2 { get; set; }
            public TemplateDataItem remark { get; set; }
        }
    }
}