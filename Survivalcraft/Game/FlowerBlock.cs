using System;
using System.Collections.Generic;

namespace Game
{
	// Token: 0x02000070 RID: 112
	public abstract class FlowerBlock : CrossBlock
	{
		// Token: 0x0600029D RID: 669 RVA: 0x00012546 File Offset: 0x00010746
		public override int GetFaceTextureSlot(int face, int value)
		{
			if (!FlowerBlock.GetIsSmall(Terrain.ExtractData(value)))
			{
				return base.GetFaceTextureSlot(face, value);
			}
			return 11;
		}

		// Token: 0x0600029E RID: 670 RVA: 0x00012560 File Offset: 0x00010760
		public override void GetDropValues(SubsystemTerrain subsystemTerrain, int oldValue, int newValue, int toolLevel, List<BlockDropValue> dropValues, out bool showDebris)
		{
			int data = Terrain.ExtractData(oldValue);
			if (!FlowerBlock.GetIsSmall(data))
			{
				dropValues.Add(new BlockDropValue
				{
					Value = Terrain.MakeBlockValue(Terrain.ExtractContents(oldValue), 0, data),
					Count = 1
				});
			}
			showDebris = true;
		}

		// Token: 0x0600029F RID: 671 RVA: 0x000125AC File Offset: 0x000107AC
		public override int GetShadowStrength(int value)
		{
			if (!FlowerBlock.GetIsSmall(Terrain.ExtractData(value)))
			{
				return this.DefaultShadowStrength;
			}
			return this.DefaultShadowStrength / 2;
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x000125CA File Offset: 0x000107CA
		public static bool GetIsSmall(int data)
		{
			return (data & 1) != 0;
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x000125D2 File Offset: 0x000107D2
		public static int SetIsSmall(int data, bool isSmall)
		{
			if (!isSmall)
			{
				return data & -2;
			}
			return data | 1;
		}
	}
}
