<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="url_rewrite_list.aspx.cs" Inherits="XYcms.Web.admin.settings.url_rewrite_list" %>

<%@ Import Namespace="XYcms.Common" %>

<!DOCTYPE html>
<html>
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="width=device-width,minimum-scale=1.0,maximum-scale=1.0,initial-scale=1.0,user-scalable=no" />
    <meta name="apple-mobile-web-app-capable" content="yes" />
    <title>URL配置管理</title>
    <link href="../../scripts/artdialog/ui-dialog.css" rel="stylesheet" type="text/css" />
    <link href="../skin/default/style.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="../../scripts/jquery/jquery-1.11.2.min.js"></script>
    <script type="text/javascript" src="../../scripts/artdialog/dialog-plus-min.js"></script>
    <script type="text/javascript" charset="utf-8" src="../../scripts/webuploader/webuploader.min.js"></script>
    <script type="text/javascript" charset="utf-8" src="../js/uploader.js"></script>
    <script type="text/javascript" charset="utf-8" src="../js/laymain.js"></script>
    <script type="text/javascript" charset="utf-8" src="../js/common.js"></script>
    <style type="text/css">
        /*导入按钮样式*/
        .webuploader-pick { border: none; background: #FAFAFA; line-height: 23px; height: 19px; width: 55px; }
        #btnImport.copy i { margin-right: 0; vertical-align: baseline; }
        .webuploader-pick-hover { color: #2A72C5; }
    </style>
    <script type="text/javascript">
        $(function () {
            //初始化上传控件
            $("#btnImport").InitUploader({
                btntext: "导入URL",
                filesize: "10240",
                sendurl: "url_rewrite_list.aspx?type=Import&site_id=<%=this.site_id %>&channel_id=<%=this.channel_id %>",
                swf: "../../scripts/webuploader/uploader.swf",
                filetypes: "txt",
                BeforeSelect: function () {
                    if ($("#ddlChannel").val() == "0") {
                        parent.jsdialog("请选择一个频道导入！");
                        return false;
                    }
                    else {
                        return confirm("确定要导入URL吗(若存在则跳过)？");
                    }
                },
                callback: function () {
                    parent.jsprint("导入URL成功！", "refresh")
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
            <span>系统管理</span>
            <i class="arrow"></i>
            <span>URL配置</span>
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
                            <li><a class="add" href="url_rewrite_edit.aspx?action=<%=XYEnums.ActionEnum.Add %>&site_id=<%=site_id %>"><i></i><span>新增</span></a></li>
                            <li>
                                <asp:LinkButton ID="btnDelete" runat="server" CssClass="del" OnClientClick="return ExePostBack('btnDelete','本操作会导致网站前台无法运作，是否继续？');" OnClick="btnDelete_Click"><i></i><span>删除</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton ID="btnExport" runat="server" CssClass="copy" OnClientClick="return ExeNoCheckPostBack('btnExport','确定要导出URL吗？');" OnClick="btnExport_Click"><i></i><span>导出URL</span></asp:LinkButton></li>
                            <li>
                                <a id="btnImport" class="copy upload-box upload-img"><i></i></a>
                            </li>
                        </ul>
                        <div class="menu-list">
                            <div class="rule-single-select">
                                <asp:DropDownList ID="ddlSites" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlSites_SelectedIndexChanged"></asp:DropDownList>
                            </div>
                            <div class="rule-single-select">
                                <asp:DropDownList ID="ddlChannel" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlChannel_SelectedIndexChanged"></asp:DropDownList>
                            </div>
                            <div class="rule-single-select">
                                <asp:DropDownList ID="ddlPageType" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlPageType_SelectedIndexChanged">
                                    <asp:ListItem Selected="True" Value="">所有类型</asp:ListItem>
                                    <asp:ListItem Value="index">首页</asp:ListItem>
                                    <asp:ListItem Value="list">列表页</asp:ListItem>
                                    <asp:ListItem Value="category">栏目页</asp:ListItem>
                                    <asp:ListItem Value="detail">详细页</asp:ListItem>
                                    <asp:ListItem Value="plugin">插件页</asp:ListItem>
                                    <asp:ListItem Value="other">其它页</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="rule-single-select">
                                <asp:DropDownList ID="ddlCopySites" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlCopySites_SelectedIndexChanged"></asp:DropDownList>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <!--/工具栏-->

        <!--列表-->
        <div class="table-container">
            <asp:Repeater ID="rptList" runat="server">
                <HeaderTemplate>
                    <table width="100%" border="0" cellspacing="0" cellpadding="0" class="ltable">
                        <tr>
                            <th width="8%" style="white-space: nowrap; word-break: break-all;">选择</th>
                            <th align="left">调用名称</th>
                            <th align="left">源页面名称</th>
                            <th width="18%" align="left">继承类名</th>
                            <th width="15%" align="left">模板名称</th>
                            <th width="10%" align="left" style="white-space: nowrap; word-break: break-all;">归属频道</th>
                            <th width="10%" align="left" style="white-space: nowrap; word-break: break-all;">类型</th>
                            <th width="8%" align="left" style="white-space: nowrap; word-break: break-all;">分页数量</th>
                            <th width="8%" style="white-space: nowrap; word-break: break-all;">操作</th>
                        </tr>
                </HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td align="center">
                            <asp:CheckBox ID="chkId" CssClass="checkall" runat="server" Style="vertical-align: middle;" />
                            <asp:HiddenField ID="hidId" Value='<%#Eval("id")%>' runat="server" />
                            <asp:HiddenField ID="hideName" Value='<%#Eval("name")%>' runat="server" />
                            <asp:HiddenField ID="hidSiteId" Value='<%#Eval("site_id")%>' runat="server" />
                        </td>
                        <td><%#Eval("name")%></td>
                        <td><%#Eval("page")%></td>
                        <td><%#Eval("inherit")%></td>
                        <td><%#Eval("templet")%></td>
                        <td><%#Eval("channel").ToString() != "" ? Eval("channel") : "-"%></td>
                        <td><%# CodeTable.GetPageTypeTxt(Eval("Type").ToString()) %></td>
                        <td><%#Eval("pagesize").ToString() != "" ? Eval("pagesize") : "-"%></td>
                        <td align="center"><a href="url_rewrite_edit.aspx?action=<%#XYEnums.ActionEnum.Edit %>&id=<%#Eval("id")%>&site_id=<%#Eval("site_id")%>">修改</a></td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate>
                    <%#rptList.Items.Count == 0 ? "<tr><td align=\"center\" colspan=\"8\">暂无记录</td></tr>" : ""%>
  </table>
                </FooterTemplate>
            </asp:Repeater>
        </div>
        <!--/列表-->

    </form>
</body>
</html>
