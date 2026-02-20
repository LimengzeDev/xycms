using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.IO;
using System.Reflection;
using Newtonsoft.Json;

namespace Json
{
    /**/
    /// <summary>
    /// JSONHelper 的摘要说明
    /// </summary>
    public class Json
    {
        public bool success = true;
        public string error = string.Empty;
        public string singleInfo = string.Empty;
        protected System.Collections.ArrayList arrData;
        protected System.Collections.ArrayList arrDataItem;
        public Json()
        {
            arrData = new ArrayList();
            arrDataItem = new ArrayList();
        }

        //重置，每次新生成一个json对象时必须执行该方法
        public void Reset()
        {
            success = true;
            error = string.Empty;
            singleInfo = string.Empty;
            arrData.Clear();
            arrDataItem.Clear();
        }

        /// <summary>
        /// 添加data数组中一个元素（js对象）的一个名值对，例如
        ///对于一个数组元素：{userName:"supNate",userId:"1"}
        ///需执行两次AddItem：
        ///AddItem("userName","supNate");
        ///AddItem("userId","1");
        ///最后执行
        ///ItemOk();
        //表示数组元素添加完毕，底下的AddItem表示另一个数组元素的开始
        /// </summary>
        /// <param name="name"></param>
        /// <param name="_value"></param>

        public void AddItem(string name, string _value)
        {
            arrDataItem.Add(name);
            arrDataItem.Add(_value.Replace("\"", "\\\""));
        }

        //一个数组元素添加完毕（data数组）
        public void ItemOk()
        {
            arrData.Add(arrDataItem);
            arrDataItem = new ArrayList();
        }

        //得到返回的json代码
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("{");
            //sb.Append("success:" + success.ToString() + ",");
            //sb.Append("error:\"" + error + "\",");
            //sb.Append("singleInfo:\"" + singleInfo + "\",");
            //sb.Append("data:[");

            for (int i = 0; i < arrData.Count; i++)
            {
                ArrayList arr = (ArrayList)arrData[i];
                sb.Append("\"");
                sb.Append((string)arr[1]);
                sb.Append("\"");
                sb.Append(":");
                sb.Append("\"");
                sb.Append((string)arr[3]);
                sb.Append("\"");

                if (i < arrData.Count - 1) sb.Append(",");
            }
            sb.Append("}");
            return sb.ToString();
        }

        ////得到返回的json代码
        //public override string ToString()
        //{
        //    StringBuilder sb = new StringBuilder();
        //    sb.Append("{");
        //    sb.Append("success:" + success.ToString() + ",");
        //    sb.Append("error:\"" + error + "\",");
        //    sb.Append("singleInfo:\"" + singleInfo + "\",");
        //    sb.Append("data:[");

