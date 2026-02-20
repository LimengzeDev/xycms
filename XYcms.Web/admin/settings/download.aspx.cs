using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using XYcms.Common;

namespace XYcms.Web.admin.settings
{
    /// <summary>
    /// 文件下载通用页面
    /// kk 2015.10.09
    /// </summary>
    public partial class download : Web.UI.ManagePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                try
                {
                    string _filePath = "", _fileName = "";
                    if (Request.QueryString["path"] != null)
                        _filePath = Request.QueryString["path"];
                    if (Request.QueryString["name"] != null)
                        _fileName = Request.QueryString["name"];
                    downloadfile(_filePath, _fileName);
                }
                catch (Exception ex)
                {
                    JscriptMsg(ex.Message, "");
                }
            }
        }
        protected void downloadfile(string filePath, string fileName)
        {
            string fileFullPath = Server.MapPath(filePath);
            string zipFile = Server.MapPath("/temp/" + fileName);

            //SharpZipHelper.ZipFile(fileFullPath, new string[] { "about.xml" }, zipFile, 1, "", "");
            //SharpZipHelper.ZipFileDirectory(fileFullPath, zipFile);
            SharpZipHelper.ZipFile(fileFullPath + "about.xml", zipFile);


            //FileInfo fileInfo = new FileInfo(zipFile);
            //if (fileInfo.Exists)
            //{
            //    Response.Clear();
            //    Response.ClearContent();
            //    Response.ClearHeaders();
            //    Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode(fileName, System.Text.Encoding.UTF8));
            //    Response.AddHeader("Content-Length", fileInfo.Length.ToString());
            //    Response.AddHeader("Content-Transfer-Encoding", "binary");
            //    Response.ContentType = "application/octet-stream";
            //    Response.ContentEncoding = System.Text.Encoding.GetEncoding("utf-8");
            //    Response.WriteFile(fileInfo.FullName);
            //    Response.Flush();
            //    //Response.End();
            //}
            //else
            //{
            //    JscriptMsg("资源不存在！", "");
            //}
        }
    }
}