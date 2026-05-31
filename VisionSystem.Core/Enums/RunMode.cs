using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VisionSystem.Core.Enums
{
    /// <summary>
    /// 软件运行模式枚举
    /// 作用：
    /// 控制视觉软件当前是手动运行、自动运行，还是由 触发运行。
    /// </summary>
    /// 
    public enum RunMode
    {
        /// <summary>
        /// 手动运行
        /// </summary>
        Manual = 0,
        /// <summary>
        /// 自动运行
        /// </summary>
        Auto = 1,
        /// <summary>
        /// 触发运行
        /// </summary>
        PlcTrigger = 2,
    }




    
}
