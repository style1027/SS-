using System;

namespace Game
{
	// Token: 0x0200029B RID: 667
	[Flags]
	public enum CreatureCategory
	{
		// Token: 0x04000FF4 RID: 4084
		LandPredator = 1,
		// Token: 0x04000FF5 RID: 4085
		LandOther = 2,
		// Token: 0x04000FF6 RID: 4086
		WaterPredator = 4,
		// Token: 0x04000FF7 RID: 4087
		WaterOther = 8,
		// Token: 0x04000FF8 RID: 4088
		Bird = 16
	}
}
