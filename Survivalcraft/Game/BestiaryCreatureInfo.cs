using System;
using System.Collections.Generic;

namespace Game
{
	// Token: 0x02000275 RID: 629
	public class BestiaryCreatureInfo
	{
		// Token: 0x04000ED4 RID: 3796
		public int Order;

		// Token: 0x04000ED5 RID: 3797
		public string DisplayName;

		// Token: 0x04000ED6 RID: 3798
		public string Description;

		// Token: 0x04000ED7 RID: 3799
		public string ModelName;

		// Token: 0x04000ED8 RID: 3800
		public string TextureOverride;

		// Token: 0x04000ED9 RID: 3801
		public float Mass;

		// Token: 0x04000EDA RID: 3802
		public float AttackResilience;

		// Token: 0x04000EDB RID: 3803
		public float AttackPower;

		// Token: 0x04000EDC RID: 3804
		public float MovementSpeed;

		// Token: 0x04000EDD RID: 3805
		public float JumpHeight;

		// Token: 0x04000EDE RID: 3806
		public bool IsHerding;

		// Token: 0x04000EDF RID: 3807
		public bool CanBeRidden;

		// Token: 0x04000EE0 RID: 3808
		public bool HasSpawnerEgg;

		// Token: 0x04000EE1 RID: 3809
		public List<ComponentLoot.Loot> Loot;
	}
}
