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
    public partial class dialog_plugin_update : Web.UI.ManagePage
    {
        protected string path = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            this.path = XYRequest.GetQueryString("path");
            if (string.IsNullOrWhiteSpace(this.path))
            {
                JscriptMsg("传输参数不正确！", "back");
                return;
            }

            if (!Page.IsPostBack)
            {
                ChkAdminLevel("sys_plugin_config", XYEnums.ActionEnum.Edit.ToString()); //检查权限
            }
        }


        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                ChkAdminLevel("sys_plugin_config", XYEnums.ActionEnum.Edit.ToString()); //检查权限

                //上传路径
                string _filePath = Server.MapPath(this.hid_upload_templetPath.Value);
                //目标路径
                string _targetPath = Server.MapPath($"/plugins/{path}/");


                //上传了更新包，先解压到插件目录，更新文件
                if (File.Exists(_filePath))
                {
                    //解压到目标文件夹
                    SharpZipHelper.UnZip(_filePath, _targetPath, "", true);

                }

                BLL.plugin bll = new BLL.plugin();
                //是否安装
                Model.plugin model = bll.GetInfo(_targetPath);
                if (model.isload == 1)
                {
                    //更新DLL
                    if (this.chk_update_dll.Checked)
                    {
                        //安装DLL
                        bll.DllCopy(Server.MapPath(siteConfig.webpath + @"bin"), _targetPath + @"bin");
                    }
                    //生成模板
                    if (this.chk_update_templete.Checked)
                    {
                        //生成模板
                        bll.MarkTemplet(siteConfig.webpath, "plugins/" + path, "templet", _targetPath, @"plugin/urls");
                    }
                    //更新URL重写规则
                    if (this.chk_update_urls.Checked)
                    {
                        //删除URL映射
                        bll.RemoveNodes(_targetPath, @"plugin/urls");
                        //添加URL映射
                        bll.AppendNodes(_targetPath, @"plugin/urls");
                    }
                    //更新后台导航
                    if (this.chk_update_menu.Checked)
                    {
                        //删除后台导航记录
                        bll.RemoveMenuNodes(_targetPath, @"plugin/menu");
                        //添加后台导航记录
                        bll.AppendMenuNodes($"{siteConfig.webpath}plugins/{path}/", _targetPath, @"plugin/menu", "sys_application");

                    }
                }
                else
                {
                    JscriptMsg("插件更新包已覆盖上传，但该插件尚未安装，不执行任何更新选项！", "", "CloseDialog()");
                }

                if (File.Exists(_filePath))
                {
                    //删除上传文件
                    File.Delete(_filePath);
                }

                AddAdminLog(XYEnums.ActionEnum.Edit.ToString(), $"更新插件：{path}");//记录日志
                JscriptMsg("插件更新成功！", "", "CloseDialog(1)");
            }
            catch (Exception ex)
            {
                JscriptMsg(ex.Message, "");
            }
        }
    }
}