using System;
using Engine;

namespace Game
{
	// Token: 0x0200032E RID: 814
	public static class ProgressManager
	{
		// Token: 0x17000385 RID: 901
		// (get) Token: 0x06001B0B RID: 6923 RVA: 0x000F9D3C File Offset: 0x000F7F3C
		// (set) Token: 0x06001B0C RID: 6924 RVA: 0x000F9D43 File Offset: 0x000F7F43
		public static string OperationName { get; set; }

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x06001B0D RID: 6925 RVA: 0x000F9D4B File Offset: 0x000F7F4B
		// (set) Token: 0x06001B0E RID: 6926 RVA: 0x000F9D52 File Offset: 0x000F7F52
		public static float Progress { get; set; }

		// Token: 0x06001B0F RID: 6927 RVA: 0x000F9D5A File Offset: 0x000F7F5A
		public static void UpdateProgress(string operationName, float progress)
		{
			ProgressManager.OperationName = operationName;
			ProgressManager.Progress = MathUtils.Saturate(progress);
		}
	}
}
