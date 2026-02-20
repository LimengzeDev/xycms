using System;
using System.Collections;
using System.IO;
using System.Collections.Generic;
using System.Web.SessionState;
using System.Web;
using System.Text.RegularExpressions;
using XYcms.Common;
using XYcms.Web.UI;
using System.Net;
using System.Linq;

namespace XYcms.Web.tools
{
    /// <summary>
    /// 文件上传处理页
    /// </summary>
    public class upload_ajax : IHttpHandler, IRequiresSessionState
    {
        int site_id = 0;
        public void ProcessRequest(HttpContext context)
        {
            //检查用户是否登录
            Model.manager userModel = new Web.UI.ManagePage().GetAdminInfo();
            if (userModel != null)
            {
                //取得处事类型
                string action = XYRequest.GetQueryString("action");
                site_id = XYRequest.GetQueryInt("site_id", 0);

                switch (action)
                {
                    case "Base64File": //Base64文件处理
                        Base64File(context);
                        break;
                    case "BlobFile": //Blob文件处理
                        BlobFile(context);
                        break;
                    case "WebFile": //粘贴网络文件处理
                        WebFile(context);
                        break;
                    case "LocalFile": //粘贴本地文件处理(如word)
                        LocalFile(context);
                        break;
                    case "EditorFile": //编辑器文件
                        EditorFile(context);
                        break;
                    case "ManagerFile": //管理文件
                        ManagerFile(context);
                        break;
                    default: //普通上传
                        UpLoadFile(context);
                        break;
                }
            }
            else
            {
                context.Response.Write("{\"code\": -1, \"msg\": \"对不起，请登录后操作！\"}");
            }

        }

        #region 上传文件处理===================================
        private void UpLoadFile(HttpContext context)
        {
            //Model.siteconfig siteConfig = new BLL.siteconfig().loadConfig();
            Model.sites siteConfig = new BLL.sites().GetModelCache(); //系统配置信息
            string _delfile = XYRequest.GetString("DelFilePath");
            HttpPostedFile _upfile = context.Request.Files["Filedata"];
            bool _iswater = false; //默认不打水印
            bool _isthumbnail = false; //默认不生成缩略图

            if (XYRequest.GetQueryString("IsWater") == "1")
                _iswater = true;
            if (XYRequest.GetQueryString("IsThumbnail") == "1")
                _isthumbnail = true;
            if (_upfile == null)
            {
                context.Response.Write("{\"status\": 0, \"msg\": \"请选择要上传文件！\"}");
                return;
            }
            UpLoad upFiles = new UpLoad(site_id);
            string msg = upFiles.fileSaveAs(_upfile, _isthumbnail, _iswater);
            //删除已存在的旧文件，旧文件不为空且应是上传文件，防止跨目录删除
            if (!string.IsNullOrEmpty(_delfile) && _delfile.IndexOf("../") == -1
                && _delfile.ToLower().StartsWith(siteConfig.webpath.ToLower() + siteConfig.filepath.ToLower()))
            {
                //删除大图
                Utils.DeleteUpFile(_delfile);
                //删除缩略图
                string cover_url_name = _delfile.Split('/').Last();
                string cover_url_thumb = _delfile.Replace(cover_url_name, "thumb_" + cover_url_name);
                Utils.DeleteUpFile(cover_url_thumb);
            }
            //返回成功信息
            context.Response.Write(msg);
        }
        #endregion

        #region 粘贴板中的截图处理===================================
        private void Base64File(HttpContext context)
        {
            string _returnUrl = "";
            UpLoad upFiles = new UpLoad(site_id);
            _returnUrl = upFiles.Base64SaveAs(context.Request.Form["file"]);
            if (!File.Exists(Utils.GetMapPath(_returnUrl)))
            {
                _returnUrl = "";
            }
            context.Response.Write(_returnUrl);
        }
        private void BlobFile(HttpContext context)
        {
            string _returnUrl = "";
            UpLoad upFiles = new UpLoad(site_id);
            _returnUrl = upFiles.BlobSaveAs(context.Request.Files["file"]);
            if (!File.Exists(Utils.GetMapPath(_returnUrl)))
            {
                _returnUrl = "";
            }
            context.Response.Write(_returnUrl);
        }
        #endregion

