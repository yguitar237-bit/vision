using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



using VisionSystem.Core.Enums;

namespace VisionSystem.Core.Configs
{
    /// <summary>
    /// 系统配置类。
    /// 
    /// 作用：
    /// 保存整个视觉软件的基础运行参数。
    /// 
    /// 注意：
    /// 这个类只保存“系统级别”的参数。
    /// 相机参数放 CameraConfig。
    /// 图片保存参数放 ImageSaveConfig。
    /// 项目信息放 VisionProject。
    /// </summary>
    public class SystemConfig
    {
        /// <summary>
        /// 软件名称。
        /// 用于界面标题显示。
        /// </summary>
        public string SoftwareName { get; set; } = "VisionSystem 通用视觉软件";

        /// <summary>
        /// 软件版本号。
        /// 后面软件升级时可以修改。
        /// </summary>
        public string Version { get; set; } = "1.0.0";

        /// <summary>
        /// 当前运行模式。
        /// Manual     手动模式
        /// Auto       自动模式
        /// PlcTrigger PLC触发模式
        /// </summary>
        public RunMode RunMode { get; set; } = RunMode.Manual;

        /// <summary>
        /// 当前项目 ID。
        /// 软件启动时可以根据这个 ID 加载默认项目。
        /// </summary>
        public string CurrentProjectId { get; set; } = "PROJECT_001";

        /// <summary>
        /// 当前配方 ID。
        /// 软件启动时可以根据这个 ID 加载默认配方。
        /// </summary>
        public string CurrentRecipeId { get; set; } = "RECIPE_DEFAULT";

        /// <summary>
        /// 是否启动后自动加载上次项目。
        /// </summary>
        public bool AutoLoadLastProject { get; set; } = true;

        /// <summary>
        /// 是否启动后自动运行。
        /// 
        /// 工业现场一般建议默认 false，
        /// 防止软件刚启动就自动采图或者触发设备动作。
        /// </summary>
        public bool AutoStart { get; set; } = false;
    }
}
