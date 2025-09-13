using System;
using Engine;
using Engine.Media;

namespace Game
{
	// Token: 0x020003C6 RID: 966
	public abstract class ButtonWidget : CanvasWidget
	{
		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x0600202C RID: 8236
		public abstract bool IsClicked { get; }

		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x0600202D RID: 8237
		// (set) Token: 0x0600202E RID: 8238
		public abstract bool IsChecked { get; set; }

		// Token: 0x1700049E RID: 1182
		// (get) Token: 0x0600202F RID: 8239
		// (set) Token: 0x06002030 RID: 8240
		public abstract bool IsAutoCheckingEnabled { get; set; }

		// Token: 0x1700049F RID: 1183
		// (get) Token: 0x06002031 RID: 8241
		// (set) Token: 0x06002032 RID: 8242
		public abstract string Text { get; set; }

		// Token: 0x170004A0 RID: 1184
		// (get) Token: 0x06002033 RID: 8243
		// (set) Token: 0x06002034 RID: 8244
		public abstract BitmapFont Font { get; set; }

		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x06002035 RID: 8245
		// (set) Token: 0x06002036 RID: 8246
		public abstract Color Color { get; set; }
	}
}