        #region 粘贴网络图片处理===================================
        private void WebFile(HttpContext context)
        {
            string _returnUrl = "";
            string _url = context.Request.Form["url"];
             
            UpLoad upFiles = new UpLoad(site_id);
            _returnUrl = upFiles.remoteSaveAs(_url);
            if (!File.Exists(Utils.GetMapPath(_returnUrl)))
            {
                _returnUrl = "";
            }
            context.Response.Write(_returnUrl);
        }
        #endregion

        #region 粘贴本地图片处理(无效)===================================
        private void LocalFile(HttpContext context)
        {
            string _returnUrl = "";
            string _url = context.Request.Form["url"].Replace("file://","");
             
            UpLoad upFiles = new UpLoad(site_id);
            _returnUrl = upFiles.remoteSaveAs(_url);
            if (!File.Exists(Utils.GetMapPath(_returnUrl)))
            {
                _returnUrl = "";
            }
            context.Response.Write(_returnUrl);
        }
        #endregion

        #region 编辑器上传处理===================================
        private void EditorFile(HttpContext context)
        {
            bool _iswater = false; //默认不打水印
            if (context.Request.QueryString["IsWater"] == "1")
                _iswater = true;
            HttpPostedFile imgFile = context.Request.Files["imgFile"];
            if (imgFile == null)
            {
                showError(context, "请选择要上传文件！");
                return;
            }
            UpLoad upFiles = new UpLoad(site_id);
            string remsg = upFiles.fileSaveAs(imgFile, false, _iswater);
            Dictionary<string, object> dic = JsonHelper.DataRowFromJSON(remsg);
            string status = dic["status"].ToString();
            string msg = dic["msg"].ToString();
            if (status == "0")
            {
                showError(context, msg);
                return;
            }
            string filePath = dic["path"].ToString(); //取得上传后的路径
            Hashtable hash = new Hashtable();
            hash["code"] = 0;
            hash["url"] = filePath;
            context.Response.AddHeader("Content-Type", "text/html; charset=UTF-8");
            context.Response.Write(JsonHelper.ObjectToJSON(hash));
        }
        #endregion

