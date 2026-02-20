<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="dialog_plugin_update.aspx.cs" Inherits="XYcms.Web.admin.dialog.dialog_plugin_update" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="width=device-width,minimum-scale=1.0,maximum-scale=1.0,initial-scale=1.0,user-scalable=no" />
    <meta name="apple-mobile-web-app-capable" content="yes" />
    <title>插件更新</title>
    <link href="../skin/default/style.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="../../scripts/jquery/jquery-1.11.2.min.js"></script>
    <script type="text/javascript" charset="utf-8" src="../../scripts/webuploader/webuploader.min.js"></script>
    <script type="text/javascript" charset="utf-8" src="../js/uploadTemplate.js"></script>

<%--    <link href="/uploadify/uploadify.css" rel="stylesheet" type="text/css" />
    <script src="/uploadify/jquery.uploadify-3.1.min.js" type="text/javascript"></script>--%>

    <script type="text/javascript" charset="utf-8" src="../js/common.js"></script>

    <style type="text/css">
        .div-content { padding: 0; font-size: 12px; color: #666; }
        .upload-box { margin-bottom: 5px }
        .webuploader-pick { width: 220px; background-color: #666; color: #fff; border-radius: 20px; }
        .upload-queue { margin-bottom: 1em; }
        .upload-queue-item {display: none; background-color: #F5F5F5; -webkit-border-radius: 3px; -moz-border-radius: 3px; border-radius: 3px; font: 11px Verdana, Geneva, sans-serif; margin-top: 5px; max-width: 350px; padding: 10px; }
        .upload-error { background-color: #FDE5DD !important; }
        .upload-queue-item .cancel a { background: url('/images/cancel.png') 0 0 no-repeat; float: right; height: 16px; text-indent: -9999px; width: 16px; }
        .upload-queue-item.completed { background-color: #E5E5E5; }
        .upload-progress { background-color: #E5E5E5; margin-top: 10px; width: 100%; }
        .upload-progress-bar { background-color: #0099FF; height: 3px; width: 1px; }

        .div-content dl dt { width: 140px; }
        .div-content dl dd { margin-left: 160px; }
        .option { position: fixed; bottom: 0px; width: 100%; }
    </style>

    <script type="text/javascript">
        var api = top.dialog.get(window); //获取父窗体对象
        function CloseDialog(flag) {
            api.close(flag).remove();
        }


        //取消上传
        function UploadCancel() {
            //暂不做删除临时文件处理
            $("#hid_upload_templetPath").val("");
            $("#fileName").html("");
            $("#upload-template").hide();
        }

        $(function () {

            //设置按钮及事件
            //api.button([{
            //    value: '确定',
            //    callback: function () {
            //        CloseDialog($("#hid_upload_templetPath").val());
            //        return false;
            //    },
            //    autofocus: true
            //}, {
            //    value: '取消',
            //    callback: function () { }
            //}
            //]);


            //初始化上传
            $(".upload-box").InitUploader({
                btntext: "选择zip文件（文件名即为目录名）…",
                sendurl: "/tools/template_upload.ashx",
                swf: "/scripts/webuploader/uploader.swf",
                //formData: { "uploadPath": "<%=path%>" },
                formData: { "uploadPath": "/temp/" },
                filetypes: "zip",
                callback: function (file, data) {
                    if (data.code == '1') {
                        $("#hid_upload_templetPath").val(data.filePath);
                        $("#fileName").html(data.fileName + "(" + data.filezize + ")");
                        $("#upload-template").show();
                    } 
                }
            });

        });


<%--
        //flash上传（旧版本，已废弃）
        
        $(function () {
            //文件上传全局配置
            var settings = {
                //指定swf文件
                'swf': '/uploadify/uploadify.swf',
                //后台处理的页面
                'uploader': '/tools/template_upload.ashx',
                //按钮显示的文字
                'buttonText': '选择zip文件（文件名即为目录名）',
                //显示的高度和宽度，默认 height 30；width 120
                'height': 25,
                'width': 200,
                //上传文件的类型  默认为所有文件    'All Files'  ;  '*.*'
                //在浏览窗口底部的文件类型下拉菜单中显示的文本
                //'fileTypeDesc': 'Image Files',
                //允许上传的文件后缀
                'fileTypeExts': '*.zip;',
                //上传文件页面中，你想要用来作为文件队列的元素的id, 默认为false  自动生成,  不带#
                //'queueID': 'fileQueue',
                //选择文件后自动上传
                'auto': true,
                //设置为true将允许选择多个文件
                'multi': false,
                'fileSizeLimit': '50MB',
                //上传数量
                'uploadLimit': 1,//限制总的文件数量
                'queueSizeLimit': 1,//限制每次选择的文件数量
                'removeCompleted': false,
                'removeTimeout': 1,
                //接管系统事件
                'overrideEvents': ['onSelectError', 'onUploadError', 'onDialogClose'],
                //返回一个错误，选择文件的时候触发
                'onSelectError': function (file, errorCode, errorMsg) {
                    switch (errorCode) {
                        case -100:
                            alert("上传的文件数量已经超出系统限制的" + $('.uploadify').uploadify('settings', 'queueSizeLimit') + "个文件！");
                            break;
                        case -110:
                            alert("文件 [" + file.name + "] 大小超出系统限制的" + $('.uploadify').uploadify('settings', 'fileSizeLimit') + "大小！");
                            break;
                        case -120:
                            alert("文件 [" + file.name + "] 大小异常！");
                            break;
                        case -130:
                            alert("文件 [" + file.name + "] 类型不正确！");
                            break;
                    }
                    return;
                },
                'onUploadError': function (file, errorCode, errorMsg) {
                    //switch (errorCode) {
                    //    case SWFUpload.UPLOAD_ERROR.UPLOAD_LIMIT_EXCEEDED:
                    //        alert('111-The upload limit has been reached (' + errorMsg + ').');
                    //        break;
                    //}
                    return;
                },
                'onDialogClose': function (queueData) {
                    console.log(queueData.filesSelected + '\n' + queueData.filesQueued + '\r\n' + queueData.filesReplaced + '\r\n' + queueData.filesCancelled + '\r\n' + queueData.filesErrored);
                    return;
                },
                //检测FLASH失败调用  
                'onFallback': function () {
                    alert("您未安装FLASH控件，无法上传！请安装FLASH控件后再试。");
                }
            };

            //上传
            $("#uploadify1").uploadify($.extend({}, settings, {
                "onUploadStart": function (file) {
                    //置空
                    $("#hid_upload_templetPath").val("");

                    //动态传参数，更新或设置settings
                    $("#uploadify1").uploadify("settings", "formData", { "uploadPath": "/temp/" });
                },
                "onUploadSuccess": function (file, data, response) {
                    $('#' + file.id).find('.data').html(' 上传完毕');
                    var obj = $.parseJSON(data); //或者JSON.parse(data);
                    if (obj.code == "1") {
                        $("#hid_upload_templetPath").val(obj.filePath);
                    }
                    else
                        jsprint(obj.msg);
                }
            }));

        });--%>

    </script>
 
</head>

<body>
    <form id="form1" runat="server">
        <div class="div-content">
            <%--文件上传--%>
            <%--<input type="file" name="uploadify" class="uploadify" id="uploadify1" />--%>

            
            <div class="upload-box"></div>

            <div id="upload-queue" class="upload-queue">
                <div id="upload-template" class="upload-queue-item">
                    <div class="cancel">
                        <a href="javascript:void(0)" onclick="UploadCancel()">X</a>
                    </div>
                    <span id="fileName" class="fileName"></span>
                    <span class="data">上传完毕</span>
                    <div class="upload-progress">
                        <div class="upload-progress-bar" style="width: 100%;">
                            <!--Progress Bar-->
                        </div>
                    </div>
                </div>
            </div>


            <asp:HiddenField ID="hid_upload_templetPath" runat="server" />


            <div class="option">
                <div class="tips">
                    <p>1、不上传插件更新包，也可执行下面更新选项</p>
                    <p>2、如果上传插件更新包，会替换现有的目录和文件</p>
                </div>
                <dl>
                    <dt>更新DLL文件(bin目录)</dt>
                    <dd>
                        <div class="rule-single-checkbox">
                            <asp:CheckBox ID="chk_update_dll" runat="server" Checked="true" />
                        </div>
                        <span class="Validform_checktip"></span>
                    </dd>
                </dl>
                <dl>
                    <dt>生成模板(templet目录)</dt>
                    <dd>
                        <div class="rule-single-checkbox">
                            <asp:CheckBox ID="chk_update_templete" runat="server" />
                        </div>
                        <span class="Validform_checktip"></span>
                    </dd>
                </dl>      
                <dl>
                    <dt>更新URL重写(urls节点)</dt>
                    <dd>
                        <div class="rule-single-checkbox">
                            <asp:CheckBox ID="chk_update_urls" runat="server" />
                        </div>
                        <span class="Validform_checktip"></span>
                    </dd>
                </dl>
                <dl>
                    <dt>更新后台导航(menu节点)</dt>
                    <dd>
                        <div class="rule-single-checkbox">
                            <asp:CheckBox ID="chk_update_menu" runat="server" />
                        </div>
                        <span class="Validform_checktip"></span>
                    </dd>
                </dl>      
                <dl style="margin-top:10px;">
                <dt></dt>
                <dd style="text-align:right">
                    <asp:Button ID="btnUpdate" runat="server" Text="更新插件" CssClass="btn" OnClick="btnUpdate_Click" />
                    <input id="btnClose" type="button" value="取消" class="btn gray" onclick="CloseDialog()" />
                </dd>
            </dl>
            </div>
        </div>
    </form>
</body>
</html>
