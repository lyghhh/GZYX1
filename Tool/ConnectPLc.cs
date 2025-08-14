using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using IoTClient.Clients.PLC;
using IoTClient.Enums;
using IoTClient.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GZYX.Tool
{
    internal class ConnectPLc
    {
        public OmronFinsClient Client;
        public string IP { get; set; }
        public int Port { get; set; }

        public ConnectPLc(string ip, int port = 9600)
        {
            this.IP = ip;
            this.Port = port;
        }

        #region PLC节点配置
        /// <summary>
        /// 设置PLC节点信息
        /// </summary>
        public void SetNodeInfo(byte sa1, byte da1, byte da2)
        {
            // 使用反射设置内部属性（因为IoTClient可能未直接暴露这些属性）
            var type = Client.GetType();
            type.GetProperty("SA1")?.SetValue(Client, sa1);
            type.GetProperty("DA1")?.SetValue(Client, da1);
            type.GetProperty("DA2")?.SetValue(Client, da2);
        }

        #endregion


        /// <summary>
        /// 连接PLC
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="port"></param>
        /// <returns></returns>
        public bool IsConnectPLc()
        {
            try
            {
                Client = new OmronFinsClient(IP, Port);
                var ConnectResult = Client.Open();
                if (!ConnectResult.IsSucceed)
                {
                    return false;
                }
                SetNodeInfo(32, 16, 0);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        #region
        /// <summary>
        /// 读取连续的float值
        /// </summary>
        /// <param name="client"></param>
        /// <param name="startAddress"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public float[] ReadFloats(int startAddress, int count)
        {
            //try
            //{
            var cc = Client.ReadFloat($"D{startAddress + 0 * 2}");
            Console.WriteLine("读取到的数据" + cc.Value);
            //1.构建批量读取地址

            Dictionary<string, DataTypeEnum> address = new Dictionary<string, DataTypeEnum>();
            for (int i = 0; i < count; i++)
            {
                address.Add($"D{startAddress + i * 2}", DataTypeEnum.Float);
            }

            var results = Client.BatchRead(address, count);
            return results.Value.Select(item => (float)item.Value).ToArray();

            //    // 计算需要读取的字数（每个float占2个字）
            //    int wordCount = count * 2;

            //    // 读取原始字节数据
            //    var result = Client.Read($"D{startAddress}", (ushort)wordCount);
            //    if (!result.IsSucceed)
            //    {
            //        Console.WriteLine($"读取失败: {result.Err}");
            //        return null;
            //    }

            //    // 将字节数据转换为float数组
            //    byte[] bytes = result.Value;
            //    float[] values = new float[count];

            //    for (int i = 0; i < count; i++)
            //    {
            //        // 每个float从4*i位置开始（4字节）
            //        int offset = i * 4;

            //        // 欧姆龙PLC使用大端字节序，需要转换为小端序
            //        byte[] floatBytes = new byte[4];
            //        floatBytes[0] = bytes[offset + 3];
            //        floatBytes[1] = bytes[offset + 2];
            //        floatBytes[2] = bytes[offset + 1];
            //        floatBytes[3] = bytes[offset + 0];

            //        values[i] = BitConverter.ToSingle(floatBytes, 0);
            //    }

            //    Console.WriteLine($"成功读取 {count} 个连续Float值");
            //    return values;
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine($"读取连续Float值时出错: {ex.Message}");
            //    return null;
            //}
        }
        #endregion
        public async Task<bool[]> WriteBatchInt(int StratAddress, int count)
        {
            Dictionary<string, float> address = new Dictionary<string, float>();
            for (int c = 0; c < count; c++)
            {
                address.Add($"D{StratAddress + c * 2}", float.Parse("" + c * 2.1));
            }
            //Console.WriteLine($"长度{address.Count}");

            var tasks = address
                .Select(item =>
                {
                    return Task.Run(() => Client.Write(item.Key, item.Value).IsSucceed);
                })
                .ToArray();

            return await Task.WhenAll(tasks);

            //address.Select(item =>
            //{
            //    Console.WriteLine(item.Key);
            //    Console.WriteLine(item.Value);
            //    Client.Write(item.Key, item.Value);
            //    return true;
            //});

            //byte[] bytes1 = BitConverter.GetBytes((float)3.0);

            //Client.Write("D100", bytes1);

            //  return true;
        }

        #region 高效读取连续Double值的方法
        /// <summary>
        /// 高效读取连续多个Double值
        /// </summary>
        public double[] ReadConsecutiveDoubles(int startAddress, int count)
        {
            try
            {
                // 计算需要读取的总字节数（每个double占8字节）
                int byteCount = count * 8;

                // 读取原始字节数据
                var result = Client.Read($"D{startAddress}", (ushort)(byteCount / 2)); // 参数是字数（2字节=1字）
                if (!result.IsSucceed)
                {
                    //Console.WriteLine($"读取失败: {result.Message}");
                    //Console.WriteLine($"错误代码: {result.ErrorCode}");
                    return null;
                }

                // 将字节数据转换为double数组
                byte[] bytes = result.Value;
                double[] values = new double[count];

                for (int i = 0; i < count; i++)
                {
                    int offset = i * 8;
                    values[i] = BitConverter.ToDouble(bytes, offset);
                }

                Console.WriteLine($"成功读取 {count} 个连续Double值");
                return values;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"读取连续Double值时出错: {ex.Message}");
                return null;
            }
        }

        #endregion


        public async Task<string> ReadStrings(int startAddress, ushort count)
        {
            var strings = new List<string>();

            try
            {
                var b = Client.Read($"D{startAddress}", count);
                var s = "";

                if (b.Value != null && b.Value.Length > 0)
                {
                    // 步骤1：处理字节反转（大端序 → 小端序）
                    byte[] reversedBytes = new byte[b.Value.Length];
                    for (int i = 0; i < b.Value.Length; i += 2)
                    {
                        if (i + 1 < b.Value.Length)
                        {
                            // 交换相邻两个字节的位置
                            reversedBytes[i] = b.Value[i + 1];
                            reversedBytes[i + 1] = b.Value[i];
                        }
                        else
                        {
                            reversedBytes[i] = b.Value[i]; // 奇数末尾字节保持原位
                        }
                    }

                    s = string.Join("", reversedBytes.Select(x => (char)x).ToArray());
                }

                return s;
            }
            catch (Exception ex)
            {
                return "404";
            }
        }

        public async Task<string[]> BatchReadStringd(int startAddress, int count)
        {
            List<Task<string>> tasks = new List<Task<string>>();

            for (int i = 0; i < count; i++)
            {
                tasks.Add(ReadStrings(startAddress + i * 20, 40));
            }

            var results = await Task.WhenAll(tasks.ToArray());

            return results;
        }

        public async Task<bool[]> BatchWriteInt16(int startAddress, short[] values)
        {
            int count = values.Length;
            Dictionary<string, short> address = new Dictionary<string, short>();
            for (int c = 0; c < count; c++)
            {
                address.Add($"D{startAddress + c}", values[c]);
            }
            //Console.WriteLine($"长度{address.Count}");

            var tasks = address
                .Select(item =>
                {
                    return Task.Run(() => Client.Write(item.Key, item.Value).IsSucceed);
                })
                .ToArray();

            return await Task.WhenAll(tasks);
        }

        public Int16 ReadInt(int address)
        {
            return Client.ReadInt16($"D{address}").Value;
        }
    }
}
