using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using XYcms.Common;

namespace XYcms.Web.admin.settings
{
    public partial class zd_list : Web.UI.ManagePage
    {
        BLL.zd_value bll = new BLL.zd_value();
        Model.zd_value model = null;

        protected int totalCount;
        protected int id;
        protected int pageSize;

        protected void Page_Load(object sender, EventArgs e)
        {
			this.pageSize = GetPageSize(10); //每页数量
            if (!Page.IsPostBack)
            {
                ChkAdminLevel("sys_zd_manage", XYEnums.ActionEnum.View.ToString()); //检查权限
                BindZdType(); //绑定字典类型
                BindParentCode();
                BindRpt();
                InitData();
            }

        }

        private void InitData()
        {
            int type_id = Utils.StrToInt(this.ddlZdType.SelectedValue, 0);
            this.txtCode.Text = bll.GetZdCode(type_id);
        }

        #region 绑定下拉框=================================
        private void BindZdType()
        {
            BLL.zd_type bll = new BLL.zd_type();
            DataTable dt = bll.GetList(0, "", "sort_id asc,id asc").Tables[0];

            if (dt.Rows.Count > 0)
            {
                this.ddlZdType.Items.Clear();
                this.ddlZdType.DataSource = dt;
                this.ddlZdType.DataTextField = "type_name";
                this.ddlZdType.DataValueField = "id";
                this.ddlZdType.DataBind();
            }
            else
            {
                this.ddlZdType.Items.Insert(0, new ListItem("无字典类型", ""));
            }
        }

        private void BindParentCode()
        {
            string _strWhere = $" type_id={Utils.StrToInt(this.ddlZdType.SelectedValue, 0)} ";

            DataTable dt = bll.GetList(0, _strWhere, "sort_id,zd_code,id").Tables[0];
            this.ddlParentCode.Items.Clear();
            this.ddlParentCode.DataSource = dt;
            this.ddlParentCode.DataTextField = "zd_name";
            this.ddlParentCode.DataValueField = "zd_code";
            this.ddlParentCode.DataBind();

            this.ddlParentCode.Items.Insert(0, new ListItem("无父级", "0"));
        }
        #endregion

        #region 数据绑定=================================
        private void BindRpt()
        {
            string _strWhere = GetStrWhere();
            string _orderby = "a.sort_id asc,a.zd_code";

            //this.AspNetPager1.PageSize = Utils.StrToInt(this.txtPageNum.Text.Trim(), 10);
			this.AspNetPager1.PageSize = this.pageSize;
            this.rptList.DataSource = bll.GetList(this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, _strWhere, _orderby, out this.totalCount);
            this.rptList.DataBind();

            this.AspNetPager1.RecordCount = this.totalCount;

            //绑定页码
            this.txtPageNum.Text = this.AspNetPager1.PageSize.ToString();

        }
        #endregion

        #region 组合SQL查询语句==========================
        private string GetStrWhere()
        {
            StringBuilder strTemp = new StringBuilder(" 1=1 ");

            int type_id = Utils.StrToInt(this.ddlZdType.SelectedValue, 0);
            if (type_id > 0)
            {
                strTemp.Append(" and a.type_id=" + type_id);
            }

            string keywords = this.txtKeywords.Text.Trim();

            if (!string.IsNullOrEmpty(keywords))
            {
                strTemp.Append(" and (a.zd_name like  '%" + keywords + "%')");
            }

            return strTemp.ToString();
        }

        #endregion

        #region 返回每页数量=============================
        private int GetPageSize(int _default_size)
        {
            int _pagesize;
            if (int.TryParse(Utils.CookieGet("zd_page_size", "XYcmsPage"), out _pagesize))
            {
                if (_pagesize > 0)
                {
                    return _pagesize;
                }
            }
            return _default_size;
        }
        #endregion

        //分页事件
        protected void AspNetPager1_PageChanged(object sender, EventArgs e)
        {
            BindRpt();
        }

        //关健字查询
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            this.AspNetPager1.CurrentPageIndex = 1;
            BindRpt();
        }

