using System;
using System.Runtime.CompilerServices;

namespace System.Collections.Immutable
{
	// Token: 0x0200003C RID: 60
	internal class SecurePooledObject<T>
	{
		// Token: 0x06000361 RID: 865 RVA: 0x000090BF File Offset: 0x000072BF
		internal SecurePooledObject(T newValue)
		{
			Requires.NotNullAllowStructs<T>(newValue, "newValue");
			this._value = newValue;
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000362 RID: 866 RVA: 0x000090D9 File Offset: 0x000072D9
		// (set) Token: 0x06000363 RID: 867 RVA: 0x000090E1 File Offset: 0x000072E1
		internal int Owner
		{
			get
			{
				return this._owner;
			}
			set
			{
				this._owner = value;
			}
		}

		// Token: 0x06000364 RID: 868 RVA: 0x000090EA File Offset: 0x000072EA
		internal T Use<TCaller>(ref TCaller caller) where TCaller : struct, ISecurePooledObjectUser
		{
			if (!this.IsOwned<TCaller>(ref caller))
			{
				Requires.FailObjectDisposed<TCaller>(caller);
			}
			return this._value;
		}

		// Token: 0x06000365 RID: 869 RVA: 0x00009106 File Offset: 0x00007306
		internal bool TryUse<TCaller>(ref TCaller caller, out T value) where TCaller : struct, ISecurePooledObjectUser
		{
			if (this.IsOwned<TCaller>(ref caller))
			{
				value = this._value;
				return true;
			}
			value = default(T);
			return false;
		}

		// Token: 0x06000366 RID: 870 RVA: 0x00009127 File Offset: 0x00007327
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal bool IsOwned<TCaller>(ref TCaller caller) where TCaller : struct, ISecurePooledObjectUser
		{
			return caller.PoolUserId == this._owner;
		}

		// Token: 0x0400003A RID: 58
		private readonly T _value;

		// Token: 0x0400003B RID: 59
		private int _owner;
	}
}
