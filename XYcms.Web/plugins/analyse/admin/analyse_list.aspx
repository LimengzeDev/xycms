<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="analyse_list.aspx.cs" Inherits="XYcms.Web.Plugin.Analyse.admin.analyse_list" %>

<%@ Import Namespace="XYcms.Common" %>

<!DOCTYPE html>
<html>
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="width=device-width,minimum-scale=1.0,maximum-scale=1.0,initial-scale=1.0,user-scalable=no" />
    <meta name="apple-mobile-web-app-capable" content="yes" />
    <title>在线留言管理</title>
    <link href="../../../scripts/artdialog/ui-dialog.css" rel="stylesheet" type="text/css" />
    <link href="../../../<%=siteConfig.webmanagepath %>/skin/default/style.css" rel="stylesheet" type="text/css" />
    <link href="../../../css/pagination.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" charset="utf-8" src="../../../scripts/jquery/jquery-1.11.2.min.js"></script>
    <script type="text/javascript" charset="utf-8" src="../../../scripts/artdialog/dialog-plus-min.js"></script>
    <script type="text/javascript" charset="utf-8" src="../../../<%=siteConfig.webmanagepath %>/js/laymain.js"></script>
    <script type="text/javascript" charset="utf-8" src="../../../<%=siteConfig.webmanagepath %>/js/common.js"></script>
    <style type="text/css">
        .body { }
        .container { /*padding:10px 15px;*/ margin: 10px 15px; min-width: 285px; }
        .analyse-top { position: absolute; top: 0; right: 0; left: 0; height: 120px; }
        .analyse-container { position: absolute; top: 121px; right: 0; bottom: 0; left: 0; overflow: hidden; }
            .analyse-container iframe { position: absolute; top: 0; right: 0; bottom: 0; left: 0; width: 100%; height: 100%; }
    </style>
</head>

<body class="body">
    <form id="form1" runat="server">
        <div class="analyse-top">
            <div class="container">
                <!--导航栏-->
                <div class="location">
                    <a href="javascript:history.back(-1);" class="back"><i></i><span>返回上一页</span></a>
                    <a href="../../../<%=siteConfig.webmanagepath %>/center.aspx" class="home"><i></i><span>首页</span></a>
                    <i class="arrow"></i>
                    <span>插件管理</span>
                    <i class="arrow"></i>
                    <span>统计分析</span>
                </div>
                <!--/导航栏-->

                <!--工具栏-->
                <div id="floatHead" class="toolbar-wrap">
                    <div class="toolbar">
                        <div class="box-wrap">
                            <a class="menu-btn"></a>
                            <div class="l-list">

                                <div class="menu-list">
                                    <div class="rule-single-select">
                                        <asp:DropDownList ID="ddlSites" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlSites_SelectedIndexChanged"></asp:DropDownList>
                                    </div>
                                    <div class="rule-single-select">
                                        <asp:DropDownList ID="ddlReport" runat="server"></asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <!--/工具栏-->
            </div>
        </div>
        <div class="analyse-container">
            <div class="container">
                <!--统计显示-->
                <iframe id="analyseframe" name="analyseframe" frameborder="0" src=""></iframe>
                <!--/统计显示-->
            </div>
        </div>

    </form>
    <script type="text/javascript">
        //页面加载完成时
        $(function () {
            //检测IE
            if ('undefined' == typeof (document.body.style.maxHeight)) {
                window.location.href = '/admin/ie6update.html';
            }
        });

        $(function () {
            $("#ddlReport").change(function () {
                if ($(this).val() != "0")
                    frames["analyseframe"].location.href = $(this).val();
            })
        })
    </script>
</body>
</html>
