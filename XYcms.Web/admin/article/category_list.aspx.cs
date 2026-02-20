using System;
using System.Text;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using XYcms.Common;
using System.IO;
using XYcms.Web.UI;

namespace XYcms.Web.admin.article
{
    public partial class category_list : Web.UI.ManagePage
    {
        protected int site_id;
        protected int channel_id;
        protected string channel_name = string.Empty; //频道名称
        protected string nav_channel_name = string.Empty;//导航名称

        BLL.article_category bll = new BLL.article_category();

        protected void Page_Load(object sender, EventArgs e)
        {
            this.channel_id = XYRequest.GetQueryInt("channel_id");
            this.site_id = XYRequest.GetQueryInt("site_id");
            this.channel_name = new BLL.channel().GetChannelName(this.channel_id); //取得频道名称
            this.nav_channel_name = string.Format("channel_{0}_{1}_category", this.site_id, this.channel_name); //取得导航名称

            if (this.site_id == 0)
            {
                JscriptMsg("站点参数不正确！", "back");
                return;
            }
            if (this.channel_id == 0)
            {
                JscriptMsg("频道参数不正确！", "back");
                return;
            }

            //超管才显示：导入导出测试
            if(GetAdminInfo().role_type==1)
            {
                this.plAdmin.Visible = true;
            }

            //检查功能权限
            ChkAdminLevel(this.nav_channel_name, XYEnums.ActionEnum.View.ToString());
            //检查栏目数据权限
            ChkUserColumnAuth();

            //导入栏目
            if (XYRequest.GetQueryString("action") == "UpLoadFile" && XYRequest.GetQueryString("type") == "ImportCate")
            {
                ImportCate();
            }
            else
            {
                if (!Page.IsPostBack)
                {
                    //数据绑定
                    RptBind();
                }
            }
        }

        //数据绑定
        private void RptBind()
        {
            string strWhere = " 1=1 ";
            string _isNav = this.ddlIsNav.SelectedValue;
            if (!string.IsNullOrWhiteSpace(_isNav))
                strWhere += string.Format(" and is_nav={0} ", _isNav);

            if (user_enabled_column_auth)
                strWhere += string.Format(" and id in ({0}) ", user_column_auth);

            DataTable dt = bll.GetList(strWhere, 0, this.channel_id);
            this.rptList.DataSource = dt;
            this.rptList.DataBind();
        }

        //美化列表
        protected void rptList_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
            {
                Literal LitFirst = (Literal)e.Item.FindControl("LitFirst");
                HiddenField hidLayer = (HiddenField)e.Item.FindControl("hidLayer");
                string LitStyle = "<span style=\"display:inline-block;width:{0}px;\"></span>{1}{2}";
                string LitImg1 = "<span class=\"folder-open\"></span>";
                string LitImg2 = "<span class=\"folder-line\"></span>";

                int classLayer = Convert.ToInt32(hidLayer.Value);
                if (classLayer == 1)
                {
                    LitFirst.Text = LitImg1;
                }
                else
                {
                    LitFirst.Text = string.Format(LitStyle, (classLayer - 2) * 24, LitImg2, LitImg1);
                }
            }
        }

        //保存排序
        protected void btnSave_Click(object sender, EventArgs e)
        {
            ChkAdminLevel(this.nav_channel_name, XYEnums.ActionEnum.Edit.ToString()); //检查权限

            for (int i = 0; i < rptList.Items.Count; i++)
            {
                int id = Convert.ToInt32(((HiddenField)rptList.Items[i].FindControl("hidId")).Value);
                int sortId;
                if (!int.TryParse(((TextBox)rptList.Items[i].FindControl("txtSortId")).Text.Trim(), out sortId))
                {
                    sortId = 99;
                }
                bll.UpdateField(id, "sort_id=" + sortId.ToString());
            }
            AddAdminLog(XYEnums.ActionEnum.Edit.ToString(), "保存" + this.channel_name + "频道栏目分类排序"); //记录日志
            JscriptMsg("保存排序成功！", Utils.CombUrlTxt("category_list.aspx", "site_id={0}&channel_id={1}", this.site_id.ToString(), this.channel_id.ToString()));
        }

