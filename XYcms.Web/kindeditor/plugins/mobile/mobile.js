
KindEditor.plugin('mobile', function (K) {
    var self = this, name = 'mobile';
    var oldWidth = self.width;
    var oldHeight = self.height;
    self.clickToolbar(name, function () {
        var html = '<ul class="ke-mobile-ul" style="margin-top: 15px;">\n' +
            '  <li>\n' +
            '    <label><input type="radio" name="mobile" value="0">&nbsp;还原</label>\n' +
            '  </li>\n' +
            '  <li>\n' +
            '    <label><input type="radio" name="mobile" value="1">&nbsp;iPhone 5/SE（320 * 568）</label>\n' +
            '  </li>\n' +
            '  <li>\n' +
            '    <label><input type="radio" name="mobile" value="2">&nbsp;iPhone 6/7/8（375 * 667）</label>\n' +
            '  </li>\n' +
            '  <li>\n' +
            '    <label><input type="radio" name="mobile" value="3">&nbsp;iPhone 6/7/8 Plus（414 * 736）</label>\n' +
            '  </li>\n' +
            '  <li>\n' +
            '    <label><input type="radio" name="mobile" value="4">&nbsp;iPhone X（375 * 812）</label>\n' +
            '  </li>\n' +
            '</ul>',

            dialog = self.createDialog({
                name: name,
                width: 300,
                title: self.lang(name),
                body: html,
                yesBtn: {
                    name: self.lang('yes'),
                    click: function (e) {
                        var width = oldWidth;
                        var height = oldHeight;
                        var value = getValue();
                        switch (parseInt(value)) {
                            case 1:
                                width = 320;
                                height = 568;
                                break;
                            case 2:
                                width = 375;
                                height = 667;
                                break;
                            case 3:
                                width = 414;
                                height = 736;
                                break;
                            case 4:
                                width = 375;
                                height = 812;
                                break;
                            default:
                                break;
                        }

                        self.resize(width, height);
                        self.hideDialog().focus();
                    }
                }
            });


        function getValue() {
            var radio = document.getElementsByName("mobile");
            for (i = 0; i < radio.length; i++) {
                if (radio[i].checked) {
                    return radio[i].value;
                }
            }
            return 0;
        }

        // 监听点击li事件
        K(".ke-mobile-ul li label").mouseover(function () {
            K(this).parent().css("background-color", "#ccc");
        }).mouseout(function () {
            K(this).parent().css("background-color", "white");
        }).click(function () {
            //K(this).parent().find("input").click();
        });

    });


});