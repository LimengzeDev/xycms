<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="zd_type_list.aspx.cs" Inherits="XYcms.Web.admin.settings.zd_type_list" %>

<%@ Register Assembly="AspNetPager" Namespace="Wuqi.Webdiyer" TagPrefix="webdiyer" %>
<!DOCTYPE html>
<html>
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="width=device-width,minimum-scale=1.0,maximum-scale=1.0,initial-scale=1.0,user-scalable=no" />
    <meta name="apple-mobile-web-app-capable" content="yes" />
    <title>字典类型管理</title>
    <link href="../../scripts/artdialog/ui-dialog.css" rel="stylesheet" type="text/css" />
    <link href="../skin/default/style.css" rel="stylesheet" type="text/css" />
    <link href="../../css/pagination.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="../../scripts/jquery/jquery-1.11.2.min.js"></script>
    <script type="text/javascript" src="../../scripts/artdialog/dialog-plus-min.js"></script>
    <script type="text/javascript" charset="utf-8" src="../js/laymain.js"></script>
    <script type="text/javascript" charset="utf-8" src="../js/common.js"></script>
    <script type="text/javascript" src="../../scripts/layer/layer.js"></script>
    <style type="text/css">
        .red {
            color: red;
        }

        .table-container {
            overflow-x: hidden;
        }

        .ltable {
            min-width: initial;
        }

        .toolbar-wrap {
            padding: 0;
        }

        .add {
            font-size: 13px;
            background-color: #fafafa;
            border: 1px solid #eeeeee;
            padding: 6px;
            margin-bottom: 10px;
        }
    </style>
    <script type="text/javascript"> 

        function CheckSave() {
            var pattern = new RegExp("^[1-9][0-9]*$");
            $("#msg").html("");
            if ($('#txtName').val() == "") {
                $("#msg").html("名称必填！");
                return false;
            }
            if (trim($("#txtCallIndex").val()) == "") {
                $("#msg").html("别名必填！");
                return false;
            }
            if (trim($("#txtSortId").val()) == "") {
                $("#msg").html("排序必填！");
                return false;
            }
            if (!pattern.test(trim($("#txtSortId").val()))) {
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

        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <!--工具栏-->
                <div id="floatHead" class="toolbar-wrap">
                    <div class="toolbar">
                        <div class="box-wrap">
                            <a class="menu-btn"></a>
                            <div class="l-list">
                                <span class="red">*</span>名称：<asp:TextBox ID="txtName" CssClass="input" Width="120px" runat="server"></asp:TextBox>
                                <span class="red">*</span>别名：<asp:TextBox ID="txtCallIndex" CssClass="input" Width="120px" runat="server" onfocus="GetPinyin('#txtName','#txtCallIndex')"></asp:TextBox>
                                <span class="red">*</span>排序：<asp:TextBox ID="txtSortId" CssClass="input" Width="60px" runat="server" Text="99" onkeydown="return checkNumber(event);"></asp:TextBox>
                                <asp:Button ID="btnAdd" runat="server" Text="新增" OnClientClick="return CheckSave()" CssClass="btn" OnClick="btnAdd_Click" />
                                <span id="msg" class="red"></span>
                            </div>
                            <div class="r-list">
                                <asp:TextBox ID="txtKeywords" runat="server" CssClass="keyword" />
                                <asp:LinkButton ID="lbtnSearch" runat="server" CssClass="btn-search" OnClick="btnSearch_Click">查询</asp:LinkButton>
                            </div>
                        </div>
                    </div>
                </div>
                <!--/工具栏-->


                <!--列表-->
                <div class="table-container">
                    <asp:Repeater ID="rptList" runat="server" OnItemCommand="rptList_ItemCommand">
                        <HeaderTemplate>
                            <table width="100%" border="0" cellspacing="0" cellpadding="0" class="ltable">
                                <tr>
                                    <%--<th width="8%">选择</th>--%>
                                    <th width="8%">ID</th>
                                    <th align="left">名称</th>
                                    <th align="left">别名</th>
                                    <th align="left">排序</th>
                                    <th width="150">修改时间</th>
                                    <th width="20%">操作</th>
                                </tr>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:Panel ID="plItem" runat="server">
                                <tr class="<%# Container.ItemIndex%2==0?"":"odd_bg" %>">
                                    <%--<td align="center">
                                <asp:CheckBox ID="chkId" CssClass="checkall" runat="server" Style="vertical-align: middle;" />
                                <asp:HiddenField ID="hidId" Value='<%#Eval("id")%>' runat="server" />
                            </td>--%>
                                    <td align="center"><%#Eval("id")%></td>
                                    <td><%#Eval("type_name")%></td>
                                    <td><%#Eval("call_index")%></td>
                                    <td><%#Eval("sort_id")%></td>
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
                                    <%--<td align="center">
                                <asp:CheckBox ID="CheckBox1" CssClass="checkall" runat="server" Style="vertical-align: middle;" />
                            </td>--%>
                                    <td align="center"><%# DataBinder.Eval(Container.DataItem,"id") %></td>
                                    <td>
                                        <asp:TextBox ID="type_name" Text='<%# DataBinder.Eval(Container.DataItem,"type_name") %>' runat="server" CssClass="input" Width="120px" ValidationGroup="2"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="名称必填！" CssClass="red" ValidationGroup="2" Display="Dynamic" ControlToValidate="type_name"></asp:RequiredFieldValidator>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="call_index" Text='<%# DataBinder.Eval(Container.DataItem,"call_index") %>' runat="server" CssClass="input" Width="120px" ValidationGroup="2"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="别名必填！" CssClass="red" ValidationGroup="2" Display="Dynamic" ControlToValidate="call_index"></asp:RequiredFieldValidator>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="sort_id" Text='<%# DataBinder.Eval(Container.DataItem,"sort_id") %>' runat="server" CssClass="input" Width="60" ValidationGroup="2" onkeydown="return checkNumber(event);"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="排序必填！" CssClass="red" ValidationGroup="2" Display="Dynamic" ControlToValidate="sort_id"></asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ErrorMessage="排序必须是正整数(非0开头)" CssClass="red" ValidationGroup="2" Display="Dynamic" ControlToValidate="sort_id" ValidationExpression="^[1-9][0-9]*$"></asp:RegularExpressionValidator>

                                    </td>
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
                            <%#rptList.Items.Count == 0 ? "<tr><td align=\"center\" colspan=\"6\">暂无记录</td></tr>" : ""%>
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
            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="lbtnSearch" EventName="Click" />
                <asp:AsyncPostBackTrigger ControlID="btnAdd" EventName="Click" />
            </Triggers>
        </asp:UpdatePanel>


    </form>

</body>
</html>
