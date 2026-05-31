using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;// 因为我们在软件中会频繁操作文件夹
                // ，所以封装一个工具类来统一处理这些操作，可以提高代码的可维护性和可读性。

namespace VisionSystem.Common.Helpers
{  /// <summary>
   /// 软件路径工具类。
   /// 
   /// 作用：
   /// 统一管理软件运行目录下面的各种文件夹路径。
   /// 
   /// 例如：
   /// Config   配置目录
   /// Recipes  配方目录
   /// Images   图片目录
   /// Logs     日志目录
   /// Database 数据库目录
   /// Export   导出目录
   /// </summary>
    public static class AppPathHelper
    {
        /// <summary>
        /// 获取软件运行根目录。
        /// 
        /// 对于 WinForm 程序，一般就是 exe 所在目录。
        /// </summary>
        public static string BaseDirectory
        {
            get
            {
                return AppDomain.CurrentDomain.BaseDirectory;
            }
        }

        /// <summary>
        /// 获取 Config 配置目录。
        /// 如果目录不存在，会自动创建。
        /// </summary>
        public static string GetConfigDirectory()
        {
            return CombineAndCreate("Config");
        }

        /// <summary>
        /// 获取 Recipes 配方目录。
        /// 如果目录不存在，会自动创建。
        /// </summary>
        public static string GetRecipesDirectory()
        {
            return CombineAndCreate("Recipes");
        }

        /// <summary>
        /// 获取 Images 图片目录。
        /// 如果目录不存在，会自动创建。
        /// </summary>
        public static string GetImagesDirectory()
        {
            return CombineAndCreate("Images");
        }

        /// <summary>
        /// 获取 Logs 日志目录。
        /// 如果目录不存在，会自动创建。
        /// </summary>
        public static string GetLogsDirectory()
        {
            return CombineAndCreate("Logs");
        }

        /// <summary>
        /// 获取 Database 数据库目录。
        /// 如果目录不存在，会自动创建。
        /// </summary>
        public static string GetDatabaseDirectory()
        {
            return CombineAndCreate("Database");
        }

        /// <summary>
        /// 获取 Export 导出目录。
        /// 如果目录不存在，会自动创建。
        /// </summary>
        public static string GetExportDirectory()
        {
            return CombineAndCreate("Export");
        }

        /// <summary>
        /// 把软件根目录和子文件夹名称拼接起来，并确保文件夹存在。
        /// </summary>
        /// <param name="folderName">子文件夹名称</param>
        /// <returns>完整文件夹路径</returns>
        private static string CombineAndCreate(string folderName)
        {
            // 拼接完整路径
            string path = Path.Combine(BaseDirectory, folderName);

            // 确保目录存在
            DirectoryHelper.EnsureDirectoryExists(path);

            // 返回完整路径
            return path;
        }

        /// <summary>
        /// 根据多个路径片段组合成完整路径。
        /// 
        /// 例如：
        /// Combine("Images", "2026-04-28", "CAM001", "NG")
        /// </summary>
        /// <param name="paths">路径片段数组</param>
        /// <returns>完整路径</returns>
        public static string Combine(params string[] paths)
        {
            return Path.Combine(paths);
        }
    } 
}