        //    for (int i = 0; i < arrData.Count; i++)
        //    {
        //        ArrayList arr = (ArrayList)arrData[i];
        //        sb.Append("{");
        //        for (int j = 0; j < arr.Count; j += 2)
        //        {
        //            if (j == arr.Count) break;
        //            sb.Append((string)arr[j]);
        //            sb.Append(":");
        //            sb.Append("\"");
        //            sb.Append((string)arr[j + 1]);
        //            sb.Append("\"");
        //            if (j < arr.Count - 2) sb.Append(",");
        //        }
        //        sb.Append("}");
        //        if (i < arrData.Count - 1) sb.Append(",");
        //    }
        //    sb.Append("]");
        //    sb.Append("}");
        //    return sb.ToString();
        //}
        /// <summary>
        /// 过滤特殊字符
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        public static string String2Json(String s)
        {
            if (!string.IsNullOrEmpty(s))
            {
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < s.Length; i++)
                {
                    char c = s.ToCharArray()[i];
                    switch (c)
                    {
                        case '\"':
                            sb.Append("\\\""); break;
                        case '\\':
                            sb.Append("\\\\"); break;
                        case '/':
                            sb.Append("\\/"); break;
                        case '\b':
                            sb.Append("\\b"); break;
                        case '\f':
                            sb.Append("\\f"); break;
                        case '\n':
                            sb.Append("\\n"); break;
                        case '\r':
                            sb.Append("\\r"); break;
                        case '\t':
                            sb.Append("\\t"); break;
                        default:
                            sb.Append(c); break;
                    }
                }
                return sb.ToString();
            }
            else
            {
                return "";
            }
        }

        /// <summary>
        /// 格式化字符型、日期型、布尔型
        /// </summary>
        /// <param name="str"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public static string StringFormat(string str, Type type)
        {
            if (type == typeof(string))
            {
                str = String2Json(str);
                str = "\"" + str + "\"";
            }
            else if (type == typeof(DateTime))
            {
                str = "\"" + str + "\"";
            }
            else if (type == typeof(bool))
            {
                str = str.ToLower();
            }
            return str;
        }
        public static string DtToSON(DataTable dt)
        {
            StringBuilder jsonBuilder = new StringBuilder();
            jsonBuilder.Append("{\"");
            jsonBuilder.Append(dt.TableName.ToString());
            jsonBuilder.Append("\":[");
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                jsonBuilder.Append("{");
                for (int j = 0; j < dt.Columns.Count; j++)
                {
                    jsonBuilder.Append("\"");
                    jsonBuilder.Append(dt.Columns[j].ColumnName);
                    jsonBuilder.Append("\":\"");
                    jsonBuilder.Append(dt.Rows[i][j].ToString());
                    jsonBuilder.Append("\",");
                }
                jsonBuilder.Remove(jsonBuilder.Length - 1, 1);
                jsonBuilder.Append("},");
            }
            jsonBuilder.Remove(jsonBuilder.Length - 1, 1);
            jsonBuilder.Append("]");
            jsonBuilder.Append("}");
            return jsonBuilder.ToString();
        }
        /// <summary>
        /// DataTable转换为json
        /// </summary>
        /// <param name="dt">DataTable对象</param>
        /// <param name="dtName">DataTable表名</param>
        /// <returns></returns>
        public static string DataTableToJSON(DataTable dt, string dtName)
        {
            StringBuilder sb = new StringBuilder();
            StringWriter sw = new StringWriter(sb);
            using (JsonWriter jw = new JsonTextWriter(sw))
            {
                JsonSerializer ser = new JsonSerializer();
                jw.WriteStartObject();
                jw.WritePropertyName(dtName);
                jw.WriteStartArray();
                foreach (DataRow dr in dt.Rows)
                {
                    jw.WriteStartObject();
                    foreach (DataColumn dc in dt.Columns)
                    {
                        jw.WritePropertyName(dc.ColumnName);
                        ser.Serialize(jw, dr[dc].ToString());
                    }
                    jw.WriteEndObject();
                }
                jw.WriteEndArray();
                jw.WriteEndObject();
                sw.Close();
                jw.Close();
            }
            return sb.ToString();
        }
        /// <summary>
        /// 将list转换为JSON
        /// </summary>
        /// <param name="list"></param>
        /// <param name="listName"></param>
        /// <returns></returns>
        public static string ListToJSON(List<object> list, string listName)
        {
            return toJSON(list, listName);
        }

        /// <summary>
        /// 将json数据转成DataTable
        /// </summary>
        /// <param name="jsonData"></param>
        /// <returns></returns>
        public static DataTable JsonToDataTable(string jsonData)
        {
            DataTable dt = new DataTable();
            dt = JsonConvert.DeserializeObject<DataTable>(jsonData);
            return dt;
        }
        /// <summary>
        /// 将json数据转成DataSet
        /// </summary>
        /// <param name="jsonData"></param>
        /// <returns></returns>
        public static DataSet JsonToDataSet(string jsonData)
        {
            DataSet ds = new DataSet();
            ds = JsonConvert.DeserializeObject<DataSet>(jsonData);
            return ds;
        }


        #region 反射一个对象所有属性和属性值和将一个对象的反射结果封装成jsons格式

        /// <summary>
        /// 对象的全部属性和属性值。用于填写json的{}内数据
        ///  生成后的格式类似
        /// "属性1":"属性值"
        ///将这些属性名和属性值写入字符串列表返回
        /// </summary>
        /// <param name="o"></param>
        /// <returns></returns>
        private static List<string> GetObjectProperty(object o)
        {

            List<string> propertyslist = new List<string>();

            PropertyInfo[] propertys = o.GetType().GetProperties();

            foreach (PropertyInfo p in propertys)
            {

                propertyslist.Add("\"" + p.Name.ToString() + "\":\"" + p.GetValue(o, null) + "\"");

            }

            return propertyslist;
        }

        #endregion

        #region
        /// <summary>
        /// 将一个对象的所有属性和属性值按json的格式要求输入为一个封装后的结果。
        /// 返回值类似{"属性1":"属性1值","属性2":"属性2值","属性3":"属性3值"
        /// </summary>
        /// <param name="o"></param>
        /// <returns></returns>
        private static string OneObjectToJSON(object o)
        {

            string result = "{";
            List<string> ls_propertys = new List<string>();
            ls_propertys = GetObjectProperty(o);
            foreach (string str_property in ls_propertys)
            {
                if (result.Equals("{"))
                {
                    result = result + str_property;
                }
                else
                {
                    result = result + "," + str_property + "";
                }
            }
            return result + "}";
        }
        #endregion
        /// <summary>
        /// 转换
        /// </summary>
        /// <param name="objlist"></param>
        /// <param name="classname"></param>
        /// <returns></returns>
        public static string toJSON(List<object> objlist, string classname)
        {
            string result = "{";
            if (classname.Equals(string.Empty) || classname == "")//如果没有给定类的名称，那么自做聪明地安一个
            {
                object o = objlist[0];
                classname = o.GetType().ToString();
            }
            result += "\"" + classname + "\":[";
            bool firstline = true;//处理第一行前面不加","号
            foreach (object oo in objlist)
            {
                if (!firstline)
                {
                    result = result + "," + OneObjectToJSON(oo);
                }
                else
                {
                    result = result + OneObjectToJSON(oo) + "";
                    firstline = false;
                }
            }
            return result + "]}";
        }

        /// <summary>
        /// 将json转换为对象
        /// </summary>
        /// <typeparam name="T">对象类型</typeparam>
        /// <param name="jsonData">json数据</param>
        /// <returns></returns>
        public static T JsonToObject<T>(string jsonData)
        {
            return Newtonsoft.Json.JsonConvert.DeserializeObject<T>(jsonData);
        }
    }
}
