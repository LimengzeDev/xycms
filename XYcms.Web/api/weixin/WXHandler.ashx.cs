using Senparc.NeuChar.Entities;
using Senparc.Weixin.Entities;
using Senparc.Weixin.MP;
using Senparc.Weixin.MP.CommonAPIs;
using Senparc.Weixin.MP.Containers;
using Senparc.Weixin.MP.Entities;
using Senparc.Weixin.MP.Entities.Menu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.SessionState;
using XYcms.Common;
using XYcms.Web.UI;

namespace XYcms.Web.api.weixin
{
    /// <summary>
    /// WXHandler 的摘要说明
    /// </summary>
    public class WXHandler : IHttpHandler, IRequiresSessionState
    {
        /// <summary>
        /// 要与基本配置中的Token一致
        /// </summary>
        public string Token = "weixin";

        public void ProcessRequest(HttpContext context)
        {
            #region 验证微信签名 保持默认即可(第一次验证才需要)
            string signature = context.Request["signature"];
            string timestamp = context.Request["timestamp"];
            string nonce = context.Request["nonce"];
            string echostr = context.Request["echostr"];


            if (context.Request.HttpMethod == "GET")
            {
                //get method - 仅在微信后台填写URL验证时触发
                if (CheckSignature.Check(signature, timestamp, nonce, Token))
                {
                    context.Response.Write(echostr); //返回随机字符串则表示验证通过
                }
                else
                {
                    context.Response.Write("failed:" + signature + "," + CheckSignature.GetSignature(timestamp, nonce, Token));
                }
            }
            else if (context.Request.HttpMethod == "POST")
            {
                //判断Post方式请求

                //检查管理员是否登录
                //if (!new ManagePage().IsAdminLogin())
                //{
                //    context.Response.Write("{\"status\": 0, \"msg\": \"尚未登录或已超时，请登录后操作！\"}");
                //    return;
                //}
                //取得处事类型
                string action = XYRequest.GetQueryString("action");
                switch (action)
                {
                    case "GetMenus": //获取菜单(数据库)
                        GetMenus(context);
                        break;
                    case "SaveMenus": //保存菜单(数据库)
                        SaveMenus(context);
                        break;
                    case "PullMenus": //拉取菜单(微信)
                        PullMenus(context);
                        break;
                    case "PushMenus": //推送菜单(微信)
                        PushMenus(context);
                        break;
                    case "DeleteMenus": //删除菜单(微信)
                        DeleteMenus(context);
                        break;
                }

            }
            #endregion
        }

        #region 获取菜单
        /// <summary>
        /// 获取菜单
        /// </summary>
        /// <param name="context"></param>
        private void GetMenus(HttpContext context)
        {
            int _id = XYRequest.GetFormInt("id");
            BLL.weixin_account bll = new BLL.weixin_account();

            Model.weixin_account model = bll.GetModel(_id);
            if (model != null)
            {
                context.Response.Write($"{{\"status\": 0, \"msg\": \"获取成功！\",\"data\":{model.menus}}}");
            }
            else
            {
                context.Response.Write("{\"status\": -1, \"msg\": \"实例不存在！\"}");
            }

        }
        #endregion

        #region 保存菜单
        /// <summary>
        /// 保存菜单
        /// </summary>
        /// <param name="context"></param>
        private void SaveMenus(HttpContext context)
        {
            int _id = XYRequest.GetFormInt("id");
            string _menus = XYRequest.GetFormString("menus");

            BLL.weixin_account bll = new BLL.weixin_account();

            Model.weixin_account model = bll.GetModel(_id);
            if (model != null)
            {
                model.menus = _menus;
                if (bll.Update(model))
                {
                    context.Response.Write("{\"status\": 0, \"msg\": \"保存成功！\"}");
                }
                else
                {
                    context.Response.Write("{\"status\": 0, \"msg\": \"保存失败！\"}");
                }
            }
            else
            {
                context.Response.Write("{\"status\": -1, \"msg\": \"实例不存在！\"}");
            }

        }
        #endregion

