<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="dialog_file_copy.aspx.cs" Inherits="XYcms.Web.admin.dialog.dialog_file_copy" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="width=device-width,minimum-scale=1.0,maximum-scale=1.0,initial-scale=1.0,user-scalable=no" />
    <meta name="apple-mobile-web-app-capable" content="yes" />
    <title>模板文件复制</title>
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
                  
                    //if (o.type == "3")      //3错误图标 2正确图标  1没有图标
                    //    cssctl(objtip, o.type);
                    //else
                    //    cssctl(objtip, 2);

                    cssctl(objtip, o.type);
                    objtip.text(msg);
                }
            });
        });

        var api = top.dialog.get(window); //获取父窗体对象
        function CloseDialog(flag) {
            api.close(flag).remove();
        }
    </script>
</head>

<body>
    <form id="form1" runat="server">
        <div class="div-content">
            <dl>
                <dt>原文件名：</dt>
                <dd>
                    <%=oldname+extension %>
                </dd>
            </dl>
            <dl>
                <dt>目标目录：</dt>
                <dd>
                    <asp:TextBox ID="txtCurrDir" runat="server" CssClass="input txt150" datatype='/^((?!\?)(?!<)(?!>)(?!")(?!“)(?!”)(?!\*)(?!\|)(?!:)(?!\\)(?!、).){1,200}$/' errormsg="请填写正确的目录名称！" sucmsg="输入正确"></asp:TextBox>
                    <span class="require">*</span>
                </dd>
            </dl>
            <dl>
                <dt>新文件名：</dt>
                <dd>
                    <asp:TextBox ID="txtNewName" runat="server" CssClass="input txt200" datatype='/^((?!\?)(?!<)(?!>)(?!")(?!“)(?!”)(?!\*)(?!\|)(?!:)(?!\\)(?!、).){1,200}$/' errormsg="请填写正确的名称！" sucmsg="输入正确"></asp:TextBox>
                    <%=extension %> <span class="require">*</span>
                </dd>
            </dl>
            <dl>
                <span id="msg">
                    说明：<br />
                目标目录：默认为当前目录，斜杠 / 表示根目录；<br />
                文件名：不能包含以下字符：？ 、 ╲ * “ ” < > | ：<br />
                </span>
            </dl>
            <dl>
                <dt></dt>
                <dd>
                    <asp:Button ID="btnCopy" runat="server" Text="复制" CssClass="btn" OnClick="btnCopy_Click" />
                    <input id="btnClose" type="button" value="取消" class="btn gray" onclick="CloseDialog()" />
                </dd>
            </dl>
        </div>
    </form>
</body>
</html>

