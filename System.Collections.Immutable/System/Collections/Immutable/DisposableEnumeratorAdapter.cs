using System;
using System.Collections.Generic;

namespace System.Collections.Immutable
{
	// Token: 0x0200000E RID: 14
	internal struct DisposableEnumeratorAdapter<T, TEnumerator> : IDisposable where TEnumerator : struct, IEnumerator<T>
	{
		// Token: 0x0600004D RID: 77 RVA: 0x00002CD8 File Offset: 0x00000ED8
		internal DisposableEnumeratorAdapter(TEnumerator enumerator)
		{
			this._enumeratorStruct = enumerator;
			this._enumeratorObject = null;
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00002CE8 File Offset: 0x00000EE8
		internal DisposableEnumeratorAdapter(IEnumerator<T> enumerator)
		{
			this._enumeratorStruct = default(TEnumerator);
			this._enumeratorObject = enumerator;
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600004F RID: 79 RVA: 0x00002CFD File Offset: 0x00000EFD
		public T Current
		{
			get
			{
				if (this._enumeratorObject == null)
				{
					return this._enumeratorStruct.Current;
				}
				return this._enumeratorObject.Current;
			}
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00002D24 File Offset: 0x00000F24
		public bool MoveNext()
		{
			if (this._enumeratorObject == null)
			{
				return this._enumeratorStruct.MoveNext();
			}
			return this._enumeratorObject.MoveNext();
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00002D4B File Offset: 0x00000F4B
		public void Dispose()
		{
			if (this._enumeratorObject != null)
			{
				this._enumeratorObject.Dispose();
				return;
			}
			this._enumeratorStruct.Dispose();
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00002D72 File Offset: 0x00000F72
		public DisposableEnumeratorAdapter<T, TEnumerator> GetEnumerator()
		{
			return this;
		}

		// Token: 0x04000009 RID: 9
		private readonly IEnumerator<T> _enumeratorObject;

		// Token: 0x0400000A RID: 10
		private TEnumerator _enumeratorStruct;
	}
}
