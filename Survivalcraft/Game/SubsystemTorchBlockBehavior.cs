using System;
using System.Collections.Generic;
using Engine;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000206 RID: 518
	public class SubsystemTorchBlockBehavior : SubsystemBlockBehavior
	{
		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06001026 RID: 4134 RVA: 0x000A0BE8 File Offset: 0x0009EDE8
		public override int[] HandledBlocks
		{
			get
			{
				return new int[]
				{
					31,
					17,
					132
				};
			}
		}

		// Token: 0x06001027 RID: 4135 RVA: 0x000A0BFC File Offset: 0x0009EDFC
		public override void OnNeighborBlockChanged(int x, int y, int z, int neighborX, int neighborY, int neighborZ)
		{
			int cellValueFast = base.SubsystemTerrain.Terrain.GetCellValueFast(x, y, z);
			int num = Terrain.ExtractContents(cellValueFast);
			if (num != 31)
			{
				if (num != 132)
				{
					return;
				}
				int cellContents = base.SubsystemTerrain.Terrain.GetCellContents(x, y - 1, z);
				if (!BlocksManager.Blocks[cellContents].IsCollidable)
				{
					base.SubsystemTerrain.DestroyCell(0, x, y, z, 0, false, false, null);
				}
			}
			else
			{
				Point3 point = CellFace.FaceToPoint3(Terrain.ExtractData(cellValueFast));
				int x2 = x - point.X;
				int y2 = y - point.Y;
				int z2 = z - point.Z;
				int cellContents2 = base.SubsystemTerrain.Terrain.GetCellContents(x2, y2, z2);
				if (!BlocksManager.Blocks[cellContents2].IsCollidable)
				{
					base.SubsystemTerrain.DestroyCell(0, x, y, z, 0, false, false, null);
					return;
				}
			}
		}

		// Token: 0x06001028 RID: 4136 RVA: 0x000A0CCE File Offset: 0x0009EECE
		public override void OnBlockAdded(int value, int oldValue, int x, int y, int z)
		{
			this.AddTorch(value, x, y, z);
		}

		// Token: 0x06001029 RID: 4137 RVA: 0x000A0CDC File Offset: 0x0009EEDC
		public override void OnBlockRemoved(int value, int newValue, int x, int y, int z)
		{
			this.RemoveTorch(x, y, z);
		}

		// Token: 0x0600102A RID: 4138 RVA: 0x000A0CE9 File Offset: 0x0009EEE9
		public override void OnBlockModified(int value, int oldValue, int x, int y, int z)
		{
			this.RemoveTorch(x, y, z);
			this.AddTorch(value, x, y, z);
		}

		// Token: 0x0600102B RID: 4139 RVA: 0x000A0D02 File Offset: 0x0009EF02
		public override void OnBlockGenerated(int value, int x, int y, int z, bool isLoaded)
		{
			this.AddTorch(value, x, y, z);
		}

		// Token: 0x0600102C RID: 4140 RVA: 0x000A0D10 File Offset: 0x0009EF10
		public override void OnChunkDiscarding(TerrainChunk chunk)
		{
			List<Point3> list = new List<Point3>();
			foreach (Point3 key in this.m_particleSystemsByCell.Keys)
			{
				if (key.X >= chunk.Origin.X && key.X < chunk.Origin.X + 16 && key.Z >= chunk.Origin.Y && key.Z < chunk.Origin.Y + 16)
				{
					list.Add(key);
				}
			}
			foreach (Point3 item in list)
			{
				this.RemoveTorch(item.X, item.Y, item.Z);
			}
		}

		// Token: 0x0600102D RID: 4141 RVA: 0x000A0E14 File Offset: 0x0009F014
		public override void Load(ValuesDictionary valuesDictionary)
		{
			base.Load(valuesDictionary);
			this.m_subsystemParticles = base.Project.FindSubsystem<SubsystemParticles>(true);
		}

		// Token: 0x0600102E RID: 4142 RVA: 0x000A0E30 File Offset: 0x0009F030
		public void AddTorch(int value, int x, int y, int z)
		{
			int num = Terrain.ExtractContents(value);
			Vector3 v;
			float size;
			if (num != 31)
			{
				if (num != 132)
				{
					v = new Vector3(0.5f, 0.2f, 0.5f);
					size = 0.2f;
				}
				else
				{
					v = new Vector3(0.5f, 0.1f, 0.5f);
					size = 0.1f;
				}
			}
			else
			{
				switch (Terrain.ExtractData(value))
				{
				case 0:
					v = new Vector3(0.5f, 0.58f, 0.27f);
					break;
				case 1:
					v = new Vector3(0.27f, 0.58f, 0.5f);
					break;
				case 2:
					v = new Vector3(0.5f, 0.58f, 0.73f);
					break;
				case 3:
					v = new Vector3(0.73f, 0.58f, 0.5f);
					break;
				default:
					v = new Vector3(0.5f, 0.53f, 0.5f);
					break;
				}
				size = 0.15f;
			}
			FireParticleSystem fireParticleSystem = new FireParticleSystem(new Vector3((float)x, (float)y, (float)z) + v, size, 24f);
			this.m_subsystemParticles.AddParticleSystem(fireParticleSystem);
			this.m_particleSystemsByCell[new Point3(x, y, z)] = fireParticleSystem;
		}

		// Token: 0x0600102F RID: 4143 RVA: 0x000A0F74 File Offset: 0x0009F174
		public void RemoveTorch(int x, int y, int z)
		{
			Point3 key = new Point3(x, y, z);
			FireParticleSystem particleSystem = this.m_particleSystemsByCell[key];
			this.m_subsystemParticles.RemoveParticleSystem(particleSystem);
			this.m_particleSystemsByCell.Remove(key);
		}

		// Token: 0x040009AE RID: 2478
		public SubsystemParticles m_subsystemParticles;

		// Token: 0x040009AF RID: 2479
		public Dictionary<Point3, FireParticleSystem> m_particleSystemsByCell = new Dictionary<Point3, FireParticleSystem>();
	}
}
