<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="article_audit_manage.aspx.cs" Inherits="XYcms.Web.admin.article.article_audit_manage" %>

<%@ Import Namespace="XYcms.Common" %>

<!DOCTYPE html>
<html>
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="width=device-width,minimum-scale=1.0,maximum-scale=1.0,initial-scale=1.0,user-scalable=no" />
    <meta name="apple-mobile-web-app-capable" content="yes" />
    <title>审核意见管理</title>
    <link href="../../scripts/artdialog/ui-dialog.css" rel="stylesheet" type="text/css" />
    <link href="../skin/default/style.css" rel="stylesheet" type="text/css" />
    <link href="../../css/pagination.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="../../scripts/jquery/jquery-1.11.2.min.js"></script>
    <script type="text/javascript" src="../../scripts/artdialog/dialog-plus-min.js"></script>
    <script type="text/javascript" charset="utf-8" src="../js/laymain.js"></script>
    <script type="text/javascript" charset="utf-8" src="../js/common.js"></script>
    <style type="text/css">
        .table-container{overflow-x:hidden;}
        .ltable { min-width: initial; }
        .toolbar-wrap { padding: 0; }
        .add { font-size: 13px; background-color: #fafafa; border: 1px solid #eeeeee; padding: 6px; margin-bottom: 10px; }
    </style>
    <script type="text/javascript">
        //检测新增
        function checkAdd() {
            if ($("#txtComment").val() == "") {
                var d = dialog({ content: "审核意见不能为空！" }).show();
                setTimeout(function () {
                    d.close().remove();
                }, 2000);
                return false;
            } else if ($("#txtSortId").val() == "") {
                var d = dialog({ content: "排序不能为空！" }).show();
                setTimeout(function () {
                    d.close().remove();
                }, 2000);
                return false;
            }
            return true;
        } 
    </script>
</head>

<body>
    <form id="form1" runat="server">
        <!--工具栏-->
        <div id="floatHead" class="toolbar-wrap">
            <div class="toolbar">
                <div class="box-wrap">
                    <a class="menu-btn"></a>
                    <div class="l-list">
                        <ul class="icon-list">
                            <li><a class="all" href="javascript:;" onclick="checkAll(this);"><i></i><span>全选</span></a></li>
                            <li>
                                <asp:LinkButton ID="btnDelete" runat="server" CssClass="del" OnClientClick="return ExePostBack('btnDelete','确定要删除吗（不可恢复）？');" OnClick="btnDelete_Click"><i></i><span>删除</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton ID="btnSave" runat="server" CssClass="save" OnClick="btnSave_Click"><i></i><span>保存排序</span></asp:LinkButton></li>
                        </ul>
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
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>
                <div class="add">
                    审核意见：<asp:TextBox ID="txtComment" runat="server" CssClass="input txt300"  Style="height:45px;" TextMode="MultiLine"></asp:TextBox>
                    排序：<asp:TextBox ID="txtSortId" runat="server" CssClass="input small" onkeydown="return checkNumber(event);">99</asp:TextBox>
                    <asp:Button ID="btnAdd" runat="server" Text="新增" CssClass="btn" OnClientClick="return checkAdd();" OnClick="btnAdd_Click" />
                </div>
                <!--列表-->
                <div class="table-container">
                    <asp:Repeater ID="rptList" runat="server" OnItemCommand="rptList_ItemCommand">
                        <HeaderTemplate>
                            <table width="100%" border="0" cellspacing="0" cellpadding="0" class="ltable">
                                <tr>
                                    <th width="8%">选择</th>
                                    <th align="left">审核意见</th>
                                    <th align="left" width="60px">排序</th>
                                    <th align="center" width="80px">操作</th>
                                </tr>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:Panel ID="plItem" runat="server">
                                <tr>
                                    <td align="center">
                                        <asp:CheckBox ID="chkId" CssClass="checkall" runat="server" Style="vertical-align: middle;" />
                                        <asp:HiddenField ID="hidId" Value='<%#Eval("id")%>' runat="server" />
                                        <asp:HiddenField ID="hidUser_id" Value='<%#Eval("user_id")%>' runat="server" />
                                    </td>
                                    <td><%#Eval("comment")%></td>
                                    <td>
                                        <asp:TextBox ID="txtSortId" runat="server" Text='<%#Eval("sort_id")%>' CssClass="sort" onkeydown="return checkNumber(event);" /></td>
                                    <td align="center">
                                        <asp:LinkButton runat="server" ID="lbtEdit" CommandArgument='<%# Eval("id")%>' CommandName="Edit" Text="修改"></asp:LinkButton>
                                    </td>
                                </tr>
                            </asp:Panel>

                            <asp:Panel ID="plEdit" runat="server" Visible="false">
                                <tr>
                                    <td align="center">
                                        <asp:CheckBox ID="CheckBox1" CssClass="checkall" runat="server" Style="vertical-align: middle;" />
                                        <asp:HiddenField ID="HiddenField1" Value='<%#Eval("id")%>' runat="server" />
                                    </td>
                                    <td>
                                        <asp:TextBox ID="Edit_Comment" Text='<%# Eval("comment") %>' runat="server" CssClass="input"  Style="height:45px;" TextMode="MultiLine"></asp:TextBox></td>
                                    <td>
                                        <asp:TextBox ID="Edit_SortId" runat="server" Text='<%#Eval("sort_id")%>' CssClass="sort" onkeydown="return checkNumber(event);" /></td>
                                    <td align="center">
                                        <asp:LinkButton runat="server" ID="lbtUpdate" CommandArgument='<%# Eval("id")%>'
                                            CommandName="Update" Text="确认"></asp:LinkButton>&nbsp;
                                        <asp:LinkButton runat="server" ID="lbtCancel" CommandArgument='<%# Eval("id")%>'
                                            CommandName="Cancel" Text="取消"></asp:LinkButton>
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
                        <span>显示6条/页</span>
                    </div>
                    <div id="PageContent" runat="server" class="default"></div>
                </div>
                <!--/内容底部-->
            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="lbtnSearch" EventName="Click" />
                <asp:AsyncPostBackTrigger ControlID="btnDelete" EventName="Click" />
                <asp:AsyncPostBackTrigger ControlID="btnSave" EventName="Click" />
            </Triggers>
        </asp:UpdatePanel>


    </form>
</body>
</html>
