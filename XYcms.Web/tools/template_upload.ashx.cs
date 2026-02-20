using System.IO;
using System.Web;
using System;
using System.Web.SessionState;

namespace XYcms.Web.tools
{
    /// <summary>
    /// UploadHandler 的摘要说明
    /// </summary>
    public class template_upload : IHttpHandler, IRequiresSessionState
    {

        public void ProcessRequest(HttpContext context)
        {
            //检查用户是否登录
            Model.manager userModel = new Web.UI.ManagePage().GetAdminInfo();
            if (userModel != null)
            {
                try
                {
                    context.Response.ContentType = "text/plain";
                    //接收上传后的文件
                    HttpPostedFile file = context.Request.Files["Filedata"];
                    //其他参数
                    //string somekey = context.Request["someKey"];
                    //string other = context.Request["someOtherKey"];

                    //获取文件的保存路径
                    //string uploadPath = HttpContext.Current.Server.MapPath("UploadImages" + "\\");
                    string uploadPath = context.Request.Form["uploadPath"];
                    string fullUploadPath = HttpContext.Current.Server.MapPath(uploadPath);

                    //判断上传的文件是否为空
                    if (file != null)
                    {
                        if (!Directory.Exists(fullUploadPath))
                        {
                            Directory.CreateDirectory(fullUploadPath);
                        }
                        //文件名
                        string _filename = file.FileName;
                        string _filesize = Common.Utils.FileSizeFormat(file.ContentLength);

                        //保存文件
                        file.SaveAs(fullUploadPath + "/" + _filename);
                        context.Response.Write(string.Format("{{\"code\":\"1\",\"msg\":\"上传成功\",\"filePath\":\"{0}\",\"fileName\":\"{1}\",\"filezize\":\"{2}\"}}", uploadPath + _filename, _filename, _filesize));
                    }
                    else
                    {
                        context.Response.Write("{{\"code\":\"0\",\"msg\":\"没有要上传的文件！\"}}");
                    }
                }
                catch (Exception ex)
                {
                    context.Response.Write(string.Format("{{\"code\":\"0\",\"msg\":\"{0}\"}}", ex.Message));
                }
                finally
                {
                    context.Response.End();
                }
            }
            else
            {
                context.Response.Write(string.Format("{{\"code\":\"-1\",\"msg\":\"{0}\"}}", "对不起，请登录后操作！"));
                //context.Response.Write("{\"code\": 0, \"msg\": \"对不起，请登录后操作！\"}");
                return;
            }
        }

        public bool IsReusable
        {
            get
            {
                return false;
            }
        }
    }
}