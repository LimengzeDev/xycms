using System;
using System.Collections.Generic;
using System.Text;

namespace XYcms.Common
{
    public class XYEnums
    {
        /// <summary>
        /// 统一管理操作枚举
        /// </summary>
        public enum ActionEnum
        {
            /// <summary>
            /// 所有
            /// </summary>
            All,
            /// <summary>
            /// 显示
            /// </summary>
            Show,
            /// <summary>
            /// 查看
            /// </summary>
            View,
            /// <summary>
            /// 详情
            /// </summary>
            Detail,
            /// <summary>
            /// 添加
            /// </summary>
            Add,
            /// <summary>
            /// 修改
            /// </summary>
            Edit,
            /// <summary>
            /// 删除
            /// </summary>
            Delete,
            /// <summary>
            /// 审核
            /// </summary>
            Audit,
            /// <summary>
            /// 回复
            /// </summary>
            Reply,
            /// <summary>
            /// 确认
            /// </summary>
            Confirm,
            /// <summary>
            /// 取消
            /// </summary>
            Cancel,
            /// <summary>
            /// 作废
            /// </summary>
            Invalid,
            /// <summary>
            /// 生成
            /// </summary>
            Build,
            /// <summary>
            /// 安装
            /// </summary>
            Instal,
            /// <summary>
            /// 卸载
            /// </summary>
            UnLoad,
            /// <summary>
            /// 更新
            /// </summary>
            Update,
            /// <summary>
            /// 登录
            /// </summary>
            Login,
            /// <summary>
            /// 退出登录
            /// </summary>
            Logout,
            /// <summary>
            /// 备份
            /// </summary>
            Back,
            /// <summary>
            /// 还原
            /// </summary>
            Restore,
            /// <summary>
            /// 替换
            /// </summary>
            Replace,
            /// <summary>
            /// 复制
            /// </summary>
            Copy,
            /// <summary>
            /// 上移
            /// </summary>
            MoveUp,
            /// <summary>
            /// 下移
            /// </summary>
            MoveDown,
            /// <summary>
            /// 栏目权限
            /// </summary>
            ColumnAuth
        }


        #region 返回操作枚举===========================
        public static string GetActionTypeTxt(string action_name)
        {
            string result = "";
            switch (action_name)
            {
                case "All":
                    result = "所有";
                    break;
                case "Show":
                    result = "显示";
                    break;
                case "View":
                    result = "查看";
                    break;
                case "Detail":
                    result = "详情";
                    break;
                case "Add":
                    result = "添加";
                    break;
                case "Edit":
                    result = "修改";
                    break;
                case "Delete":
                    result = "删除";
                    break;
                case "Audit":
                    result = "审核";
                    break;
                case "Reply":
                    result = "回复";
                    break;
                case "Confirm":
                    result = "确认";
                    break;
                case "Cancel":
                    result = "取消";
                    break;
                case "Invalid":
                    result = "作废";
                    break;
                case "Build":
                    result = "生成";
                    break;
                case "Instal":
                    result = "安装";
                    break;
                case "UnLoad":
                    result = "卸载";
                    break;
                case "Update":
                    result = "更新";
                    break;
                case "Login":
                    result = "登录";
                    break;
                case "Logout":
                    result = "退出登录";
                    break;
                case "Back":
                    result = "备份";
                    break;
                case "Restore":
                    result = "还原";
                    break;
                case "Replace":
                    result = "替换";
                    break;
                case "Copy":
                    result = "复制";
                    break;
                case "MoveUp":
                    result = "上移";
                    break;
                case "MoveDown":
                    result = "下移";
                    break;
                case "ColumnAuth":
                    result = "栏目权限";
                    break; 
            }
            return result;
        }
        #endregion

        /// <summary>
        /// 系统导航菜单类别枚举
        /// </summary>
        public enum NavigationEnum
        {
            /// <summary>
            /// 系统后台菜单
            /// </summary>
            System,
            /// <summary>
            /// 会员中心导航
            /// </summary>
            Users,
            /// <summary>
            /// 网站主导航
            /// </summary>
            WebSite
        }

        /// <summary>
        /// 用户生成码枚举
        /// </summary>
        public enum CodeEnum
        {
            /// <summary>
            /// 注册验证
            /// </summary>
            RegVerify,
            /// <summary>
            /// 邀请注册
            /// </summary>
            Register,
            /// <summary>
            /// 取回密码
            /// </summary>
            Password
        }

        /// <summary>
        /// 金额类型枚举
        /// </summary>
        public enum AmountTypeEnum
        {
            /// <summary>
            /// 系统赠送
            /// </summary>
            SysGive,
            /// <summary>
            /// 在线充值
            /// </summary>
            Recharge,
            /// <summary>
            /// 用户消费
            /// </summary>
            Consumption,
            /// <summary>
            /// 购买商品
            /// </summary>
            BuyGoods,
            /// <summary>
            /// 积分兑换
            /// </summary>
            Convert
        }
    }
}
