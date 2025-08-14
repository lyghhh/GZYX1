using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GZYX.Tool
{
    
        public static class JsonHelper
        {
          

            // 读取数据
            public static T LoadData<T> (string _filePath) where T : class, new()
        {
                if (!File.Exists(_filePath)) return new T();

                try
                {
                    string json = File.ReadAllText(_filePath);
                    if (string.IsNullOrWhiteSpace(json)) return new T();
                    
                    return JsonConvert.DeserializeObject<T>(json) ?? new T();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"加载数据文件失败: {ex.Message}");
                    return new T();
                }
            }

            // 保存数据
            public static void SaveData<T>(string _filePath,T data)
            {
                try
                {
                    string json = JsonConvert.SerializeObject(data, Formatting.Indented);
                    File.WriteAllText(_filePath, json);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }

            }
        }
    
}
