using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VisionSystem.Common.Logging
{

    /// <summary>
    /// 日志等级枚举。
    /// 
    /// 作用：
    /// 区分日志的重要程度。
    /// </summary>
    public enum LogLevel
    {
        /// <summary>
        /// 普通信息。
        /// 例如：软件启动、配置加载成功。
        /// </summary>
        Info = 0,

        /// <summary>
        /// 警告信息。
        /// 例如：某个参数为空，但程序还能继续运行。
        /// </summary>
        Warn = 1,

        /// <summary>
        /// 错误信息。
        /// 例如：相机连接失败、算法执行异常。
        /// </summary>
        Error = 2,

        /// <summary>
        /// 调试信息。
        /// 例如：某些开发阶段临时输出的数据。
        /// </summary>
        Debug = 3
    }
}
