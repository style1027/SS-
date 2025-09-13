using System;

namespace OpenTK.Platform.X11
{
	// Token: 0x0200011C RID: 284
	internal struct MotifWmHints
	{
		// Token: 0x06000A9E RID: 2718 RVA: 0x00020C7C File Offset: 0x0001EE7C
		public override string ToString()
		{
			return string.Format("MotifWmHints <flags={0}, functions={1}, decorations={2}, input_mode={3}, status={4}", new object[]
			{
				(MotifFlags)this.flags.ToInt32(),
				(MotifFunctions)this.functions.ToInt32(),
				(MotifDecorations)this.decorations.ToInt32(),
				(MotifInputMode)this.input_mode.ToInt32(),
				this.status.ToInt32()
			});
		}

		// Token: 0x040009FD RID: 2557
		internal IntPtr flags;

		// Token: 0x040009FE RID: 2558
		internal IntPtr functions;

		// Token: 0x040009FF RID: 2559
		internal IntPtr decorations;

		// Token: 0x04000A00 RID: 2560
		internal IntPtr input_mode;

		// Token: 0x04000A01 RID: 2561
		internal IntPtr status;
	}
}
