<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="dialog_NewTemplate.aspx.cs" Inherits="XYcms.Web.admin.dialog.dialog_NewTemplate" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="width=device-width,minimum-scale=1.0,maximum-scale=1.0,initial-scale=1.0,user-scalable=no" />
    <meta name="apple-mobile-web-app-capable" content="yes" />
    <title>新建模板</title>
    <link href="../skin/default/style.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="../../scripts/jquery/jquery-1.11.2.min.js"></script>
    <script type="text/javascript" src="../../scripts/jquery/Validform_v5.3.2_min.js"></script>
    <script type="text/javascript" charset="utf-8" src="../js/common.js"></script>
    <script type="text/javascript">
        $(function () {
            //初始化表单验证
            $("#form1").Validform({
                tiptype: function (msg, o, cssctl) {
                    var objtip = $("#msg");
                    if (o.type == "3")      //3错误图标 2正确图标  1没有图标
                        cssctl(objtip, o.type);
                    else
                        cssctl(objtip, 1);   
                    objtip.text(msg);
                }
            });
        });

        var api = top.dialog.get(window); //获取父窗体对象
        function CloseDialog(flag) {
            api.close(flag).remove();
        }
    </script>
    <style>
        .div-content dl dt { width: 100px; }
        .div-content dl dd { margin-left: 120px; }
    </style>
</head>

<body>
    <form id="form1" runat="server">
        <div class="div-content">
            <dl>
                <dt>目录名：</dt>
                <dd>
                    <asp:TextBox ID="txtNewName" runat="server" Text="" CssClass="input txt200" datatype='/^((?!\?)(?!<)(?!>)(?!")(?!“)(?!”)(?!\*)(?!\|)(?!:)(?!\\)(?!、).){1,200}$/' errormsg="请填写正确的名称！" sucmsg=" "></asp:TextBox><span class="require">*</span>
                </dd>
            </dl>
            <dl>
                <dt>模板名称：</dt>
                <dd>
                    <asp:TextBox ID="txtTemplateName" runat="server" Text="" CssClass="input txt200" datatype='/^((?!\?)(?!<)(?!>)(?!")(?!“)(?!”)(?!\*)(?!\|)(?!:)(?!\\)(?!、).){1,200}$/' errormsg="请填写正确的名称！" sucmsg=" "></asp:TextBox><span class="require">*</span>
                </dd>
            </dl>
            <dl>
                <dt>作者：</dt>
                <dd>
                    <asp:TextBox ID="txtAuthor" runat="server" Text="" CssClass="input txt120" ></asp:TextBox>
                </dd>
            </dl>
            <dl>
                <dt>版本号：</dt>
                <dd>
                    <asp:TextBox ID="txtVersion" runat="server" Text="4.0" CssClass="input txt120" ></asp:TextBox>
                </dd>
            </dl>
            <dl>
                <dt>适用版本：</dt>
                <dd>
                    <asp:TextBox ID="txtFordntver" runat="server" Text="V4.0及以上版本" CssClass="input txt120" ></asp:TextBox>
                </dd>
            </dl>
            <dl><span id="msg">说明：不能包含以下字符：？ 、 ╲ * “ ” < > | ：</span></dl>
            <dl>
                <dt></dt>
                <dd>
                    <asp:Button ID="btnNewTemplate" runat="server" Text="创建新模板" CssClass="btn" OnClick="btnNewTemplate_Click" />
                    <input id="btnClose" type="button" value="取消" class="btn gray" onclick="CloseDialog()" />
                </dd>
            </dl>
        </div>
    </form>
</body>
</html>