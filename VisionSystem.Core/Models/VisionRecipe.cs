using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VisionSystem.Core.Models
{
    public  class VisionRecipe
    {
        /// <summary>
        /// 视觉配方类。
        /// 
        /// 配方用于区分不同产品的视觉参数。
        /// 
        /// 例如：
        /// 产品 A 使用一套模板和阈值。
        /// 产品 B 使用另一套模板和阈值。
        /// </summary>


        /// <summary>
        /// 配方 ID。
        /// 例如：RECIPE_PRODUCT_A。
        /// </summary>
        public string RecipeId { get; set; }

        /// <summary>
        /// 配方名称。
        /// 例如：产品A、产品B。
        /// </summary>
        public string RecipeName { get; set; }

        /// <summary>
        /// 当前配方包含的视觉流程列表。
        /// 
        /// 通常每台相机绑定一个流程。
        /// 例如：
        /// FLOW_CAM001
        /// FLOW_CAM002
        /// </summary>
        public List<VisionFlow> Flows { get; set; } = new List<VisionFlow>();

        /// <summary>
        /// 配方创建时间。
        /// </summary>
        public DateTime CreateTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 配方最后更新时间。
        /// </summary>
        public DateTime UpdateTime { get; set; } = DateTime.Now;






    }
}
