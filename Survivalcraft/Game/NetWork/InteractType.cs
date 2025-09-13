using System;

namespace Game.NetWork
{
	// Token: 0x02000467 RID: 1127
	[Flags]
	public enum InteractType : byte
	{
		// Token: 0x040019B3 RID: 6579
		None = 0,
		// Token: 0x040019B4 RID: 6580
		Interact = 1,
		// Token: 0x040019B5 RID: 6581
		Hit = 2,
		// Token: 0x040019B6 RID: 6582
		Aim = 4,
		// Token: 0x040019B7 RID: 6583
		Dig = 8,
		// Token: 0x040019B8 RID: 6584
		EndDig = 16,
		// Token: 0x040019B9 RID: 6585
		EndAim = 32,
		// Token: 0x040019BA RID: 6586
		CancelAim = 64
	}
}
