using System;
using System.Collections.Generic;
using Engine;
using Game.Server.Plugins;

namespace Game.NetWork.Packages
{
	// Token: 0x02000493 RID: 1171
	public class SubsystemTerrainPackage : IPackage
	{
		// Token: 0x17000723 RID: 1827
		// (get) Token: 0x06002925 RID: 10533 RVA: 0x00152019 File Offset: 0x00150219
		public byte ID
		{
			get
			{
				return 7;
			}
		}

		// Token: 0x17000724 RID: 1828
		// (get) Token: 0x06002926 RID: 10534 RVA: 0x0015201C File Offset: 0x0015021C
		// (set) Token: 0x06002927 RID: 10535 RVA: 0x00152024 File Offset: 0x00150224
		public Client To { get; set; }

		// Token: 0x17000725 RID: 1829
		// (get) Token: 0x06002928 RID: 10536 RVA: 0x0015202D File Offset: 0x0015022D
		// (set) Token: 0x06002929 RID: 10537 RVA: 0x00152035 File Offset: 0x00150235
		public Client Except { get; set; }

		// Token: 0x17000726 RID: 1830
		// (get) Token: 0x0600292A RID: 10538 RVA: 0x0015203E File Offset: 0x0015023E
		// (set) Token: 0x0600292B RID: 10539 RVA: 0x00152046 File Offset: 0x00150246
		public Client From { get; set; }

		// Token: 0x17000727 RID: 1831
		// (get) Token: 0x0600292C RID: 10540 RVA: 0x0015204F File Offset: 0x0015024F
		public ClientState MinNeedState
		{
			get
			{
				return ClientState.ProjectLoaded;
			}
		}

		// Token: 0x0600292D RID: 10541 RVA: 0x00152052 File Offset: 0x00150252
		public SubsystemTerrainPackage()
		{
		}

		// Token: 0x0600292E RID: 10542 RVA: 0x0015207C File Offset: 0x0015027C
		public SubsystemTerrainPackage(List<Point2> points)
		{
			this.m_type = SubsystemTerrainPackage.DataType.RequestSyncChunks;
			this.RelateChunks = new List<Point2>();
			this.RelateChunks.AddRange(points);
		}

		// Token: 0x0600292F RID: 10543 RVA: 0x001520D0 File Offset: 0x001502D0
		public SubsystemTerrainPackage(List<Point2> resultPoints, byte r)
		{
			this.m_type = SubsystemTerrainPackage.DataType.ReplyResult;
			this.RelateChunks = new List<Point2>();
			this.RelateChunks.AddRange(resultPoints);
		}

		// Token: 0x06002930 RID: 10544 RVA: 0x00152124 File Offset: 0x00150324
		public SubsystemTerrainPackage(List<TerrainChunk> chunks)
		{
			this.m_type = SubsystemTerrainPackage.DataType.SyncTerrainChunkList;
			this.Chunks = new List<TerrainChunk>();
			this.Chunks.AddRange(chunks);
		}

		// Token: 0x06002931 RID: 10545 RVA: 0x00152176 File Offset: 0x00150376
		public SubsystemTerrainPackage(List<CellChange> changeList)
		{
			this.cellChanges = changeList;
			this.m_type = SubsystemTerrainPackage.DataType.ChangeCellList;
		}

		// Token: 0x06002932 RID: 10546 RVA: 0x001521B0 File Offset: 0x001503B0
		public SubsystemTerrainPackage(int x, int y, int z, int v, bool request = false)
		{
			this.m_type = (request ? SubsystemTerrainPackage.DataType.RequestChangeCell : SubsystemTerrainPackage.DataType.ChangeCell);
			this.m_X = x;
			this.m_Y = (byte)y;
			this.m_Z = z;
			this.m_value = v;
		}

