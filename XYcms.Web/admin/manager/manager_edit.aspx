<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="manager_edit.aspx.cs" Inherits="XYcms.Web.admin.manager.manager_edit" ValidateRequest="false" %>

<%@ Import Namespace="XYcms.Common" %>

<!DOCTYPE html>
<html>
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="width=device-width,minimum-scale=1.0,maximum-scale=1.0,initial-scale=1.0,user-scalable=no" />
    <meta name="apple-mobile-web-app-capable" content="yes" />
    <title>编辑管理员</title>
    <link href="../../scripts/artdialog/ui-dialog.css" rel="stylesheet" type="text/css" />
    <link href="../skin/default/style.css" rel="stylesheet" type="text/css" />
    <link href="/scripts/zTree/zTreeStyle.css" rel="stylesheet" />
    <style type="text/css">
        .menuContent ul.ztree { margin-top: 10px; border: 1px solid #617775; background: #f0f6e4; width: 220px; height: 360px; overflow-y: scroll; overflow-x: auto; }

        /* 验证密码强度 CSS开始 */
        .tbl-txt { font-size: 14px; }
            .tbl-txt input { padding: 0 5px; height: 22px; line-height: 22px; margin-bottom: 6px; }
        .pw-strength { clear: both; position: relative; top: 8px; width: 180px; }
        .pw-bar { background: url(/admin/skin/default/pwd/pwd-1.png) no-repeat; position: relative; top: 1px; height: 14px; overflow: hidden; width: 179px; }
        .pw-bar-on { background: url(/admin/skin/default/pwd/pwd-2.png) no-repeat; width: 0px; height: 14px; position: absolute; top: 1px; left: 2px; transition: width .5s ease-in; -moz-transition: width .5s ease-in; -webkit-transition: width .5s ease-in; -o-transition: width .5s ease-in; }
        .pw-weak .pw-defule { width: 0px; }
        .pw-weak .pw-bar-on { width: 60px; }
        .pw-medium .pw-bar-on { width: 120px; }
        .pw-strong .pw-bar-on { width: 179px; }
        .pw-txt { padding-top: 2px; width: 180px; overflow: hidden; }
            .pw-txt span { color: #707070; float: left; font-size: 12px; text-align: center; width: 58px; }
        /* 验证密码强度 CSS结束 */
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
            <span>编辑管理员</span>
        </div>
        <div class="line10"></div>
        <!--/导航栏-->

        <!--内容-->
        <div id="floatHead" class="content-tab-wrap">
            <div class="content-tab">
                <div class="content-tab-ul-wrap">
                    <ul>
                        <li><a class="selected" href="javascript:;">管理员信息</a></li>
                        <li><a href="javascript:;">权限配置</a></li>
                    </ul>
                </div>
            </div>
        </div>

        <div class="tab-content">
            <dl>
                <dt>管理角色</dt>
                <dd>
                    <div class="rule-single-select">
                        <asp:DropDownList ID="ddlRoleId" runat="server" datatype="*" errormsg="请选择管理员角色" sucmsg=" "></asp:DropDownList>
                        <span class="require">*</span>
                    </div>
                </dd>
            </dl>
            <dl>
                <dt>是否启用</dt>
                <dd>
                    <div class="rule-single-checkbox">
                        <asp:CheckBox ID="cbIsLock" runat="server" Checked="True" />
                    </div>
                    <span class="Validform_checktip">*不启用则无法使用该账户登录</span>
                </dd>
            </dl>
            <dl>
                <dt>用户名</dt>
                <dd>
                    <asp:TextBox ID="txtUserName" runat="server" CssClass="input normal" datatype="/^[a-zA-Z0-9\-\_]{2,50}$/" sucmsg=" " ajaxurl="../../tools/admin_ajax.ashx?action=manager_validate"></asp:TextBox>
                    <span class="Validform_checktip"><span class="require">*</span>字母、下划线，不可修改</span></dd>
            </dl>
            <dl>
                <dt>登录密码</dt>
                <dd>
                    <asp:TextBox ID="txtPassword" runat="server" CssClass="input normal" TextMode="Password" datatype="*6-20" nullmsg="请设置密码" errormsg="密码范围在6-20位之间" sucmsg=" "></asp:TextBox>
                    <span class="Validform_checktip"><span class="require">*</span></span></dd>
            </dl>
            <dl>
                <dt></dt>
                <dd id="level" class="pw-strength">
                    <div class="pw-bar"></div>
                    <div class="pw-bar-on"></div>
                    <div class="pw-txt">
                        <span>弱</span>
                        <span>中</span>
                        <span>强</span>
                    </div>
                </dd>
            </dl>
            <dl>
                <dt>确认密码</dt>
                <dd>
                    <asp:TextBox ID="txtPassword1" runat="server" CssClass="input normal" TextMode="Password" datatype="*" recheck="txtPassword" nullmsg="请再输入一次密码" errormsg="两次输入的密码不一致" sucmsg=" "></asp:TextBox>
                    <span class="Validform_checktip"><span class="require">*</span></span></dd>
            </dl>
            <dl>
                <dt>姓名</dt>
                <dd>
                    <asp:TextBox ID="txtRealName" runat="server" CssClass="input normal"></asp:TextBox></dd>
            </dl>
            <dl>
                <dt>电话</dt>
                <dd>
                    <asp:TextBox ID="txtTelephone" runat="server" CssClass="input normal"></asp:TextBox></dd>
            </dl>
            <dl>
                <dt>邮箱</dt>
                <dd>
                    <asp:TextBox ID="txtEmail" runat="server" CssClass="input normal"></asp:TextBox></dd>
            </dl>
        </div>

        <div class="tab-content" style="display: none;">
            <dl>
                <dt>所属站点</dt>
                <dd style="position: inherit;">
                    <%--<div class="rule-single-select">
                        <asp:DropDownList ID="ddlSites" runat="server" errormsg="" sucmsg=" "></asp:DropDownList>
                    </div>--%>
                    <textarea id="citySel" readonly style="width: 300px; border: 1px solid #eee;" onclick="showMenu();" rows="2"></textarea>
                    <div id="menuContent" class="menuContent" style="display: none; position: absolute; float: left; z-index: 999;">
                        <ul id="treeSites" class="ztree" style="margin-top: 0; width: 180px; height: 300px;"></ul>
                    </div>
                </dd>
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
        </div>
        <!--/内容-->

        <!--工具栏-->
        <div class="page-footer">
            <div class="btn-wrap">
                <asp:Button ID="btnSubmit" runat="server" Text="提交保存" CssClass="btn" OnClientClick="return CheckSave();" OnClick="btnSubmit_Click" />
                <input name="btnReturn" type="button" value="返回上一页" class="btn yellow" onclick="javascript: history.back(-1);" />
                <input id="btnPwdStrength" type="hidden" value="true" />
            </div>
        </div>
        <!--/工具栏-->
        <asp:HiddenField ID="hid_UserId" runat="server" />
        <asp:HiddenField ID="hid_RoleId" runat="server" />
        <asp:HiddenField ID="hid_ModuleStr" runat="server" />
        <asp:HiddenField ID="hid_SiteIds" runat="server" />
    </form>

    <script type="text/javascript" src="../../scripts/jquery/jquery-1.11.2.min.js"></script>
    <script type="text/javascript" src="../../scripts/jquery/Validform_v5.3.2_min.js"></script>

    <script type="text/javascript" src="../../scripts/artdialog/dialog-plus-min.js"></script>
    <script type="text/javascript" charset="utf-8" src="../js/laymain.js"></script>
    <script type="text/javascript" charset="utf-8" src="../js/common.js"></script>
    <script type="text/javascript" src="/scripts/zTree/jquery.ztree.core-3.5.min.js"></script>
    <script type="text/javascript" src="/scripts/zTree/jquery.ztree.excheck-3.5.min.js"></script>


    <script type="text/javascript">
        var setting1 = {
            check: {
                enable: true,
                chkboxType: { "Y": "", "N": "" }
            },
            view: {
                dblClickExpand: false
            },
            data: {
                simpleData: {
                    enable: true
                }
            },
            callback: {
                beforeClick: beforeClick,
                onCheck: onCheck
            }
        };

        var zNodes1;
        function Inint1() {
            $.ajax({
                url: "/tools/admin_ajax.ashx?Action=get_site_list",
                type: "get",
                dataType: "json",
                cache: false,
                async: false,
                data: { "UserSiteIds": $("#hid_SiteIds").val() },
                success: function (data) {
                    zNodes1 = data.dt;
                }
            });
        };

        function beforeClick(treeId, treeNode) {
            var zTree = $.fn.zTree.getZTreeObj("treeSites");
            zTree.checkNode(treeNode, !treeNode.checked, null, true);
            return false;
        }

        //选择站点后的回调事件
        function onCheck(e, treeId, treeNode) {
            var zTree = $.fn.zTree.getZTreeObj("treeSites"),
			nodes = zTree.getCheckedNodes(true),
			v = "",
			ids = "";

            for (var i = 0, l = nodes.length; i < l; i++) {
                v += nodes[i].name + ",";
                ids += nodes[i].id + ",";
            }
            if (v.length > 0) v = v.substring(0, v.length - 1);
            var cityObj = $("#citySel");
            cityObj.html(v);
            //赋值给隐藏控件
            $("#hid_SiteIds").val(ids);

        }

        function showMenu() {
            var cityObj = $("#citySel");
            var cityOffset = $("#citySel").offset();
            $("#menuContent").css({ left: cityOffset.left + "px", top: cityOffset.top + cityObj.outerHeight() + "px" }).slideDown("fast");

            $("body").bind("mousedown", onBodyDown);
        }
        function hideMenu() {
            $("#menuContent").fadeOut("fast");
            $("body").unbind("mousedown", onBodyDown);

            //重新加载
            Inint();
            $.fn.zTree.init($("#Module_List"), setting, zNodes);
            GetAuthority();
        }
        function onBodyDown(event) {
            if (!(event.target.id == "menuBtn" || event.target.id == "citySel" || event.target.id == "menuContent" || $(event.target).parents("#menuContent").length > 0)) {
                hideMenu();
            }
        }
        $(function () {
            Inint1();
            $.fn.zTree.init($("#treeSites"), setting1, zNodes1);

            //判断哪些站点是已有权限，自动勾上
            var zTree1 = $.fn.zTree.getZTreeObj("treeSites");
            var nodes1 = zTree1.getCheckedNodes(false);//zTree.getNodes(); 

            var _siteIds = $("#hid_SiteIds").val().split(",");
            if (_siteIds != "") {
                for (var m = 0; m < _siteIds.length; m++) {
                    if (_siteIds[m] != "") {
                        for (var n = 0; n < nodes1.length; n++) {
                            if (_siteIds[m] == nodes1[n].id) {
                                zTree1.checkNode(nodes1[n], true, false);

                                //显示所属站点名称
                                var _names = $("#citySel").html();
                                if (_names != "")
                                    $("#citySel").html(_names + "," + nodes1[n].name);
                                else
                                    $("#citySel").html(nodes1[n].name);
                                break;
                            }
                        }
                    }
                }
            }

            //验证密码强度
            $('#txtPassword').keyup(function () {
                //密码强度是否合格
                var _pwdStrength = false;

                var strongRegex = new RegExp("^(?=.{7,})(((?=.*[A-Z])|(?=.*[a-z]))(?=.*[0-9])(?=.*\\W)).*$", "g");
                var mediumRegex = new RegExp("^(?=.{7,})(((?=.*[A-Z])(?=.*\\W))|((?=.*[a-z])(?=.*\\W))|((?=.*[A-Z])(?=.*[0-9]))|((?=.*[a-z])(?=.*[0-9]))|((?=.*\\W)(?=.*[0-9]))).*$", "g");
                var enoughRegex = new RegExp("(?=.{6,}).*", "g");

                if (false == enoughRegex.test($(this).val())) {
                    $('#level').removeClass('pw-weak');
                    $('#level').removeClass('pw-medium');
                    $('#level').removeClass('pw-strong');
                    $('#level').addClass(' pw-defule');
                    //密码小于六位的时候，密码强度图片都为灰色 
                }
                else if (strongRegex.test($(this).val())) {
                    $('#level').removeClass('pw-weak');
                    $('#level').removeClass('pw-medium');
                    $('#level').removeClass('pw-strong');
                    $('#level').addClass(' pw-strong');
                    _pwdStrength = true;
                    //密码为七位及以上并且大小写字母、数字、特殊字符三项都包括,强度最强 
                }
                else if (mediumRegex.test($(this).val())) {
                    $('#level').removeClass('pw-weak');
                    $('#level').removeClass('pw-medium');
                    $('#level').removeClass('pw-strong');
                    $('#level').addClass(' pw-medium');
                    _pwdStrength = true;
                    //密码为七位及以上并且大小写字母、数字、特殊字符三项中有两项，强度是中等 
                }
                else {
                    $('#level').removeClass('pw-weak');
                    $('#level').removeClass('pw-medium');
                    $('#level').removeClass('pw-strong');
                    $('#level').addClass('pw-weak');
                    //如果密码为6为及以下，就算字母、数字、特殊字符三项都包括，强度也是弱的 
                }
                $("#btnPwdStrength").val(_pwdStrength);
                return true;
            });

        });
    </script>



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
                data: { "user_id": $("#hid_UserId").val(), "Type": "user" },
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

            //密码强度检查
            if ($("#btnPwdStrength").val()=="false")
            {
                jsdialog("密码强度弱，请重新输入密码");
                return false;
            }


            //系统功能
            var zTree = $.fn.zTree.getZTreeObj("Module_List");
            var selectedNodes = zTree.getCheckedNodes(true);
            var ModuleStr = "";
            if (selectedNodes.length > 0) {
                for (var i = 0; i < selectedNodes.length; i++) {
                    ModuleStr += selectedNodes[i].index_name + "&" + selectedNodes[i].action_type + "&" + selectedNodes[i].channel_id + "&" + selectedNodes[i].site_id + "&" + selectedNodes[i].site_path + "$";
                }
            }
            $("#hid_ModuleStr").val(ModuleStr);

            return true;

        };

        $(function () {

            //初始化表单验证
            $("#form1").initValidform();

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
