using System;
using System.IO;
using System.Collections.Generic;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using XYcms.Common;
using System.Linq;

namespace XYcms.Web.admin.settings
{
    public partial class templet_file_list : Web.UI.ManagePage
    {
        protected string skinName = string.Empty; //模板目录
        protected string pathName = string.Empty; //当前模板路径

        protected void Page_Load(object sender, EventArgs e)
        {
            pathName = XYRequest.GetQueryString("skin");

            if (string.IsNullOrEmpty(pathName))
            {
                JscriptMsg("传输参数不正确！", "back");
                return;
            }

            skinName = pathName.Split('/')[0];

            if (!Page.IsPostBack)
            {
                ChkAdminLevel("sys_site_templet", XYEnums.ActionEnum.View.ToString()); //检查权限
                TreeBind(); //绑定站点
                RptBind(pathName);
            }
        }

        #region 绑定站点=================================
        private void TreeBind()
        {
            BLL.sites bll = new BLL.sites();
            string strWhere = string.Format(" '{0}/' like templet_path+'/%'", pathName);
            if (!string.IsNullOrWhiteSpace(_strIdInListWhere))
                strWhere += " and " + _strIdInListWhere;

            DataTable dt = bll.GetList(0, strWhere, "sort_id asc,id desc").Tables[0];

            this.ddlSitePath.Items.Clear();
            this.ddlSitePath.Items.Add(new ListItem("生成当前模板到", ""));
            foreach (DataRow dr in dt.Rows)
            {
                int site_layer = int.Parse(dr["site_layer"].ToString());
                string Title = dr["title"].ToString().Trim();

                Title = "├ " + Title;
                Title = Utils.StringOfChar(site_layer - 1, "　") + Title;

                if (string.IsNullOrEmpty(dr["templet_path"].ToString()))
                {
                    this.ddlSitePath.Items.Add(new ListItem(Title, dr["build_path"].ToString()));
                }
                else
                {
                    this.ddlSitePath.Items.Add(new ListItem(Title + "【当前模板：" + dr["templet_path"].ToString() + "】", dr["build_path"].ToString()));
                }
            }
        }
        #endregion

        #region 数据绑定=================================
        private void RptBind(string skin_name)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("name", Type.GetType("System.String"));
            dt.Columns.Add("skinname", Type.GetType("System.String"));
            dt.Columns.Add("filesize", Type.GetType("System.String"));
            dt.Columns.Add("creationtime", Type.GetType("System.String"));
            dt.Columns.Add("updatetime", Type.GetType("System.String"));
            dt.Columns.Add("extension", Type.GetType("System.String"));
            dt.Columns.Add("url", Type.GetType("System.String"));
            dt.Columns.Add("urlTarget", Type.GetType("System.String"));
            dt.Columns.Add("toolTip", Type.GetType("System.String"));


