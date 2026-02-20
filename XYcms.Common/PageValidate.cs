using System;
using System.Text;
using System.Web;
using System.Web.UI.WebControls;
using System.Text.RegularExpressions;
using System.Globalization;

namespace XYcms.Common
{
	/// <summary>
	/// 页面数据校验类
	/// 李天平
	/// 2004.8
	/// </summary>
	public class PageValidate
	{
		private static Regex RegNumber = new Regex("^[0-9]+$");
		private static Regex RegNumberSign = new Regex("^[+-]?[0-9]+$");
		private static Regex RegDecimal = new Regex("^[0-9]+[.]?[0-9]+$");
		private static Regex RegDecimalSign = new Regex("^[+-]?[0-9]+[.]?[0-9]+$"); //等价于^[+-]?\d+[.]?\d+$
		private static Regex RegEmail = new Regex("^[\\w-]+@[\\w-]+\\.(com|net|org|edu|mil|tv|biz|info)$");//w 英文字母或数字的字符串，和 [a-zA-Z0-9] 语法一样 
		private static Regex RegCHZN = new Regex("[\u4e00-\u9fa5]");
        private static Regex RegDateTime1 = new Regex(@"[0-9]{4}\-[0-9]{1,2}\-[0-9]{1,2} [0-9]{2}\:[0-9]{2}\:[0-9]{2}");
        private static Regex RegDateTime2 = new Regex(@"^((((1[6-9]|[2-9]\d)\d{2})-(0?[13578]|1[02])-(0?[1-9]|[12]\d|3[01]))|(((1[6-9]|[2-9]\d)\d{2})-(0?[13456789]|1[012])-(0?[1-9]|[12]\d|30))|(((1[6-9]|[2-9]\d)\d{2})-0?2-(0?[1-9]|1\d|2[0-8]))|(((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))-0?2-29-))$");//判断日期类型是否为YYYY-MM-DD格式的类型
        private static Regex RegDateTime3 = new Regex(@"=/^((20|21|22|23|[0-1]\d)\:[0-5][0-9])(\:[0-5][0-9])?$/");//判断日期类型是否为hh:mm:ss格式的类型 

		public PageValidate()
		{
		}


		#region 数字字符串检查		
		
		/// <summary>
		/// 检查Request查询字符串的键值，是否是数字，最大长度限制
		/// </summary>
		/// <param name="req">Request</param>
		/// <param name="inputKey">Request的键值</param>
		/// <param name="maxLen">最大长度</param>
		/// <returns>返回Request查询字符串</returns>
		public static string FetchInputDigit(HttpRequest req, string inputKey, int maxLen)
		{
			string retVal = string.Empty;
			if(inputKey != null && inputKey != string.Empty)
			{
				retVal = req.QueryString[inputKey];
				if(null == retVal)
					retVal = req.Form[inputKey];
				if(null != retVal)
				{
					retVal = SqlText(retVal, maxLen);
					if(!IsNumber(retVal))
						retVal = string.Empty;
				}
			}
			if(retVal == null)
				retVal = string.Empty;
			return retVal;
		}		
		/// <summary>
		/// 是否数字字符串
		/// </summary>
		/// <param name="inputData">输入字符串</param>
		/// <returns></returns>
		public static bool IsNumber(string inputData)
		{
			Match m = RegNumber.Match(inputData);
			return m.Success;
		}
        /// <summary>
        /// 是否日期型
        /// </summary>
        /// <param name="inputData"></param>
        /// <returns></returns>
        public static bool IsDateTime(string inputData)
        {
            if (RegDateTime1.Match(inputData).Success)
                return true;
            else if (RegDateTime2.Match(inputData).Success)
                return true;
            else if (RegDateTime3.Match(inputData).Success)
                return true;
            else
                return false;

        }
		/// <summary>
		/// 是否数字字符串 可带正负号
		/// </summary>
		/// <param name="inputData">输入字符串</param>
		/// <returns></returns>
		public static bool IsNumberSign(string inputData)
		{
			Match m = RegNumberSign.Match(inputData);
			return m.Success;
		}		
		/// <summary>
		/// 是否是浮点数
		/// </summary>
		/// <param name="inputData">输入字符串</param>
		/// <returns></returns>
		public static bool IsDecimal(string inputData)
		{
			Match m = RegDecimal.Match(inputData);
			return m.Success;
		}		
		/// <summary>
		/// 是否是浮点数 可带正负号
		/// </summary>
		/// <param name="inputData">输入字符串</param>
		/// <returns></returns>
		public static bool IsDecimalSign(string inputData)
		{
			Match m = RegDecimalSign.Match(inputData);
			return m.Success;
		}		

		#endregion

		#region 中文检测

		/// <summary>
		/// 检测是否有中文字符
		/// </summary>
		/// <param name="inputData"></param>
		/// <returns></returns>
		public static bool IsHasCHZN(string inputData)
		{
			Match m = RegCHZN.Match(inputData);
			return m.Success;
		}	

		#endregion

