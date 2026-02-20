using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.Xml;
using XYcms.Common;

namespace XYcms.Web.admin.dialog
{
    public partial class dialog_NewTemplate : Web.UI.ManagePage
    {
        string path = string.Empty;
        string nav_name = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            path = XYRequest.GetQueryString("path");
            nav_name = XYRequest.GetQueryString("nav");

            if (!IsPostBack)
            {
                ChkAdminLevel(nav_name, XYEnums.ActionEnum.Add.ToString()); //检查权限
            }
        }

        protected void btnNewTemplate_Click(object sender, EventArgs e)
        {
            try
            {
                bool _flag = true;
                string newname = this.txtNewName.Text.Trim();
                string TemplateName = this.txtTemplateName.Text.Trim();
                string author = this.txtAuthor.Text.Trim();
                string version = this.txtVersion.Text.Trim();
                string fordntver = this.txtFordntver.Text.Trim();
                string createDate = DateTime.Now.ToString("yyyy-mm-dd");


                string _newPath = string.Format("/templates/{0}", newname);//新模板相对路径
                string _aboutPath = string.Format("{0}/about.xml", _newPath);//about.xml相对路径

                if (Utils.DirectoryExists(_newPath))
                {
                    JscriptMsg(string.Format("模板目录名：\"{0}\"已经存在，无法创建模板！", newname), "");
                    return;
                }

                if (string.IsNullOrWhiteSpace(path))
                {
                    //新建空模板
                    _flag = Utils.CreateDirectory(_newPath);
                }
                else
                {
                    //复制模板
                    _flag = Utils.CopyDirectory(path, _newPath);

                }

                //生成about.xml
                string filePath = Utils.GetMapPath(_aboutPath);

                StringBuilder strXml = new StringBuilder();
                strXml.AppendLine("<?xml version=\"1.0\" encoding=\"utf-8\" ?>");
                strXml.AppendLine("<about>");
                strXml.AppendLine(string.Format("<template name=\"{0}\"", TemplateName));
                strXml.AppendLine(string.Format("  author=\"{0}\"", author));
                strXml.AppendLine(string.Format("  createdate = \"{0}\"", createDate));
                strXml.AppendLine(string.Format("  version=\"{0}\"", version));
                strXml.AppendLine(string.Format("  fordntver=\"{0}\" />", fordntver));
                strXml.AppendLine("</about>");

                XmlDocument xmldoc = new XmlDocument(); //创建空的XML文档 
                xmldoc.LoadXml(strXml.ToString());
                xmldoc.Save(filePath); //保存 

                if (_flag)
                {
                    AddAdminLog(XYEnums.ActionEnum.Add.ToString(), $"站点新建空模板:{newname}");//记录日志
                    JscriptMsg("保存成功！", "", "CloseDialog(1)");
                }
                else
                {
                    JscriptMsg("保存过程中发生错误！", "");
                }
            }
            catch (Exception ex)
            {
                JscriptMsg(ex.Message, "");
            }
        }
    }
}