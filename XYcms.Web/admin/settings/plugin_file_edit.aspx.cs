using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using XYcms.Common;

namespace XYcms.Web.admin.settings
{
    public partial class plugin_file_edit : Web.UI.ManagePage
    {
        protected string root_dir = "plugins"; //根录名
        protected string filePath; //文件路径
        protected string pathName = string.Empty; //当前模板路径
        protected string skinName = string.Empty; //模板目录
        protected string fileName; //文件名称
        protected string fileEditDateTime; //文件修改日期
        protected string mode = "htmlmixed";//codemirror代码模式
        protected bool isConfig = false;//是否修改配置文件
        protected string backUrl = "";//返回按钮路径

        protected void Page_Load(object sender, EventArgs e)
        {
            this.btnSubmit.Enabled = false;
            this.btnSubmit.Visible = false;

            pathName = XYRequest.GetQueryString("path");
            fileName = XYRequest.GetQueryString("filename");
            if (string.IsNullOrEmpty(pathName) || string.IsNullOrEmpty(fileName))
            {
                JscriptMsg("传输参数不正确！", "back");
                return;
            }
            //正常情况返回上级路径
            backUrl = $"plugin_file_list.aspx?plugins={pathName}";

            skinName = pathName.Split('/')[0];

            //如果上级路径就是插件名，则返回到插件列表
            if(skinName==pathName)
            {
                backUrl = "plugin_list.aspx";
            }

            filePath = Utils.GetMapPath($"../../{root_dir }/{pathName.Replace(".", "") }/{fileName.Replace("/", "")}");
            if (!File.Exists(filePath))
            {
                JscriptMsg("该文件不存在！", "back");
                return;
            }

            //插件根目录名
            string _pluginDir = pathName.Split('/')[0];
            //非模板目录都不可以编辑保存(配置文件除外)
            if (pathName == _pluginDir && fileName == "plugin.config")
            {
                this.isConfig = true;
                this.btnSubmit.Enabled = true;
                this.btnSubmit.Visible = true;
            }
            else if (pathName.StartsWith($"{_pluginDir}/templet"))
            {
                this.btnSubmit.Enabled = true;
                this.btnSubmit.Visible = true;
            }
            else
            {
                JscriptMsg("非法操作！", "back");
                return;
            }

            if (!Page.IsPostBack)
            {
                ChkAdminLevel("sys_plugin_config", XYEnums.ActionEnum.Edit.ToString()); //检查权限
                ShowInfo(filePath);
            }

        }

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
                case "config":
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

        //保存
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            ChkAdminLevel("sys_plugin_config", XYEnums.ActionEnum.Edit.ToString()); //检查权限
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
                AddAdminLog(XYEnums.ActionEnum.Edit.ToString(), "修改插件模板文件，插件路径：" + this.pathName + "，文件名：" + this.fileName);//记录日志
                if (isConfig)
                {
                    //JscriptMsg("插件模板保存成功！", "plugin_list.aspx");
                    JscriptMsg("插件模板保存成功！", "");
                    ShowInfo(filePath);
                }
                else
                {
                    //JscriptMsg("插件模板保存成功！", Utils.CombUrlTxt("plugin_file_list.aspx", root_dir + "={0}", this.pathName));
                    JscriptMsg("插件模板保存成功！", "");
                    ShowInfo(filePath);
                }
            }
        }

    }
}