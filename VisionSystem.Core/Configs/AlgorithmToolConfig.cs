using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VisionSystem.Core.Configs
{
    public class AlgorithmToolConfig
    {
        /// <summary>
        /// 算法工具配置类。
        /// 
        /// 一个算法工具可以是：
        /// 1. 模板匹配
        /// 2. Blob 分析
        /// 3. 找边测量
        /// 4. 二维码识别
        /// 5. OCR 识别
        /// 
        /// 每个工具都有自己的参数。
        /// </summary>

        /// <summary>
        /// 工具 ID。
        /// 
        /// 例如：
        /// TOOL_001
        /// TOOL_002
        /// </summary>
        public string ToolId { get; set; }

        /// <summary>
        /// 工具名称。
        /// 用于界面显示。
        /// 
        /// 例如：
        /// 模板定位
        /// Blob检测
        /// 宽度测量
        /// 二维码读取
        /// </summary>
        public string ToolName { get; set; }

        /// <summary>
        /// 工具类型。
        /// 
        /// 例如：
        /// ShapeMatch ：模板匹配
        /// Blob       ：Blob分析
        /// Measure    ：测量
        /// CodeRead   ：读码
        /// </summary>
        public string ToolType { get; set; }

        /// <summary>
        /// 是否启用该工具。
        /// 如果为 false，流程运行时会跳过这个工具。
        /// </summary>
        public bool IsEnabled { get; set; } = true;

        /// <summary>
        /// 工具参数。
        /// 
        /// 使用 Dictionary
        /// 因为不同算法工具需要的参数不一样。
        /// 
        /// 模板匹配可能需要：
        /// ModelPath、MinScore、AngleStart、AngleExtent
        /// 
        /// Blob 分析可能需要：
        /// ThresholdMin、ThresholdMax、AreaMin、AreaMax
        /// </summary>
        public Dictionary<string, object> Parameters { get; set; } = new Dictionary<string, object>();








    }
}
