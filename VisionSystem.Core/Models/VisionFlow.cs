using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//注意：这里的 using 语句是为了引入我们之前定义的配置类，例如 CameraConfig、AlgorithmToolConfig 等。
using VisionSystem.Core.Configs;




namespace VisionSystem.Core.Models
{
    public class VisionFlow
    {
        /// <summary>
        /// 视觉流程类。
        /// 
        /// 一个视觉流程由多个算法工具组成。
        /// 
        /// 例如：
        /// 1. 模板匹配
        /// 2. 根据模板位置生成 ROI
        /// 3. Blob 分析
        /// 4. 尺寸测量
        /// 5. OK/NG 判断
        /// </summary>



        /// <summary>
        /// 流程 ID。
        /// 例如：FLOW_CAM001。
        /// </summary>
        public string FlowId { get; set; }

        /// <summary>
        /// 流程名称。
        /// 例如：上相机检测流程。
        /// </summary>
        public string FlowName { get; set; }

        /// <summary>
        /// 当前流程包含的算法工具配置列表。
        /// 软件运行时会按照这个列表的顺序依次执行工具。
        /// </summary>
        public List<AlgorithmToolConfig> Tools { get; set; } = new List<AlgorithmToolConfig>();




    }
}
