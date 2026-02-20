using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using XYcms.Common;

namespace XYcms.Web.admin.settings
{
    public partial class zd_type_list : Web.UI.ManagePage
    {
        BLL.zd_type bll = new BLL.zd_type();
        Model.zd_type model = null;

        protected int totalCount;
        protected int id;
        protected int pageSize;
		
        protected void Page_Load(object sender, EventArgs e)
        {
			this.pageSize = GetPageSize(10); //每页数量
            if (!Page.IsPostBack)
            {
                ChkAdminLevel("sys_zd_manage", XYEnums.ActionEnum.View.ToString()); //检查权限
                BindRpt();
            }
        }


        #region 数据绑定=================================
        private void BindRpt()
        {
            string _strWhere = GetStrWhere();
            string _orderby = "sort_id asc,id ";

            //this.AspNetPager1.PageSize = Utils.StrToInt(this.txtPageNum.Text.Trim(), 10);
			this.AspNetPager1.PageSize = this.pageSize;
            this.rptList.DataSource = bll.GetList(this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, _strWhere, _orderby, out this.totalCount);
            this.rptList.DataBind();

            this.AspNetPager1.RecordCount = this.totalCount;
            //绑定页码
            txtPageNum.Text = this.AspNetPager1.PageSize.ToString();
        }
        #endregion

        #region 组合SQL查询语句==========================
        private string GetStrWhere()
        {
            StringBuilder strTemp = new StringBuilder(" 1=1 ");

            string keywords = this.txtKeywords.Text.Trim();

            if (!string.IsNullOrEmpty(keywords))
            {
                strTemp.Append(" and ([type_name] like  '%" + keywords + "%')");
            }

            return strTemp.ToString();
        }
        #endregion

        #region 返回每页数量=============================
        private int GetPageSize(int _default_size)
        {
            int _pagesize;
            if (int.TryParse(Utils.CookieGet("zd_type_page_size", "XYcmsPage"), out _pagesize))
            {
                if (_pagesize > 0)
                {
                    return _pagesize;
                }
            }
            return _default_size;
        }
        #endregion

        //设置分页数量
        protected void txtPageNum_TextChanged(object sender, EventArgs e)
        {
            int _pagesize;
            if (int.TryParse(txtPageNum.Text.Trim(), out _pagesize))
            {
                if (_pagesize > 0)
                {
                    Utils.CookieWrite("zd_type_page_size", "XYcmsPage", _pagesize.ToString(), 14400);
                }
            }
            this.pageSize = _pagesize;
            this.AspNetPager1.CurrentPageIndex = 1;
            BindRpt();
        }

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
                string type_name = ((TextBox)this.rptList.Items[e.Item.ItemIndex].FindControl("type_name")).Text.Trim();
                string call_index = ((TextBox)this.rptList.Items[e.Item.ItemIndex].FindControl("call_index")).Text.Trim();
                string sort_id = ((TextBox)this.rptList.Items[e.Item.ItemIndex].FindControl("sort_id")).Text.Trim();


