using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GZYX.MathTool
{
    public class WriteToCsv
    {
        public static void WriteToCsvAll<T>(
         List<T> ReRi,
         List<T> DeDi,
          List<T> AeAi,
         string filePath,
         string fileName,
         string titleName,
         bool includeHeader = true)
        {
            // 参数验证
            if (ReRi == null || DeDi == null)
                throw new ArgumentNullException("输入列表不能为null");
            if (ReRi.Count != DeDi.Count)
                throw new ArgumentException("输入列表长度必须一致");
            //string directory = Path.GetDirectoryName(filePath);
            //Console.WriteLine(directory);
            if (!Directory.Exists(filePath))
            {
                Directory.CreateDirectory(filePath);
                Console.WriteLine($"目录已创建: {filePath}");
            }
            filePath = filePath + $"\\{fileName}.csv";

            using (FileStream fs = File.Create(filePath))
            {
                Console.WriteLine($"文件已创建: {filePath}");
            }


            // 使用using语句确保自动释放资源
            using (StreamWriter writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                // 写入表头（可选）
                if (includeHeader)
                {
                    writer.WriteLine(titleName);
                }

                // 预构建字符串生成器（提升性能）
                StringBuilder sb = new StringBuilder();

                // 批量写入优化
                for (int i = 0; i < DeDi.Count; i++)
                {
                    // 格式化数据（可根据需要调整格式说明符）
                    sb.AppendFormat("{0},{1:F4},{2:F4},{3:F4}\n",
                        i,
                        ReRi[i],
                        DeDi[i],// 假设时间索引从0开始
                        AeAi[i]
                        );

                    // 每1000行刷新缓冲区（平衡内存和IO性能）
                    if (i > 0 && i % 1000 == 0)
                    {
                        writer.Write(sb.ToString());
                        sb.Clear();
                    }
                }

                // 写入剩余数据
                if (sb.Length > 0)
                {
                    writer.Write(sb.ToString());
                    sb.Clear();
                }
            } // 此处自动调用writer.Dispose()释放资源
        }









    }
}