        #region 拉取菜单
        /// <summary>
        /// 拉取菜单
        /// </summary>
        /// <param name="context"></param>
        private void PullMenus(HttpContext context)
        {
            StringBuilder _menus = new StringBuilder();
            int _id = XYRequest.GetFormInt("id");
            BLL.weixin_account bll = new BLL.weixin_account();
            Model.weixin_account model = bll.GetModel(_id);

            //获取AccessToken
            string accessToken = AccessTokenContainer.TryGetAccessToken(model.appid, model.appsecret);

            //获取菜单
            var result = CommonApi.GetMenu(accessToken);
            //JavaScriptSerializer jss = new JavaScriptSerializer();
            //context.Response.Write(jss.Serialize(result));

            if (result.ErrorCodeValue == 0)
            {
                var topButtonList = result.menu.button;
                int topNum = topButtonList.Count;

                _menus.Append("[");
                for (int i = 0; i < topNum; i++)
                {
                    var topButton = topButtonList[i];
                    if (topButton != null)
                    {
                        _menus.Append("{");

                        //有子菜单 
                        if (topButton.GetType() == typeof(SubButton))
                        {
                            _menus.AppendFormat("\"button\":{{\"name\":\"{0}\",\"first\":{1},\"second\":0}},", topButton.name, i + 1);
                            _menus.Append("\"sub_button\":[");

                            IList<SingleButton> subButtonList = ((SubButton)topButton).sub_button;
                            if (subButtonList != null && subButtonList.Count > 0)
                            {
                                for (int j = 0; j < subButtonList.Count; j++)
                                {
                                    var subButton = subButtonList[j];
                                    _menus.Append("{");

                                    _menus.Append(PullMenusButtonConvert(subButton));

                                    _menus.AppendFormat("\"first\":{0},", i + 1);
                                    _menus.AppendFormat("\"second\":{0}", j + 1);

                                    if (j == subButtonList.Count - 1) //最后一个
                                        _menus.Append("}");
                                    else
                                        _menus.Append("},");
                                }//end for
                            }//end if

                            _menus.Append("]");
                        }
                        else //主菜单
                        {
                            _menus.Append("\"button\":{");

                            _menus.Append(PullMenusButtonConvert(topButton));

                            _menus.AppendFormat("\"first\":{0},", i + 1);
                            _menus.Append("\"second\":0");
                            _menus.Append("},\"sub_button\":[]");
                        }

                        if (i == topNum - 1) //最后一个
                            _menus.Append("}");
                        else
                            _menus.Append("},");
                    }//end if

                }//end for


                _menus.Append("]");
            }//end if
            else //微信未配置菜单
            {
                _menus.Append("[]");
            }

            context.Response.Write(_menus.ToString());
        }
        #endregion

