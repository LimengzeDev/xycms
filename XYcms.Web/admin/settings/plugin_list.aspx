<%@ Page Language="C#" AutoEventWireup="true" EnableEventValidation="false" CodeBehind="plugin_list.aspx.cs" Inherits="XYcms.Web.admin.settings.plugin_list" %>

<%@ Import Namespace="XYcms.Common" %>

<!DOCTYPE html>
<html>
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="width=device-width,minimum-scale=1.0,maximum-scale=1.0,initial-scale=1.0,user-scalable=no" />
    <meta name="apple-mobile-web-app-capable" content="yes" />
    <title>插件设置</title>
    <link href="../../scripts/artdialog/ui-dialog.css" rel="stylesheet" type="text/css" />
    <link href="../skin/default/style.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="../../scripts/jquery/jquery-1.11.2.min.js"></script>
    <script type="text/javascript" src="../../scripts/artdialog/dialog-plus-min.js"></script>
    <script type="text/javascript" charset="utf-8" src="../js/laymain.js"></script>
    <script type="text/javascript" charset="utf-8" src="../js/common.js"></script>
    <script type="text/javascript">
        //上传模板zip压缩文件
        function PluginUploadDialog(path) {
            var objNum = arguments.length;
            var d = top.dialog({
                id: 'dialogUploadTemplateFile',
                title: '上传插件 - 上传zip压缩文件',
                height: '150px',
                url: 'dialog/dialog_uploadTemplate.aspx?nav=sys_plugin_config&path=' + path
            }).showModal();
            d.addEventListener('close', function () {
                if (this.returnValue != "")  //确定
                    __doPostBack("btnUploadPlugin", this.returnValue);
            });
        }

        //更新插件
        function PluginUpdateDialog(path, name) {
            var objNum = arguments.length;
            var d = top.dialog({
                id: 'dialogUploadTemplateFile',
                title: '更新插件 - 【插件名称：' + name + '】',
                height: '390px',
                width: '370px',
                url: 'dialog/dialog_plugin_update.aspx?nav=sys_plugin_config&path=' + path
            }).showModal();
            d.addEventListener('close', function () {
                if (this.returnValue != "")  //确定
                    if (this.returnValue == 1)
                        window.location.href = "/admin/settings/plugin_list.aspx";
            });
        }

        //重命名
        function RenameDialog(path, dir,name, type) {
            var objNum = arguments.length;
            var d = top.dialog({
                id: 'dialogFileRename',
                title: '修改插件目录 - 【插件名称：' + name + '】',
                width: '400px',
                url: 'dialog/dialog_file_rename.aspx?nav=sys_plugin_config&path=' + path + '&name=' + dir + '&type=' + type
            }).showModal();
            d.addEventListener('close', function () {
                if (this.returnValue == 1)
                    window.location.href = "/admin/settings/plugin_list.aspx";
            });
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
            <span>系统管理</span>
            <i class="arrow"></i>
            <span>插件设置</span>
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
                            <li><a class="list" href="javascript:;" onclick="PluginUploadDialog('/temp/');"><i></i><span>上传插件</span></a></li>
                            <li>
                                <asp:LinkButton ID="lbtnInstall" runat="server" CssClass="save" OnClientClick="return ExePostBack('lbtnInstall','已安装的插件不执行重复安装，是否继续？');" OnClick="lbtnInstall_Click"><i></i><span>安装</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton ID="lbtnUnInstall" runat="server" CssClass="del" OnClientClick="return ExePostBack('lbtnUnInstall','卸载插件会清除数据（注意），是否继续？');" OnClick="lbtnUnInstall_Click"><i></i><span>卸载</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton ID="btnDelete" runat="server" CssClass="del" OnClientClick="return ExePostBack('btnDelete','此操作将会执行卸载操作，同时彻底删除插件中所有的文件夹和文件，确定要继续吗（不可恢复）？');" OnClick="btnDelete_Click"><i></i><span>删除</span></asp:LinkButton></li>
                            <li>
                                <%--<asp:LinkButton ID="lbtnUpdate" runat="server" CssClass="update" OnClientClick="return ExePostBack('lbtnUpdate','更新插件只更新dll，是否继续？');" OnClick="lbtnUpdate_Click"><i></i><span>更新插件</span></asp:LinkButton>--%></li>
                            <li>
                                <asp:LinkButton ID="lbtnRemark" runat="server" CssClass="folder" OnClientClick="return ExeCheckPostBack('lbtnRemark');" OnClick="lbtnRemark_Click"><i></i><span>生成模板</span></asp:LinkButton></li>
                        </ul>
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
                            <th width="80">选择</th>
                            <th align="left" width="20%">插件名称(目录名)</th>
                            <th align="left" >别名</th>
                            <th align="left">作者</th>
                            <th align="left">版本号</th>
                            <th align="left">备注</th>
                            <th>状态</th>
                            <th width="300px">操作</th>
                        </tr>
                </HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td align="center">
                            <asp:CheckBox ID="chkId" CssClass="checkall" runat="server" />
                            <asp:HiddenField ID="hidDirName" Value='<%#Eval("directory")%>' runat="server" />
                        </td>
                        <td><a title="编辑模板" href="plugin_file_list.aspx?plugins=<%#Eval("directory")%>/templet"><%#Eval("name")%>(<%#Eval("directory")%>)</a></td>
                        <td><%#Eval("alias")%></td>
                        <td><%#Eval("author")%></td>
                        <td><%#Eval("version")%></td>
                        <td><%#Eval("description")%></td>
                        <td align="center">
                            <img src="<%# "/admin/skin/default/"+(Eval("isload").ToString()=="1"?"true":"false")+".gif" %>" alt="Alternate Text" /> <%#Convert.ToInt32(Eval("isload")) == 1 ? "已安装" : "未安装"%>
                        </td>
                        <td align="center">
                            <a href="javascript:;" onclick="PluginUpdateDialog('<%#Eval("directory")%>','<%#Eval("name") %>');">更新插件</a>&nbsp;
                            <a href="plugin_file_edit.aspx?path=<%#Eval("directory")%>&filename=plugin.config">插件配置</a>&nbsp;
                            <a href="javascript:void(0);" onclick="if(CheckAuth('sys_plugin_config','Edit')){RenameDialog('/plugins','<%#Eval("directory")%>','<%#Eval("name") %>','');}">修改目录名</a>&nbsp;
                            <asp:LinkButton ID="btnDownload" CommandArgument='<%#Eval("directory")+"|"+Eval("name")%>' CommandName="download" runat="server">下载插件</asp:LinkButton>
                        </td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate>
                    <%#rptList.Items.Count == 0 ? "<tr><td align=\"center\" colspan=\"8\">暂无记录</td></tr>" : ""%>
                </table>
                </FooterTemplate>
            </asp:Repeater>
        </div>
        <!--/列表-->

        <div style="width: 0; margin-left: -200px;">
            <asp:Button ID="btnUploadPlugin" runat="server" Text="" OnClick="btnUploadPlugin_Click" Width="0" />
        </div>
    </form>
</body>
</html>
