/*******************************************************************************
* KindEditor - WYSIWYG HTML Editor for Internet
* Copyright (C) 2006-2011 kindsoft.net
*
* @author Roddy <luolonghao@gmail.com>
* @site http://www.kindsoft.net/
* @licence http://www.kindsoft.net/license.php
*******************************************************************************/

KindEditor.plugin('preview', function(K) {
	var self = this, name = 'preview', undefined;
    self.clickToolbar(name, function () {
        var lang = self.lang(name + '.'),
            html = '<div style="padding:10px 20px;">' +
                '<iframe class="ke-textarea" frameborder="0" style="width:850px;height:500px;"></iframe>' +
                '</div>',
            dialog = self.createDialog({
                name: name,
                width: 880,
                title: self.lang(name),
                body: html
            }),
            iframe = K('iframe', dialog.div),
            doc = K.iframeDoc(iframe);

        doc.open();
        doc.write(self.fullHtml());
        doc.close();
        K(doc.body).css({ 'background-color': '#FFF', 'font-size': '16px', 'line-height': '2em'});
        iframe[0].contentWindow.focus();
	});
});
