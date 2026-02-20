using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using XYcms.Common;

namespace XYcms.Web.admin.manager
{
    public partial class column_auth : Web.UI.ManagePage
    {
        private int user_id = 0;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!int.TryParse(Request.QueryString["user_id"] as string, out this.user_id))
            {
                JscriptMsg("传输参数不正确！", "back");
                return;
            }
            if (!new BLL.manager().Exists(this.user_id))
            {
                JscriptMsg("用户不存在或已被删除！", "back");
                return;
            }
            else
            {
                this.hid_UserId.Value = user_id.ToString();
            }

            if (!Page.IsPostBack)
            {
                ChkAdminLevel("manager_list", XYEnums.ActionEnum.ColumnAuth.ToString()); //检查权限
            }
        }

        //保存
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            ChkAdminLevel("manager_list", XYEnums.ActionEnum.ColumnAuth.ToString()); //检查权限

            BLL.column_user_auth bll = new BLL.column_user_auth();
            string hidModuleStr = this.hid_ModuleStr.Value;
            if (!string.IsNullOrWhiteSpace(hidModuleStr))
            {
                hidModuleStr = ("," + hidModuleStr).Replace(",0,", ",");
                hidModuleStr = hidModuleStr.TrimStart(',');
                hidModuleStr = hidModuleStr.TrimEnd(',');
            }

            Model.column_user_auth model = new Model.column_user_auth();
            model.user_id = this.user_id;
            model.column_ids = hidModuleStr;
            model.last_update_time = DateTime.Now;

            try
            {

                if (bll.Exists(this.user_id))
                {
                    bll.Update(model);
                    AddAdminLog(XYEnums.ActionEnum.ColumnAuth.ToString(), "设置用户栏目权限:" + model.user_id); //记录日志
                }
                else
                {
                    model.id = Guid.NewGuid();
                    bll.Add(model);
                    AddAdminLog(XYEnums.ActionEnum.ColumnAuth.ToString(), "设置用户栏目权限:" + model.user_id); //记录日志
                }

                JscriptMsg("设置栏目权限成功！", "manager_list.aspx");
            }
            catch
            {
                JscriptMsg("保存过程中发生错误！", "");
                return;
            }

        }
    }
}