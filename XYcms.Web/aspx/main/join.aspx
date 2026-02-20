<%@ Page Language="C#" AutoEventWireup="true" Inherits="XYcms.Web.UI.Page.category" ValidateRequest="false" %>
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
	const string channel = "content";

	templateBuilder.Append("<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\">\r\n<html xmlns=\"http://www.w3.org/1999/xhtml\">\r\n<head>\r\n<meta http-equiv=\"Content-Type\" content=\"text/html; charset=utf-8\" />\r\n");
	XYcms.Model.article_category cmodel = get_category_model(call_index);

	templateBuilder.Append("\r\n<title>加入我们</title>\r\n<link rel=\"stylesheet\" href=\"");
	templateBuilder.Append("/templates/main");
	templateBuilder.Append("/css/iconfont/iconfont.css\" />\r\n<link rel=\"stylesheet\" href=\"");
	templateBuilder.Append("/templates/main");
	templateBuilder.Append("/css/common.css\" />\r\n<link rel=\"stylesheet\" href=\"");
	templateBuilder.Append("/templates/main");
	templateBuilder.Append("/css/join.css\" />\r\n<script src=\"");
	templateBuilder.Append("/templates/main");
	templateBuilder.Append("/js/jquery-2.1.1.min.js\"></");
	templateBuilder.Append("script>\r\n<script src=\"");
	templateBuilder.Append("/templates/main");
	templateBuilder.Append("/js/default.js\"></");
	templateBuilder.Append("script>\r\n</head>\r\n<body>\r\n\r\n<!--Header-->\r\n");



	templateBuilder.Append("\r\n<!--/Header-->\r\n<div class=\"bd\">\r\n     <img src=\"");
	templateBuilder.Append("/templates/main");
	templateBuilder.Append("/image/image2/学云官网-加入我们1024版_02.jpg\">	\r\n  </div>\r\n<div class=\"zpzw\" >\r\n<div class=\"news_nav\">\r\n<h2>招聘职位</h2>\r\n<ul class=\"dj\">\r\n   ");
	DataTable dt_zpzwt = get_category_child_list("content", "ceshi",0,"");

	if (cmodel!=null)
	{

	foreach(DataRow dr in dt_zpzwt.Rows)
	{

	if (Utils.ObjectToStr(dr["id"])==cmodel.id.ToString())
	{

	templateBuilder.Append("\r\n          <li class=\"dj1\"><a href=\"");
	templateBuilder.Append(linkurl("join",Utils.ObjectToStr(dr["call_index"])));

	templateBuilder.Append("\">" + Utils.ObjectToStr(dr["title"]) + "</a></li>\r\n        ");
	}
	else
	{

	templateBuilder.Append("\r\n          <li class=\"\"><a href=\"");
	templateBuilder.Append(linkurl("join",Utils.ObjectToStr(dr["call_index"])));

	templateBuilder.Append("\">" + Utils.ObjectToStr(dr["title"]) + "</a></li>\r\n        ");
	}	//end for if

	}	//end for foreach

	}
	else
	{

	int lp__loop__id=0;
	foreach(DataRow lp in dt_zpzwt.Rows)
	{
		lp__loop__id++;


	if (lp__loop__id==1)
	{

	templateBuilder.Append("\r\n          <li class=\"dj1\"><a href=\"");
	templateBuilder.Append(linkurl("join",Utils.ObjectToStr(lp["call_index"])));

	templateBuilder.Append("\">" + Utils.ObjectToStr(lp["title"]) + "</a></li>\r\n       ");
	}
	else
	{

	templateBuilder.Append("\r\n          <li class=\"\"><a href=\"");
	templateBuilder.Append(linkurl("join",Utils.ObjectToStr(lp["call_index"])));

	templateBuilder.Append("\">" + Utils.ObjectToStr(lp["title"]) + "</a></li>\r\n        ");
	}	//end for if

	}	//end for loop

	}	//end for if

	templateBuilder.Append("\r\n</ul>\r\n</div>\r\n \r\n<div class=\"zwms\">\r\n     ");
	if (call_index=="")
	{

	if (dt_zpzwt!=null&&dt_zpzwt.Rows.Count>0)
	{

	string content = dt_zpzwt.Rows[0]["content"].ToString();

	templateBuilder.Append("\r\n      ");
	templateBuilder.Append(Utils.ObjectToStr(content));
	templateBuilder.Append("\r\n    ");
	}	//end for if 

	}
	else
	{

	templateBuilder.Append("\r\n    ");
	templateBuilder.Append(Utils.ObjectToStr(cmodel.content));
	templateBuilder.Append("\r\n  ");
	}	//end for if

	templateBuilder.Append("	\r\n  </div>\r\n     <div class=\"clr\"></div>\r\n</div>\r\n</div>  \r\n          <div>\r\n              <p>***************************</p>\r\n              <p>category_id:");
	templateBuilder.Append(Utils.ObjectToStr(category_id));
	templateBuilder.Append("</p>\r\n              <p>category_index:");
	templateBuilder.Append(Utils.ObjectToStr(category_index));
	templateBuilder.Append("</p>\r\n              <p>call_index:");
	templateBuilder.Append(Utils.ObjectToStr(call_index));
	templateBuilder.Append("</p>\r\n          </div>\r\n<!--Footer-->\r\n");



	templateBuilder.Append("\r\n<!--/Footer-->\r\n</body>\r\n</html>");
	Response.Write(templateBuilder.ToString());
}
</script>
