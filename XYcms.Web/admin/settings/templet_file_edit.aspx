<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="templet_file_edit.aspx.cs" Inherits="XYcms.Web.admin.settings.templet_file_edit" ValidateRequest="false" %>

<%@ Import Namespace="XYcms.Common" %>

<!DOCTYPE html>
<html>
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="width=device-width,minimum-scale=1.0,maximum-scale=1.0,initial-scale=1.0,user-scalable=no" />
    <meta name="apple-mobile-web-app-capable" content="yes" />
    <title>编辑模板文件</title>
    <link href="../../scripts/artdialog/ui-dialog.css" rel="stylesheet" type="text/css" />
    <link href="../skin/default/style.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" charset="utf-8" src="../../scripts/jquery/jquery-1.11.2.min.js"></script>
    <%--<script type="text/javascript" charset="utf-8" src="../../scripts/jquery/Validform_v5.3.2_min.js"></script>--%>
    <script type="text/javascript" charset="utf-8" src="../../scripts/artdialog/dialog-plus-min.js"></script>
    <%--<script type="text/javascript" charset="utf-8" src="../js/laymain.js"></script>--%>
    <script type="text/javascript" src="/scripts/layer/layer.js"></script>
    <script type="text/javascript" charset="utf-8" src="../js/common.js"></script>
    <style type="text/css">
        body, html, *, .tab-content { font-family: monospace; font-size: 14px; line-height: 20px; }
        .location * { font-family: "Microsoft YaHei" }
        .content-tab ul { top: 0; }
    </style>
</head>

