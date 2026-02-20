<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="role_edit.aspx.cs" Inherits="XYcms.Web.admin.manager.role_edit" ValidateRequest="false" %>

<%@ Import Namespace="XYcms.Common" %>

<!DOCTYPE html>
<html>
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="width=device-width,minimum-scale=1.0,maximum-scale=1.0,initial-scale=1.0,user-scalable=no" />
    <meta name="apple-mobile-web-app-capable" content="yes" />
    <title>编辑角色</title>
    <link href="../../scripts/artdialog/ui-dialog.css" rel="stylesheet" type="text/css" />
    <link href="../skin/default/style.css" rel="stylesheet" type="text/css" />
    <link href="/scripts/zTree/zTreeStyle.css" rel="stylesheet" />

    <%-- <script type="text/javascript">
        $(function () {
            //初始化表单验证
            $("#form1").initValidform();
            //是否启用权限
            if ($("#ddlRoleType").find("option:selected").attr("value") == 1) {
                $(".border-table").find("input[type='checkbox']").prop("disabled", true);
            }
            $("#ddlRoleType").change(function () {
                if ($(this).find("option:selected").attr("value") == 1) {
                    $(".border-table").find("input[type='checkbox']").prop("checked", false);
                    $(".border-table").find("input[type='checkbox']").prop("disabled", true);
                } else {
                    $(".border-table").find("input[type='checkbox']").prop("disabled", false);
                }
            });
            //权限全选
            $("input[name='checkAll']").click(function () {
                if ($(this).prop("checked") == true) {
                    $(this).parent().siblings("td").find("input[type='checkbox']").prop("checked", true);
                } else {
                    $(this).parent().siblings("td").find("input[type='checkbox']").prop("checked", false);
                }
            });
        });
    </script>--%>
</head>

