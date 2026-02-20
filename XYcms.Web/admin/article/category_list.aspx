<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="category_list.aspx.cs" Inherits="XYcms.Web.admin.article.category_list" %>

<%@ Import Namespace="XYcms.Common" %>

<!DOCTYPE html>
<html>
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="width=device-width,minimum-scale=1.0,maximum-scale=1.0,initial-scale=1.0,user-scalable=no" />
    <meta name="apple-mobile-web-app-capable" content="yes" />
    <title>后台导航管理</title>
    <link href="../../scripts/artdialog/ui-dialog.css" rel="stylesheet" type="text/css" />
    <link href="../skin/default/style.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="../../scripts/jquery/jquery-1.11.2.min.js"></script>
    <script type="text/javascript" src="../../scripts/artdialog/dialog-plus-min.js"></script>
    <script type="text/javascript" charset="utf-8" src="../../scripts/webuploader/webuploader.min.js"></script>
    <script type="text/javascript" charset="utf-8" src="../js/uploader.js"></script>
    <script type="text/javascript" charset="utf-8" src="../js/laymain.js"></script>
    <script type="text/javascript" charset="utf-8" src="../js/common.js"></script>
    <style type="text/css">
        .webuploader-pick { border: none; background: #FAFAFA; line-height: 23px; height: 19px; width: 55px; }
        #btnImportCate.copy i { margin-right: 0; vertical-align: baseline; }
        .webuploader-pick-hover { color: #2A72C5; }
    </style>
    <script type="text/javascript">
        $(function () {
            //初始化上传控件
            $("#btnImportCate").InitUploader({
                btntext: "导入栏目",
                filesize: "10240",
                sendurl: "category_list.aspx?type=ImportCate&site_id=<%=this.site_id %>&channel_id=<%=this.channel_id %>",
                swf: "../../scripts/webuploader/uploader.swf",
                filetypes: "txt",
                BeforeSelect: function () {
                    return confirm("确定要导入栏目吗？");
                },
                callback: function () {
                    parent.jsprint("导入栏目成功！", "refresh")
                }
            });
        });
    </script>
</head>

<body class="mainbody">
    <form id="form1" runat="server">
        <!--导航栏-->
        <div class="location">
            <a href="javascript:history.back(-1);" class="back"><i></i><span>返回上一页</span></a>
            <a href="../center.aspx" class="home"><i></i><span>首页</span></a>
            <i class="arrow"></i>
            <span>栏目类别</span>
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
                            <li><a class="add" href="category_edit.aspx?action=<%=XYEnums.ActionEnum.Add %>&site_id=<%=this.site_id %>&channel_id=<%=this.channel_id %>"><i></i><span>新增</span></a></li>
                            <li>
                                <asp:LinkButton ID="btnSave" runat="server" CssClass="save" OnClick="btnSave_Click"><i></i><span>保存</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton ID="btnDelete" runat="server" CssClass="del" OnClientClick="return ExePostBack('btnDelete','删除栏目可能对网站模板有影响，从而导致网站无法正常运行<br />本操作不会删除有文章、有子节点的栏目，需要提前先删除文章和子节点，是否继续？');" OnClick="btnDelete_Click"><i></i><span>删除</span></asp:LinkButton></li>
                            
                            <asp:Panel ID="plAdmin" runat="server" Visible="false" style="display:inline">
                                <li>
                                    <asp:LinkButton ID="btnImportData" runat="server" CssClass="copy" OnClientClick="return ExePostBack('btnImportData','确定要随机导入测试数据吗？');" OnClick="btnImportData_Click"><i></i><span>导入测试数据</span></asp:LinkButton></li>
                                <li>
                                    <asp:LinkButton ID="btnExportCate" runat="server" CssClass="copy" OnClientClick="return ExeNoCheckPostBack('btnExportCate','确定要导出栏目吗？');" OnClick="btnExportCate_Click"><i></i><span>导出栏目</span></asp:LinkButton></li>
                                <li>
                                    <a id="btnImportCate" class="copy upload-box upload-img" href="javascript:void(0);"><i></i></a>
                                </li>
                            </asp:Panel>
                        </ul>
                        <div class="menu-list">
                            <div class="rule-single-select">
                                <asp:DropDownList ID="ddlIsNav" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlIsNav_SelectedIndexChanged">
                                    <asp:ListItem Value="" Selected="True">所有栏目</asp:ListItem>
                                    <asp:ListItem Value="1">导航</asp:ListItem>
                                    <asp:ListItem Value="0">非导航</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <!--/工具栏-->

        <!--列表-->
        <div class="table-container">
            <asp:Repeater ID="rptList" runat="server" OnItemDataBound="rptList_ItemDataBound" OnItemCommand="rptList_ItemCommand">
                <HeaderTemplate>
                    <table width="100%" border="0" cellspacing="0" cellpadding="0" class="ltable">
                        <tr>
                            <th width="6%">选择</th>
                            <th align="left" width="6%">编号</th>
                            <th align="left">类别名称（文章数）</th>
                            <th align="left" width="12%">调用别名</th>
                            <th align="left" width="10%">排序</th>
                            <th align="center" width="10%">导航</th>
                            <th align="center" width="10%">审核</th>
                            <th align="center" width="10%">限制</th>
                            <th align="center" width="10%">单页</th>
                            <th width="12%">操作</th>
                        </tr>
                </HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td align="center">
                            <asp:CheckBox ID="chkId" CssClass="checkall" runat="server" Style="vertical-align: middle;" />
                            <asp:HiddenField ID="hidId" Value='<%#Eval("id")%>' runat="server" />
                            <asp:HiddenField ID="hidis_spc" Value='<%#Eval("is_spc")%>' runat="server" />
                            <asp:HiddenField ID="hidLayer" Value='<%#Eval("class_layer") %>' runat="server" />
                            <asp:HiddenField ID="hidnum" Value='<%#Eval("num")%>' runat="server" />
                        </td>
                        <td><%#Eval("id")%></td>
                        <td>
                            <asp:Literal ID="LitFirst" runat="server"></asp:Literal>
                            <a href="category_edit.aspx?action=<%#XYEnums.ActionEnum.Edit %>&site_id=<%=this.site_id %>&channel_id=<%#this.channel_id %>&id=<%#Eval("id")%>"><%#Eval("title")%>（<%#Eval("num")%>）</a>
                        </td>
                        <td><%#Eval("call_index")%></td>
                        <td>
                            <asp:TextBox ID="txtSortId" runat="server" Text='<%#Eval("sort_id")%>' CssClass="sort" onkeydown="return checkNumber(event);" /></td>
                        <td align="center">
                            <asp:ImageButton ID="img_nav" ImageUrl='<%# "/admin/skin/default/"+(Eval("is_nav").ToString()=="1"?"true":"false")+".gif" %>' CommandArgument='<%#Eval("id")%>' CommandName="nav" runat="server" /></td>
                        <td align="center">
                            <asp:ImageButton ID="img_audit" ImageUrl='<%# "/admin/skin/default/"+(Eval("is_audit").ToString()=="1"?"true":"false")+".gif" %>' CommandArgument='<%#Eval("id")%>' CommandName="audit" runat="server" /></td>
                        <td align="center">
                            <asp:ImageButton ID="img_limit" ImageUrl='<%# "/admin/skin/default/"+(Eval("is_limit_user").ToString()=="1"?"true":"false")+".gif" %>' CommandArgument='<%#Eval("id")%>' CommandName="limit" runat="server" /></td>
                        <td align="center">
                            <asp:ImageButton ID="img_spc" ImageUrl='<%# "/admin/skin/default/"+(Eval("is_spc").ToString()=="1"?"true":"false")+".gif" %>' CommandArgument='<%#Eval("id")%>' CommandName="spc" runat="server" /></td>
                        <td align="center">
                            <a href="category_edit.aspx?action=<%#XYEnums.ActionEnum.Add %>&site_id=<%=this.site_id %>&channel_id=<%#this.channel_id %>&id=<%#Eval("id")%>">添加子类</a>
                            <a href="category_edit.aspx?action=<%#XYEnums.ActionEnum.Edit %>&site_id=<%=this.site_id %>&channel_id=<%#this.channel_id %>&id=<%#Eval("id")%>">修改</a>
                        </td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate>
                    <%#rptList.Items.Count == 0 ? "<tr><td align=\"center\" colspan=\"9\">暂无记录</td></tr>" : ""%>
  </table>
                </FooterTemplate>
            </asp:Repeater>
        </div>
        <!--/列表-->

    </form>
</body>
</html>
