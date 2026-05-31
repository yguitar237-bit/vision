using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using VisionSystem.Core.Configs;//注意：这里的 using 语句是为了引入我们之前定义的配置类，例如 CameraConfig、AlgorithmToolConfig 等。

namespace VisionSystem.Core.Models
{
    public  class VisionStation
    {/// <summary>
     /// 视觉工位类。
     /// 
     /// 一个工位可以理解为设备上的一个检测位置。
     /// 例如：
     /// 1. 上料检测工位
     /// 2. 尺寸测量工位
     /// 3. 外观检测工位
     /// </summary>

     /// <summary>
     /// 工位 ID。
     /// 例如：STATION_001。
     /// </summary>
        public string StationId { get; set; }

        /// <summary>
        /// 工位名称。
        /// 例如：上料工位、检测工位、下料工位。
        /// </summary>
        public string StationName { get; set; }

        /// <summary>
        /// 当前工位下的相机配置列表。
        /// 一个工位可以有一台相机，也可以有多台相机。
        /// </summary>
        public List<CameraConfig> Cameras { get; set; } = new List<CameraConfig>();


    }
}
