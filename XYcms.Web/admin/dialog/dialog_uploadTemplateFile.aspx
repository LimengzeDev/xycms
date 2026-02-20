<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="dialog_uploadTemplateFile.aspx.cs" Inherits="XYcms.Web.admin.dialog.dialog_uploadTemplateFile" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="width=device-width,minimum-scale=1.0,maximum-scale=1.0,initial-scale=1.0,user-scalable=no" />
    <meta name="apple-mobile-web-app-capable" content="yes" />
    <title>上传模板文件</title>
    <link href="../skin/default/style.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="../../scripts/jquery/jquery-1.11.2.min.js"></script>
    <script type="text/javascript" charset="utf-8" src="../../scripts/webuploader/webuploader.min.js"></script>
    <script type="text/javascript" charset="utf-8" src="../js/uploadTemplate.js"></script>

    <%--    <link href="/uploadify/uploadify.css" rel="stylesheet" type="text/css" />
    <script src="/uploadify/jquery.uploadify-3.1.min.js" type="text/javascript"></script>--%>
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

        .div-content dl dt { width: 100px; }
        .div-content dl dd { margin-left: 120px; }
        .option { position: fixed; bottom: 0px; width: 100%; }
    </style>

    <script type="text/javascript">
        var api = top.dialog.get(window); //获取父窗体对象
        function CloseDialog(flag) {
            api.close(flag).remove();
        }


        $(function () {
            //设置按钮及事件
            api.button([{
                value: '完成',
                callback: function () {
                    CloseDialog(1);
                    return false;
                },
                autofocus: true
            }, {
                value: '取消',
                callback: function () { }
            }
            ]);

            //初始化上传
            var fileTypeExts = "bmp,gif,jpg,jpeg,png,ico,svg,htm,html,txt,less,scss,css,js,xml,json,swf,eot,ttf,woff,doc,docx,xls,xlsx,ppt,pptx,pdf,zip,rar";
            $(".upload-box").InitUploader({
                multiple:true,
                btntext: "选择文件…",
                sendurl: "/tools/template_upload.ashx",
                swf: "/scripts/webuploader/uploader.swf",
                formData: { "uploadPath": "<%=path%>" },
                filetypes: fileTypeExts,
                callback: function (file, data) {
                    if (data.code == '1') {
                        //记录日志
                        $.post("/tools/admin_ajax.ashx?action=AddLog", "type=Add&log=<%=log%>：" + data.fileName, function (msg) { });

                        var uploadItem = $("#upload-template").clone().show();
                        uploadItem.attr("id", file.id);
                        uploadItem.find("#fileName").html(data.fileName + "(" + data.filezize + ")");
                        $("#upload-queue").append(uploadItem);
                    }
                }
            });


    
<%--            
        //flash上传（旧版本，已废弃）

            //文件上传全局配置
            var settings = {
                //指定swf文件
                'swf': '/uploadify/uploadify.swf',
                //后台处理的页面
                'uploader': '/tools/template_upload.ashx',
                //按钮显示的文字
                'buttonText': '选择文件',
                //显示的高度和宽度，默认 height 30；width 120
                'height': 25,
                'width': 80,
                //上传文件的类型  默认为所有文件    'All Files'  ;  '*.*'
                //在浏览窗口底部的文件类型下拉菜单中显示的文本
                //'fileTypeDesc': 'Image Files',
                //允许上传的文件后缀
                'fileTypeExts': '*.bmp; *.gif; *.jpg; *.jpeg; *.png; *.ico; *.html; *.htm; *.txt; *.css; *.js; *.xml;*.swf;*.eot;*.ttf;*.woff;',
                //上传文件页面中，你想要用来作为文件队列的元素的id, 默认为false  自动生成,  不带#
                //'queueID': 'fileQueue',
                //选择文件后自动上传
                'auto': true,
                //设置为true将允许选择多个文件
                'multi': true,
                'fileSizeLimit': '10MB',
                //上传数量
                'queueSizeLimit': 100,
                'removeCompleted': true,
                'removeTimeout': 1,
                //接管系统事件
                'overrideEvents': ['onSelectError', 'onDialogClose'],
                //返回一个错误，选择文件的时候触发
                'onSelectError': function (file, errorCode, errorMsg) {
                    switch (errorCode) {
                        case -100:
                            alert("上传的文件数量已经超出系统限制的" + $('.uploadify').uploadify('settings', 'queueSizeLimit') + "个文件！");
                            return false;
                            break;
                        case -110:
                            alert("文件 [" + file.name + "] 大小超出系统限制的" + $('.uploadify').uploadify('settings', 'fileSizeLimit') + "大小！");
                            return false;
                            break;
                        case -120:
                            alert("文件 [" + file.name + "] 大小异常！");
                            break;
                        case -130:
                            alert("文件 [" + file.name + "] 类型不正确！");
                            break;
                    }
                }
            };

            //上传
            $("#uploadify1").uploadify($.extend({}, settings, {
                "onUploadStart": function (file) {
                    //动态传参数，更新或设置settings
                    $("#uploadify1").uploadify("settings", "formData", { "uploadPath": "<%=path%>" });
                },
                "onUploadSuccess": function (file, data, response) {
                    $('#' + file.id).find('.data').html(' 上传完毕');
                    var obj = $.parseJSON(data); //或者JSON.parse(data);
                    if (obj.code == "1") {
                        //记录日志
                        $.post("/tools/admin_ajax.ashx?action=AddLog", "type=Add&log=<%=log%>：" + file.name, function (msg) { });
                    }
                    else
                        jsprint(obj.msg);
                }
            }));--%>

        });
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
<%--                    <div class="cancel">
                        <a href="javascript:void(0)" onclick="UploadCancel()">X</a>
                    </div>--%>
                    <span id="fileName" class="fileName"></span>
                    <span class="data">上传完毕</span>
                    <div class="upload-progress">
                        <div class="upload-progress-bar" style="width: 100%;">
                            <!--Progress Bar-->
                        </div>
                    </div>
                </div>
            </div>


        </div>
    </form>
</body>
</html>
