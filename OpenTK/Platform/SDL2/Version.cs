using System;

namespace OpenTK.Platform.SDL2
{
	// Token: 0x020005E2 RID: 1506
	internal struct Version
	{
		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x060046EA RID: 18154 RVA: 0x000C33A0 File Offset: 0x000C15A0
		public int Number
		{
			get
			{
				return 1000 * (int)this.Major + (int)(100 * this.Minor) + (int)this.Patch;
			}
		}

		// Token: 0x04005589 RID: 21897
		public byte Major;

		// Token: 0x0400558A RID: 21898
		public byte Minor;

		// Token: 0x0400558B RID: 21899
		public byte Patch;
	}
}
