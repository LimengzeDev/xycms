using System;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Senparc.Weixin.MP.Entities.Menu;
using XYcms.Common;
using Senparc.Weixin.MP.Containers;
using Senparc.Weixin.MP.CommonAPIs;
using Senparc.Weixin.MP.Entities;

namespace XYcms.Web.admin.weixin
{
    public partial class menu_edit : Web.UI.ManagePage
    {
        string accessToken = null;
        Model.weixin_account model;
        private string action = XYEnums.ActionEnum.Add.ToString(); //操作类型
        private int id = 0; //公众账户ID

        protected void Page_Load(object sender, EventArgs e)
        {
            string _action = XYRequest.GetQueryString("action");

            if (!string.IsNullOrEmpty(_action) && _action == XYEnums.ActionEnum.Edit.ToString())
            {
                this.action = XYEnums.ActionEnum.Edit.ToString();//修改类型
                this.id = XYRequest.GetQueryInt("id");
                if (this.id == 0)
                {
                    JscriptMsg("传输参数不正确！", "back");
                    return;
                }
                if (!new BLL.weixin_account().Exists(this.id))
                {
                    JscriptMsg("记录不存在或已删除！", "back");
                    return;
                }
            }
            if (!Page.IsPostBack)
            {
                ChkAdminLevel("weixin_custom_menu", XYEnums.ActionEnum.View.ToString()); //检查权限
                TreeBind(); //绑定公众账户

                //绑定按钮类型
                //BindDDL(ddlTop1Type);
                //BindDDL(ddlTop2Type);
                //BindDDL(ddlTop3Type);

                //BindDDL(ddlMenu11Type);
                //BindDDL(ddlMenu21Type);
                //BindDDL(ddlMenu31Type);

                //BindDDL(ddlMenu12Type);
                //BindDDL(ddlMenu22Type);
                //BindDDL(ddlMenu32Type);

                //BindDDL(ddlMenu13Type);
                //BindDDL(ddlMenu23Type);
                //BindDDL(ddlMenu33Type);

                //BindDDL(ddlMenu14Type);
                //BindDDL(ddlMenu24Type);
                //BindDDL(ddlMenu34Type);

                //BindDDL(ddlMenu15Type);
                //BindDDL(ddlMenu25Type);
                //BindDDL(ddlMenu35Type);

                if (action == XYEnums.ActionEnum.Edit.ToString()) //修改
                {
                    ShowInfo(this.id);
                }
            }
        }

        //绑定按钮类型
        private void BindDDL(DropDownList ddl)
        {
            ddl.Items.Clear();
            ddl.Items.Add(new ListItem("==选择按钮类型==", ""));
            ddl.Items.Add(new ListItem("点击推事件(click)", "click"));
            ddl.Items.Add(new ListItem("跳转URL(view)", "view"));
            ddl.Items.Add(new ListItem("扫码推事件(scancode_push)", "scancode_push"));
            ddl.Items.Add(new ListItem("扫码推事件且弹出“消息接收中”提示框(scancode_waitmsg)", "scancode_waitmsg"));
            ddl.Items.Add(new ListItem("弹出系统拍照发图(pic_sysphoto)", "pic_sysphoto"));
            ddl.Items.Add(new ListItem("弹出拍照或者相册发图(pic_photo_or_album)", "pic_photo_or_album"));
            ddl.Items.Add(new ListItem("弹出微信相册发图器(pic_weixin)", "pic_weixin"));
            ddl.Items.Add(new ListItem("弹出地理位置选择器(location_select)", "location_select"));
            //ddl.Items.Add(new ListItem("下发消息（除文本消息）", "media_id"));
            //ddl.Items.Add(new ListItem("跳转图文消息URL", "view_limited"));
        }


        #region 绑定公众账户=============================
        private void TreeBind()
        {
            BLL.weixin_account bll = new BLL.weixin_account();
            DataTable dt = bll.GetList(0, _strSiteIdInListWhere, "sort_id asc,id desc").Tables[0];

            this.ddlAccountId.Items.Clear();
            this.ddlAccountId.Items.Add(new ListItem("请选择公众账户", ""));
            foreach (DataRow dr in dt.Rows)
            {
                this.ddlAccountId.Items.Add(new ListItem(dr["name"].ToString(), dr["id"].ToString()));
            }
        }
        #endregion