		#region 邮件地址
		/// <summary>
		/// 是否是浮点数 可带正负号
		/// </summary>
		/// <param name="inputData">输入字符串</param>
		/// <returns></returns>
		public static bool IsEmail(string inputData)
		{
			Match m = RegEmail.Match(inputData);
			return m.Success;
		}		

		#endregion

		#region 其他

		/// <summary>
		/// 检查字符串最大长度，返回指定长度的串
		/// </summary>
		/// <param name="sqlInput">输入字符串</param>
		/// <param name="maxLength">最大长度</param>
		/// <returns></returns>			
		public static string SqlText(string sqlInput, int maxLength)
		{			
			if(sqlInput != null && sqlInput != string.Empty)
			{
				sqlInput = sqlInput.Trim();							
				if(sqlInput.Length > maxLength)//按最大长度截取字符串
					sqlInput = sqlInput.Substring(0, maxLength);
			}
			return sqlInput;
		}		
		/// <summary>
		/// 字符串编码
		/// </summary>
		/// <param name="inputData"></param>
		/// <returns></returns>
		public static string HtmlEncode(string inputData)
		{
			return HttpUtility.HtmlEncode(inputData);
		}
		/// <summary>
		/// 设置Label显示Encode的字符串
		/// </summary>
		/// <param name="lbl"></param>
		/// <param name="txtInput"></param>
		public static void SetLabel(Label lbl, string txtInput)
		{
			lbl.Text = HtmlEncode(txtInput);
		}
		public static void SetLabel(Label lbl, object inputObj)
		{
			SetLabel(lbl, inputObj.ToString());
		}		
		//字符串清理
		public static string InputText(string inputString, int maxLength) 
		{			
			StringBuilder retVal = new StringBuilder();

			// 检查是否为空
			if ((inputString != null) && (inputString != String.Empty)) 
			{
				inputString = inputString.Trim();
				
				//检查长度
				if (inputString.Length > maxLength)
					inputString = inputString.Substring(0, maxLength);
				
				//替换危险字符
				for (int i = 0; i < inputString.Length; i++) 
				{
					switch (inputString[i]) 
					{
						case '"':
							retVal.Append("&quot;");
							break;
						case '<':
							retVal.Append("&lt;");
							break;
						case '>':
							retVal.Append("&gt;");
							break;
						default:
							retVal.Append(inputString[i]);
							break;
					}
				}				
				retVal.Replace("'", " ");// 替换单引号
			}
			return retVal.ToString();
			
		}
		/// <summary>
		/// 转换成 HTML code
		/// </summary>
		/// <param name="str">string</param>
		/// <returns>string</returns>
		public static string Encode(string str)
		{			
			str = str.Replace("&","&amp;");
			str = str.Replace("'","''");
			str = str.Replace("\"","&quot;");
			str = str.Replace(" ","&nbsp;");
			str = str.Replace("<","&lt;");
			str = str.Replace(">","&gt;");
			str = str.Replace("\n","<br>");
			return str;
		}
		/// <summary>
		///解析html成 普通文本
		/// </summary>
		/// <param name="str">string</param>
		/// <returns>string</returns>
		public static string Decode(string str)
		{			
			str = str.Replace("<br>","\n");
			str = str.Replace("&gt;",">");
			str = str.Replace("&lt;","<");
			str = str.Replace("&nbsp;"," ");
			str = str.Replace("&quot;","\"");
			return str;
		}
        // 利用正则表达式去掉"<"和">"之间的内容

        public static string RemoveHtmlTag(string strHtml)
        {
            Regex regex = new Regex("<.+?>", RegexOptions.IgnoreCase);
            string strOutput = regex.Replace(strHtml, "");
            return strOutput;
        }
		#endregion
        #region 身份证号1
  /// <summary>
        /// 检查身份证号码是否合法(本类只适合18位长度的身份证号码)
        /// </summary>
        /// <param name="strIdNumber">要检查的身份证号码</param>
        /// <param name="intIdNumberLength">身份证号码的长度</param>
        /// <returns>True/False</returns>
        public bool CheckIdNumber(string strIdNumber,int intIdNumberLength)
        {
            bool Legal;

            ///对身份证号码的长度进行检查
            if (intIdNumberLength < 18 || intIdNumberLength > 18)
            {
                Legal = false;
            }
            else
            {

                ///用于确保身份证的前17位均为数字
                if (!Regex.IsMatch(strIdNumber.Substring(0, 16), @"^-?\d+$"))
                {
                    Legal = false;
                }
                else
                {

                    ///算出身份证号码的校验码
                    int SUM = 0;

                    ///固定的数字
                    int[] WI = { 7, 9, 10, 5, 8, 4, 2, 1, 6, 3, 7, 9, 10, 5, 8, 4, 2 };
                    for (int i = 0; i < intIdNumberLength-1; i++)
                    {
                        SUM += Convert.ToInt32(strIdNumber.Substring(i, 1)) * WI[i];
                    }
                    string Flag = "";
                    switch (SUM % 11)
                    {
                        case 0:
                            Flag = "1";
                            break;
                        case 1:
                            Flag = "0";
                            break;
                        case 2:
                            Flag = "X";
                            break;
                        case 3:
                            Flag = "9";
                            break;
                        case 4:
                            Flag = "8";
                            break;
                        case 5:
                            Flag = "7";
                            break;
                        case 6:
                            Flag = "6";
                            break;
                        case 7:
                            Flag = "5";
                            break;
                        case 8:
                            Flag = "4";
                            break;
                        case 9:
                            Flag = "3";
                            break;
                        case 10:
                            Flag = "2";
                            break;
                    }

                    ///将算出的校验码与身份证最后一位进行对比，相等则为合法，不等则为非法
                    if (Flag == strIdNumber.Substring(17, 1))
                    {
                        Legal = true;
                    }
                    else
                    {
                        Legal = false;
                    }
                }
            }
            return Legal;
        }       
        #endregion
        #region 身份证2
        public static bool CheckIDCard(string Id)
        {

	        if (Id.Length == 18)

	        {

		        bool check = CheckIDCard18(Id);

		        return check;

	        } else if (Id.Length == 15)

	        {

		        bool check = CheckIDCard15(Id);

		        return check;

	        } else

	        {

		        return false;

	        }

        }



