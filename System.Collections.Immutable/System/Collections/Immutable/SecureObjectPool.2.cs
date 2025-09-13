using System;

namespace System.Collections.Immutable
{
	// Token: 0x0200003A RID: 58
	internal class SecureObjectPool<T, TCaller> where TCaller : ISecurePooledObjectUser
	{
		// Token: 0x0600035C RID: 860 RVA: 0x00009029 File Offset: 0x00007229
		public void TryAdd(TCaller caller, SecurePooledObject<T> item)
		{
			if (caller.PoolUserId == item.Owner)
			{
				item.Owner = -1;
				AllocFreeConcurrentStack<SecurePooledObject<T>>.TryAdd(item);
			}
		}

		// Token: 0x0600035D RID: 861 RVA: 0x0000904D File Offset: 0x0000724D
		public bool TryTake(TCaller caller, out SecurePooledObject<T> item)
		{
			if (caller.PoolUserId != -1 && AllocFreeConcurrentStack<SecurePooledObject<T>>.TryTake(out item))
			{
				item.Owner = caller.PoolUserId;
				return true;
			}
			item = null;
			return false;
		}

		// Token: 0x0600035E RID: 862 RVA: 0x00009084 File Offset: 0x00007284
		public SecurePooledObject<T> PrepNew(TCaller caller, T newValue)
		{
			Requires.NotNullAllowStructs<T>(newValue, "newValue");
			return new SecurePooledObject<T>(newValue)
			{
				Owner = caller.PoolUserId
			};
		}
	}
}