        #region 拉取菜单时按钮类型转换
        private string PullMenusButtonConvert(BaseButton button)
        {
            StringBuilder _buttons = new StringBuilder();

            if (button.GetType() == typeof(SingleClickButton))
            {
                SingleClickButton btn = (SingleClickButton)button;
                _buttons.AppendFormat("\"type\":\"{0}\",", btn.type);
                _buttons.AppendFormat("\"name\":\"{0}\",", btn.name);
                _buttons.AppendFormat("\"key\":\"{0}\",", btn.key);
            }
            else if (button.GetType() == typeof(SingleViewButton))
            {
                SingleViewButton btn = (SingleViewButton)button;
                _buttons.AppendFormat("\"type\":\"{0}\",", btn.type);
                _buttons.AppendFormat("\"name\":\"{0}\",", btn.name);
                _buttons.AppendFormat("\"url\":\"{0}\",", btn.url);
            }
            else if (button.GetType() == typeof(SingleMiniProgramButton))
            {
                SingleMiniProgramButton btn = (SingleMiniProgramButton)button;
                _buttons.AppendFormat("\"type\":\"{0}\",", btn.type);
                _buttons.AppendFormat("\"name\":\"{0}\",", btn.name);
                _buttons.AppendFormat("\"AppId\":\"{0}\",", btn.appid);
                _buttons.AppendFormat("\"PagePath\":\"{0}\",", btn.pagepath);
                _buttons.AppendFormat("\"url\":\"{0}\",", btn.url);
            }
            else if (button.GetType() == typeof(SingleMediaIdButton))
            {
                SingleMediaIdButton btn = (SingleMediaIdButton)button;
                _buttons.AppendFormat("\"type\":\"{0}\",", btn.type);
                _buttons.AppendFormat("\"name\":\"{0}\",", btn.name);
                _buttons.AppendFormat("\"media_id\":\"{0}\",", btn.media_id);
            }
            else if (button.GetType() == typeof(SingleScancodePushButton))
            {
                SingleScancodePushButton btn = (SingleScancodePushButton)button;
                _buttons.AppendFormat("\"type\":\"{0}\",", btn.type);
                _buttons.AppendFormat("\"name\":\"{0}\",", btn.name);
                _buttons.AppendFormat("\"key\":\"{0}\",", btn.key);
            }
            else if (button.GetType() == typeof(SingleScancodeWaitmsgButton))
            {
                SingleScancodeWaitmsgButton btn = (SingleScancodeWaitmsgButton)button;
                _buttons.AppendFormat("\"type\":\"{0}\",", btn.type);
                _buttons.AppendFormat("\"name\":\"{0}\",", btn.name);
                _buttons.AppendFormat("\"key\":\"{0}\",", btn.key);
            }
            else if (button.GetType() == typeof(SinglePicPhotoOrAlbumButton))
            {
                SinglePicPhotoOrAlbumButton btn = (SinglePicPhotoOrAlbumButton)button;
                _buttons.AppendFormat("\"type\":\"{0}\",", btn.type);
                _buttons.AppendFormat("\"name\":\"{0}\",", btn.name);
                _buttons.AppendFormat("\"key\":\"{0}\",", btn.key);
            }
            else if (button.GetType() == typeof(SinglePicSysphotoButton))
            {
                SinglePicSysphotoButton btn = (SinglePicSysphotoButton)button;
                _buttons.AppendFormat("\"type\":\"{0}\",", btn.type);
                _buttons.AppendFormat("\"name\":\"{0}\",", btn.name);
                _buttons.AppendFormat("\"key\":\"{0}\",", btn.key);
            }
            else if (button.GetType() == typeof(SinglePicWeixinButton))
            {
                SinglePicWeixinButton btn = (SinglePicWeixinButton)button;
                _buttons.AppendFormat("\"type\":\"{0}\",", btn.type);
                _buttons.AppendFormat("\"name\":\"{0}\",", btn.name);
                _buttons.AppendFormat("\"key\":\"{0}\",", btn.key);
            }
            else if (button.GetType() == typeof(SingleLocationSelectButton))
            {
                SingleLocationSelectButton btn = (SingleLocationSelectButton)button;
                _buttons.AppendFormat("\"type\":\"{0}\",", btn.type);
                _buttons.AppendFormat("\"name\":\"{0}\",", btn.name);
                _buttons.AppendFormat("\"key\":\"{0}\",", btn.key);
            }

            return _buttons.ToString();
        }
        #endregion