        private static bool CheckIDCard18(string Id)

        {

	        long n = 0;

	        if (long.TryParse(Id.Remove(17), out n) == false || n < Math.Pow(10, 16) || long.TryParse(Id.Replace('x', '0').Replace('X', '0'), out n) == false)

	        {

		        return false; //数字验证

	        }

	        string address = "11x22x35x44x53x12x23x36x45x54x13x31x37x46x61x14x32x41x50x62x15x33x42x51x63x21x34x43x52x64x65x71x81x82x91";

	        if (address.IndexOf(Id.Remove(2)) == -1)

	        {

		        return false; //省份验证

	        }

	        string birth = Id.Substring(6, 8).Insert(6, "-").Insert(4, "-");

	        DateTime time = new DateTime();

	        if (DateTime.TryParse(birth, out time) == false)

	        {

		        return false; //生日验证

	        }

	        string[] arrVarifyCode = ("1,0,x,9,8,7,6,5,4,3,2").Split(',');

	        string[] Wi = ("7,9,10,5,8,4,2,1,6,3,7,9,10,5,8,4,2").Split(',');

	        char[] Ai = Id.Remove(17).ToCharArray();

	        int sum = 0;

	        for (int i = 0; i < 17; i++)

	        {

		        sum += int.Parse(Wi[i]) * int.Parse(Ai[i].ToString());

	        }

	        int y = -1;

	        Math.DivRem(sum, 11, out y);

	        if (arrVarifyCode[y] != Id.Substring(17, 1).ToLower())

	        {

		        return false; //校验码验证

	        }

	        return true; //符合GB11643-1999标准

        }



        private static bool CheckIDCard15(string Id)

        {

	        long n = 0;

	        if (long.TryParse(Id, out n) == false || n < Math.Pow(10, 14))

	        {

		        return false; //数字验证

	        }

	        string address = "11x22x35x44x53x12x23x36x45x54x13x31x37x46x61x14x32x41x50x62x15x33x42x51x63x21x34x43x52x64x65x71x81x82x91";

	        if (address.IndexOf(Id.Remove(2)) == -1)

	        {

		        return false; //省份验证

	        }

	        string birth = Id.Substring(6, 6).Insert(4, "-").Insert(2, "-");

	        DateTime time = new DateTime();

	        if (DateTime.TryParse(birth, out time) == false)

	        {

		        return false; //生日验证

	        }

	        return true; //符合15位身份证标准

        }
        #endregion


        public static string SafeLongFilter(string text, long defaultValue, char split = ',')
        {
            if (text.Trim().Length < 1)
                return defaultValue.ToString(CultureInfo.InvariantCulture);
            string[] tmpSplit = text.Split(new[] { split }, StringSplitOptions.RemoveEmptyEntries);
            if (tmpSplit.Length < 1)
                return defaultValue.ToString(CultureInfo.InvariantCulture);

            long tmp;
            for (int i = 0; i < tmpSplit.Length; i++)
            {
                if (long.TryParse(tmpSplit[i], out tmp))
                    tmpSplit[i] = tmp.ToString(CultureInfo.InvariantCulture);
                else
                    tmpSplit[i] = defaultValue.ToString(CultureInfo.InvariantCulture);
            }
            return string.Join(split.ToString(CultureInfo.InvariantCulture), tmpSplit);
        }

        /// <summary>
        /// 验证手机号码
        /// </summary>
        /// <param name="MobilePhone"></param>
        /// <returns></returns>
        public static bool IsMobilePhone(object MobilePhone)
        {
            if (MobilePhone!=null&&MobilePhone.ToString()!="")
            {
                return Regex.IsMatch(MobilePhone.ToString().Trim(), @"^[1][358][0-9]{9}$");
            }
            return false;
        }
	}
}
