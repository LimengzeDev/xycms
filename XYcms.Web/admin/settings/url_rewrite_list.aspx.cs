using System;
using System.Text;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using XYcms.Common;
using System.IO;

namespace XYcms.Web.admin.settings
{
    public partial class url_rewrite_list : Web.UI.ManagePage
    {
        protected string page_type = string.Empty;
        protected int channel_id;
        protected int site_id;

        protected void Page_Load(object sender, EventArgs e)
        {
            this.page_type = XYRequest.GetQueryString("page_type");
            this.channel_id = Utils.StrToInt(ddlChannel.SelectedValue, 0); 
            this.site_id = Utils.StrToInt(ddlSites.SelectedValue, 0);

            if (XYRequest.GetQueryString("action") == "UpLoadFile" && XYRequest.GetQueryString("type") == "Import")
            {
                this.site_id = XYRequest.GetQueryInt("site_id", 0);
                this.channel_id = XYRequest.GetQueryInt("channel_id",0);
                Import();
            }
            else
            {
                if (!Page.IsPostBack)
                {
                    ChkAdminLevel("sys_url_rewrite", XYEnums.ActionEnum.View.ToString()); //检查权限
                    SitesBind();
                    ChannelBind();
                    RptBind();
                }
            }
        }

        #region 绑定站点=================================
        private void SitesBind()
        {
            BLL.sites bll = new BLL.sites();
            DataTable dt = bll.GetList(0, _strIdInListWhere, "sort_id asc,id desc").Tables[0];

            this.ddlSites.Items.Clear();
            this.ddlCopySites.Items.Clear();
            this.ddlCopySites.Items.Add(new ListItem("复制到站点…(若存在则跳过)", "0"));

            //只有超管才显示公共URL配置
            if (GetAdminInfo().role_type == 1)
                this.ddlSites.Items.Add(new ListItem("公共URL(插件应用)", "0"));

            foreach (DataRow dr in dt.Rows)
            {
                string Id = dr["id"].ToString();
                int site_layer = int.Parse(dr["site_layer"].ToString());
                string Title = dr["title"].ToString().Trim();

                if (site_layer == 1)
                {
                    this.ddlSites.Items.Add(new ListItem(Title, Id));
                    this.ddlCopySites.Items.Add(new ListItem(Title, Id));
                }
                else
                {
                    Title = "├ " + Title;
                    Title = Utils.StringOfChar(site_layer - 1, "　") + Title;
                    this.ddlSites.Items.Add(new ListItem(Title, Id));
                    this.ddlCopySites.Items.Add(new ListItem(Title, Id));
                }
            }

            this.ddlSites.SelectedValue = site_id.ToString();

        }
        #endregion

        #region 绑定频道=================================
        private void ChannelBind()
        {
            BLL.channel bll = new BLL.channel();
            DataTable dt = bll.GetList(0, string.Format(" site_id={0} ", this.ddlSites.SelectedValue), " sort_id asc,id desc").Tables[0];

            this.ddlChannel.Items.Clear();
            this.ddlChannel.Items.Add(new ListItem("所有频道", "0"));
            foreach (DataRow dr in dt.Rows)
            {
                this.ddlChannel.Items.Add(new ListItem(dr["title"].ToString(), dr["id"].ToString()));
            }
        }
        #endregion

        #region 绑定数据=================================
        private void RptBind()
        {
            StringBuilder strWhere = new StringBuilder("1=1");

            strWhere.AppendFormat(" and a.site_id={0}", this.site_id);

            if (this.channel_id >0)
                strWhere.AppendFormat(" and channel_id={0}", this.channel_id);

            this.page_type = ddlPageType.SelectedValue;
            if (this.page_type != "")
                strWhere.AppendFormat(" and type='{0}'", this.page_type);

            rptList.DataSource = new BLL.url_config().GetList(strWhere.ToString());
            rptList.DataBind();
        }
        #endregion

        //筛选站点
        protected void ddlSites_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Response.Redirect(Utils.CombUrlTxt("url_rewrite_list.aspx", "site_id={0}&channel_id={1}&page_type={2}", this.ddlSites.SelectedValue, this.channel_id, this.page_type));

            ChannelBind();
            RptBind();
        }

