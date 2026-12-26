using System;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace GraduateEmploymentManagementSystem.Common
{
    /// <summary>
    /// IP地址工具类
    /// </summary>
    public static class IPHelper
    {
        /// <summary>
        /// 获取本地客户端IP地址（简化版，适配大部分场景）
        /// </summary>
        public static string GetLocalIP()
        {
            try
            {
                // 获取本地所有网络接口
                foreach (NetworkInterface ni in NetworkInterface.GetAllNetworkInterfaces())
                {
                    // 过滤掉非以太网、非激活状态的接口
                    if (ni.NetworkInterfaceType == NetworkInterfaceType.Ethernet && ni.OperationalStatus == OperationalStatus.Up)
                    {
                        foreach (UnicastIPAddressInformation ipInfo in ni.GetIPProperties().UnicastAddresses)
                        {
                            // 过滤IPv6，只返回IPv4地址
                            if (ipInfo.Address.AddressFamily == AddressFamily.InterNetwork)
                            {
                                return ipInfo.Address.ToString();
                            }
                        }
                    }
                }
                //  fallback：返回本地回环地址
                return "127.0.0.1";
            }
            catch
            {
                return "127.0.0.1";
            }
        }
    }
}