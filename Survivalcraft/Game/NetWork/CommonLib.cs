using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Xml.Linq;
using Engine.Graphics;
using GameEntitySystem;
using LiteNetLib.Utils;
using TemplatesDatabase;
using XmlUtilities;

namespace Game.NetWork
{
	// Token: 0x02000465 RID: 1125
	public static class CommonLib
	{
		// Token: 0x1700065F RID: 1631
		// (get) Token: 0x06002686 RID: 9862 RVA: 0x00144F5A File Offset: 0x0014315A
		// (set) Token: 0x06002687 RID: 9863 RVA: 0x00144F61 File Offset: 0x00143161
		public static WorkType WorkType
		{
			get
			{
				return CommonLib.m_workType;
			}
			set
			{
				CommonLib.m_workType = value;
			}
		}

		// Token: 0x06002688 RID: 9864 RVA: 0x00144F69 File Offset: 0x00143169
		public static bool IsWorkTypeValid()
		{
			return CommonLib.WorkType == CommonLib.GetCurrentWorkType();
		}

		// Token: 0x06002689 RID: 9865 RVA: 0x00144F77 File Offset: 0x00143177
		public static WorkType GetCurrentWorkType()
		{
			if (CommonLib.Net.IsServer)
			{
				return WorkType.Server;
			}
			if (CommonLib.Net.CurrentStage == NetNode.Stage.Connected)
			{
				return WorkType.Client;
			}
			return WorkType.Local;
		}

		// Token: 0x17000660 RID: 1632
		// (get) Token: 0x0600268A RID: 9866 RVA: 0x00144F98 File Offset: 0x00143198
		public static ComponentPlayer MainPlayer
		{
			get
			{
				if (GameManager.Project != null && CommonLib.Net.Self != null)
				{
					return GameManager.Project.FindSubsystem<SubsystemPlayers>().ComponentPlayers.FirstOrDefault((ComponentPlayer p) => p.PlayerData.PlayerGUID == CommonLib.Net.Self.GUID);
				}
				return null;
			}
		}

		// Token: 0x0600268B RID: 9867 RVA: 0x00144FF8 File Offset: 0x001431F8
		public static bool StartServer()
		{
			return CommonLib.Net.StartServer(SettingsManager.ServerPort, new int?(SettingsManager.BroadcastPort));
		}

		// Token: 0x0600268C RID: 9868 RVA: 0x00145014 File Offset: 0x00143214
		public static NetDataWriter GetWriter(PackageStreamWriter writer, out int size)
		{
			byte[] data = writer.Data();
			NetDataWriter tmp = new NetDataWriter();
			tmp.PutBytesWithLength(data);
			size = data.Length;
			return tmp;
		}

		// Token: 0x0600268D RID: 9869 RVA: 0x0014503B File Offset: 0x0014323B
		public static PackageStreamReader GetReader(NetDataReader reader)
		{
			return new PackageStreamReader(reader.GetBytesWithLength());
		}

		// Token: 0x0600268E RID: 9870 RVA: 0x00145048 File Offset: 0x00143248
		public static void WriteServerInfo(NetDataWriter w)
		{
			w.Put("x25.01.17");
			w.Put((ushort)CommonLib.Net.ClientCount);
			w.Put(ProjectNet.subsystemGameInfo.WorldSettings.MaxOnlinePlayerCount);
			w.Put((byte)ProjectNet.subsystemGameInfo.WorldSettings.GameMode);
			bool needPassword = !string.IsNullOrEmpty(ProjectNet.subsystemGameInfo.WorldSettings.Password);
			w.Put(needPassword);
			w.Put(ProjectNet.subsystemGameInfo.WorldSettings.IsNeedCommunityLogin);
			w.Put(ProjectNet.subsystemTimeOfDay.CalculateTimeOfDay());
		}

		// Token: 0x0600268F RID: 9871 RVA: 0x001450E0 File Offset: 0x001432E0
		public static void ReadServerInfo(NetPlayScreen.Connect c, NetDataReader r, Stopwatch s, IPEndPoint ip, bool isLocal = false)
		{
			c.version = r.GetString();
			c.playerCount = r.GetUShort();
			c.maxCount = r.GetUShort();
			c.gameMode = (GameMode)r.GetByte();
			c.HasPassword = r.GetBool();
			c.IsNeedLoginCommunity = r.GetBool();
			c.TimeOfDay = r.GetFloat();
			c.state = NetPlayScreen.ConnectState.Avaliable;
			c.usedTime = s.ElapsedMilliseconds;
			if (isLocal)
			{
				c.name = "[本地] " + c.name;
				c.ip = ip.Address.ToString() + ":" + ip.Port.ToString();
			}
		}

