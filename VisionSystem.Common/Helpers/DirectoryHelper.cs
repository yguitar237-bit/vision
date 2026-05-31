using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VisionSystem.Common.Helpers
{ /// <summary>
  /// 文件夹工具类。
  /// 
  /// 作用：
  /// 统一处理文件夹创建、判断、删除等操作。
  /// 
  /// 为什么要单独封装？
  /// 因为后面 Config、Images、Logs、Recipes 等目录都需要自动创建。
  /// </summary>
    public static class DirectoryHelper
    {
        /// <summary>
        /// 确保文件夹存在。
        /// 
        /// 如果文件夹不存在，就自动创建。
        /// 如果文件夹已经存在，则什么都不做。
        /// </summary>
        /// <param name="directoryPath">文件夹路径</param>
        public static void EnsureDirectoryExists(string directoryPath)
        {
            // 判断路径是否为空
            if (string.IsNullOrWhiteSpace(directoryPath))
            {
                throw new ArgumentException("文件夹路径不能为空。", nameof(directoryPath));
            }

            // 如果文件夹不存在，则创建
            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }
        }

        /// <summary>
        /// 判断文件夹是否存在。
        /// </summary>
        /// <param name="directoryPath">文件夹路径</param>
        /// <returns>存在返回 true，不存在返回 false</returns>
        public static bool Exists(string directoryPath)
        {
            if (string.IsNullOrWhiteSpace(directoryPath))
            {
                return false;
            }

            return Directory.Exists(directoryPath);
        }

        /// <summary>
        /// 安全删除文件夹。
        /// 
        /// 注意：
        /// recursive = true 表示删除文件夹下面的所有文件和子文件夹。
        /// 使用时要谨慎。
        /// </summary>
        /// <param name="directoryPath">文件夹路径</param>
        /// <param name="recursive">是否递归删除</param>
        public static void DeleteIfExists(string directoryPath, bool recursive)
        {
            if (string.IsNullOrWhiteSpace(directoryPath))
            {
                return;
            }

            if (Directory.Exists(directoryPath))
            {
                Directory.Delete(directoryPath, recursive);
            }
        }
    }
}
