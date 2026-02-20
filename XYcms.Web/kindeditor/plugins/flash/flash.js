/*******************************************************************************
* KindEditor - WYSIWYG HTML Editor for Internet
* Copyright (C) 2006-2011 kindsoft.net
*
* @author Roddy <luolonghao@gmail.com>
* @site http://www.kindsoft.net/
* @licence http://www.kindsoft.net/license.php
*******************************************************************************/

KindEditor.plugin('flash', function (K) {
    var self = this, name = 'flash', lang = self.lang(name + '.'),
        allowFlashUpload = K.undef(self.allowFlashUpload, true),
        allowFileManager = K.undef(self.allowFileManager, false),
        formatUploadUrl = K.undef(self.formatUploadUrl, true),
        extraParams = K.undef(self.extraFileUploadParams, {}),
        filePostName = K.undef(self.filePostName, 'imgFile'),
        uploadJson = K.undef(self.uploadJson, self.basePath + 'php/upload_json.php'),
        showLocal = false;//当前是否选择本地文件上传

    self.plugin.flash = {
        edit: function () {
            var html = [
                '<div style="padding:20px;">',
                '<div class="ke-dialog-row">',
                '<label for="keUrl" style="width:30px;">' + lang.url + '</label>',
                '<input class="ke-input-text" type="text" id="keUrl" name="url" value="" style="width:200px;" /> &nbsp;',
                '<input type="button" class="ke-upload-button" value="' + lang.upload + '" /> &nbsp;',
                '<span class="ke-button-common ke-button-outer">',
                '<input type="button" class="ke-button-common ke-button" name="viewServer" value="' + lang.viewServer + '" />',
                '</span>',
                '</div>',
                '<div class="ke-dialog-row">',
                '<label for="keWidth" style="width:30px;">' + lang.width + '</label>',
                '<input type="text" id="keWidth" class="ke-input-text ke-input-number" name="width" value="650" maxlength="4" /> ',
                '<label for="keWidth" style="width:20px;"></label>',
                '<label for="keHeight" style="width:30px;">' + lang.height + '</label>',
                '<input type="text" id="keHeight" class="ke-input-text ke-input-number" name="height" value="366" maxlength="4" /> ',
                '</div>',
                '<div class="ke-dialog-row">',
                '<label for="keWidth" style="width:50px;">自动播放</label>',
                '<input type="checkbox" id="keHeight" class="ke-input-text " name="height" /> ',
                '<label for="keWidth" style="width:20px;"></label>',
                '<label for="keWidth" style="width:50px;">静音播放</label>',
                '<input type="checkbox" id="keHeight" class="ke-input-text " name="height" /> ',
                '</div>',
                '<div class="ke-dialog-row">',
                //'<a href="javascript:void(0);" onclick="parent.OpenVideoHelp()" style="">查看视频转码指南</a>',
                '<a href="javascript:void(0);" name="VideoHelp" style="">查看视频转码指南</a>',
                '</div>',
                '</div>'
            ].join('');
            var dialog = self.createDialog({
                name: name,
                width: 450,
                title: self.lang(name),
                body: html,
                yesBtn: {
                    name: self.lang('yes'),
                    click: function (e) {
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
            clickFn = function (url) {
                var html = K.mediaImg(self.themesPath + 'common/blank.gif', {
                    flashvars: 'video=' + url,
                    src: '/scripts/ckplayer/ckplayer.swf',
                    url: url,
                    type: K.mediaType('.swf'),
                    width: widthBox.val(),
                    height: heightBox.val(),
                    allowScriptAccess: 'always',
                    allowfullscreen: 'true',
                    quality: 'high'
                });
                self.insertHtml(html).hideDialog().focus();
            };

            urlBox.val('http://');
            if (allowFlashUpload) {
                var uploadbutton = K.uploadbutton({
                    button: K('.ke-upload-button', div)[0],
                    fieldName: filePostName,
                    extraParams: extraParams,
                    url: K.addParam(uploadJson, 'dir=flash'),
                    afterUpload: function (data) {
                        dialog.hideLoading();
                        if (data.code === 0) {
                            var url = data.url;
                            if (formatUploadUrl) {
                                url = K.formatUrl(url, 'absolute');
                            }
                            urlBox.val(url);
                            if (self.afterUpload) {
                                self.afterUpload.call(self, url, data, name);
                            }
                            alert(self.lang('uploadSuccess'));
                            //上传成功后，将html插入到编辑器
                            clickFn.call(self, url);
                        } else {
                            alert(data.msg);
                        }
                    },
                    afterError: function (html) {
                        dialog.hideLoading();
                        self.errorDialog(html);
                    }
                });
                uploadbutton.fileBox.change(function (e) {
                    //dialog.showLoading(self.lang('uploadLoading'));
                    //uploadbutton.submit();

                    showLocal = true;
                    urlBox.val(uploadbutton.fileBox.val());
                });
            } else {
                K('.ke-upload-button', div).hide();
            }
            if (allowFileManager) {
                viewServerBtn.click(function (e) {
                    self.loadPlugin('filemanager', function () {
                        self.plugin.filemanagerDialog({
                            viewType: 'LIST',
                            dirName: 'flash',
                            clickFn: function (url, title) {
                                if (self.dialogs.length > 1) {
                                    K('[name="url"]', div).val(url);
                                    if (self.afterSelectFile) {
                                        self.afterSelectFile.call(self, url);
                                    }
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

            var img = self.plugin.getSelectedFlash();
            if (img) {
                showLocal = false;//编辑时，重置当前是否选择本地文件上传
                var attrs = K.mediaAttrs(img.attr('data-ke-tag'));

                if (attrs.flashvars != undefined) {
                    var s = attrs.flashvars.indexOf('=') + 1;
                    var e = attrs.flashvars.indexOf('&');
                    urlBox.val(attrs.flashvars.substring(s, e));
                }
                else
                    urlBox.val(attrs.src);

                widthBox.val(K.removeUnit(img.css('width')) || attrs.width || 0);
                heightBox.val(K.removeUnit(img.css('height')) || attrs.height || 0);
            }
            urlBox[0].focus();
            urlBox[0].select();
        },
        'delete': function () {
            self.plugin.getSelectedFlash().remove();
            self.addBookmark();
        }
    };
    self.clickToolbar(name, self.plugin.flash.edit);
});