using System;
using System.Collections.Generic;

namespace System.Collections.Immutable
{
	// Token: 0x0200000D RID: 13
	internal sealed class DictionaryEnumerator<TKey, TValue> : IDictionaryEnumerator, IEnumerator
	{
		// Token: 0x06000046 RID: 70 RVA: 0x00002C04 File Offset: 0x00000E04
		internal DictionaryEnumerator(IEnumerator<KeyValuePair<TKey, TValue>> inner)
		{
			Requires.NotNull<IEnumerator<KeyValuePair<TKey, TValue>>>(inner, "inner");
			this._inner = inner;
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000047 RID: 71 RVA: 0x00002C20 File Offset: 0x00000E20
		public DictionaryEntry Entry
		{
			get
			{
				KeyValuePair<TKey, TValue> keyValuePair = this._inner.Current;
				object key = keyValuePair.Key;
				keyValuePair = this._inner.Current;
				return new DictionaryEntry(key, keyValuePair.Value);
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000048 RID: 72 RVA: 0x00002C64 File Offset: 0x00000E64
		public object Key
		{
			get
			{
				KeyValuePair<TKey, TValue> keyValuePair = this._inner.Current;
				return keyValuePair.Key;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000049 RID: 73 RVA: 0x00002C8C File Offset: 0x00000E8C
		public object Value
		{
			get
			{
				KeyValuePair<TKey, TValue> keyValuePair = this._inner.Current;
				return keyValuePair.Value;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600004A RID: 74 RVA: 0x00002CB1 File Offset: 0x00000EB1
		public object Current
		{
			get
			{
				return this.Entry;
			}
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00002CBE File Offset: 0x00000EBE
		public bool MoveNext()
		{
			return this._inner.MoveNext();
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00002CCB File Offset: 0x00000ECB
		public void Reset()
		{
			this._inner.Reset();
		}

		// Token: 0x04000008 RID: 8
		private readonly IEnumerator<KeyValuePair<TKey, TValue>> _inner;
	}
}
