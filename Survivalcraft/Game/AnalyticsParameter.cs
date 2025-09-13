using System;

namespace Game
{
	// Token: 0x0200026C RID: 620
	public struct AnalyticsParameter
	{
		// Token: 0x06001653 RID: 5715 RVA: 0x000D33EB File Offset: 0x000D15EB
		public AnalyticsParameter(string name, string value)
		{
			this.Name = name;
			this.Value = value;
		}

		// Token: 0x04000EB6 RID: 3766
		public string Name;

		// Token: 0x04000EB7 RID: 3767
		public string Value;
	}
}
