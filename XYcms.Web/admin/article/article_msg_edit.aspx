<%@ Page Language="C#" AutoEventWireup="true" ValidateRequest="false" CodeBehind="article_msg_edit.aspx.cs" Inherits="XYcms.Web.admin.article.article_msg_edit" %>

<%@ Import Namespace="XYcms.Common" %>

<!DOCTYPE html>
<html>
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="width=device-width,minimum-scale=1.0,maximum-scale=1.0,initial-scale=1.0,user-scalable=no" />
    <meta name="apple-mobile-web-app-capable" content="yes" />
    <title>编辑消息</title>
    <link href="../../scripts/artdialog/ui-dialog.css" rel="stylesheet" type="text/css" />
    <link href="../skin/default/style.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" charset="utf-8" src="../../scripts/jquery/jquery-1.11.2.min.js"></script>
    <script type="text/javascript" charset="utf-8" src="../../scripts/jquery/Validform_v5.3.2_min.js"></script>
    <script type="text/javascript" charset="utf-8" src="../../scripts/artdialog/dialog-plus-min.js"></script>
    <script type="text/javascript" charset="utf-8" src="../../editor/kindeditor-min.js"></script>
    <script type="text/javascript" charset="utf-8" src="../js/laymain.js"></script>
    <script type="text/javascript" charset="utf-8" src="../js/common.js"></script>
    <script type="text/javascript">
        $(function () {
            //初始化表单验证
            $("#form1").initValidform();
            //加载编辑器
            var editorMini = KindEditor.create('#txtContent', {
                width: '100%',
                height: '250px',
                resizeType: 1,
                uploadJson: '../../tools/upload_ajax.ashx?action=EditorFile&IsWater=1',
                items: [
                    'fontname', 'fontsize', '|', 'forecolor', 'hilitecolor', 'bold', 'italic', 'underline',
                    'removeformat', '|', 'justifyleft', 'justifycenter', 'justifyright', 'insertorderedlist',
                    'insertunorderedlist', '|', 'emoticons', 'image', 'link']
            });
        });
    </script>
</head>

<body class="mainbody">
    <form id="form1" runat="server">
        <!--导航栏-->
        <div class="location">
            <a href="article_msg_list.aspx" class="back"><i></i><span>返回列表页</span></a>
            <a href="../center.aspx" class="home"><i></i><span>首页</span></a>
            <i class="arrow"></i>
            <span>编辑消息</span>
        </div>
        <div class="line10"></div>
        <!--/导航栏-->

        <!--内容-->
        <div id="floatHead" class="content-tab-wrap">
            <div class="content-tab">
                <div class="content-tab-ul-wrap">
                    <ul>
                        <li><a class="selected" href="javascript:;">编辑消息内容</a></li>
                    </ul>
                </div>
            </div>
        </div>

        <div class="tab-content">
            <div id="div_view" runat="server" visible="false">
                <dl>
                    <dt>类型</dt>
                    <dd>
                        <asp:Label ID="labType" runat="server" /></dd>
                </dl>
                <%--<dl>
                    <dt>发件人</dt>
                    <dd>
                        <asp:Label ID="labPostUserName" runat="server" /></dd>
                </dl>
                <dl>
                    <dt>收件人</dt>
                    <dd>
                        <asp:Label ID="labAcceptUserName" runat="server" /></dd>
                </dl>--%>
                <dl>
                    <dt>发送时间</dt>
                    <dd>
                        <asp:Label ID="labPostTime" runat="server" /></dd>
                </dl>
                <dl>
                    <dt>阅读状态</dt>
                    <dd>
                        <asp:Label ID="labIsRead" runat="server" /></dd>
                </dl>
                <dl>
                    <dt>阅读时间</dt>
                    <dd>
                        <asp:Label ID="labReadTime" runat="server" /></dd>
                </dl>
                <dl>
                    <dt>标题</dt>
                    <dd>
                        <asp:Label ID="labTitle" runat="server" /></dd>
                </dl>
                <dl>
                    <dt>内容</dt>
                    <dd>
                        <asp:Literal ID="litContent" runat="server"></asp:Literal></dd>
                </dl>
            </div>

            <div id="div_add" runat="server">
                <%--<dl>
                    <dt>收件人</dt>
                    <dd>
                        <asp:TextBox ID="txtUserName" runat="server" CssClass="input normal" datatype="*" sucmsg=" "></asp:TextBox>
                        <span class="Validform_checktip">*输入用户名，以英文逗号“,”分隔开</span>
                    </dd>
                </dl>--%>
                <dl>
                    <dt>类型</dt>
                    <dd>
                        <div class="rule-single-select">
                            <asp:DropDownList ID="ddlType" runat="server" datatype="*" sucmsg=" ">
                                <asp:ListItem Selected="True" Value="">全部类型...</asp:ListItem>
                                <asp:ListItem Value="1">政府</asp:ListItem>
                                <asp:ListItem Value="2">高校</asp:ListItem>
                                <asp:ListItem Value="3">企业</asp:ListItem>
                                <asp:ListItem Value="4">科研机构</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </dd>
                </dl>
                <dl>
                    <dt>标题</dt>
                    <dd>
                        <asp:TextBox ID="txtTitle" runat="server" CssClass="input normal" datatype="*1-100" sucmsg=" "></asp:TextBox>
                        <span class="Validform_checktip">*100个字符以内</span>
                    </dd>
                </dl>
                <dl>
                    <dt>消息内容</dt>
                    <dd>
                        <textarea id="txtContent" style="visibility: hidden;" runat="server"></textarea>
                    </dd>
                </dl>
            </div>
        </div>
        <!--/内容-->

        <!--工具栏-->
        <div class="page-footer">
            <div class="btn-wrap">
                <asp:Button ID="btnSubmit" runat="server" Text="提交保存" CssClass="btn" OnClick="btnSubmit_Click" />
                <input name="btnReturn" type="button" value="返回上一页" class="btn yellow" onclick="javascript:history.back(-1);" />
            </div>
        </div>
        <!--/工具栏-->

    </form>
</body>
</html>
