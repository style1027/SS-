using System;
using System.Diagnostics;
using OpenTK.Graphics;
using OpenTK.Graphics.ES11;
using OpenTK.Graphics.ES20;
using OpenTK.Graphics.ES30;
using OpenTK.Graphics.OpenGL;
using OpenTK.Graphics.OpenGL4;

namespace OpenTK.Platform
{
	// Token: 0x02000069 RID: 105
	internal abstract class DesktopGraphicsContext : GraphicsContextBase
	{
		// Token: 0x06000704 RID: 1796 RVA: 0x0001821C File Offset: 0x0001641C
		public override void LoadAll()
		{
			Stopwatch.StartNew();
			new OpenTK.Graphics.OpenGL.GL().LoadEntryPoints();
			new OpenTK.Graphics.OpenGL4.GL().LoadEntryPoints();
			new OpenTK.Graphics.ES11.GL().LoadEntryPoints();
			new OpenTK.Graphics.ES20.GL().LoadEntryPoints();
			new OpenTK.Graphics.ES30.GL().LoadEntryPoints();
		}
	}
}