		// Token: 0x06002933 RID: 10547 RVA: 0x00152210 File Offset: 0x00150410
		public void WriteData(PackageStreamWriter writer)
		{
			writer.Write((byte)this.m_type);
			switch (this.m_type)
			{
			case SubsystemTerrainPackage.DataType.RequestSyncChunks:
				writer.Write(this.RelateChunks.Count);
				using (List<Point2>.Enumerator enumerator = this.RelateChunks.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Point2 p = enumerator.Current;
						writer.Write(p);
					}
					return;
				}
				break;
			case SubsystemTerrainPackage.DataType.SyncTerrainChunkList:
				break;
			case SubsystemTerrainPackage.DataType.ReplyResult:
				writer.Write((ushort)this.RelateChunks.Count);
				using (List<Point2>.Enumerator enumerator2 = this.RelateChunks.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						Point2 p2 = enumerator2.Current;
						writer.Write(p2);
					}
					return;
				}
				goto IL_14A;
			case SubsystemTerrainPackage.DataType.ChangeCell:
			case SubsystemTerrainPackage.DataType.RequestChangeCell:
				goto IL_CB;
			case SubsystemTerrainPackage.DataType.ChangeCellList:
				goto IL_14A;
			default:
				return;
			}
			writer.Write((ushort)this.Chunks.Count);
			using (List<TerrainChunk>.Enumerator enumerator3 = this.Chunks.GetEnumerator())
			{
				while (enumerator3.MoveNext())
				{
					TerrainChunk c = enumerator3.Current;
					this.WriteOneChunk(writer, c);
				}
				return;
			}
			IL_CB:
			writer.Write(this.m_X);
			writer.Write(this.m_Y);
			writer.Write(this.m_Z);
			writer.Write(this.m_value);
			return;
			IL_14A:
			writer.Write(this.cellChanges.Count);
			foreach (CellChange cellChange in this.cellChanges)
			{
				writer.Write(cellChange.X);
				writer.Write((byte)cellChange.Y);
				writer.Write(cellChange.Z);
				writer.Write(cellChange.Value);
			}
		}

		// Token: 0x06002934 RID: 10548 RVA: 0x00152414 File Offset: 0x00150614
		public void ReadData(PackageStreamReader reader)
		{
			this.m_type = (SubsystemTerrainPackage.DataType)reader.ReadByte();
			switch (this.m_type)
			{
			case SubsystemTerrainPackage.DataType.RequestSyncChunks:
			{
				this.RelateChunks = new List<Point2>();
				int count = reader.ReadInt32();
				while (count-- > 0)
				{
					this.RelateChunks.Add(reader.ReadPoint2());
				}
				return;
			}
			case SubsystemTerrainPackage.DataType.SyncTerrainChunkList:
			{
				ushort cn = reader.ReadUInt16();
				this.Chunks = new List<TerrainChunk>((int)cn);
				for (;;)
				{
					ushort num = cn;
					cn = num - 1;
					if (num <= 0)
					{
						break;
					}
					this.ReadChunks(reader);
				}
				return;
			}
			case SubsystemTerrainPackage.DataType.ReplyResult:
			{
				this.RelateChunks = new List<Point2>();
				ushort mc = reader.ReadUInt16();
				for (;;)
				{
					ushort num2 = mc;
					mc = num2 - 1;
					if (num2 <= 0)
					{
						break;
					}
					this.RelateChunks.Add(reader.ReadPoint2());
				}
				return;
			}
			case SubsystemTerrainPackage.DataType.ChangeCell:
			case SubsystemTerrainPackage.DataType.RequestChangeCell:
				this.m_X = reader.ReadInt32();
				this.m_Y = reader.ReadByte();
				this.m_Z = reader.ReadInt32();
				this.m_value = reader.ReadInt32();
				return;
			case SubsystemTerrainPackage.DataType.ChangeCellList:
			{
				int cellCount = reader.ReadInt32();
				while (cellCount-- > 0)
				{
					CellChange cellChange = default(CellChange);
					cellChange.X = reader.ReadInt32();
					cellChange.Y = (int)reader.ReadByte();
					cellChange.Z = reader.ReadInt32();
					cellChange.Value = reader.ReadInt32();
					this.cellChanges.Add(cellChange);
				}
				return;
			}
			default:
				return;
			}
		}

		// Token: 0x06002935 RID: 10549 RVA: 0x00152564 File Offset: 0x00150764
		public void WriteOneChunk(PackageStreamWriter writer, TerrainChunk chunk)
		{
			writer.Write(chunk.Coords);
			for (int i = 0; i < chunk.Cells.Length; i++)
			{
				writer.Write(chunk.Cells[i]);
			}
			for (int j = 0; j < chunk.Shafts.Length; j++)
			{
				writer.Write(chunk.Shafts[j]);
			}
		}

		// Token: 0x06002936 RID: 10550 RVA: 0x001525C0 File Offset: 0x001507C0
		public void ReadChunks(PackageStreamReader reader)
		{
			Point2 p = reader.ReadPoint2();
			TerrainChunk chunk = new TerrainChunk(null, p.X, p.Y);
			for (int i = 0; i < 65536; i++)
			{
				chunk.Cells[i] = reader.ReadInt32();
			}
			for (int j = 0; j < 256; j++)
			{
				chunk.Shafts[j] = reader.ReadInt32();
			}
			this.Chunks.Add(chunk);
		}

		// Token: 0x06002937 RID: 10551 RVA: 0x00152630 File Offset: 0x00150830
		public void ApplyOneChunk(SubsystemTerrain subsystemTerrain, TerrainChunk chunk)
		{
			int x = chunk.Coords.X;
			int y = chunk.Coords.Y;
			TerrainChunk chunk2 = subsystemTerrain.Terrain.GetChunkAtCoords(x, y);
			if (chunk2 == null)
			{
				chunk2 = subsystemTerrain.Terrain.AllocateChunk(x, y);
			}
			if (chunk2 != null)
			{
				chunk2.Cells = chunk.Cells;
				chunk2.Shafts = chunk.Shafts;
				chunk2.ThreadState = TerrainChunkState.InvalidLight;
				chunk2.IsRequested = false;
				chunk2.IsLoaded = true;
				chunk2.WasUpgraded = true;
			}
		}

		// Token: 0x06002938 RID: 10552 RVA: 0x001526AC File Offset: 0x001508AC
		public void Handle(ProjectNet projectNet, NetNode netNode, bool isServer)
		{
			SubsystemTerrain subsystemTerrain = projectNet.FindSubsystem<SubsystemTerrain>();
			switch (this.m_type)
			{
			case SubsystemTerrainPackage.DataType.RequestSyncChunks:
			{
				if (LimitCore.DataDictionary.LimitView)
				{
					int limitValue = LimitCore.DataDictionary.LimitViewLength;
					int value = limitValue * 2;
					int limitCount = value * value;
					if (this.RelateChunks.Count > limitCount)
					{
						CommonLib.Net.RemoveClient(this.From, string.Format("服务器限制视野范围为{0}格，请不要突破这个距离", limitValue * 16));
						Log.Information(string.Format("玩家 {0} 请求地图块数量突破{1}个，也就是超过了 {2} 的视野", this.From.PlayerData.Name, limitCount, limitValue * 16));
						return;
					}
				}
				List<Point2> list;
				if (!subsystemTerrain.TerrainUpdater.waitChunkList.TryGetValue(this.From, out list))
				{
					list = new List<Point2>();
					subsystemTerrain.TerrainUpdater.waitChunkList.Add(this.From, list);
				}
				list.AddRange(this.RelateChunks);
				return;
			}
			case SubsystemTerrainPackage.DataType.SyncTerrainChunkList:
				using (List<TerrainChunk>.Enumerator enumerator = this.Chunks.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						TerrainChunk c = enumerator.Current;
						this.ApplyOneChunk(subsystemTerrain, c);
					}
					return;
				}
				break;
			case SubsystemTerrainPackage.DataType.ReplyResult:
				using (List<Point2>.Enumerator enumerator2 = this.RelateChunks.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						Point2 p = enumerator2.Current;
						TerrainChunk chunk2 = subsystemTerrain.Terrain.GetChunkAtCoords(p.X, p.Y);
						if (chunk2 != null)
						{
							chunk2.IsRequested = false;
							chunk2.WasUpgraded = true;
							chunk2.WasDowngraded = true;
						}
					}
					return;
				}
				goto IL_215;
			case SubsystemTerrainPackage.DataType.ChangeCell:
			case SubsystemTerrainPackage.DataType.RequestChangeCell:
				break;
			case SubsystemTerrainPackage.DataType.ChangeCellList:
				goto IL_215;
			default:
				return;
			}
			int chunkX = this.m_X >> 4;
			int chunkZ = this.m_Z >> 4;
			TerrainChunk chunk3 = subsystemTerrain.Terrain.GetChunkAtCoords(chunkX, chunkZ);
			if (chunk3 == null)
			{
				return;
			}
			if (this.m_type == SubsystemTerrainPackage.DataType.RequestChangeCell)
			{
				subsystemTerrain.ChangeCell(this.m_X, (int)this.m_Y, this.m_Z, this.m_value, true, null);
				return;
			}
			subsystemTerrain.ChangeCellNet(this.m_X, (int)this.m_Y, this.m_Z, this.m_value, true, null);
			return;
			IL_215:
			foreach (CellChange cellChange in this.cellChanges)
			{
				int chunkX2 = cellChange.X >> 4;
				int chunkZ2 = cellChange.Y >> 4;
				TerrainChunk chunk4 = subsystemTerrain.Terrain.GetChunkAtCoords(chunkX2, chunkZ2);
				if (chunk4 != null)
				{
					subsystemTerrain.ChangeCellNet(cellChange.X, cellChange.Y, cellChange.Z, cellChange.Value, true, null);
				}
			}
		}

		// Token: 0x04001B4E RID: 6990
		public SubsystemTerrainPackage.DataType m_type;

		// Token: 0x04001B4F RID: 6991
		public List<Point2> RelateChunks;

		// Token: 0x04001B50 RID: 6992
		public List<TerrainChunk> Chunks;

		// Token: 0x04001B51 RID: 6993
		public int[] Cells;

		// Token: 0x04001B52 RID: 6994
		public int[] Shafts;

		// Token: 0x04001B53 RID: 6995
		public int m_X;

		// Token: 0x04001B54 RID: 6996
		public byte m_Y;

		// Token: 0x04001B55 RID: 6997
		public int m_Z;

		// Token: 0x04001B56 RID: 6998
		public int m_value;

		// Token: 0x04001B57 RID: 6999
		public List<Point3> m_modifyCells = new List<Point3>();

		// Token: 0x04001B58 RID: 7000
		public List<int> m_modifyValues = new List<int>();

		// Token: 0x04001B59 RID: 7001
		public List<CellChange> cellChanges = new List<CellChange>();

		// Token: 0x04001B5A RID: 7002
		public byte m_result;

		// Token: 0x020007AC RID: 1964
		public enum DataType
		{
			// Token: 0x040025B7 RID: 9655
			RequestSyncChunks,
			// Token: 0x040025B8 RID: 9656
			SyncTerrainChunkList,
			// Token: 0x040025B9 RID: 9657
			ReplyResult,
			// Token: 0x040025BA RID: 9658
			ChangeCell,
			// Token: 0x040025BB RID: 9659
			RequestChangeCell,
			// Token: 0x040025BC RID: 9660
			ChangeCellList
		}
	}
}
