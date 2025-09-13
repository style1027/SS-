using System;
using System.Collections.Generic;
using Engine;

namespace Game.NetWork.Packages
{
	// Token: 0x02000472 RID: 1138
	public class ExplosionsPackage : IPackage
	{
		// Token: 0x17000683 RID: 1667
		// (get) Token: 0x06002748 RID: 10056 RVA: 0x00149BDD File Offset: 0x00147DDD
		public byte ID
		{
			get
			{
				return 31;
			}
		}

		// Token: 0x17000684 RID: 1668
		// (get) Token: 0x06002749 RID: 10057 RVA: 0x00149BE1 File Offset: 0x00147DE1
		// (set) Token: 0x0600274A RID: 10058 RVA: 0x00149BE9 File Offset: 0x00147DE9
		public Client To { get; set; }

		// Token: 0x17000685 RID: 1669
		// (get) Token: 0x0600274B RID: 10059 RVA: 0x00149BF2 File Offset: 0x00147DF2
		// (set) Token: 0x0600274C RID: 10060 RVA: 0x00149BFA File Offset: 0x00147DFA
		public Client Except { get; set; }

		// Token: 0x17000686 RID: 1670
		// (get) Token: 0x0600274D RID: 10061 RVA: 0x00149C03 File Offset: 0x00147E03
		// (set) Token: 0x0600274E RID: 10062 RVA: 0x00149C0B File Offset: 0x00147E0B
		public Client From { get; set; }

		// Token: 0x17000687 RID: 1671
		// (get) Token: 0x0600274F RID: 10063 RVA: 0x00149C14 File Offset: 0x00147E14
		public ClientState MinNeedState
		{
			get
			{
				return ClientState.ProjectLoaded;
			}
		}

		// Token: 0x06002750 RID: 10064 RVA: 0x00149C17 File Offset: 0x00147E17
		public ExplosionsPackage()
		{
		}

		// Token: 0x06002751 RID: 10065 RVA: 0x00149C1F File Offset: 0x00147E1F
		public ExplosionsPackage(Vector3 position, float level, float delay)
		{
			this.m_type = ExplosionsPackage.EventType.sound;
			this.m_position = position;
			this.m_level = level;
			this.m_delay = delay;
		}

		// Token: 0x06002752 RID: 10066 RVA: 0x00149C44 File Offset: 0x00147E44
		public ExplosionsPackage(Dictionary<Point2, List<ValueTuple<Point3, float>>> cells)
		{
			this.m_type = ExplosionsPackage.EventType.cell;
			this.m_cells = new Dictionary<Point2, List<ValueTuple<Point3, float>>>();
			foreach (KeyValuePair<Point2, List<ValueTuple<Point3, float>>> c in cells)
			{
				this.m_cells.Add(c.Key, c.Value);
			}
		}

		// Token: 0x06002753 RID: 10067 RVA: 0x00149CBC File Offset: 0x00147EBC
		public void WriteData(PackageStreamWriter writer)
		{
			writer.WriteEnum<ExplosionsPackage.EventType>(this.m_type);
			ExplosionsPackage.EventType type = this.m_type;
			if (type != ExplosionsPackage.EventType.sound)
			{
				if (type != ExplosionsPackage.EventType.cell)
				{
					return;
				}
				writer.Write(this.m_cells.Count);
				using (Dictionary<Point2, List<ValueTuple<Point3, float>>>.Enumerator enumerator = this.m_cells.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						KeyValuePair<Point2, List<ValueTuple<Point3, float>>> c = enumerator.Current;
						writer.Write(c.Key);
						writer.Write(c.Value.Count);
						foreach (ValueTuple<Point3, float> cc in c.Value)
						{
							writer.Write(cc.Item1);
							writer.Write(cc.Item2);
						}
					}
					return;
				}
			}
			writer.Write(this.m_position);
			writer.Write(this.m_level);
			writer.Write(this.m_delay);
		}

		// Token: 0x06002754 RID: 10068 RVA: 0x00149DD4 File Offset: 0x00147FD4
		public void ReadData(PackageStreamReader reader)
		{
			this.m_type = reader.ReadEnum<ExplosionsPackage.EventType>();
			ExplosionsPackage.EventType type = this.m_type;
			if (type != ExplosionsPackage.EventType.sound)
			{
				if (type == ExplosionsPackage.EventType.cell)
				{
					this.m_cells = new Dictionary<Point2, List<ValueTuple<Point3, float>>>();
					int count = reader.ReadInt32();
					for (int i = 0; i < count; i++)
					{
						Point2 point = reader.ReadPoint2();
						List<ValueTuple<Point3, float>> list = new List<ValueTuple<Point3, float>>();
						int cnt = reader.ReadInt32();
						for (int j = 0; j < cnt; j++)
						{
							Point3 point2 = reader.ReadPoint3();
							float v = reader.ReadSingle();
							list.Add(new ValueTuple<Point3, float>(point2, v));
						}
						this.m_cells.Add(point, list);
					}
					return;
				}
			}
			else
			{
				this.m_position = reader.ReadVector3();
				this.m_level = reader.ReadSingle();
				this.m_delay = reader.ReadSingle();
			}
		}

		// Token: 0x06002755 RID: 10069 RVA: 0x00149E98 File Offset: 0x00148098
		public void Handle(ProjectNet projectNet, NetNode netNode, bool isServer)
		{
			SubsystemExplosions sub = projectNet.FindSubsystem<SubsystemExplosions>();
			ExplosionsPackage.EventType type = this.m_type;
			if (type != ExplosionsPackage.EventType.sound)
			{
				if (type != ExplosionsPackage.EventType.cell)
				{
					return;
				}
				using (Dictionary<Point2, List<ValueTuple<Point3, float>>>.Enumerator enumerator = this.m_cells.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						KeyValuePair<Point2, List<ValueTuple<Point3, float>>> i = enumerator.Current;
						Point2 chunk = i.Key;
						foreach (ValueTuple<Point3, float> j in i.Value)
						{
							sub.m_explosionParticleSystem.SetExplosionCell(j.Item1, j.Item2);
						}
					}
					return;
				}
			}
			sub.PlayExplosionSound(this.m_position, this.m_level, this.m_delay, true);
		}

		// Token: 0x04001A1D RID: 6685
		public Vector3 m_position;

		// Token: 0x04001A1E RID: 6686
		public float m_level;

		// Token: 0x04001A1F RID: 6687
		public float m_delay;

		// Token: 0x04001A20 RID: 6688
		public ExplosionsPackage.EventType m_type;

		// Token: 0x04001A21 RID: 6689
		public Dictionary<Point2, List<ValueTuple<Point3, float>>> m_cells;

		// Token: 0x02000764 RID: 1892
		public enum EventType
		{
			// Token: 0x040024A6 RID: 9382
			sound,
			// Token: 0x040024A7 RID: 9383
			cell
		}
	}
}