        //筛选类型 
        protected void ddlZdType_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.AspNetPager1.CurrentPageIndex = 1;
            BindParentCode();
            BindRpt();
            InitData();
        }

        //设置分页数量
        protected void txtPageNum_TextChanged(object sender, EventArgs e)
        {
            int _pagesize;
            if (int.TryParse(txtPageNum.Text.Trim(), out _pagesize))
            {
                if (_pagesize > 0)
                {
                    Utils.CookieWrite("zd_page_size", "XYcmsPage", _pagesize.ToString(), 14400);
                }
            }
            this.pageSize = _pagesize;
            this.AspNetPager1.CurrentPageIndex = 1;
            BindRpt();
        }

        //保存排序
        protected void btnSave_Click(object sender, EventArgs e)
        {
            ChkAdminLevel("sys_zd_manage", XYEnums.ActionEnum.Edit.ToString()); //检查权限

            for (int i = 0; i < rptList.Items.Count; i++)
            {
                int id = int.Parse(((HiddenField)rptList.Items[i].FindControl("hidId")).Value);
                int sortId;
                if (!int.TryParse(((TextBox)rptList.Items[i].FindControl("txtSortId")).Text.Trim(), out sortId))
                {
                    sortId = 99;
                }
                bll.UpdateSort(id, sortId);
            }
            AddAdminLog(XYEnums.ActionEnum.Edit.ToString(), "保存字典排序"); //记录日志
            System.Web.UI.ScriptManager.RegisterStartupScript(this.UpdatePanel1, this.GetType(), "MyScript", "jsprint('保存排序成功！', '');", true);
            //JscriptMsg("保存排序成功！", "");
            BindRpt();
        }

        //批量删除
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            ChkAdminLevel("sys_zd_manage", XYEnums.ActionEnum.Delete.ToString()); //检查权限
            int sucCount = 0;
            int errorCount = 0;
            BLL.zd_value bll = new BLL.zd_value();
            for (int i = 0; i < rptList.Items.Count; i++)
            {
                int id = int.Parse(((HiddenField)rptList.Items[i].FindControl("hidId")).Value);
                CheckBox cb = (CheckBox)rptList.Items[i].FindControl("chkId");
                if (cb.Checked)
                {
                    if (bll.Delete(id))
                    {
                        sucCount += 1;
                    }
                    else
                    {
                        errorCount += 1;
                    }
                }
            }
            AddAdminLog(XYEnums.ActionEnum.Delete.ToString(), "删除字典成功" + sucCount + "条，失败" + errorCount + "条"); //记录日志
            System.Web.UI.ScriptManager.RegisterStartupScript(this.UpdatePanel1, this.GetType(), "MyScript", $"jsprint('删除成功{sucCount}条，失败{errorCount}条！', '');", true);

            //JscriptMsg("删除成功" + sucCount + "条，失败" + errorCount + "条！", "", "parent.loadMenuTree");
            BindRpt();
            InitData();
        }

        //新增字典
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            string type_id = this.ddlZdType.SelectedValue;
            string zd_name = this.txtName.Text.Trim();
            string zd_code = this.txtCode.Text.Trim();
            string zd_desc = this.txtDesc.Text.Trim();
            string sort_id = this.txtSort.Text.Trim();

            if (!IsInteger(zd_code))
            {
                System.Web.UI.ScriptManager.RegisterStartupScript(this.UpdatePanel1, this.GetType(), "MyScript", "jsprint('字典取值格式不正确，请重新输入！', '');", true);
            }
            else if (bll.ExistsByName(type_id, zd_name))
            {
                System.Web.UI.ScriptManager.RegisterStartupScript(this.UpdatePanel1, this.GetType(), "MyScript", "jsprint('名称重复，请重新输入！', '');", true);
            }
            else if (bll.ExistsByCode(type_id, zd_code))
            {
                System.Web.UI.ScriptManager.RegisterStartupScript(this.UpdatePanel1, this.GetType(), "MyScript", "jsprint('取值重复，请重新输入！', '');", true);
            }
            else
            {
                if (string.IsNullOrWhiteSpace(sort_id))
                {
                    sort_id = "99";
                }
                model = new Model.zd_value();
                model.parent_code = this.ddlParentCode.SelectedValue;
                model.type_id = int.Parse(type_id);
                model.zd_name = zd_name;
                model.zd_code = zd_code;
                model.description = zd_desc;
                model.sort_id = int.Parse(sort_id);
                model.add_time = DateTime.Now;
                model.add_user_id = GetAdminInfo().id;
                model.last_update_time = DateTime.Now;
                model.last_update_user_id = GetAdminInfo().id;

                if (bll.Add(model) > 0)
                {
                    this.txtName.Text = "";
                    this.txtCode.Text = "";
                    this.txtDesc.Text = "";
                    AddAdminLog(XYEnums.ActionEnum.Add.ToString(), "新增字典类型:" + model.zd_name); //记录日志
                    BindParentCode();
                    BindRpt();
                    InitData();
                    System.Web.UI.ScriptManager.RegisterStartupScript(this.UpdatePanel1, this.GetType(), "MyScript", "jsprint('新增字典成功！', '');", true);
                }
            }
        }

        protected void rptList_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "Edit")
            {
                ((Panel)e.Item.FindControl("plItem")).Visible = false;
                ((Panel)e.Item.FindControl("plEdit")).Visible = true;
            }
            else if (e.CommandName == "Cancel")
            {
                ((Panel)e.Item.FindControl("plItem")).Visible = true;
                ((Panel)e.Item.FindControl("plEdit")).Visible = false;
                id = -1;
                BindRpt();
            }
            else if (e.CommandName == "Update")
            {
                //Update
                string zd_name = ((TextBox)this.rptList.Items[e.Item.ItemIndex].FindControl("zd_name")).Text.Trim();
                string zd_code = ((TextBox)this.rptList.Items[e.Item.ItemIndex].FindControl("zd_code")).Text.Trim();
                string description = ((TextBox)this.rptList.Items[e.Item.ItemIndex].FindControl("description")).Text.Trim();
                string sort_id = ((TextBox)this.rptList.Items[e.Item.ItemIndex].FindControl("sort_id")).Text.Trim();

                if (!IsInteger(zd_code))
                {
                    System.Web.UI.ScriptManager.RegisterStartupScript(this.UpdatePanel1, this.GetType(), "MyScript", "jsprint('字典取值格式不正确，请重新输入！', '');", true);
                }
                else
                {
                    id = int.Parse(e.CommandArgument.ToString());
                    model = bll.GetModel(id);
                    if (model != null)
                    {
                        string old_zd_name = model.zd_name;
                        string old_zd_code = model.zd_code;
                        if (bll.ExistsByName(model.type_id.ToString(), zd_name, old_zd_name))
                        {
                            System.Web.UI.ScriptManager.RegisterStartupScript(this.UpdatePanel1, this.GetType(), "MyScript", "jsprint('名称重复，请重新输入！', '');", true);
                        }
                        else if (bll.ExistsByCode(model.type_id.ToString(), zd_code, old_zd_code))
                        {
                            System.Web.UI.ScriptManager.RegisterStartupScript(this.UpdatePanel1, this.GetType(), "MyScript", "jsprint('取值重复，请重新输入！', '');", true);
                        }
                        else
                        {
                            if (string.IsNullOrWhiteSpace(sort_id))
                            {
                                sort_id = "99";
                            }
                            model.zd_name = zd_name;
                            model.zd_code = zd_code;
                            model.description = description;
                            model.sort_id = int.Parse(sort_id);
                            model.last_update_time = DateTime.Now;
                            model.last_update_user_id = GetAdminInfo().id;

                            if (bll.Update(model))
                            {
                                AddAdminLog(XYEnums.ActionEnum.Add.ToString(), $"修改字典:{ model.id}- [{old_zd_name}]"); //记录日志
                                System.Web.UI.ScriptManager.RegisterStartupScript(this.UpdatePanel1, this.GetType(), "MyScript", "jsprint('修改字典成功！', '');", true);
                                BindRpt();
                                InitData();
                            }
                        }
                    }
                }
            }
            else if (e.CommandName == "Delete")
            {
                //Delete
                id = int.Parse(e.CommandArgument.ToString());
                model = bll.GetModel(id);
                string old_zd_name = model.zd_name;
                if (bll.Delete(id))
                {
                    AddAdminLog(XYEnums.ActionEnum.Add.ToString(), $"删除字典:{ model.id}- [{old_zd_name}]"); //记录日志
                    System.Web.UI.ScriptManager.RegisterStartupScript(this.UpdatePanel1, this.GetType(), "MyScript", "jsprint('删除字典成功！', '');", true);
                    BindRpt();
                    InitData();
                }
            }
        }

        //判断是否为正整数（非0开头）
        protected bool IsInteger(string value)
        {
            string pattern = @"^[1-9][0-9]*$";
            return Regex.IsMatch(value, pattern);
        }

    }
}