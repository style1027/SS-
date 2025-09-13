using System;
using System.Diagnostics;
using OpenTK.Graphics;
using OpenTK.Graphics.ES11;
using OpenTK.Graphics.ES20;
using OpenTK.Graphics.ES30;

namespace OpenTK.Platform
{
	// Token: 0x02000029 RID: 41
	internal abstract class EmbeddedGraphicsContext : GraphicsContextBase
	{
		// Token: 0x060004A1 RID: 1185 RVA: 0x0001381C File Offset: 0x00011A1C
		public override void LoadAll()
		{
			Stopwatch.StartNew();
			new OpenTK.Graphics.ES11.GL().LoadEntryPoints();
			new OpenTK.Graphics.ES20.GL().LoadEntryPoints();
			new OpenTK.Graphics.ES30.GL().LoadEntryPoints();
		}
	}
}
