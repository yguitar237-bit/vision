using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VisionSystem.Common.Helpers
{
    /// <summary>
    /// 时间工具类。
    /// 
    /// 作用：
    /// 统一生成时间字符串。
    /// 
    /// 后面保存图片、保存日志、保存结果时都会用到。
    /// </summary>
    public static class TimeHelper
    {
        /// <summary>
        /// 获取当前日期字符串。
        /// 常用于创建每天一个文件夹。
        /// 
        /// 例如：
        /// 2026-04-28
        /// </summary>
        public static string GetDateString()
        {
            return DateTime.Now.ToString("yyyy-MM-dd");
        }

        /// <summary>
        /// 获取当前日期时间字符串。
        /// 常用于显示日志时间。
        /// 
        /// 例如：
        /// 2026-04-28 15:30:25.123
        /// </summary>
        public static string GetDateTimeString()
        {
            return DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
        }

        /// <summary>
        /// 获取适合作为文件名的时间字符串。
        /// 
        /// 注意：
        /// 文件名里面不能包含冒号，所以这里不用 HH:mm:ss。
        /// 
        /// 例如：
        /// 20260428_153025_123
        /// </summary>
        public static string GetFileTimeString()
        {
            return DateTime.Now.ToString("yyyyMMdd_HHmmss_fff");
        }
    }
}
