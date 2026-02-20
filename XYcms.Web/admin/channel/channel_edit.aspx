<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="channel_edit.aspx.cs" Inherits="XYcms.Web.admin.channel.channel_edit" ValidateRequest="false" %>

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

            $("#form1").validate({
                rules: {
                    //ddlSites1: "required",
                    txtTitle: { required: true, minlength: 2, maxlength: 100 },
                    txtName: { required: true, minlength: 2, remote: { url: "/tools/admin_ajax.ashx?action=channel_name_validate", type: "post", dataType: "text", data: { param: function () { return $("#txtName").val(); }, site_id: function () { return $("#ddlSites").val(); }, old_channel_name: function () { return $("#hid_old_channel_name").val(); } } } },
                    txtSortId: { required: true, digits: true }
                },
                messages: { txtName: { remote: "该调用名不可用或已被占用，请更换！" } },
                onkeyup: false,
                success: "valid",
                submitHandler: function (form) { form.submit(); } //提交表单, 需要使用form.submit()而不要使用$(form).submit()
            });


            //添加按钮(点击绑定)
            $("#itemAddButton").click(function () {
                showChannelDialog();
            });
            //关联规格相关字段
            var objMarketPrice;
            var objSellPrice;
            var objStockQuantity; //声明对象
            $("#cblAttributeField input").each(function () {
                var fieldArr = $(this).val().split(',');
                var fieldIndex = $("#cblAttributeField input").index($(this));
                if (fieldArr[0] == 'market_price') {
                    objMarketPrice = $("#cblAttributeField").siblings("ul").children("li").eq(fieldIndex).children("a");
                }
                if (fieldArr[0] == 'sell_price') {
                    objSellPrice = $("#cblAttributeField").siblings("ul").children("li").eq(fieldIndex).children("a");
                }
                if (fieldArr[0] == 'stock_quantity') {
                    objStockQuantity = $("#cblAttributeField").siblings("ul").children("li").eq(fieldIndex).children("a");
                }
            });
            $("#cbIsSpec").on("click", function () {
                if ($(this).prop("checked") == true) {
                    if (!objMarketPrice.parent().hasClass("selected")) {
                        objMarketPrice.trigger("click");
                    }
                    if (!objSellPrice.parent().hasClass("selected")) {
                        objSellPrice.trigger("click");
                    }
                    if (!objStockQuantity.parent().hasClass("selected")) {
                        objStockQuantity.trigger("click");
                    }
                }
            });
            objMarketPrice.on("click", function () {
                if (!$(this).parent().hasClass("selected") && $("#cbIsSpec").prop("checked") == true) {
                    $("#cbIsSpec").trigger("click");
                }
            });
            objSellPrice.on("click", function () {
                if (!$(this).parent().hasClass("selected") && $("#cbIsSpec").prop("checked") == true) {
                    $("#cbIsSpec").trigger("click");
                }
            });
            objStockQuantity.on("click", function () {
                if (!$(this).parent().hasClass("selected") && $("#cbIsSpec").prop("checked") == true) {
                    $("#cbIsSpec").trigger("click");
                }
            });


            //$("#txtName").focusout(function () {
            //    if ($(this).attr("ajaxurl") == undefined) {
            //        return false;
            //    }
            //})

            //一键生成URL重写表达式
            $("#itemGenerate").click(function () {
                //频道调用名
                var _siteId = $("#ddlSites").val();
                var _name = $("#txtName").val();
                if (_siteId == undefined || _siteId == "") {
                    jsprint("请选择所属站点！");
                    return false;
                }
                if (_name == undefined || _name == "") {
                    jsprint("调用名称不能为空！");
                    return false;
                }

                //创建TR
                $("#item_box").append(getTrHtml());
                setNavRow_channel($("#item_box tr:last"), _name);

                //创建TR
                $("#item_box").append(getTrHtml());
                setNavRow_list($("#item_box tr:last"), _name);

                //创建TR
                $("#item_box").append(getTrHtml());
                setNavRow_detail($("#item_box tr:last"), _name);
            })

            //频道首页URL重写表达式
            function setNavRow_channel(obj, _name) {
                //频道首页
                var url_rewrite;
                url_rewrite = _name + ".aspx," + _name + ".aspx,";
                $(obj).find("input[name='item_rewrite']").val(url_rewrite);
                //页面类型
                $(obj).find("input[name='item_type']").val("channel");
                $(obj).find(".item_type").html("频道首页");
                //URL名称
                $(obj).find("input[name='item_name']").val(_name);
                $(obj).find(".item_name").html(_name);
                //生成文件名
                $(obj).find("input[name='item_page']").val(_name + ".aspx");
                $(obj).find(".item_page").html(_name + ".aspx");
                //模板文件名
                $(obj).find("input[name='item_templet']").val(_name + ".html");
                $(obj).find(".item_templet").html(_name + ".html");
                //分页大小
                $(obj).find("input[name='item_pagesize']").val("");
                $(obj).find(".item_pagesize").html("-");
            }


            //列表页URL重写表达式
            function setNavRow_list(obj, _name) {
                //列表页
                var url_rewrite;
                url_rewrite = _name + "/{0}.aspx," + _name + "/(\\d+).aspx,category_id=$1&" + _name + "/{0}/{1}.aspx," + _name + "/(\\d+)/(\\d+).aspx,category_id=$1^page=$2&" + _name + "/{0}.aspx," + _name + "/(\\w+).aspx,call_index=$1&" + _name + "/{0}/{1}.aspx," + _name + "/(\\w+)/(\\d+).aspx,call_index=$1^page=$2";
                $(obj).find("input[name='item_rewrite']").val(url_rewrite);
                //页面类型
                $(obj).find("input[name='item_type']").val("list");
                $(obj).find(".item_type").html("列表页");
                //URL名称
                $(obj).find("input[name='item_name']").val(_name + "_list");
                $(obj).find(".item_name").html(_name + "_list");
                //生成文件名
                $(obj).find("input[name='item_page']").val(_name + "_list.aspx");
                $(obj).find(".item_page").html(_name + "_list.aspx");
                //模板文件名
                $(obj).find("input[name='item_templet']").val(_name + "_list.html");
                $(obj).find(".item_templet").html(_name + "_list.html");
                //分页大小
                $(obj).find("input[name='item_pagesize']").val("20");
                $(obj).find(".item_pagesize").html("20");
            }


            //详细页URL重写表达式
            function setNavRow_detail(obj, _name) {
                //详细页
                var url_rewrite;
                url_rewrite = _name + "/show-{0}.aspx," + _name + "/show-(\\d+).aspx,id=$1&content/{0}.aspx,content/(\w+).aspx,call_index=$1";
                $(obj).find("input[name='item_rewrite']").val(url_rewrite);
                //页面类型
                $(obj).find("input[name='item_type']").val("detail");
                $(obj).find(".item_type").html("详细页");
                //URL名称
                $(obj).find("input[name='item_name']").val(_name + "_show");
                $(obj).find(".item_name").html(_name + "_show");
                //生成文件名
                $(obj).find("input[name='item_page']").val(_name + "_show.aspx");
                $(obj).find(".item_page").html(_name + "_show.aspx");
                //模板文件名
                $(obj).find("input[name='item_templet']").val(_name + "_show.html");
                $(obj).find(".item_templet").html(_name + "_show.html");
                //分页大小
                $(obj).find("input[name='item_pagesize']").val("0");
                $(obj).find(".item_pagesize").html("-");
            }

            //设置页面表格行内容
            function getTrHtml() {
                var navRow = '<tr class="td_c">'
                + '<td><input type="hidden" name="item_rewrite" /><input type="hidden" name="item_type" /><span class="item_type"></span></td>'
                + '<td><input type="hidden" name="item_name" /><span class="item_name"></span></td>'
                + '<td><input type="hidden" name="item_page" /><span class="item_page"></span></td>'
                + '<td><input type="hidden" name="item_templet" /><span class="item_templet"></span></td>'
                + '<td><input type="hidden" name="item_pagesize" /><span class="item_pagesize"></span></td>'
                + '<td><a title="编辑" class="img-btn edit operator" onclick="showChannelDialog(this);">编辑</a> '
                + '<a title="删除" class="img-btn del operator" onclick="delItemTr(this);">删除</a></td>'
                + '</tr>';
                return navRow;
            }




            //获取拼音
            //$("#txtTitle").blur(function () {
            //    $.get("/admin/ajax/GetPinYin.ashx", "chars=" + $(this).val().trim(), function (msg) {
            //        $("#txtName").val(msg);
            //    })
            //})
            $("#txtName").focus(function () {
                $.get("/admin/ajax/GetPinYin.ashx", "chars=" + encodeURIComponent($("#txtTitle").val().trim()), function (msg) {
                    $("#txtName").val(msg);
                })
            })

        });

        //创建窗口
        function showChannelDialog(obj) {
            var objNum = arguments.length;
            var d = top.dialog({
                id: 'dialogChannel',
                title: 'URL配置信息',
                url: 'dialog/dialog_channel.aspx?site_id=' + $("#ddlSites").val()
            }).showModal();
            //检查是否修改状态
            if (objNum == 1) {
                d.data = obj;  // 给窗体传入对象
            }
        }

        //删除一行
        function delItemTr(obj) {
            top.dialog({
                title: '提示',
                content: '您确定要删除这个页面吗？',
                okValue: '确定',
                ok: function () {
                    $(obj).parent().parent().remove(); //删除节点
                },
                cancelValue: '取消',
                cancel: function () { }
            }).showModal();
        }

    </script>
