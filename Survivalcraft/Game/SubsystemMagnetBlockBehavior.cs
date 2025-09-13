using System;
using System.Linq;
using Engine;
using Engine.Serialization;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001E1 RID: 481
	public class SubsystemMagnetBlockBehavior : SubsystemBlockBehavior
	{
		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000E2F RID: 3631 RVA: 0x0008C81B File Offset: 0x0008AA1B
		public override int[] HandledBlocks
		{
			get
			{
				return new int[]
				{
					167
				};
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000E30 RID: 3632 RVA: 0x0008C82B File Offset: 0x0008AA2B
		public int MagnetsCount
		{
			get
			{
				return this.m_magnets.Count;
			}
		}

		// Token: 0x06000E31 RID: 3633 RVA: 0x0008C838 File Offset: 0x0008AA38
		public Vector3 FindNearestCompassTarget(Vector3 compassPosition)
		{
			if (this.m_magnets.Count > 0)
			{
				float num = float.MaxValue;
				Vector3 v = Vector3.Zero;
				int i = 0;
				while (i < this.m_magnets.Count && i < 8)
				{
					Vector3 vector = this.m_magnets.Array[i];
					float num2 = Vector3.DistanceSquared(compassPosition, vector);
					if (num2 < num)
					{
						num = num2;
						v = vector;
					}
					i++;
				}
				return v + new Vector3(0.5f);
			}
			float num3 = float.MaxValue;
			Vector3 v2 = Vector3.Zero;
			foreach (PlayerData playersDatum in this.m_subsystemPlayers.PlayersData)
			{
				Vector3 spawnPosition = playersDatum.SpawnPosition;
				float num4 = Vector3.DistanceSquared(compassPosition, spawnPosition);
				if (num4 < num3)
				{
					num3 = num4;
					v2 = spawnPosition;
				}
			}
			return v2 + new Vector3(0.5f);
		}

		// Token: 0x06000E32 RID: 3634 RVA: 0x0008C93C File Offset: 0x0008AB3C
		public override void Load(ValuesDictionary valuesDictionary)
		{
			base.Load(valuesDictionary);
			this.m_subsystemPlayers = base.Project.FindSubsystem<SubsystemPlayers>(true);
			string value = valuesDictionary.GetValue<string>("Magnets");
			this.m_magnets = new DynamicArray<Vector3>(HumanReadableConverter.ValuesListFromString<Vector3>(';', value));
		}

		// Token: 0x06000E33 RID: 3635 RVA: 0x0008C984 File Offset: 0x0008AB84
		public override void Save(ValuesDictionary valuesDictionary)
		{
			base.Save(valuesDictionary);
			string value = HumanReadableConverter.ValuesListToString<Vector3>(';', this.m_magnets.ToArray<Vector3>());
			valuesDictionary.SetValue<string>("Magnets", value);
		}

		// Token: 0x06000E34 RID: 3636 RVA: 0x0008C9B7 File Offset: 0x0008ABB7
		public override void OnBlockAdded(int value, int oldValue, int x, int y, int z)
		{
			this.m_magnets.Add(new Vector3((float)x, (float)y, (float)z));
		}

		// Token: 0x06000E35 RID: 3637 RVA: 0x0008C9D1 File Offset: 0x0008ABD1
		public override void OnBlockRemoved(int value, int newValue, int x, int y, int z)
		{
			this.m_magnets.Remove(new Vector3((float)x, (float)y, (float)z));
		}

		// Token: 0x06000E36 RID: 3638 RVA: 0x0008C9EC File Offset: 0x0008ABEC
		public override void OnNeighborBlockChanged(int x, int y, int z, int neighborX, int neighborY, int neighborZ)
		{
			int cellContents = base.SubsystemTerrain.Terrain.GetCellContents(x, y - 1, z);
			if (BlocksManager.Blocks[cellContents].IsTransparent)
			{
				base.SubsystemTerrain.DestroyCell(0, x, y, z, 0, false, false, null);
			}
		}

		// Token: 0x04000854 RID: 2132
		public SubsystemPlayers m_subsystemPlayers;

		// Token: 0x04000855 RID: 2133
		public DynamicArray<Vector3> m_magnets = new DynamicArray<Vector3>();

		// Token: 0x04000856 RID: 2134
		public const int MaxMagnets = 8;
	}
}
