<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="category_edit.aspx.cs" Inherits="XYcms.Web.admin.article.category_edit" ValidateRequest="false" %>

<%@ Import Namespace="XYcms.Common" %>

<!DOCTYPE html>
<html>
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="width=device-width,minimum-scale=1.0,maximum-scale=1.0,initial-scale=1.0,user-scalable=no" />
    <meta name="apple-mobile-web-app-capable" content="yes" />
    <title>编辑类别</title>
    <link href="../../scripts/artdialog/ui-dialog.css" rel="stylesheet" type="text/css" />
    <link href="../skin/default/style.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" charset="utf-8" src="../../scripts/jquery/jquery-1.11.2.min.js"></script>
    <script type="text/javascript" src="/scripts/jquery/jquery.validate.js"></script>
    <%--<script type="text/javascript" charset="utf-8" src="../../scripts/jquery/Validform_v5.3.2_min.js"></script>--%>
    <script type="text/javascript" charset="utf-8" src="../../scripts/artdialog/dialog-plus-min.js"></script>
    <script type="text/javascript" charset="utf-8" src="../../scripts/webuploader/webuploader.min.js"></script>
    <script type="text/javascript" charset="utf-8" src="/kindeditor/kindeditor.min.js"></script>
    <script type="text/javascript" charset="utf-8" src="../js/uploader.js"></script>
    <script type="text/javascript" charset="utf-8" src="../js/laymain.js"></script>
    <script type="text/javascript" charset="utf-8" src="../js/common.js"></script>
    <script type="text/javascript" charset="utf-8" src="/scripts/layer/layer.js"></script>
    <script type="text/javascript">
        $(function () {
            //初始化表单验证
            //$("#form1").initValidform();

            // 调用名验证       
            jQuery.validator.addMethod("callIndexCheck", function (value, element) {
                return this.optional(element) || /^\s*$|^[a-zA-Z0-9\-\_]{2,50}$/.test(value);
            }, "类别的调用别名，只允许字母、数字、下划线");

            $("#form1").validate({
                rules: {
                    txtTitle: { required: true, minlength: 2, maxlength: 255 },
                    txtCallIndex: { callIndexCheck: true, minlength: 2, maxlength: 50, remote: { url: "/tools/admin_ajax.ashx?action=cate_callIndex_validate", type: "post", dataType: "text", data: { param: function () { return $("#txtCallIndex").val(); }, site_id:<%=site_id%>, old_CallIndex: function () { return $("#hid_old_CallIndex").val(); } } } },
                    txtSortId: "digits",
                    txtSeoTitle: { minlength: 0, maxlength: 100 }
                },
                messages: { txtCallIndex: { remote: "该调用名不可用或已被占用，请更换！" } },
                onkeyup: false,
                success: "valid",
                submitHandler: function (form) { form.submit(); } //提交表单, 需要使用form.submit()而不要使用$(form).submit()
            });


            //初始化上传控件
            $(".upload-img").InitUploader({ thumbnail: true, sendurl: "../../tools/upload_ajax.ashx?site_id=<%=this.site_id %>", swf: "../../scripts/webuploader/uploader.swf" });
            //初始化编辑器
            var editorMini = KindEditor.create('#txtContent', {
                width: '85%',
                height: '450px',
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

                                if (imgData.indexOf("file://") > -1) {
                                    layer.close(layerindex);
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

            //预览图片
            $("#txtImgUrl").dblclick(function () {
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
            //$("#txtTitle").blur(function(){
            //    $.get("/admin/ajax/GetPinYin.ashx","chars="+$(this).val().trim(),function(msg){
            //        $("#txtCallIndex").val(msg);
            //    })
            //})
            $("#txtCallIndex").focus(function () {
                $.get("/admin/ajax/GetPinYin.ashx", "chars=" + encodeURIComponent($("#txtTitle").val().trim()), function (msg) {
                    $("#txtCallIndex").val(msg);
                })
            })

        });
    </script>
</head>

<body class="mainbody">
    <form id="form1" runat="server">
        <!--导航栏-->
        <div class="location">
            <a href="category_list.aspx?site_id=<%=this.site_id %>&channel_id=<%=this.channel_id %>" class="back"><i></i><span>返回列表页</span></a>
            <a href="../center.aspx" class="home"><i></i><span>首页</span></a>
            <i class="arrow"></i>
            <a href="category_list.aspx?site_id=<%=this.site_id %>&channel_id=<%=this.channel_id %>"><span>内容类别</span></a>
            <i class="arrow"></i>
            <span>编辑分类</span>
        </div>
        <div class="line10"></div>
        <!--/导航栏-->

        <!--内容-->
        <div id="floatHead" class="content-tab-wrap">
            <div class="content-tab">
                <div class="content-tab-ul-wrap">
                    <ul>
                        <li><a class="selected" href="javascript:;">基本信息</a></li>
                        <li><a href="javascript:;">扩展选项</a></li>
                    </ul>
                </div>
            </div>
        </div>

        <div class="tab-content">
            <dl>
                <dt>所属父类别</dt>
                <dd>
                    <div class="rule-single-select">
                        <asp:DropDownList ID="ddlParentId" runat="server"></asp:DropDownList>
                    </div>
                </dd>
            </dl>
            <dl>
                <dt>类别名称</dt>
                <dd>
                    <asp:TextBox ID="txtTitle" runat="server" CssClass="input normal" datatype="*1-100" sucmsg=" "></asp:TextBox>
                    <span class="Validform_checktip"><span class="require">*</span>类别中文名称，100字符内</span></dd>
            </dl>
            <dl>
                <dt>调用别名</dt>
                <dd>
                    <asp:TextBox ID="txtCallIndex" runat="server" CssClass="input normal"></asp:TextBox>
                    <span class="Validform_checktip">类别的调用别名，只允许字母、数字、下划线；<label style="color: red;">修改别名可能对网站模板有影响</label></span>
                    <asp:HiddenField ID="hid_old_CallIndex" runat="server" />
                </dd>
            </dl>
            <dl>
                <dt>设为导航</dt>
                <dd>
                    <div class="rule-multi-radio">
                        <asp:RadioButtonList ID="rblnav" runat="server" RepeatDirection="Horizontal" RepeatLayout="Flow">
                            <asp:ListItem Value="1">是</asp:ListItem>
                            <asp:ListItem Value="0" Selected="True">否</asp:ListItem>
                        </asp:RadioButtonList>
                    </div>
                </dd>
            </dl>
            <dl>
                <dt>文章审核</dt>
                <dd>
                    <div class="rule-multi-radio">
                        <asp:RadioButtonList ID="rblaudit" runat="server" RepeatDirection="Horizontal" RepeatLayout="Flow">
                            <asp:ListItem Value="1">是</asp:ListItem>
                            <asp:ListItem Value="0" Selected="True">否</asp:ListItem>
                        </asp:RadioButtonList>
                    </div>

                </dd>
            </dl>
            <dl>
                <dt style="cursor: pointer;" title="1、限制用户只能对自己的内容进行操作&#10;2、只对启用栏目权限的用户有效"><span style="cursor: pointer; border-bottom: 1px dashed #ff6a00;">用户限制</span></dt>
                <dd>
                    <div class="rule-multi-radio">
                        <asp:RadioButtonList ID="rbllimituser" runat="server" RepeatDirection="Horizontal" RepeatLayout="Flow">
                            <asp:ListItem Value="1" Selected="True">是</asp:ListItem>
                            <asp:ListItem Value="0">否</asp:ListItem>
                        </asp:RadioButtonList>
                    </div>
                </dd>
            </dl>
            <dl>
                <dt>单页内容</dt>
                <dd>
                    <div class="rule-multi-radio">
                        <asp:RadioButtonList ID="rblspc" runat="server" RepeatDirection="Horizontal" RepeatLayout="Flow">
                            <asp:ListItem Value="1">是</asp:ListItem>
                            <asp:ListItem Value="0" Selected="True">否</asp:ListItem>
                        </asp:RadioButtonList>
                    </div>
                </dd>
            </dl>
            <dl>
                <dt>排序数字</dt>
                <dd>
                    <asp:TextBox ID="txtSortId" runat="server" CssClass="input small" datatype="n" sucmsg=" ">99</asp:TextBox>
                    <span class="Validform_checktip">*数字，越小越向前</span>
                </dd>
            </dl>

            <dl>
                <dt>SEO标题</dt>
                <dd>
                    <asp:TextBox ID="txtSeoTitle" runat="server" MaxLength="255" CssClass="input normal" datatype="s0-100" sucmsg=" " />
                    <span class="Validform_checktip">255个字符以内</span>
                </dd>
            </dl>
            <dl>
                <dt>SEO关健字</dt>
                <dd>
                    <asp:TextBox ID="txtSeoKeywords" runat="server" CssClass="input" TextMode="MultiLine"></asp:TextBox>
                    <span class="Validform_checktip">以“,”逗号区分开，255个字符以内</span>
                </dd>
            </dl>
            <dl>
                <dt>SEO描述</dt>
                <dd>
                    <asp:TextBox ID="txtSeoDescription" runat="server" CssClass="input" TextMode="MultiLine"></asp:TextBox>
                    <span class="Validform_checktip">255个字符以内</span>
                </dd>
            </dl>
        </div>

        <div class="tab-content" style="display: none">
            <dl>
                <dt>URL链接</dt>
                <dd>
                    <asp:TextBox ID="txtLinkUrl" runat="server" MaxLength="255" CssClass="input normal" />
                    <span class="Validform_checktip">填写后直接跳转到该网址</span>
                </dd>
            </dl>
            <dl>
                <dt>显示图片</dt>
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
                <dt>类别介绍</dt>
                <dd>
                    <textarea id="txtContent" class="editor" style="visibility: hidden;" runat="server"></textarea>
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
