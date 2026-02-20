<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="site_list.aspx.cs" Inherits="XYcms.Web.admin.channel.site_list" %>

<%@ Import Namespace="XYcms.Common" %>

<!DOCTYPE html>
<html>
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="width=device-width,minimum-scale=1.0,maximum-scale=1.0,initial-scale=1.0,user-scalable=no" />
    <meta name="apple-mobile-web-app-capable" content="yes" />
    <title>站点管理</title>
    <link href="../../scripts/artdialog/ui-dialog.css" rel="stylesheet" type="text/css" />
    <link href="../skin/default/style.css" rel="stylesheet" type="text/css" />
    <link href="../../css/pagination.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="../../scripts/jquery/jquery-1.11.2.min.js"></script>
    <script type="text/javascript" src="../../scripts/artdialog/dialog-plus-min.js"></script>
    <script type="text/javascript" charset="utf-8" src="../js/laymain.js"></script>
    <script type="text/javascript" charset="utf-8" src="../js/common.js"></script>
    <script type="text/javascript">
        

        //确认删除站点
        function chkDel(objId) {
            if ($(".checkall input:checked").size() < 1) {
                parent.dialog({
                    title: '提示',
                    content: '对不起，请选中您要操作的数据！',
                    okValue: '确定',
                    ok: function () { }
                }).showModal();
                return false;
            }
            var msg = "删除该站点将删除对应的用户、权限、目录、文件等所有相关数据；<br />如果该站点下还存在频道则无法删除，是否继续？";
 
            parent.dialog({
                title: '提示',
                content: msg,
                okValue: '确定',
                ok: function () {
                    ExePostBack(objId, '再一次确认是否真的要删除站点（删除后数据不可恢复）？');
                },
                cancelValue: '取消',
                cancel: function () { }
            }).showModal();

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
            <span>站点管理</span>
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
                            <li><a class="add" href="site_edit.aspx?action=<%=XYEnums.ActionEnum.Add %>"><i></i><span>新增</span></a></li>
                            <%--<li><asp:LinkButton ID="btnSave" runat="server" CssClass="save" onclick="btnSave_Click"><i></i><span>保存</span></asp:LinkButton></li>--%>
                            <li>
                                <asp:LinkButton ID="btnDelete" runat="server" CssClass="del" OnClientClick="return chkDel('btnDelete')" OnClick="btnDelete_Click"><i></i><span>删除</span></asp:LinkButton></li>
                        </ul>
                    </div>
                    <div class="r-list">
                        <asp:TextBox ID="txtKeywords" runat="server" CssClass="keyword" />
                        <asp:Button ID="btnSearch" runat="server" CssClass="btn-search" OnClick="btnSearch_Click" Text="查询"></asp:Button>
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
                            <th width="50px">选择</th>
                            <th width="50px">ID</th>
                            <th align="left" width="18%">标题</th>
                            <th align="left">绑定域名</th>
                            <th align="left">目录名</th>
                            <th align="left">当前使用模板</th>
                            <%--<th align="left" width="10%">排序</th>--%>
                            <%--<th width="8%">默认</th>--%>
                            <th width="200px">操作</th>
                        </tr>
                </HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td align="center">
                            <asp:CheckBox ID="chkId" CssClass="checkall" runat="server" Style="vertical-align: middle;" />
                            <asp:HiddenField ID="hidId" Value='<%#Eval("id")%>' runat="server" />
                            <asp:HiddenField ID="hideSkinName" Value='<%#Eval("templet_path")%>' runat="server" />
                        </td>
                        <td align="center"><%#Eval("id")%></td>
                        <td><%#GetPlaceChar((int)Eval("site_layer")) %> <a href="site_edit.aspx?action=<%#XYEnums.ActionEnum.Edit %>&id=<%#Eval("id")%>"><%#Eval("title")%></a></td>
                        <td><%#Eval("domain") == "" ? "-" : ("<a href=\"http://"+Eval("domain")+"\" target=\"_blank\" >"+Eval("domain")+"</a>")%></td>
                        <td><%#Eval("build_path")%></td>
                        <td><a href="/admin/settings/templet_file_list.aspx?skin=<%#Eval("templet_path")%>"><%#Eval("templet_path")%></a></td>
                        <%--<td><asp:TextBox ID="txtSortId" runat="server" Text='<%#Eval("sort_id")%>' CssClass="sort" onkeydown="return checkNumber(event);" /></td>--%>
                        <%--<td align="center"><%#Convert.ToInt32(Eval("is_default")) == 1 ? "√" : "×"%></td>--%>
                        <td align="center">
                            <asp:LinkButton runat="server" ID="lbtMoveUp" CommandArgument='<%# DataBinder.Eval(Container.DataItem, "id")%>' CommandName="MoveUp" Text="上移↑"></asp:LinkButton>
                            <asp:LinkButton runat="server" ID="lbtMoveDown" CommandArgument='<%# DataBinder.Eval(Container.DataItem, "id")%>' CommandName="MoveDown" Text="下移↓"></asp:LinkButton>
                            <asp:LinkButton runat="server" ID="lbtMarkTemplate" CommandArgument='<%# DataBinder.Eval(Container.DataItem, "build_path")%>' CommandName="MarkTemplate" Text="生成模板"></asp:LinkButton>


                        </td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate>
                    <%#rptList.Items.Count == 0 ? "<tr><td align=\"center\" colspan=\"7\">暂无记录</td></tr>" : ""%>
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
            <div id="PageContent" runat="server" class="default"></div>
        </div>
        <!--/内容底部-->
    </form>
</body>
</html>
