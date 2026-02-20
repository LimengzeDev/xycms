using System;
using System.Collections.Generic;
using System.Web;
using System.Data;
using System.Text;
using XYcms.Common;

namespace XYcms.Web.UI.Page
{
    public partial class error : System.Web.UI.Page
    {
        //protected internal Model.siteconfig config = new BLL.siteconfig().loadConfig();
        protected internal Model.sites config = new BLL.sites().GetModelCache(); //获得站点配置信息
        protected string msg = string.Empty;

        /// <summary>
        /// 重写虚方法,此方法将在Init事件前执行
        /// </summary>
        public error()
        {
            //msg = Utils.ToHtml(XYRequest.GetQueryString("msg"));
            msg = XYRequest.GetQueryString("msg");
        }

    }
}
