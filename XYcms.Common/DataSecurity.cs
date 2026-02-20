using System;
using System.Collections.Generic;
using System.Text;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Web;
using System.Collections.ObjectModel;

namespace XYcms.Common
{
   public class DataSecurity
    {
        // Methods
        protected DataSecurity()
        {
        }

        public static string ConvertToJavaScript(string str)
        {
            str = str.Replace(@"\", @"\\");
            str = str.Replace("\n", @"\n");
            str = str.Replace("\r", @"\r");
            str = str.Replace("\"", "\\\"");
            str = str.Replace("'", @"\'");
            return str;
        }
       //是否Guid串
        public static bool IsGuid(string strToValidate)
        {
            bool isGuid = false;
            string strRegexPatten = @"^(\{){0,1}[0-9a-fA-F]{8}\-[0-9a-fA-F]{4}\"
                    + @"-[0-9a-fA-F]{4}\-[0-9a-fA-F]{4}\-[0-9a-fA-F]{12}(\}){0,1}$";
            if (strToValidate != null && !strToValidate.Equals(""))
            {
                isGuid = System.Text.RegularExpressions.Regex.IsMatch(strToValidate, strRegexPatten);
            }
            return isGuid;
        }
       //过滤掉指定字符串的，指定字串（例如：标题中的新浪博客）
        public static string FilterBadChar(string strchar,string strchars)
        {
            string input = string.Empty;
            if (string.IsNullOrEmpty(strchar))
            {
                return string.Empty;
            }
            string str = strchar;
            string[] strArray = strchars.Split('§');
            StringBuilder builder = new StringBuilder(str);
            for (int i = 0; i < strArray.Length; i++)
            {
                input = builder.Replace(strArray[i], string.Empty).ToString();
            }
            return input;
        }
        public static string FilterBadChar(string strchar)
        {
            string input = string.Empty;
            if (string.IsNullOrEmpty(strchar))
            {
                return string.Empty;
            }
            string str = strchar;
            string[] strArray = new string[] { 
            "+", "'", "%", "^", "&", "?", "(", ")", "<", ">", "[", "]", "{", "}", "/", "\"", 
            ";", ":", "Chr(34)", "Chr(0)", "--"
         };
            StringBuilder builder = new StringBuilder(str);
            for (int i = 0; i < strArray.Length; i++)
            {
                input = builder.Replace(strArray[i], string.Empty).ToString();
            }
            return Regex.Replace(input, "@+", "@");
        }

        /// <summary>
        /// 过滤所有不安全的SQL字符串（适合单个字段）
        /// by:jianfangkk
        /// </summary>
        /// <param name="strchar">传入的字符串</param>
        /// <returns></returns>
        public static string FilteSQLStrAll(string strchar)
        {
            if (strchar != null && strchar != "")
            {
                //过滤特殊的字符
                // input = input.Replace("<", "");
                // input = input.Replace(">", "");
                //// input = input.Replace("*", "");
                // input = input.Replace("-", "");
                // input = input.Replace("?", "");
                // input = input.Replace(",", "");
                // input = input.Replace("/", "");
                // input = input.Replace(";", "");
                // input = input.Replace("*/", "");
                strchar = strchar.Replace("\r\n", "");


                //单引号替换成两个单引号
                strchar = strchar.Replace("'", "''");

                //半角封号替换为全角封号，防止多语句执行
                //strchar = strchar.Replace(";", "；");

                //半角括号替换为全角括号
                strchar = strchar.Replace("(", "（");
                strchar = strchar.Replace(")", "）");

                //过滤Javascript脚本
                strchar = Regex.Replace(strchar, @"<script[^>]*?>.*?</script>", "", RegexOptions.IgnoreCase);

                //过滤Html标记
                //strchar = Regex.Replace(strchar, @"<(.[^>]*)>", "", RegexOptions.IgnoreCase);
                //strchar = Regex.Replace(strchar, @"([\r\n])[\s]+", "", RegexOptions.IgnoreCase);
                //strchar = Regex.Replace(strchar, @"-->", "", RegexOptions.IgnoreCase);
                //strchar = Regex.Replace(strchar, @"<!--.*", "", RegexOptions.IgnoreCase);
                //strchar = Regex.Replace(strchar, @"&(quot|#34);", "\"", RegexOptions.IgnoreCase);
                //strchar = Regex.Replace(strchar, @"&(amp|#38);", "&", RegexOptions.IgnoreCase);
                //strchar = Regex.Replace(strchar, @"&(lt|#60);", "<", RegexOptions.IgnoreCase);
                //strchar = Regex.Replace(strchar, @"&(gt|#62);", ">", RegexOptions.IgnoreCase);
                //strchar = Regex.Replace(strchar, @"&(nbsp|#160);", " ", RegexOptions.IgnoreCase);
                //strchar = Regex.Replace(strchar, @"&(iexcl|#161);", "\xa1", RegexOptions.IgnoreCase);
                //strchar = Regex.Replace(strchar, @"&(cent|#162);", "\xa2", RegexOptions.IgnoreCase);
                //strchar = Regex.Replace(strchar, @"&(pound|#163);", "\xa3", RegexOptions.IgnoreCase);
                //strchar = Regex.Replace(strchar, @"&(copy|#169);", "\xa9", RegexOptions.IgnoreCase);
                //strchar = Regex.Replace(strchar, @"&#(\d+);", "", RegexOptions.IgnoreCase);
                //strchar = Regex.Replace(strchar, "xp_cmdshell", "", RegexOptions.IgnoreCase);

                //过滤数据库保留关键字
                strchar = Regex.Replace(strchar, "select ", "", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, "insert ", "", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, "delete from ", "", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, "count''", "", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, "drop table ", "", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, "truncate ", "", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, " asc", "", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, "mid ", "", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, "char ", "", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, "xp_cmdshell ", "", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, "exec master ", "", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, "net localgroup administrators", "", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, " and ", "", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, "net user ", "", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, " or ", "", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, " net ", "", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, "--", "", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, "delete ", "", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, "drop ", "", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, "script ", "", RegexOptions.IgnoreCase);
            }
            return strchar;
        }

        /// <summary>
        /// 过滤部分不安全的SQL字符串(适合整条SQL语句)
        /// by:jianfangkk
        /// </summary>
        /// <param name="strchar">传入的字符串</param>
        /// <returns></returns>
        public static string FilteSQLStr(string strchar)
        {
            if (strchar != null && strchar != "")
            {
                //过滤特殊的字符
                // input = input.Replace("<", "");
                // input = input.Replace(">", "");
                //// input = input.Replace("*", "");
                // input = input.Replace("-", "");
                // input = input.Replace("?", "");
                // input = input.Replace(",", "");
                // input = input.Replace("/", "");
                // input = input.Replace(";", "");
                // input = input.Replace("*/", "");
                //strchar = strchar.Replace("\r\n", "");

                //半角封号替换为全角封号，防止多语句执行
                //strchar = strchar.Replace(";", "；");

                /*过滤Html标记
                strchar = Regex.Replace(strchar, @"<(.[^>]*)>", "", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, @"([\r\n])[\s]+", "", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, @"-->", "", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, @"<!--.*", "", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, @"&(quot|#34);", "\"", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, @"&(amp|#38);", "&", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, @"&(lt|#60);", "<", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, @"&(gt|#62);", ">", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, @"&(nbsp|#160);", " ", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, @"&(iexcl|#161);", "\xa1", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, @"&(cent|#162);", "\xa2", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, @"&(pound|#163);", "\xa3", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, @"&(copy|#169);", "\xa9", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, @"&#(\d+);", "", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, "xp_cmdshell", "", RegexOptions.IgnoreCase);
                */

                //strchar = Regex.Replace(strchar, "select ", "", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, "insert ", "", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, "delete from ", "", RegexOptions.IgnoreCase);
                //strchar = Regex.Replace(strchar, "count''", "", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, "drop table ", "", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, "truncate ", "", RegexOptions.IgnoreCase);
                //strchar = Regex.Replace(strchar, "asc", "", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, "mid ", "", RegexOptions.IgnoreCase);
                //strchar = Regex.Replace(strchar, "char", "", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, "xp_cmdshell ", "", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, "exec master ", "", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, "net localgroup administrators", "", RegexOptions.IgnoreCase);
                //strchar = Regex.Replace(strchar, "and", "", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, "net user", "", RegexOptions.IgnoreCase);
                //strchar = Regex.Replace(strchar, "or", "", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, "net ", "", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, "--", "", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, "delete ", "", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, "drop ", "", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, "script ", "", RegexOptions.IgnoreCase);
            }
            return strchar;
        }

        /// <summary>
        /// 这里把And关闭了,因为And在strWhere查询串组合中是一直存在的"AND", "OR","USE",例如UserId  其中"SELECT", where中也用到过
        /// 关键字前面加上空格
        /// </summary>
        /// <param name="strchar"></param>
        /// <returns></returns>
        public static string FilterSqlKeyword(string strchar)
        {
            bool flag = false;
            if (string.IsNullOrEmpty(strchar))
            {
                return string.Empty;
            }
            strchar = strchar.ToUpperInvariant();
            string[] strArray = new string[] { 
            "UPDATE", "INSERT", "DELETE", "DECLARE", "@", "EXEC", "DBCC", "ALTER", "DROP", "CREATE", "BACKUP", "IF", "ELSE", "END", 
             "ADD", "SET", "OPEN", "CLOSE",  "BEGIN", "RETUN",  "EXISTS", "KILL"
         };
            for (int i = 0; i < strArray.Length; i++)
            {
                if (strchar.Contains(strArray[i] + " ") || strchar.Contains(" " + strArray[i] + " ") || strchar.Contains(" " + strArray[i]))
                {
                    strchar = strchar.Replace(strArray[i], string.Empty);
                    flag = true;
                }
            }
            if (flag)
            {
                return FilterSqlKeyword(strchar);
            }
            return strchar;
        }



        /// <summary>
        /// 过滤SQL主要关键词(极简)
        /// by:jianfangkk
        /// </summary>
        /// <param name="strchar">传入的字符串</param>
        /// <returns></returns>
        public static string FilterSqlKeySimple(string strchar)
        {
            if (strchar != null && strchar != "")
            {
                //单引号替换成空
                strchar = strchar.Replace("'", "");

                //过滤Javascript脚本
                strchar = Regex.Replace(strchar, @"<script[^>]*?>.*?</script>", "", RegexOptions.IgnoreCase);
                 
                //过滤数据库保留关键字
                strchar = Regex.Replace(strchar, "insert ", "", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, " and ", "", RegexOptions.IgnoreCase); 
                strchar = Regex.Replace(strchar, " or ", "", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, " net ", "", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, "--", "", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, "delete ", "", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, "drop ", "", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, "truncate ", "", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, "exec ", "", RegexOptions.IgnoreCase);
                strchar = Regex.Replace(strchar, "xp_cmdshell ", "", RegexOptions.IgnoreCase);
            }
            return strchar;
        }

        public static string GetArrayValue(int index, string[] field)
        {
            if ((field != null) && ((index >= 0) && (index < field.Length)))
            {
                return field[index];
            }
            return string.Empty;
        }

        public static string GetArrayValue(int index, Collection<string> field)
        {
            if ((index >= 0) && (index < field.Count))
            {
                return field[index];
            }
            return string.Empty;
        }

        public static string HtmlDecode(object value)
        {
            if (value == null)
            {
                return null;
            }
            return HtmlDecode(value.ToString());
        }

        public static string HtmlDecode(string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                value = value.Replace("<br>", "\n");
                value = value.Replace("<br/>", "\n");
                value = value.Replace("<br />", "\n");
                value = value.Replace("&gt;", ">");
                value = value.Replace("&lt;", "<");
                value = value.Replace("&nbsp;", " ");
                value = value.Replace("&#39;", "'");
                value = value.Replace("&quot;", "\"");
            }
            return value;
        }

