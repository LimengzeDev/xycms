using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XYcms.Model
{
    public class auth_module_tree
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
        /// 节点字段名
        /// </summary>
        public string field { get; set; }

        /// <summary>
        /// 点击节点弹出新窗口对应的 url。需开启 isJump 基础属性才有效。
        /// </summary>
        public string href { get; set; }

        /// <summary>
        /// 节点是否初始展开
        /// </summary>
        public bool spread { get; set; } = false;

        /// <summary>
        /// 节点选中方式：0-未选中，1-选中，2-半选。
        /// </summary>
        public string checkArr { get; set; } = "0";

        ///// <summary>
        ///// 节点是否初始展开
        ///// </summary>
        //[JsonProperty(propertyName: "checked")]
        //public bool Checked { get; set; } = false;


        /// <summary>
        /// 节点是否禁用
        /// </summary>
        public bool disabled { get; set; } = false;

        /// <summary>
        /// 子节点。支持设定属性选项同父节点
        /// </summary>
        public List<auth_module_tree> children { get; set; }
    }

    public class auth_module_tree_CheckArr
    {
        string type { get; set; } = "0";

        //[JsonProperty(propertyName: "checked")]
        string Checked { get; set; } = "0";
    }
}
