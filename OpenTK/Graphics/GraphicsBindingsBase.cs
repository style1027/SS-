using System;

namespace OpenTK.Graphics
{
	// Token: 0x020001AE RID: 430
	public abstract class GraphicsBindingsBase : BindingsBase
	{
		// Token: 0x06000B16 RID: 2838 RVA: 0x00025EC0 File Offset: 0x000240C0
		protected override IntPtr GetAddress(string funcname)
		{
			IGraphicsContextInternal graphicsContextInternal = GraphicsContext.CurrentContext as IGraphicsContextInternal;
			if (graphicsContextInternal == null)
			{
				throw new GraphicsContextMissingException();
			}
			if (graphicsContextInternal == null)
			{
				return IntPtr.Zero;
			}
			return graphicsContextInternal.GetAddress(funcname);
		}

		// Token: 0x06000B17 RID: 2839 RVA: 0x00025EF4 File Offset: 0x000240F4
		internal unsafe override void LoadEntryPoints()
		{
			IGraphicsContext currentContext = GraphicsContext.CurrentContext;
			if (currentContext == null)
			{
				throw new GraphicsContextMissingException();
			}
			IGraphicsContextInternal graphicsContextInternal = currentContext as IGraphicsContextInternal;
			fixed (byte* entryPointNamesInstance = this._EntryPointNamesInstance)
			{
				for (int i = 0; i < this._EntryPointsInstance.Length; i++)
				{
					this._EntryPointsInstance[i] = graphicsContextInternal.GetAddress(new IntPtr((void*)((byte*)entryPointNamesInstance + this._EntryPointNameOffsetsInstance[i])));
				}
			}
		}

		// Token: 0x040011FD RID: 4605
		[Obsolete("Not used - this field remains for 1.1 API compatibility")]
		protected IntPtr[] EntryPointsInstance;

		// Token: 0x040011FE RID: 4606
		[Obsolete("Not used - this field remains for 1.1 API compatibility")]
		protected string[] EntryPointNamesInstance;

		// Token: 0x040011FF RID: 4607
		internal IntPtr[] _EntryPointsInstance;

		// Token: 0x04001200 RID: 4608
		internal byte[] _EntryPointNamesInstance;

		// Token: 0x04001201 RID: 4609
		internal int[] _EntryPointNameOffsetsInstance;
	}
}
