<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="menu_edit.aspx.cs" Inherits="XYcms.Web.admin.weixin.menu_edit" ValidateRequest="false" EnableEventValidation="false" %>

<%@ Import Namespace="XYcms.Common" %>

<!DOCTYPE html>
<html>

<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport"
        content="width=device-width,minimum-scale=1.0,maximum-scale=1.0,initial-scale=1.0,user-scalable=no" />
    <meta name="apple-mobile-web-app-capable" content="yes" />
    <title>编辑自定义菜单</title>
    <link href="../../scripts/artdialog/ui-dialog.css" rel="stylesheet" type="text/css" />
    <link href="../skin/default/style.css" rel="stylesheet" type="text/css" />
    <link href="../../bootstrap/css/bootstrap.min.css" rel="stylesheet" />
    <link href="../../css/animate.min.css" rel="stylesheet" />
    <link href="../../css/font-awesome/css/font-awesome.min.css" rel="stylesheet" />
    
    <style type="text/css">
        *,
        ::after,
        ::before { box-sizing: content-box; }

        .row,
        .row *, .page-footer * { box-sizing: border-box; }

        .Validform_error { background-color: #FEFBD3; }

        [v-cloak] { display: none; }

        .wd-wide { width: 100%; }
        .wd-half { width: 50%; }
        .wd-three-percent { width: 33.33%; }

        .btn { vertical-align: middle; background: #16a0d3; border: none; color: #fff; cursor: pointer; display: inline-block; font-family: "Microsoft Yahei"; font-size: 12px; height: 32px; line-height: 32px; margin: 0 1px 0 0; padding: 0 20px; }
            .btn:hover:not(.white) { color: #fff }
            .btn.white { margin-right: -1px; }


        .mobile { width: 320px; height: 580px; margin: 0 auto; }

            .mobile .head { background-image: url('images/bg_mobile_head.png'); background-position: center; background-size: contain; background-repeat: no-repeat; height: 64px; width: 100%; }

            .mobile .body { height: 470px; }
                .mobile .body div { width: 100%; height: 100%; border-left: 1px solid rgba(0, 0, 0, 0.12); border-right: 1px solid rgba(0, 0, 0, 0.12); }

            .mobile .footer { height: 50px; width: 100%; }
                .mobile .footer .content { background-image: url('images/bg_mobile_foot.png'); background-position: center; background-size: contain; background-repeat: no-repeat; height: 100%; width: 100%; }

            .mobile .menu_list { border: 1px solid rgba(0, 0, 0, 0.12); padding-left: 40px; height: 100%; width: 100%; }
            .mobile .menu_list .menu_item { float: left; text-align: center; position: relative; line-height: 48px; border-right: 1px solid rgba(0, 0, 0, 0.12); }

            .mobile .menu_selected:not(.menu_add) { border: 2px solid dodgerblue; }

                .mobile .menu_list .menu_item:last-child { border-right: none; }
                .mobile .menu_list .menu_item .menu_link { display: block; width: auto; overflow: hidden; text-overflow: ellipsis; white-space: nowrap; word-wrap: normal; text-decoration: none; height: 48px; line-height: 36px; }
                    .mobile .menu_list .menu_item .menu_link em { vertical-align: middle; }

                .mobile .menu_list .menu_item .sub_menu_list { position: absolute; width: 100%; line-height: 50px; bottom: 58px; background-color: #fff; }
                    .mobile .menu_list .menu_item .sub_menu_list::after { content: " "; position: absolute; height: 10px; width: 10px; border-left: 1px solid rgba(0, 0, 0, 0.12); border-top: 1px solid rgba(0, 0, 0, 0.12); transform: rotate(-135deg); left: 50%; margin-left: -5px; margin-top: -5px; background-color: dodgerblue; z-index: -1; }
                    .mobile .menu_list .menu_item .sub_menu_list .sub_menu_item:after { content: ""; position: absolute; width: 100%; height: 1px; /*border-bottom: 1px solid rgba(0, 0, 0, 0.12);*/ left: 0px; }


        .btn.menu_link { border-radius: unset; }

        .menu_item:not(:last-child) .sub_menu_item { margin-right: 1px; }
        .sub_menu_item .menu_link { margin-bottom: -1px; }
            .sub_menu_item .menu_link.menu_selected { margin-bottom: 0px; }

        .mobile .menu_list .menu_item > .menu_link { height: 50px; margin: -1px; }
            .mobile .menu_list .menu_item > .menu_link.menu_selected { margin-left: 0px; margin-right: 0px; }
        .menu_item:not(:last-child) > .menu_link { margin-right: -2px; }
    </style>
 
</head>

<body class="mainbody">
    <form id="form1" runat="server">
        <!--导航栏-->
        <div class="location">
            <a href="account_list.aspx" class="back"><i></i><span>返回列表页</span></a>
            <a href="../center.aspx" class="home"><i></i><span>首页</span></a>
            <i class="arrow"></i>
            <span>应用管理</span>
            <i class="arrow"></i>
            <span>微信管理</span>
            <i class="arrow"></i>
            <span>编辑自定义菜单</span>
        </div>
        <div class="line10"></div>
        <!--/导航栏-->

        <!--内容-->
        <div id="floatHead" class="content-tab-wrap">
            <div class="content-tab">
                <div class="content-tab-ul-wrap">
                    <ul>
                        <li><a class="selected" href="javascript:;">自定义菜单</a></li>
                        <li><a href="javascript:;">使用说明</a></li>
                    </ul>
                </div>
            </div>
        </div>

        <div class="tab-content">
            <dl>
                <dt>公众账户</dt>
                <dd>
                    <div class="rule-single-select">
                        <asp:DropDownList ID="ddlAccountId" runat="server" datatype="*" errormsg="请选择公众账户！" sucmsg=" "
                            AutoPostBack="True" OnSelectedIndexChanged="ddlAccountId_SelectedIndexChanged">
                        </asp:DropDownList>
                    </div>
                    <span class="Validform_checktip">*当前的公众账户</span>
                </dd>
            </dl>
 
            <div id="row" v-cloak class="row">
                <div class="col-xs-12 col-sm-12 col-md-5 col-lg-4 mb-lg">
                    <div class="mobile">
                        <div class="head">
                            <div></div>
                        </div>
                        <div class="body">
                            <div></div>
                        </div>
                        <div class="footer">
                            <div class="content">
                            <ul class="menu_list list-unstyled">
                                <li class="menu_item" :class="{'wd-half':Menus.length==1,'wd-three-percent':Menus.length>=2}" v-for="(item,index) in Menus">
                                    <div class="sub_menu_list">
                                        <ul class="list-unstyled">
                                            <li class="sub_menu_item" v-for="(subItem,subIndex) in item.sub_button">
                                                <div class="btn white menu_link"  @click="MenuClick($event,index+1,subIndex+1)">
                                                    <span v-text="subItem.name"></span>
                                                </div>
                                            </li>
                                            <li v-if="item.sub_button.length < 5" class="sub_menu_item">
                                                <div class="btn white menu_link menu_add" :index="index+1"  :subIndex="item.sub_button.length+1" @click="SubMenuAdd($event)">
                                                    <em class="fa fa-plus"></em>
                                                </div>
                                            </li>
                                        </ul>
                                    </div>
                                    <div title="最多五个子菜单" class="btn white menu_link" v-on:click="MenuClick($event,index+1,0)">
                                        <span v-text="item.button.name"></span>
                                    </div>
                                </li>
                                <li class="menu_item" v-if="Menus.length<3"  :class="{'wd-wide':Menus.length==0,'wd-half':Menus.length==1,'wd-three-percent':Menus.length>=2}">
                                    <div v-on:click="MenuAdd($event)" class="btn white menu_link menu_add">
                                        <em class="fa fa-plus"></em>
                                    </div>
                                </li>
                            </ul>

                            <div class="clearfix"></div>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="col-xs-12 col-sm-12 col-md-7 col-lg-8">
                    <div class="card">
                        <div class="card-header d-flex flex-row">
                            <div class="">
                                <a href="javascript:void(0);" class="text-decoration-none px-3" role="button"  v-text="selectedButton.name"></a>
                                <a href="javascript:void(0);" class="text-danger text-decoration-none px-3"  @click="MenuDelete()" role="button">删除菜单项</a>
                            </div>
                            <div class="ml-auto btn-group" role="group" aria-label="Basic example">
                                <button title="向左移动" type="button" class="btn white" :disabled="Menus.length==0 || selectedButton.second>0 || selectedButton.first<=1" @click="ArrowLeft()">
                                    <i class="fa fa-arrow-left" aria-hidden="true"></i>左
                                </button>
                                <button title="向右移动" type="button" class="btn white" :disabled="Menus.length==0 || selectedButton.second>0 || selectedButton.first==0 || selectedButton.first==Menus.length" @click="ArrowRight()">
                                    <i class="fa fa-arrow-right" aria-hidden="true"></i>右
                                </button>
                                <button title="向上移动" type="button" class="btn white" :disabled="Menus.length==0 || selectedButton.second==0 || selectedButton.second==1" @click="ArrowUp()">
                                    <i class="fa fa-arrow-up" aria-hidden="true"></i>上
                                </button>
                                <button title="向下移动" type="button" class="btn white" :disabled="Menus.length==0 || selectedButton.second==0 || selectedButton.second==Menus[selectedButton.first-1].sub_button.length" @click="ArrowDown()">
                                    <i class="fa fa-arrow-down" aria-hidden="true"></i>下
                                </button>
                            </div>
                        </div>
                        <div class="card-body">
                            <div class="form-group">
                                <label for="txtMenuName" class="text-dark font-weight-bold" style="font-size: 0.9rem;">
                                    菜单名称</label>
                                <input id="txtMenuName" type="text" name="menuName" datatype="*" v-model="selectedButton.name"
                                    autocomplete="off" class="form-control form-control-sm w-50" placeholder="请输入菜单名称">
                                <%--<small id="txtMenuNameHelp" class="form-text text-muted">主菜单名称最8个汉字或16个字母</small>--%>
                            </div>
                            <div
                                v-if="selectedButton.second==0 && Menus[selectedButton.first-1]!=null && Menus[selectedButton.first-1].sub_button.length>0">
                                <div class="form-group">
                                    <label class="text-dark font-weight-bold" style="font-size: 0.9rem;">
                                        二级主菜单</label>
                                    <i class="form-text text-muted">二级主菜单无点击响应，无需设置</i>
                                </div>
                            </div>
                            <div v-else>
                                <div class="form-group">
                                    <label for="ddlMenuType" class="text-dark font-weight-bold" style="font-size: 0.9rem;">
                                        菜单类型</label>

                                    <select id="ddlMenuType" class="form-control form-control-sm w-50"  v-on:change="MenuTypeChange($event)" v-model="selectedButton.type">
                                        <option value="click" selected>点击事件</option>
                                        <option value="view">跳转网页</option>
                                        <option value="miniprogram">跳转小程序</option>
                                        <option value="media_id">素材消息</option>
                                        <option value="scancode_push">扫码推事件</option>
                                        <option value="scancode_waitmsg">扫码推事件且弹出“消息接收中”提示框</option>
                                        <option value="pic_sysphoto">弹出系统拍照发图</option>
                                        <option value="pic_photo_or_album">弹出拍照或者相册发图</option>
                                        <option value="pic_weixin">弹出微信相册发图器</option>
                                        <option value="location_select">弹出地理位置选择器</option>
                                    </select>
                                </div>
                                <div id="form-button" v-if="selectedButton.first>0 && (selectedButton.type=='click' || selectedButton.type=='location_select' || selectedButton.type.indexOf('pic_')>-1 || selectedButton.type.indexOf('scancode_')>-1)">
                                    <div class="form-group">
                                    <label id="txtMenuLabel" for="txtMenuKey" class="text-dark font-weight-bold" style="font-size: 0.9rem;" >
                                        <span v-if="selectedButton.type=='click'">菜单点击Key</span>
                                        <span v-else>事件Key</span>
                                    </label>
                                    <!-- :value="currMenuType!='view'?[currMenuType+'_'+selectedButton.first+'_'+selectedButton.second]:''" -->
                                    <input id="txtMenuKey" type="text" name="menuName" datatype="*" v-model="GetKey"  autocomplete="off" class="form-control form-control-sm w-50"  placeholder="请输入用于服务器二次开发识别的Key">
                                    <small id="txtMenuHelp" class="form-text text-muted"></small>
                                        </div>
                                </div>

                                <%--网页--%>
                                <div id="form-url" v-if="selectedButton.first>0 && selectedButton.type=='view'">
                                    <div class="form-group">
                                    <label for="txturl" class="text-dark font-weight-bold" style="font-size: 0.9rem;">
                                        页面地址
                                    </label>
                                    <input id="txturl" type="text" name="menuName"  datatype="*" v-model="selectedButton.url" autocomplete="off" class="form-control form-control-sm w-75"  placeholder="请输入页面地址，以http(s)开头">
                                    <small id="txturlHelp" class="form-text text-muted"></small>
                                        </div>
                                </div>

                                <%--素材消息--%>
                                <div id="form-media" v-if="selectedButton.first>0 && selectedButton.type=='media_id'">
                                    <div class="form-group">
                                    <label for="txtmedia" class="text-dark font-weight-bold" style="font-size: 0.9rem;">
                                        素材media_id
                                    </label>
                                    <input id="txtmedia" type="text" name="menuName" autocomplete="off"  datatype="*" v-model="selectedButton.media_id" class="form-control form-control-sm w-50" placeholder="从素材库中选择">
                                    <small id="txtmediaHelp" class="form-text text-muted"></small>
                                        </div>
                                </div>

                                <%--小程序--%>
                                <div id="form-miniprogram"  v-if="selectedButton.first>0 && selectedButton.type=='miniprogram'">
                                    <div class="form-group">
                                    <label for="txtMiniprogramId" class="text-dark font-weight-bold" style="font-size: 0.9rem;">
                                        小程序AppId</label>
                                    <input id="txtMiniprogramId" type="text" name="menuName" autocomplete="off"  datatype="*" v-model="selectedButton.AppId" class="form-control form-control-sm w-50" placeholder="请输入小程序AppId（必填）">
                                    </div>
                                     <div class="form-group">
                                    <label for="txtMiniprogramPath" class="text-dark font-weight-bold mt-3"  style="font-size: 0.9rem;">
                                        小程序PagePath</label>
                                    <input id="txtMiniprogramPath" type="text" name="menuName" autocomplete="off"  datatype="*" v-model="selectedButton.PagePath" class="form-control form-control-sm w-75"  placeholder="请输入小程序PagePath（必填）">
                                         </div>
                                     <div class="form-group">
                                    <label for="txtMiniprogramWeb" class="text-dark font-weight-bold mt-3"  style="font-size: 0.9rem;">
                                        备用网页</label>
                                    <input id="txtMiniprogramWeb" type="text" name="menuName" autocomplete="off"  datatype="*" v-model="selectedButton.url" class="form-control form-control-sm w-75"  placeholder="请输入网页地址，以http(s)开头">
                                    <small id="txtMiniprogramWebHelp"
                                        class="form-text text-muted">旧版微信客户端无法支持小程序，用户点击菜单时将会打开备用网页。</small>
                                         </div>
                                </div>
                            </div>

                        </div>
                    </div>
                </div>
            </div>



        </div>

        <div class="tab-content" style="display: none">
            <dl>
                <dt>注意事项说明</dt>
                <dd>
                    <p>1、自定义菜单最多包括3个一级菜单，每个一级菜单最多包含5个二级菜单。</p>
                    <p>2、一级菜单标题长度不超过5个汉字(16个字节)，二级菜单标题长度不超过13个汉字(40个字节)</p>
                    <p>3、发送消息回复规则长度不超过128字节</p>
                    <p>4、打开链接长度不超过256字节</p>
                    <p>5、菜单文字1个字母与数字为1字节，1个汉字为3字节</p>
                    <p>6、菜单设置成功后，手机端可能有缓存，需要等待一段时间微信客户端才会展现出来。也可以取消重新关注公众账号，可马上看到最新菜单。</p>
                </dd>
            </dl>
            <dl>
                <dt>按钮类型说明</dt>
                <dd>
                    <p><b>1、click：点击推事件</b></p>
                    <p>
                        用户点击click类型按钮后，微信服务器会通过消息接口推送消息类型为event的结构给开发者（参考消息接口指南），并且带上按钮中开发者填写的key值，开发者可以通过自定义的key值与用户进行交互；
                    <p><b>2、view：跳转URL</b></p>
                    <p>用户点击view类型按钮后，微信客户端将会打开开发者在按钮中填写的网页URL，可与网页授权获取用户基本信息接口结合，获得用户基本信息。</p>
                    <p><b>3、scancode_push：扫码推事件</b></p>
                    <p>用户点击按钮后，微信客户端将调起扫一扫工具，完成扫码操作后显示扫描结果（如果是URL，将进入URL），且会将扫码的结果传给开发者，开发者可以下发消息。</p>
                    <p><b>4、scancode_waitmsg：扫码推事件且弹出“消息接收中”提示框</b></p>
                    <p>用户点击按钮后，微信客户端将调起扫一扫工具，完成扫码操作后，将扫码的结果传给开发者，同时收起扫一扫工具，然后弹出“消息接收中”提示框，随后可能会收到开发者下发的消息。</p>
                    <p><b>5、pic_sysphoto：弹出系统拍照发图</b></p>
                    <p>用户点击按钮后，微信客户端将调起系统相机，完成拍照操作后，会将拍摄的相片发送给开发者，并推送事件给开发者，同时收起系统相机，随后可能会收到开发者下发的消息。</p>
                    <p><b>6、pic_photo_or_album：弹出拍照或者相册发图</b></p>
                    <p>用户点击按钮后，微信客户端将弹出选择器供用户选择“拍照”或者“从手机相册选择”。用户选择后即走其他两种流程。</p>
                    <p><b>7、pic_weixin：弹出微信相册发图器</b></p>
                    <p>用户点击按钮后，微信客户端将调起微信相册，完成选择操作后，将选择的相片发送给开发者的服务器，并推送事件给开发者，同时收起相册，随后可能会收到开发者下发的消息。</p>
                    <p><b>8、location_select：弹出地理位置选择器</b></p>
                    <p>用户点击按钮后，微信客户端将调起地理位置选择工具，完成选择操作后，将选择的地理位置发送给开发者的服务器，同时收起位置选择工具，随后可能会收到开发者下发的消息。</p>
                    <p><b>9、media_id：下发消息（除文本消息）</b></p>
                    <p>
                        用户点击media_id类型按钮后，微信服务器会将开发者填写的永久素材id对应的素材下发给用户，永久素材类型可以是图片、音频、视频、图文消息。请注意：永久素材id必须是在“素材管理/新增永久素材”接口上传后获得的合法id。
                    </p>
                    <p><b>10、view_limited：跳转图文消息URL</b></p>
                    <p>
                        用户点击view_limited类型按钮后，微信客户端将打开开发者在按钮中填写的永久素材id对应的图文消息URL，永久素材类型只支持图文消息。请注意：永久素材id必须是在“素材管理/新增永久素材”接口上传后获得的合法id。
                    </p>
                    <p><b>11、miniprogram：跳转小程序</b></p>
                    <p>
                        用户点击miniprogram类型按钮后，微信客户端将打开开发者在按钮中填写的小程序页面。<br>
                        appid： 是你小程序的appid，在小程序后台获取；<br>
                        pagepath： 小程序页面路径，表示用户点击菜单后，跳转到哪个小程序页面，现在还不支持参数；<br>
                        url:    必填项； 你的网页链接，表示如果用户微信客户端版本很老，无法打开你的小程序，将会跳转到这个 url 链接上。
                    </p>
                </dd>
            </dl>
        </div>
        <!--/内容-->

        <!--工具栏-->
        <div class="page-footer">
            <div class="btn-wrap text-center">
                <input type="button" id="btnSave" onclick="SaveMenu()" class="btn" value="保存菜单(数据库)" />
                <input type="button" id="btnPull" onclick="PullMenu()" class="btn green" value="拉取菜单(微信)" />
                <input type="button" id="btnPush" onclick="PushMenu()" class="btn green" value="推送菜单(微信)" />
                <input type="button" id="btnDelete" onclick="DeleteMenu()" class="btn pink" value="删除菜单(微信)" />
                <!-- <asp:Button ID="btnSubmit" runat="server" Text="提交保存" CssClass="btn btn-primary"
                    OnClick="btnSubmit_Click" /> -->
                <input name="btnReturn" type="button" value="返回上一页" class="btn yellow"
                    onclick="javascript: history.back(-1);" />
            </div>
        </div>
        <!--/工具栏-->

    </form>
           
    <script type="text/javascript" charset="utf-8" src="../../scripts/jquery/jquery-1.11.2.min.js"></script>
    <script type="text/javascript" charset="utf-8" src="../../scripts/jquery/Validform_v5.3.2_min.js"></script>
    <script type="text/javascript" charset="utf-8" src="../../scripts/artdialog/dialog-plus-min.js"></script>
    <script type="text/javascript" charset="utf-8" src="../js/laymain.js"></script>
    <script type="text/javascript" charset="utf-8" src="../js/common.js"></script>
    <script type="text/javascript" charset="utf-8" src="../../scripts/vue/vue.min.js"></script>


    <script type="text/javascript">

        //  在JS中，
        //  event.currentTarget获取到的是click事件绑定的DOM对象，
        //  event.target获取到的为当前所点击的DOM对象。


        //vue与jquery同时使用，jquery事件无效解决：
        //1、vue写在ready事件外面，jquery写在ready事件里面
        //2、都在ready事件里面，vue需要写在jquery事件之前sub_button
        var vm = new Vue({
            el: "#row",
            data: {
                validObj: null, //Validform 实例
                selectedButton: {
                    type: "", //type用于判断增加的菜单类型及index
                    first: 0, //当前选中菜单列索引(从1开始)
                    second: 0,//当前选中菜单行索引(主菜单从0开始，子菜单从1开始)
                    name: "",
                    type: "click",
                    key: "",
                    url: "",
                    AppId: "",
                    PagePath: "",
                    media_id: ""
                },
                Menus: [
                    // {
                    //     button: { "name": "主菜单C", "type": "click", "key": "CCC" },
                    //     sub_button: [
                    //         { "name": "子菜单1", "type": "click", "key": "3111" }
                    //     ]
                    // }
                ]
            },
            created: function () {
                //初始化表单验证
                this.validObj = $("#form1").initValidform(".form-group");
                //动态事件：使用window函数
                //window.MenuClick = this.MenuClick;
            },
            mounted: function () {
                //从微信拉取菜单
                PullMenuFunction();
            },
            updated: function () {
                //从数据库获取菜单
                if (this.selectedButton.addtype == "" && this.Menus.length == 0) {
                    GetMenu();
                }
                //console.log("1==我会先执行");

                //动态事件：使用$nextTick,自带event参数 
                this.$nextTick(function () {
                    //在下次 DOM 更新循环结束之后执行这个回调。在修改数据之后立即使用这个方法，获取更新后的DOM.
                    //console.log("3==我只能等页面渲染完了才会立即执行");
                })
                //console.log("2==我虽然在最后但会比$nextTick先执行")

                //点击加号新增菜单后，默认选中新增的菜单项
                if (this.selectedButton.addtype == "button") {
                    $(".menu_item > .menu_link:not([class*='menu_add'])").last().click();
                }
                else if (this.selectedButton.addtype == "sub_button") {
                    $(".menu_item").eq(this.selectedButton.first - 1).find(".sub_menu_item > .menu_link:not([class*='menu_add'])").last().click();
                }

                //每次都清空type，为下次判断准备
                this.selectedButton.addtype = "";
                //触发菜单类型的change事件
                this.MenuTypeChange();
            },
            computed: {
                //根据菜单名称生成key
                GetKey: function () {
                    return this.selectedButton.key = this.selectedButton.type + "_" + GetPinyinSync(this.selectedButton.name);
                }
            },
            methods: {
                //菜单类型事件
                MenuTypeChange: function () {
                    //有选中按钮时，自动验证
                    if (this.selectedButton.first > 0)
                        this.validObj.check();
                },
                //新增一级菜单
                MenuAdd: function (event) {
                    //var currHtml = $(event.currentTarget);

                    var index = this.Menus.length + 1;
                    var _name = "子菜单" + index;
                    var _key = ""; // "click_" + GetPinyinSync(_name); //通过计算属性得到key，这里可以不需要
                    var data = { button: { "name": _name, "type": "click", "key": _key }, sub_button: [] };
                    this.Menus.push(data);

                    this.selectedButton = data.button; //这样通过中间变量data，将selectedButton与Menus联动起来了
                    this.selectedButton.addtype = "button";
                    this.selectedButton.first = index;
                    this.selectedButton.second = 0;
                },


                //新增二级菜单
                SubMenuAdd: function (event) {                    
                    if (CheckSubmit()) {
                        var currHtml = $(event.currentTarget);

                        var index = currHtml.attr("index");
                        var subIndex = currHtml.attr("subIndex");

                        var _name = "子菜单" + subIndex;
                        var _key = "";// "click_" + GetPinyinSync(_name);  //通过计算属性得到key，这里可以不需要

                        var subdata = { "name": _name, "type": "click", "key": _key };
                        //this.Menus[index - 1].sub_button.unshift(subdata);
                        this.Menus[index - 1].sub_button.push(subdata);

                        this.selectedButton = subdata;
                        this.selectedButton.addtype = "sub_button";
                        this.selectedButton.first = index;
                        this.selectedButton.second = subIndex;
                    }
                    else {
                         jsprint("请正确填写表单！", "");
                    }
                },

                //删除当前选中菜单
                MenuDelete: function () {
                    var _this = this;
                    if (_this.selectedButton.first > 0) {
                        if (_this.selectedButton.second == 0) {
                            parent.jsconfirm("删除后“" + _this.selectedButton.name + "”菜单下设置的二级菜单内容将被同时删除", function () {
                                _this.Menus.splice(_this.selectedButton.first - 1, 1);
                                $(".menu_list .menu_link").removeClass("menu_selected");
                                _this.ResetSelectedMenu();
                                _this.selectedButton.addtype = "delete";
                            });
                        }
                        else {
                            parent.jsconfirm("删除后“" + _this.selectedButton.name + "”菜单下设置的内容将被删除？", function () {
                                _this.Menus[_this.selectedButton.first - 1].sub_button.splice(_this.selectedButton.second - 1, 1);
                                $(".menu_list .menu_link").removeClass("menu_selected");
                                _this.ResetSelectedMenu();
                                _this.selectedButton.addtype = "delete";
                            });
                        }

                    }
                },

                //重置selectedButton对象
                ResetSelectedMenu: function () {
                    this.selectedButton = { type: "", first: 0, second: 0, name: "", type: "click", key: "", url: "", AppId: "", PagePath: "", media_id: "" };
                },

                //菜单选中
                MenuClick: function (event, first, second) {
                    if (CheckSubmit()) {
                        var currHtml = $(event.currentTarget);

                        //自动验证
                        this.validObj.check();

                        $(".menu_list .menu_link").removeClass("menu_selected");
                        currHtml.addClass("menu_selected");

                        var _buttonData = null;
                        if (second == 0) {
                            _buttonData = this.Menus[first - 1].button;
                        }
                        else {
                            _buttonData = this.Menus[first - 1].sub_button[second - 1];
                        }

                        //console.log(JSON.stringify(_buttonData));

                        this.selectedButton = _buttonData;
                        this.selectedButton.addtype = "";

                        //重置first和second这2个坐标值
                        this.selectedButton.first = first;
                        this.selectedButton.second = second;

                        //console.log(JSON.stringify(_buttonData));
                        //console.log(JSON.stringify(this.selectedButton));
                    }
                    else {
                         jsprint("请正确填写表单！", "");
                    }
                },
                //向左移动
                ArrowLeft: function () {
                    if (this.selectedButton.second == 0 && this.selectedButton.first > 1) {
                        //当前选中按钮
                        var _currButton = this.Menus[this.selectedButton.first - 1];
                        var _currIndex = this.Menus.indexOf(_currButton);

                        //位置互换
                        this.Menus.splice(_currIndex, 1);
                        this.Menus.splice(_currIndex - 1, 0, _currButton);

                        //选中当前按钮(因为dom结构没有变化 只是位置互换了，所以可以在这里操作换位后的dom)
                        $(".menu_item > .menu_link:not([class*='menu_add'])").eq(_currIndex - 1).click();
                    }
                },
                //向右移动
                ArrowRight: function () {
                    if (this.selectedButton.second == 0 && this.selectedButton.first < 3) {
                        //当前选中按钮
                        var _currButton = this.Menus[this.selectedButton.first - 1];
                        var _currIndex = this.Menus.indexOf(_currButton);

                        //位置互换
                        this.Menus.splice(_currIndex, 1);
                        this.Menus.splice(_currIndex + 1, 0, _currButton);

                        //选中当前按钮(因为dom结构没有变化 只是位置互换了，所以可以在这里操作换位后的dom)
                        $(".menu_item > .menu_link:not([class*='menu_add'])").eq(_currIndex + 1).click();
                    }
                },
                //向上移动
                ArrowUp: function () {
                    if (this.selectedButton.second > 1) {
                        //当前按钮所在的sub_button数组
                        var _currSubButtons = this.Menus[this.selectedButton.first - 1].sub_button;

                        console.log("*****************");

                        //当前选中按钮
                        var _currButton = _currSubButtons[this.selectedButton.second - 1];
                        var _currIndex = _currSubButtons.indexOf(_currButton);

                        //目标按钮
                        //var _targetButton = _currSubButtons[this.selectedButton.second-2];                    
                        //console.log(_currIndex)
                        //console.log(JSON.stringify(_currButton));
                        //console.log(JSON.stringify(_targetButton));

                        //位置互换
                        _currSubButtons.splice(_currIndex, 1);
                        _currSubButtons.splice(_currIndex - 1, 0, _currButton);

                        //选中当前按钮(因为dom结构没有变化 只是位置互换了，所以可以在这里操作换位后的dom)
                        $(".menu_item").eq(this.selectedButton.first - 1).find(".sub_menu_item > .menu_link:not([class*='menu_add'])").eq(_currIndex - 1).click();
                    }
                },
                //向下移动
                ArrowDown: function () {
                    if (this.selectedButton.second > 0 && this.selectedButton.second < 5) {
                        //当前按钮所在的sub_button数组
                        var _currSubButtons = this.Menus[this.selectedButton.first - 1].sub_button;

                        //当前选中按钮
                        var _currButton = _currSubButtons[this.selectedButton.second - 1];
                        var _currIndex = _currSubButtons.indexOf(_currButton);

                        //位置互换
                        _currSubButtons.splice(_currIndex, 1);
                        _currSubButtons.splice(_currIndex + 1, 0, _currButton);

                        //选中当前按钮(因为dom结构没有变化 只是位置互换了，所以可以在这里操作换位后的dom)
                        $(".menu_item").eq(this.selectedButton.first - 1).find(".sub_menu_item > .menu_link:not([class*='menu_add'])").eq(_currIndex + 1).click();
                    }
                }
            } //end methods
        });


        /************************按钮操作***************************/

        //检查表单是否验证通过
        function CheckSubmit() {
            var submit = false;
            //有选中项时，必须验证通过才可执行方法
            if (vm.selectedButton.first > 0 && vm.validObj.check()) {
                submit = true;
            }
            if (vm.selectedButton.first == 0) {
                submit = true;
            }

            return submit;
        }

        //获取菜单
        function GetMenu() {
            var id = getUrlParam("id");
            var data = "id=" + id;
            $.post("/api/weixin/WXHandler.ashx?action=GetMenus", data, function (msg) {
                console.log("获取菜单");
                if (msg.status == 0) {
                    vm.Menus = msg.data;
                    //jsprint("获取菜单成功！");
                }
                else {
                    jsprint("获取菜单失败：" + msg.msg);
                }
            }, "json");
        }

        //保存菜单
        function SaveMenu() {
            if (CheckSubmit()) {
                SaveMenuFunction(true);
            }
        }
        //保存菜单方法体
        function SaveMenuFunction(ShowMsg) {
            var id = getUrlParam("id");
            var data = "id=" + id + "&menus=" + JSON.stringify(vm.Menus);
            $.post("/api/weixin/WXHandler.ashx?action=SaveMenus", data, function (msg) {
                console.log("保存菜单");
                if (msg.status == 0) {
                    if (ShowMsg)
                        jsprint("保存菜单成功！", "");
                }
                else {
                    if (ShowMsg)
                        jsprint("保存菜单失败：" + msg.msg, "");
                }
            }, "json");
        }

        //拉取菜单
        function PullMenu() {
            parent.jsconfirm("确定要拉取微信菜单吗（替换当前编辑中的菜单）？", function () {
                PullMenuFunction(true);
            });
        }
        //拉取菜单方法体
        function PullMenuFunction(ShowMsg) {
            var id = getUrlParam("id");
            var data = "id=" + id;
            $.post("/api/weixin/WXHandler.ashx?action=PullMenus", data, function (msg) {
                console.log("拉取微信菜单");
                if (msg.length > 0) {
                    vm.Menus = msg;

                    $(".menu_list .menu_link").removeClass("menu_selected");
                    vm.ResetSelectedMenu();
                    if (ShowMsg)
                        jsprint("拉取微信菜单成功！", "");
                }
                else {
                    if (ShowMsg)
                        jsprint("微信未配置菜单！", "");
                }
            }, "json");
        }

        //推送菜单
        function PushMenu() {
            if (CheckSubmit()) {
                parent.jsconfirm("确定要推送微信菜单吗（替换微信现有的菜单）？", function () {
                    var id = getUrlParam("id");
                    var data = "id=" + id + "&menus=" + JSON.stringify(vm.Menus);
                    $.post("/api/weixin/WXHandler.ashx?action=PushMenus", data, function (msg) {
                        console.log("推送微信菜单");
                        if (msg.status == 0) {
                            jsprint("推送微信菜单成功！", "");

                            //推送成功自动保存到数据库
                            SaveMenuFunction();
                        }
                        else {
                            jsprint("推送微信菜单失败：" + msg.msg, "");
                        }
                    }, "json");
                });
            }
        }

        //删除菜单
        function DeleteMenu() {
            parent.jsconfirm("确定要删除微信菜单吗（清空微信现有的菜单）？", function () {
                var id = getUrlParam("id");
                var data = "id=" + id;
                $.post("/api/weixin/WXHandler.ashx?action=DeleteMenus", data, function (msg) {
                    console.log("删除微信菜单");
                    if (msg.errcode == 0) {
                        jsprint("删除微信菜单成功！", "");
                    }
                    else {
                        jsprint("删除微信菜单失败：" + msg.errmsg, "");
                    }
                }, "json");
            });
        }

    </script>
</body>

</html>