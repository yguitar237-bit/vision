using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VisionSystem.Core.Enums;

namespace VisionSystem.Core.Configs
{
    /// <summary>
    /// 相机配置类。
    /// 
    /// 作用：
    /// 保存一台相机的基础参数。
    /// 后面软件启动时，会从 JSON 配置文件读取这些参数。
    /// </summary>
    public class CameraConfig
    {
        /// <summary>
        /// 相机 ID。
        /// 软件内部用来区分不同相机。
        /// 例如：CAM001、CAM002。
        /// </summary>
        public string CameraId { get; set; }

        /// <summary>
        /// 相机名称。
        /// 用于界面显示。
        /// 例如：上相机、下相机。
        /// </summary>
        public string CameraName { get; set; }

        /// <summary>
        /// 相机品牌。
        /// Fake 表示模拟相机。
        /// Hikvision 表示海康相机。
        /// </summary>
        public CameraBrand Brand { get; set; } = CameraBrand.Fake;

        /// <summary>
        /// 相机序列号。
        /// USB 相机或者 GigE 相机通常都有序列号。
        /// </summary>
        public string SerialNumber { get; set; }

        /// <summary>
        /// 相机 IP 地址。
        /// 网口相机常用。
        /// 如果是 USB 相机，可以为空。
        /// </summary>
        public string IpAddress { get; set; }

        /// <summary>
        /// 曝光时间。
        /// 单位通常是微秒，具体以相机 SDK 为准。
        /// </summary>
        public double ExposureTime { get; set; } = 5000;

        /// <summary>
        /// 增益。
        /// </summary>
        public double Gain { get; set; } = 1.0;

        /// <summary>
        /// 当前相机绑定的视觉流程 ID。
        /// 相机采图后，根据这个 ID 找到对应的算法流程。
        /// </summary>
        public string BoundFlowId { get; set; }

        /// <summary>
        /// 是否启用该相机。
        /// 如果为 false，软件启动时不会连接这台相机。
        /// </summary>
        public bool IsEnabled { get; set; } = true;

        /// <summary>
        /// 相机扩展参数。
        /// 
        /// 作用：
        /// 不同品牌相机、不同模拟方式，需要的参数不一样。
        /// 所以这里用字典保存扩展参数。
        /// 
        /// FakeCamera 示例：
        /// Parameters["FakeMode"] = "Blank";
        /// Parameters["ImageFolder"] = @"D:\TestImages";
        /// Parameters["Loop"] = true;
        /// 
        /// HikCamera 示例：
        /// Parameters["TriggerMode"] = "Off";
        /// Parameters["PixelFormat"] = "Mono8";
        /// </summary>
        public Dictionary<string, object> Parameters { get; set; } = new Dictionary<string, object>();
    }
}
