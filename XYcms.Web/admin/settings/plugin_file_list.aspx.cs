using System;
using System.IO;
using System.Collections.Generic;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using XYcms.Common;

namespace XYcms.Web.admin.settings
{
    public partial class plugin_file_list : Web.UI.ManagePage
    {
        protected string root_dir = "plugins"; //根录名
        protected string type_name = string.Empty; //子类型名

        protected void Page_Load(object sender, EventArgs e)
        {
            type_name = XYRequest.GetQueryString(root_dir);
            if (string.IsNullOrEmpty(type_name))
            {
                JscriptMsg("传输参数不正确！", "back");
                return;
            }
            string dirPath = Utils.GetMapPath($"../../{root_dir }/{type_name}");
            if (!Directory.Exists(dirPath))
            {
                JscriptMsg("该插件没有模板目录！", "back");
                return;
            }
            //非模板目录无法查看列表
            if (!type_name.Contains("/templet"))
            {
                JscriptMsg("非法操作！", "back");
                return;
            }

            if (!Page.IsPostBack)
            {
                ChkAdminLevel("sys_plugin_config", XYEnums.ActionEnum.Edit.ToString()); //检查权限
                RptBind(type_name);
            }
        }

        #region 数据绑定=================================
        private void RptBind(string typename)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("name", Type.GetType("System.String"));
            dt.Columns.Add("typename", Type.GetType("System.String"));
            dt.Columns.Add("filesize", Type.GetType("System.String"));
            dt.Columns.Add("creationtime", Type.GetType("System.String"));
            dt.Columns.Add("updatetime", Type.GetType("System.String"));
            dt.Columns.Add("extension", Type.GetType("System.String"));
            dt.Columns.Add("url", Type.GetType("System.String"));
            dt.Columns.Add("urlTarget", Type.GetType("System.String"));
            dt.Columns.Add("toolTip", Type.GetType("System.String"));


            string _serverTemplateImagePath = Utils.GetMapPath($"../../{root_dir}/{typename}");
            DirectoryInfo dirInfo = new DirectoryInfo(_serverTemplateImagePath);
            //显示文件夹
            DirectoryInfo[] dirs = dirInfo.GetDirectories();
            foreach (DirectoryInfo dir in dirs)
            {
                DataRow dr = dt.NewRow();
                dr["name"] = dir.Name;
                dr["typename"] = $"{typename}/{dir.Name}";
                dr["filesize"] = "";
                dr["creationtime"] = dir.CreationTime;
                dr["updatetime"] = dir.LastWriteTime;
                dr["extension"] = "";
                dr["url"] = $"plugin_file_list.aspx?{root_dir}={typename}/{dir.Name}";
                dr["urlTarget"] = "";
                dr["toolTip"] = "";
                dt.Rows.Add(dr);
            }
            //显示文件
            foreach (FileInfo file in dirInfo.GetFiles())
            {
                dirInfo = new DirectoryInfo(_serverTemplateImagePath);
                DataRow dr = dt.NewRow();
                dr["name"] = file.Name;
                dr["typename"] = typename;
                dr["filesize"] =Utils.FileSizeFormat((int)file.Length);
                dr["creationtime"] = file.CreationTime;
                dr["updatetime"] = file.LastWriteTime;
                dr["url"] = $"plugin_file_edit.aspx?path={typename}&filename={Utils.UrlEncode(file.Name)}";
                dr["urlTarget"] = "";

                dr["extension"] = "default";
                string _fileTypes = "|.js|.css|.xml|.config|.html|.html|.bmp|.png|.jpg|.jpeg|.gif|.cs|.sql|.rar|.zip|.doc|.docx|.xls|.xlsx|.ppt|.pptx|.pdf|.psd|.txt|.asp|.aspx|.swf|";
                if (_fileTypes.Contains(file.Extension.ToLower()))
                {
                    dr["extension"] = file.Extension.TrimStart('.');
                }
                //非文档格式的不进行编辑，跳到下载
                string _ObjectTypes = "|.bmp|.png|.jpg|.jpeg|.gif|.rar|.zip|.xls|.xlsx|.ppt|.pptx|.pdf|.psd|.swf|.dll|.pdb";
                if (_ObjectTypes.Contains(file.Extension.ToLower()))
                {
                    dr["url"] = $"/{root_dir}/{typename}/{Utils.UrlEncode(file.Name)}";
                    dr["urlTarget"] = "_blank";
                }

                //图片格式，显示预览图
                dr["toolTip"] = "";
                string _picTypes = "|.bmp|.png|.jpg|.jpeg|.gif|";
                if (_picTypes.Contains(file.Extension.ToLower()))
                {
                    dr["toolTip"] = string.Format("toolTip('<img src={0}>')", dr["url"]);
                }
                dt.Rows.Add(dr);
            }

            this.rptList.DataSource = dt;
            this.rptList.DataBind();
        }
        #endregion

        #region 删除文件
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            ChkAdminLevel("sys_plugin_config", XYEnums.ActionEnum.Delete.ToString()); //检查权限
            for (int i = 0; i < rptList.Items.Count; i++)
            {
                string fileName = ((HiddenField)rptList.Items[i].FindControl("hideName")).Value;
                string extension = ((HiddenField)rptList.Items[i].FindControl("hidExtension")).Value;
                CheckBox cb = (CheckBox)rptList.Items[i].FindControl("chkId");
                string filePath = $"/{root_dir}/{this.type_name}/{fileName}";

                if (cb.Checked)
                {
                    if (extension == "") //是文件夹
                    {
                        //删除文件夹
                        Utils.DeleteDirectory(filePath);
                        AddAdminLog(XYEnums.ActionEnum.Delete.ToString(), $"删除插件文件夹：{filePath}，插件：{this.type_name}");//记录日志
                    }
                    else //是文件
                    {
                        Utils.DeleteFile(filePath);
                        AddAdminLog(XYEnums.ActionEnum.Delete.ToString(), $"删除插件文件：{fileName}，插件：{this.type_name}");//记录日志
                    }
                }
            }
            JscriptMsg("文件删除成功！", Utils.CombUrlTxt("plugin_file_list.aspx", root_dir + "={0}", this.type_name));
        }
        #endregion


        #region 绑定事件
        protected void rptList_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            //下载文件
            string[] _keys = e.CommandArgument.ToString().Split('|');
            if (e.CommandName == "download")
            {
                string _skin_name = _keys[0];
                string _templet_name = _keys[1];

                string _dirPath = Server.MapPath($"/{root_dir }/{_skin_name}/{_templet_name}");
                FileInfo fileInfo = new FileInfo(_dirPath);
                if (fileInfo.Exists)
                {
                    Response.Clear();
                    Response.ClearContent();
                    Response.ClearHeaders();
                    Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode(_templet_name, System.Text.Encoding.UTF8));
                    Response.AddHeader("Content-Length", fileInfo.Length.ToString());
                    Response.AddHeader("Content-Transfer-Encoding", "binary");
                    Response.ContentType = "application/octet-stream";
                    Response.ContentEncoding = System.Text.Encoding.GetEncoding("utf-8");
                    Response.WriteFile(fileInfo.FullName);
                    Response.Flush();
                }
                else
                {
                    JscriptMsg("文件不存在！", "");
                }
            }
        }
        #endregion

    }
}