        //筛选频道
        protected void ddlChannel_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Response.Redirect(Utils.CombUrlTxt("url_rewrite_list.aspx", "site_id={0}&channel_id={1}&page_type={2}", this.site_id, ddlChannel.SelectedValue, this.page_type));
            RptBind();
        }

        //筛选页面类型
        protected void ddlPageType_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Response.Redirect(Utils.CombUrlTxt("url_rewrite_list.aspx", "site_id={0}&channel_id={1}&page_type={2}", this.site_id, this.channel_id, ddlPageType.SelectedValue));
            RptBind();
        }

        #region 删除操作
        //删除操作
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            ChkAdminLevel("sys_url_rewrite", XYEnums.ActionEnum.Delete.ToString()); //检查权限
            BLL.url_config bll = new BLL.url_config();
            for (int i = 0; i < rptList.Items.Count; i++)
            {
                int _site_id = Convert.ToInt32(((HiddenField)rptList.Items[i].FindControl("hidId")).Value);
                int _id = int.Parse(((HiddenField)rptList.Items[i].FindControl("hidId")).Value);
                CheckBox cb = (CheckBox)rptList.Items[i].FindControl("chkId");
                if (cb.Checked)
                {
                    if (bll.Delete(_id))
                    {
                        //清除缓存
                        CacheHelper.Remove(XYKeys.CACHE_SITE_HTTP_MODULE_F(_site_id));
                        CacheHelper.Remove(XYKeys.CACHE_SITE_URLS_F(_site_id));
                        CacheHelper.Remove(XYKeys.CACHE_SITE_URLS_LIST_F(_site_id));
                    }
                }
            }
            AddAdminLog(XYEnums.ActionEnum.Delete.ToString(), "删除URL配置信息"); //记录日志
            JscriptMsg("URL配置删除成功！", "");
            RptBind();
        }
        #endregion

        #region 复制到站点
        //复制到站点
        protected void ddlCopySites_SelectedIndexChanged(object sender, EventArgs e)
        {
            ChkAdminLevel("sys_url_rewrite", XYEnums.ActionEnum.Copy.ToString()); //检查权限
            int _site_id = int.Parse(this.ddlCopySites.SelectedValue);
            if (_site_id > 0)
            {
                int _count = 0;
                BLL.url_config bll = new BLL.url_config();
                for (int i = 0; i < rptList.Items.Count; i++)
                {
                    int _id = int.Parse(((HiddenField)rptList.Items[i].FindControl("hidId")).Value);
                    CheckBox cb = (CheckBox)rptList.Items[i].FindControl("chkId");
                    if (cb.Checked)
                    {
                        //复制
                        bll.CopyUrlToSite(_site_id, _id);
                        _count++;
                        //清除缓存
                        CacheHelper.Remove(XYKeys.CACHE_SITE_HTTP_MODULE_F(_site_id));
                        CacheHelper.Remove(XYKeys.CACHE_SITE_URLS_F(_site_id));
                        CacheHelper.Remove(XYKeys.CACHE_SITE_URLS_LIST_F(_site_id));
                    }
                }

                AddAdminLog(XYEnums.ActionEnum.Copy.ToString(), "复制URL配置信息"); //记录日志
                JscriptMsg("URL配置复制成功" + _count + "条！", "");

            }
        }
        #endregion


        #region 导出
        //导出
        protected void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                BLL.url_config bll_config = new BLL.url_config();
                BLL.url_param bll_param = new BLL.url_param();

                DataSet ds_config = bll_config.GetList(0, $" site_id={this.site_id}", " id ");
                DataTable dt_config = ds_config.Tables[0];

                DataSet ds_param = bll_param.GetList(0, $" site_id={this.site_id}", " id ");
                DataTable dt_param = ds_param.Tables[0];

                StringBuilder _strs = new StringBuilder();
                if (dt_config.Rows.Count > 0)
                {
                    _strs.Append(JsonHelper.DataTableToJSON(dt_config));
                    //主表与子表的数据使用##分隔
                    _strs.Append("#xycms#");
                    _strs.Append(JsonHelper.DataTableToJSON(dt_param));

                    //保存文档，并下载
                    string _folderName = "/temp/";
                    string _serverFolderName = Server.MapPath(_folderName);//临时文件夹名
                    Random r = new Random();
                    string _fileName = string.Format("网站URL数据-导出-{0}-{1}-{2}.txt", this.site_id.ToString(), DateTime.Now.ToString("yyyyMMdd"), r.Next(1000, 9999));//文件名
                    string _tempFilePath = _serverFolderName + _fileName;//完整的文件路径

                    if (!Directory.Exists(_serverFolderName))
                    {
                        //创建临时目录
                        Directory.CreateDirectory(_serverFolderName);
                    }
                    //保存生成的文档
                    FileStream fs1 = new FileStream(_tempFilePath, FileMode.Create, FileAccess.Write);//创建写入文件 
                    StreamWriter sw = new StreamWriter(fs1);
                    sw.WriteLine(DESEncrypt.Encrypt(_strs.ToString()));//开始写入值
                    sw.Close();
                    fs1.Close();

                    Response.Clear();
                    Response.ContentType = "application/x-zip-compressed";
                    Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode(_fileName, System.Text.Encoding.UTF8));
                    Response.TransmitFile(_tempFilePath);
                    Response.End();

                    AddAdminLog(XYEnums.ActionEnum.Edit.ToString(), "导出网站URL，网站ID：" + this.site_id); //记录日志

                }
                else
                {
                    //没有栏目 
                    JscriptMsg("没有URL数据！", "");

                }
            }
            catch (Exception ex)
            {
                JscriptMsg("导出URL发生错误！", "");
            }
        }
        #endregion

        #region 导入
        //导入
        private void Import()
        {
            //读取文件的内容
            string _contents = "";
            //临时上传的文件完整路径
            string _tempFilePath = "";
            try
            {
                #region 上传文件到临时目录
                /***************上传文件到临时目录******************/
                HttpPostedFile _upfile = Request.Files["Filedata"];
                if (_upfile == null)
                {
                    JscriptMsg("请选择要上传文件！", "");
                    return;
                }

                string _folderName = "/temp/";
                string _serverFolderName = Server.MapPath(_folderName);//临时文件夹名
                Random r = new Random();
                string _fileName = string.Format("网站URL数据-导入-{0}-{1}-{2}.txt", this.site_id.ToString(), DateTime.Now.ToString("yyyyMMdd"), r.Next(1000, 9999));//文件名
                _tempFilePath = _serverFolderName + _fileName;//完整的文件路径
                _upfile.SaveAs(_tempFilePath);
                #endregion

                #region 读取文件内容
                /****************读取文件内容***************/
                //using (StreamReader objReader = new StreamReader(_tempFilePath, Encoding.UTF8))
                //{
                //    _cates = DESEncrypt.Decrypt(objReader.ReadToEnd());
                //    objReader.Close();
                //}

                FileStream fs = new FileStream(_tempFilePath, FileMode.Open, FileAccess.Read);
                StreamReader sr = new StreamReader(fs);
                _contents = sr.ReadLine(); //开始读取文件内容
                sr.Close();
                fs.Close();

                if (string.IsNullOrEmpty(_contents))
                    throw new Exception("文件内容不能为空！");
                else
                    _contents = DESEncrypt.Decrypt(_contents);
                #endregion

            }
            catch (Exception ex)
            {
                JscriptMsg("解析文件数据错误！", "");
                Utils.DeleteFile(_tempFilePath);
            }

            #region 处理文件内容
            BLL.url_config bll_config = new BLL.url_config();
            Model.url_config model_config = new Model.url_config();

            string[] _arrContent = _contents.Split(new string[] { "#xycms#" }, StringSplitOptions.None);
            DataTable dt_config = Json.Json.JsonToDataTable(_arrContent[0]);
            DataTable dt_param = Json.Json.JsonToDataTable(_arrContent[1]);

            if (dt_config.Rows.Count > 0)
            {

                //清除缓存
                CacheHelper.Remove(XYKeys.CACHE_SITE_HTTP_MODULE_F(site_id));
                CacheHelper.Remove(XYKeys.CACHE_SITE_URLS_F(site_id));
                CacheHelper.Remove(XYKeys.CACHE_SITE_URLS_LIST_F(site_id));

                foreach (DataRow dr_config in dt_config.Rows)
                {
                    try
                    {
                        //url调用名不存在才会导入
                        if (!bll_config.Exists(this.site_id, dr_config["name"].ToString()))
                        {
                            model_config.site_id = this.site_id;
                            model_config.name = dr_config["name"].ToString();
                            model_config.type = dr_config["type"].ToString();
                            model_config.channel_id = this.channel_id;
                            model_config.page = dr_config["page"].ToString();
                            model_config.inherit = dr_config["inherit"].ToString();
                            model_config.templet = dr_config["templet"].ToString();
                            if (!string.IsNullOrEmpty(dr_config["pagesize"].ToString()))
                            {
                                model_config.pagesize = int.Parse(dr_config["pagesize"].ToString());
                            }

                            //添加URL重写节点
                            List<Model.url_param> itemLs = new List<Model.url_param>();
                            DataRow[] drs = dt_param.Select("config_id=" + dr_config["id"].ToString());
                            foreach (DataRow dr_param in drs)
                            {
                                itemLs.Add(new Model.url_param { path = dr_param["path"].ToString(), pattern = dr_param["pattern"].ToString(), querystring = dr_param["querystring"].ToString() });
                            }
                            model_config.url_param = itemLs;

                            int _config_id = bll_config.Add(model_config);
                        }

                    }
                    catch (Exception ex)
                    {
                        continue;
                    }
                }
            }
            #endregion


            /***************结束*****************/
            AddAdminLog(XYEnums.ActionEnum.Edit.ToString(), "导入URL到网站，网站ID：" + this.site_id); //记录日志
            Response.End();
        }
        #endregion

    }
}