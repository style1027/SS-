using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using Engine;
using LiteNetLib;
using LiteNetLib.Utils;

namespace Game.NetWork
{
	// Token: 0x02000449 RID: 1097
	public class PackageManager
	{
		// Token: 0x0600253D RID: 9533 RVA: 0x00141CB8 File Offset: 0x0013FEB8
		public static void Initialize()
		{
			PackageManager.basePackages = new IPackage[255];
			Type[] list = typeof(PackageManager).Assembly.GetTypes();
			Type type = typeof(IPackage);
			List<Type> RegList = new List<Type>();
			foreach (Type item in list)
			{
				if (type.IsAssignableFrom(item) && !item.IsInterface && !item.IsAbstract)
				{
					RegList.Add(item);
				}
			}
			foreach (Type item2 in RegList)
			{
				object obj = Activator.CreateInstance(item2);
				PackageManager.RegisterPackage(obj as IPackage);
			}
		}

		// Token: 0x0600253E RID: 9534 RVA: 0x00141D8C File Offset: 0x0013FF8C
		public static void RegisterPackage(IPackage package)
		{
			byte theID = package.ID;
			if (PackageManager.basePackages[(int)theID] == null)
			{
				PackageManager.basePackages[(int)theID] = package;
				return;
			}
			throw new Exception("数据包存在冲突");
		}

		// Token: 0x0600253F RID: 9535 RVA: 0x00141DBC File Offset: 0x0013FFBC
		public static void UnRegisterPackage(IPackage package)
		{
			if (PackageManager.basePackages[(int)package.ID] != null)
			{
				PackageManager.basePackages[(int)package.ID] = null;
			}
		}

		// Token: 0x06002540 RID: 9536 RVA: 0x00141DDC File Offset: 0x0013FFDC
		public static T DecodePackage<T>(NetNode netNode, NetDataReader reader, NetPeer netPeer = null, ConnectionRequest request = null, IPEndPoint iPEndPoint = null) where T : class
		{
			IPackage obj = PackageManager.DecodePackages(netNode, reader, netPeer, request, iPEndPoint)[0];
			return (T)((object)obj);
		}

		// Token: 0x06002541 RID: 9537 RVA: 0x00141E04 File Offset: 0x00140004
		public static List<IPackage> DecodePackages(NetNode netNode, NetDataReader reader, NetPeer netPeer = null, ConnectionRequest request = null, IPEndPoint iPEndPoint = null)
		{
			Client from = null;
			if (netNode != null)
			{
				from = (from client in netNode.Clients.Values
				where (client.Peer != null && client.Peer == netPeer) || (client.Request != null && client.Request == request) || (client.IPPoint != null && client.IPPoint == iPEndPoint)
				select client).FirstOrDefault<Client>();
			}
			if (from == null)
			{
				if (netPeer != null)
				{
					from = new Client(netPeer);
				}
				if (request != null)
				{
					from = new Client(request);
				}
				if (iPEndPoint != null)
				{
					from = new Client(iPEndPoint);
				}
			}
			List<IPackage> packages = new List<IPackage>();
			byte packageID = 99;
			if (reader.AvailableBytes == 0)
			{
				return packages;
			}
			try
			{
				PackageStreamReader preader = CommonLib.GetReader(reader);
				IPackage last = null;
				while (preader.BaseStream.Position < preader.BaseStream.Length)
				{
					byte check = preader.ReadByte();
					if (check != 136)
					{
						Log.Information("解包验证出错，上个包:" + ((last == null) ? "无" : last.GetType().Name));
						break;
					}
					byte ID = preader.ReadByte();
					packageID = ID;
					if (PackageManager.basePackages[(int)ID] == null)
					{
						Log.Information(string.Format(string.Format("不存在的包ID:{0}", ID), Array.Empty<object>()));
						break;
					}
					object obj = Activator.CreateInstance(PackageManager.basePackages[(int)ID].GetType());
					IPackage package = (IPackage)obj;
					last = package;
					package.From = from;
					package.ReadData(preader);
					packages.Add(package);
				}
			}
			catch
			{
				Log.Information("接收到不规范的数据包" + packageID.ToString());
			}
			return packages;
		}

		// Token: 0x04001920 RID: 6432
		private static IPackage[] basePackages = new IPackage[255];
	}
}
