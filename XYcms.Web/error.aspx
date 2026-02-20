<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="error.aspx.cs" Inherits="XYcms.Web.error" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>出现错误</title>
    <style type="text/css">
        body { font-size: 14px; }
        a { color: blue; text-decoration: none; }
            a:hover { text-decoration: underline; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div style="line-height: 30px; text-align: center; color: red; background-color: #FFFFBD; border: 1px solid #FFAA21; width: 300px; word-break: break-all; padding: 20px; margin-top: 100px; position: absolute; left: 50%; margin-left: -170px;">
            <asp:Literal ID="ltlMessage" runat="server"></asp:Literal>
            <asp:Panel ID="pl_action" runat="server" Visible="false"><a href="/admin/login.html" target="_top">重新登录系统</a> <a href="/" target="_top">返回首页</a></asp:Panel>
            <asp:Panel ID="pl_loginout" runat="server" Visible="false"><a href="/admin/logout.aspx" target="_top">退出登录</a></asp:Panel>
        </div>
    </form>
</body>
</html>