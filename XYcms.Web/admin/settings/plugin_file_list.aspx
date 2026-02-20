<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="plugin_file_list.aspx.cs" Inherits="XYcms.Web.admin.settings.plugin_file_list" %>

<%@ Import Namespace="XYcms.Common" %>

<!DOCTYPE html>
<html>
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="width=device-width,minimum-scale=1.0,maximum-scale=1.0,initial-scale=1.0,user-scalable=no" />
    <meta name="apple-mobile-web-app-capable" content="yes" />
    <title>插件文件管理</title>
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
</head>

<body class="mainbody">
    <form id="form1" runat="server">
        <!--导航栏-->
        <div class="location">
            <a href="javascript:history.back(-1);" class="back"><i></i><span>返回上一页</span></a>
            <a href="../center.aspx" class="home"><i></i><span>首页</span></a>
            <i class="arrow"></i>
            <span>系统管理</span>
            <i class="arrow"></i>
            <a href="plugin_list.aspx"><span>插件设置</span></a>
            <i class="arrow"></i>
            <a href="plugin_file_list.aspx?plugins=<%=type_name.Split('/')[0]%>/templet"><span>插件<%=type_name.Split('/')[0]%></span></a>
            <i class="arrow"></i>
            <span>当前路径：<%=type_name%></span>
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
                            <li>
                                <asp:LinkButton ID="btnDelete" runat="server" CssClass="del" OnClientClick="return ExePostBack('btnDelete','此操作将会彻底删除文件（文件夹里面的所有文件会被删除），确定要继续吗（不可恢复）？');" OnClick="btnDelete_Click"><i></i><span>删除</span></asp:LinkButton></li>
                            <li><a class="folder" href="javascript:;" onclick="NewFolderDialog('/<%=root_dir %>/<%=type_name%>');"><i></i><span>新建文件夹</span></a></li>
                            <li><a class="list" href="javascript:;" onclick="UploadTemplateFileDialog('/<%=root_dir %>/<%=type_name%>');"><i></i><span>上传插件文件…</span></a></li>
                        </ul>
                        <%--<div class="menu-list">
                            <div class="rule-single-select">
                                <asp:DropDownList ID="ddlSitePath" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlSitePath_SelectedIndexChanged"></asp:DropDownList>
                            </div>
                        </div>--%>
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
                            <th align="left" width="150px">操作</th>
                            <th align="left">文件名称</th>
                            <th align="center" width="80px">文件大小</th>
                            <th align="center" width="150px">创建时间</th>
                            <th align="center" width="150px">最后修改时间</th>
                        </tr>
                </HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td align="center">
                            <asp:CheckBox ID="chkId" CssClass="checkall" runat="server" Style="vertical-align: middle;" />
                            <asp:HiddenField ID="hideName" runat="server" Value='<%#Eval("name") %>' />
                            <asp:HiddenField ID="hidExtension" runat="server" Value='<%#Eval("extension") %>' />
                        </td>
                        <td align="">
                            <a target="<%#Eval("urlTarget") %>" href="<%#Eval("url")%>">编辑</a>&nbsp;
                            <a onclick="if(CheckAuth('sys_plugin_config','Edit')){RenameDialog('/<%=root_dir %>/<%=type_name%>','<%#Eval("name")%>','<%#Eval("extension")%>');}" href="javascript:void(0);">重命名</a>                           
                            <asp:LinkButton ID="btnDownload" CommandArgument='<%#Eval("typename")+"|"+Eval("name")%>' CommandName="download" runat="server"  Visible='<%# Eval("extension")==""?false:true %>'>下载</asp:LinkButton>
                            <a runat="server" onclick=<%# "if(CheckAuth('sys_plugin_config','Copy')){CopyDialog('/"+root_dir+"/"+type_name+"','"+Eval("name")+"','"+Eval("extension")+"');}" %> href="javascript:void(0);" Visible='<%# Eval("extension")==""?false:true %>' >复制</a>
                        </td>
                        <td onmouseover="<%# Eval("toolTip")%>" onmouseout="toolTip()">
                            <a target="<%#Eval("urlTarget") %>" href="<%#Eval("url")%>">
                                <img src="/images/fileico/<%# Eval("extension").ToString()==""?"folder":Eval("extension")%>.png" width="32" height="32" align="absmiddle" />&nbsp;<%#Eval("name")%></a></td>
                        <td align="center"><%#Eval("filesize")%></td>
                        <td align="center"><%#Eval("creationtime")%></td>
                        <td align="center"><%#Eval("updatetime")%></td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate>
                    <%#rptList.Items.Count == 0 ? "<tr><td align=\"center\" colspan=\"5\">暂无文件</td></tr>" : ""%>
  </table>
                </FooterTemplate>
            </asp:Repeater>
        </div>
        <!--/列表-->

        <%--ToolTip必须放在下面，否则会有报js错误--%>
        <script src="../js/ToolTip.js"></script>

        <script type="text/javascript">

            //重命名
            function RenameDialog(path, name, type) {
                var objNum = arguments.length;
                var d = top.dialog({
                    id: 'dialogFileRename',
                    title: '插件文件（夹）重命名',
                    width: '400px',
                    url: 'dialog/dialog_file_rename.aspx?nav=sys_plugin_config&path=' + path + '&name=' + name + '&type=' + type
                }).showModal();
                d.addEventListener('close', function () {
                    if (this.returnValue == 1)
                        window.location.href = "/admin/settings/plugin_file_list.aspx?<%=root_dir %>=<%=type_name%>";
                });
                //检查是否修改状态
                //if (objNum == 1) {
                //    //d.data = obj;  //给窗体传入对象
                //}
            }

            //复制文件
            function CopyDialog(path, name, type) {
                var objNum = arguments.length;
                var d = top.dialog({
                    id: 'dialogFileCopy',
                    title: '插件文件复制',
                    width: '400px',
                    url: 'dialog/dialog_file_copy.aspx?nav=sys_plugin_config&path=' + path + '&name=' + name + '&type=' + type
                }).showModal();
                d.addEventListener('close', function () {
                    if (this.returnValue == 1)
                        window.location.href = "/admin/settings/plugin_file_list.aspx?<%=root_dir %>=<%=type_name%>";
                });
                //检查是否修改状态
                //if (objNum == 1) {
                //    //d.data = obj;  //给窗体传入对象
                //}
            }


            //新建文件夹
            function NewFolderDialog(path) {
                var objNum = arguments.length;
                var d = top.dialog({
                    id: 'dialogNewFolder',
                    title: '新建文件夹',
                    url: 'dialog/dialog_NewFolder.aspx?nav=sys_plugin_config&path=' + path
                }).showModal();
                d.addEventListener('close', function () {
                    if (this.returnValue == 1)
                        window.location.href = "/admin/settings/plugin_file_list.aspx?<%=root_dir %>=<%=type_name%>";
                });
            }
            //上传插件文件
            function UploadTemplateFileDialog(path) {
                var objNum = arguments.length;
                var d = top.dialog({
                    id: 'dialogUploadTemplateFile',
                    title: '上传插件文件',
                    height: '450px',
                    url: 'dialog/dialog_uploadTemplateFile.aspx?nav=sys_plugin_config&path=' + path
                }).showModal();
                d.addEventListener('close', function () {
                    if (this.returnValue == 1)
                        window.location.href = "/admin/settings/plugin_file_list.aspx?<%=root_dir %>=<%=type_name%>";
                });
            }
        </script>
    </form>
</body>
</html>
