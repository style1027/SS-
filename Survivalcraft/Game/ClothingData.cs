using System;
using Engine.Graphics;

namespace Game
{
	// Token: 0x02000291 RID: 657
	public class ClothingData
	{
		// Token: 0x04000FA7 RID: 4007
		public int Index;

		// Token: 0x04000FA8 RID: 4008
		public int DisplayIndex;

		// Token: 0x04000FA9 RID: 4009
		public ClothingSlot Slot;

		// Token: 0x04000FAA RID: 4010
		public float ArmorProtection;

		// Token: 0x04000FAB RID: 4011
		public float Sturdiness;

		// Token: 0x04000FAC RID: 4012
		public float Insulation;

		// Token: 0x04000FAD RID: 4013
		public float MovementSpeedFactor;

		// Token: 0x04000FAE RID: 4014
		public float SteedMovementSpeedFactor;

		// Token: 0x04000FAF RID: 4015
		public float DensityModifier;

		// Token: 0x04000FB0 RID: 4016
		public Texture2D Texture;

		// Token: 0x04000FB1 RID: 4017
		public string DisplayName;

		// Token: 0x04000FB2 RID: 4018
		public string Description;

		// Token: 0x04000FB3 RID: 4019
		public string ImpactSoundsFolder;

		// Token: 0x04000FB4 RID: 4020
		public bool IsOuter;

		// Token: 0x04000FB5 RID: 4021
		public bool CanBeDyed;

		// Token: 0x04000FB6 RID: 4022
		public int Layer;

		// Token: 0x04000FB7 RID: 4023
		public int PlayerLevelRequired;
	}
}
