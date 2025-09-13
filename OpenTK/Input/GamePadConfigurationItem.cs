using System;

namespace OpenTK.Input
{
	// Token: 0x02000B05 RID: 2821
	internal class GamePadConfigurationItem
	{
		// Token: 0x06005993 RID: 22931 RVA: 0x000F31C0 File Offset: 0x000F13C0
		public GamePadConfigurationItem(GamePadConfigurationSource source, GamePadConfigurationTarget target)
		{
			this.Source = source;
			this.Target = target;
		}

		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x06005994 RID: 22932 RVA: 0x000F31D8 File Offset: 0x000F13D8
		// (set) Token: 0x06005995 RID: 22933 RVA: 0x000F31E0 File Offset: 0x000F13E0
		public GamePadConfigurationSource Source
		{
			get
			{
				return this.source;
			}
			private set
			{
				this.source = value;
			}
		}

		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x06005996 RID: 22934 RVA: 0x000F31EC File Offset: 0x000F13EC
		// (set) Token: 0x06005997 RID: 22935 RVA: 0x000F31F4 File Offset: 0x000F13F4
		public GamePadConfigurationTarget Target
		{
			get
			{
				return this.target;
			}
			private set
			{
				this.target = value;
			}
		}

		// Token: 0x0400B4C6 RID: 46278
		private GamePadConfigurationSource source;

		// Token: 0x0400B4C7 RID: 46279
		private GamePadConfigurationTarget target;
	}
}
