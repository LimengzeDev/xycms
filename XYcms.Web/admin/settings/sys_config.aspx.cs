using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using XYcms.Common;

namespace XYcms.Web.admin.settings
{
    public partial class sys_config : Web.UI.ManagePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                ChkAdminLevel("sys_config", XYEnums.ActionEnum.View.ToString()); //检查权限
                ShowInfo();
            }
        }

        #region 赋值操作=================================
        private void ShowInfo()
        {
            BLL.sys_config bll = new BLL.sys_config();
            Model.sys_config model = bll.loadConfig();
            this.txt_categorys.Text = model.categorys;
        }
        #endregion

        /// <summary>
        /// 保存配置信息
        /// </summary>
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            ChkAdminLevel("sys_config", XYEnums.ActionEnum.Edit.ToString()); //检查权限
            BLL.sys_config bll = new BLL.sys_config();
            Model.sys_config model = bll.loadConfig();
            try
            {
                model.categorys = this.txt_categorys.Text;

                bll.saveConifg(model);
                AddAdminLog(XYEnums.ActionEnum.Edit.ToString(), "修改系统配置信息"); //记录日志
                JscriptMsg("修改系统配置成功！", "sys_config.aspx");
            }
            catch
            {
                JscriptMsg("文件写入失败，请检查文件夹权限！", "");
            }
        }

    }
}