            string _serverTemplateImagePath = Utils.GetMapPath(@"../../templates/" + skin_name);
            DirectoryInfo dirInfo = new DirectoryInfo(_serverTemplateImagePath);
            //显示文件夹
            DirectoryInfo[] dirs = dirInfo.GetDirectories();
            foreach (DirectoryInfo dir in dirs)
            {
                DataRow dr = dt.NewRow();
                dr["name"] = dir.Name;
                dr["skinname"] = string.Format("{0}/{1}", skin_name, dir.Name);
                dr["filesize"] = "";
                dr["creationtime"] = dir.CreationTime;
                dr["updatetime"] = dir.LastWriteTime;
                dr["extension"] = "";
                dr["url"] = "templet_file_list.aspx?skin=" + string.Format("{0}/{1}", skin_name, dir.Name);
                dr["urlTarget"] = "";
                dr["toolTip"] = "";
                dt.Rows.Add(dr);
            }
            //显示文件 .OrderByDescending(f=>f.LastWriteTime)
            foreach (FileInfo file in dirInfo.GetFiles())
            {
                dirInfo = new DirectoryInfo(_serverTemplateImagePath);
                DataRow dr = dt.NewRow();
                dr["name"] = file.Name;
                dr["skinname"] = skin_name;
                dr["filesize"] = Utils.FileSizeFormat((int)file.Length);
                dr["creationtime"] = file.CreationTime;
                dr["updatetime"] = file.LastWriteTime;
                dr["url"] = string.Format("templet_file_edit.aspx?path={0}&filename={1}", skin_name, Utils.UrlEncode(file.Name));
                dr["urlTarget"] = "";

                dr["extension"] = "default";
                string _fileTypes = "|.js|.css|.xml|.config|.html|.html|.bmp|.png|.jpg|.jpeg|.gif|.cs|.sql|.rar|.zip|.doc|.docx|.xls|.xlsx|.ppt|.pptx|.pdf|.psd|.txt|.asp|.aspx|.swf|";
                if (_fileTypes.Contains(file.Extension.ToLower()))
                {
                    dr["extension"] = file.Extension.TrimStart('.');
                }
                //非文档格式的不进行编辑，跳到下载
                string _ObjectTypes = "|.bmp|.png|.jpg|.jpeg|.gif|.ico|.svg|.rar|.zip|.xls|.xlsx|.ppt|.pptx|.pdf|.psd|.swf|";
                if (_ObjectTypes.Contains(file.Extension.ToLower()))
                {
                    dr["url"] = "/templates/" + skin_name + "/" + Utils.UrlEncode(file.Name);
                    dr["urlTarget"] = "_blank";
                }

                //图片格式，显示预览图
                dr["toolTip"] = "";
                string _picTypes = "|.bmp|.png|.jpg|.jpeg|.gif|.ico|";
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
            ChkAdminLevel("sys_site_templet", XYEnums.ActionEnum.Delete.ToString()); //检查权限
            for (int i = 0; i < rptList.Items.Count; i++)
            {
                string fileName = ((HiddenField)rptList.Items[i].FindControl("hideName")).Value;
                string extension = ((HiddenField)rptList.Items[i].FindControl("hidExtension")).Value;
                CheckBox cb = (CheckBox)rptList.Items[i].FindControl("chkId");
                string filePath = "/templates/" + this.pathName + "/" + fileName;

                if (cb.Checked)
                {
                    if (extension == "") //是文件夹
                    {
                        //删除文件夹
                        Utils.DeleteDirectory(filePath);
                    }
                    else //是文件
                    {
                        Utils.DeleteFile(filePath);
                    }
                }
            }
            AddAdminLog(XYEnums.ActionEnum.Delete.ToString(), "删除模板文件，模板:" + this.pathName);//记录日志
            JscriptMsg("文件删除成功！", Utils.CombUrlTxt("templet_file_list.aspx", "skin={0}", this.pathName));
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

                string _dirPath = Server.MapPath(string.Format("/templates/{0}/{1}", _skin_name, _templet_name));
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

        #region 全部生成模板=============================
        /// <summary>
        /// 生成全部模板
        /// </summary>
        private void MarkTemplates(string buildPath, string skinName)
        {
            //取得ASPX目录下的所有文件
            string fullDirPath = Utils.GetMapPath(string.Format("{0}aspx/{1}/", siteConfig.webpath, buildPath));
            //获得URL配置列表
            BLL.url_config bll = new BLL.url_config();

            BLL.sites bll_sites = new BLL.sites();
            Model.sites model_sites = bll_sites.GetModel(buildPath);
            if (model_sites == null)
                return;

            //取父级站点数据
            if (model_sites.parent_id > 0 && model_sites.is_parent_data == 1)
            {
                model_sites.id = model_sites.parent_id;
            }
            List<Model.url_config> ls = bll.GetModelList(string.Format(" a.site_id={0} ", model_sites.id));

            DirectoryInfo dirFile = new DirectoryInfo(fullDirPath);
            //删除不属于URL映射表里的文件，防止冗余
            if (Directory.Exists(fullDirPath))
            {
                foreach (FileInfo file in dirFile.GetFiles())
                {
                    //检查文件
                    //Model.url_rewrite modelt = ls.Find(p => p.page.ToLower() == file.Name.ToLower());
                    //if (modelt == null)
                    //{
                    file.Delete();
                    //}
                }
            }

            //遍历URL配置列表
            foreach (Model.url_config modelt in ls)
            {
                //如果URL配置对应的模板文件存在则生成
                string fullPath = Utils.GetMapPath(string.Format("{0}templates/{1}/{2}", siteConfig.webpath, skinName, modelt.templet));
                if (File.Exists(fullPath))
                {
                    PageTemplate.GetTemplate(siteConfig.webpath, "templates", skinName, modelt.templet, modelt.page, modelt.inherit, buildPath, modelt.channel, modelt.pagesize.ToString(), 1);
                }
            }
        }
        #endregion

        #region 生成模板
        //生成模板
        protected void ddlSitePath_SelectedIndexChanged(object sender, EventArgs e)
        {
            ChkAdminLevel("sys_site_templet", XYEnums.ActionEnum.Build.ToString()); //检查权限

            MarkTemplates(ddlSitePath.SelectedValue, skinName);

            //修改当前站点当前模板名
            new BLL.sites().UpdateField(ddlSitePath.SelectedValue, "templet_path='" + skinName + "'");
            AddAdminLog(XYEnums.ActionEnum.Build.ToString(), "生成模板:" + skinName);//记录日志
            ddlSitePath.SelectedIndex = 0;
            JscriptMsg("生成模板成功！", "");

        } 
        #endregion
    }
}