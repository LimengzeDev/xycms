KindEditor.plugin('networkmedia', function (K) {
    var self = this, name = 'networkmedia';
  self.clickToolbar(name, function () {
    var html = ['<div style="padding:10px 20px;">',
        '<p style="margin:5px 0;color:red">支持优酷、爱奇艺、土豆、腾讯视频、56等视频网站通用代码</p>',
        '<p style="margin:5px 0;">',
        '宽(px) <input id="kindeditor_plugin_networkmedia_width" name="width" class="ke-input-text" value="660" style="width:40px;" />&nbsp;&nbsp;&nbsp;',
        '高(px) <input id="kindeditor_plugin_networkmedia_height" name="height" class="ke-input-text" value="360" style="width:40px;" />&nbsp;&nbsp;&nbsp;',
        '</p>',
        '<textarea class="ke-textarea" style="width:408px;height:160px;padding:2px;" placeholder="形如：\r\n<iframe frameborder=\'0\' src=\'https://v.qq.com/txp/iframe/player.html?vid=e086759f7nn\' allowFullScreen=\'true\'width=\'660\' height=\'360\' ></iframe>"></textarea>',
        '</div>'].join(''),
      dialog = self.createDialog({
        name: name,
        width: 450,
        title: self.lang(name),
        body: html,
        yesBtn: {
          name: self.lang('yes'),
          click: function (e) {
            var code = textarea.val(),
              html = '' + code + '';
            if (K.trim(code) === '') {
              alert("请输入网络视频代码！");
              textarea[0].focus();
              return;
            }
              var reg = /<iframe(([\s\S])*?)<\/iframe>/ig;//匹配iframe标签 
              var newHtml = html.match(reg)[0];

              if (K(newHtml)[0] == undefined || K(newHtml)[0]=="") {
                  alert("请输入网络视频代码！");
                  textarea[0].focus();
                  return;
              }
              if (K(newHtml)[0].src == "") {
                  alert("网络视频代码不正确！");
                  textarea[0].focus();
                  return;
              }

              //重组iframe
              var src = K(newHtml)[0].src;
              newHtml = '<iframe frameborder="0" src=\'' + src + '\'  width=\'' + widthBox.val() + '\' height=\'' + heightBox.val() +'\'></iframe >';
              //console.log(newHtml); 

              self.insertHtml(newHtml).hideDialog().focus();
          }
        }
      }),
      div = dialog.div,
      widthBox = K('[name="width"]', div),
      heightBox = K('[name="height"]', div),
      textarea = K('textarea', dialog.div);
    textarea[0].focus();
  });
});