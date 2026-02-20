<%@ Page Language="C#" AutoEventWireup="true" Inherits="XYcms.Web.Plugin.Analyse.analyse" ValidateRequest="false" %>
<%@ Import namespace="System.Collections.Generic" %>
<%@ Import namespace="System.Text" %>
<%@ Import namespace="System.Data" %>
<%@ Import namespace="XYcms.Common" %>

<script runat="server">
override protected void OnInit(EventArgs e)
{

	/* 
		This page was created by XYcms Template Engine at 2025/7/9 16:04:18.
		本页面代码由XYcms模板引擎生成于 2025/7/9 16:04:18. 
	*/

	base.OnInit(e);
	StringBuilder templateBuilder = new StringBuilder(220000);

	templateBuilder.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\">\r\n<html xmlns=\"http://www.w3.org/1999/xhtml\">\r\n<head>\r\n    <meta http-equiv=\"Content-Type\" content=\"text/html; charset=utf-8\" />\r\n    <title></title>\r\n    <link href=\"");
	templateBuilder.Append("/templates/main");
	templateBuilder.Append("/css/report.css\" rel=\"stylesheet\" type=\"text/css\" />\r\n    <script type=\"text/javascript\" charset=\"utf-8\" src=\"");
	templateBuilder.Append(Utils.ObjectToStr(config.webpath));
	templateBuilder.Append("scripts/jquery/jquery-1.11.2.min.js\"></");
	templateBuilder.Append("script>\r\n    <style type=\"text/css\">\r\n      .container{width:600px;}\r\n    </style>\r\n</head>\r\n<body>\r\n    <div class=\"container\">\r\n        <h2>各单位发布的政务公开中的文件通知数统计</h2>\r\n        ");
	string sqlStr = @"select case when isnull(real_name,'')='' then '(导数据前)' else real_name end real_name,count(1) num from xy_article a left join xy_manager b on a.[user_id]=b.id        where site_id=4 and a.category_id=6        group by b.real_name        order by num desc ";

	DataTable list = query_sql(sqlStr,null);

	templateBuilder.Append("\r\n        <table class=\"tb\">\r\n            <tr class=\"header\">\r\n                <th>单位</th>\r\n                <th>数量</th>\r\n            </tr>\r\n            ");
	foreach(DataRow dr in list.Rows)
	{

	templateBuilder.Append("\r\n            <tr class=\"row\">\r\n                <td>" + Utils.ObjectToStr(dr["real_name"]) + "</td>\r\n              <td style=\"text-align:center;\">" + Utils.ObjectToStr(dr["num"]) + "</td>\r\n            </tr>\r\n            ");
	}	//end for foreach

	templateBuilder.Append("\r\n        </table>\r\n    </div>\r\n</body>\r\n</html>");
	Response.Write(templateBuilder.ToString());
}
</script>
