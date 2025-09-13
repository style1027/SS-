using System;
using System.Collections.Generic;
using OpenTK.Graphics;
using OpenTK.Input;

namespace OpenTK.Platform
{
	// Token: 0x02000062 RID: 98
	internal abstract class PlatformFactoryBase : IPlatformFactory, IDisposable
	{
		// Token: 0x060006BF RID: 1727 RVA: 0x00017C70 File Offset: 0x00015E70
		public PlatformFactoryBase()
		{
		}

		// Token: 0x060006C0 RID: 1728
		public abstract INativeWindow CreateNativeWindow(int x, int y, int width, int height, string title, GraphicsMode mode, GameWindowFlags options, DisplayDevice device);

		// Token: 0x060006C1 RID: 1729
		public abstract IDisplayDeviceDriver CreateDisplayDeviceDriver();

		// Token: 0x060006C2 RID: 1730
		public abstract IGraphicsContext CreateGLContext(GraphicsMode mode, IWindowInfo window, IGraphicsContext shareContext, bool directRendering, int major, int minor, GraphicsContextFlags flags);

		// Token: 0x060006C3 RID: 1731 RVA: 0x00017C84 File Offset: 0x00015E84
		public virtual IGraphicsContext CreateGLContext(ContextHandle handle, IWindowInfo window, IGraphicsContext shareContext, bool directRendering, int major, int minor, GraphicsContextFlags flags)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060006C4 RID: 1732
		public abstract GraphicsContext.GetCurrentContextDelegate CreateGetCurrentGraphicsContext();

		// Token: 0x060006C5 RID: 1733
		public abstract IKeyboardDriver2 CreateKeyboardDriver();

		// Token: 0x060006C6 RID: 1734
		public abstract IMouseDriver2 CreateMouseDriver();

		// Token: 0x060006C7 RID: 1735 RVA: 0x00017C8C File Offset: 0x00015E8C
		public virtual IGamePadDriver CreateGamePadDriver()
		{
			return new MappedGamePadDriver();
		}

		// Token: 0x060006C8 RID: 1736
		public abstract IJoystickDriver2 CreateJoystickDriver();

		// Token: 0x060006C9 RID: 1737 RVA: 0x00017C94 File Offset: 0x00015E94
		[Obsolete]
		public virtual IJoystickDriver CreateLegacyJoystickDriver()
		{
			return new LegacyJoystickDriver();
		}

		// Token: 0x060006CA RID: 1738 RVA: 0x00017C9C File Offset: 0x00015E9C
		public void RegisterResource(IDisposable resource)
		{
			lock (PlatformFactoryBase.sync)
			{
				this.Resources.Add(resource);
			}
		}

		// Token: 0x060006CB RID: 1739 RVA: 0x00017CDC File Offset: 0x00015EDC
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060006CC RID: 1740 RVA: 0x00017CEC File Offset: 0x00015EEC
		protected virtual void Dispose(bool manual)
		{
			if (!this.IsDisposed)
			{
				if (manual)
				{
					lock (PlatformFactoryBase.sync)
					{
						foreach (IDisposable disposable in this.Resources)
						{
							disposable.Dispose();
						}
						this.Resources.Clear();
					}
				}
				this.IsDisposed = true;
			}
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x00017D7C File Offset: 0x00015F7C
		~PlatformFactoryBase()
		{
			this.Dispose(false);
		}

		// Token: 0x040001C8 RID: 456
		private static readonly object sync = new object();

		// Token: 0x040001C9 RID: 457
		private readonly List<IDisposable> Resources = new List<IDisposable>();

		// Token: 0x040001CA RID: 458
		protected bool IsDisposed;
	}
}