</head>

<body class="mainbody">
    <form id="form1" runat="server">
        <!--导航栏-->
        <div class="location">
            <a href="channel_list.aspx" class="back"><i></i><span>返回列表页</span></a>
            <a href="../center.aspx" class="home"><i></i><span>首页</span></a>
            <i class="arrow"></i>
            <a href="channel_list.aspx"><span>频道管理</span></a>
            <i class="arrow"></i>
            <span>编辑频道</span>
        </div>
        <div class="line10"></div>
        <!--/导航栏-->

        <!--内容-->
        <div id="floatHead" class="content-tab-wrap">
            <div class="content-tab">
                <div class="content-tab-ul-wrap">
                    <ul>
                        <li><a class="selected" href="javascript:;">基本信息</a></li>
                        <li><a href="javascript:;">URL配置</a></li>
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
                <dt>频道标题</dt>
                <dd>
                    <asp:TextBox ID="txtTitle" runat="server" CssClass="input normal" datatype="*2-100" sucmsg=" "></asp:TextBox>
                    <span class="Validform_checktip"><span class="require">*</span>标题备注，允许中文。</span></dd>
            </dl>
            <dl>
                <dt>调用名称</dt>
                <dd>
                    <asp:TextBox ID="txtName" runat="server" CssClass="input normal" datatype="/^[a-zA-Z0-9\-\_]{2,50}$/" errormsg="请填写正确的名称！" sucmsg=" "></asp:TextBox>
                    <asp:HiddenField ID="hid_old_channel_name" runat="server" />
                    <span class="Validform_checktip"><span class="require">*</span>调用名称，只允许使用英文、数字或下划线。</span>
                </dd>
            </dl>
            <dl>
                <dt>开启相册</dt>
                <dd>
                    <div class="rule-single-checkbox">
                        <asp:CheckBox ID="cbIsAlbums" runat="server" />
                    </div>
                    <span class="Validform_checktip">开启相册功能后可上传多张图片</span>
                </dd>
            </dl>
            <dl>
                <dt>开启附件</dt>
                <dd>
                    <div class="rule-single-checkbox">
                        <asp:CheckBox ID="cbIsAttach" runat="server" />
                    </div>
                    <span class="Validform_checktip">开启附件功能后可上传多个附件。</span>
                </dd>
            </dl>
            <%--<dl>
                <dt>会员组价格</dt>
                <dd>
                    <div class="rule-single-checkbox">
                        <asp:CheckBox ID="cbIsSpec" runat="server" />
                    </div>
                    <span class="Validform_checktip">*开启会员组价格需选中市场价、销售价、库存三个扩展字段</span>
                </dd>
            </dl>--%>
            <dl>
                <dt>排序数字</dt>
                <dd>
                    <asp:TextBox ID="txtSortId" runat="server" CssClass="input small" datatype="n" sucmsg=" ">99</asp:TextBox>
                    <span class="Validform_checktip">数字，越小越向前</span>
                </dd>
            </dl>
            <dl>
                <dt>选择字段</dt>
                <dd>
                    <div class="rule-multi-porp">
                        <asp:CheckBoxList ID="cblAttributeField" runat="server" RepeatDirection="Horizontal" RepeatLayout="Flow"></asp:CheckBoxList>
                    </div>
                </dd>
            </dl>
        </div>

        <div class="tab-content" style="display: none;">
            <dl>
                <dt>URL生成配置</dt>
                <dd><a id="itemAddButton" class="icon-btn add"><i></i><span>添加页面</span></a>
                    <a id="itemGenerate" class="icon-btn add"><i></i><span>一键生成</span></a></dd>
            </dl>
            <dl>
                <dt></dt>
                <dd>
                    <div class="table-container">
                        <table border="0" cellspacing="0" cellpadding="0" class="border-table" width="100%">
                            <thead>
                                <tr>
                                    <th width="12%">类型</th>
                                    <th width="16%">调用名称</th>
                                    <th width="25%">生成文件名</th>
                                    <th width="25%">模板文件名</th>
                                    <th width="12%">分页大小</th>
                                    <th width="10%">操作</th>
                                </tr>
                            </thead>
                            <tbody id="item_box">
                                <asp:Repeater ID="rptList" runat="server">
                                    <ItemTemplate>
                                        <tr class="td_c">
                                            <td>
                                                <input type="hidden" name="item_rewrite" value="<%#Eval("url_rewrite_str") %>" />
                                                <input type="hidden" name="item_type" value="<%#Eval("type")%>" />
                                                <span class="item_type"><%# CodeTable.GetPageTypeTxt(Eval("type").ToString())%></span>
                                            </td>
                                            <td>
                                                <input type="hidden" name="old_item_name" value="<%#Eval("name")%>" />
                                                <input type="hidden" name="item_name" value="<%#Eval("name")%>" />
                                                <span class="item_name"><%#Eval("name")%></span>
                                            </td>
                                            <td>
                                                <input type="hidden" name="item_page" value="<%#Eval("page")%>" />
                                                <span class="item_page"><%#Eval("page")%></span>
                                            </td>
                                            <td>
                                                <input type="hidden" name="item_templet" value="<%#Eval("templet")%>" />
                                                <span class="item_templet"><%#Eval("templet")%></span>
                                            </td>
                                            <td>
                                                <input type="hidden" name="item_pagesize" value="<%#Eval("pagesize")%>" />
                                                <span class="item_pagesize"><%#Eval("pagesize").ToString() != "0" ? Eval("pagesize") : "-"%></span>
                                            </td>
                                            <td>
                                                <a title="编辑" class="img-btn edit operator" onclick="showChannelDialog(this);">编辑</a>
                                                <a title="删除" class="img-btn del operator" onclick="delItemTr(this);">删除</a>
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </tbody>
                        </table>
                    </div>
                </dd>
            </dl>
        </div>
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
