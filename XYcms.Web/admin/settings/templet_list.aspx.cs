using System;
using System.IO;
using System.Data;
using System.Xml;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using XYcms.Common;
using System.Linq;

namespace XYcms.Web.admin.settings
{
    public partial class templet_list : Web.UI.ManagePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                ChkAdminLevel("sys_site_templet", XYEnums.ActionEnum.View.ToString()); //检查权限
                TreeBind(); //绑定站点
                RptBind(); //绑定模板
            }
        }

        #region 绑定站点=================================
        private void TreeBind()
        {
            BLL.sites bll = new BLL.sites();
            DataTable dt = bll.GetList(0, _strIdInListWhere, "sort_id asc,id desc").Tables[0];

            this.ddlSitePath.Items.Clear();
            this.ddlSitePath.Items.Add(new ListItem("生成勾选模板到", ""));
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
        private void RptBind()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("skinname", Type.GetType("System.String"));
            dt.Columns.Add("name", Type.GetType("System.String"));
            dt.Columns.Add("img", Type.GetType("System.String"));
            dt.Columns.Add("author", Type.GetType("System.String"));
            dt.Columns.Add("createdate", Type.GetType("System.String"));
            dt.Columns.Add("version", Type.GetType("System.String"));
            dt.Columns.Add("fordntver", Type.GetType("System.String"));
            dt.Columns.Add("toolTip", Type.GetType("System.String"));

            DirectoryInfo dirInfo = new DirectoryInfo(Utils.GetMapPath("../../templates/"));
            foreach (DirectoryInfo dir in dirInfo.GetDirectories().OrderByDescending(f=>f.CreationTime))
            {
                DataRow dr = dt.NewRow();
                Model.template model = GetInfo(dir.FullName);
                if (model != null)
                {
                    dr["skinname"] = dir.Name;  //文件夹名称
                    dr["name"] = model.name;    // 模板名称
                    dr["img"] = "/templates/" + dir.Name + "/about.png";   // 模板图片
                    dr["author"] = model.author;    //作者
                    dr["createdate"] = model.createdate;    //创建日期
                    dr["version"] = model.version;  //模板版本
                    dr["fordntver"] = model.fordntver;  //适用的版本

                    if (Utils.FileExists(dr["img"].ToString()))
                        dr["toolTip"] = string.Format("toolTip('<img src={0}>')", dr["img"]);
                    else
                        dr["toolTip"] = "";

                    dt.Rows.Add(dr);
                }
                else
                {
                    dr["skinname"] = dir.Name;  //文件夹名称
                    dr["name"] = "（模板配置文件丢失！）";    // 模板名称
                    dr["img"] = "../../templates/" + dir.Name + "/about.png";   // 模板图片
                    dr["author"] = "";    //作者
                    dr["createdate"] = "";    //创建日期
                    dr["version"] = "";  //模板版本
                    dr["fordntver"] = "";  //适用的版本
                    dr["toolTip"] = "";
                    dt.Rows.Add(dr);
                }
            }
            dt.DefaultView.Sort = "createdate desc";
            this.rptList.DataSource = dt;
            this.rptList.DataBind();
        }
        #endregion

        #region 读取模板配置信息=========================
        /// <summary>
        /// 从模板说明文件中获得模板说明信息
        /// </summary>
        /// <param name="xmlPath">模板路径(不包含文件名)</param>
        /// <returns>模板说明信息</returns>
        private Model.template GetInfo(string xmlPath)
        {
            Model.template model = new Model.template();
            ///存放关于信息的文件 about.xml是否存在,不存在返回空串
            if (!File.Exists(xmlPath + @"\about.xml"))
            {
                return null;
            }
            try
            {
                XmlNodeList xnList = XmlHelper.ReadNodes(xmlPath + @"\about.xml", "about");
                foreach (XmlNode n in xnList)
                {
                    if (n.NodeType != XmlNodeType.Comment && n.Name.ToLower() == "template")
                    {
                        model.name = n.Attributes["name"] != null ? n.Attributes["name"].Value.ToString() : "";
                        model.author = n.Attributes["author"] != null ? n.Attributes["author"].Value.ToString() : "";
                        model.createdate = n.Attributes["createdate"] != null ? n.Attributes["createdate"].Value.ToString() : "";
                        model.version = n.Attributes["version"] != null ? n.Attributes["version"].Value.ToString() : "";
                        model.fordntver = n.Attributes["fordntver"] != null ? n.Attributes["fordntver"].Value.ToString() : "";
                    }
                }
            }
            catch
            {
                return null;
            }
            return model;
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

        //管理模板
        protected void btnManage_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < rptList.Items.Count; i++)
            {
                string skinName = ((HiddenField)rptList.Items[i].FindControl("hideSkinName")).Value;
                CheckBox cb = (CheckBox)rptList.Items[i].FindControl("chkId");
                if (cb.Checked)
                {
                    Response.Redirect("templet_file_list.aspx?skin=" + Utils.UrlEncode(skinName));
                }
            }
        }

        //生成模板
        protected void ddlSitePath_SelectedIndexChanged(object sender, EventArgs e)
        {
            ChkAdminLevel("sys_site_templet", XYEnums.ActionEnum.Build.ToString()); //检查权限
            if (ddlSitePath.SelectedValue == "")
            {
                ddlSitePath.SelectedIndex = 0;
                JscriptMsg("请选择生成的站点", "");
                return;
            }
            for (int i = 0; i < rptList.Items.Count; i++)
            {
                string skinName = ((HiddenField)rptList.Items[i].FindControl("hideSkinName")).Value;
                CheckBox cb = (CheckBox)rptList.Items[i].FindControl("chkId");
                if (cb.Checked)
                {
                    MarkTemplates(ddlSitePath.SelectedValue, skinName);
                    //修改当前站点当前模板名
                    new BLL.sites().UpdateField(ddlSitePath.SelectedValue, "templet_path='" + skinName + "'");
                    AddAdminLog(XYEnums.ActionEnum.Build.ToString(), "生成模板:" + skinName);//记录日志
                    JscriptMsg("生成模板成功！", "templet_list.aspx");
                    return;
                }
            }
            ddlSitePath.SelectedIndex = 0;
            JscriptMsg("请选择生成的模板！", "");
            return;
        }

        #region 删除模板
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            ChkAdminLevel("sys_site_templet", XYEnums.ActionEnum.Delete.ToString()); //检查权限
            for (int i = 0; i < rptList.Items.Count; i++)
            {
                string skinName = ((HiddenField)rptList.Items[i].FindControl("hideSkinName")).Value;
                CheckBox cb = (CheckBox)rptList.Items[i].FindControl("chkId");
                if (cb.Checked)
                {
                    Utils.DeleteDirectory("/templates/" + skinName);
                }
                AddAdminLog(XYEnums.ActionEnum.Delete.ToString(), "删除模板，模板:" + skinName);//记录日志
            }
            JscriptMsg("模板删除成功！", "templet_list.aspx");
        }
        #endregion

        //下载模板
        protected void rptList_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            string[] _keys = e.CommandArgument.ToString().Split('|');
            if (e.CommandName == "download")
            {
                string _skin_name = _keys[0];
                string _templet_name = _keys[1] + ".zip";

                string _dirPath = Server.MapPath(string.Format("/templates/{0}/", _skin_name));
                string _zipPath = Server.MapPath("/temp/");
                string zipFile = _zipPath + _templet_name;

                if (!Directory.Exists(_zipPath))
                    Directory.CreateDirectory(_zipPath);

                SharpZipHelper.ZipFileDirectory(_dirPath, zipFile);

                FileInfo fileInfo = new FileInfo(zipFile);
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
                    JscriptMsg("资源不存在！", "");
                }
            }
        }

        //上传模板后解压
        protected void btnUploadTemplate_Click(object sender, EventArgs e)
        {
            ChkAdminLevel("sys_site_templet", XYEnums.ActionEnum.Add.ToString()); //检查权限

            string _filePath = Request.Params.Get("__EVENTARGUMENT");
            string _fileFullPath = Server.MapPath(_filePath);
            
            //确定
            if (File.Exists(_fileFullPath))
            {
                //模板名
                string _templateName = Path.GetFileNameWithoutExtension(_fileFullPath);
                string _dirPath = Server.MapPath(string.Format("/templates/{0}/", _templateName));
                //存在，则重命名
                if (Directory.Exists(_dirPath))
                    _dirPath = Server.MapPath(string.Format("/templates/{0}({1})/", _templateName,DateTime.Now.ToString("HHmmss")));

                SharpZipHelper.UnZip(_fileFullPath, _dirPath, "", false);

                AddAdminLog(XYEnums.ActionEnum.Add.ToString(), $"上传站点模板:{_templateName}");//记录日志
                JscriptMsg("上传模板成功！", "templet_list.aspx");
                File.Delete(_fileFullPath);
            }
            else
            {
                JscriptMsg("上传的模板文件不存在！", "");
            }
        }
    }
}