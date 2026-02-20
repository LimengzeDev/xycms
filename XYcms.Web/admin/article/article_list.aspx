<%@ Page Language="C#" AutoEventWireup="true" EnableEventValidation="false" CodeBehind="article_list.aspx.cs" Inherits="XYcms.Web.admin.article.article_list" %>

<%@ Import Namespace="XYcms.Common" %>

<!DOCTYPE html>
<html>
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="width=device-width,minimum-scale=1.0,maximum-scale=1.0,initial-scale=1.0,user-scalable=no" />
    <meta name="apple-mobile-web-app-capable" content="yes" />
    <title>内容管理</title>
    <link href="../../scripts/artdialog/ui-dialog.css" rel="stylesheet" type="text/css" />
    <link href="../skin/default/style.css" rel="stylesheet" type="text/css" />
    <link href="../../css/pagination.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="../../scripts/jquery/jquery-1.11.2.min.js"></script>
    <script type="text/javascript" src="../../scripts/jquery/jquery.lazyload.min.js"></script>
    <script type="text/javascript" src="../../scripts/artdialog/dialog-plus-min.js"></script>
    <script type="text/javascript" charset="utf-8" src="../js/laymain.js"></script>
    <script type="text/javascript" charset="utf-8" src="../js/common.js"></script>
    <style type="text/css">
        .imglist ul li .details h1 span.status { display: inline; }
    </style>
    <script type="text/javascript">
        $(function () {
            //图片延迟加载
            $(".pic img").lazyload({ effect: "fadeIn" });
            //点击图片链接
            $(".pic img").click(function () {
                var linkUrl = $(this).parent().parent().find(".foot a").attr("href");
                if (linkUrl != "") {
                    location.href = linkUrl; //跳转到修改页面
                }
            });

            //鼠标滑动状态显示审核意见
            var _hoverDialog = null;
            $(".status").hover(function () {
                var _comment = $.trim($(this).attr("comment"));

                if (_comment != "" && _hoverDialog == null) {
                    _hoverDialog = top.dialog({
                        align: "bottom",
                        content: "<pre>" + _comment + "</pre>",
                        quickClose: false// 点击空白处快速关闭
                    });
                    _hoverDialog.show(this);
                }
            }, function () {
                if (_hoverDialog != null) {
                    _hoverDialog.close().remove();
                    _hoverDialog = null;
                }
            })
        });

        //审核（旧方法）
        function checkAudit() {
            var btns = [{
                value: '通过',
                callback: function () {
                    __doPostBack('btnAudit', '4');
                },
                autofocus: true
            },
            {
                value: '退稿',
                callback: function () {
                    //this.content("xxxxx");
                    __doPostBack('btnAudit', '6');
                }
            },
            {
                value: '不通过',
                callback: function () {
                    __doPostBack('btnAudit', '5');
                }
            },
            {
                value: '取消'
            }
            ];
            return ExePostBackCustom("审核", "只会对可以审核的内容有效；<br/>通过：前台显示该文章；<br/>退稿：将会打回修改；<br/>不通过：前台不会显示该文章。", btns);
        }

        //创建审核窗口
        function showAuditDialog(obj) {
            var _checks = $(".checkall").has(":checkbox:checked");
            var _aids = _checks.map(function () { return $(this).attr("aid"); }).get().join();//所选文章ID，逗号分隔
            $("#hidAIds").val(_aids);
            //console.log($("#hidAIds").val());
            if (_checks.length > 0) {
                var d = top.dialog({
                    id: 'dialogAudit',
                    title: '审核',
                    //button:btns,
                    //url: 'article/article_audit.aspx',
                    url: 'article/article_audit.aspx?nav_channel_name=<%=nav_channel_name %>',
                    onclose: function () {
                        d.close().remove();
                    }
                }).showModal();
                //传入参数
                //var objNum = arguments.length;
                d.data = _aids;
            }
            else {
                top.dialog({
                    title: '提示',
                    content: '对不起，请选择您要操作的数据！',
                    okValue: '确定',
                    ok: function () { }
                }).showModal();
            }
            return false;
        }

        //审核子窗口调用方法
        function DoAudit(value, comment, isSave) {
            $("#hidAuditComment").val(comment);
            $("#hidIsSave").val(isSave);
            __doPostBack("btnAudit", value);
        }

    </script>
