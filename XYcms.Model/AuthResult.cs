using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace XYcms.Model
{
    public class AuthResult
    {
        public string status { get; set; }
        public string msg { get; set; }
        public DateTime NextAuthTime { get; set; }
        public int IsExpire { get; set; }
        public int IsPrompt { get; set; }
        public int ExpireDo { get; set; }
        public string ExpireContent { get; set; }
        public string PromptContent { get; set; }
        public string Remarks { get; set; }
    }
}