		// Token: 0x06002690 RID: 9872 RVA: 0x00145198 File Offset: 0x00143398
		public static string GetInnerIp()
		{
			IPAddress[] ipHost = Dns.GetHostAddresses(Dns.GetHostName());
			foreach (IPAddress ip in ipHost)
			{
				if (ip.AddressFamily == AddressFamily.InterNetwork)
				{
					return ip.ToString();
				}
			}
			return ipHost[0].ToString();
		}

		// Token: 0x06002691 RID: 9873 RVA: 0x001451DC File Offset: 0x001433DC
		public static bool Resolve(string ip, out IPEndPoint ep)
		{
			Uri uri;
			if (Uri.TryCreate("http://" + ip, UriKind.Absolute, out uri))
			{
				int port = uri.IsDefaultPort ? SettingsManager.ServerPort : uri.Port;
				IPAddress addr;
				if (IPAddress.TryParse(uri.Host, out addr))
				{
					ep = new IPEndPoint(addr, port);
					return true;
				}
				IPHostEntry entry = Dns.GetHostEntry(uri.Host);
				if (entry.AddressList.Length != 0)
				{
					ep = new IPEndPoint(entry.AddressList[0], port);
					return true;
				}
			}
			ep = null;
			return false;
		}

		// Token: 0x06002692 RID: 9874 RVA: 0x0014525C File Offset: 0x0014345C
		public static byte[] GetNowProject(Project project)
		{
			ProjectNet net = project as ProjectNet;
			if (net != null)
			{
				net.SendToClientMode = true;
				ValuesDictionary rootNode = new ValuesDictionary();
				ProjectData projData = project.Save();
				projData.EntityDataList.EntitiesData.Clear();
				projData.Save(rootNode);
				byte[] data = rootNode.ToMessagePack();
				net.SendToClientMode = false;
				return data;
			}
			return null;
		}

		// Token: 0x06002693 RID: 9875 RVA: 0x001452B0 File Offset: 0x001434B0
		public static byte[] Compress(Stream stream)
		{
			stream.Position = 0L;
			byte[] data = new byte[stream.Length];
			stream.Read(data, 0, (int)stream.Length);
			return CommonLib.Compress(data);
		}

		// Token: 0x06002694 RID: 9876 RVA: 0x001452E8 File Offset: 0x001434E8
		public static byte[] Compress(byte[] datas)
		{
			byte[] data = null;
			using (MemoryStream outStream = new MemoryStream())
			{
				using (DeflateStream zipStream = new DeflateStream(outStream, CompressionMode.Compress))
				{
					zipStream.Write(datas, 0, datas.Length);
				}
				data = outStream.ToArray();
			}
			return data;
		}

		// Token: 0x06002695 RID: 9877 RVA: 0x0014534C File Offset: 0x0014354C
		public static byte[] Decompress(byte[] inputBytes)
		{
			MemoryStream outStream = new MemoryStream();
			using (MemoryStream inputStream = new MemoryStream(inputBytes))
			{
				using (DeflateStream zipStream = new DeflateStream(inputStream, CompressionMode.Decompress))
				{
					zipStream.CopyTo(outStream);
					zipStream.Close();
				}
			}
			return outStream.ToArray();
		}

		// Token: 0x06002696 RID: 9878 RVA: 0x001453B4 File Offset: 0x001435B4
		public static string SerializeVDict(ValuesDictionary dict)
		{
			XElement elem = new XElement("Values");
			dict.Save(elem);
			return XmlUtils.SaveXmlToString(elem, true);
		}

		// Token: 0x06002697 RID: 9879 RVA: 0x001453E0 File Offset: 0x001435E0
		public static ValuesDictionary ReadVDict(string str)
		{
			ValuesDictionary dict = new ValuesDictionary();
			XElement elem = XmlUtils.LoadXmlFromString(str, true);
			dict.ApplyOverrides(elem);
			return dict;
		}

		// Token: 0x06002698 RID: 9880 RVA: 0x00145404 File Offset: 0x00143604
		public static long GetMicroSeconds()
		{
			return DateTime.Now.Ticks / 10000L;
		}

		// Token: 0x040019A5 RID: 6565
		public const int DISCONNECT_TIMEOUT = 10000;

		// Token: 0x040019A6 RID: 6566
		public static NetNode Net = new NetNode();

		// Token: 0x040019A7 RID: 6567
		public static Texture2D BlockTexture;

		// Token: 0x040019A8 RID: 6568
		public static bool IsOfflineMode;

		// Token: 0x040019A9 RID: 6569
		private static WorkType m_workType;
	}
}
