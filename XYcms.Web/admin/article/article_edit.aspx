<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="article_edit.aspx.cs" Inherits="XYcms.Web.admin.article.article_edit" ValidateRequest="false" %>

<%@ Import Namespace="XYcms.Common" %>

<!DOCTYPE html>
<html>
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="width=device-width,minimum-scale=1.0,maximum-scale=1.0,initial-scale=1.0,user-scalable=no" />
    <meta name="apple-mobile-web-app-capable" content="yes" />
    <title>编辑内容</title>
    <link href="/scripts/artdialog/ui-dialog.css" rel="stylesheet" type="text/css" />
    <link href="/scripts/tag/jquery.tagsinput.min.css" rel="stylesheet" />
    <link href="../skin/default/style.css" rel="stylesheet" type="text/css" />

    <script type="text/javascript" charset="utf-8" src="../../scripts/jquery/jquery-1.11.2.min.js"></script>
    <script type="text/javascript" src="/scripts/jquery/jquery.validate.js"></script>
    <%--<script type="text/javascript" charset="utf-8" src="../../scripts/jquery/Validform_v5.3.2_min.js"></script>--%>
    <script type="text/javascript" charset="utf-8" src="../../scripts/datepicker/WdatePicker.js"></script>
    <script type="text/javascript" charset="utf-8" src="../../scripts/artdialog/dialog-plus-min.js"></script>
    <script type="text/javascript" charset="utf-8" src="../../scripts/webuploader/webuploader.min.js"></script>
    <script type="text/javascript" charset="utf-8" src="/kindeditor/kindeditor.min.js"></script>

    <script src="../../scripts/colpick/js/colpick.js" type="text/javascript"></script>
    <link href="../../scripts/colpick/css/colpick.css" type="text/css" rel="stylesheet" />
    <script type="text/javascript" charset="utf-8" src="../js/uploader.js"></script>
    <script type="text/javascript" charset="utf-8" src="../js/laymain.js"></script>
    <script type="text/javascript" charset="utf-8" src="../js/common.js"></script>
    <script type="text/javascript" charset="utf-8" src="/scripts/layer/layer.js"></script>
    <script type="text/javascript" charset="utf-8" src="/scripts/tag/jquery.tagsinput.min.js"></script>

    <script type="text/javascript">
        $(function () {
            //标签
            $("#txtTags").tagsInput({
                width: '360px'
            });

            //初始化表单验证
            //$("#form1").initValidform();

            // 调用名验证       
            jQuery.validator.addMethod("callIndexCheck", function (value, element) {
                return this.optional(element) || /^\s*$|^[a-zA-Z0-9\-\_]{2,50}$/.test(value);
            }, "类别的调用别名，只允许字母、数字、下划线，最多50个字符");

            // 价格验证       
            jQuery.validator.addMethod("priceCheck", function (value, element) {
                return this.optional(element) || /^(([1-9]{1}\d*)|([0]{1}))(\.(\d){1,2})?$/.test(value);
            }, "价格只允许字母、数字、下划线");

            // 积分验证       
            jQuery.validator.addMethod("pointCheck", function (value, element) {
                return this.optional(element) || /^-?\d+$/.test(value);
            }, "积分只允许字母、数字、下划线");



            $("#form1").validate({
                rules: {
                    //ddlCategoryId: "required",
                    txtTitle: { required: true, minlength: 2, maxlength: 100 },
                    txtSortId: "digits",
                    txtClick: "digits",
                    txtVoteUp: "digits",
                    txtVoteDown: "digits",
                    //txtAddTime: "required",

                    txtCallIndex: { callIndexCheck: true, minlength: 2, maxlength: 50, remote: { url: "/tools/admin_ajax.ashx?action=article_callIndex_validate", type: "post", dataType: "text", data: { param: function () { return $("#txtCallIndex").val(); }, site_id:<%=site_id%>, old_CallIndex: function () { return $("#hid_old_CallIndex").val(); } } } },

                    field_control_author: { maxlength: 50 },
                    field_control_goods_no: { maxlength: 100 },
                    field_control_stock_quantity: "digits",

                    field_control_market_price: { priceCheck: true },
                    field_control_sell_price: { priceCheck: true },
                    txtGroupPrice: { priceCheck: true },
                    field_control_point: { pointCheck: true },

                    txtZhaiyao: { maxlength: 255 },
                    txtSeoTitle: { maxlength: 100 },
                    txtSeoKeywords: { maxlength: 255 },
                    txtSeoDescription: { maxlength: 255 },

                },
                ignore: "",  //解决如果容器被隐藏无法验证，如果要忽略某些元素不验证，则：ignore: "元素名" 
                messages: { txtCallIndex: { remote: "该调用名不可用或已被占用，请更换！" } },
                onkeyup: false,
                success: "valid",
                submitHandler: function (form) { form.submit(); } //提交表单, 需要使用form.submit()而不要使用$(form).submit()
            });

            //计算用户组价格
            $("#field_control_sell_price").change(function () {
                var sprice = parseFloat($(this).val());
                if (sprice > 0) {
                    $(".groupprice").each(function () {
                        var num = parseFloat($(this).attr("discount")) * sprice / 100;
                        $(this).val(ForDight(num, 2));
                    });
                }
            });


            //初始化编辑器
            var editor = KindEditor.create('.editor', {
                width: '85%',
                height: '520px',
                resizeType: 1,
                uploadJson: '../../tools/upload_ajax.ashx?action=EditorFile&site_id=<%=this.site_id %>&IsWater=1',
                fileManagerJson: '../../tools/upload_ajax.ashx?action=ManagerFile&site_id=<%=this.site_id %>',
                allowFileManager: true, //默认false
                allowMediaSize: <%=Utils.FileSizeConvert(siteConfig.videosize, CodeTable.FileUnit.KB, CodeTable.FileUnit.MB) %>,         //限制媒体上传
                allowFileSize: <%=Utils.FileSizeConvert(siteConfig.attachsize, CodeTable.FileUnit.KB, CodeTable.FileUnit.MB) %>,             //限制文件上传
                allowImageSize: <%=Utils.FileSizeConvert(siteConfig.imgsize, CodeTable.FileUnit.KB, CodeTable.FileUnit.MB) %>,          //限制图片上传
                afterBlur: function () { this.sync(); },
                afterCreate: function () {
                    var editorObj = this;
                    var doc = editorObj.edit.doc;
                    $(doc.body).bind('paste', function (event) {
                        setTimeout(function () {
                            // 处理bug
                            var useless = $(doc.body).find(".__kindeditor_paste__");
                            if (useless) {
                                useless.removeAttr("style");
                                useless.removeClass("__kindeditor_paste__");
                            }
                            var imgs = $(doc.body).find("img");
                            $.each(imgs, function (index, item) {
                                // layer
                                layerindex = layer.load(1, {
                                    shade: [0.3, '#fff'],
                                    content: '转存中',
                                    success: function (layero) {
                                        layero.find('.layui-layer-content').css({
                                            'padding-top': '39px',
                                            'width': '120px',
                                            'margin-left': '-60px'
                                        });
                                    }
                                });
                                var _that = $(this);
                                var imgData = _that.attr("src");
								console.log(imgData)

                                if (imgData.indexOf("file://") > -1) {
                                    //word粘贴中的图片处理
                                    $.ajax({
                                        type: "POST",
                                        url: "/tools/upload_ajax.ashx?action=LocalFile&site_id=<%=this.site_id %>",
                                         data: { url: imgData },
                                         dataType: "text",
                                         async: false,//异步无法重置图片
                                         success: function (returnUrl) {
                                             // 重置图片
                                             _that.attr('src', returnUrl);
                                             _that.attr('data-ke-src', returnUrl);
                                             _that.attr('alt', '');
                                         },
                                         complete: function () {
                                             layer.close(layerindex);
                                         },
                                         error: function () {
                                             console.log("poste error")
                                         }
                                     });
                                } else if (imgData.indexOf("data:") > -1) {
                                    // 上传粘贴板中的截图到服务器，使用ajax上传文件需要使用FormData
                                    var form = document.imgForm;
                                    var formData = new FormData(form);

                                    //将base64编码解码，去掉data:image/png;base64,部分
                                    var bstr = atob(imgData.split(',')[1]);
                                    var n = bstr.length;
                                    var u8arr = new Uint8Array(n);
                                    while (n--) {
                                        u8arr[n] = bstr.charCodeAt(n);
                                    }
                                    var file = new File([u8arr], 'a.jpg', { type: 'image/jpg' })
                                    formData.append("file", file);

                                    //注意，ajax使用FormData上传文件时， $.ajax需要设置processData: false,contentType: false，否则会报错”无效调用“
                                    $.ajax({
                                        type: "POST",
                                        url: "/tools/upload_ajax.ashx?action=BlobFile&site_id=<%=this.site_id %>",
                                        data: formData,
                                        dataType: "text",
                                        async: false,//异步无法重置图片
                                        processData: false,
                                        contentType: false,
                                        success: function (returnUrl) {
                                            // 重置图片
                                            if (returnUrl != "") {
                                                _that.attr('src', returnUrl);
                                                _that.attr('data-ke-src', returnUrl);
                                                _that.attr('alt', '');
                                            }
                                        },
                                        complete: function () {
                                            layer.close(layerindex);
                                        },
                                        error: function () {
                                            console.log("blob error")
                                        }
                                    });
                                } else if (imgData.indexOf("/upload/<%=this.site_id %>/") === -1) {
                                    // 不是本站的图片，使用ajax上传其他网络图片
                                    $.ajax({
                                        type: "POST",
                                        url: "/tools/upload_ajax.ashx?action=WebFile&site_id=<%=this.site_id %>",
                                        data: { url: imgData },
                                        dataType: "text",
                                        async: false,//异步无法重置图片
                                        success: function (returnUrl) {
                                            // 重置图片
                                            _that.attr('src', returnUrl);
                                            _that.attr('data-ke-src', returnUrl);
                                            _that.attr('alt', '');
                                        },
                                        complete: function () {
                                            layer.close(layerindex);
                                        },
                                        error: function () {
                                            console.log("poste error")
                                        }
                                    });
                                } else {
                                    // 本站网络图片不处理
                                    layer.close(layerindex);
                                }
                            });
                        }, 10);
                    });
                }
            });
<%--            var editorMini = KindEditor.create('.editor-mini', {
                width: '100%',
                height: '250px',
                resizeType: 1,
                uploadJson: '../../tools/upload_ajax.ashx?action=EditorFile&site_id=<%=this.site_id %>&IsWater=1',
                items: [
                    'fontname', 'fontsize', '|', 'forecolor', 'hilitecolor', 'bold', 'italic', 'underline',
                    'removeformat', '|', 'justifyleft', 'justifycenter', 'justifyright', 'insertorderedlist',
                    'insertunorderedlist', '|', 'emoticons', 'image', 'link'],
                afterBlur: function () { this.sync(); }
            });--%>

            //初始化上传控件
            $(".upload-img").InitUploader({ thumbnail: true, filesize: "<%=siteConfig.imgsize %>", sendurl: "../../tools/upload_ajax.ashx?site_id=<%=this.site_id %>", swf: "../../scripts/webuploader/uploader.swf", filetypes: "<%=siteConfig.fileextension %>" });
            $(".upload-video").InitUploader({ filesize: "<%=siteConfig.videosize %>", sendurl: "../../tools/upload_ajax.ashx?site_id=<%=this.site_id %>", swf: "../../scripts/webuploader/uploader.swf", filetypes: "<%=siteConfig.videoextension %>" });
            $(".upload-album").InitUploader({ btntext: "批量上传", multiple: true, water: true, thumbnail: true, filesize: "<%=siteConfig.imgsize %>", sendurl: "../../tools/upload_ajax.ashx?site_id=<%=this.site_id %>", swf: "../../scripts/webuploader/uploader.swf" });

            //设置封面图片的样式
            $(".photo-list ul li .img-box img").each(function () {
                if ($(this).attr("src") == $("#hidFocusPhoto").val()) {
                    $(this).parent().addClass("selected");
                }
            });

            //创建上传附件
            $(".attach-btn").click(function () {
                showAttachDialog();
            });
 
            //预览图片
            $("#txtImgUrl").dblclick(function (event) {
                //清空选择内容
                if (document.selection && document.selection.empty) {
                    document.selection.empty();
                } else if (window.getSelection) {
                    window.getSelection().removeAllRanges();
                }

                if ($(this).val().trim() != "") {
                    $("#PreImg img").attr("src", $(this).val());
                    //延后展示，否则因第一次无法正确计算出图片的尺寸，导致弹窗位置不正确
                    setTimeout(function () {
                        layer.open({
                            type: 1,
                            title: false,
                            //closeBtn: 0,
                            //area: ['auto','auto'],
                            skin: 'layui-layer-nobg', //没有背景色
                            shadeClose: true,
                            //content: $("<img src='" + $(this).val() + "' style='border: none;'></div>").prop("outerHTML")
                            content: $("#PreImg").prop("outerHTML")
                        });

                    }, 100);
                }
            });

            //获取拼音
            //$("#txtTitle").blur(function () {
            //    $.get("/admin/ajax/GetPinYin.ashx", "chars=" + $(this).val().trim(), function (msg) {
            //        $("#txtCallIndex").val(msg);
            //    })
            //})
        });


        //初始化附件窗口
        function showAttachDialog(obj) {
            var objNum = arguments.length;
            var attachDialog = top.dialog({
                id: 'attachDialogId',
                title: "上传附件",
                url: 'dialog/dialog_attach.aspx',
                width: 500,
                height: 180,
                onclose: function () {
                    var liHtml = this.returnValue; //获取返回值
                    if (liHtml.length > 0) {
                        $("#showAttachList").children("ul").append(liHtml);
                    }
                }
            }).showModal();
            //如果是修改状态，将对象传进去
            if (objNum == 1) {
                attachDialog.data = obj;
            }
        }
        //删除附件节点
        function delAttachNode(obj) {
            $(obj).parent().remove();
        }
    </script>

