<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="site_edit.aspx.cs" Inherits="XYcms.Web.admin.channel.site_edit" ValidateRequest="false" %>

<%@ Import Namespace="XYcms.Common" %>

<!DOCTYPE html>
<html>
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="width=device-width,minimum-scale=1.0,maximum-scale=1.0,initial-scale=1.0,user-scalable=no" />
    <meta name="apple-mobile-web-app-capable" content="yes" />
    <title>编辑站点</title>
    <link href="../../scripts/artdialog/ui-dialog.css" rel="stylesheet" type="text/css" />
    <link href="../skin/default/style.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" charset="utf-8" src="../../scripts/jquery/jquery-1.11.2.min.js"></script>
    <script type="text/javascript" src="/scripts/jquery/jquery.validate.js"></script>
    <script type="text/javascript" charset="utf-8" src="../../scripts/artdialog/dialog-plus-min.js"></script>
    <script type="text/javascript" charset="utf-8" src="../../scripts/webuploader/webuploader.min.js"></script>
    <script type="text/javascript" charset="utf-8" src="../js/uploader.js"></script>
    <script type="text/javascript" charset="utf-8" src="../js/laymain.js"></script>
    <script type="text/javascript" charset="utf-8" src="../js/common.js"></script>
    <script type="text/javascript">
        $(function () {
            //初始化表单验证
            //$("#form1").initValidform();
            //初始化上传控件
            //$(".upload-img").InitUploader({ sendurl: "../../tools/upload_ajax.ashx", swf: "../../scripts/webuploader/uploader.swf" });


            $("#form1").validate({
                rules: {
                    txtTitle: "required",
                    txtBuildPath: { required: true, minlength: 2, remote: { url: "/tools/admin_ajax.ashx?action=sites_validate", type: "post", dataType: "text", data: { param: function () { return $("#txtBuildPath").val(); }, old_build_path: function () { return $("#hid_old_BuildPath").val(); } } } },
                    txtDomain: { required: true, minlength: 2, remote: { url: "/tools/admin_ajax.ashx?action=domain_validate", type: "post", dataType: "json", data: { param: function () { return $("#txtDomain").val(); }, old_domain: function () { return $("#hid_old_domain").val(); } } } },
                    //txtSortId: "digits",

                    txtName: { required: true, minlength: 2, maxlength: 255 },
                    txtEmail: "email",
                    webpath: { required: true, minlength: 1, maxlength: 100 },
                    webmanagepath: { required: true, minlength: 1, maxlength: 100 },
                    staticextension: { minlength: 1, maxlength: 100 },
                    emailsmtp: { maxlength: 100 },
                    emailusername: { maxlength: 100 },
                    emailpassword: { maxlength: 100 },
                    emailnickname: { maxlength: 100 },
                    emailport: "digits",
                    emailfrom: "email",

                    filepath: { required: true, minlength: 2, maxlength: 100 },
                    fileextension: { minlength: 1, maxlength: 500 },
                    videoextension: { minlength: 1, maxlength: 500 },
                    watermarkpic: { minlength: 2, maxlength: 100 },
                    watermarktext: { minlength: 2, maxlength: 100 },
                    attachsize: "digits",
                    imgsize: "digits",
                    videosize: "digits",
                    imgmaxheight: "digits",
                    imgmaxwidth: "digits",
                    thumbnailheight: "digits",
                    thumbnailwidth: "digits",
                    watermarkimgquality: "digits",
                    watermarktransparency: "digits",
                    watermarkfontsize: "digits"
                },
                messages: { txtBuildPath: { remote: "该目录名不可用或已被占用，请更换！" }, txtDomain: { remote: "该域名不可用或已被占用，请更换！" } },
                onkeyup: false,
                success: "valid",
                submitHandler: function (form) { form.submit(); } //提交表单, 需要使用form.submit()而不要使用$(form).submit()
            });

            //判断是否生成默认频道名，从而生成网站栏目
            if ($("#chkDefaultCate").is(":checked")) {
                $("#categorys").show();
                $("#chkDefaultCatetorys").prop("checked", true);
                $("#chkDefaultChannel").prop("checked", true);
            }
            else {
                $("#chkDefaultCatetorys").prop("checked", false);
                $("#categorys").hide();
            }

            $("#chkDefaultCate").change(function () {
                if ($(this).is(":checked")) {
                    $("#categorys").show();
                    $("#chkDefaultCatetorys").prop("checked", true);
                    $("#chkDefaultChannel").prop("checked", true);
                }
                else {
                    $("#chkDefaultCatetorys").prop("checked", false);
                    $("#categorys").hide();
                }
            })

            $("#chkDefaultChannel").change(function () {
                if ($(this).is(":checked")) {
                }
                else {
                    $("#chkDefaultCate").prop("checked", false);
                    $("#categorys").hide();
                }
            })


            //网站名称和站点名称 默认保持一致
            $("#txtTitle").change(function () {
                $("#txtName").val($(this).val());
            })

            //是否取父级站点数据
            is_parent_data();
            $("#ddlSites").change(function () {
                is_parent_data();
            })
            function is_parent_data() {
                if ($("#ddlSites").val() == "0")
                    $(".is_parent_data").hide();
                else
                    $(".is_parent_data").show();
            }


            //获取拼音
            //$("#txtTitle").blur(function () {
            //    $.get("/admin/ajax/GetPinYin.ashx", "chars=" + $(this).val().trim(), function (msg) {
            //        $("#txtBuildPath").val(msg);
            //    })
            //})
            $("#txtBuildPath").focus(function () {
                $.get("/admin/ajax/GetPinYin.ashx", "chars=" + encodeURIComponent($("#txtTitle").val().trim()), function (msg) {
                    $("#txtBuildPath").val(msg);
                })
            })
        });
    </script>