        public static string HtmlEncode(object value)
        {
            if (value == null)
            {
                return null;
            }
            return HtmlEncode(value.ToString());
        }

        public static string HtmlEncode(string str)
        {
            if (!string.IsNullOrEmpty(str))
            {
                str = str.Replace("<", "&lt;");
                str = str.Replace(">", "&gt;");
                str = str.Replace(" ", "&nbsp;");
                str = str.Replace("'", "&#39;");
                str = str.Replace("\"", "&quot;");
                str = str.Replace("\r\n", "<br />");
                str = str.Replace("\n", "<br />");
            }
            return str;
        }

        public static string MakeFileRndName()
        {
            return (DateTime.Now.ToString("yyyyMMddHHmmss", CultureInfo.CurrentCulture) + MakeRandomString("0123456789", 4));
        }

        public static string MakeFolderName()
        {
            return DateTime.Now.ToString("yyyyMM", CultureInfo.CurrentCulture);
        }

        public static string MakeRandomString(int pwdlen)
        {
            return MakeRandomString("abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789_*", pwdlen);
        }

        public static string MakeRandomString(string pwdchars, int pwdlen)
        {
            StringBuilder builder = new StringBuilder();
            Random random = new Random();
            for (int i = 0; i < pwdlen; i++)
            {
                int num = random.Next(pwdchars.Length);
                builder.Append(pwdchars[num]);
            }
            return builder.ToString();
        }

