using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using XYcms.Common;

namespace XYcms.Web.admin.article
{
    public partial class article_audit : Web.UI.ManagePage
    {
        protected string nav_channel_name = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            this.nav_channel_name = XYRequest.GetQueryString("nav_channel_name");

            if (XYRequest.GetQueryString("action") == "DoAudit")
            {
                DoAudit();
            }

            if (!Page.IsPostBack)
            {
                AuditBind();
            }
        }

        #region 绑定快速选择=================================
        protected object AuditBind()
        {
            BLL.audit_option bll = new BLL.audit_option();
            DataTable dt = bll.GetList(0, string.Format(" user_id={0} ", GetAdminInfo().id), "sort_id,update_time desc").Tables[0];

            this.ddl.Items.Clear();
            this.ddl.Items.Add(new ListItem("快速选择审核意见…", ""));

            foreach (DataRow dr in dt.Rows)
            {
                string comment = dr["comment"].ToString().Trim();
                this.ddl.Items.Add(new ListItem(comment, comment));
            }
            return null;
        }
        protected void LbtnBind_Click(object sender, EventArgs e)
        {
            AuditBind();
        }
        #endregion

        #region 审核
        //审核-状态：0正常（无需审核）1不显示3待审核4审核通过5审核不通过6退稿
        private void DoAudit()
        {
            string _returnStr = "";
            try
            {
                this.nav_channel_name = XYRequest.GetFormString("nav_channel_name");
                //检查权限
                if (ChkHasAuth(this.nav_channel_name, XYEnums.ActionEnum.Audit.ToString()))
                {
                    string[] _aIds = null;
                    string _comment = XYRequest.GetFormString("AuditComment");
                    string _isSave = XYRequest.GetFormString("chkSave");
                    string eventArgumentValue = XYRequest.GetFormString("value");
                    string eventArgumentText = "";
                    switch (eventArgumentValue)
                    {
                        case "4":
                            eventArgumentText = "通过";
                            break;
                        case "5":
                            eventArgumentText = "不通过";
                            break;
                        case "6":
                            eventArgumentText = "退稿";
                            break;
                    }

                    if (!string.IsNullOrWhiteSpace(XYRequest.GetFormString("AIds")))
                        _aIds = XYRequest.GetFormString("AIds").Split(',');

                    if (_aIds != null && _aIds.Length > 0)
                    {
                        BLL.article bll = new BLL.article();
                        Model.article model = null;

                        for (int i = 0, len = _aIds.Length; i < len; i++)
                        {
                            int id = int.Parse(_aIds[i]);
                            model = bll.GetModel(id);
                            //状态0正常1不显示 6退稿 不参与审核
                            if (model != null && model.status >= 3 && model.status < 6)
                            {
                                bll.UpdateField(id, string.Format(" status={0}, audit_user_id={1},audit_user_name='{2}',audit_time='{3}',audit_comment='{4}' ", eventArgumentValue, GetAdminInfo().id, GetAdminInfo().user_name, DateTime.Now, _comment));
                                AddAdminLog(XYEnums.ActionEnum.Audit.ToString(), string.Format("审核内容：【{0}】{1}", eventArgumentText, model.title)); //记录日志
                            }
                        }
                        //保存到快速选择
                        if (_isSave == "1" && !string.IsNullOrWhiteSpace(_comment))
                        {
                            BLL.audit_option bll_audit_option = new BLL.audit_option();
                            Model.audit_option model_audit_option = new Model.audit_option();
                            model_audit_option.user_id = GetAdminInfo().id;
                            model_audit_option.comment = _comment;
                            model_audit_option.update_time = DateTime.Now;
                            model_audit_option.sort_id = 99;
                            bll_audit_option.Add(model_audit_option);
                        }
                        //JscriptMsg("批量审核成功！", Request.Url.PathAndQuery);
                        _returnStr = "审核成功！";
                    }
                    else
                    {
                        //请选择要操作的数据
                        _returnStr = "没有要操作的数据！";
                    }
                }
                else
                {
                    _returnStr = "您没有权限！";
                }
            }
            catch(Exception ex)
            {
                _returnStr = "操作异常！";
            }
            finally
            {
                Response.Write(_returnStr);
                Response.End();
            }
        }
        #endregion
    }
}