                id = int.Parse(e.CommandArgument.ToString());
                model = bll.GetModel(id);
                if (model != null)
                {
                    string old_type_name = model.type_name;
                    string old_call_index = model.call_index;
                    if (bll.ExistsByName(type_name, old_type_name))
                    {
                        System.Web.UI.ScriptManager.RegisterStartupScript(this.UpdatePanel1, this.GetType(), "MyScript", "jsprint('名称重复，请重新输入！', '');", true);
                    }
                    else if (bll.ExistsByIndex(call_index, old_call_index))
                    {
                        System.Web.UI.ScriptManager.RegisterStartupScript(this.UpdatePanel1, this.GetType(), "MyScript", "jsprint('别名重复，请重新输入！', '');", true);
                    }
                    else
                    {
                        if (string.IsNullOrWhiteSpace(sort_id))
                        {
                            sort_id = "99";
                        }
                        model.type_name = type_name;
                        model.call_index = call_index;
                        model.sort_id = int.Parse(sort_id);
                        model.last_update_time = DateTime.Now;
                        model.last_update_user_id = GetAdminInfo().id;

                        if (bll.Update(model))
                        {
                            AddAdminLog(XYEnums.ActionEnum.Add.ToString(), $"修改字典类型:{ model.id}- [{old_type_name}]"); //记录日志
                            System.Web.UI.ScriptManager.RegisterStartupScript(this.UpdatePanel1, this.GetType(), "MyScript", "jsprint('修改字典类型成功！', '');", true);
                            BindRpt();
                        }
                    }
                }
            }
            else if (e.CommandName == "Delete")
            {
                //Delete
                id = int.Parse(e.CommandArgument.ToString());
                model = bll.GetModel(id);
                string old_type_name = model.type_name;
                if (bll.ExistsChild(id))
                {
                    System.Web.UI.ScriptManager.RegisterStartupScript(this.UpdatePanel1, this.GetType(), "MyScript", "jsprint('删除失败：请先删除字典数据！', '');", true);
                }
                else if (bll.Delete(id))
                {
                    AddAdminLog(XYEnums.ActionEnum.Add.ToString(), $"删除字典类型:{ model.id}- [{old_type_name}]"); //记录日志
                    System.Web.UI.ScriptManager.RegisterStartupScript(this.UpdatePanel1, this.GetType(), "MyScript", "jsprint('删除字典类型成功！', '');", true);
                    BindRpt();
                }
                else
                {
                    System.Web.UI.ScriptManager.RegisterStartupScript(this.UpdatePanel1, this.GetType(), "MyScript", "jsprint('删除失败！', '');", true);
                }
            }

        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            string type_name = this.txtName.Text.Trim();
            string call_index = this.txtCallIndex.Text.Trim();
            string sort_id = this.txtSortId.Text.Trim();

            if (bll.ExistsByName(type_name))
            {
                System.Web.UI.ScriptManager.RegisterStartupScript(this.UpdatePanel1, this.GetType(), "MyScript", "jsprint('名称重复，请重新输入！', '');", true);
            }
            else if (bll.ExistsByIndex(call_index))
            {
                System.Web.UI.ScriptManager.RegisterStartupScript(this.UpdatePanel1, this.GetType(), "MyScript", "jsprint('别名重复，请重新输入！', '');", true);
            }
            else
            {
                if (string.IsNullOrWhiteSpace(sort_id))
                {
                    sort_id = "99";
                }
                model = new Model.zd_type();
                model.type_name = type_name;
                model.call_index = call_index;
                model.sort_id = int.Parse(sort_id);
                model.add_time = DateTime.Now;
                model.add_user_id = GetAdminInfo().id;
                model.last_update_time = DateTime.Now;
                model.last_update_user_id = GetAdminInfo().id;

                if (bll.Add(model) > 0)
                {
                    this.txtName.Text = "";
                    this.txtCallIndex.Text = "";
                    AddAdminLog(XYEnums.ActionEnum.Add.ToString(), "新增字典类型:" + model.type_name); //记录日志
                    BindRpt();
                    System.Web.UI.ScriptManager.RegisterStartupScript(this.UpdatePanel1, this.GetType(), "MyScript", "jsprint('新增字典类型成功！', '');", true);
                }
            }
        }


        //protected void rptList_ItemDataBound(object sender, RepeaterItemEventArgs e)
        //{
        //    //ListItemType.Item  单数行
        //    //ListItemType.AlternatingItem 双数行
        //    if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        //    {
        //        DataRowView drv = (DataRowView)e.Item.DataItem;
        //        int _typeId = int.Parse(drv["id"].ToString());

        //        if (_typeId != id)
        //        {
        //            e.Item.FindControl("plItem").Visible = true;
        //            e.Item.FindControl("plEdit").Visible = false;
        //        }
        //        else
        //        {
        //            e.Item.FindControl("plItem").Visible = false;
        //            e.Item.FindControl("plEdit").Visible = true;
        //        }
        //    }
        //}
    }
}