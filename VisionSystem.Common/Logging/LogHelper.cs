using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using VisionSystem.Common.Helpers;

namespace VisionSystem.Common.Logging
{
    /// <summary>
    /// 简单日志工具类。
    /// 
    /// 作用：
    /// 把软件运行过程中的信息写入日志文件。
    /// 
    /// 日志文件默认保存到：
    /// 软件运行目录\Logs\yyyy-MM-dd.log
    /// 
    /// 注意：
    /// 这个日志工具是第一版简单版本。
    /// 后面项目复杂后，可以升级为 NLog、log4net 或 Serilog。
    /// </summary>
    public static class LogHelper
    {
        /// <summary>
        /// 文件写入锁。
        /// 
        /// 为什么要加锁？
        /// 因为后面多相机运行时，可能多个线程同时写日志。
        /// 如果不加锁，日志文件可能被同时写入导致异常或内容混乱。
        /// </summary>
        private static readonly object _lockObj = new object();

        /// <summary>
        /// 写入普通信息日志。
        /// </summary>
        /// <param name="message">日志内容</param>
        public static void Info(string message)
        {
            Write(LogLevel.Info, message, null);
        }

        /// <summary>
        /// 写入警告日志。
        /// </summary>
        /// <param name="message">日志内容</param>
        public static void Warn(string message)
        {
            Write(LogLevel.Warn, message, null);
        }

        /// <summary>
        /// 写入错误日志。
        /// </summary>
        /// <param name="message">日志内容</param>
        public static void Error(string message)
        {
            Write(LogLevel.Error, message, null);
        }

        /// <summary>
        /// 写入异常日志。
        /// </summary>
        /// <param name="message">日志说明</param>
        /// <param name="ex">异常对象</param>
        public static void Error(string message, Exception ex)
        {
            Write(LogLevel.Error, message, ex);
        }

        /// <summary>
        /// 写入调试日志。
        /// </summary>
        /// <param name="message">日志内容</param>
        public static void Debug(string message)
        {
            Write(LogLevel.Debug, message, null);
        }

        /// <summary>
        /// 核心写日志方法。
        /// </summary>
        /// <param name="level">日志等级</param>
        /// <param name="message">日志内容</param>
        /// <param name="ex">异常对象，可以为空</param>
        private static void Write(LogLevel level, string message, Exception ex)
        {
            try
            {
                // 获取日志目录
                string logDirectory = AppPathHelper.GetLogsDirectory();

                // 每天一个日志文件
                string logFileName = TimeHelper.GetDateString() + ".log";

                // 拼接日志完整路径
                string logFilePath = Path.Combine(logDirectory, logFileName);

                // 组装日志内容
                string logText = BuildLogText(level, message, ex);

                // 加锁，避免多线程同时写文件
                lock (_lockObj)
                {
                    File.AppendAllText(logFilePath, logText, Encoding.UTF8);
                }
            }
            catch
            {
                // 日志系统不能影响主程序运行。
                // 所以这里即使写日志失败，也不往外抛异常。
            }
        }

        /// <summary>
        /// 组装日志文本。
        /// </summary>
        /// <param name="level">日志等级</param>
        /// <param name="message">日志内容</param>
        /// <param name="ex">异常对象，可以为空</param>
        /// <returns>格式化后的日志文本</returns>
        private static string BuildLogText(LogLevel level, string message, Exception ex)
        {
            StringBuilder sb = new StringBuilder();

            // 日志格式：
            // [2026-04-28 15:30:25.123] [Info] 软件启动成功
            sb.Append("[");
            sb.Append(TimeHelper.GetDateTimeString());
            sb.Append("] ");

            sb.Append("[");
            sb.Append(level.ToString());
            sb.Append("] ");

            sb.Append(message);
            sb.AppendLine();

            // 如果有异常，把异常详细信息也写进去
            if (ex != null)
            {
                sb.AppendLine("异常类型：" + ex.GetType().FullName);
                sb.AppendLine("异常信息：" + ex.Message);
                sb.AppendLine("异常堆栈：" + ex.StackTrace);
            }

            return sb.ToString();
        }
    }
}
