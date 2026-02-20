using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using XYcms.Common;

namespace XYcms.Web.admin.dialog
{
    public partial class dialog_file_copy : Web.UI.ManagePage
    {
        protected string oldname = string.Empty;
        protected string extension = string.Empty;
        string skin = string.Empty;//模板名称
        string path = string.Empty;
        string nav_name = string.Empty;
        string action_type = "站点";
        string currDir = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            oldname = XYRequest.GetQueryString("name");
            extension = XYRequest.GetQueryString("type");
            skin = XYRequest.GetQueryString("skin");
            path = XYRequest.GetQueryString("path");
            nav_name = XYRequest.GetQueryString("nav");

            currDir = path.Replace($"/templates/{skin}", "");
            currDir = currDir == "" ? "/" : currDir;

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
                this.txtCurrDir.Text = currDir;
                this.txtNewName.Text = oldname + "1";
                ChkAdminLevel(nav_name, XYEnums.ActionEnum.Edit.ToString()); //检查权限
            }

        }

        protected void btnCopy_Click(object sender, EventArgs e)
        {
            try
            {
                bool _flag = true;
                string newname = this.txtNewName.Text.Trim();
                currDir = this.txtCurrDir.Text.Trim();
                string newDir = $"/templates/{skin}{currDir}";

                if (!Directory.Exists(MapPath(newDir)))
                {
                    JscriptMsg(string.Format("目标目录：'{0}'不存在！", currDir), "");
                    return;
                }

                if (oldname != newname || path != newDir)
                {
                    if (extension == "")  //文件夹
                    {
                        string _newDirName = string.Format("{0}/{1}", path, newname);
                        if (Utils.DirectoryExists(_newDirName))
                        {
                            JscriptMsg(string.Format("文件夹名：'{0}'已经存在，无法复制！", newname), "");
                            return;
                        }
                        else
                        {
                            _flag = Utils.MoveDirectory(string.Format("{0}/{1}", path, oldname), _newDirName);
                            AddAdminLog(XYEnums.ActionEnum.Edit.ToString(), $"【{action_type}】path:{path}-重复制文件夹:{oldname + extension}—>{_newDirName}");//记录日志
                        }
                    }
                    else  //文件
                    {
                        string _newFileName = string.Format("{0}/{1}", newDir, newname + extension);
                        if (Utils.FileExists(_newFileName))
                        {
                            JscriptMsg(string.Format("文件名：'{0}'已经存在，无法复制！", newname + extension), "");
                            return;
                        }
                        else
                        {
                            _flag = Utils.CopyFile(string.Format("{0}/{1}", path, oldname + extension), _newFileName);
                            AddAdminLog(XYEnums.ActionEnum.Edit.ToString(), $"【{action_type}】path:{path}-复制文件:{oldname + extension}—>{_newFileName}");//记录日志
                        }
                    }
                }
                else
                {
                    JscriptMsg(string.Format("文件名：'{0}'已经存在，无法复制！", newname + extension), "");
                    return;
                }

                if (_flag)
                {
                    JscriptMsg("操作成功！", "", "CloseDialog(1)");
                }
                else
                {
                    JscriptMsg("操作过程中发生错误！", "");
                }
            }
            catch (Exception ex)
            {
                JscriptMsg(ex.Message, "");
            }
        }
    }
}