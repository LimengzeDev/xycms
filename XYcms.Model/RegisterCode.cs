using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace XYcms.Model
{
    public class RegisterCode
    {
        public string Domain { get; set; }
        public DateTime ExpireTime { get; set; }
        public int PromptDays { get; set; }
        public int ExpireDo { get; set; }
        public string ExpireContent { get; set; }
        public string PromptContent { get; set; }
    }
}