        //删除类别
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            ChkAdminLevel(this.nav_channel_name, XYEnums.ActionEnum.Delete.ToString()); //检查权限
            int sucCount = 0;
            int errorCount = 0;
            for (int i = 0; i < rptList.Items.Count; i++)
            {
                int id = Convert.ToInt32(((HiddenField)rptList.Items[i].FindControl("hidId")).Value);
                int num = Convert.ToInt32(((HiddenField)rptList.Items[i].FindControl("hidnum")).Value);
                CheckBox cb = (CheckBox)rptList.Items[i].FindControl("chkId");
                if (cb.Checked)
                {
                    if (num == 0)
                    {
                        if (!bll.IsHasNode(id))
                        {
                            bll.Delete(id);
                            sucCount++;
                        }
                        else
                        {
                            errorCount++;
                        }
                    }
                    else
                    {
                        errorCount++;
                    }
                }
            }
            AddAdminLog(XYEnums.ActionEnum.Delete.ToString(), "删除" + this.channel_name + "频道栏目分类数据"); //记录日志
            JscriptMsg("删除成功" + sucCount + "个栏目，失败" + errorCount + "个栏目！", Utils.CombUrlTxt("category_list.aspx", "site_id={0}&channel_id={1}", this.site_id.ToString(), this.channel_id.ToString()));
        }
        //导航开关
        protected void rptList_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            ChkAdminLevel(this.nav_channel_name, XYEnums.ActionEnum.Edit.ToString()); //检查权限
            int _id = int.Parse(e.CommandArgument.ToString());
            if (e.CommandName == "nav")
            {
                if (bll.SetNav(_id))
                    JscriptMsg("操作成功！", Utils.CombUrlTxt("category_list.aspx", "site_id={0}&channel_id={1}", this.site_id.ToString(), this.channel_id.ToString()));
                else
                    JscriptMsg("操作失败！", Utils.CombUrlTxt("category_list.aspx", "site_id={0}&channel_id={1}", this.site_id.ToString(), this.channel_id.ToString()));
            }
            else if (e.CommandName == "audit")
            {
                if (bll.SetAudit(_id))
                    JscriptMsg("操作成功！", Utils.CombUrlTxt("category_list.aspx", "site_id={0}&channel_id={1}", this.site_id.ToString(), this.channel_id.ToString()));
                else
                    JscriptMsg("操作失败！", Utils.CombUrlTxt("category_list.aspx", "site_id={0}&channel_id={1}", this.site_id.ToString(), this.channel_id.ToString()));
            }
            else if (e.CommandName == "limit")
            {
                if (bll.SetLimit(_id))
                    JscriptMsg("操作成功！", Utils.CombUrlTxt("category_list.aspx", "site_id={0}&channel_id={1}", this.site_id.ToString(), this.channel_id.ToString()));
                else
                    JscriptMsg("操作失败！", Utils.CombUrlTxt("category_list.aspx", "site_id={0}&channel_id={1}", this.site_id.ToString(), this.channel_id.ToString()));
            }
            else if (e.CommandName == "spc")
            {
                if (bll.SetSPC(_id))
                    JscriptMsg("操作成功！", Utils.CombUrlTxt("category_list.aspx", "site_id={0}&channel_id={1}", this.site_id.ToString(), this.channel_id.ToString()));
                else
                    JscriptMsg("操作失败！", Utils.CombUrlTxt("category_list.aspx", "site_id={0}&channel_id={1}", this.site_id.ToString(), this.channel_id.ToString()));
            }
        }

        //是否导航下拉查询框
        protected void ddlIsNav_SelectedIndexChanged(object sender, EventArgs e)
        {
            RptBind();
        }



        #region 扩展字段赋值=============================
        private Dictionary<string, string> SetFieldValues(int _channel_id)
        {
            DataTable dt = new BLL.attribute_field().GetList(_channel_id, "").Tables[0];
            Dictionary<string, string> dic = new Dictionary<string, string>();
            foreach (DataRow dr in dt.Rows)
            {
                //查找相应的控件
                switch (dr["control_type"].ToString())
                {
                    case "single-text": //单行文本
                        dic.Add(dr["name"].ToString(), "");
                        break;
                    case "multi-text": //多行文本
                        goto case "single-text";
                    case "editor": //编辑器
                        dic.Add(dr["name"].ToString(), "");
                        break;
                    case "images": //图片上传
                        goto case "single-text";
                    case "video": //视频上传
                        goto case "single-text";
                    case "number": //数字
                        goto case "single-text";
                    case "checkbox": //复选框
                        dic.Add(dr["name"].ToString(), "0");
                        break;
                    case "multi-radio": //多项单选
                        dic.Add(dr["name"].ToString(), "");
                        break;
                    case "multi-checkbox": //多项多选
                        dic.Add(dr["name"].ToString(), "");
                        break;
                }
            }
            return dic;
        }
        #endregion


        //导入测试数据
        protected void btnImportData_Click(object sender, EventArgs e)
        {
            //ChkAdminLevel(this.nav_channel_name, XYEnums.ActionEnum.Delete.ToString()); //检查权限
            int sucCount = 0;
            int errorCount = 0;
            BLL.channel_attr bll_channel_attr = new BLL.channel_attr();

            for (int i = 0; i < rptList.Items.Count; i++)
            {
                int cate_id = Convert.ToInt32(((HiddenField)rptList.Items[i].FindControl("hidId")).Value);
                int is_spc = Convert.ToInt32(((HiddenField)rptList.Items[i].FindControl("hidis_spc")).Value);
                CheckBox cb = (CheckBox)rptList.Items[i].FindControl("chkId");
                if (cb.Checked && is_spc==0)
                {
                    Dictionary<string, string> fields = SetFieldValues(this.channel_id); //扩展字段赋值
                    if (bll.ImportTestData(this.site_id, this.channel_id, cate_id, fields))
                    {
                        sucCount++;
                    }
                    else
                    {
                        errorCount++;
                    }
                }
            }
            AddAdminLog(XYEnums.ActionEnum.Edit.ToString(), "导入测试数据：" + this.channel_name + "频道栏目分类数据"); //记录日志
            JscriptMsg("导入成功" + sucCount + "个栏目，失败" + errorCount + "个栏目！", Utils.CombUrlTxt("category_list.aspx", "site_id={0}&channel_id={1}", this.site_id.ToString(), this.channel_id.ToString()));

        }

        //导出栏目
        protected void btnExportCate_Click(object sender, EventArgs e)
        {
            try
            {
                DataSet ds = bll.GetList(this.site_id, 0, " channel_id="+this.channel_id, "class_list,sort_id");
                DataTable dt = ds.Tables[0];
                StringBuilder _strs = new StringBuilder();
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        //栏目层级$栏目名$调用名$排序$是否导航$是否审核$是否限制
                        _strs.AppendLine(string.Format("{0}${1}${2}${3}${4}${5}${6}${7}${8}", dr["class_layer"], dr["title"], dr["call_index"], dr["sort_id"], dr["is_nav"], dr["is_audit"], dr["is_limit_user"], dr["is_spc"], dr["img_url"]));
                    }


                    //保存文档，并下载
                    string _folderName = "/temp/";
                    string _serverFolderName = Server.MapPath(_folderName);//临时文件夹名
                    Random r = new Random();
                    string _fileName = string.Format("网站栏目数据-导出-{0}-{1}-{2}.txt", this.site_id.ToString(), DateTime.Now.ToString("yyyyMMdd"), r.Next(1000, 9999));//文件名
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

                    AddAdminLog(XYEnums.ActionEnum.Edit.ToString(), "导出网站栏目，网站ID：" + this.site_id); //记录日志

                }
                else
                {
                    //没有栏目 
                    JscriptMsg("没有栏目数据！", "");

                }
            }
            catch (Exception ex)
            {
                JscriptMsg("导出栏目发生错误！", "");
            }
        }

        //导入栏目
        private void ImportCate()
        {
            //读取文件的内容
            string _cates = "";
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
                string _fileName = string.Format("网站栏目数据-导入-{0}-{1}-{2}.txt", this.site_id.ToString(), DateTime.Now.ToString("yyyyMMdd"), r.Next(1000, 9999));//文件名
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
                _cates = sr.ReadLine(); //开始读取文件内容
                sr.Close();
                fs.Close();

                if (string.IsNullOrEmpty(_cates))
                    throw new Exception("文件内容不能为空！");
                else
                    _cates = DESEncrypt.Decrypt(_cates);
                #endregion

            }
            catch (Exception ex)
            {
                JscriptMsg("解析文件数据错误！", "");
                Utils.DeleteFile(_tempFilePath);
            }

            #region 处理文件内容
            /*******************处理文件内容***********************/
            int _parent_id = 0, _parent_id1 = 0, _parent_id2 = 0, _parent_id3 = 0, _parent_id4 = 0;

            BLL.article_category bll_cate = new BLL.article_category();
            Model.article_category model_cate;

            string[] strCates = _cates.Split("\n".ToCharArray());
            foreach (string cate in strCates)
            {
                try
                {
                    if (!string.IsNullOrWhiteSpace(cate.Trim()))
                    {
                        string[] _arr_cate = cate.Trim().Split('$');

                        model_cate = new Model.article_category();

                        if (_arr_cate[0] == "1") //一级菜单
                        {
                            model_cate.site_id = this.site_id;
                            model_cate.channel_id = this.channel_id;
                            model_cate.title = _arr_cate[1];
                            model_cate.call_index = _arr_cate[2];
                            model_cate.content = "";
                            model_cate.parent_id = _parent_id;
                            model_cate.class_layer = 1;
                            model_cate.sort_id = _arr_cate[3] == "" ? 99 : int.Parse(_arr_cate[3]);
                            model_cate.is_nav = int.Parse(_arr_cate[4]);
                            model_cate.is_audit = int.Parse(_arr_cate[5]);
                            model_cate.is_limit_user = int.Parse(_arr_cate[6]);
                            model_cate.is_spc = int.Parse(_arr_cate[7]);
                            model_cate.img_url = _arr_cate[8];
                            _parent_id1 = bll_cate.Add(model_cate);
                        }
                        else if (_arr_cate[0] == "2") //二级菜单
                        {
                            model_cate.site_id = this.site_id;
                            model_cate.channel_id = this.channel_id;
                            model_cate.title = _arr_cate[1];
                            model_cate.call_index = _arr_cate[2];
                            model_cate.content = "";
                            model_cate.parent_id = _parent_id1;
                            model_cate.class_layer = 2;
                            model_cate.sort_id = _arr_cate[3] == "" ? 99 : int.Parse(_arr_cate[3]);
                            model_cate.is_nav = int.Parse(_arr_cate[4]);
                            model_cate.is_audit = int.Parse(_arr_cate[5]);
                            model_cate.is_limit_user = int.Parse(_arr_cate[6]);
                            model_cate.is_spc = int.Parse(_arr_cate[7]);
                            model_cate.img_url = _arr_cate[8];
                            _parent_id2 = bll_cate.Add(model_cate);
                        }
                        else if (_arr_cate[0] == "3") //三级菜单
                        {
                            model_cate.site_id = this.site_id;
                            model_cate.channel_id = this.channel_id;
                            model_cate.title = _arr_cate[1];
                            model_cate.call_index = _arr_cate[2];
                            model_cate.content = "";
                            model_cate.parent_id = _parent_id2;
                            model_cate.class_layer = 3;
                            model_cate.sort_id = _arr_cate[3] == "" ? 99 : int.Parse(_arr_cate[3]);
                            model_cate.is_nav = int.Parse(_arr_cate[4]);
                            model_cate.is_audit = int.Parse(_arr_cate[5]);
                            model_cate.is_limit_user = int.Parse(_arr_cate[6]);
                            model_cate.is_spc = int.Parse(_arr_cate[7]);
                            model_cate.img_url = _arr_cate[8];
                            _parent_id3 = bll_cate.Add(model_cate);
                        }
                        else if (_arr_cate[0] == "4") //四级菜单
                        {
                            model_cate.site_id = this.site_id;
                            model_cate.channel_id = this.channel_id;
                            model_cate.title = _arr_cate[1];
                            model_cate.call_index = _arr_cate[2];
                            model_cate.content = "";
                            model_cate.parent_id = _parent_id3;
                            model_cate.class_layer = 4;
                            model_cate.sort_id = _arr_cate[3] == "" ? 99 : int.Parse(_arr_cate[3]);
                            model_cate.is_nav = int.Parse(_arr_cate[4]);
                            model_cate.is_audit = int.Parse(_arr_cate[5]);
                            model_cate.is_limit_user = int.Parse(_arr_cate[6]);
                            model_cate.is_spc = int.Parse(_arr_cate[7]);
                            model_cate.img_url = _arr_cate[8];
                            _parent_id4 = bll_cate.Add(model_cate);
                        }
                        else if (_arr_cate[0] == "5")  //五级菜单
                        {
                            model_cate.site_id = this.site_id;
                            model_cate.channel_id = this.channel_id;
                            model_cate.title = _arr_cate[1];
                            model_cate.call_index = _arr_cate[2];
                            model_cate.content = "";
                            model_cate.parent_id = _parent_id4;
                            model_cate.class_layer = 5;
                            model_cate.sort_id = _arr_cate[3] == "" ? 99 : int.Parse(_arr_cate[3]);
                            model_cate.is_nav = int.Parse(_arr_cate[4]);
                            model_cate.is_audit = int.Parse(_arr_cate[5]);
                            model_cate.is_limit_user = int.Parse(_arr_cate[6]);
                            model_cate.is_spc = int.Parse(_arr_cate[7]);
                            model_cate.img_url = _arr_cate[8];
                            bll_cate.Add(model_cate);
                        }
                    }
                }
                catch (Exception ex)
                {
                    continue;
                }
            }
            #endregion


            /***************结束*****************/
            AddAdminLog(XYEnums.ActionEnum.Edit.ToString(), "导入栏目到网站，网站ID：" + this.site_id); //记录日志
            Response.End();
        }


    }
}