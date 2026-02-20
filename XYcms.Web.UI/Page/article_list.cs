using System;
using System.Collections.Generic;
using System.Text;
using XYcms.Common;

namespace XYcms.Web.UI.Page
{
    /// <summary>
    /// 列表页继承此类
    /// </summary>
    public partial class article_list : Web.UI.BasePage
    {
        protected int page;         //当前页码
        protected int category_id;  //类别ID
        protected string call_index;  //类别调用名
        protected int totalcount;   //OUT数据总数
        protected string pagelist;  //分页页码

        protected Model.article_category model = null; //分类的实体
        /// <summary>
        /// 重写虚方法,此方法将在Init事件前执行
        /// </summary>
        protected override void ShowPage()
        {
            page = XYRequest.GetQueryInt("page", 1);
            category_id = XYRequest.GetQueryInt("category_id");
            call_index = XYRequest.GetQueryString("call_index",true);
            BLL.article_category bll = new BLL.article_category();
            //model.title = "所有类别";
            if (category_id > 0) //如果ID获取到，将使用ID
            {
                if (bll.Exists(site_id, category_id))
                {
                    model = bll.GetModel(site_id, category_id);
                    call_index = model.call_index;
                }
            }
            else if(!string.IsNullOrEmpty(call_index))
            {
                if (bll.Exists(site_id, call_index))
                {
                    model = bll.GetModel(site_id, call_index);
                    category_id = model.id;
                }
            }

        }
    }
}
