<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="zd_list.aspx.cs" Inherits="XYcms.Web.admin.settings.zd_list" %>

<%@ Register Assembly="AspNetPager" Namespace="Wuqi.Webdiyer" TagPrefix="webdiyer" %>
<%@ Import Namespace="XYcms.Common" %>

<!DOCTYPE html>
<html>
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="width=device-width,minimum-scale=1.0,maximum-scale=1.0,initial-scale=1.0,user-scalable=no" />
    <meta name="apple-mobile-web-app-capable" content="yes" />
    <title>字典管理</title>
    <link href="../../scripts/artdialog/ui-dialog.css" rel="stylesheet" type="text/css" />
    <link href="../skin/default/style.css" rel="stylesheet" type="text/css" />
    <link href="../../css/pagination.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="../../scripts/jquery/jquery-1.11.2.min.js"></script>
    <script type="text/javascript" src="../../scripts/artdialog/dialog-plus-min.js"></script>
    <script type="text/javascript" charset="utf-8" src="../js/laymain.js"></script>
    <script type="text/javascript" charset="utf-8" src="../js/common.js"></script>
    <style type="text/css">
        .table-container {
            overflow-x: hidden;
        }

        .ltable {
            min-width: initial;
        }

        .toolbar-wrap {
            padding: 0;
        }

        .red {
            color: red;
        }

        .add {
            font-size: 13px;
            /*background-color: #fafafa;*/
            /*border: 1px solid #eeeeee;*/
            padding: 6px;
            margin-bottom: 10px;
        }
    </style>
    <script type="text/javascript">
        var windowNow = window.screen.height;
        var layheight1, layheight2;

        if (windowNow < 870) {
            layheight1 = '95%';
            layheight2 = '95%';
        }
        else {
            layheight1 = '580px';
            layheight2 = '580px';
        }

        function OpenTypeManager() {
            parent.layer.open({
                type: 2,
                title: ' 字典类型管理',
                //zIndex: 888,
                shadeClose: false,
                area: ['1000px', layheight2], //宽高
                offset: '50px',
                yes: function (index, layero) {
                    layer.close(index);
                },
                content: "settings/zd_type_list.aspx"
            });
        }


        function CheckSave() {
            var pattern = new RegExp("^[1-9][0-9]*$");
            $("#msg").html("");
            if ($('#ddlZdType').val() == null || $('#ddlZdType').val() == "") {
                $("#msg").html("请先添加字典类型！");
                return false;
            }
            if ($('#txtName').val() == "") {
                $("#msg").html("名称必填！");
                return false;
            }
            if (trim($("#txtCode").val()) == "") {
                $("#msg").html("字典值必填！");
                return false;
            }
            if (!pattern.test(trim($("#txtCode").val()))) {
                $("#msg").html("字典值必须是正整数(非0开头)！");
                return false;
            }

            if (trim($("#txtSort").val()) == "") {
                $("#msg").html("排序必填！");
                return false;
            }
            if (!pattern.test(trim($("#txtSort").val()))) {
                $("#msg").html("排序必须是正整数(非0开头)！");
                return false;
            }
            return true;
        }

        //使用layer方式
        function CheckDelete(objId) {
            var msg = "确定要删除吗（不可恢复）？";
            //var d = parent.dialog({
            //    title: '提示',
            //    content: msg,
            //    okValue: '确定',
            //    ok: function () {
            //        __doPostBack(objId, '');
            //        //eval(doEvent);
            //    },
            //    cancelValue: '取消',
            //    cancel: function () { }
            //}).showModal();


            parent.layer.confirm(msg, function (index) {
                parent.layer.close(index);
                __doPostBack(objId, '');
            });

            return false;
        }
    </script>
</head>