<body class="mainbody">
    <form id="form1" runat="server">
        <!--导航栏-->
        <div class="location">
            <a href="role_list.aspx" class="back"><i></i><span>返回列表页</span></a>
            <a href="../center.aspx" class="home"><i></i><span>首页</span></a>
            <i class="arrow"></i>
            <a href="manager_list.aspx"><span>管理员</span></a>
            <i class="arrow"></i>
            <a href="role_list.aspx"><span>管理角色</span></a>
            <i class="arrow"></i>
            <span>编辑角色</span>
        </div>
        <div class="line10"></div>
        <!--/导航栏-->

        <!--内容-->
        <div id="floatHead" class="content-tab-wrap">
            <div class="content-tab">
                <div class="content-tab-ul-wrap">
                    <ul>
                        <li><a class="selected" href="javascript:;">编辑角色信息</a></li>
                    </ul>
                </div>
            </div>
        </div>

        <div class="tab-content">
            <dl>
                <dt>角色类型</dt>
                <dd>
                    <div class="rule-single-select">
                        <asp:DropDownList ID="ddlRoleType" runat="server" datatype="*" errormsg="请选择角色类型！" sucmsg=" "></asp:DropDownList>
                        <span class="require">*</span>
                    </div>
                </dd>
            </dl>
            <dl>
                <dt>角色名称</dt>
                <dd>
                    <asp:TextBox ID="txtRoleName" runat="server" CssClass="input normal" datatype="*1-100" sucmsg=" "></asp:TextBox>
                    <span class="Validform_checktip"><span class="require">*</span>角色中文名称，100字符内</span></dd>
            </dl>
            <dl>
                <dt>角色别名</dt>
                <dd>
                    <asp:TextBox ID="txtCallIndex" runat="server" CssClass="input normal" datatype="*1-100" sucmsg=" " onfocus="GetPinyin('#txtRoleName','#txtCallIndex',1)"></asp:TextBox>
                    <span class="Validform_checktip"><span class="require">*</span>角色别名，50字符内</span></dd>
            </dl>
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
            <%--<dl>
                <dt>管理权限</dt>
                <dd>
                    <table border="0" cellspacing="0" cellpadding="0" class="border-table" width="98%">
                        <thead>
                            <tr>
                                <th width="30%">导航名称</th>
                                <th>权限分配</th>
                                <th width="10%">全选</th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptList" runat="server" OnItemDataBound="rptList_ItemDataBound">
                                <ItemTemplate>
                                    <tr>
                                        <td style="white-space: nowrap; word-break: break-all; overflow: hidden;">
                                            <asp:HiddenField ID="hidName" Value='<%#Eval("name") %>' runat="server" />
                                            <asp:HiddenField ID="hidActionType" Value='<%#Eval("action_type") %>' runat="server" />
                                            <asp:HiddenField ID="hidLayer" Value='<%#Eval("class_layer") %>' runat="server" />
                                            <asp:Literal ID="LitFirst" runat="server"></asp:Literal>
                                            <%#Eval("title")%>
                                        </td>
                                        <td>
                                            <asp:CheckBoxList ID="cblActionType" runat="server" RepeatDirection="Horizontal" RepeatLayout="Flow" CssClass="cbllist"></asp:CheckBoxList>
                                        </td>
                                        <td align="center">
                                            <input name="checkAll" type="checkbox" /></td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                </dd>
            </dl>--%>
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
        
        <asp:HiddenField ID="hid_SiteIds" runat="server" />
        <asp:HiddenField ID="hid_RoleId" runat="server" />
        <asp:HiddenField ID="hid_ModuleStr" runat="server" />
    </form>


    <script type="text/javascript" src="../../scripts/jquery/jquery-1.11.2.min.js"></script>
    <script type="text/javascript" src="../../scripts/jquery/Validform_v5.3.2_min.js"></script>

    <script type="text/javascript" src="../../scripts/artdialog/dialog-plus-min.js"></script>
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
                url: "/admin/ajax/authority_config.ashx?Action=GetModuleList",
                type: "get",
                dataType: "json",
                cache: false,
                async: false,
                data: { "UserSiteIds": $("#hid_SiteIds").val() },
                success: function (data) {
                    zNodes = data.dt;
                }
            });
        };

        //获取权限
        function GetAuthority() {
            $.ajax({
                url: "/admin/ajax/authority_config.ashx?Action=GetAuthority",
                type: "get",
                dataType: "text",
                cache: false,
                async: false,
                data: { "role_id": $("#hid_RoleId").val(), "Type": "role" },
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
                                        if (ms[0] == nodes[n].index_name && ms[1] == nodes[n].action_type) {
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



        //保存权限
        function CheckSave() {
            $(this).val("正在保存……");
            $(this).attr("disabled");
            $("#hid_ModuleStr").val("");

            //系统功能
            var zTree = $.fn.zTree.getZTreeObj("Module_List");
            var selectedNodes = zTree.getCheckedNodes(true);
            var ModuleStr = "";
            var temp = "";
            if (selectedNodes.length > 0) {
                for (var i = 0; i < selectedNodes.length; i++) {
                    temp += selectedNodes[i].name + "&";
                    ModuleStr += selectedNodes[i].index_name + "&" + selectedNodes[i].action_type + "&" + selectedNodes[i].channel_id + "&" + selectedNodes[i].site_id + "&" + selectedNodes[i].site_path + "$";
                }
            }
            $("#hid_ModuleStr").val(ModuleStr);
            //alert(temp);
            return true;

        };

        $(function () {

            //初始化表单验证
            $("#form1").initValidform();

            Inint();
            $.fn.zTree.init($("#Module_List"), setting, zNodes);

            $("#btnCheckAll").bind("click", { type: "checkAllTrue" }, checkNode);
            $("#btnCancelAll").bind("click", { type: "checkAllFalse" }, checkNode);

            var zTree = $.fn.zTree.getZTreeObj("Module_List");
            //获取权限
            if ($("#hid_RoleId").val() != "") {
                if ($("#ddlRoleType").val() == "1")
                    zTree.checkAllNodes(true);
                else {
                    zTree.checkAllNodes(false);
                    GetAuthority();
                }
            }

            $("#ddlRoleType").change(function () {
                //超级管理员，则全选
                if ($(this).val() == "1")
                    zTree.checkAllNodes(true);
                else {
                    zTree.checkAllNodes(false);
                    GetAuthority();
                }
            });
        });
    </script>
</body>
</html>
