using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XYcms.Common
{

    /// <summary>
    /// 简易结果集
    /// </summary>
    public class DataResult
    {
        public int code { get; set; }
        public string msg { get; set; }
        public object data { get; set; }
        public int count { get; set; }
        public string name { get; set; } = "";
    }

    /// <summary>
    /// 丰富结果集
    /// </summary>
    public class DataResultMore : DataResult
    {
        public object data1 { get; set; }
        public object data2 { get; set; }
        public object data3 { get; set; }
        public object data4 { get; set; }
        public int recordCount { get; set; }
        public int pageCount { get; set; }
    }
}
