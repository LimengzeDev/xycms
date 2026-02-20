using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using XYcms.Common;

namespace XYcms.Web.admin.dialog
{
    public partial class dialog_file_rename : Web.UI.ManagePage
    {
        protected string oldname = string.Empty;
        protected string extension = string.Empty;
        string path = string.Empty;
        string nav_name = string.Empty;
        string action_type = "站点";

        protected void Page_Load(object sender, EventArgs e)
        {
            oldname = XYRequest.GetQueryString("name");
            extension = XYRequest.GetQueryString("type");
            path = XYRequest.GetQueryString("path");
            nav_name = XYRequest.GetQueryString("nav");

            if (nav_name.Contains("plugin"))
            {
                action_type = "插件";
            }

            //是文件
            if (!string.IsNullOrWhiteSpace(extension))
            {
                extension = "." + extension;

                //纯名字，没有后缀和点
                oldname = oldname.Replace(extension, "");
            }
            if (!IsPostBack)
            {
                this.txtNewName.Text = oldname;
                ChkAdminLevel(nav_name, XYEnums.ActionEnum.Edit.ToString()); //检查权限
            }

        }

        protected void btnReName_Click(object sender, EventArgs e)
        {
            try
            {
                bool _flag = true;
                string newname = this.txtNewName.Text.Trim();

                if (oldname != newname)
                {
                    if (extension == "")  //文件夹
                    {
                        string _newDirName = string.Format("{0}/{1}", path, newname);
                        if (Utils.DirectoryExists(_newDirName))
                        {
                            JscriptMsg(string.Format("文件夹名：'{0}'已经存在，无法重命名！", newname), "");
                            return;
                        }
                        else
                        {
                            _flag = Utils.MoveDirectory(string.Format("{0}/{1}", path, oldname), _newDirName);
                            AddAdminLog(XYEnums.ActionEnum.Edit.ToString(), $"【{action_type}】path:{path}-重命名文件夹:{oldname + extension}—>{_newDirName}");//记录日志
                        }
                    }
                    else  //文件
                    {
                        string _newFileName = string.Format("{0}/{1}", path, newname + extension);
                        if (Utils.FileExists(_newFileName))
                        {
                            JscriptMsg(string.Format("文件名：'{0}'已经存在，无法重命名！", newname + extension), "");
                            return;
                        }
                        else
                        {
                            _flag = Utils.MoveFile(string.Format("{0}/{1}", path, oldname + extension), _newFileName);
                            AddAdminLog(XYEnums.ActionEnum.Edit.ToString(), $"【{action_type}】path:{path}-重命名文件:{oldname + extension}—>{_newFileName}");//记录日志
                        }
                    }
                }
                if (_flag)
                {
                    JscriptMsg("保存成功！", "", "CloseDialog(1)");
                }
                else
                {
                    JscriptMsg("保存过程中发生错误！", "");
                }
            }
            catch (Exception ex)
            {
                JscriptMsg(ex.Message, "");
            }
        }
    }
}