/*******************************************************************************
* KindEditor - WYSIWYG HTML Editor for Internet
* Copyright (C) 2006-2011 kindsoft.net
*
* @author Roddy <luolonghao@gmail.com>
* @site http://www.kindsoft.net/
* @licence http://www.kindsoft.net/license.php
*******************************************************************************/

KindEditor.plugin('media', function (K) {
    var self = this, name = 'media', lang = self.lang(name + '.'),
        allowMediaUpload = K.undef(self.allowMediaUpload, true),
        allowFileManager = K.undef(self.allowFileManager, false),
        formatUploadUrl = K.undef(self.formatUploadUrl, true),
        extraParams = K.undef(self.extraFileUploadParams, {}),
        filePostName = K.undef(self.filePostName, 'imgFile'),
        allowMediaSize = K.undef(self.allowMediaSize, 20), // 20M
        uploadJson = K.undef(self.uploadJson, self.basePath + 'php/upload_json.php'),
        showLocal = false;//当前是否选择本地文件上传

    self.plugin.media = {
        edit: function () {
            var html = [
                '<div style="padding:20px;">',
                //url
                '<div class="ke-dialog-row">',
                '<label for="keUrl" style="width:60px;">' + lang.url + '</label>',
                '<input class="ke-input-text" type="text" id="keUrl" name="url" value="http://" style="width:160px;" /> &nbsp;',
                '<input type="button" class="ke-upload-button" value="' + lang.upload + '" /> &nbsp;',
                '<span class="ke-button-common ke-button-outer">',
                '<input type="button" class="ke-button-common ke-button" name="viewServer" value="' + lang.viewServer + '" />',
                '</span>',
                '</div>',
                //width
                '<div class="ke-dialog-row">',
                '<label for="keWidth" style="width:60px;">' + lang.width + '</label>',
                '<input type="text" id="keWidth" class="ke-input-text ke-input-number" name="width" value="650" maxlength="4" />',
                '</div>',
                //height
                '<div class="ke-dialog-row">',
                '<label for="keHeight" style="width:60px;">' + lang.height + '</label>',
                '<input type="text" id="keHeight" class="ke-input-text ke-input-number" name="height" value="366" maxlength="4" />',
                '<a href="javascript:void(0);" name="VideoHelp" style="margin-left:140px">查看视频转码指南</a>',
                '</div>',
                //autostart
                //'<div class="ke-dialog-row">',
                //'<label for="keAutostart">' + lang.autostart + '</label>',
                //'<input type="checkbox" id="keAutostart" name="autostart" value="" /> ',
                //'</div>',
                //allowFullscreen
                //'<div class="ke-dialog-row">',
                //'<label for="keAllowFullscreen">' + lang.allowFullscreen + '</label>',
                //'<input type="checkbox" id="keAllowFullscreen" name="allowFullscreen" checked="checked"  value="true" /> ',
                //'</div>',
                '</div>'
            ].join('');
            var dialog = self.createDialog({
                name: name,
                width: 450,
                height: 230,
                title: self.lang(name),
                body: html,
                yesBtn: {
                    name: self.lang('yes'),
                    click: function (e) {
                        //Jayter changes
                        if (dialog.isLoading) {
                            return;
                        }
                        var url = K.trim(urlBox.val()),
                            width = widthBox.val(),
                            height = heightBox.val();
                        if (url == 'http://' || K.invalidUrl(url)) {
                            alert(self.lang('invalidUrl'));
                            urlBox[0].focus();
                            return;
                        }
                        if (!/^\d*$/.test(width)) {
                            alert(self.lang('invalidWidth'));
                            widthBox[0].focus();
                            return;
                        }
                        if (!/^\d*$/.test(height)) {
                            alert(self.lang('invalidHeight'));
                            heightBox[0].focus();
                            return;
                        }
                        //Jayter changes
                        //选择本地文件，则执行上传
                        if (showLocal) {
                            if (uploadbutton.fileBox.val() == '') {
                                alert(self.lang('pleaseSelectFile'));
                                return;
                            }
                            dialog.showLoading(self.lang('uploadLoading'));
                            uploadbutton.submit();
                            return;
                        }

                        clickFn.call(self, url);
                    }
                }
            }),
                div = dialog.div,
                urlBox = K('[name="url"]', div),
                viewServerBtn = K('[name="viewServer"]', div),
                VideoHelpBtn = K('[name="VideoHelp"]', div),
                widthBox = K('[name="width"]', div),
                heightBox = K('[name="height"]', div),
                //autostartBox = K('[name="autostart"]', div),
                clickFn = function (url) {
                    var html = K.mediaImg(self.themesPath + 'common/blank.gif', {
                        src: url,
                        url: url,
                        type: K.mediaType(url),
                        width: widthBox.val(),
                        height: heightBox.val(),
                        //autostart : autostartBox[0].checked ? 'true' : 'false',
                        loop: 'true'
                    });
                    self.insertHtml(html).hideDialog().focus();
                };

            //autostartBox = K('[name="autostart"]', div);
            //allowFullscreenBox = K('[name="allowFullscreen"]', div);
            urlBox.val('http://');
            if (allowMediaUpload) {
                var uploadbutton = K.uploadbutton({
                    button: K('.ke-upload-button', div)[0],
                    fieldName: filePostName,
                    extraParams: extraParams,
                    url: K.addParam(uploadJson, 'dir=media'),
                    afterUpload: function (res) {
                        dialog.hideLoading();
                        if (res.code === 0) {
                            var url = res.url;
                            if (formatUploadUrl) {
                                url = K.formatUrl(url, 'absolute');
                            }
                            urlBox.val(url);
                            if (self.afterUpload) {
                                self.afterUpload.call(self, url, res, name);
                            }
                            alert(self.lang('uploadSuccess'));
                            //上传成功后，将html插入到编辑器
                            clickFn.call(self, url);
                        } else {
                            alert(res.msg);
                        }
                    },
                    afterError: function (html) {
                        dialog.hideLoading();
                        self.errorDialog(html);
                    }
                });
                uploadbutton.fileBox.change(function (e) {
                    if (allowMediaSize>0 && e.target.files[0].size / 1024 / 1024 > allowMediaSize) {
                        alert(K.tmpl(self.lang('uploadSizeLimit'), { size: allowMediaSize }));
                    } else if (e.target.files[0].type != 'video/mp4') {
                        alert(self.lang('invalidMedia'));
                    } else {
                        /* 点击确定按钮才上传文件 */
                        //dialog.showLoading(self.lang('uploadLoading'));
                        //uploadbutton.submit();
                        showLocal = true;
                        urlBox.val(uploadbutton.fileBox.val());
                    }
                });
            } else {
                K('.ke-upload-button', div).hide();
            }

            if (allowFileManager) {
                viewServerBtn.click(function (e) {
                    self.loadPlugin('filemanager', function () {
                        self.plugin.filemanagerDialog({
                            viewType: 'LIST',
                            dirName: 'media',
                            clickFn: function (url, title) {
                                if (self.dialogs.length > 1) {
                                    K('[name="url"]', div).val(url);
                                    if (self.afterSelectFile) {
                                        self.afterSelectFile.call(self, url);
                                    }
                                    showLocal = false;//jayter
                                    self.hideDialog();
                                }
                            }
                        });
                    });
                });
            } else {
                viewServerBtn.hide();
            }

            //视频转码指南
            VideoHelpBtn.click(function (e) {
                var htmlHelp = '<div>' +
                    '<iframe class="ke-textarea" frameborder="0" src="/help/VideoTranscode.html" style="width:980px;height:600px;border: none;"></iframe>' +
                    '</div>';

                self.createDialog({
                    name: 'VideoHelp',
                    width: 980,
                    title: '视频转码指南',
                    body: htmlHelp
                });
            });

            var img = self.plugin.getSelectedMedia();
            if (img) {
                showLocal = false;//编辑时，重置当前是否选择本地文件上传
                var attrs = K.mediaAttrs(img.attr('data-ke-tag'));
                //urlBox.val(attrs.src);			    
                if (attrs.flashvars != undefined) {
                    var s = attrs.flashvars.indexOf('=') + 1;
                    var e = attrs.flashvars.indexOf('&');
                    urlBox.val(attrs.flashvars.substring(s, e));
                }
                else {
                    urlBox.val(attrs.src);
                }

                widthBox.val(K.removeUnit(img.css('width')) || attrs.width || 0);
                heightBox.val(K.removeUnit(img.css('height')) || attrs.height || 0);
                //autostartBox[0].checked = (attrs.autostart === 'true');
                //allowFullscreenBox[0].checked = (attrs.allowFullscreen === 'true');
            }
            urlBox[0].focus();
            urlBox[0].select();
        },
        'delete': function () {
            self.plugin.getSelectedMedia().remove();
            // [IE] 删除图片后立即点击图片按钮出错
            self.addBookmark();
        }
    };
    self.clickToolbar(name, self.plugin.media.edit);
});
