using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VisionSystem.Core.Enums
{
    /// <summary>
    /// 检测结果枚举
    /// 注意：
    /// OK / NG 是产品检测结果。
    /// Error 是检测过程中发生程序异常。
    /// None 表示还没有检测。
    /// </summary>
    /// 
    public enum InspectResult
    {
        /// <summary>
        /// 还没有检测
        /// </summary>
        None = 0,
        /// <summary>
        /// 检测结果为OK
        /// </summary>
        OK = 1,
        /// <summary>
        /// 检测结果为NG
        /// </summary>
        NG = 2,
        /// <summary>
        /// 检测过程中发生程序异常
        /// </summary>
        Error = 3,
    }


    
}
