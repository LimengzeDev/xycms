<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="sys_config.aspx.cs" Inherits="XYcms.Web.admin.settings.sys_config" ValidateRequest="false" %>

<%@ Import Namespace="XYcms.Common" %>

<!DOCTYPE html>
<html>
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="width=device-width,minimum-scale=1.0,maximum-scale=1.0,initial-scale=1.0,user-scalable=no" />
    <meta name="apple-mobile-web-app-capable" content="yes" />
    <title>系统参数设置</title>
    <link href="../../scripts/artdialog/ui-dialog.css" rel="stylesheet" type="text/css" />
    <link href="../skin/default/style.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" charset="utf-8" src="../../scripts/jquery/jquery-1.11.2.min.js"></script>
    <script type="text/javascript" charset="utf-8" src="../../scripts/jquery/Validform_v5.3.2_min.js"></script>
    <script type="text/javascript" charset="utf-8" src="../../scripts/artdialog/dialog-plus-min.js"></script>
    <script type="text/javascript" charset="utf-8" src="../js/laymain.js"></script>
    <script type="text/javascript" charset="utf-8" src="../js/common.js"></script>
    <script type="text/javascript">
        $(function () {
            //初始化表单验证
            $("#form1").initValidform();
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
            <span>系统参数设置</span>
        </div>
        <div class="line10"></div>
        <!--/导航栏-->

        <!--内容-->
        <div id="floatHead" class="content-tab-wrap">
            <div class="content-tab">
                <div class="content-tab-ul-wrap">
                    <ul>
                        <li><a class="selected" href="javascript:;">默认栏目</a></li>
                        <%--<li><a class="selected" href="javascript:;">系统基本信息</a></li>
        <li><a href="javascript:;">功能权限设置</a></li>
        <li><a href="javascript:;">短信平台设置</a></li>
        <li><a href="javascript:;">邮件发送设置</a></li>
        <li><a href="javascript:;">文件上传设置</a></li>--%>
                    </ul>
                </div>
            </div>
        </div>

        <!--默认栏目-->
        <div class="tab-content">
            <dl>
                <dt>栏目结构</dt>
                <dd>
                    <asp:TextBox ID="txt_categorys" runat="server" TextMode="MultiLine" Height="550px" CssClass="input normal" datatype="" sucmsg=" " />                    
                    <span class="Validform_checktip" style="color: red;">
                        <p>->$一级栏目名$调用名$是否导航(1是，0否)</p>
                        <p>-->$二级栏目名$调用名$是否导航(1是，0否)</p>
                        <p> --->$三级栏目名$调用名$是否导航(1是，0否)</p>
                        <p>---->$四级栏目名$调用名$是否导航(1是，0否)</p>
                        <p>以此类推……</p>
                    </span>
                </dd>
            </dl>
        </div>
        <!--/默认栏目-->

        <!--/内容-->

        <!--工具栏-->
        <div class="page-footer">
            <div class="btn-wrap">
                <asp:Button ID="btnSubmit" runat="server" Text="提交保存" CssClass="btn" OnClick="btnSubmit_Click" />
                <input name="btnReturn" type="button" value="返回上一页" class="btn yellow" onclick="javascript: history.back(-1);" />
            </div>
        </div>
        <!--/工具栏-->
    </form>
</body>
</html>
