using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using XYcms.Common;
using System.Data;

namespace XYcms.Web.admin.settings
{
    public partial class templet_file_edit : Web.UI.ManagePage
    {
        protected string filePath; //文件路径
        protected string pathName = string.Empty; //当前模板路径
        protected string skinName = string.Empty; //模板目录
        protected string fileName; //文件名称
        protected string fileEditDateTime; //文件修改日期
        protected string mode = "htmlmixed";//codemirror代码模式

        protected void Page_Load(object sender, EventArgs e)
        {
            pathName = XYRequest.GetQueryString("path");
            fileName = XYRequest.GetQueryString("filename");
            if (string.IsNullOrEmpty(pathName) || string.IsNullOrEmpty(fileName))
            {
                JscriptMsg("传输参数不正确！", "back");
                return;
            }

            skinName = pathName.Split('/')[0];

            filePath = Utils.GetMapPath(@"../../templates/" + pathName.Replace(".", "") + "/" + fileName.Replace("/", ""));
            if (!File.Exists(filePath))
            {
                JscriptMsg("该文件不存在！", "back");
                return;
            }
            if (!Page.IsPostBack)
            {
                ChkAdminLevel("sys_site_templet", XYEnums.ActionEnum.View.ToString()); //检查权限
                TreeBind(); //绑定站点
                ShowInfo(filePath);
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

        #region 赋值操作=================================
        private void ShowInfo(string _path)
        {
            string[] _pathArr = _path.Split('.');
            string _suffix = _pathArr[_pathArr.Length - 1].ToLower();

            switch (_suffix)
            {
                case "js":
                    mode = "text/javascript";
                    break;
                case "css":
                    mode = "text/css";
                    break;
                case "xml":
                    mode = "text/xml";
                    break;
                default:
                    mode = "htmlmixed";
                    break;
            }

            this.fileEditDateTime = Utils.GetFileInfo(_path).LastWriteTime.ToString();

            //FileStream fs = new FileStream(_path, FileMode.Open, FileAccess.Read, FileShare.None);
            using (StreamReader objReader = new StreamReader(_path, Encoding.UTF8))
            {
                txtContent.Text = objReader.ReadToEnd();
                objReader.Close();
            }
        }
        #endregion

        #region 保存
        //保存
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            ChkAdminLevel("sys_site_templet", XYEnums.ActionEnum.Edit.ToString()); //检查权限
            if (!File.Exists(this.filePath))
            {
                JscriptMsg("该文件不存在！", "back");
                return;
            }
            else
            {
                //FileMode.Create :新建。 如果文件存在，则覆盖原有文件，把指针指到文件的开始，文件的创建日期会更新；如果文件不存在，则新建文件
                //FileMode.Truncate :如果文件存在，则打开文件,清除这个文件中的内容，把指针指到文件的开始，保留最初文件的创建日期（重写）；如果文件不存在，则产生异常
                //using (FileStream fileStream = new FileStream(this.filePath, FileMode.Create, FileAccess.ReadWrite, FileShare.ReadWrite))
                using (FileStream fs = new FileStream(this.filePath, FileMode.Truncate, FileAccess.ReadWrite, FileShare.None))
                {
                    Byte[] info = Encoding.UTF8.GetBytes(txtContent.Text);
                    fs.Write(info, 0, info.Length);
                    fs.Close();
                }
                //AddAdminLog(XYEnums.ActionEnum.Edit.ToString(), "修改模板文件:" + this.fileName);//记录日志
                AddAdminLog(XYEnums.ActionEnum.Edit.ToString(), "修改模板文件，模板路径：" + this.pathName + "，文件名：" + this.fileName);//记录日志
                //JscriptMsg("模板保存成功！", Utils.CombUrlTxt("templet_file_list.aspx", "skin={0}", this.pathName));
                JscriptMsg("模板保存成功！", "");
                ShowInfo(filePath);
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
            ShowInfo(filePath);
        }
        #endregion
    }
}