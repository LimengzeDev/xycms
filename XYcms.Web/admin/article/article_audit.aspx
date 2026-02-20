<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="article_audit.aspx.cs" Inherits="XYcms.Web.admin.article.article_audit" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="width=device-width,minimum-scale=1.0,maximum-scale=1.0,initial-scale=1.0,user-scalable=no" />
    <meta name="apple-mobile-web-app-capable" content="yes" />
    <title>文章审核</title>
    <link href="../skin/default/style.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="../../scripts/jquery/jquery-1.11.2.min.js"></script>
    <script type="text/javascript" src="../../scripts/artdialog/dialog-plus-min.js"></script>
    <script type="text/javascript" charset="utf-8" src="../js/common.js"></script>
    <style type="text/css">
        .title { font-weight: bold; font-size: 14px; color: #333; }
    </style>

</head>

<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>
                <div class="div-content" style="line-height: 28px;">
                    只会对可以审核的内容有效，退稿文章需重新修改才能审核，各状态说明：<br />
                    审核通过：前台显示该文章；<br />
                    审核不通过：前台不会显示该文章；<br />
                    审核退稿：将会打回修改，修改后状态变为待审。
            <div style="padding-top: 10px;">
                <span class="title">审核意见：</span>
                <asp:DropDownList ID="ddl" runat="server" Width="260px" CssClass="input"></asp:DropDownList>
                <a id="manage" href="javascript:void(0);" onclick="manage()">管理</a>
            </div>
                    <div style="padding-top: 10px;">
                        <textarea id="txtAuditComment" runat="server" name="txtAuditComment" rows="2" cols="20" class="input txt400"></textarea>
                    </div>
                    <div style="padding-top: 10px;">
                        <asp:CheckBox ID="chkSave" runat="server" Text="保存到快速选择" />
                    </div>
                    <div style="width: 0; height: 0; display: none;">
                        <asp:LinkButton ID="LbtnBind" runat="server" Style="width: 0; height: 0; display: none;" OnClick="LbtnBind_Click"></asp:LinkButton>
                        <asp:HiddenField ID="hidAIds" runat="server" />
                    </div>
                </div>
            </ContentTemplate>
            <Triggers>
            </Triggers>
        </asp:UpdatePanel>
    </form>
    <script type="text/javascript">
        //UpdatePanel中使用jquery操作服务端控件的change,blur等事件，第二次不触发解决方案。通过捕获ScriptManager的EndRequest事件
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        prm.add_endRequest(function () {

            //选择意见
            $("#ddl").change(function () {
                if ($(this).val().trim() != "") {
                    $("#txtAuditComment").val($("#txtAuditComment").val() + $(this).val().trim());
                }
                $(this).val("");
            })
        });

        //管理快速审核意见
        function manage() {
            top.dialog({
                id: "dialogManage",
                title: "审核意见管理",
                url: "article/article_audit_manage.aspx",
                width: "600px",
                height: "480px",
                onclose: function () {
                    __doPostBack("LbtnBind", "");
                }
            }).showModal();
        }

        //获取父窗体对象
        var api = top.dialog.get(window);
        //获取参数值
        $("#hidAIds").val(api.data);

        $(function () {
            $("#txtAuditComment").focus();

            //设置按钮及事件
            api.button([{
                value: "通过",
                callback: function () {
                    DoAudit("4");
                    return false;
                },
                autofocus: true
            }, {
                value: "退稿",
                callback: function () {
                    var _comment = $("#txtAuditComment").val().trim();
                    if (_comment == "") {
                        jsprint("需要填写审核意见", "");
                        $("#txtAuditComment").focus();
                        return false;
                    }
                    else {
                        DoAudit("6");
                        return false;
                    }
                }
            }, {
                value: "不通过",
                callback: function () {
                    var _comment = $("#txtAuditComment").val().trim();
                    if (_comment == "") {
                        jsprint("需要填写审核意见", "");
                        $("#txtAuditComment").focus();
                        return false;
                    }
                    else {
                        DoAudit("5");
                        return false;
                    }
                }
            }, {
                value: "取消",
                callback: function () {
                    api.close().remove();
                }
            }
            ]);

            //审核
            function DoAudit(value) {
                var datas = "nav_channel_name=<%=nav_channel_name %>&AIds=" + $("#hidAIds").val() + "&AuditComment=" + $("#txtAuditComment").val().trim() + "&chkSave=" + ($("#chkSave").is(":checked") ? "1" : "0") + "&value=" + value;

                //console.log(datas);

                $.post("article_audit.aspx?action=DoAudit", datas, function (data) {
                    jsprint(data, "");
                    //刷新父页面
                    setTimeout(function () {
                        var _iframe = top.getCurrentIframe();
                        _iframe.history.go(0);
                        //top.frames["mainframe"].history.go(0);
                    }, 1500);
                })
            }

            //选择意见
            $("#ddl").change(function () {
                if ($(this).val().trim() != "") {
                    $("#txtAuditComment").val($("#txtAuditComment").val() + $(this).val().trim());
                }
                $(this).val("");
            })
        });

    </script>
</body>
</html>