</head>

<body class="mainbody">
    <form id="form1" runat="server">

        <!--导航栏-->
        <div class="location">
            <a href="article_list.aspx?site_id=<%=this.site_id %>&channel_id=<%=this.channel_id %>" class="back"><i></i><span>返回列表页</span></a>
            <a href="../center.aspx" class="home"><i></i><span>首页</span></a>
            <i class="arrow"></i>
            <a href="article_list.aspx?site_id=<%=this.site_id %>&channel_id=<%=this.channel_id %>"><span>内容管理</span></a>
            <i class="arrow"></i>
            <span>编辑内容</span>
        </div>
        <div class="line10"></div>
        <!--/导航栏-->

        <!--内容-->
        <div id="floatHead" class="content-tab-wrap">
            <div class="content-tab">
                <div class="content-tab-ul-wrap">
                    <ul>
                        <li><a class="selected" href="javascript:;">基本信息</a></li>
                        <li id="field_tab_item" runat="server" visible="false"><a href="javascript:;">扩展选项</a></li>
                        <li><a href="javascript:;">详细描述</a></li>
                        <li><a href="javascript:;">SEO选项</a></li>
                    </ul>
                </div>
            </div>
        </div>

        <div class="tab-content">
            <asp:Panel ID="plAudit" runat="server" Visible="false" Enabled="false" Style="border: 1px dashed #ccc; background-color: #ffffe1;">
                <dl>
                    <dt>审核状态</dt>
                    <dd>
                        <asp:Label ID="lblStatus" runat="server" Text=""></asp:Label></dd>
                    <dt>审核意见</dt>
                    <dd>
                        <asp:Label ID="lblAuditComment" runat="server" Text=""></asp:Label></dd>
                </dl>
            </asp:Panel>
            <dl>
                <dt>所属类别</dt>
                <dd>
                    <div class="rule-single-select">
                        <asp:DropDownList ID="ddlCategoryId" runat="server" datatype="*" sucmsg=" " AutoPostBack="true" OnSelectedIndexChanged="ddlCategoryId_SelectedIndexChanged"></asp:DropDownList>
                        <asp:HiddenField ID="hid_category_is_audit" runat="server" />
                        <asp:HiddenField ID="hid_article_status" runat="server" Value="0" />
                    </div>
                </dd>
            </dl>
            <asp:Panel ID="pl_status" runat="server" Visible="false">
                <dl runat="server" id="dl_status">
                    <dt>显示状态</dt>
                    <dd>
                        <div class="rule-multi-radio">
                            <asp:RadioButtonList ID="rblStatus" runat="server" RepeatDirection="Horizontal" RepeatLayout="Flow">
                                <asp:ListItem Value="0" Selected="True">正常</asp:ListItem>
                                <%--<asp:ListItem Value="1">待审核</asp:ListItem>--%>
                                <asp:ListItem Value="1">不显示</asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                    </dd>
                </dl>
            </asp:Panel>
            <dl>
                <dt>推荐类型</dt>
                <dd>
                    <div class="rule-multi-checkbox">
                        <asp:CheckBoxList ID="cblItem" runat="server" RepeatDirection="Horizontal" RepeatLayout="Flow">
                            <asp:ListItem Value="1">允许评论</asp:ListItem>
                            <asp:ListItem Value="1">置顶</asp:ListItem>
                            <asp:ListItem Value="1">推荐</asp:ListItem>
                            <asp:ListItem Value="1">热门</asp:ListItem>
                            <asp:ListItem Value="1">幻灯片</asp:ListItem>
                        </asp:CheckBoxList>
                    </div>
                </dd>
            </dl>
            <dl>
                <dt>内容标题</dt>
                <dd>
                    <asp:TextBox ID="txtTitle" runat="server" CssClass="input normal" datatype="*2-100" sucmsg=" " />
                    <span class="Validform_checktip"><span class="require">*</span>标题最多100个字符</span>
                </dd>
            </dl>
            <dl>
                <dt>标题颜色</dt>
                <dd>
                    <asp:TextBox ID="txtColor" runat="server" CssClass="input txt80" datatype="" sucmsg=" " />
                    <asp:TextBox ID="txtSelectColor" runat="server" Style="cursor: pointer;" CssClass="input txt50" ReadOnly="true" />
                    <span class="Validform_checktip">默认黑色</span>
                </dd>
            </dl>
            <dl id="div_sub_title" runat="server" visible="false">
                <dt>
                    <asp:Label ID="div_sub_title_title" runat="server" Text="副标题" /></dt>
                <dd>
                    <asp:TextBox ID="field_control_sub_title" runat="server" CssClass="input normal" datatype="*0-255" sucmsg=" " />
                    <asp:Label ID="div_sub_title_tip" runat="server" CssClass="Validform_checktip" />
                </dd>
            </dl>
            <dl>
                <dt>封面图片</dt>
                <dd>
                    <asp:TextBox ID="txtImgUrl" runat="server" CssClass="input normal upload-path" />
                    <div class="upload-box upload-img"></div>
                    <div class="hide">
                        <div id="PreImg">
                            <img src="" style='border: none;' />
                        </div>
                    </div>
                </dd>
            </dl>
            <dl>
                <dt>Tags标签</dt>
                <dd>
                    <asp:TextBox ID="txtTags" runat="server" CssClass="input normal" />
                </dd>
            </dl>
            <dl>
                <dt>调用别名</dt>
                <dd>
                    <asp:TextBox ID="txtCallIndex" runat="server" CssClass="input normal" datatype="/^\s*$|^[a-zA-Z0-9\-\_]{2,50}$/" sucmsg=" "></asp:TextBox>
                    <span class="Validform_checktip">别名访问，非必填，不可重复，最多50个字符</span>
                    <asp:HiddenField ID="hid_old_CallIndex" runat="server" />
                </dd>
            </dl>
            <dl>
                <dt>URL链接</dt>
                <dd>
                    <asp:TextBox ID="txtLinkUrl" runat="server" MaxLength="255" CssClass="input normal" />
                    <span class="Validform_checktip">填写后直接跳转到该网址</span>
                </dd>
            </dl>
            <dl id="div_source" runat="server" visible="false">
                <dt>
                    <asp:Label ID="div_source_title" runat="server" Text="信息来源" /></dt>
                <dd>
                    <asp:TextBox ID="field_control_source" runat="server" CssClass="input normal"></asp:TextBox>
                    <asp:Label ID="div_source_tip" runat="server" CssClass="Validform_checktip" />
                </dd>
            </dl>
            <dl id="div_author" runat="server" visible="false">
                <dt>
                    <asp:Label ID="div_author_title" runat="server" Text="文章作者" /></dt>
                <dd>
                    <asp:TextBox ID="field_control_author" runat="server" CssClass="input normal" datatype="s0-50" sucmsg=" " Text="<%=admin_info.real_name %>"></asp:TextBox>
                    <asp:Label ID="div_author_tip" runat="server" CssClass="Validform_checktip" />
                </dd>
            </dl>
            <dl id="div_goods_no" runat="server" visible="false">
                <dt>
                    <asp:Label ID="div_goods_no_title" runat="server" Text="商品货号" /></dt>
                <dd>
                    <asp:TextBox ID="field_control_goods_no" runat="server" CssClass="input normal" datatype="*0-100" sucmsg=" " />
                    <asp:Label ID="div_goods_no_tip" runat="server" CssClass="Validform_checktip" />
                </dd>
            </dl>
            <dl id="div_stock_quantity" runat="server" visible="false">
                <dt>
                    <asp:Label ID="div_stock_quantity_title" runat="server" Text="库存数量" /></dt>
                <dd>
                    <asp:TextBox ID="field_control_stock_quantity" runat="server" CssClass="input small" datatype="n" sucmsg=" ">0</asp:TextBox>
                    <asp:Label ID="div_stock_quantity_tip" runat="server" CssClass="Validform_checktip" />
                </dd>
            </dl>
            <dl id="div_market_price" runat="server" visible="false">
                <dt>
                    <asp:Label ID="div_market_price_title" runat="server" Text="市场价格" /></dt>
                <dd>
                    <asp:TextBox ID="field_control_market_price" runat="server" CssClass="input small" datatype="/^(([1-9]{1}\d*)|([0]{1}))(\.(\d){1,2})?$/" sucmsg=" ">0</asp:TextBox>
                    元
      <asp:Label ID="div_market_price_tip" runat="server" CssClass="Validform_checktip" />
                </dd>
            </dl>
            <dl id="div_sell_price" runat="server" visible="false">
                <dt>
                    <asp:Label ID="div_sell_price_title" runat="server" Text="销售价格" /></dt>
                <dd>
                    <asp:TextBox ID="field_control_sell_price" runat="server" CssClass="input small" datatype="/^(([1-9]{1}\d*)|([0]{1}))(\.(\d){1,2})?$/" sucmsg=" ">0</asp:TextBox>
                    元
      <asp:Label ID="div_sell_price_tip" runat="server" CssClass="Validform_checktip" />
                </dd>
            </dl>
            <asp:Repeater ID="rptPrice" runat="server">
                <HeaderTemplate>
                    <dl>
                        <dt>会员价格</dt>
                        <dd>
                            <div class="table-container">
                                <table border="0" cellspacing="0" cellpadding="0" class="border-table">
                </HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <th width="20%"><%#Eval("title")%></th>
                        <td width="80%">
                            <asp:HiddenField ID="hidePriceId" runat="server" />
                            <asp:HiddenField ID="hideGroupId" Value='<%#Eval("id") %>' runat="server" />
                            <asp:TextBox ID="txtGroupPrice" runat="server" discount='<%#Eval("discount") %>' CssClass="td-input groupprice" MaxLength="10" Style="width: 60px;" datatype="/^(([1-9]{1}\d*)|([0]{1}))(\.(\d){1,2})?$/" sucmsg=" ">0</asp:TextBox>
                            <span class="Validform_checktip">*享受<%#Eval("discount")%>折优惠</span>
                        </td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate>
                    </table>
      </div>
    </dd>
  </dl>
                </FooterTemplate>
            </asp:Repeater>
            <dl id="div_point" runat="server" visible="false">
                <dt>
                    <asp:Label ID="div_point_title" runat="server" Text="积分" /></dt>
                <dd>
                    <asp:TextBox ID="field_control_point" runat="server" CssClass="input small" datatype="/^-?\d+$/" sucmsg=" ">0</asp:TextBox>
                    <asp:Label ID="div_point_tip" runat="server" CssClass="Validform_checktip" />
                </dd>
            </dl>
            <dl>
                <dt>发布类型</dt>
                <dd>
                    <div class="rule-multi-radio">
                        <asp:RadioButtonList ID="rblPublish_type" runat="server" RepeatDirection="Horizontal" RepeatLayout="Flow">
                            <asp:ListItem Value="1" Selected="True">原文</asp:ListItem>
                            <asp:ListItem Value="2">推送</asp:ListItem>
                        </asp:RadioButtonList>
                    </div>
                    <span class="Validform_checktip">复制的文章都设置为推送</span>
                </dd>
            </dl>
            <dl>
                <dt>发布时间</dt>
                <dd>
                    <asp:TextBox ID="txtAddTime" runat="server" CssClass="input rule-date-input" onfocus="WdatePicker({dateFmt:'yyyy-MM-dd HH:mm:ss'})" datatype="/^\s*$|^\d{4}\-\d{1,2}\-\d{1,2}\s{1}(\d{1,2}:){2}\d{1,2}$/" errormsg="请选择正确的日期" sucmsg=" " />
                    <span class="Validform_checktip">不选择默认当前发布时间</span>
                </dd>
            </dl>
            <dl>
                <dt>修改时间</dt>
                <dd>
                    <asp:TextBox ID="txtUpdateTime" runat="server" CssClass="input rule-date-input" onfocus="WdatePicker({dateFmt:'yyyy-MM-dd HH:mm:ss'})" datatype="/^\s*$|^\d{4}\-\d{1,2}\-\d{1,2}\s{1}(\d{1,2}:){2}\d{1,2}$/" errormsg="请选择正确的日期" sucmsg=" " />
                    <span class="Validform_checktip">不选择默认当前时间</span>
                </dd>
            </dl>
            <dl>
                <dt>排序数字</dt>
                <dd>
                    <asp:TextBox ID="txtSortId" runat="server" CssClass="input small" datatype="n" sucmsg=" ">99</asp:TextBox>
                    <span class="Validform_checktip">数字，越小越向前</span>
                </dd>
            </dl>
            <dl>
                <dt>浏览次数</dt>
                <dd>
                    <asp:TextBox ID="txtClick" runat="server" CssClass="input small" datatype="n" sucmsg=" ">0</asp:TextBox>
                    <span class="Validform_checktip">点击浏览该信息自动+1</span>

                    <div class="dd-inner">
                        <span class="dd-inner-title">赞</span>
                        <asp:TextBox ID="txtVoteUp" runat="server" CssClass="input small">0</asp:TextBox>
                        <span class="dd-inner-title">踩</span>
                        <asp:TextBox ID="txtVoteDown" runat="server" CssClass="input small">0</asp:TextBox>
                    </div>
                </dd>
            </dl>
            <dl id="div_albums_container" runat="server" visible="false">
                <dt>图片相册</dt>
                <dd>
                    <div class="upload-box upload-album"></div>
                    <input type="hidden" name="hidFocusPhoto" id="hidFocusPhoto" runat="server" class="focus-photo" />
                    <div class="photo-list">
                        <ul>
                            <asp:Repeater ID="rptAlbumList" runat="server">
                                <ItemTemplate>
                                    <li>
                                        <input type="hidden" name="hid_photo_name" value="<%#Eval("id")%>|<%#Eval("original_path")%>|<%#Eval("thumb_path")%>" />
                                        <input type="hidden" name="hid_photo_remark" value="<%#Eval("remark")%>" />
                                        <div class="img-box" onclick="setFocusImg(this);">
                                            <img src="<%#Eval("thumb_path")%>" bigsrc="<%#Eval("original_path")%>" />
                                            <span class="remark"><i><%#Eval("remark").ToString() == "" ? "暂无描述..." : Eval("remark").ToString()%></i></span>
                                        </div>
                                        <a href="javascript:;" onclick="setRemark(this);">描述</a>
                                        <a href="javascript:;" onclick="delImg(this);">删除</a>
                                    </li>
                                </ItemTemplate>
                            </asp:Repeater>
                        </ul>
                    </div>
                </dd>
            </dl>
            <dl id="div_attach_container" runat="server" visible="false">
                <dt>上传附件</dt>
                <dd>
                    <a class="icon-btn add attach-btn"><span>添加附件</span></a>
                    <div id="showAttachList" class="attach-list">
                        <ul>
                            <asp:Repeater ID="rptAttachList" runat="server">
                                <ItemTemplate>
                                    <li>
                                        <input name="hid_attach_id" type="hidden" value="<%#Eval("id")%>" />
                                        <input name="hid_attach_filename" type="hidden" value="<%#Eval("file_name")%>" />
                                        <input name="hid_attach_filepath" type="hidden" value="<%#Eval("file_path")%>" />
                                        <input name="hid_attach_filesize" type="hidden" value="<%#Eval("file_size")%>" />
                                        <i class="icon"></i>
                                        <a href="javascript:;" onclick="delAttachNode(this);" class="del" title="删除附件"></a>
                                        <a href="javascript:;" onclick="showAttachDialog(this);" class="edit" title="更新附件"></a>
                                        <div class="title"><%#Eval("file_name")%></div>
                                        <div class="info">类型：<span class="ext"><%#Eval("file_ext")%></span>大小：<span class="size"><%#Convert.ToInt32(Eval("file_size")) > 1024 ? Convert.ToDouble((Convert.ToDouble(Eval("file_size")) / 1024f)).ToString("0.0") + "MB" : Eval("file_size") + "KB"%></span>下载：<span class="down"><%#Eval("down_num")%></span>次</div>
                                        <div class="btns">下载积分：<input type="text" name="txt_attach_point" onkeydown="return checkNumber(event);" value="<%#Eval("point")%>" /></div>
                                    </li>
                                </ItemTemplate>
                            </asp:Repeater>
                        </ul>
                    </div>
                </dd>
            </dl>
        </div>

        <div id="field_tab_content" runat="server" visible="false" class="tab-content" style="display: none"></div>

        <div class="tab-content" style="display: none">
            <dl>
                <dt>内容摘要</dt>
                <dd>
                    <asp:TextBox ID="txtZhaiyao" runat="server" CssClass="input txt500" TextMode="MultiLine" datatype="*0-255" sucmsg=" "></asp:TextBox>
                    <span class="Validform_checktip">不填写则自动截取内容前255字符</span>
                </dd>
            </dl>
            <dl>
                <dt>内容描述</dt>
                <dd>
                    <textarea id="txtContent" class="editor" style="visibility: hidden;" runat="server"></textarea>
                </dd>
            </dl>
        </div>

        <div class="tab-content" style="display: none">
            <dl>
                <dt>SEO标题</dt>
                <dd>
                    <asp:TextBox ID="txtSeoTitle" runat="server" MaxLength="255" CssClass="input normal" datatype="*0-100" sucmsg=" " />
                    <span class="Validform_checktip">255个字符以内</span>
                </dd>
            </dl>
            <dl>
                <dt>SEO关健字</dt>
                <dd>
                    <asp:TextBox ID="txtSeoKeywords" runat="server" CssClass="input" TextMode="MultiLine" datatype="*0-255" sucmsg=" "></asp:TextBox>
                    <span class="Validform_checktip">以“,”逗号区分开，255个字符以内</span>
                </dd>
            </dl>
            <dl>
                <dt>SEO描述</dt>
                <dd>
                    <asp:TextBox ID="txtSeoDescription" runat="server" CssClass="input txt400" TextMode="MultiLine" datatype="*0-255" sucmsg=" "></asp:TextBox>
                    <span class="Validform_checktip">255个字符以内</span>
                </dd>
            </dl>
        </div>
        <!--/内容-->

        <!--工具栏-->
        <div class="page-footer">
            <div class="btn-wrap">
                <asp:HiddenField ID="hid_islock" runat="server" />
                <%--<asp:Button ID="btnSubmit" runat="server" Text="保存并返回列表页" CssClass="btn" OnClick="btnSubmit_Click" />--%>
                <%--<asp:Button ID="btnSubmitAndReturn" runat="server" Text="保存并返回上一页" CssClass="btn" OnClick="btnSubmitAndReturn_Click" />--%>
                <%--<asp:Button ID="btnReturn" runat="server" Text="取消并返回上一页" UseSubmitBehavior="false" CssClass="btn yellow" OnClick="btnReturn_Click" />--%>
                <asp:Button ID="btnSubmitAndReturn" runat="server" Text="保 存" CssClass="btn" OnClick="btnSubmitAndReturn_Click" />
                <asp:Button ID="btnReturn" runat="server" Text="取 消" UseSubmitBehavior="false" CssClass="btn yellow" OnClick="btnReturn_Click" />
                <asp:Button ID="btnAudit" runat="server" Text="审 核" UseSubmitBehavior="false" CssClass="btn green" Visible="false" Enabled="false" OnClientClick="return showAuditDialog(this);" />

                <%--<input name="btnReturn" type="button" value="取消并返回上一页" class="btn yellow" onclick="javascript: history.back(-1);" />--%>
            </div>
        </div>
        <!--/工具栏-->

        <script type="text/javascript">
            //选择标题颜色
            $('#txtSelectColor').colpick({
                layout: 'rgbhex',
                colorScheme: 'light',
                color: $("#txtColor").val(),
                onSubmit: function (hsb, hex, rgb, el) {
                    $(el).css('background-color', '#' + hex);
                    $("#txtColor").val('#' + hex);
                    $(el).colpickHide();
                }
            }).keyup(function () {
                $(this).colpickSetColor(this.value);
            });

            //创建审核窗口
            function showAuditDialog(obj) {
                var d = top.dialog({
                    id: 'dialogAudit',
                    title: '审核',
                    //button:btns,
                    //url: 'article/article_audit.aspx',
                    url: 'article/article_audit.aspx?nav_channel_name=<%=nav_channel_name %>',
                    onclose: function () {
                        d.close().remove();
                    }
                }).showModal();
                //传入参数
                d.data = <%=id %>;

                return false;
            }


        </script>
    </form>
</body>
</html>
