using System;
using System.Runtime.InteropServices;

namespace System.Runtime.CompilerServices
{
	/// <summary>Provides a type that can be used to configure how awaits on an <see cref="T:System.IAsyncDisposable" /> are performed.</summary>
	// Token: 0x02000009 RID: 9
	[StructLayout(LayoutKind.Auto)]
	public readonly struct ConfiguredAsyncDisposable
	{
		// Token: 0x0600000E RID: 14 RVA: 0x000020EB File Offset: 0x000002EB
		internal ConfiguredAsyncDisposable(IAsyncDisposable source, bool continueOnCapturedContext)
		{
			this._source = source;
			this._continueOnCapturedContext = continueOnCapturedContext;
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000020FC File Offset: 0x000002FC
		public ConfiguredValueTaskAwaitable DisposeAsync()
		{
			return this._source.DisposeAsync().ConfigureAwait(this._continueOnCapturedContext);
		}

		// Token: 0x04000003 RID: 3
		private readonly IAsyncDisposable _source;

		// Token: 0x04000004 RID: 4
		private readonly bool _continueOnCapturedContext;
	}
}
