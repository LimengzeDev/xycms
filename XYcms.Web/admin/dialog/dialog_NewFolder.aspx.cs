using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using XYcms.Common;

namespace XYcms.Web.admin.dialog
{
    public partial class dialog_NewFolder : Web.UI.ManagePage
    {
        string path = string.Empty;
        string nav_name = string.Empty;
        string action_type = "站点";

        protected void Page_Load(object sender, EventArgs e)
        {
            path = XYRequest.GetQueryString("path");
            nav_name = XYRequest.GetQueryString("nav");

            if (nav_name.Contains("plugin"))
            {
                action_type = "插件";
            }

            if (!IsPostBack)
            {
                ChkAdminLevel(nav_name, XYEnums.ActionEnum.Add.ToString()); //检查权限
            }
        }

        protected void btnNewFolder_Click(object sender, EventArgs e)
        {
            try
            {
                bool _flag = true;
                string newname = this.txtNewName.Text.Trim();
                //相对路径
                string _newDirName = string.Format("{0}/{1}", path, newname);
                if (Utils.DirectoryExists(_newDirName))
                {
                    JscriptMsg(string.Format("文件夹名：\"{0}\"已经存在，无法重命名！", newname), "");
                    return;
                }
                else
                {
                    _flag = Utils.CreateDirectory(_newDirName);
                }

                if (_flag)
                {
                    AddAdminLog(XYEnums.ActionEnum.Add.ToString(), $"【{action_type}】path:{path}-新建文件夹:{newname}");//记录日志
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