using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Data.SqlClient;
using XYcms.DBUtility;
using XYcms.Common;
using System.Text.RegularExpressions;

namespace XYcms.DAL
{
    /// <summary>
    /// 数据访问类:频道站点
    /// </summary>
    public partial class sites
    {
        private string databaseprefix; //数据库表名前缀
        public sites(string _databaseprefix)
        {
            databaseprefix = _databaseprefix;
        }

        #region 基本方法================================
        /// <summary>
        /// 是否存在该记录
        /// </summary>
        public bool Exists(int id)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select count(1) from " + databaseprefix + "sites");
            strSql.Append(" where id=@id");
            SqlParameter[] parameters = {
					new SqlParameter("@id", SqlDbType.Int,4)};
            parameters[0].Value = id;

            return DbHelperSQL.Exists(strSql.ToString(), parameters);
        }

        /// <summary>
        /// 是否存在该记录
        /// </summary>
        public bool ExistsDomain(string domain)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select count(1) from " + databaseprefix + "sites");
            strSql.Append(" where domain=@domain");
            SqlParameter[] parameters = {
					new SqlParameter("@domain", SqlDbType.NVarChar,255)};
            parameters[0].Value = domain;

            return DbHelperSQL.Exists(strSql.ToString(), parameters);
        }
        /// <summary>
        /// 查询生成目录名是否存在
        /// </summary>
        public bool Exists(string build_path)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select count(1) from " + databaseprefix + "sites");
            strSql.Append(" where build_path=@build_path ");
            SqlParameter[] parameters = {
					new SqlParameter("@build_path", SqlDbType.NVarChar,100)};
            parameters[0].Value = build_path;

            return DbHelperSQL.Exists(strSql.ToString(), parameters);
        }

        /// <summary>
        /// 增加一条数据
        /// </summary>
        public int Add(Model.sites model)
        {
            using (SqlConnection conn = new SqlConnection(DbHelperSQL.connectionString))
            {
                conn.Open();
                using (SqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        ////添加主表信息
                        //StringBuilder strSql = new StringBuilder();
                        //strSql.AppendLine("declare @id int ,@site_path nvarchar(100),@site_layer int,@p_site_path nvarchar(100),@p_site_layer int");
                        //strSql.AppendFormat("select @id=max(isnull(id,0))+1 from {0}sites ", databaseprefix);
                        //strSql.AppendLine("select @p_site_path=site_path,@p_site_layer=site_layer from xy_sites where id=@parent_id ");
                        //strSql.AppendLine("if @parent_id=0 ");
                        //strSql.AppendLine("begin");
                        //strSql.AppendLine("set @site_path=@id ");
                        //strSql.AppendLine("set @site_layer=1 ");
                        //strSql.AppendLine("end");
                        //strSql.AppendLine("else ");
                        //strSql.AppendLine("begin");
                        //strSql.AppendLine("set @site_path=@p_site_path+'|'+convert(nvarchar(100),@id) ");
                        //strSql.AppendLine("set @site_layer=@p_site_layer+1 ");
                        //strSql.AppendLine("end");


                        //strSql.AppendFormat("insert into {0}sites(", databaseprefix);
                        //strSql.AppendLine("id,title,build_path,templet_path,domain,name,logo,company,address,tel,fax,email,crod,copyright,seo_title,seo_keyword,seo_description,is_default,sort_id,parent_id,site_path,site_layer,webpath,webmanagepath,staticstatus,staticextension,memberstatus,commentstatus,logstatus,webstatus,webclosereason,webcountcode,smsapiurl,smsusername,smspassword,emailsmtp,emailssl,emailport,emailfrom,emailusername,emailpassword,emailnickname,filepath,filesave,fileextension,videoextension,attachsize,videosize,imgsize,imgmaxheight,imgmaxwidth,thumbnailheight,thumbnailwidth,watermarktype,watermarkposition,watermarkimgquality,watermarkpic,watermarktransparency,watermarktext,watermarkfont,watermarkfontsize)");
                        //strSql.AppendLine(" values (");
                        //strSql.AppendLine("@id,@title,@build_path,@templet_path,@domain,@name,@logo,@company,@address,@tel,@fax,@email,@crod,@copyright,@seo_title,@seo_keyword,@seo_description,@is_default,@sort_id,@parent_id,@site_path,@site_layer,@webpath,@webmanagepath,@staticstatus,@staticextension,@memberstatus,@commentstatus,@logstatus,@webstatus,@webclosereason,@webcountcode,@smsapiurl,@smsusername,@smspassword,@emailsmtp,@emailssl,@emailport,@emailfrom,@emailusername,@emailpassword,@emailnickname,@filepath,@filesave,@fileextension,@videoextension,@attachsize,@videosize,@imgsize,@imgmaxheight,@imgmaxwidth,@thumbnailheight,@thumbnailwidth,@watermarktype,@watermarkposition,@watermarkimgquality,@watermarkpic,@watermarktransparency,@watermarktext,@watermarkfont,@watermarkfontsize)");
                        //strSql.AppendLine("select @id ");


                        SqlParameter[] parameters = {
					new SqlParameter("@title", SqlDbType.NVarChar,100),
					new SqlParameter("@build_path", SqlDbType.NVarChar,100),
					new SqlParameter("@templet_path", SqlDbType.NVarChar,100),
					new SqlParameter("@domain", SqlDbType.NVarChar,255),
					new SqlParameter("@name", SqlDbType.NVarChar,255),
					new SqlParameter("@logo", SqlDbType.NVarChar,255),
					new SqlParameter("@company", SqlDbType.NVarChar,255),
					new SqlParameter("@address", SqlDbType.NVarChar,255),
					new SqlParameter("@tel", SqlDbType.NVarChar,30),
					new SqlParameter("@fax", SqlDbType.NVarChar,30),
					new SqlParameter("@email", SqlDbType.NVarChar,50),
					new SqlParameter("@crod", SqlDbType.NVarChar,100),
					new SqlParameter("@copyright", SqlDbType.Text),
					new SqlParameter("@seo_title", SqlDbType.NVarChar,255),
					new SqlParameter("@seo_keyword", SqlDbType.NVarChar,255),
					new SqlParameter("@seo_description", SqlDbType.NVarChar,500),
					new SqlParameter("@is_default", SqlDbType.TinyInt,1),
					new SqlParameter("@sort_id", SqlDbType.Int,4),
					new SqlParameter("@parent_id", SqlDbType.Int,4),
					new SqlParameter("@webpath", SqlDbType.NVarChar,100),
					new SqlParameter("@webmanagepath", SqlDbType.NVarChar,100),
					new SqlParameter("@staticstatus", SqlDbType.Int,4),
					new SqlParameter("@staticextension", SqlDbType.NVarChar,50),
					new SqlParameter("@memberstatus", SqlDbType.Int,4),
					new SqlParameter("@commentstatus", SqlDbType.Int,4),
					new SqlParameter("@logstatus", SqlDbType.Int,4),
					new SqlParameter("@webstatus", SqlDbType.Int,4),
					new SqlParameter("@webclosereason", SqlDbType.NVarChar,-1),
					new SqlParameter("@webcountcode", SqlDbType.NVarChar,-1),
					new SqlParameter("@smsapiurl", SqlDbType.NVarChar,100),
					new SqlParameter("@smsusername", SqlDbType.NVarChar,50),
					new SqlParameter("@smspassword", SqlDbType.NVarChar,256),
					new SqlParameter("@emailsmtp", SqlDbType.NVarChar,100),
					new SqlParameter("@emailssl", SqlDbType.Int,4),
					new SqlParameter("@emailport", SqlDbType.Int,4),
					new SqlParameter("@emailfrom", SqlDbType.NVarChar,100),
					new SqlParameter("@emailusername", SqlDbType.NVarChar,100),
					new SqlParameter("@emailpassword", SqlDbType.NVarChar,256),
					new SqlParameter("@emailnickname", SqlDbType.NVarChar,100),
					new SqlParameter("@filepath", SqlDbType.NVarChar,256),
					new SqlParameter("@filesave", SqlDbType.Int,4),
					new SqlParameter("@fileextension", SqlDbType.NVarChar,256),
					new SqlParameter("@videoextension", SqlDbType.NVarChar,256),
					new SqlParameter("@attachsize", SqlDbType.Int,4),
					new SqlParameter("@videosize", SqlDbType.Int,4),
					new SqlParameter("@imgsize", SqlDbType.Int,4),
					new SqlParameter("@imgmaxheight", SqlDbType.Int,4),
					new SqlParameter("@imgmaxwidth", SqlDbType.Int,4),
					new SqlParameter("@thumbnailheight", SqlDbType.Int,4),
					new SqlParameter("@thumbnailwidth", SqlDbType.Int,4),
					new SqlParameter("@watermarktype", SqlDbType.Int,4),
					new SqlParameter("@watermarkposition", SqlDbType.Int,4),
					new SqlParameter("@watermarkimgquality", SqlDbType.Int,4),
					new SqlParameter("@watermarkpic", SqlDbType.NVarChar,256),
					new SqlParameter("@watermarktransparency", SqlDbType.Int,4),
					new SqlParameter("@watermarktext", SqlDbType.NVarChar,100),
					new SqlParameter("@watermarkfont", SqlDbType.NVarChar,100),
					new SqlParameter("@watermarkfontsize", SqlDbType.Int,4),
					new SqlParameter("@is_parent_data", SqlDbType.TinyInt,1),
					new SqlParameter("@MaskWords", SqlDbType.NVarChar,-1),
					new SqlParameter("@MaskRang", SqlDbType.NVarChar,50),
					new SqlParameter("@UseSystemMask", SqlDbType.NVarChar,50),
					new SqlParameter("@is_Mask", SqlDbType.Int,4),
					new SqlParameter("@RegisterCode", SqlDbType.NVarChar,500),
					new SqlParameter("@AuthResult", SqlDbType.NVarChar,-1),

					new SqlParameter("@CreateTime", SqlDbType.DateTime),
					new SqlParameter("@CreateUserId", SqlDbType.Int,4),
					new SqlParameter("@LastUpdateTime", SqlDbType.DateTime),
					new SqlParameter("@LastUpdateUserId", SqlDbType.Int,4),
					new SqlParameter("@is_delete_articewithimg", SqlDbType.Int,4),
					new SqlParameter("@is_soft_delete", SqlDbType.Int,4)
                                                    };
                        parameters[0].Value = model.title;
                        parameters[1].Value = model.build_path;
                        parameters[2].Value = model.templet_path;
                        parameters[3].Value = model.domain;
                        parameters[4].Value = model.name;
                        parameters[5].Value = model.logo;
                        parameters[6].Value = model.company;
                        parameters[7].Value = model.address;
                        parameters[8].Value = model.tel;
                        parameters[9].Value = model.fax;
                        parameters[10].Value = model.email;
                        parameters[11].Value = model.crod;
                        parameters[12].Value = model.copyright;
                        parameters[13].Value = model.seo_title;
                        parameters[14].Value = model.seo_keyword;
                        parameters[15].Value = model.seo_description;
                        parameters[16].Value = model.is_default;
                        parameters[17].Value = model.sort_id;
                        parameters[18].Value = model.parent_id;
                        parameters[19].Value = model.webpath;
                        parameters[20].Value = model.webmanagepath;
                        parameters[21].Value = model.staticstatus;
                        parameters[22].Value = model.staticextension;
                        parameters[23].Value = model.memberstatus;
                        parameters[24].Value = model.commentstatus;
                        parameters[25].Value = model.logstatus;
                        parameters[26].Value = model.webstatus;
                        parameters[27].Value = model.webclosereason;
                        parameters[28].Value = model.webcountcode;
                        parameters[29].Value = model.smsapiurl;
                        parameters[30].Value = model.smsusername;
                        parameters[31].Value = model.smspassword;
                        parameters[32].Value = model.emailsmtp;
                        parameters[33].Value = model.emailssl;
                        parameters[34].Value = model.emailport;
                        parameters[35].Value = model.emailfrom;
                        parameters[36].Value = model.emailusername;
                        parameters[37].Value = model.emailpassword;
                        parameters[38].Value = model.emailnickname;
                        parameters[39].Value = model.filepath;
                        parameters[40].Value = model.filesave;
                        parameters[41].Value = model.fileextension;
                        parameters[42].Value = model.videoextension;
                        parameters[43].Value = model.attachsize;
                        parameters[44].Value = model.videosize;
                        parameters[45].Value = model.imgsize;
                        parameters[46].Value = model.imgmaxheight;
                        parameters[47].Value = model.imgmaxwidth;
                        parameters[48].Value = model.thumbnailheight;
                        parameters[49].Value = model.thumbnailwidth;
                        parameters[50].Value = model.watermarktype;
                        parameters[51].Value = model.watermarkposition;
                        parameters[52].Value = model.watermarkimgquality;
                        parameters[53].Value = model.watermarkpic;
                        parameters[54].Value = model.watermarktransparency;
                        parameters[55].Value = model.watermarktext;
                        parameters[56].Value = model.watermarkfont;
                        parameters[57].Value = model.watermarkfontsize;
                        parameters[58].Value = model.is_parent_data;


                        parameters[59].Value = model.MaskWords;
                        parameters[60].Value = model.MaskRang;
                        parameters[61].Value = model.UseSystemMask;
                        parameters[62].Value = model.is_Mask;
                        parameters[63].Value = model.RegisterCode;
                        parameters[64].Value = model.AuthResult;


                        parameters[65].Value = model.CreateTime;
                        parameters[66].Value = model.CreateUserId;
                        parameters[67].Value = model.LastUpdateTime;
                        parameters[68].Value = model.LastUpdateUserId;

                        parameters[69].Value = model.is_delete_articewithimg;
                        parameters[70].Value = model.is_soft_delete;

                        DataSet ds = DbHelperSQL.RunProcedure("up_xy_sites_add", parameters, "ds");

                        //int _id = 0;
                        if (ds != null && ds.Tables[0].Rows.Count > 0)
                        {
                            model = DataRowToModel(ds.Tables[0].Rows[0]);
                            //_id = (int)ds.Tables[0].Rows[0][0];
                        }
                        //object obj = DbHelperSQL.GetSingle(conn, trans, strSql.ToString(), parameters); //带事务
                        //model.id = _id;

                        //添加导航菜单
                        new DAL.navigation(databaseprefix).Add(conn, trans, "sys_contents", "channel_" + model.build_path, model.title, "", model.sort_id, 0, "Show", model.id);
                        trans.Commit();
                    }
                    catch
                    {
                        trans.Rollback();
                        return 0;
                    }
                }
            }
            return model.id;
        }

        /// <summary>
        /// 更新一条数据
        /// </summary>
        public bool Update(Model.sites model, string old_build_path)
        {
            using (SqlConnection conn = new SqlConnection(DbHelperSQL.connectionString))
            {
                conn.Open();
                using (SqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        //修改主表信息
                        StringBuilder strSql = new StringBuilder();
                        strSql.AppendLine("declare @site_path nvarchar(100),@site_layer int,@p_site_path nvarchar(100),@p_site_layer int");
                        strSql.AppendLine("select @p_site_path=site_path,@p_site_layer=site_layer from xy_sites where id=@parent_id ");
                        strSql.AppendLine("if @parent_id=0 ");
                        strSql.AppendLine("begin");
                        strSql.AppendLine("set @site_path=@id ");
                        strSql.AppendLine("set @site_layer=1 ");
                        strSql.AppendLine("end");
                        strSql.AppendLine("else ");
                        strSql.AppendLine("begin");
                        strSql.AppendLine("set @site_path=@p_site_path+'|'+convert(nvarchar(100),@id) ");
                        strSql.AppendLine("set @site_layer=@p_site_layer+1 ");
                        strSql.AppendLine("end");

                        strSql.AppendFormat("update {0}sites set ", databaseprefix);
                        strSql.AppendLine("title=@title,build_path=@build_path, templet_path=@templet_path, domain=@domain, name=@name,");
                        strSql.AppendLine("logo=@logo, company=@company, address=@address, tel=@tel, fax=@fax, email=@email, crod=@crod,");
                        strSql.AppendLine("copyright=@copyright, seo_title=@seo_title, seo_keyword=@seo_keyword, seo_description=@seo_description,");
                        strSql.AppendLine("is_default=@is_default, sort_id=@sort_id, parent_id=@parent_id, site_path=@site_path,site_layer=@site_layer, webpath=@webpath,");
                        strSql.AppendLine("webmanagepath=@webmanagepath, staticstatus=@staticstatus, staticextension=@staticextension,");
                        strSql.AppendLine("memberstatus=@memberstatus, commentstatus=@commentstatus, logstatus=@logstatus,webstatus=@webstatus,");
                        strSql.AppendLine("webclosereason=@webclosereason,webcountcode=@webcountcode,smsapiurl=@smsapiurl,");
                        strSql.AppendLine("smsusername=@smsusername,smspassword=@smspassword, emailsmtp=@emailsmtp, emailssl=@emailssl,");
                        strSql.AppendLine("emailport=@emailport,emailfrom=@emailfrom, emailusername=@emailusername, emailpassword=@emailpassword,");
                        strSql.AppendLine("emailnickname=@emailnickname, filepath=@filepath, filesave=@filesave, fileextension=@fileextension,");
                        strSql.AppendLine("videoextension=@videoextension, attachsize=@attachsize, videosize=@videosize, imgsize=@imgsize,");
                        strSql.AppendLine("imgmaxheight=@imgmaxheight, imgmaxwidth=@imgmaxwidth, thumbnailheight=@thumbnailheight,");
                        strSql.AppendLine("thumbnailwidth=@thumbnailwidth, watermarktype=@watermarktype, watermarkposition=@watermarkposition,");
                        strSql.AppendLine("watermarkimgquality=@watermarkimgquality, watermarkpic=@watermarkpic,watermarktransparency=@watermarktransparency,");
                        strSql.AppendLine("watermarktext=@watermarktext, watermarkfont=@watermarkfont, watermarkfontsize=@watermarkfontsize,is_parent_data=@is_parent_data,");
                        strSql.AppendLine("MaskWords=@MaskWords, MaskRang=@MaskRang, UseSystemMask=@UseSystemMask,is_Mask=@is_Mask,RegisterCode=@RegisterCode,AuthResult=@AuthResult, ");
                        strSql.AppendLine("CreateTime=@CreateTime, CreateUserId=@CreateUserId, LastUpdateTime=@LastUpdateTime,LastUpdateUserId=@LastUpdateUserId,is_delete_articewithimg=@is_delete_articewithimg,is_soft_delete=@is_soft_delete   ");
                        strSql.AppendLine(" where id=@id");
                        SqlParameter[] parameters = {
					new SqlParameter("@title", SqlDbType.NVarChar,100),
					new SqlParameter("@build_path", SqlDbType.NVarChar,100),
					new SqlParameter("@templet_path", SqlDbType.NVarChar,100),
					new SqlParameter("@domain", SqlDbType.NVarChar,255),
					new SqlParameter("@name", SqlDbType.NVarChar,255),
					new SqlParameter("@logo", SqlDbType.NVarChar,255),
					new SqlParameter("@company", SqlDbType.NVarChar,255),
					new SqlParameter("@address", SqlDbType.NVarChar,255),
					new SqlParameter("@tel", SqlDbType.NVarChar,30),
					new SqlParameter("@fax", SqlDbType.NVarChar,30),
					new SqlParameter("@email", SqlDbType.NVarChar,50),
					new SqlParameter("@crod", SqlDbType.NVarChar,100),
					new SqlParameter("@copyright", SqlDbType.Text),
					new SqlParameter("@seo_title", SqlDbType.NVarChar,255),
					new SqlParameter("@seo_keyword", SqlDbType.NVarChar,255),
					new SqlParameter("@seo_description", SqlDbType.NVarChar,500),
					new SqlParameter("@is_default", SqlDbType.TinyInt,1),
					new SqlParameter("@sort_id", SqlDbType.Int,4),
					new SqlParameter("@parent_id", SqlDbType.Int,4),
					new SqlParameter("@webpath", SqlDbType.NVarChar,100),
					new SqlParameter("@webmanagepath", SqlDbType.NVarChar,100),
					new SqlParameter("@staticstatus", SqlDbType.Int,4),
					new SqlParameter("@staticextension", SqlDbType.NVarChar,50),
					new SqlParameter("@memberstatus", SqlDbType.Int,4),
					new SqlParameter("@commentstatus", SqlDbType.Int,4),
					new SqlParameter("@logstatus", SqlDbType.Int,4),
					new SqlParameter("@webstatus", SqlDbType.Int,4),
					new SqlParameter("@webclosereason", SqlDbType.NVarChar,-1),
					new SqlParameter("@webcountcode", SqlDbType.NVarChar,-1),
					new SqlParameter("@smsapiurl", SqlDbType.NVarChar,100),
					new SqlParameter("@smsusername", SqlDbType.NVarChar,50),
					new SqlParameter("@smspassword", SqlDbType.NVarChar,256),
					new SqlParameter("@emailsmtp", SqlDbType.NVarChar,100),
					new SqlParameter("@emailssl", SqlDbType.Int,4),
					new SqlParameter("@emailport", SqlDbType.Int,4),
					new SqlParameter("@emailfrom", SqlDbType.NVarChar,100),
					new SqlParameter("@emailusername", SqlDbType.NVarChar,100),
					new SqlParameter("@emailpassword", SqlDbType.NVarChar,256),
					new SqlParameter("@emailnickname", SqlDbType.NVarChar,100),
					new SqlParameter("@filepath", SqlDbType.NVarChar,256),
					new SqlParameter("@filesave", SqlDbType.Int,4),
					new SqlParameter("@fileextension", SqlDbType.NVarChar,256),
					new SqlParameter("@videoextension", SqlDbType.NVarChar,256),
					new SqlParameter("@attachsize", SqlDbType.Int,4),
					new SqlParameter("@videosize", SqlDbType.Int,4),
					new SqlParameter("@imgsize", SqlDbType.Int,4),
					new SqlParameter("@imgmaxheight", SqlDbType.Int,4),
					new SqlParameter("@imgmaxwidth", SqlDbType.Int,4),
					new SqlParameter("@thumbnailheight", SqlDbType.Int,4),
					new SqlParameter("@thumbnailwidth", SqlDbType.Int,4),
					new SqlParameter("@watermarktype", SqlDbType.Int,4),
					new SqlParameter("@watermarkposition", SqlDbType.Int,4),
					new SqlParameter("@watermarkimgquality", SqlDbType.Int,4),
					new SqlParameter("@watermarkpic", SqlDbType.NVarChar,256),
					new SqlParameter("@watermarktransparency", SqlDbType.Int,4),
					new SqlParameter("@watermarktext", SqlDbType.NVarChar,100),
					new SqlParameter("@watermarkfont", SqlDbType.NVarChar,100),
					new SqlParameter("@watermarkfontsize", SqlDbType.Int,4),
					new SqlParameter("@is_parent_data", SqlDbType.TinyInt,1),
					new SqlParameter("@id", SqlDbType.Int,4),

					new SqlParameter("@MaskWords", SqlDbType.NVarChar,-1),
					new SqlParameter("@MaskRang", SqlDbType.NVarChar,50),
					new SqlParameter("@UseSystemMask", SqlDbType.NVarChar,50),
					new SqlParameter("@is_Mask", SqlDbType.Int,4),
					new SqlParameter("@RegisterCode", SqlDbType.NVarChar,500),
					new SqlParameter("@AuthResult", SqlDbType.NVarChar,-1),                    

					new SqlParameter("@CreateTime", SqlDbType.DateTime),
					new SqlParameter("@CreateUserId", SqlDbType.Int,4),
					new SqlParameter("@LastUpdateTime", SqlDbType.DateTime),
					new SqlParameter("@LastUpdateUserId", SqlDbType.Int,4),
					new SqlParameter("@is_delete_articewithimg", SqlDbType.Int,4),
					new SqlParameter("@is_soft_delete", SqlDbType.Int,4)
                                                    };
                        parameters[0].Value = model.title;
                        parameters[1].Value = model.build_path;
                        parameters[2].Value = model.templet_path;
                        parameters[3].Value = model.domain;
                        parameters[4].Value = model.name;
                        parameters[5].Value = model.logo;
                        parameters[6].Value = model.company;
                        parameters[7].Value = model.address;
                        parameters[8].Value = model.tel;
                        parameters[9].Value = model.fax;
                        parameters[10].Value = model.email;
                        parameters[11].Value = model.crod;
                        parameters[12].Value = model.copyright;
                        parameters[13].Value = model.seo_title;
                        parameters[14].Value = model.seo_keyword;
                        parameters[15].Value = model.seo_description;
                        parameters[16].Value = model.is_default;
                        parameters[17].Value = model.sort_id;
                        parameters[18].Value = model.parent_id;
                        parameters[19].Value = model.webpath;
                        parameters[20].Value = model.webmanagepath;
                        parameters[21].Value = model.staticstatus;
                        parameters[22].Value = model.staticextension;
                        parameters[23].Value = model.memberstatus;
                        parameters[24].Value = model.commentstatus;
                        parameters[25].Value = model.logstatus;
                        parameters[26].Value = model.webstatus;
                        parameters[27].Value = model.webclosereason;
                        parameters[28].Value = model.webcountcode;
                        parameters[29].Value = model.smsapiurl;
                        parameters[30].Value = model.smsusername;
                        parameters[31].Value = model.smspassword;
                        parameters[32].Value = model.emailsmtp;
                        parameters[33].Value = model.emailssl;
                        parameters[34].Value = model.emailport;
                        parameters[35].Value = model.emailfrom;
                        parameters[36].Value = model.emailusername;
                        parameters[37].Value = model.emailpassword;
                        parameters[38].Value = model.emailnickname;
                        parameters[39].Value = model.filepath;
                        parameters[40].Value = model.filesave;
                        parameters[41].Value = model.fileextension;
                        parameters[42].Value = model.videoextension;
                        parameters[43].Value = model.attachsize;
                        parameters[44].Value = model.videosize;
                        parameters[45].Value = model.imgsize;
                        parameters[46].Value = model.imgmaxheight;
                        parameters[47].Value = model.imgmaxwidth;
                        parameters[48].Value = model.thumbnailheight;
                        parameters[49].Value = model.thumbnailwidth;
                        parameters[50].Value = model.watermarktype;
                        parameters[51].Value = model.watermarkposition;
                        parameters[52].Value = model.watermarkimgquality;
                        parameters[53].Value = model.watermarkpic;
                        parameters[54].Value = model.watermarktransparency;
                        parameters[55].Value = model.watermarktext;
                        parameters[56].Value = model.watermarkfont;
                        parameters[57].Value = model.watermarkfontsize;
                        parameters[58].Value = model.is_parent_data;
                        parameters[59].Value = model.id;

                        parameters[60].Value = model.MaskWords;
                        parameters[61].Value = model.MaskRang;
                        parameters[62].Value = model.UseSystemMask;
                        parameters[63].Value = model.is_Mask;
                        parameters[64].Value = model.RegisterCode;
                        parameters[65].Value = model.AuthResult;

                        parameters[66].Value = model.CreateTime;
                        parameters[67].Value = model.CreateUserId;
                        parameters[68].Value = model.LastUpdateTime;
                        parameters[69].Value = model.LastUpdateUserId;
                        parameters[70].Value = model.is_delete_articewithimg;
                        parameters[71].Value = model.is_soft_delete;

                        DbHelperSQL.ExecuteSql(conn, trans, strSql.ToString(), parameters);

                        //检查旧导航是否存在
                        if (new DAL.navigation(databaseprefix).GetModel(conn, trans, "channel_" + old_build_path) != null)
                        {
                            //修改导航菜单
                            new DAL.navigation(databaseprefix).Update(conn, trans, "channel_" + old_build_path, "channel_" + model.build_path, model.title, model.sort_id, model.id);
                        }
                        else //需要添加新导航菜单
                        {
                            new DAL.navigation(databaseprefix).Add(conn, trans, "sys_contents", "channel_" + model.build_path, model.title, "", model.sort_id, 0, "Show", model.id);
                        }

                        trans.Commit();
                    }
                    catch
                    {
                        trans.Rollback();
                        return false;
                    }
                }
            }
            return true;
        }

        /// <summary>
        /// 删除一条数据
        /// </summary>
        public bool Delete(int id)
        {
            string build_path = GetBuildPath(id);
            if (string.IsNullOrEmpty(build_path))
            {
                return false;
            }
            //取得要删除的所有导航ID
            string navIds = new navigation(databaseprefix).GetIds("channel_" + build_path);

            using (SqlConnection conn = new SqlConnection(DbHelperSQL.connectionString))
            {
                conn.Open();
                using (SqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        //删除导航
                        if (!string.IsNullOrEmpty(navIds))
                        {
                            DbHelperSQL.ExecuteSql(conn, trans, "delete from " + databaseprefix + "navigation where id in(" + navIds + ")");
                        }

                        //更新站点排序
                        StringBuilder strSql2 = new StringBuilder();
                        strSql2.Append(@"declare @sort_id int
                                        select @sort_id=sort_id from xy_sites where id=@id
                                        update xy_sites set sort_id = sort_id-1 where sort_id>@sort_id ");

                        SqlParameter[] parameters2 = {
					            new SqlParameter("@id", SqlDbType.Int,4)};
                        parameters2[0].Value = id;
                        DbHelperSQL.ExecuteSql(conn, trans, strSql2.ToString(), parameters2);

                        //删除站点
                        StringBuilder strSql = new StringBuilder();
                        strSql.Append("delete from " + databaseprefix + "sites ");
                        strSql.Append(" where id=@id");
                        SqlParameter[] parameters = {
					            new SqlParameter("@id", SqlDbType.Int,4)};
                        parameters[0].Value = id;
                        DbHelperSQL.ExecuteSql(conn, trans, strSql.ToString(), parameters);

                        //删除URL配置
                        StringBuilder strSql4 = new StringBuilder();
                        strSql4.Append("delete from " + databaseprefix + "url_config ");
                        strSql4.Append(" where site_id=@id ");
                        SqlParameter[] parameters4 = {
                                new SqlParameter("@id", SqlDbType.Int,4)};
                        parameters4[0].Value = id;
                        DbHelperSQL.ExecuteSql(conn, trans, strSql4.ToString(), parameters4);

                        //删除URL配置参数
                        StringBuilder strSql5 = new StringBuilder();
                        strSql5.Append("delete from " + databaseprefix + "url_param ");
                        strSql5.Append(" where site_id=@id ");
                        SqlParameter[] parameters5 = {
                                new SqlParameter("@id", SqlDbType.Int,4)};
                        parameters5[0].Value = id;
                        DbHelperSQL.ExecuteSql(conn, trans, strSql5.ToString(), parameters5);

                        //删除网站相关的管理员
                        StringBuilder strSql6 = new StringBuilder();
                        strSql6.Append("delete from " + databaseprefix + "manager ");
                        strSql6.Append(" where site_ids=@id ");
                        SqlParameter[] parameters6 = {
                                new SqlParameter("@id", SqlDbType.NVarChar,-1)};
                        parameters6[0].Value = id.ToString();
                        DbHelperSQL.ExecuteSql(conn, trans, strSql6.ToString(), parameters6);

                        //删除网站相关的管理员的权限
                        StringBuilder strSql7 = new StringBuilder();
                        strSql7.Append("delete from " + databaseprefix + "manager_user_value ");
                        strSql7.Append(" where site_id=@id ");
                        SqlParameter[] parameters7 = {
                                new SqlParameter("@id", SqlDbType.Int,4)};
                        parameters7[0].Value = id;
                        DbHelperSQL.ExecuteSql(conn, trans, strSql7.ToString(), parameters7);

                        //删除网站相关的管理员的扩展权限
                        StringBuilder strSql8 = new StringBuilder();
                        strSql8.Append("delete from " + databaseprefix + "manager_ext_auth ");
                        strSql8.Append(" where site_id=@id ");
                        SqlParameter[] parameters8 = {
                                new SqlParameter("@id", SqlDbType.Int,4)};
                        parameters8[0].Value = id;
                        DbHelperSQL.ExecuteSql(conn, trans, strSql8.ToString(), parameters8);


                        trans.Commit();
                    }
                    catch
                    {
                        trans.Rollback();
                        return false;
                    }
                }
            }
            return true;
        }

        /// <summary>
        /// 得到一个对象实体
        /// </summary>
        public Model.sites GetModel(int id)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select top 1 *  from " + databaseprefix + "sites");
            strSql.Append(" where id=@id");
            SqlParameter[] parameters = {
					new SqlParameter("@id", SqlDbType.Int,4)};
            parameters[0].Value = id;

            Model.sites model = new Model.sites();
            DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters);
            if (ds.Tables[0].Rows.Count > 0)
            {
                return DataRowToModel(ds.Tables[0].Rows[0]);
            }
            else
            {
                return null;
            }
        }
        /// <summary>
        /// 根据域名得到一个对象实体
        /// </summary>
        public Model.sites GetModelByDomain(string domain)
        {
            if (string.IsNullOrWhiteSpace(domain))
                return null;

            StringBuilder strSql = new StringBuilder();
            strSql.Append("select top 1 *  from " + databaseprefix + "sites");
            strSql.Append(" where lower(domain)=@domain");
            SqlParameter[] parameters = {
					new SqlParameter("@domain", SqlDbType.NVarChar,255)};
            parameters[0].Value = domain.ToLower();

            Model.sites model = new Model.sites();
            DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters);
            if (ds.Tables[0].Rows.Count > 0)
            {
                model = DataRowToModel(ds.Tables[0].Rows[0]);
                //读取父级站点数据
                if (model.parent_id > 0 && model.is_parent_data == 1)
                {
                    model.id = model.parent_id;
                }
                return model;
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// 得到一个对象实体
        /// </summary>
        public Model.sites GetModel(string build_path)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select top 1 *  from " + databaseprefix + "sites");
            strSql.Append(" where build_path=@build_path");
            SqlParameter[] parameters = {
					new SqlParameter("@build_path", SqlDbType.NVarChar,50)};
            parameters[0].Value = build_path;

            Model.sites model = new Model.sites();
            DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters);
            if (ds.Tables[0].Rows.Count > 0)
            {
                return DataRowToModel(ds.Tables[0].Rows[0]);
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// 获得前几行数据
        /// </summary>
        public DataSet GetList(int Top, string strWhere, string filedOrder)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select ");
            if (Top > 0)
            {
                strSql.Append(" top " + Top.ToString());
            }

            strSql.Append(" * from " + databaseprefix + "sites");
            if (strWhere.Trim() != "")
            {
                strSql.Append(" where " + strWhere);
            }
            strSql.Append(" order by " + filedOrder);
            return DbHelperSQL.Query(strSql.ToString());
        }

        /// <summary>
        /// 获得查询分页数据
        /// </summary>
        public DataSet GetList(int pageSize, int pageIndex, string strWhere, string filedOrder, out int recordCount)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select * FROM " + databaseprefix + "sites");
            if (strWhere.Trim() != "")
            {
                strSql.Append(" where " + strWhere);
            }
            recordCount = Convert.ToInt32(DbHelperSQL.GetSingle(PagingHelper.CreateCountingSql(strSql.ToString())));
            return DbHelperSQL.Query(PagingHelper.CreatePagingSql(recordCount, pageSize, pageIndex, strSql.ToString(), filedOrder));
        }
        #endregion

        #region 扩展方法================================
        /// <summary>
        /// 返回站点名称
        /// </summary>
        public string GetTitle(int id)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select top 1 title from " + databaseprefix + "sites");
            strSql.Append(" where id=" + id);
            string title = Convert.ToString(DbHelperSQL.GetSingle(strSql.ToString()));
            if (string.IsNullOrEmpty(title))
            {
                return "";
            }
            return title;
        }

        /// <summary>
        /// 返回站点名称
        /// </summary>
        public string GetTitle(string build_path)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select top 1 title from " + databaseprefix + "sites");
            strSql.Append(" where build_path=@build_path");
            SqlParameter[] parameters = {
                    new SqlParameter("@build_path", SqlDbType.NVarChar,100)};
            parameters[0].Value = build_path;
            string title = Convert.ToString(DbHelperSQL.GetSingle(strSql.ToString(), parameters));
            if (string.IsNullOrEmpty(title))
            {
                return "";
            }
            return title;
        }

        /// <summary>
        /// 返回站点的生成目录名
        /// </summary>
        public string GetBuildPath(int id)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select top 1 build_path from " + databaseprefix + "sites");
            strSql.Append(" where id=" + id);
            object obj = DbHelperSQL.GetSingle(strSql.ToString());
            if (obj != null)
            {
                return Convert.ToString(obj);
            }
            return string.Empty;
        }

        /// <summary>
        /// 返回站点对应的导航ID
        /// </summary>
        public int GetSiteNavId(int id)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select N.id from " + databaseprefix + "navigation as N," + databaseprefix + "sites as S");
            strSql.Append(" where 'channel_'+S.build_path=N.name and S.id=" + id);
            object obj = DbHelperSQL.GetSingle(strSql.ToString());
            if (obj != null)
            {
                return Convert.ToInt32(obj);
            }
            return 0;
        }

        /// <summary>
        /// 修改一列数据
        /// </summary>
        public bool UpdateField(int id, string strValue)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("update " + databaseprefix + "sites set " + strValue);
            strSql.Append(" where id=" + id);
            int rows = DbHelperSQL.ExecuteSql(strSql.ToString());
            if (rows > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 修改一列数据
        /// </summary>
        public bool UpdateField(string build_path, string strValue)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("update " + databaseprefix + "sites set " + strValue);
            strSql.Append(" where build_path=@build_path");
            SqlParameter[] parameters = {
                    new SqlParameter("@build_path", SqlDbType.NVarChar,100)};
            parameters[0].Value = build_path;
            int rows = DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);
            if (rows > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 将对象转换为实体
        /// </summary>
        public Model.sites DataRowToModel(DataRow row)
        {
            Model.sites model = new Model.sites();
            if (row != null)
            {
                if (row["id"] != null && row["id"].ToString() != "")
                {
                    model.id = int.Parse(row["id"].ToString());
                }
                if (row["title"] != null)
                {
                    model.title = row["title"].ToString();
                }
                if (row["build_path"] != null)
                {
                    model.build_path = row["build_path"].ToString();
                }
                if (row["templet_path"] != null)
                {
                    model.templet_path = row["templet_path"].ToString();
                }
                if (row["domain"] != null)
                {
                    model.domain = row["domain"].ToString();
                }
                if (row["name"] != null)
                {
                    model.name = row["name"].ToString();
                }
                if (row["logo"] != null)
                {
                    model.logo = row["logo"].ToString();
                }
                if (row["company"] != null)
                {
                    model.company = row["company"].ToString();
                }
                if (row["address"] != null)
                {
                    model.address = row["address"].ToString();
                }
                if (row["tel"] != null)
                {
                    model.tel = row["tel"].ToString();
                }
                if (row["fax"] != null)
                {
                    model.fax = row["fax"].ToString();
                }
                if (row["email"] != null)
                {
                    model.email = row["email"].ToString();
                }
                if (row["crod"] != null)
                {
                    model.crod = row["crod"].ToString();
                }
                if (row["copyright"] != null)
                {
                    model.copyright = row["copyright"].ToString();
                }
                if (row["seo_title"] != null)
                {
                    model.seo_title = row["seo_title"].ToString();
                }
                if (row["seo_keyword"] != null)
                {
                    model.seo_keyword = row["seo_keyword"].ToString();
                }
                if (row["seo_description"] != null)
                {
                    model.seo_description = row["seo_description"].ToString();
                }
                if (row["is_default"] != null && row["is_default"].ToString() != "")
                {
                    model.is_default = int.Parse(row["is_default"].ToString());
                }
                if (row["sort_id"] != null && row["sort_id"].ToString() != "")
                {
                    model.sort_id = int.Parse(row["sort_id"].ToString());
                }
                if (row["parent_id"] != null && row["parent_id"].ToString() != "")
                {
                    model.parent_id = int.Parse(row["parent_id"].ToString());
                }
                if (row["site_path"] != null)
                {
                    model.site_path = row["site_path"].ToString();
                }
                if (row["site_layer"] != null && row["site_layer"].ToString() != "")
                {
                    model.site_layer = int.Parse(row["site_layer"].ToString());
                }
                if (row["webpath"] != null)
                {
                    model.webpath = row["webpath"].ToString();
                }
                if (row["webmanagepath"] != null)
                {
                    model.webmanagepath = row["webmanagepath"].ToString();
                }
                if (row["staticstatus"] != null && row["staticstatus"].ToString() != "")
                {
                    model.staticstatus = int.Parse(row["staticstatus"].ToString());
                }
                if (row["staticextension"] != null)
                {
                    model.staticextension = row["staticextension"].ToString();
                }
                if (row["memberstatus"] != null && row["memberstatus"].ToString() != "")
                {
                    model.memberstatus = int.Parse(row["memberstatus"].ToString());
                }
                if (row["commentstatus"] != null && row["commentstatus"].ToString() != "")
                {
                    model.commentstatus = int.Parse(row["commentstatus"].ToString());
                }
                if (row["logstatus"] != null && row["logstatus"].ToString() != "")
                {
                    model.logstatus = int.Parse(row["logstatus"].ToString());
                }
                if (row["webstatus"] != null && row["webstatus"].ToString() != "")
                {
                    model.webstatus = int.Parse(row["webstatus"].ToString());
                }
                if (row["webclosereason"] != null)
                {
                    model.webclosereason = row["webclosereason"].ToString();
                }
                if (row["webcountcode"] != null)
                {
                    model.webcountcode = row["webcountcode"].ToString();
                }
                if (row["smsapiurl"] != null)
                {
                    model.smsapiurl = row["smsapiurl"].ToString();
                }
                if (row["smsusername"] != null)
                {
                    model.smsusername = row["smsusername"].ToString();
                }
                if (row["smspassword"] != null)
                {
                    model.smspassword = row["smspassword"].ToString();
                }
                if (row["emailsmtp"] != null)
                {
                    model.emailsmtp = row["emailsmtp"].ToString();
                }
                if (row["emailssl"] != null && row["emailssl"].ToString() != "")
                {
                    model.emailssl = int.Parse(row["emailssl"].ToString());
                }
                if (row["emailport"] != null && row["emailport"].ToString() != "")
                {
                    model.emailport = int.Parse(row["emailport"].ToString());
                }
                if (row["emailfrom"] != null)
                {
                    model.emailfrom = row["emailfrom"].ToString();
                }
                if (row["emailusername"] != null)
                {
                    model.emailusername = row["emailusername"].ToString();
                }
                if (row["emailpassword"] != null)
                {
                    model.emailpassword = row["emailpassword"].ToString();
                }
                if (row["emailnickname"] != null)
                {
                    model.emailnickname = row["emailnickname"].ToString();
                }
                if (row["filepath"] != null)
                {
                    model.filepath = row["filepath"].ToString();
                }
                if (row["filesave"] != null && row["filesave"].ToString() != "")
                {
                    model.filesave = int.Parse(row["filesave"].ToString());
                }
                if (row["fileextension"] != null)
                {
                    model.fileextension = row["fileextension"].ToString();
                }
                if (row["videoextension"] != null)
                {
                    model.videoextension = row["videoextension"].ToString();
                }
                if (row["attachsize"] != null && row["attachsize"].ToString() != "")
                {
                    model.attachsize = int.Parse(row["attachsize"].ToString());
                }
                if (row["videosize"] != null && row["videosize"].ToString() != "")
                {
                    model.videosize = int.Parse(row["videosize"].ToString());
                }
                if (row["imgsize"] != null && row["imgsize"].ToString() != "")
                {
                    model.imgsize = int.Parse(row["imgsize"].ToString());
                }
                if (row["imgmaxheight"] != null && row["imgmaxheight"].ToString() != "")
                {
                    model.imgmaxheight = int.Parse(row["imgmaxheight"].ToString());
                }
                if (row["imgmaxwidth"] != null && row["imgmaxwidth"].ToString() != "")
                {
                    model.imgmaxwidth = int.Parse(row["imgmaxwidth"].ToString());
                }
                if (row["thumbnailheight"] != null && row["thumbnailheight"].ToString() != "")
                {
                    model.thumbnailheight = int.Parse(row["thumbnailheight"].ToString());
                }
                if (row["thumbnailwidth"] != null && row["thumbnailwidth"].ToString() != "")
                {
                    model.thumbnailwidth = int.Parse(row["thumbnailwidth"].ToString());
                }
                if (row["watermarktype"] != null && row["watermarktype"].ToString() != "")
                {
                    model.watermarktype = int.Parse(row["watermarktype"].ToString());
                }
                if (row["watermarkposition"] != null && row["watermarkposition"].ToString() != "")
                {
                    model.watermarkposition = int.Parse(row["watermarkposition"].ToString());
                }
                if (row["watermarkimgquality"] != null && row["watermarkimgquality"].ToString() != "")
                {
                    model.watermarkimgquality = int.Parse(row["watermarkimgquality"].ToString());
                }
                if (row["watermarkpic"] != null)
                {
                    model.watermarkpic = row["watermarkpic"].ToString();
                }
                if (row["watermarktransparency"] != null && row["watermarktransparency"].ToString() != "")
                {
                    model.watermarktransparency = int.Parse(row["watermarktransparency"].ToString());
                }
                if (row["watermarktext"] != null)
                {
                    model.watermarktext = row["watermarktext"].ToString();
                }
                if (row["watermarkfont"] != null)
                {
                    model.watermarkfont = row["watermarkfont"].ToString();
                }
                if (row["watermarkfontsize"] != null && row["watermarkfontsize"].ToString() != "")
                {
                    model.watermarkfontsize = int.Parse(row["watermarkfontsize"].ToString());
                }
                if (row["is_parent_data"] != null && row["is_parent_data"].ToString() != "")
                {
                    model.is_parent_data = int.Parse(row["is_parent_data"].ToString());
                }


                if (row["MaskWords"] != null)
                {
                    model.MaskWords = row["MaskWords"].ToString();
                }
                if (row["MaskRang"] != null)
                {
                    model.MaskRang = row["MaskRang"].ToString();
                }
                if (row["UseSystemMask"] != null)
                {
                    model.UseSystemMask = row["UseSystemMask"].ToString();
                }
                if (row["is_Mask"] != null && row["is_Mask"].ToString() != "")
                {
                    model.is_Mask = int.Parse(row["is_Mask"].ToString());
                }
                if (row["RegisterCode"] != null)
                {
                    model.RegisterCode = row["RegisterCode"].ToString();
                }
                if (row["AuthResult"] != null)
                {
                    model.AuthResult = row["AuthResult"].ToString();
                }



                if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
                {
                    model.CreateTime = DateTime.Parse(row["CreateTime"].ToString());
                }
                if (row["CreateUserId"] != null && row["CreateUserId"].ToString() != "")
                {
                    model.CreateUserId = int.Parse(row["CreateUserId"].ToString());
                }
                if (row["LastUpdateTime"] != null && row["LastUpdateTime"].ToString() != "")
                {
                    model.LastUpdateTime = DateTime.Parse(row["LastUpdateTime"].ToString());
                }
                if (row["LastUpdateUserId"] != null && row["LastUpdateUserId"].ToString() != "")
                {
                    model.LastUpdateUserId = int.Parse(row["LastUpdateUserId"].ToString());
                }
                if (row["is_delete_articewithimg"] != null && row["is_delete_articewithimg"].ToString() != "")
                {
                    model.is_delete_articewithimg = int.Parse(row["is_delete_articewithimg"].ToString());
                }
                if (row["is_soft_delete"] != null && row["is_soft_delete"].ToString() != "")
                {
                    model.is_soft_delete = int.Parse(row["is_soft_delete"].ToString());
                }
            }
            return model;
        }


        /// <summary>
        /// 上移
        /// </summary>
        public void MoveUp(int id)
        {
            SqlParameter[] parameters = {
					new SqlParameter("@id", SqlDbType.Int,4)
			};
            parameters[0].Value = id;

            int rowsAffected;
            DbHelperSQL.RunProcedure("up_xy_sites_moveup", parameters, out rowsAffected);
        }

        /// <summary>
        /// 下移
        /// </summary>
        public void MoveDown(int id)
        {
            SqlParameter[] parameters = {
					new SqlParameter("@id", SqlDbType.Int,4)
			};
            parameters[0].Value = id;

            int rowsAffected;
            DbHelperSQL.RunProcedure("up_xy_sites_movedown", parameters, out rowsAffected);
        }

        /// <summary>
        /// 过虑敏感词
        /// </summary>
        /// <param name="content">被过滤的内容</param>
        /// <param name="type">1文章2评论</param>
        /// <returns></returns>
        public string FilterSensitiveWords(Model.sites siteConfig, string content, string type)
        {
            string _returnStr = content;
            if (siteConfig.is_Mask == 1 && siteConfig.MaskRang.Contains(type))
            {
                string _maskWords = siteConfig.MaskWords;
                _returnStr = Regex.Replace(content, _maskWords, m =>
                {
                    string _str = "";
                    for (int i = 0; i < m.Value.Length; i++)
                    {
                        _str += "*";
                    }
                    return _str;
                }, RegexOptions.IgnoreCase);
            }
            return _returnStr;
        }




        /// <summary>
        /// 生成默认频道与URL配置
        /// </summary>
        public int add_channel_url(int site_id)
        {
            SqlParameter[] parameters = {
					new SqlParameter("@site_id", SqlDbType.Int)};
            parameters[0].Value = site_id;

            int rowsAffected;
            return DbHelperSQL.RunProcedure("up_xy_sites_add_channel_url", parameters, out rowsAffected);
        }
        /// <summary>
        /// 生成常用URL配置
        /// </summary>
        public int add_common_url(int site_id)
        {
            SqlParameter[] parameters = {
					new SqlParameter("@site_id", SqlDbType.Int)};
            parameters[0].Value = site_id;

            int rowsAffected;
            return DbHelperSQL.RunProcedure("up_xy_sites_add_common_url", parameters, out rowsAffected);
        }
        /// <summary>
        /// 生成网站管理员账号
        /// </summary>
        public int create_site_account(int site_id)
        {
            string salt = Utils.GetCheckCode(6);
            string password = DESEncrypt.Encrypt("1@345L", salt);
            string strSql = @"  declare @role_id int,@role_type int,@user_name nvarchar(100),@real_name nvarchar(100)

                                select top 1 @role_id=id,@role_type=role_type from xy_manager_role where role_name='网站管理员'
                                select @user_name=build_path,@real_name=title from xy_sites where id=@site_id

                                if not exists(select 1 From xy_manager where user_name=@user_name)
                                begin
                                    insert into xy_manager(role_id, role_type, user_name, password, salt, real_name,telephone, email, is_lock, add_time, site_ids)
                                    values(@role_id, @role_type, @user_name, @password, @salt, @real_name, '', '',0, getdate(), @site_id)
                                end ";

            SqlParameter[] parameters = {
					new SqlParameter("@site_id", SqlDbType.Int,4),
					new SqlParameter("@salt", SqlDbType.NVarChar,100),
					new SqlParameter("@password", SqlDbType.NVarChar,100)
                                        };
            parameters[0].Value = site_id;
            parameters[1].Value = salt;
            parameters[2].Value = password;

            return DbHelperSQL.ExecuteSql(strSql, parameters);
        }


        /// <summary>
        /// 配置网站管理员账号默认权限
        /// </summary>
        public int config_site_account_auth(int site_id)
        {
            string strSql = @"  declare @site_id_char nvarchar(50),@site_path nvarchar(100),@build_path nvarchar(100),@user_id int,@channel_id int,@nav_name_pre nvarchar(100)
                                 set @site_id_char=convert(nvarchar(50),@site_id)
                                 select @site_path=site_path,@build_path=build_path from xy_sites where id=@site_id
                                 select @channel_id=id from xy_channel where site_id=@site_id and name='news' 
                                 select top 1 @user_id=id from xy_manager where charindex(','+@site_id_char+',',','+site_ids+',')>0 and [user_name]=@build_path
 
                                 set @nav_name_pre='channel_'+convert(nvarchar(50),@site_id)+'_news'

                                insert into xy_manager_user_value(user_id,nav_name,action_type,channel_id,site_id,site_path) values(@user_id,'sys_contents','Show',0,0,0)

                                insert into xy_manager_user_value(user_id,nav_name,action_type,channel_id,site_id,site_path) values(@user_id,'channel_'+@build_path,'Show',0,@site_id,@site_path)
 
                                insert into xy_manager_user_value(user_id,nav_name,action_type,channel_id,site_id,site_path) values(@user_id,@nav_name_pre,'Show',@channel_id,@site_id,@site_path)

                                insert into xy_manager_user_value(user_id,nav_name,action_type,channel_id,site_id,site_path) values(@user_id,@nav_name_pre+'_list','Add',@channel_id,@site_id,@site_path)
                                insert into xy_manager_user_value(user_id,nav_name,action_type,channel_id,site_id,site_path) values(@user_id,@nav_name_pre+'_list','Edit',@channel_id,@site_id,@site_path)
                                insert into xy_manager_user_value(user_id,nav_name,action_type,channel_id,site_id,site_path) values(@user_id,@nav_name_pre+'_list','Show',@channel_id,@site_id,@site_path)
                                insert into xy_manager_user_value(user_id,nav_name,action_type,channel_id,site_id,site_path) values(@user_id,@nav_name_pre+'_list','Delete',@channel_id,@site_id,@site_path)
                                insert into xy_manager_user_value(user_id,nav_name,action_type,channel_id,site_id,site_path) values(@user_id,@nav_name_pre+'_list','View',@channel_id,@site_id,@site_path)
                                insert into xy_manager_user_value(user_id,nav_name,action_type,channel_id,site_id,site_path) values(@user_id,@nav_name_pre+'_list','Audit',@channel_id,@site_id,@site_path)

                                insert into xy_manager_user_value(user_id,nav_name,action_type,channel_id,site_id,site_path) values(@user_id,@nav_name_pre+'_category','Add',@channel_id,@site_id,@site_path)
                                insert into xy_manager_user_value(user_id,nav_name,action_type,channel_id,site_id,site_path) values(@user_id,@nav_name_pre+'_category','Edit',@channel_id,@site_id,@site_path)
                                insert into xy_manager_user_value(user_id,nav_name,action_type,channel_id,site_id,site_path) values(@user_id,@nav_name_pre+'_category','Show',@channel_id,@site_id,@site_path)
                                insert into xy_manager_user_value(user_id,nav_name,action_type,channel_id,site_id,site_path) values(@user_id,@nav_name_pre+'_category','Delete',@channel_id,@site_id,@site_path)
                                insert into xy_manager_user_value(user_id,nav_name,action_type,channel_id,site_id,site_path) values(@user_id,@nav_name_pre+'_category','View',@channel_id,@site_id,@site_path)

                                insert into xy_manager_user_value(user_id,nav_name,action_type,channel_id,site_id,site_path) values(@user_id,@nav_name_pre+'_comment','Reply',@channel_id,@site_id,@site_path)
                                insert into xy_manager_user_value(user_id,nav_name,action_type,channel_id,site_id,site_path) values(@user_id,@nav_name_pre+'_comment','Show',@channel_id,@site_id,@site_path)
                                insert into xy_manager_user_value(user_id,nav_name,action_type,channel_id,site_id,site_path) values(@user_id,@nav_name_pre+'_comment','Delete',@channel_id,@site_id,@site_path)
                                insert into xy_manager_user_value(user_id,nav_name,action_type,channel_id,site_id,site_path) values(@user_id,@nav_name_pre+'_comment','View',@channel_id,@site_id,@site_path)

                                 ";

            SqlParameter[] parameters = {
                    new SqlParameter("@site_id", SqlDbType.Int,4)
                                        };
            parameters[0].Value = site_id;

            return DbHelperSQL.ExecuteSql(strSql, parameters);
        }

        #endregion

    }
}

