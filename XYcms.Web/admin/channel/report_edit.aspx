<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="report_edit.aspx.cs" Inherits="XYcms.Web.admin.channel.report_edit" %>

<%@ Import Namespace="XYcms.Common" %>

<!DOCTYPE html>
<html>
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="width=device-width,minimum-scale=1.0,maximum-scale=1.0,initial-scale=1.0,user-scalable=no" />
    <meta name="apple-mobile-web-app-capable" content="yes" />
    <title>编辑频道</title>
    <link href="../../scripts/artdialog/ui-dialog.css" rel="stylesheet" type="text/css" />
    <link href="../skin/default/style.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="../../scripts/jquery/jquery-1.11.2.min.js"></script>
    <script type="text/javascript" src="/scripts/jquery/jquery.validate.js"></script>
    <script type="text/javascript" src="../../scripts/artdialog/dialog-plus-min.js"></script>
    <script type="text/javascript" charset="utf-8" src="../js/laymain.js"></script>
    <script type="text/javascript" charset="utf-8" src="../js/common.js"></script>
    <script type="text/javascript">
        $(function () {
            //初始化表单验证
            //$("#form1").initValidform();

            // 报表编号验证
            jQuery.validator.addMethod("CheckReportCode", function (value, element) {
                return this.optional(element) || /^[1-9]\d?/.test(value);
            }, "报表编号，非0开头的数字");

            // 报表URL验证
            jQuery.validator.addMethod("CheckReportURL", function (value, element) {
                return this.optional(element) || /^\/\w+.html$/.test(value);
            }, "报表URL，斜杠/开头的html文件名");

            $("#form1").validate({
                rules: {
                    txtReport_code: { required: true,CheckReportCode:true, minlength: 4, maxlength: 6 },
                    txtReport_name: { required: true, minlength: 2, maxlength: 100 },
                    txtReport_url: { required: true, CheckReportURL:true,minlength: 7, maxlength: 100 },
                    //txtName: { required: true, minlength: 2, remote: { url: "/tools/admin_ajax.ashx?action=channel_name_validate", type: "post", dataType: "text", data: { param: function () { return $("#txtName").val(); }, site_id: function () { return $("#ddlSites").val(); }, old_channel_name: function () { return $("#hid_old_channel_name").val(); } } } },
                    txtSort_id: { required: true, digits: true }
                },
                //messages: { txtName: { remote: "该调用名不可用或已被占用，请更换！" } },
                onkeyup: false,
                success: "valid",
                submitHandler: function (form) { form.submit(); } //提交表单, 需要使用form.submit()而不要使用$(form).submit()
            });

        });

    </script>
</head>

<body class="mainbody">
    <form id="form1" runat="server">
        <!--导航栏-->
        <div class="location">
            <a href="report_list.aspx" class="back"><i></i><span>返回列表页</span></a>
            <a href="../center.aspx" class="home"><i></i><span>首页</span></a>
            <i class="arrow"></i>
            <a href="report_list.aspx"><span>报表管理</span></a>
            <i class="arrow"></i>
            <span>编辑报表</span>
        </div>
        <div class="line10"></div>
        <!--/导航栏-->

        <!--内容-->
        <div id="floatHead" class="content-tab-wrap">
            <div class="content-tab">
                <div class="content-tab-ul-wrap">
                    <ul>
                        <li><a class="selected" href="javascript:;">基本信息</a></li>
                    </ul>
                </div>
            </div>
        </div>

        <div class="tab-content">
            <dl>
                <dt>所属站点</dt>
                <dd>
                    <div class="rule-single-select">
                        <asp:DropDownList ID="ddlSites" runat="server" datatype="*" errormsg="请选择所属站点！" sucmsg=" "></asp:DropDownList>
                    </div>
                </dd>
            </dl>
            <dl>
                <dt>报表编号</dt>
                <dd>
                    <asp:TextBox ID="txtReport_code" runat="server" CssClass="input normal" datatype="/^[1-9][0-9]{3,5}$/" errormsg="请填写正确的名称！" sucmsg=" "></asp:TextBox>
                    <span class="Validform_checktip"><span class="require">*</span>报表编号，非0开头的数字，长度4-6位。</span>
            </dl>
            <dl>
                <dt>报表名称</dt>
                <dd>
                    <asp:TextBox ID="txtReport_name" runat="server" CssClass="input normal" datatype="*2-100" sucmsg=" "></asp:TextBox>
                    <span class="Validform_checktip"><span class="require">*</span>报表名称</span></dd>
            </dl>
            <dl>
                <dt>报表URL</dt>
                <dd>
                    <asp:TextBox ID="txtReport_url" runat="server" CssClass="input normal" datatype="*2-100" sucmsg=" " Text="/"></asp:TextBox>
                    <span class="Validform_checktip"><span class="require">*</span>斜杠/开头，直接填写模板文件名，如：/test.html</span>
                </dd>
            </dl>
            <dl>
                <dt>报表语句</dt>
                <dd>
                    <asp:TextBox ID="txtReport_sql" runat="server" CssClass="input  txt500" Style="height: 150px;" datatype="*2-100" sucmsg=" " TextMode="MultiLine"></asp:TextBox>
                    <div>
                        <span class="Validform_checktip">不支持的关键词：create|alter|insert|delete|drop|truncate|--|xp_cmdshell|exec master|netlocalgroup administrators|net user</span>
                    </div>
                </dd>
            </dl>
            <dl>
                <dt>排序数字</dt>
                <dd>
                    <asp:TextBox ID="txtSort_id" runat="server" CssClass="input small" datatype="n" sucmsg=" ">99</asp:TextBox>
                    <span class="Validform_checktip">* 数字，越小越向前</span>
                </dd>
            </dl>
        </div>
        <!--/内容-->

        <!--工具栏-->
        <div class="page-footer">
            <div class="btn-wrap">
                <asp:Button ID="btnSubmit" runat="server" Text="提交保存" CssClass="btn" OnClick="btnSubmit_Click" />
                <input name="btnReturn" type="button" value="返回上一页" class="btn yellow" onclick="window.location.href='<%="report_list.aspx?site_id=" + this.site_id.ToString() + "&keywords=" + this.keywords + "&page=" + this.page.ToString()%>'" />
            </div>
        </div>
        <!--/工具栏-->
    </form>
</body>
</html>
