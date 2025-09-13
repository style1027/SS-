using System;

namespace OpenTK.Platform
{
	// Token: 0x0200004D RID: 77
	public interface IGameWindow : INativeWindow, IDisposable
	{
		// Token: 0x0600055F RID: 1375
		void Run();

		// Token: 0x06000560 RID: 1376
		void Run(double updateRate);

		// Token: 0x06000561 RID: 1377
		void MakeCurrent();

		// Token: 0x06000562 RID: 1378
		void SwapBuffers();

		// Token: 0x14000015 RID: 21
		// (add) Token: 0x06000563 RID: 1379
		// (remove) Token: 0x06000564 RID: 1380
		event EventHandler<EventArgs> Load;

		// Token: 0x14000016 RID: 22
		// (add) Token: 0x06000565 RID: 1381
		// (remove) Token: 0x06000566 RID: 1382
		event EventHandler<EventArgs> Unload;

		// Token: 0x14000017 RID: 23
		// (add) Token: 0x06000567 RID: 1383
		// (remove) Token: 0x06000568 RID: 1384
		event EventHandler<FrameEventArgs> UpdateFrame;

		// Token: 0x14000018 RID: 24
		// (add) Token: 0x06000569 RID: 1385
		// (remove) Token: 0x0600056A RID: 1386
		event EventHandler<FrameEventArgs> RenderFrame;
	}
}
