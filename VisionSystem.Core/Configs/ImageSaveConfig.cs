using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VisionSystem.Core.Configs
{
    public  class ImageSaveConfig
    {

        /// <summary>
        /// 图片保存配置类。
        /// 
        /// 作用：
        /// 控制 OK 图、NG 图、结果图是否保存，以及图片保留多少天。
        /// </summary>
       


        /// <summary>
        /// 图片保存根目录。
        /// 
        /// 例如：
        /// D:\VisionImages
        /// 
        /// 如果这里写 Images，
        /// 默认就是软件运行目录下面的 Images 文件夹。
        /// </summary>
        public string RootPath { get; set; } = "Images";

        /// <summary>
        /// 是否保存 OK 原图。
        /// 
        /// 工业现场一般不建议长期保存所有 OK 图，
        /// 因为 OK 图数量非常大，会很占硬盘。
        /// </summary>
        public bool SaveOkOriginalImage { get; set; } = false;

        /// <summary>
        /// 是否保存 NG 原图。
        /// 
        /// NG 图建议保存，方便后期追溯问题。
        /// </summary>
        public bool SaveNgOriginalImage { get; set; } = true;

        /// <summary>
        /// 是否保存结果图。
        /// 
        /// 结果图通常会画上检测框、测量线、OK/NG 文字。
        /// </summary>
        public bool SaveResultImage { get; set; } = true;

        /// <summary>
        /// 图片保留天数。
        /// 
        /// 超过这个天数的旧图片，后面可以自动清理。
        /// </summary>
        public int KeepDays { get; set; } = 30;





    }
}
