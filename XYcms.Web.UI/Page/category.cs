using System;
using System.Collections.Generic;
using System.Text;
using System.Web;
using XYcms.Common;

namespace XYcms.Web.UI.Page
{
    /// <summary>
    /// 栏目页继承此类
    /// </summary>
    public partial class category : Web.UI.BasePage
    {
        //这些变量都是URL重写中带过来的参数，获取到后暴露给前台html页面直接调用

        /*新增3个分页参数(page,totalcount,pagelist)，使其具备列表页功能，支持分页的玩法*/
        protected int page;         //当前页码
        protected int totalcount;   //OUT数据总数
        protected string pagelist;  //分页页码


        protected int category_id; //类别ID
        protected string category_index;  //类别调用名(老)
        protected string call_index;  //类别调用名(新)
        protected Model.article_category model = null;

        /// <summary>
        /// 重写虚方法,此方法将在Init事件前执行
        /// </summary>
        protected override void ShowPage()
        {
            try
            {

                page = XYRequest.GetQueryInt("page", 1);

                category_id = XYRequest.GetQueryInt("category_id");
                category_index = XYRequest.GetQueryString("category_index", true);
                call_index = XYRequest.GetQueryString("call_index", true);


                BLL.article_category bll = new BLL.article_category();

                if (category_id > 0) //如果ID获取到，将使用ID
                {
                    if (!bll.Exists(category_id))
                    {
                        HttpContext.Current.Response.Redirect(linkurl("error", "?msg=" + Utils.UrlEncode("出错啦，您要浏览的页面不存在或已删除！")));
                        return;
                    }
                    model = bll.GetModel(category_id);
                    call_index = model.call_index;
                }
                else if (!string.IsNullOrEmpty(call_index)) //否则检查设置的别名
                {
                    if (!bll.Exists(site_id, call_index))
                    {
                        HttpContext.Current.Response.Redirect(linkurl("error", "?msg=" + Utils.UrlEncode("出错啦，您要浏览的页面不存在或已删除！")));
                        return;
                    }
                    model = bll.GetModel(site_id, call_index);
                    category_id = model.id;
                }
                else
                {
                    return;
                }

                //跳转URL
                if (model.link_url != null)
                {
                    model.link_url = model.link_url.Trim();
                }
                if (!string.IsNullOrEmpty(model.link_url))
                {
                    HttpContext.Current.Response.Redirect(model.link_url);
                }
            }
            catch (Exception ex)
            {
                //log4net.ILog log = log4net.LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
                Response.Write("出错了，详情请查看日志");
                //log.Error(ex.ToString());
            }
        }
    }
}