<body class="mainbody">
    <form id="form1" runat="server">
        <!--导航栏-->
        <div class="location">
            <a href="javascript:history.back(-1);" class="back"><i></i><span>返回上一页</span></a>
            <a href="../center.aspx" class="home"><i></i><span>首页</span></a>
            <i class="arrow"></i>
            <span>界面管理</span>
            <i class="arrow"></i>
            <a href="templet_list.aspx"><span>模板管理</span></a>
            <i class="arrow"></i>
            <a href="templet_file_list.aspx?skin=<%=skinName%>"><span>模板<%=skinName%></span></a>
            <i class="arrow"></i>
            <span>当前路径：<%=pathName%></span>
        </div>
        <div class="line10"></div>
        <!--/导航栏-->

        <!--内容-->
        <div id="floatHead" class="content-tab-wrap">
            <div class="content-tab">
                <div class="content-tab-ul-wrap">
                    <ul>
                        <li><a class="selected" href="javascript:;">编辑模板内容</a></li>
                    </ul>
                    <div style="margin-left: 123px; position: relative;">
                        <div class="menu-list" style="display: inline-block;">
                            <div class="rule-single-select">
                                <asp:DropDownList ID="ddlSitePath" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlSitePath_SelectedIndexChanged"></asp:DropDownList>
                            </div>
                        </div>
                        <div style="display: inline-block; margin-left: 20px;">
                            <a href="javascript:void(0)" onclick="OpenSysResDir()">查看系统资源目录</a>
                            <a id="ShowShortcutKey" href="javascript:void(0)" style="color: #ff0000;">查看快捷键</a>
                            <a href="/help" target="_blank" style="color: #808080;">查看帮助文档</a>
                        </div>

                    </div>
                </div>
            </div>
        </div>

        <div class="tab-content">
            <dl>
                <dt>文件名称</dt>
                <dd><%=fileName %>
                    <span style="margin-left: 50px">修改时间&nbsp;<%=fileEditDateTime %></span>
                </dd>
            </dl>
            <dl>
                <dt>文件内容</dt>
                <dd>
                    <asp:TextBox ID="txtContent" runat="server" CssClass="input" TextMode="MultiLine" Style="width: 100%; height: 450px;"></asp:TextBox>
                </dd>
            </dl>
        </div>
        <!--/内容-->

        <!--工具栏-->
        <div class="page-footer">
            <div class="btn-wrap">
                <asp:Button ID="btnSubmit" runat="server" Text="提交保存【Ctrl+S】" CssClass="btn" OnClick="btnSubmit_Click" />
                <input name="btnReturn" type="button" value="返回上一页" class="btn yellow" onclick="javascript: location.href='templet_file_list.aspx?skin=<%=pathName%>';" />


            </div>
        </div>

        <!--核心库-->
        <link href="/codemirror/lib/codemirror.css" rel="stylesheet" type="text/css" />
        <script src="/codemirror/lib/codemirror.js" type="text/javascript"></script>
        <!--格式化-->
        <script src="/codemirror/lib/formatting.js" type="text/javascript"></script>

        <!--代码提示(比较卡，不好用)-->
        <%--        <link href="../../codemirror/addon/hint/show-hint.css" rel="stylesheet" />
        <script src="../../codemirror/addon/hint/show-hint.js"></script>
        <script src="/codemirror/addon/hint/html-hint.js"></script>
        <script src="/codemirror/addon/hint/css-hint.js"></script>
        <script src="/codemirror/addon/hint/javascript-hint.js"></script>--%>

        <!--groovy代码高亮-->
        <%--<script src="../../codemirror/mode/groovy/groovy.js"></script>--%>
        <!--Java代码高亮必须引入-->
        <%--<script src="../../codemirror/mode/clike/clike.js"></script>--%>

        <script src="/codemirror/mode/xml/xml.js" type="text/javascript"></script>
        <script src="/codemirror/mode/javascript/javascript.js" type="text/javascript"></script>
        <%--<script src="/codemirror/mode/vbscript/vbscript.js" type="text/javascript"></script>--%>
        <script src="/codemirror/mode/css/css.js" type="text/javascript"></script>
        <script src="/codemirror/mode/htmlmixed/htmlmixed.js" type="text/javascript"></script>

        <%--支持代码折叠--%>
        <link href="../../codemirror/addon/fold/foldgutter.css" rel="stylesheet" />
        <script src="../../codemirror/addon/fold/foldcode.js"></script>
        <script src="../../codemirror/addon/fold/foldgutter.js"></script>
        <script src="../../codemirror/addon/fold/brace-fold.js"></script>
        <script src="../../codemirror/addon/fold/xml-fold.js"></script>
        <script src="../../codemirror/addon/fold/indent-fold.js"></script>
        <script src="../../codemirror/addon/fold/markdown-fold.js"></script>
        <script src="../../codemirror/addon/fold/comment-fold.js"></script>

        <%--光标所在行高亮显示--%>
        <script src="../../codemirror/addon/selection/active-line.js"></script>
        <%--括号匹配--%>
        <script src="/codemirror/addon/edit/matchbrackets.js"></script>
        <%--全屏插件--%>
        <%--<script src="/codemirror/addon/display/fullscreen.js"></script>--%>

        <%--支持代码自动完成--%>
        <script src="/codemirror/addon/fold/xml-fold.js"></script>
        <script src="/codemirror/addon/edit/closebrackets.js"></script>
        <%--<script src="/codemirror/addon/edit/closetag.js"></script>--%>
        <script src="/codemirror/addon/edit/matchtags.js"></script>

        <%--支持代码语法错误提示(需要修改mode为专门的语言)--%>
        <%--        <link href="../../codemirror/addon/lint/lint.css" rel="stylesheet" />
        <script src="../../codemirror/addon/lint/jshint.js"></script>
        <script src="../../codemirror/addon/lint/jsonlint.js"></script>
        <script src="../../codemirror/addon/lint/csslint.js"></script>
        <script src="../../codemirror/addon/lint/lint.js"></script>
        <script src="../../codemirror/addon/lint/css-lint.js"></script>
        <script src="../../codemirror/addon/lint/json-lint.js"></script>
        <script src="../../codemirror/addon/lint/javascript-lint.js"></script>--%>

        <script type="text/javascript" lang="javascript">
            var mixedMode = {
                name: "htmlmixed",
                scriptTypes: [{
                    matches: /\/x-handlebars-template|\/x-mustache/i,
                    mode: null
                },
                {
                    matches: /(text|application)\/(x-)?vb(a|script)/i,
                    mode: "vbscript"
                }]
            };

            var editor = CodeMirror.fromTextArea(document.getElementById("txtContent"), {
                //theme: "dracula",	//设置主题
                mode: '<%=mode%>',
                //mode: 'htmlmixed',
                lint: false,  //语法错误提示
                styleActiveLine: false, //光标所在行高亮显示
                lineNumbers: true, //显示行号
                lineWrapping: true, //代码折叠
                foldGutter: true, //代码折叠
                gutters: ["CodeMirror-linenumbers", "CodeMirror-foldgutter", "CodeMirror-lint-markers"], //代码折叠
                extraKeys: {
                    "Ctrl-Q": function (cm) { cm.foldCode(cm.getCursor()); },//折叠/打开代码段
                    Tab: (cm) => {
                        if (cm.somethingSelected()) {      // 存在文本选择
                            cm.indentSelection('add');    // 正向缩进文本
                        } else {                    // 无文本选择  
                            //cm.indentLine(cm.getCursor().line, "add");  // 整行缩进 不符合预期
                            cm.replaceSelection(Array(cm.getOption("indentUnit") + 1).join(" "), "end", "+input");  // 光标处插入 indentUnit 个空格
                        }
                    },
                    "Shift-Tab": (cm) => {              // 反向缩进   
                        if (cm.somethingSelected()) {
                            cm.indentSelection('subtract');  // 反向缩进
                        } else {
                            // cm.indentLine(cm.getCursor().line, "subtract");  // 直接缩进整行
                            const cursor = cm.getCursor();
                            cm.setCursor({ line: cursor.line, ch: cursor.ch - 4 });  // 光标回退 indexUnit 字符
                        }
                        return;
                    },
                    //"Alt-F": (cm) => {              // 格式化 (纯html可以，有模板语法不好用)
                    //    cm.autoFormatRange(cm.getCursor(true), cm.getCursor(false));
                    //    return;
                    //},
                    "Ctrl-/": (cm) => {              // 注释 
                        cm.commentRange(true, cm.getCursor(true), cm.getCursor(false));
                        return;
                    },
                    "Alt-/": (cm) => {              //取消注释
                        cm.commentRange(false, cm.getCursor(true), cm.getCursor(false));
                        return;
                    },
                },
                //tabSize: 4, //tab字符的宽度，默认为4 。
                //indentUnit: 4, //缩进单位，值为空格数，默认为2 。
                indentWithTabs: false, //在缩进时，是否需要把 n*tab宽度个空格替换成n个tab字符，默认为false 。
                smartIndent: true, //自动缩进，设置是否根据上下文自动缩进（和上一行相同的缩进量）。默认为true。
                matchBrackets: true, //括号匹配
                matchTags: { bothTags: true },//标签匹配
                autoCloseBrackets: true, //自动关闭括号
                //autoCloseTags: true, //自动关闭标签
                //快捷键设置：
                //Ctrl-J：跳转标签起始位置
                //Ctrl-Q：折叠/打开代码段
                //Ctrl-T：代码提示
                //Ctrl-Space：唤起智能提示
                //extraKeys: { "Ctrl-J": "toMatchingTag", "Ctrl-Q": function (cm) { cm.foldCode(cm.getCursor()); }, "Ctrl-Space": "autocomplete" }
            });

            //全选
            //CodeMirror.commands["selectAll"](editor);

            //editor.setOption("extraKeys", {
            //    // Tab键换成4个空格
            //    Tab: function (cm) {
            //        var spaces = Array(cm.getOption("indentUnit") + 1).join(" ");
            //        cm.replaceSelection(spaces);
            //    },
            //    //// F11键切换全屏
            //    //"F11": function (cm) {
            //    //    cm.setOption("fullScreen", !cm.getOption("fullScreen"));
            //    //},
            //    //// Esc键退出全屏
            //    //"Esc": function (cm) {
            //    //    if (cm.getOption("fullScreen")) cm.setOption("fullScreen", false);
            //    //}
            //});

            //不要用change
            //用来实时对用户的输入进行提示
            //editor.on("cursorActivity", function () {
            //    //获取用户当前的编辑器中的编写的代码
            //    var words = editor.getValue() + "";
            //    //利用正则取出用户输入的所有的英文的字母
            //    words = words.replace(/[a-z]+[\-|\']+[a-z]+/ig, '').match(/([a-z]+)/ig);
            //    //将获取到的用户的单词传入CodeMirror,并在javascript-hint中做匹配
            //    CodeMirror.ukeys = words;
            //    //调用显示提示
            //    editor.showHint();
            //});

            //editor.setSize('90%', '80%'); //设置代码框的长宽
            //editor.setValue("");    //给代码框赋值
            //editor.getValue();    //获取代码框的值

            //如果你再想在其他地方设置新的属性，可以像下面这样写：
            //editor.setOption("readOnly", true);	//类似这种


            //实现ctrl+s保存模板内容
            document.addEventListener("keydown", function (e) {
                //可以判断是不是mac，如果是mac,ctrl变为花键
                if (e.keyCode == 83 && (navigator.platform.match("Mac") ? e.metaKey : e.ctrlKey)) {
                    //这个方法阻止元素发生默认的行为
                    e.preventDefault();
                    //执行自定义事件
                    $("#btnSubmit").click();
                }
            }, false);

            //查看系统资源目录
            function OpenSysResDir() {
                parent.layer.open({
                    type: 2,
                    title: "系统资源目录",
                    maxmin: false,
                    shadeClose: true,
                    area: ['800px', '80%'],
                    content: '/help/resdir.txt',
                    end: function () {

                    }
                });
            }


            $(function () {
                var index;
                //查看快捷键
                $("#ShowShortcutKey").mouseover(function () {
                    layer.close(index);
                    var tips = "<div style='font-size:12px;text-align:left; color:#2a72c5'>" +
                        "<p>Ctrl+] 或 Tab：正向缩进代码</p>" +
                        "<p>Ctrl+[ 或 Shift+Tab：反向缩进代码</p>" +
                        "<p>Ctrl+Q：折叠/打开代码</p>" +
                        "<p>Ctrl+/：注释代码</p>" +
                        "<p>Alt+/：取消注释</p>" +
                        "<p>Ctrl+D：删除行</p>" +
                        "<p>Ctrl+Z：撤销</p>" +
                        "<p>Ctrl+Y：重做</p>" +
                        "<p>Ctrl+S：保存</p>" +
                        "</div>";
                    index = layer.tips(tips, "#ShowShortcutKey", { tips: [3, '#F0E68C'], time: 0, area: '240px' });
                })

                $(".tab-content").click(function () {
                    layer.close(index);
                })
            })
        </script>
    </form>
</body>
</html>
