using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using XYcms.DBUtility;
using XYcms.Common;

namespace XYcms.DAL
{
    public partial class plugin
    {
        private string databaseprefix; //数据库表名前缀
        public plugin(string _databaseprefix)
        {
            databaseprefix = _databaseprefix;
        }

        /// <summary>
        /// 返回插件列表
        /// </summary>
        public List<Model.plugin> GetList(string dirPath)
        {
            List<Model.plugin> lt = new List<Model.plugin>();
            DirectoryInfo dirInfo = new DirectoryInfo(dirPath);
            foreach (DirectoryInfo dir in dirInfo.GetDirectories())
            {
                Model.plugin aboutInfo = GetInfo(dir.FullName + @"\");
                if (aboutInfo != null)
                {
                    aboutInfo.directory = dir.Name;  //文件夹名称
                    lt.Add(aboutInfo);
                    //lt.Add(new Model.plugin
                    //{
                    //    directory = aboutInfo.directory,
                    //    name = aboutInfo.name,
                    //    author = aboutInfo.author,
                    //    version = aboutInfo.version,
                    //    description = aboutInfo.description,
                    //    isload = aboutInfo.isload
                    //});
                }
                else
                {
                    aboutInfo = new Model.plugin();
                    aboutInfo.isload = 0;
                    aboutInfo.directory = dir.Name;  //文件夹名称
                    aboutInfo.name = "（插件配置文件丢失！）";    // 插件名称
                    lt.Add(aboutInfo);
                }
            }
            return lt;
        }

        /// <summary>
        /// 返回插件说明信息
        /// </summary>
        public Model.plugin GetInfo(string dirPath)
        {
            Model.plugin aboutInfo = new Model.plugin();
            ///存放关于信息的文件 plugin.config是否存在,不存在返回空串
            if (!File.Exists(dirPath + XYKeys.FILE_PLUGIN_XML_CONFING))
            {
                return null;
            }

            XmlDocument xml = new XmlDocument();
            xml.Load(dirPath + XYKeys.FILE_PLUGIN_XML_CONFING);
            try
            {
                XmlNode root = xml.SelectSingleNode("plugin");
                foreach (XmlNode n in root.ChildNodes)
                {
                    switch (n.Name)
                    {
                        case "alias":
                            aboutInfo.alias = n.InnerText;
                            break;
                        case "directory":
                            aboutInfo.directory = n.InnerText;
                            break;
                        case "name":
                            aboutInfo.name = n.InnerText;
                            break;
                        case "author":
                            aboutInfo.author = n.InnerText;
                            break;
                        case "version":
                            aboutInfo.version = n.InnerText;
                            break;
                        case "description":
                            aboutInfo.description = n.InnerText;
                            break;
                        case "isload":
                            aboutInfo.isload = int.Parse(n.InnerText);
                            break;
                    }
                }
            }
            catch
            {
                aboutInfo = null;
            }
            //（若不存在则取directory）
            if (string.IsNullOrWhiteSpace(aboutInfo.alias) && !string.IsNullOrWhiteSpace(aboutInfo.directory))
            {
                aboutInfo.alias = aboutInfo.directory;
            }
            return aboutInfo;
        }

        /// <summary>
        /// 生成模板文件
        /// </summary>
        public void MarkTemplet(string sitePath, string tempPath, string skinName, string dirPath, string xPath)
        {
            XmlNodeList xnList = XmlHelper.ReadNodes(dirPath + XYKeys.FILE_PLUGIN_XML_CONFING, xPath);
            foreach (XmlElement xe in xnList)
            {
                if (xe.NodeType != XmlNodeType.Comment && xe.Name.ToLower() == "rewrite")
                {
                    if (xe.Attributes["page"] != null && !string.IsNullOrEmpty(xe.Attributes["page"].InnerText)
                        && !string.IsNullOrEmpty(xe.Attributes["templet"].InnerText) && !string.IsNullOrEmpty(xe.Attributes["inherit"].InnerText))
                    {
                        //检查是否带有分页数量，如果有则传过去
                        string pagesizeStr = string.Empty;
                        if (xe.Attributes["pagesize"] != null)
                        {
                            pagesizeStr = xe.Attributes["pagesize"].InnerText;
                        }
                        //生成模板文件
                        PageTemplate.GetTemplate(sitePath, tempPath, skinName, xe.Attributes["templet"].InnerText, xe.Attributes["page"].InnerText, xe.Attributes["inherit"].InnerText, XYKeys.DIRECTORY_REWRITE_PLUGIN, string.Empty, pagesizeStr, 1);
                    }
                }
            }
        }

        /// <summary>
        /// 修改插件节点数据
        /// </summary>
        public bool UpdateNodeValue(string dirPath, string xPath, string value)
        {
            return XmlHelper.UpdateNodeInnerText(dirPath + XYKeys.FILE_PLUGIN_XML_CONFING, xPath, value);
        }

        /// <summary>
        /// 执行插件SQL语句
        /// </summary>
        public bool ExeSqlStr(string dirPath, string xPath)
        {
            bool result = true;
            List<string> ls = ReadChildNodesValue(dirPath + XYKeys.FILE_PLUGIN_XML_CONFING, xPath);
            if (ls != null)
            {
                if (DbHelperSQL.ExecuteSqlTran(ls) == 0)
                {
                    result = false;
                }
            }
            return result;
        }

        /// <summary>
        /// 添加URL映射节点
        /// </summary>
        public bool AppendNodes(string dirPath, string xPath)
        {
            XmlNodeList xnList = XmlHelper.ReadNodes(dirPath + XYKeys.FILE_PLUGIN_XML_CONFING, xPath);
            return new url_config(databaseprefix).Import(0, xnList);
        }

        /// <summary>
        /// 删除URL映射节点
        /// </summary>
        public bool RemoveNodes(string dirPath, string xPath)
        {
            XmlNodeList xnList = XmlHelper.ReadNodes(dirPath + XYKeys.FILE_PLUGIN_XML_CONFING, xPath);
            return new url_config(databaseprefix).Remove(0, xnList);
        }

        /// <summary>
        /// 添加后台管理导航
        /// </summary>
        public bool AppendMenuNodes(string navPath, string dirPath, string xPath, string parentName)
        {
            if (parentName != "sys_application")
                xPath = xPath + $"[@name='{parentName}']";
            XmlNodeList xnList = XmlHelper.ReadNodes(dirPath + XYKeys.FILE_PLUGIN_XML_CONFING, xPath);
            if (xnList != null && xnList.Count > 0)
            {
                foreach (XmlElement xe in xnList)
                {
                    if (xe.NodeType != XmlNodeType.Comment && xe.Name.ToLower() == "nav")
                    {
                        //插入导航记录
                        string nav_name = string.Empty;
                        string nav_title = string.Empty;
                        string link_url = string.Empty;
                        string action_type = string.Empty;
                        if (xe.Attributes["name"] != null)
                        {
                            nav_name = xe.Attributes["name"].Value;
                        }
                        if (xe.Attributes["title"] != null)
                        {
                            nav_title = xe.Attributes["title"].Value;
                        }
                        if (xe.Attributes["url"] != null)
                        {
                            link_url = navPath + xe.Attributes["url"].Value;
                        }
                        if (xe.Attributes["action"] != null)
                        {
                            action_type = xe.Attributes["action"].Value;
                        }
                        int nav_id = new navigation(databaseprefix).Add(parentName, nav_name, nav_title, link_url, 0, 0, action_type, 0); //写入数据库
                        if (nav_id < 1)
                        {
                            return false;
                        }
                        //调用自身迭代
                        if (xe.HasChildNodes)
                            AppendMenuNodes(navPath, dirPath, xPath + "/nav", nav_name);
                    }
                }
            }
            return true;
        }

        /// <summary>
        /// 删除后台管理导航
        /// </summary>
        public void RemoveMenuNodes(string dirPath, string xPath)
        {
            XmlNodeList xnList = XmlHelper.ReadNodes(dirPath + XYKeys.FILE_PLUGIN_XML_CONFING, xPath);
            if (xnList!=null && xnList.Count > 0)
            {
                DAL.navigation dal = new navigation(databaseprefix);
                foreach (XmlElement xe in xnList)
                {
                    if (xe.NodeType != XmlNodeType.Comment && xe.Name.ToLower() == "nav")
                    {
                        //删除导航记录
                        if (xe.Attributes["name"] != null)
                        {
                            int nav_id = dal.GetNavId(xe.Attributes["name"].Value);
                            if (nav_id > 0)
                            {
                                dal.Delete(nav_id);
                            }
                        }
                    }
                }
            }
        }


        /// <summary>
        /// 安装插件DLL到站点bin目录
        /// </summary>
        public bool DllCopy(string siteBinPath, string pluginBinPath)
        {
            bool _flag = true;
            try
            {
                if (Directory.Exists(pluginBinPath))
                {
                    string[] file = Directory.GetFiles(pluginBinPath);
                    foreach (string f in file)
                    {
                        FileInfo info = new FileInfo(f);

                        if (info.Extension.ToLower() == ".dll")
                        {
                            //移动到站点目录下
                            string newFile = $"{siteBinPath}\\{info.Name}";
                            File.Copy(info.FullName, newFile, true);
                        }
                    }
                }
            }
            catch
            {
                _flag = false;
            }
            return _flag;
        }
        /// <summary>
        /// 删除站点bin目录插件DLL
        /// </summary>
        public bool DllDelete(string siteBinPath, string pluginBinPath)
        {
            bool _flag = true;
            try
            {
                if (Directory.Exists(pluginBinPath))
                {
                    string[] file = Directory.GetFiles(pluginBinPath);
                    foreach (string f in file)
                    {
                        FileInfo info = new FileInfo(f);

                        if (info.Extension.ToLower() == ".dll")
                        {
                            string newFile = $"{siteBinPath}\\{info.Name}";
                            if (File.Exists(newFile))
                            {
                                File.Delete(newFile);
                            }
                        }
                    }
                }
            }
            catch
            {
                _flag = false;
            }
            return _flag;
        }

        #region 私有方法==================================================
        /// <summary>
        /// 读取所有SQL语句子节点的的值
        /// </summary>
        private List<string> ReadChildNodesValue(string filePath, string xPath)
        {
            try
            {
                List<string> ls = new List<string>();
                XmlNodeList xnList = XmlHelper.ReadNodes(filePath, xPath);
                if (xnList.Count > 0)
                {
                    foreach (XmlElement xe in xnList)
                    {
                        if (xe.NodeType != XmlNodeType.Comment && xe.Name.ToLower() == "sql" && !string.IsNullOrEmpty(xe.InnerText))
                        {
                            ls.Add(xe.InnerText.Replace("{databaseprefix}", databaseprefix)); //替换数据库表前缀
                        }
                    }
                }
                return ls;
            }
            catch
            {
                return null;
            }
        }
        #endregion

    }
}