<body class="mainbody">
    <form id="form1" runat="server">
        <!--导航栏-->
        <div class="location">
            <a href="javascript:history.back(-1);" class="back"><i></i><span>返回上一页</span></a>
            <a href="../center.aspx" class="home"><i></i><span>首页</span></a>
            <i class="arrow"></i>
            <span>字典管理</span>
        </div>
        <!--/导航栏-->

        <!--工具栏-->
        <div id="floatHead" class="toolbar-wrap">
            <div class="toolbar">
                <div class="box-wrap">
                    <a class="menu-btn"></a>
                    <div class="l-list">
                        <ul class="icon-list">
                            <li><a class="all" href="javascript:;" onclick="checkAll(this);"><i></i><span>全选</span></a></li>
                            <%--<li><a class="add" href="report_edit.aspx?action=<%=XYEnums.ActionEnum.Add %>"><i></i><span>新增</span></a></li>--%>
                            <li>
                                <asp:LinkButton ID="btnSave" runat="server" CssClass="save" OnClick="btnSave_Click" ValidationGroup="3"><i></i><span>保存排序</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton ID="btnDelete" runat="server" CssClass="del" OnClientClick="return ExePostBack('btnDelete','确定要删除吗（不可恢复）？');" OnClick="btnDelete_Click"><i></i><span>删除</span></asp:LinkButton></li>
                            <li><a class="list" href="javascript:;" onclick="OpenTypeManager();"><i></i><span>字典类型管理</span></a></li>
                        </ul>
                        <div class="menu-list">
                            <div class="rule-single-select">
                                <asp:DropDownList ID="ddlZdType" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlZdType_SelectedIndexChanged"></asp:DropDownList>
                            </div>
                        </div>
                    </div>
                    <div class="r-list">
                        <asp:TextBox ID="txtKeywords" runat="server" CssClass="keyword" />
                        <asp:LinkButton ID="lbtnSearch" runat="server" CssClass="btn-search" OnClick="btnSearch_Click">查询</asp:LinkButton>
                    </div>
                </div>
            </div>
        </div>
        <!--/工具栏-->

        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <div class="toolbar">
                    <span class="red">*</span>父级：
                    <asp:DropDownList ID="ddlParentCode" runat="server" CssClass="input"></asp:DropDownList>
                    <span class="red">*</span>名称：<asp:TextBox ID="txtName" CssClass="input" Width="100px" runat="server"></asp:TextBox>
                    <span class="red">*</span>取值：<asp:TextBox ID="txtCode" CssClass="input" Width="100px" runat="server" onkeydown="return checkNumber(event);"></asp:TextBox>
                    <span class="red"></span>描述：<asp:TextBox ID="txtDesc" CssClass="input" Width="150px" runat="server" Style="height: 45px;" TextMode="MultiLine"></asp:TextBox>
                    <span class="red">*</span>排序：<asp:TextBox ID="txtSort" CssClass="input" Width="60px" runat="server" Text="99" onkeydown="return checkNumber(event);"></asp:TextBox>
                    <asp:Button ID="btnAdd" runat="server" Text="新增" OnClientClick="return CheckSave()" CssClass="btn" OnClick="btnAdd_Click" />
                    <span id="msg" class="red"></span>
                </div>

                <!--列表-->
                <div class="table-container">
                    <asp:Repeater ID="rptList" runat="server" OnItemCommand="rptList_ItemCommand">
                        <HeaderTemplate>
                            <table width="100%" border="0" cellspacing="0" cellpadding="0" class="ltable">
                                <tr>
                                    <th width="60">选择</th>
                                    <th width="8%" align="left">ID</th>
                                    <th align="left">名称</th>
                                    <th align="left">取值</th>
                                    <th align="left">描述</th>
                                    <th align="left">排序</th>
                                    <th>父级值</th>
                                    <th width="150">更新时间</th>
                                    <th width="15%">操作</th>
                                </tr>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:Panel ID="plItem" runat="server">
                                <tr class="<%# Container.ItemIndex%2==0?"":"odd_bg" %>">
                                    <td align="center">
                                        <asp:CheckBox ID="chkId" CssClass="checkall" runat="server" Style="vertical-align: middle;" />
                                        <asp:HiddenField ID="hidId" Value='<%#Eval("id")%>' runat="server" />
                                    </td>
                                    <td><%#Eval("id")%></td>
                                    <td><%#Eval("zd_name")%></td>
                                    <td><%#Eval("zd_code")%></td>
                                    <td><%#Eval("description")%></td>
                                    <td>
                                        <asp:TextBox ID="txtSortId" runat="server" Text='<%#Eval("sort_id")%>' CssClass="sort" ValidationGroup="3" onkeydown="return checkNumber(event);" />
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="排序必填！" CssClass="red" ValidationGroup="3" Display="Dynamic" ControlToValidate="txtSortId"></asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ErrorMessage="排序必须是正整数(非0开头)" CssClass="red" ValidationGroup="3" Display="Dynamic" ControlToValidate="txtSortId" ValidationExpression="^[1-9][0-9]*$"></asp:RegularExpressionValidator>

                                    </td>
                                    <td align="center"><%#Eval("parent_code")%></td>
                                    <td align="center"><%#Eval("last_update_time")%></td>
                                    <td align="center">
                                        <asp:LinkButton runat="server" ID="lbtEdit" CommandArgument='<%# DataBinder.Eval(Container.DataItem, "id")%>' CommandName="Edit" Text="修改"></asp:LinkButton>
                                        &nbsp;&nbsp;&nbsp;  
                                        <asp:LinkButton runat="server" ID="lbtDelete" ClientIDMode="AutoID" CommandArgument='<%# DataBinder.Eval(Container.DataItem, "id")%>' CommandName="Delete" Text="删除" OnClientClick="return CheckDelete(this.id.replace(/_/g, '$'));"></asp:LinkButton>
                                    </td>
                                </tr>
                            </asp:Panel>
                            <asp:Panel ID="plEdit" runat="server" Visible="false">
                                <tr>
                                    <td align="center">
                                        <asp:CheckBox ID="CheckBox1" CssClass="checkall" runat="server" Enabled="false" Style="vertical-align: middle;" />
                                    </td>
                                    <td><%# DataBinder.Eval(Container.DataItem,"id") %></td>
                                    <td>
                                        <asp:TextBox ID="zd_name" Text='<%# DataBinder.Eval(Container.DataItem,"zd_name") %>' runat="server" CssClass="input" Width="100px" ValidationGroup="2"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="名称必填！" CssClass="red" ValidationGroup="2" Display="Dynamic" ControlToValidate="zd_name"></asp:RequiredFieldValidator>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="zd_code" Text='<%# DataBinder.Eval(Container.DataItem,"zd_code") %>' runat="server" CssClass="input" Width="100px" ValidationGroup="2" onkeydown="return checkNumber(event);"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="取值必填！" CssClass="red" ValidationGroup="2" Display="Dynamic" ControlToValidate="zd_code"></asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ErrorMessage="取值必须是正整数(非0开头)" CssClass="red" ValidationGroup="2" Display="Dynamic" ControlToValidate="zd_code" ValidationExpression="^[1-9][0-9]*$"></asp:RegularExpressionValidator>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="description" Text='<%# DataBinder.Eval(Container.DataItem,"description") %>' runat="server" CssClass="input" Width="150px" Style="height: 45px;" TextMode="MultiLine" ValidationGroup="2"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="sort_id" Text='<%# DataBinder.Eval(Container.DataItem,"sort_id") %>' runat="server" CssClass="input" Width="60" ValidationGroup="2" onkeydown="return checkNumber(event);"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="排序必填！" CssClass="red" ValidationGroup="2" Display="Dynamic" ControlToValidate="sort_id"></asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ErrorMessage="排序必须是正整数(非0开头)" CssClass="red" ValidationGroup="2" Display="Dynamic" ControlToValidate="sort_id" ValidationExpression="^[1-9][0-9]*$"></asp:RegularExpressionValidator>
                                    </td>
                                    <td align="center"><%# DataBinder.Eval(Container.DataItem,"parent_code") %></td>
                                    <td align="center"><%# DataBinder.Eval(Container.DataItem,"last_update_time") %></td>
                                    <td align="center">
                                        <asp:LinkButton runat="server" ID="lbtUpdate" CommandArgument='<%# DataBinder.Eval(Container.DataItem, "id")%>' CommandName="Update" Text="更新" ValidationGroup="2"></asp:LinkButton>
                                        &nbsp;&nbsp;&nbsp;  
                                            <asp:LinkButton runat="server" ID="lbtCancel" CommandArgument='<%# DataBinder.Eval(Container.DataItem, "id")%>' CommandName="Cancel" Text="取消"></asp:LinkButton>
                                    </td>
                                </tr>
                            </asp:Panel>
                        </ItemTemplate>
                        <FooterTemplate>
                            <%#rptList.Items.Count == 0 ? "<tr><td align=\"center\" colspan=\"9\">暂无记录</td></tr>" : ""%>
                        </table>
                        </FooterTemplate>
                    </asp:Repeater>
                </div>
                <!--/列表-->

                <!--内容底部-->
                <div class="line20"></div>
                <div class="pagelist">
                    <div class="l-btns">
                        <span>显示</span><asp:TextBox ID="txtPageNum" runat="server" CssClass="pagenum" onkeydown="return checkNumber(event);"
                            OnTextChanged="txtPageNum_TextChanged" AutoPostBack="True"></asp:TextBox><span>条/页</span>
                    </div>
                    <webdiyer:AspNetPager ID="AspNetPager1" runat="server" AlwaysShow="True" PageSize="10" CustomInfoHTML="&lt;span&gt;共%RecordCount%记录&lt;/span&gt;" CustomInfoStyle="" CustomInfoTextAlign="NotSet" FirstPageText="首页" LastPageText="尾页" NavigationToolTipTextFormatString="{0}" NextPageText="下一页" OnPageChanged="AspNetPager1_PageChanged" PrevPageText="上一页" ShowNavigationToolTip="True" ShowPageIndexBox="Never" UrlPaging="false" CssClass="default" Style="float: none" PageIndexBoxType="TextBox" CurrentPageButtonClass="current" PagingButtonSpacing="0px" CurrentPageButtonPosition="Center" ShowCustomInfoSection="Left" ShowFirstLast="False" AlwaysShowFirstLastPageNumber="True" CustomInfoSectionWidth="" NumericButtonCount="7">
                    </webdiyer:AspNetPager>
                </div>
                <!--/内容底部-->
                <!--/内容底部-->
            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="lbtnSearch" EventName="Click" />
                <asp:AsyncPostBackTrigger ControlID="btnAdd" EventName="Click" />
                <asp:AsyncPostBackTrigger ControlID="btnDelete" EventName="Click" />
                <asp:AsyncPostBackTrigger ControlID="ddlZdType" EventName="SelectedIndexChanged" />
            </Triggers>
        </asp:UpdatePanel>
    </form>
</body>
</html>
