using System;

namespace Game
{
	// Token: 0x02000299 RID: 665
	public class CraftingRecipe
	{
		// Token: 0x04000FE1 RID: 4065
		public const int MaxSize = 3;

		// Token: 0x04000FE2 RID: 4066
		public int ResultValue;

		// Token: 0x04000FE3 RID: 4067
		public int ResultCount;

		// Token: 0x04000FE4 RID: 4068
		public int RemainsValue;

		// Token: 0x04000FE5 RID: 4069
		public int RemainsCount;

		// Token: 0x04000FE6 RID: 4070
		public float RequiredHeatLevel;

		// Token: 0x04000FE7 RID: 4071
		public float RequiredPlayerLevel;

		// Token: 0x04000FE8 RID: 4072
		public string[] Ingredients = new string[9];

		// Token: 0x04000FE9 RID: 4073
		public string Description;

		// Token: 0x04000FEA RID: 4074
		public string Message;

		// Token: 0x04000FEB RID: 4075
		public bool IsAdHocCraftingRecipe;
	}
}