</head>

<body class="mainbody">
    <form id="form1" runat="server">
        <!--导航栏-->
        <div class="location">
            <a href="javascript:history.back(-1);" class="back"><i></i><span>返回上一页</span></a>
            <a href="../center.aspx" class="home"><i></i><span>首页</span></a>
            <i class="arrow"></i>
            <span>内容列表</span>
        </div>
        <!--/导航栏-->

        <!--工具栏-->
        <div id="floatHead" class="toolbar-wrap">
            <div class="toolbar">
                <div class="box-wrap">
                    <a class="menu-btn"></a>
                    <div class="l-list">
                        <ul class="icon-list">
                            <li><a class="all" href="javascript:;" onclick="checkAll(this);"><i></i><span>全选</span></a></li>
                            <li><a class="add" href="article_edit.aspx?action=<%=XYEnums.ActionEnum.Add %>&site_id=<%=this.site_id %>&channel_id=<%=this.channel_id %>&page=<%=this.page %>&category_id=<%=this.category_id %>&property=<%=this.property %>&publish_type=<%=this.publish_type %>&keywords=<%=this.keywords %>"><i></i><span>新增</span></a></li>
                            <li>
                                <asp:LinkButton ID="btnSave" runat="server" CssClass="save" ToolTip="保存排序" OnClick="btnSave_Click"><i></i><span>保存</span></asp:LinkButton></li>

                            <%--<li>
                                <asp:LinkButton ID="btnAudit" runat="server" CssClass="lock" OnClientClick="return checkAudit();" OnClick="btnAudit_Click"><i></i><span>审核</span></asp:LinkButton></li>--%>
                            <li>
                                <asp:LinkButton ID="btnAudit" runat="server" CssClass="lock" OnClientClick="return showAuditDialog(this);" OnClick="btnAudit_Click" Enabled="false" Visible="false"><i></i><span>审核</span></asp:LinkButton>
                                <asp:HiddenField ID="hidAIds" runat="server" />
                                <asp:HiddenField ID="hidAuditComment" runat="server" />
                                <asp:HiddenField ID="hidIsSave" runat="server" />
                            </li>
                            <li>
                                <asp:LinkButton ID="btnDelete" runat="server" CssClass="del" OnClientClick="return ExePostBack('btnDelete');" OnClick="btnDelete_Click"><i></i><span>删除</span></asp:LinkButton></li>
                        </ul>
                        <div class="menu-list">
                            <div class="rule-single-select">
                                <asp:DropDownList ID="ddlCategoryId" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlCategoryId_SelectedIndexChanged"></asp:DropDownList>
                            </div>
                            <div class="rule-single-select">
                                <asp:DropDownList ID="ddlProperty" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlProperty_SelectedIndexChanged">
                                    <asp:ListItem Value="" Selected="True">所有属性</asp:ListItem>
                                    <asp:ListItem Value="auditWait">待审</asp:ListItem>
                                    <asp:ListItem Value="auditPass">已审(通过)</asp:ListItem>
                                    <asp:ListItem Value="auditNo">已审(不通过)</asp:ListItem>
                                    <asp:ListItem Value="auditBack">已审(退稿)</asp:ListItem>
                                    <%--<asp:ListItem Value="normal">正常</asp:ListItem>--%>
                                    <asp:ListItem Value="hide">不显示</asp:ListItem>
                                    <asp:ListItem Value="isMsg">可评论</asp:ListItem>
                                    <asp:ListItem Value="isTop">置顶</asp:ListItem>
                                    <asp:ListItem Value="isRed">推荐</asp:ListItem>
                                    <asp:ListItem Value="isHot">热门</asp:ListItem>
                                    <asp:ListItem Value="isSlide">幻灯片</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="rule-single-select">
                                <asp:DropDownList ID="ddlPublishType" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlPublishType_SelectedIndexChanged">
                                    <asp:ListItem Value="" Selected="True">所有类型</asp:ListItem>
                                    <asp:ListItem Value="1">原文</asp:ListItem>
                                    <asp:ListItem Value="2">推送</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="rule-single-select">
                                <asp:DropDownList ID="ddlCopyId" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlCopyId_SelectedIndexChanged"></asp:DropDownList>
                            </div>
                            <div class="rule-single-select">
                                <asp:DropDownList ID="ddlMoveId" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlMoveId_SelectedIndexChanged"></asp:DropDownList>
                            </div>
                        </div>
                    </div>
                    <div class="r-list">
                        <asp:TextBox ID="txtKeywords" runat="server" CssClass="keyword" />
                        <asp:Button ID="btnSearch" runat="server" CssClass="btn-search" OnClick="btnSearch_Click" Text="查询"></asp:Button>
                        <asp:LinkButton ID="lbtnViewImg" runat="server" CssClass="img-view" OnClick="lbtnViewImg_Click" ToolTip="图像列表视图" />
                        <asp:LinkButton ID="lbtnViewTxt" runat="server" CssClass="txt-view" OnClick="lbtnViewTxt_Click" ToolTip="文字列表视图" />
                    </div>
                </div>
            </div>
        </div>
        <!--/工具栏-->

        <!--列表-->
        <div class="table-container">
            <!--文字列表-->
            <asp:Repeater ID="rptList1" runat="server" OnItemCommand="rptList_ItemCommand">
                <HeaderTemplate>
                    <table width="100%" border="0" cellspacing="0" cellpadding="0" class="ltable">
                        <tr>
                            <th width="50">选择</th>
                            <th align="left">标题</th>
                            <th align="left" width="10%">所属类别</th>
                            <th align="left" width="80">发布人</th>
                            <th align="left" width="120">发布时间</th>
                            <th align="left" width="80">最后修改人</th>
                            <th align="left" width="120">最后修改时间</th>
                            <th align="left" width="60">排序</th>
                            <th align="left" width="120">属性</th>
                            <th width="80">操作</th>
                        </tr>
                </HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td align="center">
                            <asp:CheckBox ID="chkId" AID='<%#Eval("id")%>' CssClass="checkall" runat="server" Style="vertical-align: middle;" />
                            <asp:HiddenField ID="hidId" Value='<%#Eval("id")%>' runat="server" />
                        </td>
                        <td><span class="status" comment='<%#Eval("audit_comment") %>'><%#Eval("status_txt").ToString() %></span><a href="article_edit.aspx?action=<%#XYEnums.ActionEnum.Edit %>&site_id=<%=this.site_id %>&channel_id=<%#this.channel_id %>&id=<%#Eval("id")%>&page=<%=this.page %>&category_id=<%=this.category_id %>&property=<%=this.property %>&publish_type=<%=this.publish_type %>&keywords=<%=this.keywords %>"><%#Eval("title")%></a></td>
                        <td><%#new XYcms.BLL.article_category().GetTitle(Convert.ToInt32(Eval("category_id")))%></td>
                        <td><%#Eval("user_name")%></td>
                        <td><%#string.Format("{0:yyyy-MM-dd HH:mm}",Eval("add_time"))%></td>
                        <td><%#Eval("update_user_name")%></td>
                        <td><%#string.Format("{0:yyyy-MM-dd HH:mm}",Eval("update_time"))%></td>
                        <td>
                            <asp:TextBox ID="txtSortId" runat="server" Text='<%#Eval("sort_id")%>' CssClass="sort" onkeydown="return checkNumber(event);" /></td>
                        <td>
                            <div class="btn-tools">
                                <asp:LinkButton ID="lbtnIsMsg" CommandName="lbtnIsMsg" runat="server" CssClass='<%# Convert.ToInt32(Eval("is_msg")) == 1 ? "msg selected" : "msg"%>' ToolTip='<%# Convert.ToInt32(Eval("is_msg")) == 1 ? "取消评论" : "设置评论"%>' />
                                <asp:LinkButton ID="lbtnIsTop" CommandName="lbtnIsTop" runat="server" CssClass='<%# Convert.ToInt32(Eval("is_top")) == 1 ? "top selected" : "top"%>' ToolTip='<%# Convert.ToInt32(Eval("is_top")) == 1 ? "取消置顶" : "设置置顶"%>' />
                                <asp:LinkButton ID="lbtnIsRed" CommandName="lbtnIsRed" runat="server" CssClass='<%# Convert.ToInt32(Eval("is_red")) == 1 ? "red selected" : "red"%>' ToolTip='<%# Convert.ToInt32(Eval("is_red")) == 1 ? "取消推荐" : "设置推荐"%>' />
                                <asp:LinkButton ID="lbtnIsHot" CommandName="lbtnIsHot" runat="server" CssClass='<%# Convert.ToInt32(Eval("is_hot")) == 1 ? "hot selected" : "hot"%>' ToolTip='<%# Convert.ToInt32(Eval("is_hot")) == 1 ? "取消热门" : "设置热门"%>' />
                                <asp:LinkButton ID="lbtnIsSlide" CommandName="lbtnIsSlide" runat="server" CssClass='<%# Convert.ToInt32(Eval("is_slide")) == 1 ? "pic selected" : "pic"%>' ToolTip='<%# Convert.ToInt32(Eval("is_slide")) == 1 ? "取消幻灯片" : "设置幻灯片"%>' />
                            </div>
                        </td>
                        <td align="center">
                            <a href="article_edit.aspx?action=<%#XYEnums.ActionEnum.Edit %>&site_id=<%=this.site_id %>&channel_id=<%#this.channel_id %>&id=<%#Eval("id")%>&page=<%=this.page %>&category_id=<%=this.category_id %>&property=<%=this.property %>&publish_type=<%=this.publish_type %>&keywords=<%=this.keywords %>">修改</a>

                            <a href="<%# this.urlrewrite_key==""?("javascript:parent.jsprint('url规则没有配置，无法查看！','');"):(new XYcms.Web.UI.BasePage().linkurl(this.urlrewrite_key,Eval("call_index").ToString()==""? Eval("id"):Eval("call_index"))) %>" target="<%# this.urlrewrite_key==""?"_self":"_blank" %>">查看</a>
                        </td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate>
                    <%#rptList1.Items.Count == 0 ? "<tr><td align=\"center\" colspan=\"10\">暂无记录</td></tr>" : ""%>
  </table>
                </FooterTemplate>
            </asp:Repeater>
            <!--/文字列表-->

            <!--图片列表-->
            <asp:Repeater ID="rptList2" runat="server" OnItemCommand="rptList_ItemCommand">
                <HeaderTemplate>
                    <div class="imglist">
                        <ul>
                </HeaderTemplate>
                <ItemTemplate>
                    <li>
                        <div class="details<%#Eval("img_url").ToString() != "" ? "" : " nopic"%>">
                            <div class="check">
                                <asp:CheckBox ID="chkId" AID='<%#Eval("id")%>' CssClass="checkall" runat="server" />
                                <asp:HiddenField ID="hidId" Value='<%#Eval("id")%>' runat="server" />
                            </div>
                            <%#Eval("img_url").ToString() != "" ? "<div class=\"pic\"><img src=\"../skin/default/loadimg.gif\" data-original=\"" + Eval("img_url") + "\" /></div><i class=\"absbg\"></i>" : ""%>
                            <h1><span class="status" comment='<%#Eval("audit_comment") %>'><%#Eval("status_txt").ToString() %></span><a href="article_edit.aspx?action=<%#XYEnums.ActionEnum.Edit %>&site_id=<%=this.site_id %>&channel_id=<%#this.channel_id %>&id=<%#Eval("id")%>&page=<%=this.page %>&category_id=<%=this.category_id %>&property=<%=this.property %>&publish_type=<%=this.publish_type %>&keywords=<%=this.keywords %>"><%#Eval("title")%></a></h1>
                            <div class="remark">
                                <%#Eval("zhaiyao").ToString() == "" ? "暂无内容摘要说明..." : Eval("zhaiyao").ToString()%>
                            </div>
                            <div class="tools">
                                <asp:LinkButton ID="lbtnIsMsg" CommandName="lbtnIsMsg" runat="server" CssClass='<%# Convert.ToInt32(Eval("is_msg")) == 1 ? "msg selected" : "msg"%>' ToolTip='<%# Convert.ToInt32(Eval("is_msg")) == 1 ? "取消评论" : "设置评论"%>' />
                                <asp:LinkButton ID="lbtnIsTop" CommandName="lbtnIsTop" runat="server" CssClass='<%# Convert.ToInt32(Eval("is_top")) == 1 ? "top selected" : "top"%>' ToolTip='<%# Convert.ToInt32(Eval("is_top")) == 1 ? "取消置顶" : "设置置顶"%>' />
                                <asp:LinkButton ID="lbtnIsRed" CommandName="lbtnIsRed" runat="server" CssClass='<%# Convert.ToInt32(Eval("is_red")) == 1 ? "red selected" : "red"%>' ToolTip='<%# Convert.ToInt32(Eval("is_red")) == 1 ? "取消推荐" : "设置推荐"%>' />
                                <asp:LinkButton ID="lbtnIsHot" CommandName="lbtnIsHot" runat="server" CssClass='<%# Convert.ToInt32(Eval("is_hot")) == 1 ? "hot selected" : "hot"%>' ToolTip='<%# Convert.ToInt32(Eval("is_hot")) == 1 ? "取消热门" : "设置热门"%>' />
                                <asp:LinkButton ID="lbtnIsSlide" CommandName="lbtnIsSlide" runat="server" CssClass='<%# Convert.ToInt32(Eval("is_slide")) == 1 ? "pic selected" : "pic"%>' ToolTip='<%# Convert.ToInt32(Eval("is_slide")) == 1 ? "取消幻灯片" : "设置幻灯片"%>' />
                                <asp:TextBox ID="txtSortId" runat="server" Text='<%#Eval("sort_id")%>' CssClass="sort" onkeypress="return (/[\d]/.test(String.fromCharCode(event.keyCode)));" />
                            </div>
                            <div class="foot">
                                <div class="info">
                                    <p class="time"><%#Eval("user_name")%></p>
                                    <p class="time"><%#string.Format("{0:yyyy-MM-dd HH:mm:ss}", Eval("add_time"))%></p>
                                </div>
                                <a href="article_edit.aspx?action=<%#XYEnums.ActionEnum.Edit %>&site_id=<%=this.site_id %>&channel_id=<%#this.channel_id %>&id=<%#Eval("id")%>&page=<%=this.page %>&category_id=<%=this.category_id %>&property=<%=this.property %>&publish_type=<%=this.publish_type %>&keywords=<%=this.keywords %>" title="编辑" class="edit">编辑</a>
                            </div>
                        </div>
                    </li>
                </ItemTemplate>
                <FooterTemplate>
                    <%#rptList2.Items.Count == 0 ? "<div align=\"center\" style=\"font-size:12px;line-height:30px;color:#666;\">暂无记录</div>" : ""%>
    </ul>
  </div>
                </FooterTemplate>
            </asp:Repeater>
            <!--/图片列表-->
        </div>
        <!--/列表-->

        <!--内容底部-->
        <div class="line20"></div>
        <div class="pagelist">
            <div class="l-btns">
                <span>显示</span><asp:TextBox ID="txtPageNum" runat="server" CssClass="pagenum" onkeydown="return checkNumber(event);"
                    OnTextChanged="txtPageNum_TextChanged" AutoPostBack="True"></asp:TextBox><span>条/页</span>
            </div>
            <div id="PageContent" runat="server" class="default"></div>
        </div>
        <!--/内容底部-->

    </form>
</body>
</html>