        #region 推送菜单
        /// <summary>
        /// 推送菜单
        /// </summary>
        /// <param name="context"></param>
        private void PushMenus(HttpContext context)
        {
            try
            {
                string _menus = XYRequest.GetFormString("menus");
                JavaScriptSerializer jss = new JavaScriptSerializer();
                List<MyMenu> _myMenus = jss.Deserialize<List<MyMenu>>(_menus);


                int _id = XYRequest.GetFormInt("id");
                BLL.weixin_account bll = new BLL.weixin_account();
                Model.weixin_account model = bll.GetModel(_id);

                //获取AccessToken
                string accessToken = AccessTokenContainer.TryGetAccessToken(model.appid, model.appsecret);

                //重新整理按钮信息
                ButtonGroup bg = new ButtonGroup();
                IList<BaseButton> topList = new List<BaseButton>();

                for (int i = 0; i < _myMenus.Count; i++)
                {
                    MyButton _button = _myMenus[i].button;
                    List<MyButton> _sub_buttons = _myMenus[i].sub_button;

                    if (string.IsNullOrWhiteSpace(_button.name))
                    {
                        // 如果名称为空，则忽略该菜单，以及下面的子菜单
                        continue;
                    }

                    //有子菜单
                    if (_sub_buttons.Count > 0)
                    {
                        IList<SingleButton> subList = new List<SingleButton>();

                        for (int j = 0; j < _sub_buttons.Count; j++)
                        {
                            MyButton _sub_button = _sub_buttons[j];

                            if (_sub_button.type.Equals("VIEW", StringComparison.OrdinalIgnoreCase))
                            {
                                SingleViewButton topSingleButton = new SingleViewButton();
                                topSingleButton.type = _sub_button.type;
                                topSingleButton.name = _sub_button.name;
                                topSingleButton.url = _sub_button.url;
                                subList.Add(topSingleButton);
                            }
                            else if (_sub_button.type.Equals("media_id", StringComparison.OrdinalIgnoreCase))
                            {
                                SingleMediaIdButton topSingleButton = new SingleMediaIdButton();
                                topSingleButton.type = _sub_button.type;
                                topSingleButton.name = _sub_button.name;
                                topSingleButton.media_id = _sub_button.media_id;
                                subList.Add(topSingleButton);
                            }
                            else if (_sub_button.type.Equals("miniprogram", StringComparison.OrdinalIgnoreCase))
                            {
                                SingleMiniProgramButton topSingleButton = new SingleMiniProgramButton();
                                topSingleButton.type = _sub_button.type;
                                topSingleButton.name = _sub_button.name;
                                topSingleButton.url = _sub_button.url;
                                topSingleButton.appid = _sub_button.AppId;
                                topSingleButton.pagepath = _sub_button.PagePath;
                                subList.Add(topSingleButton);
                            }
                            else
                            {
                                SingleClickButton topSingleButton = new SingleClickButton();
                                topSingleButton.type = _sub_button.type;
                                topSingleButton.name = _sub_button.name;
                                topSingleButton.key = _sub_button.key;
                                subList.Add(topSingleButton);
                            }
                        }//end for

                        SubButton topButton = new SubButton(_button.name);
                        topButton.sub_button.AddRange(subList);
                        topList.Add(topButton);
                    }
                    else
                    {
                        if (_button.type.Equals("VIEW", StringComparison.OrdinalIgnoreCase))
                        {
                            SingleViewButton topSingleButton = new SingleViewButton();
                            topSingleButton.type = _button.type;
                            topSingleButton.name = _button.name;
                            topSingleButton.url = _button.url;
                            topList.Add(topSingleButton);
                        }
                        else if (_button.type.Equals("media_id", StringComparison.OrdinalIgnoreCase))
                        {
                            SingleMediaIdButton topSingleButton = new SingleMediaIdButton();
                            topSingleButton.type = _button.type;
                            topSingleButton.name = _button.name;
                            topSingleButton.media_id = _button.media_id;
                            topList.Add(topSingleButton);
                        }
                        else if (_button.type.Equals("miniprogram", StringComparison.OrdinalIgnoreCase))
                        {
                            SingleMiniProgramButton topSingleButton = new SingleMiniProgramButton();
                            topSingleButton.type = _button.type;
                            topSingleButton.name = _button.name;
                            topSingleButton.url = _button.url;
                            topSingleButton.appid = _button.AppId;
                            topSingleButton.pagepath = _button.PagePath;
                            topList.Add(topSingleButton);
                        }
                        else
                        {
                            SingleClickButton topSingleButton = new SingleClickButton();
                            topSingleButton.type = _button.type;
                            topSingleButton.name = _button.name;
                            topSingleButton.key = _button.key;
                            topList.Add(topSingleButton);
                        }

                    }// end if


                }//end for

                bg.button.AddRange(topList);


                WxJsonResult result = CommonApi.CreateMenu(accessToken, bg);

                context.Response.Write($"{{\"status\": 0, \"msg\": \"ok！\",\"data\":{jss.Serialize(result)}}}");
            }
            catch(Exception ex)
            {
                context.Response.Write($"{{\"status\": -2, \"msg\": \"{ex.Message}！\"}}");
            }
        }
        #endregion

        #region 删除菜单
        /// <summary>
        /// 删除菜单
        /// </summary>
        /// <param name="context"></param>
        private void DeleteMenus(HttpContext context)
        {
            int _id = XYRequest.GetFormInt("id");
            JavaScriptSerializer jss = new JavaScriptSerializer();
            BLL.weixin_account bll = new BLL.weixin_account();
            Model.weixin_account model = bll.GetModel(_id);

            //获取AccessToken
            string accessToken = AccessTokenContainer.TryGetAccessToken(model.appid, model.appsecret);

            //删除菜单
            WxJsonResult result = CommonApi.DeleteMenu(accessToken);

            context.Response.Write(jss.Serialize(result));
        }
        #endregion


        #region 自定义菜单实体类
        public class MyMenu
        {
            public MyButton button { get; set; }
            public List<MyButton> sub_button { get; set; }
        }
        public class MyButton
        {
            public string name { get; set; }
            public string type { get; set; }
            public string key { get; set; }
            public string url { get; set; }
            public string AppId { get; set; }
            public string PagePath { get; set; }
            public string media_id { get; set; }
            public string first { get; set; }
            public string second { get; set; }
        }

        #endregion

        public bool IsReusable
        {
            get
            {
                return false;
            }
        }
    }
}