</head>

<body class="mainbody">
    <form id="form1" runat="server">
        <!--导航栏-->
        <div class="location">
            <a href="site_list.aspx" class="back"><i></i><span>返回列表页</span></a>
            <a href="../center.aspx" class="home"><i></i><span>首页</span></a>
            <i class="arrow"></i>
            <a href="site_list.aspx"><span>站点管理</span></a>
            <i class="arrow"></i>
            <span>编辑站点</span>
        </div>
        <div class="line10"></div>
        <!--/导航栏-->

        <!--内容-->
        <div id="floatHead" class="content-tab-wrap">
            <div class="content-tab">
                <div class="content-tab-ul-wrap">
                    <ul>
                        <li><a class="selected" href="javascript:;">站点设置</a></li>
                        <li id="categorys" style="display: none;"><a href="javascript:;">网站默认栏目</a></li>
                        <li><a href="javascript:;">网站信息</a></li>
                        <li><a href="javascript:;">功能权限设置</a></li>
                        <li style="display: none;"><a href="javascript:;">短信平台设置</a></li>
                        <li style="display: none;"><a href="javascript:;">邮件发送设置</a></li>
                        <li><a href="javascript:;">文件上传设置</a></li>
                        <li><a href="javascript:;">敏感词过滤</a></li>
                    </ul>
                </div>
            </div>
        </div>

        <!--网站设置-->
        <div class="tab-content">
            <dl>
                <dt>父级站点</dt>
                <dd>
                    <div class="rule-single-select">
                        <asp:DropDownList ID="ddlSites" runat="server"></asp:DropDownList>
                    </div>
                    <span class="Validform_checktip"></span>
                </dd>
                <dd class="is_parent_data">
                    <asp:CheckBox ID="chk_is_parent_data" runat="server" Text="取父级站点数据" />
                    （一个网站绑定多域名）
                </dd>
            </dl>
            <dl>
                <dt>站点名称</dt>
                <dd>
                    <asp:TextBox ID="txtTitle" runat="server" CssClass="input normal" datatype="*2-100" sucmsg=" "></asp:TextBox>
                    <span for="txtTitle" class="Validform_checktip"><span class="require">*</span>站点名称，允许中文。</span>
                    <%--<span class="Validform_checktip">*站点名称，允许中文。</span>--%>
                </dd>
            </dl>
            <dl>
                <dt>生成目录名</dt>
                <dd>
                    <asp:TextBox ID="txtBuildPath" runat="server" CssClass="input normal" datatype="/^[a-zA-Z0-9\-\_]{2,50}$/" errormsg="请填写正确的名称！" sucmsg=" "></asp:TextBox>
                    <span class="Validform_checktip"><span class="require">*</span>目录，只允许使用英文、下划线。</span>
                    <asp:HiddenField ID="hid_old_BuildPath" runat="server" />
                    <br />
                    <asp:CheckBox ID="chkTemplateDir" Checked="true" runat="server" Text="生成同名模板目录（方便创建模板）" />
                    <br />
                    <asp:CheckBox ID="chkCommonURL" Checked="true" runat="server" Text="生成常用URL配置：首页、搜索页、错误页、留言、友情链接" />
                    <br />
                    <asp:CheckBox ID="chkDefaultChannel" Checked="true" runat="server" Text="生成默认频道及URL配置" />
                    <br />
                    <asp:CheckBox ID="chkDefaultCate" Checked="false" runat="server" Text="生成默认栏目" />
                    <br />
                    <asp:CheckBox ID="chkSiteAccount" Checked="true" runat="server" Text="生成网站管理员账号（1@345L）" />
                </dd>
            </dl>
            <dl>
                <dt>绑定域名</dt>
                <dd>
                    <asp:TextBox ID="txtDomain" runat="server" CssClass="input normal" datatype="/^\s+$|^([a-zA-Z0-9\-\u4e00-\u9fa5]+\.)+[a-zA-Z\u4e00-\u9fa5]+$/" errormsg="请输入正确的域名！" sucmsg=" "></asp:TextBox>
                    <span class="Validform_checktip"><span class="require">*</span>不能和主域名相同，域名去除“http://”部分。</span>
                    <asp:HiddenField ID="hid_old_domain" runat="server" />
                </dd>
            </dl>
            <dl>
                <dt>授权码</dt>
                <dd>
                    <asp:TextBox ID="txtRegisterCode" runat="server" Width="500px" Height="200px" TextMode="MultiLine" CssClass="input normal" datatype="*" errormsg="请输入正确的域名！" sucmsg=" "></asp:TextBox>
                    <span class="Validform_checktip">授权码，必须合法才能使用</span>
                </dd>
            </dl>
            <%--<dl>
                <dt>是否默认</dt>
                <dd>
                    <div class="rule-single-checkbox">
                        <asp:CheckBox ID="cbIsDefault" runat="server" />
                    </div>
                    <span class="Validform_checktip">*只允许一个默认站点，默认则不能绑定域名。</span>
                </dd>
            </dl>
            <dl>
                <dt>排序数字</dt>
                <dd>
                    <asp:TextBox ID="txtSortId" runat="server" CssClass="input small" datatype="n" sucmsg=" ">99</asp:TextBox>
                    <span class="Validform_checktip">*数字，越小越向前</span>
                </dd>
            </dl>--%>
        </div>

        <!--/网站设置-->

        <!--网站栏目-->
        <div class="tab-content" style="display: none;">
            <dl>
                <dt>生成网站默认栏目</dt>
                <dd>
                    <asp:CheckBox ID="chkDefaultCatetorys" Checked="false" runat="server" Text="生成网站默认栏目" />
                </dd>
            </dl>
            <dl>
                <dt>默认栏目结构</dt>
                <dd>
                    <asp:TextBox ID="txt_categorys" runat="server" TextMode="MultiLine" Height="550px" CssClass="input normal" datatype="" sucmsg=" " />
                    <span class="Validform_checktip" style="color: red;">
                        <p>->$一级栏目名$调用名$是否导航(1是，0否)</p>
                        <p>-->$二级栏目名$调用名$是否导航(1是，0否)</p>
                        <p>--->$三级栏目名$调用名$是否导航(1是，0否)</p>
                        <p>---->$四级栏目名$调用名$是否导航(1是，0否)</p>
                        <p>以此类推……</p>
                    </span>
                </dd>
            </dl>
        </div>
        <!--/网站栏目-->

        <!--网站信息-->
        <div class="tab-content" style="display: none;">
            <dl>
                <dt>网站名称</dt>
                <dd>
                    <asp:TextBox ID="txtName" runat="server" CssClass="input normal" datatype="*2-255" sucmsg=" " />
                    <span class="Validform_checktip"><span class="require">*</span>任意字符，控制在255个字符内</span>
                </dd>
            </dl>
            <%--<dl>
                <dt>网站LOGO</dt>
                <dd>
                    <asp:TextBox ID="txtLogo" runat="server" CssClass="input normal upload-path" />
                    <div class="upload-box upload-img"></div>
                </dd>
            </dl>--%>
            <dl>
                <dt>单位名称</dt>
                <dd>
                    <asp:TextBox ID="txtCompany" runat="server" CssClass="input normal" />
                </dd>
            </dl>
            <dl>
                <dt>通讯地址</dt>
                <dd>
                    <asp:TextBox ID="txtAddress" runat="server" CssClass="input normal" />
                </dd>
            </dl>
            <dl>
                <dt>联系电话</dt>
                <dd>
                    <asp:TextBox ID="txtTel" runat="server" CssClass="input normal" />
                    <span class="Validform_checktip">非必填，区号+电话号码</span>
                </dd>
            </dl>
            <dl>
                <dt>传真号码</dt>
                <dd>
                    <asp:TextBox ID="txtFax" runat="server" CssClass="input normal" />
                    <span class="Validform_checktip">非必填，区号+传真号码</span>
                </dd>
            </dl>
            <dl>
                <dt>电子邮箱</dt>
                <dd>
                    <asp:TextBox ID="txtEmail" runat="server" CssClass="input normal" />
                </dd>
            </dl>
            <dl>
                <dt>网站备案号</dt>
                <dd>
                    <asp:TextBox ID="txtCrod" runat="server" CssClass="input normal" />
                </dd>
            </dl>
            <dl>
                <dt>首页标题(SEO)</dt>
                <dd>
                    <asp:TextBox ID="txtSeoTitle" runat="server" CssClass="input normal" />
                    <span class="Validform_checktip">自定义的首页标题</span>
                </dd>
            </dl>
            <dl>
                <dt>页面关健词(SEO)</dt>
                <dd>
                    <asp:TextBox ID="txtSeoKeyword" runat="server" CssClass="input normal" />
                    <span class="Validform_checktip">页面关键词(keyword)</span>
                </dd>
            </dl>
            <dl>
                <dt>页面描述(SEO)</dt>
                <dd>
                    <asp:TextBox ID="txtSeoDescription" runat="server" CssClass="input normal" />
                    <span class="Validform_checktip">页面描述(description)</span>
                </dd>
            </dl>
            <dl>
                <dt>底部版权信息</dt>
                <dd>
                    <asp:TextBox ID="txtCopyright" runat="server" CssClass="input" TextMode="MultiLine" />
                    <span class="Validform_checktip">支持HTML</span>
                </dd>
            </dl>
        </div>
        <!--/网站信息-->

        <!--功能权限设置-->
        <div class="tab-content" style="display: none">
            <dl>
                <dt>网站安装目录</dt>
                <dd>
                    <asp:TextBox ID="webpath" runat="server" CssClass="input txt" datatype="*1-100" sucmsg=" " Text="/" />
                    <span class="Validform_checktip">根目录输入“/”，其它输入“/目录名/”【此配置已弃用】</span>
                </dd>
            </dl>
            <dl>
                <dt>后台管理目录</dt>
                <dd>
                    <asp:TextBox ID="webmanagepath" runat="server" CssClass="input txt" datatype="*1-100" sucmsg=" " Text="admin" />
                    <span class="Validform_checktip">默认admin，其它请输入目录名，否则无法进入后台【此配置已弃用】</span>
                </dd>
            </dl>
            <dl>
                <dt>URL重写开关</dt>
                <dd>
                    <div class="rule-multi-radio">
                        <asp:RadioButtonList ID="staticstatus" runat="server" RepeatDirection="Horizontal" RepeatLayout="Flow">
                            <asp:ListItem Value="0">关闭</asp:ListItem>
                            <asp:ListItem Value="1" Selected="True">伪URL重写</asp:ListItem>
                            <asp:ListItem Value="2">生成静态</asp:ListItem>
                        </asp:RadioButtonList>
                    </div>
                    <span class="Validform_checktip">URL配置规则，点击这里查看说明</span>
                </dd>
            </dl>
            <dl>
                <dt>静态URL后缀</dt>
                <dd>
                    <asp:TextBox ID="staticextension" runat="server" CssClass="input small" datatype="*1-100" sucmsg=" " Text="html" />
                    <span class="Validform_checktip">扩展名，不包括“.”，访问或生成时将会替换此值，如：aspx、html</span>
                </dd>
            </dl>
            <dl>
                <dt>开启会员功能</dt>
                <dd>
                    <div class="rule-single-checkbox">
                        <asp:CheckBox ID="memberstatus" runat="server" />
                    </div>
                    <span class="Validform_checktip">关闭后关联会员的内容将失效</span>
                </dd>
            </dl>
            <dl>
                <dt>开启软删除</dt>
                <dd>
                    <div class="rule-single-checkbox">
                        <asp:CheckBox ID="chk_is_soft_delete" runat="server" Checked="true" />
                    </div>
                    <span class="Validform_checktip">开启后文章仅标记为删除状态</span>
                </dd>
            </dl>
            <dl>
                <dt>开启评论审核</dt>
                <dd>
                    <div class="rule-single-checkbox">
                        <asp:CheckBox ID="commentstatus" runat="server" Checked="true" />
                    </div>
                    <span class="Validform_checktip">开启后评论将会审核才显示</span>
                </dd>
            </dl>
            <dl>
                <dt>开启管理日志</dt>
                <dd>
                    <div class="rule-single-checkbox">
                        <asp:CheckBox ID="logstatus" runat="server" Checked="true" />
                    </div>
                    <span class="Validform_checktip">开启后将会记录管理员在后台的操作日志</span>
                </dd>
            </dl>
            <dl>
                <dt>是否开启网站</dt>
                <dd>
                    <div class="rule-single-checkbox">
                        <asp:CheckBox ID="webstatus" runat="server" Checked="true" />
                    </div>
                    <span class="Validform_checktip">关闭后网站前台将不能访问</span>
                </dd>
            </dl>
            <dl>
                <dt>网站关闭原因</dt>
                <dd>
                    <asp:TextBox ID="webclosereason" runat="server" CssClass="input" TextMode="MultiLine" />
                    <span class="Validform_checktip">支持HTML</span>
                </dd>
            </dl>
            <dl>
                <dt>网站统计代码</dt>
                <dd>
                    <asp:TextBox ID="webcountcode" runat="server" CssClass="input" TextMode="MultiLine" />
                    <span class="Validform_checktip">支持HTML</span>
                </dd>
            </dl>
        </div>
        <!--/功能权限设置-->

        <!--手机短信设置-->
        <div class="tab-content" style="display: none">
            <dl style="display:none">
                <dt>短信剩余数量</dt>
                <dd>
                    <asp:Label ID="labSmsCount" runat="server" />
                    <span class="Validform_checktip">尚未申请？<a href="http://sms.xycms" target="_blank">请点击这里注册</a></span>
                </dd>
            </dl>
            <dl>
                <dt>短信API地址</dt>
                <dd>
                    <asp:TextBox ID="smsapiurl" runat="server" CssClass="input normal" />
                    <span class="Validform_checktip">*以“http://”开头</span>
                </dd>
            </dl>
            <dl>
                <dt>平台登录账户</dt>
                <dd>
                    <asp:TextBox ID="smsusername" runat="server" CssClass="input txt" />
                    <span class="Validform_checktip">*短信平台注册的用户名</span>
                </dd>
            </dl>
            <dl>
                <dt>平台登录密码</dt>
                <dd>
                    <asp:TextBox ID="smspassword" runat="server" CssClass="input txt" TextMode="Password" />
                    <span class="Validform_checktip">*短信平台注册的密码</span>
                </dd>
            </dl>
            <dl>
                <dt>短信平台说明</dt>
                <dd>请不要使用系统默认账户test，因为它是公用的测试账号；<br />
                    请在短信平台修改账户资料中绑定签名方可使用短信功能；<br />
                    如果您尚未申请开通，<a href="http://sms.xycms" target="_blank">请点击这里注册</a>成功后填写您的用户名和密码均可正常使用。
                </dd>
            </dl>
        </div>
        <!--/手机短信设置-->

        <!--邮件发送设置-->
        <div class="tab-content" style="display: none">
            <dl>
                <dt>SMTP服务器</dt>
                <dd>
                    <asp:TextBox ID="emailsmtp" runat="server" CssClass="input normal" datatype="*0-100" sucmsg=" " />
                    <span class="Validform_checktip">*发送邮件的SMTP服务器地址</span>
                </dd>
            </dl>
            <dl>
                <dt>SSL加密连接</dt>
                <dd>
                    <div class="rule-single-checkbox">
                        <asp:CheckBox ID="emailssl" runat="server" />
                    </div>
                    <span class="Validform_checktip">*是否启用SSL加密连接</span>
                </dd>
            </dl>
            <dl>
                <dt>SMTP端口</dt>
                <dd>
                    <asp:TextBox ID="emailport" runat="server" CssClass="input small" datatype="n" sucmsg=" " Text="25" />
                    <span class="Validform_checktip">*SMTP服务器的端口，大部分服务商都支持25端口</span>
                </dd>
            </dl>
            <dl>
                <dt>发件人地址</dt>
                <dd>
                    <asp:TextBox ID="emailfrom" runat="server" CssClass="input normal" datatype="e" sucmsg=" " Text="test@126.com" />
                    <span class="Validform_checktip">*发件人的邮箱地址</span>
                </dd>
            </dl>
            <dl>
                <dt>邮箱账号</dt>
                <dd>
                    <asp:TextBox ID="emailusername" runat="server" CssClass="input normal" datatype="*0-100" sucmsg=" " />
                    <span class="Validform_checktip">*</span>
                </dd>
            </dl>
            <dl>
                <dt>邮箱密码</dt>
                <dd>
                    <asp:TextBox ID="emailpassword" runat="server" CssClass="input normal" datatype="*0-100" sucmsg=" " TextMode="Password" />
                    <span class="Validform_checktip">*</span>
                </dd>
            </dl>
            <dl>
                <dt>发件人昵称</dt>
                <dd>
                    <asp:TextBox ID="emailnickname" runat="server" CssClass="input normal" datatype="*0-50" sucmsg=" " />
                    <span class="Validform_checktip">*对方收到邮件时显示的昵称</span>
                </dd>
            </dl>
        </div>
        <!--/邮件发送设置-->

        <!--上传配置-->
        <div class="tab-content" style="display: none">
            <dl>
                <dt>文件上传目录</dt>
                <dd>
                    <asp:TextBox ID="filepath" runat="server" CssClass="input txt" datatype="*2-100" sucmsg=" " Text="upload" />
                    <span class="Validform_checktip">文件保存的目录名，自动创建根目录下【此配置已弃用】</span>
                </dd>
            </dl>
            <dl>
                <dt>文件保存方式</dt>
                <dd>
                    <div class="rule-single-select">
                        <asp:DropDownList ID="filesave" runat="server" datatype="*" sucmsg=" ">
                            <asp:ListItem Value="1">按年月日每天一个目录</asp:ListItem>
                            <asp:ListItem Value="2" Selected="True">按年月/日/存入不同目录</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </dd>
            </dl>
            <dl>
                <dt>文件上传类型</dt>
                <dd>
                    <asp:TextBox ID="fileextension" runat="server" CssClass="input txt400" datatype="*1-500" sucmsg=" " Text="gif,jpg,png,bmp,rar,zip,doc,docx,xls,xlsx,ppt,pptx,txt,pdf" />
                    <span class="Validform_checktip">以英文的逗号分隔开，如：“zip,rar”</span>
                </dd>
            </dl>
            <dl>
                <dt>视频上传类型</dt>
                <dd>
                    <asp:TextBox ID="videoextension" runat="server" CssClass="input txt400" datatype="*1-500" sucmsg=" " Text="flv,mp3,mp4,avi" />
                    <span class="Validform_checktip">以英文的逗号分隔开，如：“mp4,flv”</span>
                </dd>
            </dl>
            <dl>
                <dt>附件上传大小</dt>
                <dd>
                    <asp:TextBox ID="attachsize" runat="server" CssClass="input txt80" datatype="n" sucmsg=" " Text="51200" />
                    KB
      <span class="Validform_checktip">超过设定的文件大小不予上传，0不限制</span>
                </dd>
            </dl>
            <dl>
                <dt>视频上传大小</dt>
                <dd>
                    <asp:TextBox ID="videosize" runat="server" CssClass="input txt80" datatype="n" sucmsg=" " Text="102400" />
                    KB
      <span class="Validform_checktip">超过设定的文件大小不予上传，0不限制</span>
                </dd>
            </dl>
            <dl>
                <dt>图片上传大小</dt>
                <dd>
                    <asp:TextBox ID="imgsize" runat="server" CssClass="input txt80" datatype="n" sucmsg=" " Text="10240" />
                    KB
      <span class="Validform_checktip">超过设定的图片大小不予上传，0不限制</span>
                </dd>
            </dl>
            <dl>
                <dt>图片最大尺寸</dt>
                <dd>
                    <asp:TextBox ID="imgmaxheight" runat="server" CssClass="input small" datatype="n" sucmsg=" " Text="800" />
                    ×
      <asp:TextBox ID="imgmaxwidth" runat="server" CssClass="input small" datatype="n" sucmsg=" " Text="800" />
                    px
      <span class="Validform_checktip">左边高度，右边宽度，超出自动裁剪，0为不受限制</span>
                </dd>
            </dl>
            <dl>
                <dt>缩略图生成尺寸</dt>
                <dd>
                    <asp:TextBox ID="thumbnailheight" runat="server" CssClass="input small" datatype="n" sucmsg=" " Text="300" />
                    ×
      <asp:TextBox ID="thumbnailwidth" runat="server" CssClass="input small" datatype="n" sucmsg=" " Text="300" />
                    px
      <span class="Validform_checktip">左边高度，右边宽度，0为不生成缩略图</span>
                </dd>
            </dl>
            <dl>
                <dt>关联删除</dt>
                <dd>
                    <div class="rule-single-checkbox">
                        <asp:CheckBox ID="chk_is_delete_articewithimg" runat="server" />
                    </div>
                    <span class="Validform_checktip">开启后，删除文章(原文)同时会删除其中的附件、相册和图片，会影响复制的文章</span>
                </dd>
            </dl>
            <dl>
                <dt>图片水印类型</dt>
                <dd>
                    <div class="rule-multi-radio">
                        <asp:RadioButtonList ID="watermarktype" runat="server" RepeatDirection="Horizontal" RepeatLayout="Flow">
                            <asp:ListItem Value="0" Selected="True">关闭水印</asp:ListItem>
                            <asp:ListItem Value="1">文字水印</asp:ListItem>
                            <asp:ListItem Value="2">图片水印</asp:ListItem>
                        </asp:RadioButtonList>
                    </div>
                </dd>
            </dl>
            <dl>
                <dt>图片水印位置</dt>
                <dd>
                    <div class="rule-multi-radio">
                        <asp:RadioButtonList ID="watermarkposition" runat="server" RepeatDirection="Horizontal" RepeatLayout="Flow">
                            <asp:ListItem Value="1">左上</asp:ListItem>
                            <asp:ListItem Value="2">中上</asp:ListItem>
                            <asp:ListItem Value="3">右上</asp:ListItem>
                            <asp:ListItem Value="4">左中</asp:ListItem>
                            <asp:ListItem Value="5">居中</asp:ListItem>
                            <asp:ListItem Value="6">右中</asp:ListItem>
                            <asp:ListItem Value="7">左下</asp:ListItem>
                            <asp:ListItem Value="8">中下</asp:ListItem>
                            <asp:ListItem Value="9" Selected="True">右下</asp:ListItem>
                        </asp:RadioButtonList>
                    </div>
                </dd>
            </dl>
            <dl>
                <dt>图片生成质量</dt>
                <dd>
                    <asp:TextBox ID="watermarkimgquality" runat="server" CssClass="input small" datatype="n" sucmsg=" " Text="80" />
                    <span class="Validform_checktip">只适用于加水印的jpeg格式图片.取值范围 0-100, 0质量最低, 100质量最高, 默认80</span>
                </dd>
            </dl>
            <dl>
                <dt>图片水印文件</dt>
                <dd>
                    <asp:TextBox ID="watermarkpic" runat="server" CssClass="input txt" datatype="s2-100" sucmsg=" " Text="watermark.png" />
                    <span class="Validform_checktip">相对于站点目录，如图片不存在将无效</span>
                </dd>
            </dl>
            <dl>
                <dt>水印透明度</dt>
                <dd>
                    <asp:TextBox ID="watermarktransparency" runat="server" CssClass="input small" datatype="n" sucmsg=" " Text="5" />
                    <span class="Validform_checktip">取值范围1--10 (10为不透明)</span>
                </dd>
            </dl>
            <dl>
                <dt>水印文字</dt>
                <dd>
                    <asp:TextBox ID="watermarktext" runat="server" CssClass="input txt" datatype="s2-100" sucmsg=" " Text="学云科技" />
                    <span class="Validform_checktip">文字水印的内容</span>
                </dd>
            </dl>
            <dl>
                <dt>文字字体</dt>
                <dd>
                    <div class="rule-single-select up">
                        <asp:DropDownList ID="watermarkfont" runat="server">
                            <asp:ListItem Value="Arial">Arial</asp:ListItem>
                            <asp:ListItem Value="Arial Black">Arial Black</asp:ListItem>
                            <%-- <asp:ListItem Value="Batang">Batang</asp:ListItem>
                            <asp:ListItem Value="BatangChe">BatangChe</asp:ListItem>
                            <asp:ListItem Value="Comic Sans MS">Comic Sans MS</asp:ListItem>
                            <asp:ListItem Value="Courier New">Courier New</asp:ListItem>
                            <asp:ListItem Value="Dotum">Dotum</asp:ListItem>
                            <asp:ListItem Value="DotumChe">DotumChe</asp:ListItem>
                            <asp:ListItem Value="Estrangelo Edessa">Estrangelo Edessa</asp:ListItem>
                            <asp:ListItem Value="Franklin Gothic Medium">Franklin Gothic Medium</asp:ListItem>
                            <asp:ListItem Value="Gautami">Gautami</asp:ListItem>
                            <asp:ListItem Value="Georgia">Georgia</asp:ListItem>
                            <asp:ListItem Value="Gulim">Gulim</asp:ListItem>
                            <asp:ListItem Value="GulimChe">GulimChe</asp:ListItem>
                            <asp:ListItem Value="Gungsuh">Gungsuh</asp:ListItem>
                            <asp:ListItem Value="GungsuhChe">GungsuhChe</asp:ListItem>
                            <asp:ListItem Value="Impact">Impact</asp:ListItem>
                            <asp:ListItem Value="Latha">Latha</asp:ListItem>
                            <asp:ListItem Value="Lucida Console">Lucida Console</asp:ListItem>
                            <asp:ListItem Value="Lucida Sans Unicode">Lucida Sans Unicode</asp:ListItem>
                            <asp:ListItem Value="Mangal">Mangal</asp:ListItem>
                            <asp:ListItem Value="Marlett">Marlett</asp:ListItem>
                            <asp:ListItem Value="Microsoft Sans Serif">Microsoft Sans Serif</asp:ListItem>
                            <asp:ListItem Value="MingLiU">MingLiU</asp:ListItem>
                            <asp:ListItem Value="MS Gothic">MS Gothic</asp:ListItem>
                            <asp:ListItem Value="MS Mincho">MS Mincho</asp:ListItem>
                            <asp:ListItem Value="MS PGothic">MS PGothic</asp:ListItem>
                            <asp:ListItem Value="MS PMincho">MS PMincho</asp:ListItem>
                            <asp:ListItem Value="MS UI Gothic">MS UI Gothic</asp:ListItem>
                            <asp:ListItem Value="MV Boli">MV Boli</asp:ListItem>
                            <asp:ListItem Value="Palatino Linotype">Palatino Linotype</asp:ListItem>
                            <asp:ListItem Value="PMingLiU">PMingLiU</asp:ListItem>
                            <asp:ListItem Value="Raavi">Raavi</asp:ListItem>
                            <asp:ListItem Value="Shruti">Shruti</asp:ListItem>
                            <asp:ListItem Value="Sylfaen">Sylfaen</asp:ListItem>
                            <asp:ListItem Value="Symbol">Symbol</asp:ListItem>
                            <asp:ListItem Value="Trebuchet MS">Trebuchet MS</asp:ListItem>
                            <asp:ListItem Value="Tunga">Tunga</asp:ListItem>
                            <asp:ListItem Value="Verdana">Verdana</asp:ListItem>
                            <asp:ListItem Value="Webdings">Webdings</asp:ListItem>
                            <asp:ListItem Value="Wingdings">Wingdings</asp:ListItem>
                            <asp:ListItem Value="Tahoma" Selected="True">Tahoma</asp:ListItem>--%>
                            <asp:ListItem Value="Times New Roman">Times New Roman</asp:ListItem>
                            <asp:ListItem Value="宋体">宋体</asp:ListItem>
                            <asp:ListItem Value="新宋体">新宋体</asp:ListItem>
                            <asp:ListItem Value="仿宋_GB2312">仿宋_GB2312</asp:ListItem>
                            <asp:ListItem Value="楷体_GB2312">楷体_GB2312</asp:ListItem>
                            <asp:ListItem Value="黑体">黑体</asp:ListItem>
                            <asp:ListItem Value="微软雅黑">微软雅黑</asp:ListItem>
                            <asp:ListItem Value="Microsoft YaHei">Microsoft YaHei</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <asp:TextBox ID="watermarkfontsize" runat="server" CssClass="input small" datatype="n" sucmsg=" " Text="16" />px
                    <span class="Validform_checktip">*文字水印的字体和大小 </span>
                </dd>
            </dl>
        </div>
        <!--/上传配置-->


        <!--敏感词过滤-->
        <div class="tab-content" style="display: none">
            <dl>
                <dt>网站自定义敏感词</dt>
                <dd>
                    <div>
                        <asp:TextBox ID="txtMaskWords" runat="server" CssClass="input normal" TextMode="MultiLine" Width="600" Height="200" sucmsg=" " Text="法轮|六合彩|达赖|针孔" />
                    </div>
                    <span class="Validform_checktip">多个关键词使用英文竖线 | 分隔</span>
                </dd>
            </dl>
            <dl style="display: none;">
                <dt>使用系统敏感词库</dt>
                <dd>
                    <div class="rule-multi-checkbox">
                        <asp:CheckBoxList ID="cblUseSystemMask" runat="server" RepeatDirection="Horizontal" RepeatLayout="Flow">
                            <asp:ListItem Value="1">暴恐</asp:ListItem>
                            <asp:ListItem Value="2">反动</asp:ListItem>
                            <asp:ListItem Value="3">色情</asp:ListItem>
                            <asp:ListItem Value="4">贪腐</asp:ListItem>
                        </asp:CheckBoxList>
                    </div>
                    <span class="Validform_checktip">系统自带上千敏感词库</span>
                </dd>
            </dl>
            <dl>
                <dt>作用范围</dt>
                <dd>
                    <div class="rule-multi-checkbox">
                        <asp:CheckBoxList ID="cblMaskRang" runat="server" RepeatDirection="Horizontal" RepeatLayout="Flow">
                            <asp:ListItem Value="1" Selected="True">文章</asp:ListItem>
                            <asp:ListItem Value="2" Selected="True">评论</asp:ListItem>
                        </asp:CheckBoxList>
                    </div>
                    <span class="Validform_checktip"></span>
                </dd>
            </dl>
            <dl>
                <dt>启用过滤</dt>
                <dd>
                    <div class="rule-single-checkbox">
                        <asp:CheckBox ID="chk_is_Mask" runat="server" />
                    </div>
                    <span class="Validform_checktip"></span>
                </dd>
            </dl>
        </div>
        <!--/敏感词过滤-->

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
