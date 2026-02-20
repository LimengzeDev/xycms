using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XYcms.Model
{
    public class auth_module_menu
    {
        /// <summary>
        /// 节点唯一索引值，用于对指定节点进行各类操作
        /// </summary>
        public string id { get; set; }

        /// <summary>
        /// 父级Id
        /// </summary>
        public string parentId { get; set; }

        /// <summary>
        /// 深度
        /// </summary>
        public int depth { get; set; }

        /// <summary>
        /// 节点标题
        /// </summary>
        public string title { get; set; }

        /// <summary>
        /// 站点ID
        /// </summary>
        public int site_id { get; set; }

        /// <summary>
        /// 频道ID
        /// </summary>
        public int channel_id { get; set; }

        /// <summary>
        /// 字体图标：layui-icon layui-icon-face-smile
        /// </summary>
        public string icon { get; set; }

        /// <summary>
        /// 类型：0目录 1菜单
        /// </summary>
        public int type { get; set; }

        /// <summary>
        /// 点击节点弹出新窗口对应的 url
        /// </summary>
        public string href { get; set; }

        /// <summary>
        /// 打开方式
        /// </summary>
        public string openType { get; set; } = "_iframe";

        /// <summary>
        /// 子节点。属性选项同父节点
        /// </summary>
        public List<auth_module_menu> children { get; set; }
    }
}
