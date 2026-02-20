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

	templateBuilder.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\">\r\n<html xmlns=\"http://www.w3.org/1999/xhtml\">\r\n<head>\r\n    <meta http-equiv=\"Content-Type\" content=\"text/html; charset=utf-8\" />\r\n    <title></title>\r\n  <link href=\"/admin/skin/default/style.css\" rel=\"stylesheet\" type=\"text/css\" />\r\n    <link href=\"");
	templateBuilder.Append("/templates/main");
	templateBuilder.Append("/css/report.css\" rel=\"stylesheet\" type=\"text/css\" />\r\n    <script type=\"text/javascript\" charset=\"utf-8\" src=\"");
	templateBuilder.Append(Utils.ObjectToStr(config.webpath));
	templateBuilder.Append("scripts/jquery/jquery-1.11.2.min.js\"></");
	templateBuilder.Append("script>\r\n    <script type=\"text/javascript\" charset=\"utf-8\" src=\"/scripts/datepicker/WdatePicker.js\"></");
	templateBuilder.Append("script>\r\n    <style type=\"text/css\">\r\n      .container{width:800px;}\r\n    </style>\r\n  <script>\r\n    $(function(){\r\n      $(\"#btnSearch\").click(function(){\r\n        window.location.href=window.location.pathname+\"?txtStart=\"+$(\"#txtStart\").val().trim()+\"&txtEnd=\"+$(\"#txtEnd\").val().trim();\r\n      });\r\n    })\r\n  </");
	templateBuilder.Append("script>\r\n</head>\r\n<body>\r\n      	");
	string _start="",_end = "";

	if (Request.QueryString["txtStart"]!=null)
	{

	 _start = Request.QueryString["txtStart"];

	}	//end for if

	if (Request.QueryString["txtEnd"]!=null)
	{

	 _end = Request.QueryString["txtEnd"];

	}	//end for if

	templateBuilder.Append("\r\n    <div class=\"container\">\r\n      <div style=\"text-align:center;margin-bottom:15px;\">\r\n            <form method=\"get\" autocomplete=\"off\">\r\n                开始时间：<input id=\"txtStart\" type=\"text\" value=\"");
	templateBuilder.Append(_start.ToString());

	templateBuilder.Append("\" class=\"input Wdate\" onfocus=\"WdatePicker({maxDate:&#39;#F{ $dp.$D(\\&#39;txtEnd\\&#39;)}&#39;,dateFmt:&#39;yyyy-MM-dd&#39;})\" placeholder=\"开始时间\" style=\"width:120px;\" />\r\n                结束时间：<input id=\"txtEnd\" type=\"text\" value=\"");
	templateBuilder.Append(_end.ToString());

	templateBuilder.Append("\" class=\"input Wdate\" onfocus=\"WdatePicker({minDate:&#39;#F{ $dp.$D(\\&#39;txtStart\\&#39;)}&#39;,dateFmt:&#39;yyyy-MM-dd&#39;})\" placeholder=\"结束时间\" style=\"width:120px;\" />\r\n                <input id=\"btnSearch\" type=\"button\" value=\"查询\" class=\"btn\" />\r\n            </form>\r\n        </div>\r\n\r\n        <h2>各单位上传的新闻数统计</h2>\r\n        ");
	string sqlStr = @"select distinct case when isnull(real_name,'')='' then '(导数据前)' else real_name end real_name                              ,sum(cat673) over (partition by b.real_name) sum673                              ,sum(cat674) over (partition by b.real_name) sum674                              ,sum(cat854) over (partition by b.real_name) sum854                              ,sum(cat675) over (partition by b.real_name) sum675                              ,sum(cat673+cat674+cat854+cat675) over (partition by b.real_name) sumAll                               from (                              select user_id,                              case when category_id=673 then 1 else 0  end cat673,                              case when category_id=674 then 1 else 0 end cat674,                              case when category_id=854 then 1 else 0 end cat854,                              case when category_id=675 then 1 else 0 end cat675                              from xy_article                               where site_id=25   and  category_id in(673,674,854,675) ";

	if (!string.IsNullOrWhiteSpace(_start))
	{

	 sqlStr = sqlStr+" and add_time>='"+_start+"'";

	}	//end for if

	if (!string.IsNullOrWhiteSpace(_end))
	{

	 sqlStr = sqlStr+" and add_time<='"+_end+"'";

	}	//end for if

	 sqlStr = sqlStr+@" ) t left join xy_manager b on t.[user_id]=b.id                               order by sumAll desc ";

	DataTable list = new XYcms.Web.Plugin.Analyse.analyse().query_sql(sqlStr,null);

	templateBuilder.Append("\r\n        <table class=\"tb\">\r\n            <tr class=\"header\">\r\n                <th>单位</th>\r\n                <th>一句话</th>\r\n                <th>图片</th>\r\n                <th>重要</th>\r\n                <th>视频</th>\r\n                <th>合计</th>\r\n            </tr>\r\n            ");
	foreach(DataRow dr in list.Rows)
	{

	templateBuilder.Append("\r\n            <tr class=\"row\">\r\n                <td>" + Utils.ObjectToStr(dr["real_name"]) + "</td>\r\n                <td style=\"text-align:center;\">" + Utils.ObjectToStr(dr["sum673"]) + "</td>\r\n                <td style=\"text-align:center;\">" + Utils.ObjectToStr(dr["sum674"]) + "</td>\r\n                <td style=\"text-align:center;\">" + Utils.ObjectToStr(dr["sum854"]) + "</td>\r\n                <td style=\"text-align:center;\">" + Utils.ObjectToStr(dr["sum675"]) + "</td>\r\n                <td style=\"text-align:center;\">" + Utils.ObjectToStr(dr["sumAll"]) + "</td>\r\n            </tr>\r\n            ");
	}	//end for foreach

	templateBuilder.Append("\r\n        </table>\r\n    </div>\r\n</body>\r\n</html>");
	Response.Write(templateBuilder.ToString());
}
</script>
