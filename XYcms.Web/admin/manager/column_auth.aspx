<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="column_auth.aspx.cs" Inherits="XYcms.Web.admin.manager.column_auth" %>

<%@ Import Namespace="XYcms.Common" %>

<!DOCTYPE html>
<html>
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="width=device-width,minimum-scale=1.0,maximum-scale=1.0,initial-scale=1.0,user-scalable=no" />
    <meta name="apple-mobile-web-app-capable" content="yes" />
    <title>栏目权限设置</title>
    <link href="../../scripts/artdialog/ui-dialog.css" rel="stylesheet" type="text/css" />
    <link href="../skin/default/style.css" rel="stylesheet" type="text/css" />
    <link href="/scripts/zTree/zTreeStyle.css" rel="stylesheet" />
    <style type="text/css">
        .menuContent ul.ztree { margin-top: 10px; border: 1px solid #617775; background: #f0f6e4; width: 220px; height: 360px; overflow-y: scroll; overflow-x: auto; }
    </style>
</head>

<body class="mainbody">
    <form id="form1" runat="server">
        <!--导航栏-->
        <div class="location">
            <a href="manager_list.aspx" class="back"><i></i><span>返回列表页</span></a>
            <a href="../center.aspx" class="home"><i></i><span>首页</span></a>
            <i class="arrow"></i>
            <a href="manager_list.aspx"><span>管理员</span></a>
            <i class="arrow"></i>
            <span>栏目权限设置</span>
        </div>
        <div class="line10"></div>
        <!--/导航栏-->

        <!--内容-->
        <div id="floatHead" class="content-tab-wrap">
            <div class="content-tab">
                <div class="content-tab-ul-wrap">
                    <ul>
                        <li><a class="selected" href="javascript:;">栏目权限配置</a></li>
                    </ul>
                </div>
            </div>
        </div>

        <div class="tab-content">
            <dl>
                <dt>权限配置</dt>
                <dd>
                    <div class="ModuleTree" id="ModuleTree">
                        <ul id="Module_List" class="ztree"></ul>
                    </div>
                </dd>
                <dt></dt>
                <dd>
                    <input id="btnCheckAll" type="button" value="全选" class="btn violet min" />
                    <input id="btnCancelAll" type="button" value="全不选" class="btn violet min" />
                </dd>
            </dl>
        </div>
        <!--/内容-->

        <!--工具栏-->
        <div class="page-footer">
            <div class="btn-wrap">
                <asp:Button ID="btnSubmit" runat="server" Text="提交保存" CssClass="btn" OnClientClick="return CheckSave();" OnClick="btnSubmit_Click" />
                <input name="btnReturn" type="button" value="返回上一页" class="btn yellow" onclick="javascript: history.back(-1);" />
            </div>
        </div>
        <!--/工具栏-->
        <asp:HiddenField ID="hid_UserId" runat="server" />
        <asp:HiddenField ID="hid_ModuleStr" runat="server" />
        <asp:HiddenField ID="hid_SiteIds" runat="server" />
    </form>

    <script type="text/javascript" src="../../scripts/jquery/jquery-1.11.2.min.js"></script>
    <script type="text/javascript" charset="utf-8" src="../js/laymain.js"></script>
    <script type="text/javascript" charset="utf-8" src="../js/common.js"></script>
    <script type="text/javascript" src="/scripts/zTree/jquery.ztree.core-3.5.min.js"></script>
    <script type="text/javascript" src="/scripts/zTree/jquery.ztree.excheck-3.5.min.js"></script>

    <script type="text/javascript">

        var setting = {
            check: { enable: true, chkboxType: { "Y": "ps", "N": "s" } },
            data: { simpleData: { enable: true } },
            view: { dblClickExpand: false, expandSpeed: "fast" },
            callback: {
                onClick: onClick
            }
        };

        function onClick(e, treeId, treeNode) {
            var zTree = $.fn.zTree.getZTreeObj("Module_List");
            zTree.expandNode(treeNode);
        }


        function checkNode(e) {
            var type = e.data.type;
            var zTree = $.fn.zTree.getZTreeObj("Module_List"), nodes = zTree.getSelectedNodes();

            if (type == "checkAllTrue") {
                zTree.checkAllNodes(true);
            }
            else if (type == "checkAllFalse") {
                zTree.checkAllNodes(false);
            }
        }

        //初始化加载节点
        var zNodes;
        function Inint() {
            $.ajax({
                url: "/admin/ajax/authority_config.ashx?Action=GetColumnList",
                type: "get",
                dataType: "json",
                cache: false,
                async: false,
                data: { "UserId": $("#hid_UserId").val() },
                success: function (data) {
                    zNodes = data.dt;
                }
            });
        };

        //获取权限
        function GetAuthority() {
            $.ajax({
                url: "/admin/ajax/authority_config.ashx?Action=GetColumnAuthority",
                type: "get",
                dataType: "text",
                cache: false,
                async: false,
                data: { "user_id": $("#hid_UserId").val() },
                success: function (data) {
                    if (data != null) {
                        //系统功能
                        var zTree = $.fn.zTree.getZTreeObj("Module_List");
                        var nodes = zTree.getCheckedNodes(false);//zTree.getNodes(); 

                        var modules = data.split("|");
                        if (modules != "") {
                            for (var m = 0; m < modules.length; m++) {
                                if (modules[m] != "") {
                                    var ms = modules[m].split("&");
                                    for (var n = 0; n < nodes.length; n++) {
                                        //栏目
                                        if (ms[0] == nodes[n].site_id && ms[1] == nodes[n].channel_id && ms[2] == nodes[n].column_id) {
                                            zTree.checkNode(nodes[n], true, false);
                                            break;
                                        }
                                    }
                                }
                            }
                        }

                    }
                }
            });
        }



        //保存栏目权限
        function CheckSave() {
            $(this).val("正在保存……");
            $(this).attr("disabled");
            $("#hid_ModuleStr").val("");

            //系统功能
            var zTree = $.fn.zTree.getZTreeObj("Module_List");
            var selectedNodes = zTree.getCheckedNodes(true);
            var ModuleStr = "";
            if (selectedNodes.length > 0) {
                for (var i = 0; i < selectedNodes.length; i++) {
                    //ModuleStr += selectedNodes[i].site_id + "&" + selectedNodes[i].channel_id + "&" + selectedNodes[i].column_id + "|";
                    if (selectedNodes[i].column_id > 0)
                        ModuleStr += selectedNodes[i].column_id + ",";
                }
            }
            $("#hid_ModuleStr").val(ModuleStr);

            return true;

        };

        $(function () {
            Inint();
            $.fn.zTree.init($("#Module_List"), setting, zNodes);

            $("#btnCheckAll").bind("click", { type: "checkAllTrue" }, checkNode);
            $("#btnCancelAll").bind("click", { type: "checkAllFalse" }, checkNode);
             
            //获取权限
            if ($("#hid_UserId").val() != "") {
                GetAuthority();
            }
        });
    </script>
</body>
</html>
