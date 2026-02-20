using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using XYcms.Common;

namespace XYcms.Web.Controllers
{
    [RoutePrefix("api/menu")]
    public class MenuController : ApiBaseController
    {
        #region 获取菜单树数据
        [HttpGet]
        [Route("GetMenuTree")]
        public IHttpActionResult GetMenuTree()
        {
            if (HttpContext.Current.Session == null)
            {
                return BadRequest("Session 未启用");
            }
            DataResult result = new DataResult();
            result.code = (int)CodeTable.ResultCode.Succeed;
            result.msg = "成功";
            try
            {
                BLL.auth_module bll = new BLL.auth_module();
                object obj = bll.GetMenuTree("0",AdminInfo);

                result.data = obj;
                //context.Response.Write(JsonHelper.SerializeObject(obj));
                result.msg = "NO";
            }
            catch (Exception ex)
            {
                result.code = (int)CodeTable.ResultCode.Error;
                result.msg = "发生错误：" + ex.Message;
            }
            return Ok(result);
        }
        #endregion
    }
}
