using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VisionSystem.Core.Enums
{
    /// <summary>
    /// 相机品牌枚举
    /// 
    /// 作用：
    /// 后面创建相机对象时，根据相机品牌创建不同的相机对象
    /// 例如：
    /// fake：模拟相机
    /// Hikvision ：海康相机
    /// Daheng    ：大恒相机
    /// Basler    ：巴斯勒相机
    /// 
    /// 
    /// </summary>
    /// 
    public enum CameraBrand
    {
        /// <summary>
        /// 模拟相机
        /// </summary>
        Fake = 0,
        /// <summary>
        /// 海康相机
        /// </summary>
        Hikvision = 1,
        /// <summary>
        /// 大恒相机
        /// </summary>
        Daheng = 2,
        /// <summary>
        /// 巴斯勒相机
        /// </summary>
        Basler = 3,
    }


   
}
