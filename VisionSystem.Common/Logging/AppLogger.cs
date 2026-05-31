using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


using System.IO;


namespace VisionSystem.Common.Logging
{
    /// <summary>
    /// 日志等级。
    /// </summary>
    public enum VisionLogLevel
    {
        Info = 0,
        Warn = 1,
        Error = 2,
        Debug = 3
    }

    /// <summary>
    /// 日志事件参数。
    /// 
    /// 作用：
    /// AppLogger 写日志时，通过事件通知 WinForms 界面刷新日志列表。
    /// </summary>
    public class VisionLogEventArgs : EventArgs
    {
        /// <summary>
        /// 日志时间。
        /// </summary>
        public DateTime Time { get; set; }

        /// <summary>
        /// 日志等级。
        /// </summary>
        public VisionLogLevel Level { get; set; }

        /// <summary>
        /// 日志来源。
        /// 例如：CameraRuntime、VisionFlow、ImageSave。
        /// </summary>
        public string Source { get; set; }

        /// <summary>
        /// 日志内容。
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// 异常信息。
        /// </summary>
        public string ExceptionText { get; set; }
    }

    /// <summary>
    /// 软件全局日志类。
    /// 
    /// 作用：
    /// 1. 向界面输出日志
    /// 2. 向本地 Logs 文件夹写入 txt 日志
    /// 3. 任何项目都可以调用
    /// </summary>
    public static class AppLogger
    {
        /// <summary>
        /// 日志写入锁。
        /// 防止多线程同时写文件冲突。
        /// </summary>
        private static readonly object _lockObj = new object();

        /// <summary>
        /// 日志事件。
        /// WinForms 界面可以订阅这个事件，把日志显示到界面。
        /// </summary>
        public static event EventHandler<VisionLogEventArgs> LogReceived;

        /// <summary>
        /// 是否写入本地文件。
        /// </summary>
        public static bool EnableFileLog { get; set; } = true;

        /// <summary>
        /// 写 Info 日志。
        /// </summary>
        public static void Info(string source, string message)
        {
            Write(VisionLogLevel.Info, source, message, null);
        }

        /// <summary>
        /// 写 Warn 日志。
        /// </summary>
        public static void Warn(string source, string message)
        {
            Write(VisionLogLevel.Warn, source, message, null);
        }

        /// <summary>
        /// 写 Debug 日志。
        /// </summary>
        public static void Debug(string source, string message)
        {
            Write(VisionLogLevel.Debug, source, message, null);
        }

        /// <summary>
        /// 写 Error 日志。
        /// </summary>
        public static void Error(string source, string message, Exception ex)
        {
            Write(VisionLogLevel.Error, source, message, ex);
        }

        /// <summary>
        /// 写日志核心方法。
        /// </summary>
        private static void Write(
            VisionLogLevel level,
            string source,
            string message,
            Exception ex)
        {
            VisionLogEventArgs args = new VisionLogEventArgs();

            args.Time = DateTime.Now;
            args.Level = level;
            args.Source = string.IsNullOrWhiteSpace(source) ? "System" : source;
            args.Message = message ?? string.Empty;
            args.ExceptionText = ex == null ? string.Empty : ex.ToString();

            // 1. 通知界面
            EventHandler<VisionLogEventArgs> handler = LogReceived;

            if (handler != null)
            {
                handler(null, args);
            }

            // 2. 写入文件
            if (EnableFileLog)
            {
                WriteToFile(args);
            }
        }

        /// <summary>
        /// 写入本地日志文件。
        /// </summary>
        private static void WriteToFile(VisionLogEventArgs args)
        {
            try
            {
                string logDirectory = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "Logs");

                if (!Directory.Exists(logDirectory))
                {
                    Directory.CreateDirectory(logDirectory);
                }

                string logFile = Path.Combine(
                    logDirectory,
                    DateTime.Now.ToString("yyyy-MM-dd") + ".log");

                StringBuilder sb = new StringBuilder();

                sb.Append(args.Time.ToString("yyyy-MM-dd HH:mm:ss.fff"));
                sb.Append(" [");
                sb.Append(args.Level);
                sb.Append("] ");
                sb.Append("[");
                sb.Append(args.Source);
                sb.Append("] ");
                sb.Append(args.Message);

                if (!string.IsNullOrWhiteSpace(args.ExceptionText))
                {
                    sb.Append(" ");
                    sb.Append(args.ExceptionText.Replace(Environment.NewLine, " "));
                }

                sb.AppendLine();

                lock (_lockObj)
                {
                    File.AppendAllText(logFile, sb.ToString(), Encoding.UTF8);
                }
            }
            catch
            {
                // 日志写文件失败不能影响主程序运行
            }
        }
    }
}