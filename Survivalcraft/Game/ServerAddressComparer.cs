using System;
using System.Collections.Generic;

namespace Game
{
	// Token: 0x02000167 RID: 359
	public class ServerAddressComparer : IEqualityComparer<SimpleServer>
	{
		// Token: 0x060007A0 RID: 1952 RVA: 0x0002E462 File Offset: 0x0002C662
		public bool Equals(SimpleServer x, SimpleServer y)
		{
			return (x == null && y == null) || (x != null && y != null && x.HasSameAddress(y.Address));
		}

		// Token: 0x060007A1 RID: 1953 RVA: 0x0002E480 File Offset: 0x0002C680
		public int GetHashCode(SimpleServer obj)
		{
			int? num;
			if (obj == null)
			{
				num = null;
			}
			else
			{
				string address = obj.Address;
				num = ((address != null) ? new int?(address.GetHashCode()) : null);
			}
			int? num2 = num;
			return num2.GetValueOrDefault();
		}
	}
}
