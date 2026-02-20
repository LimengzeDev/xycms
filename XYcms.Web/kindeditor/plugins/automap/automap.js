/*******************************************************************************
* KindEditor - WYSIWYG HTML Editor for Internet
* Copyright (C) 2006-2011 kindsoft.net
*
* @author Roddy <luolonghao@gmail.com>
* @site http://www.kindsoft.net/
* @licence http://www.kindsoft.net/license.php
*******************************************************************************/
KindEditor.plugin('automap', function (K) {
    var self = this, name = 'automap', lang = self.lang(name + '.');
    var mapWidth = K.undef(self.mapWidth, 660);
    var mapHeight = K.undef(self.mapHeight, 360);
    self.clickToolbar(name, function () {
        var html = ['<div style="padding:10px 20px;">',
            '<div class="ke-header">',
            '<div class="ke-left">',
            lang.address + ' <input id="kindeditor_plugin_map_address" name="address" class="ke-input-text" value="" style="width:200px;" /> ',
            '<span class="ke-button-common ke-button-outer">',
            '<input type="button" name="searchBtn" class="ke-button-common ke-button" value="' + lang.search + '" />',
            '</span>',
            '</div>',
            '<div class="ke-right">',
            lang.width + '<input id="kindeditor_plugin_map_width" name="width" class="ke-input-text" value="660" style="width:40px;" />&nbsp;&nbsp;&nbsp;',
            lang.height + '<input id="kindeditor_plugin_map_height" name="height" class="ke-input-text" value="360" style="width:40px;" />&nbsp;&nbsp;&nbsp;',
            '<input type="checkbox" id="keInsertDynamicMap" name="insertDynamicMap" value="1" /> <label for="keInsertDynamicMap">' + lang.insertDynamicMap + '</label>',
            '</div>',
            '<div class="ke-clearfix"></div>',
            '</div>',
            '<div class="ke-map" style="width:' + mapWidth + 'px;height:' + mapHeight + 'px;"></div>',
            '</div>'].join('');
        var dialog = self.createDialog({
            name: name,
            width: mapWidth + 42,
            title: self.lang(name),
            body: html,
            yesBtn: {
                name: self.lang('yes'),
                click: function (e) {
                    var poiid = win.poiid;
                    var map = win.map;
                    var center = map.getCenter();
                    var zoom = map.getZoom(0);
                    var mapWidth = parseInt(widthBox.val());
                    var mapHeight = parseInt(heightBox.val());

                    if (!/^\d*$/.test(mapWidth)) {
                        alert(self.lang('invalidWidth'));
                        widthBox[0].focus();
                        return;
                    }
                    if (!/^\d*$/.test(mapHeight)) {
                        alert(self.lang('invalidHeight'));
                        heightBox[0].focus();
                        return;
                    }

                    var url = [checkbox[0].checked ? self.pluginsPath + 'automap/index.html?poiid=' + poiid : 'https://restapi.amap.com/v3/staticmap?key=b7d4ca3b56527290631f40faa21a8346',
                    '&location=' + center,
                    '&zoom=' + encodeURIComponent(zoom),
                    '&markers=mid,,:' + encodeURIComponent(center),
                    '&size=' + mapWidth + '*' + mapHeight].join('');
                    //'&markerStyles=' + encodeURIComponent('l,A')].join('');
                    if (checkbox[0].checked) {
                        self.insertHtml('<iframe src="' + url + '" frameborder="0" style="width:' + (mapWidth + 2) + 'px;height:' + (mapHeight + 2) + 'px;"></iframe>');
                    } else {
                        self.exec('insertimage', url);
                    }
                    self.hideDialog().focus();
                }
            },
            beforeRemove: function () {
                searchBtn.remove();
                if (doc) {
                    doc.write('');
                }
                iframe.remove();
            }
        });
        var div = dialog.div,
            addressBox = K('[name="address"]', div),
            searchBtn = K('[name="searchBtn"]', div),
            checkbox = K('[name="insertDynamicMap"]', dialog.div),
            widthBox = K('[name="width"]', div),
            heightBox = K('[name="height"]', div),
            win, doc;

        var iframe = K('<iframe class="ke-textarea" frameborder="0" src="' + self.pluginsPath + 'automap/map.html" style="width:' + mapWidth + 'px;height:' + mapHeight + 'px;"></iframe>');
        function ready() {
            win = iframe[0].contentWindow;
            doc = K.iframeDoc(iframe);
        }
        iframe.bind('load', function () {
            iframe.unbind('load');
            if (K.IE) {
                ready();
            } else {
                setTimeout(ready, 0);
            }
        });
        K('.ke-map', div).replaceWith(iframe);
        searchBtn.click(function () {
            win.search(addressBox.val());
        });
    });
});