using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace VisionSystem.Core.Models
{
    //我们这里有两条主线：

    ////项目 Project
    ////    ↓
    ////工位 Station
    ////    ↓
    ////相机 Camera

    ////另一条是：

    ////配方 Recipe
    ////    ↓
    ////流程 Flow
    ////    ↓
    //算法工具 Tool

    public class VisionProject
    {
        /// <summary>
        /// 视觉项目类。
        /// 
        /// 一个项目可以理解为一套设备、一个客户项目、或者一个检测系统。
        /// 
        /// 例如：
        /// 1. 手机壳尺寸检测项目
        /// 2. 螺丝外观检测项目
        /// 3. 贴标定位项目
        /// </summary>




        /// <summary>
        /// 项目 ID。
        /// 软件内部使用。
        /// 
        /// 例如：
        /// PROJECT_001
        /// </summary>
        public string ProjectId { get; set; }

        /// <summary>
        /// 项目名称。
        /// 用于界面显示。
        /// </summary>
        public string ProjectName { get; set; }

        /// <summary>
        /// 当前项目正在使用的配方 ID。
        /// 
        /// 例如：
        /// RECIPE_PRODUCT_A
        /// </summary>
        public string CurrentRecipeId { get; set; }

        /// <summary>
        /// 当前项目包含的工位列表。
        /// 一个项目可以有多个工位。
        /// </summary>
        public List<VisionStation> Stations { get; set; } = new List<VisionStation>();







    }
}