        #region 赋值操作=================================
        private void ShowInfo(int account_id)
        {
            model = new BLL.weixin_account().GetModel(id);
            accessToken = AccessTokenContainer.TryGetAccessToken(model.appid, model.appsecret); //获取AccessToken

            ddlAccountId.SelectedValue = account_id.ToString(); //当前账户ID
            ddlAccountId.Enabled = false;
            //GetMenu(account_id);
        }
        #endregion

        #region 获取最新菜单=============================
        private void GetMenu(int account_id)
        {
            try
            {
                string error = string.Empty;
                if (!string.IsNullOrEmpty(error))
                {
                    JscriptMsg(error, string.Empty);
                    return;
                }

                //拉取菜单
                GetMenuResult result = CommonApi.GetMenu(accessToken);
                if (result.ErrorCodeValue == 0)
                {
                    var topButtonList = result.menu.button;
                    int topNum = topButtonList.Count;
                    TextBox txtName = new TextBox();
                    DropDownList ddlType = new DropDownList();
                    TextBox txtKey = new TextBox();
                    TextBox txtUrl = new TextBox();
                    for (int i = 0; i < topNum; i++)
                    {
                        var topButton = topButtonList[i];
                        if (topButton != null)
                        {
                            txtName = this.FindControl("txtTop" + (i + 1) + "Name") as TextBox;
                            ddlType = this.FindControl("ddlTop" + (i + 1) + "Type") as DropDownList;
                            txtKey = this.FindControl("txtTop" + (i + 1) + "Key") as TextBox;
                            txtUrl = this.FindControl("txtTop" + (i + 1) + "Url") as TextBox;
                            txtName.Text = topButton.name;

                            if (topButton.GetType() != typeof(SubButton))
                            {
                                ////下面无子菜单
                                //if (topButton.GetType() == typeof(SingleViewButton))
                                //{
                                //    ddlType.SelectedValue = ((SingleViewButton)topButton).type;
                                //    txtUrl.Text = ((SingleViewButton)topButton).url;
                                //}
                                //else if (topButton.GetType() == typeof(SingleClickButton))
                                //{
                                //    ddlType.SelectedValue = ((SingleClickButton)topButton).type;
                                //    txtKey.Text = ((SingleClickButton)topButton).key;
                                //}



                                if (topButton.GetType() == typeof(SingleClickButton))
                                {
                                    SingleClickButton top = (SingleClickButton)topButton;
                                    txtName.Text = top.name;
                                    ddlType.SelectedValue = top.type;
                                    txtKey.Text = top.key;
                                }
                                else if (topButton.GetType() == typeof(SingleViewButton))
                                {
                                    SingleViewButton top = (SingleViewButton)topButton;
                                    txtName.Text = top.name;
                                    ddlType.SelectedValue = top.type;
                                    txtUrl.Text = top.url;
                                }
                                else if (topButton.GetType() == typeof(SingleLocationSelectButton))
                                {
                                    SingleLocationSelectButton top = (SingleLocationSelectButton)topButton;
                                    txtName.Text = top.name;
                                    ddlType.SelectedValue = top.type;
                                    txtKey.Text = top.key;
                                }
                                else if (topButton.GetType() == typeof(SinglePicPhotoOrAlbumButton))
                                {
                                    SinglePicPhotoOrAlbumButton top = (SinglePicPhotoOrAlbumButton)topButton;
                                    txtName.Text = top.name;
                                    ddlType.SelectedValue = top.type;
                                    txtKey.Text = top.key;
                                }
                                else if (topButton.GetType() == typeof(SinglePicSysphotoButton))
                                {
                                    SinglePicSysphotoButton top = (SinglePicSysphotoButton)topButton;
                                    txtName.Text = top.name;
                                    ddlType.SelectedValue = top.type;
                                    txtKey.Text = top.key;
                                }
                                else if (topButton.GetType() == typeof(SinglePicWeixinButton))
                                {
                                    SinglePicWeixinButton top = (SinglePicWeixinButton)topButton;
                                    txtName.Text = top.name;
                                    ddlType.SelectedValue = top.type;
                                    txtKey.Text = top.key;
                                }
                                else if (topButton.GetType() == typeof(SingleScancodePushButton))
                                {
                                    SingleScancodePushButton top = (SingleScancodePushButton)topButton;
                                    txtName.Text = top.name;
                                    ddlType.SelectedValue = top.type;
                                    txtKey.Text = top.key;
                                }
                                else if (topButton.GetType() == typeof(SingleScancodeWaitmsgButton))
                                {
                                    SingleScancodeWaitmsgButton top = (SingleScancodeWaitmsgButton)topButton;
                                    txtName.Text = top.name;
                                    ddlType.SelectedValue = top.type;
                                    txtKey.Text = top.key;
                                }

                            }
                            else
                            {
                                //下面有子菜单
                                IList<SingleButton> subButtonList = ((SubButton)topButton).sub_button;
                                if (subButtonList != null && subButtonList.Count > 0)
                                {
                                    TextBox txtSubName = new TextBox();
                                    DropDownList ddlSubType = new DropDownList();
                                    TextBox txtSubKey = new TextBox();
                                    TextBox txtSubUrl = new TextBox();
                                    for (int j = 0; j < subButtonList.Count; j++)
                                    {
                                        txtSubName = this.FindControl("txtMenu" + (i + 1) + (j + 1) + "Name") as TextBox;
                                        ddlSubType = this.FindControl("ddlMenu" + (i + 1) + (j + 1) + "Type") as DropDownList;
                                        txtSubKey = this.FindControl("txtMenu" + (i + 1) + (j + 1) + "Key") as TextBox;
                                        txtSubUrl = this.FindControl("txtMenu" + (i + 1) + (j + 1) + "Url") as TextBox;

                                        if (subButtonList[j].GetType() == typeof(SingleClickButton))
                                        {
                                            SingleClickButton sub = (SingleClickButton)subButtonList[j];
                                            txtSubName.Text = sub.name;
                                            ddlSubType.SelectedValue = sub.type;
                                            txtSubKey.Text = sub.key;
                                        }
                                        else if (subButtonList[j].GetType() == typeof(SingleViewButton))
                                        {
                                            SingleViewButton sub = (SingleViewButton)subButtonList[j];
                                            txtSubName.Text = sub.name;
                                            ddlSubType.SelectedValue = sub.type;
                                            txtSubUrl.Text = sub.url;
                                        }
                                        else if (subButtonList[j].GetType() == typeof(SingleLocationSelectButton))
                                        {
                                            SingleLocationSelectButton sub = (SingleLocationSelectButton)subButtonList[j];
                                            txtSubName.Text = sub.name;
                                            ddlSubType.SelectedValue = sub.type;
                                            txtSubKey.Text = sub.key;
                                        }
                                        else if (subButtonList[j].GetType() == typeof(SinglePicPhotoOrAlbumButton))
                                        {
                                            SinglePicPhotoOrAlbumButton sub = (SinglePicPhotoOrAlbumButton)subButtonList[j];
                                            txtSubName.Text = sub.name;
                                            ddlSubType.SelectedValue = sub.type;
                                            txtSubKey.Text = sub.key;
                                        }
                                        else if (subButtonList[j].GetType() == typeof(SinglePicSysphotoButton))
                                        {
                                            SinglePicSysphotoButton sub = (SinglePicSysphotoButton)subButtonList[j];
                                            txtSubName.Text = sub.name;
                                            ddlSubType.SelectedValue = sub.type;
                                            txtSubKey.Text = sub.key;
                                        }
                                        else if (subButtonList[j].GetType() == typeof(SinglePicWeixinButton))
                                        {
                                            SinglePicWeixinButton sub = (SinglePicWeixinButton)subButtonList[j];
                                            txtSubName.Text = sub.name;
                                            ddlSubType.SelectedValue = sub.type;
                                            txtSubKey.Text = sub.key;
                                        }
                                        else if (subButtonList[j].GetType() == typeof(SingleScancodePushButton))
                                        {
                                            SingleScancodePushButton sub = (SingleScancodePushButton)subButtonList[j];
                                            txtSubName.Text = sub.name;
                                            ddlSubType.SelectedValue = sub.type;
                                            txtSubKey.Text = sub.key;
                                        }
                                        else if (subButtonList[j].GetType() == typeof(SingleScancodeWaitmsgButton))
                                        {
                                            SingleScancodeWaitmsgButton sub = (SingleScancodeWaitmsgButton)subButtonList[j];
                                            txtSubName.Text = sub.name;
                                            ddlSubType.SelectedValue = sub.type;
                                            txtSubKey.Text = sub.key;
                                        }


                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion

        //根据选择的账户跳转页面传参
        protected void ddlAccountId_SelectedIndexChanged(object sender, EventArgs e)
        {
            Response.Redirect(Utils.CombUrlTxt("menu_edit.aspx", "action={0}&id={1}", XYEnums.ActionEnum.Edit.ToString(), ddlAccountId.SelectedValue));
        }

        //保存
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                string error = string.Empty;

                if (!string.IsNullOrEmpty(error))
                {
                    JscriptMsg(error, string.Empty);
                    return;
                }

                //重新整理按钮信息
                ButtonGroup bg = new ButtonGroup();
                TextBox txtName = new TextBox();
                DropDownList ddlType = new DropDownList();
                TextBox txtKey = new TextBox();
                TextBox txtUrl = new TextBox();
                IList<BaseButton> topList = new List<BaseButton>();
                IList<SingleButton> subList = new List<SingleButton>();
                //菜单设置
                for (int i = 0; i < 3; i++)
                {
                    txtName = this.FindControl("txtTop" + (i + 1) + "Name") as TextBox;
                    ddlType = this.FindControl("ddlTop" + (i + 1) + "Type") as DropDownList;
                    txtKey = this.FindControl("txtTop" + (i + 1) + "Key") as TextBox;
                    txtUrl = this.FindControl("txtTop" + (i + 1) + "Url") as TextBox;
                    if (txtName.Text.Trim() == "")
                    {
                        // 如果名称为空，则忽略该菜单，以及下面的子菜单
                        continue;
                    }

                    subList = new List<SingleButton>();
                    TextBox txtSubName = new TextBox();
                    DropDownList ddlSubType = new DropDownList();
                    TextBox txtSubKey = new TextBox();
                    TextBox txtSubUrl = new TextBox();
                    for (int j = 0; j < 5; j++)
                    {
                        //子菜单的设置
                        txtSubName = this.FindControl("txtMenu" + (i + 1) + (j + 1) + "Name") as TextBox;
                        ddlSubType = this.FindControl("ddlMenu" + (i + 1) + (j + 1) + "Type") as DropDownList;
                        txtSubKey = this.FindControl("txtMenu" + (i + 1) + (j + 1) + "Key") as TextBox;
                        txtSubUrl = this.FindControl("txtMenu" + (i + 1) + (j + 1) + "Url") as TextBox;
                        if (txtSubName.Text.Trim() == "")
                        {
                            continue;
                        }


                        if (ddlSubType.SelectedValue.Equals("CLICK", StringComparison.OrdinalIgnoreCase))
                        {
                            SingleClickButton sub = new SingleClickButton();
                            sub.type = ddlSubType.SelectedValue.Trim();
                            sub.name = txtSubName.Text.Trim();
                            sub.key = txtSubKey.Text.Trim();
                            subList.Add(sub);
                        }
                        else if (ddlSubType.SelectedValue.Equals("VIEW", StringComparison.OrdinalIgnoreCase))
                        {
                            SingleViewButton sub = new SingleViewButton();
                            sub.type = ddlSubType.SelectedValue.Trim();
                            sub.name = txtSubName.Text.Trim();
                            sub.url = txtSubUrl.Text.Trim();
                            subList.Add(sub);
                        }
                        else if (ddlSubType.SelectedValue.Equals("LOCATION_SELECT", StringComparison.OrdinalIgnoreCase))
                        {
                            SingleLocationSelectButton sub = new SingleLocationSelectButton();
                            sub.type = ddlSubType.SelectedValue.Trim();
                            sub.name = txtSubName.Text.Trim();
                            sub.key = txtSubKey.Text.Trim();
                            subList.Add(sub);
                        }
                        else if (ddlSubType.SelectedValue.Equals("PIC_PHOTO_OR_ALBUM", StringComparison.OrdinalIgnoreCase))
                        {
                            SinglePicPhotoOrAlbumButton sub = new SinglePicPhotoOrAlbumButton();
                            sub.type = ddlSubType.SelectedValue.Trim();
                            sub.name = txtSubName.Text.Trim();
                            sub.key = txtSubKey.Text.Trim();
                            subList.Add(sub);
                        }
                        else if (ddlSubType.SelectedValue.Equals("PIC_SYSPHOTO", StringComparison.OrdinalIgnoreCase))
                        {
                            SinglePicSysphotoButton sub = new SinglePicSysphotoButton();
                            sub.type = ddlSubType.SelectedValue.Trim();
                            sub.name = txtSubName.Text.Trim();
                            sub.key = txtSubKey.Text.Trim();
                            subList.Add(sub);
                        }
                        else if (ddlSubType.SelectedValue.Equals("PIC_WEIXIN", StringComparison.OrdinalIgnoreCase))
                        {
                            SinglePicWeixinButton sub = new SinglePicWeixinButton();
                            sub.type = ddlSubType.SelectedValue.Trim();
                            sub.name = txtSubName.Text.Trim();
                            sub.key = txtSubKey.Text.Trim();
                            subList.Add(sub);
                        }
                        else if (ddlSubType.SelectedValue.Equals("SCANCODE_PUSH", StringComparison.OrdinalIgnoreCase))
                        {
                            SingleScancodePushButton sub = new SingleScancodePushButton();
                            sub.type = ddlSubType.SelectedValue.Trim();
                            sub.name = txtSubName.Text.Trim();
                            sub.key = txtSubKey.Text.Trim();
                            subList.Add(sub);
                        }
                        else
                        {
                            //扫码推事件且弹出“消息接收中”提示框
                            SingleScancodeWaitmsgButton sub = new SingleScancodeWaitmsgButton();
                            sub.type = ddlSubType.SelectedValue.Trim();
                            sub.name = txtSubName.Text.Trim();
                            sub.key = txtSubKey.Text.Trim();
                            subList.Add(sub);
                        }


                        if (txtSubUrl.Text.Trim() == "" && txtSubKey.Text.Trim() == "")
                        {
                            //报错 :子菜单必须有key和name
                            JscriptMsg("二级菜单的名称和key或者url必填！", string.Empty);
                            return;
                        }


                        //if (txtSubUrl.Text.Trim() != "")
                        //{
                        //    SingleViewButton sub = new SingleViewButton();
                        //    sub.name = txtSubName.Text.Trim();
                        //    sub.url = txtSubUrl.Text.Trim();
                        //    subList.Add(sub);
                        //}
                        //else if (txtSubKey.Text.Trim() != "")
                        //{
                        //    SingleClickButton sub = new SingleClickButton();
                        //    sub.name = txtSubName.Text.Trim();
                        //    sub.key = txtSubKey.Text.Trim();
                        //    subList.Add(sub);
                        //}
                        //else
                        //{
                        //    //报错 :子菜单必须有key和name
                        //    JscriptMsg("二级菜单的名称和key或者url必填！", string.Empty);
                        //    return;
                        //}
                    }

                    if (subList != null && subList.Count > 0)
                    {
                        //有子菜单, 该一级菜单是SubButton
                        if (subList.Count < 1)
                        {
                            JscriptMsg("子菜单个数必须为2至5个！", string.Empty);
                            return;
                        }
                        SubButton topButton = new SubButton(Utils.CutString(txtName.Text.Trim(), 16));
                        topButton.sub_button.AddRange(subList);
                        topList.Add(topButton);
                    }
                    else
                    {
                        // 无子菜单
                        if (txtKey.Text.Trim() == "" && txtUrl.Text.Trim() == "")
                        {
                            JscriptMsg("如无子菜单，必须填写Key或者URL值！", string.Empty);
                            return;
                        }



                        if (ddlType.SelectedValue.Equals("CLICK", StringComparison.OrdinalIgnoreCase))
                        {
                            SingleClickButton topSingleButton = new SingleClickButton();
                            topSingleButton.type = ddlType.SelectedValue.Trim();
                            topSingleButton.name = txtName.Text.Trim();
                            topSingleButton.key = txtKey.Text.Trim();
                            topList.Add(topSingleButton);
                        }
                        else if (ddlType.SelectedValue.Equals("VIEW", StringComparison.OrdinalIgnoreCase))
                        {
                            SingleViewButton topSingleButton = new SingleViewButton();
                            topSingleButton.type = ddlType.SelectedValue.Trim();
                            topSingleButton.name = txtName.Text.Trim();
                            topSingleButton.url = txtUrl.Text.Trim();
                            topList.Add(topSingleButton);
                        }
                        else if (ddlType.SelectedValue.Equals("LOCATION_SELECT", StringComparison.OrdinalIgnoreCase))
                        {
                            SingleLocationSelectButton topSingleButton = new SingleLocationSelectButton();
                            topSingleButton.type = ddlType.SelectedValue.Trim();
                            topSingleButton.name = txtName.Text.Trim();
                            topSingleButton.key = txtKey.Text.Trim();
                            topList.Add(topSingleButton);
                        }
                        else if (ddlType.SelectedValue.Equals("PIC_PHOTO_OR_ALBUM", StringComparison.OrdinalIgnoreCase))
                        {
                            SinglePicPhotoOrAlbumButton topSingleButton = new SinglePicPhotoOrAlbumButton();
                            topSingleButton.type = ddlType.SelectedValue.Trim();
                            topSingleButton.name = txtName.Text.Trim();
                            topSingleButton.key = txtKey.Text.Trim();
                            topList.Add(topSingleButton);
                        }
                        else if (ddlType.SelectedValue.Equals("PIC_SYSPHOTO", StringComparison.OrdinalIgnoreCase))
                        {
                            SinglePicSysphotoButton topSingleButton = new SinglePicSysphotoButton();
                            topSingleButton.type = ddlType.SelectedValue.Trim();
                            topSingleButton.name = txtName.Text.Trim();
                            topSingleButton.key = txtKey.Text.Trim();
                            topList.Add(topSingleButton);
                        }
                        else if (ddlType.SelectedValue.Equals("PIC_WEIXIN", StringComparison.OrdinalIgnoreCase))
                        {
                            SinglePicWeixinButton topSingleButton = new SinglePicWeixinButton();
                            topSingleButton.type = ddlType.SelectedValue.Trim();
                            topSingleButton.name = txtName.Text.Trim();
                            topSingleButton.key = txtKey.Text.Trim();
                            topList.Add(topSingleButton);
                        }
                        else if (ddlType.SelectedValue.Equals("SCANCODE_PUSH", StringComparison.OrdinalIgnoreCase))
                        {
                            SingleScancodePushButton topSingleButton = new SingleScancodePushButton();
                            topSingleButton.type = ddlType.SelectedValue.Trim();
                            topSingleButton.name = txtName.Text.Trim();
                            topSingleButton.key = txtKey.Text.Trim();
                            topList.Add(topSingleButton);
                        }
                        else
                        {
                            //扫码推事件且弹出“消息接收中”提示框
                            SingleScancodeWaitmsgButton topSingleButton = new SingleScancodeWaitmsgButton();
                            topSingleButton.type = ddlType.SelectedValue.Trim();
                            topSingleButton.name = txtName.Text.Trim();
                            topSingleButton.key = txtKey.Text.Trim();
                            topList.Add(topSingleButton);
                        }

                        //if (txtUrl.Text.Trim() != "")
                        //{  //view 页面跳转
                        //    SingleViewButton topSingleButton = new SingleViewButton();
                        //    topSingleButton.name = txtName.Text.Trim();
                        //    topSingleButton.url = txtUrl.Text.Trim();
                        //    topList.Add(topSingleButton);
                        //}
                        //else if (txtKey.Text.Trim() != "")
                        //{
                        //    SingleClickButton topSingleButton = new SingleClickButton();
                        //    topSingleButton.name = txtName.Text.Trim();
                        //    topSingleButton.key = txtKey.Text.Trim();
                        //    topList.Add(topSingleButton);
                        //}
                    }
                }

                bg.button.AddRange(topList);
                var result = CommonApi.CreateMenu(accessToken, bg);
                JscriptMsg("自定义菜单保存成功！", "menu_list.aspx");
            }
            catch (Exception ex)
            {
                JscriptMsg("出错了：" + ex.Message, string.Empty);
            }
        }
    }
}