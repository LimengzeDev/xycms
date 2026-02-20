using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace XYcms.Common
{    /// <summary>
    /// MD5加密类。
    /// by KK
    /// </summary>
    public class MD5Encrypt
    {
        /// <summary>
        /// 构造方法
        /// </summary>
        public MD5Encrypt()
        {
        }

        #region md5 32位加密
        /// <summary>
        /// md5 32位加密
        /// </summary>
        /// <param name="original">明文</param>
        /// <returns>密文</returns>
        public static string MD5_32(string original)
        {
            return System.Web.Security.FormsAuthentication.HashPasswordForStoringInConfigFile(original, "MD5").ToLower();
        }
        #endregion

        #region md5 16位加密
        /// <summary>
        /// md5 16位加密
        /// </summary>
        /// <param name="original">明文</param>
        /// <returns>密文</returns>
        public static string MD5_16(string original)
        {
            return MD5_32(original).Substring(8, 16);
        }
        #endregion
    }
}
