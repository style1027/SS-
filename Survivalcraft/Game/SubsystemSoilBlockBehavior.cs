using System;
using System.Collections.Generic;
using Engine;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001FD RID: 509
	public class SubsystemSoilBlockBehavior : SubsystemPollableBlockBehavior, IUpdateable
	{
		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000FA3 RID: 4003 RVA: 0x0009D2EB File Offset: 0x0009B4EB
		public override int[] HandledBlocks
		{
			get
			{
				return new int[]
				{
					168
				};
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06000FA4 RID: 4004 RVA: 0x0009D2FB File Offset: 0x0009B4FB
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x06000FA5 RID: 4005 RVA: 0x0009D300 File Offset: 0x0009B500
		public override void OnCollide(CellFace cellFace, float velocity, ComponentBody componentBody)
		{
			if (componentBody.Mass > 20f && componentBody.CrouchFactor == 0f)
			{
				Vector3 velocity2 = componentBody.Velocity;
				if (velocity2.Y < -3f || (velocity2.Y < 0f && this.m_random.Float(0f, 1f) < 1.5f * this.m_subsystemTime.GameTimeDelta && velocity2.LengthSquared() > 1f))
				{
					this.m_toDegrade[cellFace.Point] = true;
				}
			}
		}

		// Token: 0x06000FA6 RID: 4006 RVA: 0x0009D394 File Offset: 0x0009B594
		public override void OnPoll(int value, int x, int y, int z, int pollPass)
		{
			bool hydration = SoilBlock.GetHydration(Terrain.ExtractData(value));
			if (this.DetermineHydration(x, y, z, 3))
			{
				if (!hydration)
				{
					this.m_toHydrate[new Point3(x, y, z)] = true;
					return;
				}
			}
			else if (hydration)
			{
				this.m_toHydrate[new Point3(x, y, z)] = false;
			}
		}

		// Token: 0x06000FA7 RID: 4007 RVA: 0x0009D3EC File Offset: 0x0009B5EC
		public override void OnNeighborBlockChanged(int x, int y, int z, int neighborX, int neighborY, int neighborZ)
		{
			int cellValue = base.SubsystemTerrain.Terrain.GetCellValue(x, y + 1, z);
			if (this.DegradesSoilIfOnTopOfIt(cellValue))
			{
				int cellValue2 = base.SubsystemTerrain.Terrain.GetCellValue(x, y, z);
				base.SubsystemTerrain.ChangeCell(x, y, z, Terrain.ReplaceContents(cellValue2, 2), true, null);
			}
		}

		// Token: 0x06000FA8 RID: 4008 RVA: 0x0009D443 File Offset: 0x0009B643
		public override void Load(ValuesDictionary valuesDictionary)
		{
			base.Load(valuesDictionary);
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
		}

		// Token: 0x06000FA9 RID: 4009 RVA: 0x0009D460 File Offset: 0x0009B660
		public void Update(float dt)
		{
			if (this.m_subsystemTime.PeriodicGameTimeEvent(2.5, 0.0))
			{
				foreach (Point3 key2 in this.m_toDegrade.Keys)
				{
					if (base.SubsystemTerrain.Terrain.GetCellContents(key2.X, key2.Y, key2.Z) == 168)
					{
						int cellValue = base.SubsystemTerrain.Terrain.GetCellValue(key2.X, key2.Y, key2.Z);
						base.SubsystemTerrain.ChangeCell(key2.X, key2.Y, key2.Z, Terrain.ReplaceContents(cellValue, 2), true, null);
					}
				}
				this.m_toDegrade.Clear();
			}
			if (this.m_subsystemTime.PeriodicGameTimeEvent(10.0, 0.0))
			{
				foreach (KeyValuePair<Point3, bool> item in this.m_toHydrate)
				{
					Point3 key3 = item.Key;
					bool value = item.Value;
					int cellValue2 = base.SubsystemTerrain.Terrain.GetCellValue(key3.X, key3.Y, key3.Z);
					if (Terrain.ExtractContents(cellValue2) == 168)
					{
						int data = SoilBlock.SetHydration(Terrain.ExtractData(cellValue2), value);
						int value2 = Terrain.ReplaceData(cellValue2, data);
						base.SubsystemTerrain.ChangeCell(key3.X, key3.Y, key3.Z, value2, true, null);
					}
				}
				this.m_toHydrate.Clear();
			}
		}

		// Token: 0x06000FAA RID: 4010 RVA: 0x0009D648 File Offset: 0x0009B848
		public bool DegradesSoilIfOnTopOfIt(int value)
		{
			int num = Terrain.ExtractContents(value);
			Block block = BlocksManager.Blocks[num];
			return !block.IsFaceTransparent(base.SubsystemTerrain, 5, value) && block.IsCollidable;
		}

		// Token: 0x06000FAB RID: 4011 RVA: 0x0009D67C File Offset: 0x0009B87C
		public bool DetermineHydration(int x, int y, int z, int steps)
		{
			if (steps > 0 && y > 0 && y < 254)
			{
				if (this.DetermineHydrationHelper(x - 1, y, z, steps - 1))
				{
					return true;
				}
				if (this.DetermineHydrationHelper(x + 1, y, z, steps - 1))
				{
					return true;
				}
				if (this.DetermineHydrationHelper(x, y, z - 1, steps - 1))
				{
					return true;
				}
				if (this.DetermineHydrationHelper(x, y, z + 1, steps - 1))
				{
					return true;
				}
				if (steps >= 2)
				{
					if (this.DetermineHydrationHelper(x, y - 1, z, steps - 2))
					{
						return true;
					}
					if (this.DetermineHydrationHelper(x, y + 1, z, steps - 2))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06000FAC RID: 4012 RVA: 0x0009D718 File Offset: 0x0009B918
		public bool DetermineHydrationHelper(int x, int y, int z, int steps)
		{
			int cellValueFast = base.SubsystemTerrain.Terrain.GetCellValueFast(x, y, z);
			int num = Terrain.ExtractContents(cellValueFast);
			int data = Terrain.ExtractData(cellValueFast);
			if (num != 18)
			{
				if (num == 168)
				{
					if (SoilBlock.GetHydration(data))
					{
						return this.DetermineHydration(x, y, z, steps);
					}
				}
				return num == 2 && this.DetermineHydration(x, y, z, steps);
			}
			return true;
		}

		// Token: 0x0400095B RID: 2395
		public SubsystemTime m_subsystemTime;

		// Token: 0x0400095C RID: 2396
		public Game.Random m_random = new Game.Random();

		// Token: 0x0400095D RID: 2397
		public Dictionary<Point3, bool> m_toDegrade = new Dictionary<Point3, bool>();

		// Token: 0x0400095E RID: 2398
		public Dictionary<Point3, bool> m_toHydrate = new Dictionary<Point3, bool>();
	}
}