        public static string PELabelDecode(string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                value = value.Replace("ζ#123;", "{");
                value = value.Replace("ζ#125;", "}");
            }
            return value;
        }

        public static string PELabelEncode(string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                value = value.Replace("{", "ζ#123;");
                value = value.Replace("}", "ζ#125;");
                value = value.Replace("ζ#123;PE.SiteConfig.uploaddir/ζ#125;", "{PE.SiteConfig.uploaddir/}");
                value = value.Replace("ζ#123;PE.SiteConfig.ApplicationPath/ζ#125;", "{PE.SiteConfig.ApplicationPath/}");
            }
            return value;
        }

        public static string RandomNum(int intlong)
        {
            Random random = new Random();
            StringBuilder builder = new StringBuilder(string.Empty);
            for (int i = 0; i < intlong; i++)
            {
                builder.Append(random.Next(10));
            }
            return builder.ToString();
        }

        public static string UrlEncode(object value)
        {
            if (value == null)
            {
                return null;
            }
            return UrlEncode(value.ToString());
        }

        public static string UrlEncode(string weburl)
        {
            if (string.IsNullOrEmpty(weburl))
            {
                return null;
            }
            return Regex.Replace(weburl, @"[^a-zA-Z0-9,-_\.]+", new MatchEvaluator(DataSecurity.UrlEncodeMatch));
        }

        public static string UrlEncode(string weburl, bool systemEncode)
        {
            if (string.IsNullOrEmpty(weburl))
            {
                return null;
            }
            if (systemEncode)
            {
                return HttpUtility.UrlEncode(weburl);
            }
            return UrlEncode(weburl);
        }

        private static string UrlEncodeMatch(Match match)
        {
            string str = match.ToString();
            if (str.Length < 1)
            {
                return str;
            }
            StringBuilder builder = new StringBuilder();
            foreach (char ch in str)
            {
                if (ch > '\x007f')
                {
                    builder.AppendFormat("%u{0:X4}", (int)ch);
                }
                else
                {
                    builder.AppendFormat("%{0:X2}", (int)ch);
                }
            }
            return builder.ToString();
        }

        public static string XmlEncode(string str)
        {
            if (!string.IsNullOrEmpty(str))
            {
                str = str.Replace("&", "&amp;");
                str = str.Replace("<", "&lt;");
                str = str.Replace(">", "&gt;");
                str = str.Replace("'", "&apos;");
                str = str.Replace("\"", "&quot;");
            }
            return str;
        }

    }
}
