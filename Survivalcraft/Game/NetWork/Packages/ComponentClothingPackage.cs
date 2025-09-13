using System;
using System.IO;
using Engine;

namespace Game.NetWork.Packages
{
	// Token: 0x02000487 RID: 1159
	public class ComponentClothingPackage : IPackage
	{
		// Token: 0x170006F1 RID: 1777
		// (get) Token: 0x06002888 RID: 10376 RVA: 0x0014E06C File Offset: 0x0014C26C
		public byte ID
		{
			get
			{
				return 16;
			}
		}

		// Token: 0x170006F2 RID: 1778
		// (get) Token: 0x06002889 RID: 10377 RVA: 0x0014E070 File Offset: 0x0014C270
		// (set) Token: 0x0600288A RID: 10378 RVA: 0x0014E078 File Offset: 0x0014C278
		public Client To { get; set; }

		// Token: 0x170006F3 RID: 1779
		// (get) Token: 0x0600288B RID: 10379 RVA: 0x0014E081 File Offset: 0x0014C281
		// (set) Token: 0x0600288C RID: 10380 RVA: 0x0014E089 File Offset: 0x0014C289
		public Client Except { get; set; }

		// Token: 0x170006F4 RID: 1780
		// (get) Token: 0x0600288D RID: 10381 RVA: 0x0014E092 File Offset: 0x0014C292
		// (set) Token: 0x0600288E RID: 10382 RVA: 0x0014E09A File Offset: 0x0014C29A
		public Client From { get; set; }

		// Token: 0x170006F5 RID: 1781
		// (get) Token: 0x0600288F RID: 10383 RVA: 0x0014E0A3 File Offset: 0x0014C2A3
		public ClientState MinNeedState
		{
			get
			{
				return ClientState.ProjectLoaded;
			}
		}

		// Token: 0x06002890 RID: 10384 RVA: 0x0014E0A6 File Offset: 0x0014C2A6
		public ComponentClothingPackage()
		{
		}

		// Token: 0x06002891 RID: 10385 RVA: 0x0014E0B0 File Offset: 0x0014C2B0
		public ComponentClothingPackage(string skinName, ComponentClothingPackage.DataType type)
		{
			this.m_type = type;
			this.SkinName = skinName;
			if (CharacterSkinsManager.HasSkinRes(this.SkinName))
			{
				using (Stream stream = Storage.OpenFile(Storage.CombinePaths(new string[]
				{
					"app:/CharacterSkins",
					skinName
				}), OpenFileMode.Read))
				{
					this.m_skinData = ModsManager.StreamToBytes(stream);
				}
			}
		}

		// Token: 0x06002892 RID: 10386 RVA: 0x0014E124 File Offset: 0x0014C324
		public void WriteData(PackageStreamWriter writer)
		{
			writer.WriteEnum<ComponentClothingPackage.DataType>(this.m_type);
			switch (this.m_type)
			{
			case ComponentClothingPackage.DataType.RequestSkin:
			case ComponentClothingPackage.DataType.WhoHas:
				writer.Write(this.SkinName);
				return;
			case ComponentClothingPackage.DataType.ReplySkin:
			case ComponentClothingPackage.DataType.WhoHasReply:
				writer.Write(this.SkinName);
				writer.Write(this.m_skinData.Length);
				writer.Write(this.m_skinData);
				return;
			default:
				return;
			}
		}

		// Token: 0x06002893 RID: 10387 RVA: 0x0014E190 File Offset: 0x0014C390
		public void ReadData(PackageStreamReader reader)
		{
			this.m_type = reader.ReadEnum<ComponentClothingPackage.DataType>();
			switch (this.m_type)
			{
			case ComponentClothingPackage.DataType.RequestSkin:
			case ComponentClothingPackage.DataType.WhoHas:
				this.SkinName = reader.ReadString();
				return;
			case ComponentClothingPackage.DataType.ReplySkin:
			case ComponentClothingPackage.DataType.WhoHasReply:
			{
				this.SkinName = reader.ReadString();
				int len = reader.ReadInt32();
				this.m_skinData = reader.ReadBytes(len);
				return;
			}
			default:
				return;
			}
		}

		// Token: 0x06002894 RID: 10388 RVA: 0x0014E1F4 File Offset: 0x0014C3F4
		public void Handle(ProjectNet projectNet, NetNode netNode, bool isServer)
		{
			switch (this.m_type)
			{
			case ComponentClothingPackage.DataType.RequestSkin:
				if (CharacterSkinsManager.HasSkinRes(this.SkinName))
				{
					netNode.QueuePackage(new ComponentClothingPackage(this.SkinName, ComponentClothingPackage.DataType.ReplySkin));
					return;
				}
				if (!CharacterSkinsManager.waitReplyList.Contains(this.SkinName))
				{
					netNode.QueuePackage(new ComponentClothingPackage(this.SkinName, ComponentClothingPackage.DataType.WhoHas));
					CharacterSkinsManager.waitReplyList.Add(this.SkinName);
					return;
				}
				break;
			case ComponentClothingPackage.DataType.ReplySkin:
			case ComponentClothingPackage.DataType.WhoHasReply:
				if (CharacterSkinsManager.waitReplyList.Contains(this.SkinName))
				{
					CharacterSkinsManager.waitReplyList.Remove(this.SkinName);
				}
				CharacterSkinsManager.SaveSkinToFile(this.SkinName, this.m_skinData);
				return;
			case ComponentClothingPackage.DataType.WhoHas:
				if (CharacterSkinsManager.HasSkinRes(this.SkinName))
				{
					netNode.QueuePackage(new ComponentClothingPackage(this.SkinName, ComponentClothingPackage.DataType.WhoHasReply));
				}
				break;
			default:
				return;
			}
		}

		// Token: 0x04001AC4 RID: 6852
		public string SkinName;

		// Token: 0x04001AC5 RID: 6853
		public byte[] m_skinData;

		// Token: 0x04001AC6 RID: 6854
		public ComponentClothingPackage.DataType m_type;

		// Token: 0x0200078A RID: 1930
		public enum DataType
		{
			// Token: 0x0400252F RID: 9519
			RequestSkin,
			// Token: 0x04002530 RID: 9520
			ReplySkin,
			// Token: 0x04002531 RID: 9521
			WhoHas,
			// Token: 0x04002532 RID: 9522
			WhoHasReply
		}
	}
}