        #region 浏览文件处理=====================================
        private void ManagerFile(HttpContext context)
        {
            //Model.siteconfig siteConfig = new BLL.siteconfig().loadConfig();
            Model.sites siteConfig = new BLL.sites().GetModelCache(); //系统配置信息

            if (site_id == 0)
                site_id = siteConfig.id;

            //根目录路径，相对路径
            String rootPath = siteConfig.webpath + siteConfig.filepath + "/" + site_id + "/"; //站点目录+上传目录
            //根目录URL，可以指定绝对路径，比如 http://www.yoursite.com/attached/
            String rootUrl = siteConfig.webpath + siteConfig.filepath + "/" + site_id + "/";
            //图片扩展名
            String fileTypes = "gif,jpg,jpeg,png,bmp";


            String currentPath = "";
            String currentUrl = "";
            String currentDirPath = "";
            String moveupDirPath = "";

            String dirPath = Utils.GetMapPath(rootPath);
            String dirName = context.Request.QueryString["dir"];

            //目录不存在，显示空
            if (!Directory.Exists(dirPath))
            {
                context.Response.Write("{\"moveup_dir_path\":\"\",\"current_dir_path\":\"\",\"file_list\":[]}");
                context.Response.End();
            }

            //根据path参数，设置各路径和URL
            String path = context.Request.QueryString["path"];
            path = String.IsNullOrEmpty(path) ? "" : path;
            if (path == "")
            {
                currentPath = dirPath;
                currentUrl = rootUrl;
                currentDirPath = "";
                moveupDirPath = "";
            }
            else
            {
                currentPath = dirPath + path;
                currentUrl = rootUrl + path;
                currentDirPath = path;
                moveupDirPath = Regex.Replace(currentDirPath, @"(.*?)[^\/]+\/$", "$1");
            }

            //排序形式，name or size or type
            String order = context.Request.QueryString["order"];
            order = String.IsNullOrEmpty(order) ? "" : order.ToLower();

            //不允许使用..移动到上一级目录
            if (Regex.IsMatch(path, @"\.\."))
            {
                context.Response.Write("Access is not allowed.");
                context.Response.End();
            }
            //最后一个字符不是/
            if (path != "" && !path.EndsWith("/"))
            {
                context.Response.Write("Parameter is not valid.");
                context.Response.End();
            }
            //目录不存在或不是目录
            if (!Directory.Exists(currentPath))
            {
                context.Response.Write("Directory does not exist.");
                context.Response.End();
            }

            //遍历目录取得文件信息
            string[] dirList = Directory.GetDirectories(currentPath);
            string[] fileList = Directory.GetFiles(currentPath);

            switch (order)
            {
                case "size":
                    Array.Sort(dirList, new NameSorter());
                    Array.Sort(fileList, new SizeSorter());
                    break;
                case "type":
                    Array.Sort(dirList, new NameSorter());
                    Array.Sort(fileList, new TypeSorter());
                    break;
                case "name":
                default:
                    Array.Sort(dirList, new NameSorter());
                    Array.Sort(fileList, new NameSorter());
                    break;
            }

            Hashtable result = new Hashtable();
            result["moveup_dir_path"] = moveupDirPath;
            result["current_dir_path"] = currentDirPath;
            result["current_url"] = currentUrl;
            result["total_count"] = dirList.Length + fileList.Length;
            List<Hashtable> dirFileList = new List<Hashtable>();
            result["file_list"] = dirFileList;
            for (int i = 0; i < dirList.Length; i++)
            {
                DirectoryInfo dir = new DirectoryInfo(dirList[i]);
                Hashtable hash = new Hashtable();
                hash["is_dir"] = true;
                hash["has_file"] = (dir.GetFileSystemInfos().Length > 0);
                hash["filesize"] = 0;
                hash["is_photo"] = false;
                hash["filetype"] = "";
                hash["filename"] = dir.Name;
                hash["datetime"] = dir.LastWriteTime.ToString("yyyy-MM-dd HH:mm:ss");
                dirFileList.Add(hash);
            }
            for (int i = 0; i < fileList.Length; i++)
            {
                FileInfo file = new FileInfo(fileList[i]);
                Hashtable hash = new Hashtable();
                hash["is_dir"] = false;
                hash["has_file"] = false;
                hash["filesize"] = file.Length;
                hash["is_photo"] = (Array.IndexOf(fileTypes.Split(','), file.Extension.Substring(1).ToLower()) >= 0);
                hash["filetype"] = file.Extension.Substring(1);
                hash["filename"] = file.Name;
                hash["datetime"] = file.LastWriteTime.ToString("yyyy-MM-dd HH:mm:ss");
                dirFileList.Add(hash);
            }
            context.Response.AddHeader("Content-Type", "application/json; charset=UTF-8");
            context.Response.Write(JsonHelper.ObjectToJSON(result));
        }

        #region Helper
        public class NameSorter : IComparer
        {
            public int Compare(object x, object y)
            {
                if (x == null && y == null)
                {
                    return 0;
                }
                if (x == null)
                {
                    return -1;
                }
                if (y == null)
                {
                    return 1;
                }
                FileInfo xInfo = new FileInfo(x.ToString());
                FileInfo yInfo = new FileInfo(y.ToString());

                return xInfo.FullName.CompareTo(yInfo.FullName);
            }
        }

        public class SizeSorter : IComparer
        {
            public int Compare(object x, object y)
            {
                if (x == null && y == null)
                {
                    return 0;
                }
                if (x == null)
                {
                    return -1;
                }
                if (y == null)
                {
                    return 1;
                }
                FileInfo xInfo = new FileInfo(x.ToString());
                FileInfo yInfo = new FileInfo(y.ToString());

                return xInfo.Length.CompareTo(yInfo.Length);
            }
        }

        public class TypeSorter : IComparer
        {
            public int Compare(object x, object y)
            {
                if (x == null && y == null)
                {
                    return 0;
                }
                if (x == null)
                {
                    return -1;
                }
                if (y == null)
                {
                    return 1;
                }
                FileInfo xInfo = new FileInfo(x.ToString());
                FileInfo yInfo = new FileInfo(y.ToString());

                return xInfo.Extension.CompareTo(yInfo.Extension);
            }
        }
        #endregion
        #endregion

        //显示错误
        private void showError(HttpContext context, string message)
        {
            Hashtable hash = new Hashtable();
            hash["code"] = 1;
            hash["msg"] = message;
            context.Response.AddHeader("Content-Type", "text/html; charset=UTF-8");
            context.Response.Write(JsonHelper.ObjectToJSON(hash));
            context.Response.End();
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