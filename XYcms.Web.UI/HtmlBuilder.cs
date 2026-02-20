using System;
using System.IO;
using System.Diagnostics;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Web;
using XYcms.Common;
using System.Text.RegularExpressions;

namespace XYcms.Web.UI
{
    public class HtmlBuilder
    {

        BLL.article_category objarticle_category = new BLL.article_category();//文章分类
        BLL.channel objchannel = new BLL.channel();//频道
        BLL.sites objsites = new BLL.sites();//系统站点
        BLL.article objarticle = new BLL.article();//文章
        //Model.siteconfig config = new BLL.siteconfig().loadConfig();//站点配置
        Model.sites config = new BLL.sites().GetModelCache(); //系统配置信息
        Model.channel modelchanel = new Model.channel();//频道实体类
        private const string urlstr = "\"{0}tools/admin_ajax.ashx?action=get_builder_html&site_id={4}&lang={1}&html_filename=&indexy=&aspx_filename={2}&catalogue={3}\"";

        //protected internal Model.siteconfig siteConfig = new BLL.siteconfig().loadConfig();
        protected internal Model.sites siteConfig = new BLL.sites().GetModelCache(); //系统配置信息
        public HtmlBuilder()
        {
            //构造函数
        }


        #region 获取生成静态地址
        /// <summary>
        /// 获取生成静态地址
        /// </summary>
        /// <param name="context"></param>
        public void getpublishsite(HttpContext context)
        {
            string lang = XYRequest.GetQueryString("lang");
            string name = XYRequest.GetQueryString("name");
            string type = XYRequest.GetQueryString("type");
            //参数site_id
            int site_id = XYRequest.GetQueryInt("site_id");

            StringBuilder sbjson = new StringBuilder();


            //获得URL配置列表
            BLL.url_config bll = new BLL.url_config();
            List<Model.url_config> ls = (!string.IsNullOrEmpty(type)) ? bll.GetModelList(site_id, name, type) : bll.GetModelList(site_id, name);
            string linkurl = string.Empty;
            sbjson.Append("[");
            if (type == "indexlist")
            {
                #region 针对特殊需求
                List<Model.url_config> ls2 = (!string.IsNullOrEmpty("list")) ? bll.GetModelList(site_id, name, "list") : bll.GetModelList(site_id, name, "list");
                foreach (Model.url_config modeltrewrite2 in ls2)
                {
                    if (modeltrewrite2.url_param.Count > 0)
                    {
                        if (modeltrewrite2.channel == string.Empty || modeltrewrite2.channel == name)
                        {
                            //遍历URL字典的子节点
                            foreach (Model.url_param item2 in modeltrewrite2.url_param)
                            {
                                if (sbjson.ToString().Length > 1)
                                    sbjson.Append(",");
                                switch (modeltrewrite2.type.ToLower())
                                {
                                    case "list":
                                        sbjson.Append(GetArticleIndexUrlList(site_id, lang, name, modeltrewrite2.page, item2.pattern, item2.path, item2.querystring, Utils.StrToInt(modeltrewrite2.pagesize.ToString(), 0)));
                                        break;
                                }
                            }
                        }
                    }
                }
                #endregion
            }
            else
            {

                foreach (Model.url_config modeltrewrite in ls)
                {
                    if (modeltrewrite.url_param.Count > 0)
                    {
                        if (modeltrewrite.channel == string.Empty || modeltrewrite.channel == name)
                        {
                            //遍历URL字典的子节点
                            foreach (Model.url_param item in modeltrewrite.url_param)
                            {
                                if (item.querystring == string.Empty)
                                {
                                    linkurl = string.Format("{0}/{1}/{2}", XYKeys.DIRECTORY_REWRITE_ASPX, lang, modeltrewrite.page);
                                    string HTMLPattern = string.Format("{0}/{1}/{2}", XYKeys.DIRECTORY_REWRITE_HTML, lang, Utils.GetUrlExtension(item.pattern, config.staticextension)); //替换扩展名
                                    if (sbjson.ToString().Length > 1)
                                        sbjson.Append(",");
                                    sbjson.AppendFormat(urlstr, config.webpath, lang, linkurl, HTMLPattern, site_id);



                                }
                                else
                                {
                                    if (sbjson.ToString().Length > 1)
                                        sbjson.Append(",");
                                    switch (modeltrewrite.type.ToLower())
                                    {
                                        case "list":
                                            sbjson.Append(GetArticleUrlList(site_id, lang, name, modeltrewrite.page, item.pattern, item.path, item.querystring, Utils.StrToInt(modeltrewrite.pagesize.ToString(), 0)));
                                            break;

                                        case "detail":
                                            sbjson.Append(GetDetailUrlList(site_id, lang, name, modeltrewrite.page, item.pattern, item.path, item.querystring));
                                            break;
                                        case "category":
                                            sbjson.Append(GetCategoryUrlList(site_id, lang, name, modeltrewrite.page, item.pattern, item.path, item.querystring, Utils.StrToInt(modeltrewrite.pagesize.ToString(), 0)));
                                            break;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            sbjson.Append("]");
            context.Response.Write(sbjson.ToString());
        }
        #region 针对特殊需求
        /// <summary>
        /// 返回频道下首页所有的文章列表URL地址
        /// </summary>
        ///  <param name="lang">频道分类</param>
        /// <param name="channelname">频道Name</param>
        /// <returns>返回频道下所有的文章列表URL地址</returns>
        private string GetArticleIndexUrlList(int site_id, string lang, string channelname, string page, string pattern, string path, string querystring, int pagesize)
        {
            StringBuilder sburl = new StringBuilder();
            int strLength = 0;
            if (!string.IsNullOrEmpty(querystring))
                strLength = querystring.Split('&').Length;

            int totalCount = objarticle.GetCount(site_id, channelname, 0, "");
            int pageindex = GetPageSize(totalCount, pagesize);
            if (strLength == 1)
                pageindex = 1;
            for (int q = 1; q <= pageindex; q++)
            {
                string querystr = Regex.Replace(string.Format(path, "0", q), pattern, querystring, RegexOptions.None | RegexOptions.IgnoreCase);
                string linkurl = string.Format("{0}/{1}/{2}?{3}", XYKeys.DIRECTORY_REWRITE_ASPX, lang, page, querystr);
                string HTMLPattern = string.Format("{0}/{1}/{2}", XYKeys.DIRECTORY_REWRITE_HTML, lang, Utils.GetUrlExtension(string.Format(path, "0", q), config.staticextension)); //替换扩展名
                if (!string.IsNullOrEmpty(sburl.ToString()))
                    sburl.Append(",");
                sburl.AppendFormat(urlstr, config.webpath, lang, linkurl.Replace("&", "^"), HTMLPattern, site_id);
            }

            return sburl.ToString();

        }
        #endregion
        /// <summary>
        /// 返回频道下所有的文章列表URL地址
        /// </summary>
        ///  <param name="lang">频道分类</param>
        /// <param name="channelname">频道Name</param>
        /// <returns>返回频道下所有的文章列表URL地址</returns>
        private string GetArticleUrlList(int site_id, string lang, string channelname, string page, string pattern, string path, string querystring, int pagesize)
        {
            StringBuilder sburl = new StringBuilder();
            DataTable dt = objarticle_category.GetList(site_id, 0, channelname);
            if (dt != null && dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    int strLength = 0;
                    if (!string.IsNullOrEmpty(querystring))
                        strLength = querystring.Split('&').Length;

                    int totalCount = objarticle.GetCount(site_id, channelname, Convert.ToInt32(dt.Rows[i]["id"].ToString()), "");
                    int pageindex = GetPageSize(totalCount, pagesize);
                    if (strLength == 1)
                        pageindex = 1;
                    for (int q = 1; q <= pageindex; q++)
                    {
                        string querystr = Regex.Replace(string.Format(path, dt.Rows[i]["id"].ToString(), q), pattern, querystring, RegexOptions.None | RegexOptions.IgnoreCase);
                        string linkurl = string.Format("{0}/{1}/{2}?{3}", XYKeys.DIRECTORY_REWRITE_ASPX, lang, page, querystr);
                        string HTMLPattern = string.Format("{0}/{1}/{2}", XYKeys.DIRECTORY_REWRITE_HTML, lang, Utils.GetUrlExtension(string.Format(path, dt.Rows[i]["id"].ToString(), q), config.staticextension)); //替换扩展名
                        if (!string.IsNullOrEmpty(sburl.ToString()))
                            sburl.Append(",");
                        sburl.AppendFormat(urlstr, config.webpath, lang, linkurl.Replace("&", "^"), HTMLPattern, site_id);
                    }
                }
            }

            return sburl.ToString();

        }

        /// <summary>
        /// 返回频道下所有分类列表URL地址
        /// </summary>
        ///  <param name="lang">频道分类</param>
        /// <param name="channelname">频道Name</param>
        /// <returns>返回频道下所有分类列表URL地址</returns>
        private string GetCategoryUrlList(int site_id, string lang, string channelname, string page, string pattern, string path, string querystring, int pagesize)
        {
            StringBuilder sburl = new StringBuilder();
            DataTable dt = objarticle_category.GetList(site_id, 0, channelname);
            if (dt != null && dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {

                    string querystr = Regex.Replace(string.Format(path, dt.Rows[i]["id"].ToString()), pattern, querystring, RegexOptions.None | RegexOptions.IgnoreCase);
                    string linkurl = string.Format("{0}/{1}/{2}?{3}", XYKeys.DIRECTORY_REWRITE_ASPX, lang, page, querystr);
                    string HTMLPattern = string.Format("{0}/{1}/{2}", XYKeys.DIRECTORY_REWRITE_HTML, lang, Utils.GetUrlExtension(string.Format(path, dt.Rows[i]["id"].ToString()), config.staticextension)); //替换扩展名
                    if (!string.IsNullOrEmpty(sburl.ToString()))
                        sburl.Append(",");
                    sburl.AppendFormat(urlstr, config.webpath, lang, linkurl, HTMLPattern, site_id);

                }
            }

            return sburl.ToString();

        }
        /// <summary>
        /// 返回频道下所有的文章URL地址
        /// </summary>
        ///  <param name="lang">频道分类</param>
        /// <param name="channelname">频道Name</param>
        /// <returns>返回频道下所有的文章URL地址</returns>
        private string GetDetailUrlList(int site_id, string lang, string channelname, string page, string pattern, string path, string querystring)
        {

            StringBuilder sburl = new StringBuilder();
            string strWhere = "  isnull(call_index,'')='' ";
            //有调用名时，只取call_index<>''的数据
             if (querystring.Contains("call_index"))
             {
                 strWhere = " isnull(call_index,'')<>'' ";
             }

             DataTable dt = objarticle.GetList(site_id, channelname, 0, strWhere, " id desc").Tables[0];
            if (dt != null && dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    string strvalue = string.IsNullOrEmpty(dt.Rows[i]["call_index"].ToString()) ? dt.Rows[i]["id"].ToString() : dt.Rows[i]["call_index"].ToString();
                    string querystr = Regex.Replace(string.Format(path, strvalue), pattern, querystring, RegexOptions.None | RegexOptions.IgnoreCase);
                    string linkurl = string.Format("{0}/{1}/{2}?{3}", XYKeys.DIRECTORY_REWRITE_ASPX, lang, page, querystr);
                    string HTMLPattern = string.Format("{0}/{1}/{2}", XYKeys.DIRECTORY_REWRITE_HTML, lang, Utils.GetUrlExtension(string.Format(path, strvalue), config.staticextension)); //替换扩展名
                    if (!string.IsNullOrEmpty(sburl.ToString()))
                        sburl.Append(",");
                    sburl.AppendFormat(urlstr, config.webpath, lang, linkurl, HTMLPattern, site_id);
                }
            }

            return sburl.ToString();

        }

        /// <summary>
        /// 计算分页数量
        /// </summary>
        /// <param name="totalCount"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        private int GetPageSize(int totalCount, int pageSize)
        {
            //计算页数
            if (totalCount < 1 || pageSize < 1)
            {
                return 1;
            }
            int pageCount = totalCount / pageSize;
            if (pageCount < 1)
            {
                return 1;
            }
            if (totalCount % pageSize > 0)
            {
                return (pageCount += 1);
            }
            else
            {
                if (totalCount % pageSize == 0)
                    return pageCount;
            }
            if (pageCount <= 1)
            {
                return 1;
            }
            return 1;
        }
        #endregion

        #region 生成静态方法
        /// <summary>
        /// 生成静态文件方法
        /// </summary>
        /// <param name="context"></param>
        public void handleHtml(HttpContext context)
        {
            string lang = XYRequest.GetQueryString("lang");
            string aspx_filename = XYRequest.GetQueryString("aspx_filename");
            string catalogue = XYRequest.GetQueryString("catalogue");

            CreateIndexHtml(lang, aspx_filename, catalogue);
        }
        private void CreateIndexHtml(string lang, string aspx_filename, string catalogue)
        {
            if (File.Exists(Utils.GetMapPath(config.webpath + aspx_filename.Substring(0, aspx_filename.IndexOf(".aspx") + 5))))
            {

                string urlPath = config.webpath + aspx_filename.Replace("^", "&"); //文件相对路径
                string htmlPath = config.webpath + catalogue; //保存相对路径
                if (htmlPath.IndexOf(".") < 0)
                    htmlPath = htmlPath + "index." + config.staticextension;
                //检查目录是否存在
                string directorystr = HttpContext.Current.Server.MapPath(htmlPath.Substring(0, htmlPath.LastIndexOf("/")));
                if (!Directory.Exists(directorystr))
                {
                    Directory.CreateDirectory(directorystr);
                }
                string linkwebsite = HttpContext.Current.Request.Url.Authority;

                Model.sites modelchannelsite = objsites.GetModel(lang);
                if (modelchannelsite != null && !string.IsNullOrEmpty(modelchannelsite.domain))
                    linkwebsite = modelchannelsite.domain;
                System.Net.WebRequest request = System.Net.WebRequest.Create("http://" + linkwebsite + urlPath);
                System.Net.WebResponse response = request.GetResponse();
                System.IO.Stream stream = response.GetResponseStream();
                System.IO.StreamReader streamreader = new System.IO.StreamReader(stream, System.Text.Encoding.GetEncoding("utf-8"));
                string content = streamreader.ReadToEnd();
                using (StreamWriter sw = new StreamWriter(Utils.GetMapPath(htmlPath), false, Encoding.UTF8))
                {

                    sw.WriteLine(content);
                    sw.Flush();
                    sw.Close();
                }
            }
            else
            {
                HttpContext.Current.Response.Write("1");//找不到生成的模版！
            }
        }
        #endregion


    }
}
