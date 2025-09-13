using System;
using System.Collections.Generic;
using Engine;

namespace Game
{
	// Token: 0x020001D8 RID: 472
	public class SubsystemGrassTrapBlockBehavior : SubsystemBlockBehavior, IUpdateable
	{
		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000E00 RID: 3584 RVA: 0x0008B8C8 File Offset: 0x00089AC8
		public override int[] HandledBlocks
		{
			get
			{
				return new int[]
				{
					87
				};
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000E01 RID: 3585 RVA: 0x0008B8D5 File Offset: 0x00089AD5
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x06000E02 RID: 3586 RVA: 0x0008B8D8 File Offset: 0x00089AD8
		public override void OnCollide(CellFace cellFace, float velocity, ComponentBody componentBody)
		{
			if (cellFace.Face == 4 && componentBody.Mass > 20f)
			{
				Point3 key = new Point3(cellFace.X, cellFace.Y, cellFace.Z);
				SubsystemGrassTrapBlockBehavior.TrapValue value;
				if (!this.m_trapValues.TryGetValue(key, out value))
				{
					value = new SubsystemGrassTrapBlockBehavior.TrapValue();
					this.m_trapValues.Add(key, value);
				}
				value.Damage += 0f - velocity;
			}
		}

		// Token: 0x06000E03 RID: 3587 RVA: 0x0008B94C File Offset: 0x00089B4C
		public void Update(float dt)
		{
			foreach (KeyValuePair<Point3, SubsystemGrassTrapBlockBehavior.TrapValue> trapValue in this.m_trapValues)
			{
				if (trapValue.Value.Damage > 1f)
				{
					for (int i = -1; i <= 1; i++)
					{
						for (int j = -1; j <= 1; j++)
						{
							if (MathUtils.Abs(i) + MathUtils.Abs(j) <= 1 && base.SubsystemTerrain.Terrain.GetCellContents(trapValue.Key.X + i, trapValue.Key.Y, trapValue.Key.Z + j) == 87)
							{
								base.SubsystemTerrain.DestroyCell(0, trapValue.Key.X + i, trapValue.Key.Y, trapValue.Key.Z + j, 0, false, false, null);
							}
						}
					}
					trapValue.Value.Damage = 0f;
				}
				else
				{
					trapValue.Value.Damage -= 0.5f * dt;
				}
				if (trapValue.Value.Damage <= 0f)
				{
					this.m_toRemove.Add(trapValue.Key);
				}
			}
			foreach (Point3 item in this.m_toRemove)
			{
				this.m_trapValues.Remove(item);
			}
			this.m_toRemove.Clear();
		}

		// Token: 0x04000845 RID: 2117
		public Dictionary<Point3, SubsystemGrassTrapBlockBehavior.TrapValue> m_trapValues = new Dictionary<Point3, SubsystemGrassTrapBlockBehavior.TrapValue>();

		// Token: 0x04000846 RID: 2118
		public List<Point3> m_toRemove = new List<Point3>();

		// Token: 0x020005D9 RID: 1497
		public class TrapValue
		{
			// Token: 0x04001FAF RID: 8111
			public float Damage;
		}
	}
}
