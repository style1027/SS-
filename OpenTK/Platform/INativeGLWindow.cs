using System;
using System.Drawing;
using OpenTK.Graphics;
using OpenTK.Input;

namespace OpenTK.Platform
{
	// Token: 0x02000066 RID: 102
	[Obsolete]
	internal interface INativeGLWindow : IDisposable
	{
		// Token: 0x060006E7 RID: 1767
		void CreateWindow(int width, int height, GraphicsMode mode, int major, int minor, GraphicsContextFlags flags, out IGraphicsContext context);

		// Token: 0x060006E8 RID: 1768
		void DestroyWindow();

		// Token: 0x060006E9 RID: 1769
		void ProcessEvents();

		// Token: 0x060006EA RID: 1770
		Point PointToClient(Point point);

		// Token: 0x060006EB RID: 1771
		Point PointToScreen(Point point);

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x060006EC RID: 1772
		bool Exists { get; }

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x060006ED RID: 1773
		IWindowInfo WindowInfo { get; }

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x060006EE RID: 1774
		// (set) Token: 0x060006EF RID: 1775
		string Title { get; set; }

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x060006F0 RID: 1776
		// (set) Token: 0x060006F1 RID: 1777
		bool Visible { get; set; }

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x060006F2 RID: 1778
		bool IsIdle { get; }

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x060006F3 RID: 1779
		IInputDriver InputDriver { get; }

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x060006F4 RID: 1780
		// (set) Token: 0x060006F5 RID: 1781
		WindowState WindowState { get; set; }

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x060006F6 RID: 1782
		// (set) Token: 0x060006F7 RID: 1783
		WindowBorder WindowBorder { get; set; }

		// Token: 0x14000031 RID: 49
		// (add) Token: 0x060006F8 RID: 1784
		// (remove) Token: 0x060006F9 RID: 1785
		event CreateEvent Create;

		// Token: 0x14000032 RID: 50
		// (add) Token: 0x060006FA RID: 1786
		// (remove) Token: 0x060006FB RID: 1787
		event DestroyEvent Destroy;
	}
}
