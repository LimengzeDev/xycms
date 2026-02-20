<%@ Page Language="C#" AutoEventWireup="true" enableEventValidation="false" CodeBehind="templet_list.aspx.cs" Inherits="XYcms.Web.admin.settings.templet_list" %>

<%@ Import Namespace="XYcms.Common" %>

<!DOCTYPE html>
<html>
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="width=device-width,minimum-scale=1.0,maximum-scale=1.0,initial-scale=1.0,user-scalable=no" />
    <meta name="apple-mobile-web-app-capable" content="yes" />
    <title>模板管理</title>
    <link href="../../scripts/artdialog/ui-dialog.css" rel="stylesheet" type="text/css" />
    <link href="../skin/default/style.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="../../scripts/jquery/jquery-1.11.2.min.js"></script>
    <script type="text/javascript" src="../../scripts/artdialog/dialog-plus-min.js"></script>
    <script type="text/javascript" charset="utf-8" src="../js/laymain.js"></script>
    <script type="text/javascript" charset="utf-8" src="../js/common.js"></script>
    <style>
        /*ToolTip需要的样式*/
        .trans_msg { filter: alpha(opacity=100,enabled=1) revealTrans(duration=.2,transition=1) blendtrans(duration=.2); }
    </style>

    <script type="text/javascript">
        $(function () {
            //只能选中一项
            $(".checkall input").click(function () {
                $(".checkall input").prop("checked", false);
                $(this).prop("checked", true);
            });
            //管理模板检测
            $("#btnManage").click(function () {
                if ($(".checkall input:checked").size() < 1) {
                    top.dialog({
                        title: '提示',
                        content: '对不起，请选中您要管理的模板！',
                        okValue: '确定',
                        ok: function () { }
                    }).showModal();
                    return false;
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
            <span>界面管理</span>
            <i class="arrow"></i>
            <span>模板管理</span>
        </div>
        <!--/导航栏-->

        <!--工具栏-->
        <div id="floatHead" class="toolbar-wrap">
            <div class="toolbar">
                <div class="box-wrap">
                    <a class="menu-btn"></a>
                    <div class="l-list">
                        <ul class="icon-list">
                            <li>
                                <asp:LinkButton ID="btnManage" runat="server" CssClass="folder" OnClick="btnManage_Click"><i></i><span>管理</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton ID="btnDelete" runat="server" CssClass="del" OnClientClick="return ExePostBack('btnDelete','此操作将会彻底删除模板中所有的文件夹和文件，确定要继续吗（不可恢复）？');" OnClick="btnDelete_Click"><i></i><span>删除</span></asp:LinkButton></li>
                            <li><a class="list" href="javascript:;" onclick="NewTemplateDialog('');"><i></i><span>新建空模板</span></a></li>
                            <li><a class="list" href="javascript:;" onclick="UploadTemplateDialog('/temp/');"><i></i><span>上传模板</span></a></li>
                        </ul>
                        <div class="menu-list">
                            <div class="rule-single-select">
                                <asp:DropDownList ID="ddlSitePath" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlSitePath_SelectedIndexChanged"></asp:DropDownList>
                            </div>
                        </div>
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
                            <th width="60px">选择</th>
                            <th align="left">模板名称(目录名)</th>
                            <th align="left" width="100px">作者</th>
                            <th width="80px">创建日期</th>
                            <th width="60px">版本号</th>
                            <th align="left" width="120px">适用版本</th>
                            <th width="300px">操作</th>
                        </tr>
                </HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td align="center">
                            <asp:CheckBox ID="chkId" CssClass="checkall" runat="server" Style="vertical-align: middle;" />
                            <asp:HiddenField ID="hideSkinName" runat="server" Value='<%#Eval("skinname")%>' />
                        </td>
                        <td onmouseover="<%# Eval("toolTip")%>" onmouseout="toolTip()"><a href="templet_file_list.aspx?skin=<%#Eval("skinname")%>"><%#Eval("name")%>(<%#Eval("skinname")%>)</a></td>
                        <td><%#Eval("author")%></td>
                        <td align="center"><%#Eval("createdate")%></td>
                        <td align="center"><%#Eval("version")%></td>
                        <td><%#Eval("fordntver")%></td>
                        <td align="center">
                            <%--<a href="templet_file_list.aspx?skin=<%#Eval("skinname")%>">管理列表</a>--%>&nbsp;
                            <a href="javascript:void(0);" onclick="RenameDialog('/templates','<%#Eval("skinname")%>','');">修改目录名</a>&nbsp;
                            <a href="javascript:void(0);" onclick="NewTemplateDialog('/templates/<%# Eval("skinname")%>');">复制并新建模板</a>
                            <asp:LinkButton ID="btnDownload" CommandArgument='<%#Eval("skinname")+"|"+Eval("name")%>' CommandName="download" runat="server">下载模板</asp:LinkButton>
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
        <div style="width:0;margin-left:-200px;">
            <asp:Button ID="btnUploadTemplate" runat="server" Text="" OnClick="btnUploadTemplate_Click" Width="0" />
        </div>
        <%--ToolTip必须放在下面，否则会有报js错误--%>
        <script src="../js/ToolTip.js"></script>

        <script type="text/javascript">
            //重命名
            function RenameDialog(path, name, type) {
                var objNum = arguments.length;
                var d = top.dialog({
                    id: 'dialogFileRename',
                    title: '修改模板目录',
                    width: '400px',
                    url: 'dialog/dialog_file_rename.aspx?nav=sys_site_templet&path=' + path + '&name=' + name + '&type=' + type
                }).showModal();
                d.addEventListener('close', function () {
                    if (this.returnValue == 1)
                        window.location.href = "/admin/settings/templet_list.aspx";
                });
            }
            //新建模板
            function NewTemplateDialog(path) {
                var objNum = arguments.length;
                var d = top.dialog({
                    id: 'dialogNewTemplate',
                    title: '新建模板',
                    width: '400px',
                    url: 'dialog/dialog_NewTemplate.aspx?nav=sys_site_templet&path=' + path
                }).showModal();
                d.addEventListener('close', function () {
                    if (this.returnValue == 1)
                        window.location.href = "/admin/settings/templet_list.aspx";
                });
            }
            //上传模板zip压缩文件
            function UploadTemplateDialog(path) {
                var objNum = arguments.length;
                var d = top.dialog({
                    id: 'dialogUploadTemplateFile',
                    title: '上传模板zip压缩文件',
                    height: '150px',
                    url: 'dialog/dialog_uploadTemplate.aspx?nav=sys_site_templet&path=' + path
                }).showModal();
                d.addEventListener('close', function () {
                    if (this.returnValue != "")  //确定
                        __doPostBack("btnUploadTemplate", this.returnValue);
                });
            }
        </script>
    </form>
</body>
</html>
