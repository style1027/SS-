using System;
using System.Collections.Generic;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace LiteNetLib
{
	// Token: 0x02000028 RID: 40
	public static class NetUtils
	{
		// Token: 0x0600012E RID: 302 RVA: 0x000088F8 File Offset: 0x00006AF8
		public static IPEndPoint MakeEndPoint(string hostStr, int port)
		{
			return new IPEndPoint(NetUtils.ResolveAddress(hostStr), port);
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00008918 File Offset: 0x00006B18
		public static IPAddress ResolveAddress(string hostStr)
		{
			bool flag = hostStr == "localhost";
			IPAddress result;
			if (flag)
			{
				result = IPAddress.Loopback;
			}
			else
			{
				IPAddress ipAddress;
				bool flag2 = !IPAddress.TryParse(hostStr, out ipAddress);
				if (flag2)
				{
					bool ipv6Support = NetSocket.IPv6Support;
					if (ipv6Support)
					{
						ipAddress = NetUtils.ResolveAddress(hostStr, AddressFamily.InterNetworkV6);
					}
					bool flag3 = ipAddress == null;
					if (flag3)
					{
						ipAddress = NetUtils.ResolveAddress(hostStr, AddressFamily.InterNetwork);
					}
				}
				bool flag4 = ipAddress == null;
				if (flag4)
				{
					throw new ArgumentException("Invalid address: " + hostStr);
				}
				result = ipAddress;
			}
			return result;
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00008994 File Offset: 0x00006B94
		public static IPAddress ResolveAddress(string hostStr, AddressFamily addressFamily)
		{
			IPAddress[] addresses = Dns.GetHostEntry(hostStr).AddressList;
			foreach (IPAddress ip in addresses)
			{
				bool flag = ip.AddressFamily == addressFamily;
				if (flag)
				{
					return ip;
				}
			}
			return null;
		}

		// Token: 0x06000131 RID: 305 RVA: 0x000089E4 File Offset: 0x00006BE4
		public static List<string> GetLocalIpList(LocalAddrType addrType)
		{
			List<string> targetList = new List<string>();
			NetUtils.GetLocalIpList(targetList, addrType);
			return targetList;
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00008A08 File Offset: 0x00006C08
		public static void GetLocalIpList(IList<string> targetList, LocalAddrType addrType)
		{
			bool ipv4 = (addrType & LocalAddrType.IPv4) == LocalAddrType.IPv4;
			bool ipv5 = (addrType & LocalAddrType.IPv6) == LocalAddrType.IPv6;
			try
			{
				foreach (NetworkInterface ni in NetworkInterface.GetAllNetworkInterfaces())
				{
					bool flag = ni.NetworkInterfaceType == NetworkInterfaceType.Loopback || ni.OperationalStatus != OperationalStatus.Up;
					if (!flag)
					{
						IPInterfaceProperties ipProps = ni.GetIPProperties();
						bool flag2 = ipProps.GatewayAddresses.Count == 0;
						if (!flag2)
						{
							foreach (UnicastIPAddressInformation ip in ipProps.UnicastAddresses)
							{
								IPAddress address = ip.Address;
								bool flag3 = (ipv4 && address.AddressFamily == AddressFamily.InterNetwork) || (ipv5 && address.AddressFamily == AddressFamily.InterNetworkV6);
								if (flag3)
								{
									targetList.Add(address.ToString());
								}
							}
						}
					}
				}
			}
			catch
			{
			}
			bool flag4 = targetList.Count == 0;
			if (flag4)
			{
				IPAddress[] addresses = Dns.GetHostEntry(Dns.GetHostName()).AddressList;
				foreach (IPAddress ip2 in addresses)
				{
					bool flag5 = (ipv4 && ip2.AddressFamily == AddressFamily.InterNetwork) || (ipv5 && ip2.AddressFamily == AddressFamily.InterNetworkV6);
					if (flag5)
					{
						targetList.Add(ip2.ToString());
					}
				}
			}
			bool flag6 = targetList.Count == 0;
			if (flag6)
			{
				bool flag7 = ipv4;
				if (flag7)
				{
					targetList.Add("127.0.0.1");
				}
				bool flag8 = ipv5;
				if (flag8)
				{
					targetList.Add("::1");
				}
			}
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00008BD4 File Offset: 0x00006DD4
		public static string GetLocalIp(LocalAddrType addrType)
		{
			List<string> ipList = NetUtils.IpList;
			string result;
			lock (ipList)
			{
				NetUtils.IpList.Clear();
				NetUtils.GetLocalIpList(NetUtils.IpList, addrType);
				result = ((NetUtils.IpList.Count == 0) ? string.Empty : NetUtils.IpList[0]);
			}
			return result;
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00008C44 File Offset: 0x00006E44
		internal static void PrintInterfaceInfos()
		{
			NetDebug.WriteForce(NetLogLevel.Info, "IPv6Support: {0}", new object[]
			{
				NetSocket.IPv6Support
			});
			try
			{
				foreach (NetworkInterface ni in NetworkInterface.GetAllNetworkInterfaces())
				{
					foreach (UnicastIPAddressInformation ip in ni.GetIPProperties().UnicastAddresses)
					{
						bool flag = ip.Address.AddressFamily == AddressFamily.InterNetwork || ip.Address.AddressFamily == AddressFamily.InterNetworkV6;
						if (flag)
						{
							NetDebug.WriteForce(NetLogLevel.Info, "Interface: {0}, Type: {1}, Ip: {2}, OpStatus: {3}", new object[]
							{
								ni.Name,
								ni.NetworkInterfaceType.ToString(),
								ip.Address.ToString(),
								ni.OperationalStatus.ToString()
							});
						}
					}
				}
			}
			catch (Exception e)
			{
				NetDebug.WriteForce(NetLogLevel.Info, "Error while getting interface infos: {0}", new object[]
				{
					e.ToString()
				});
			}
		}

		// Token: 0x06000135 RID: 309 RVA: 0x00008D94 File Offset: 0x00006F94
		internal static int RelativeSequenceNumber(int number, int expected)
		{
			return (number - expected + 32768 + 16384) % 32768 - 16384;
		}

		// Token: 0x04000116 RID: 278
		private static readonly List<string> IpList = new List<string>();
	}
}
