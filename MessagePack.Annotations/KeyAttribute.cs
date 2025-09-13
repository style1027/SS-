using System;

namespace MessagePack
{
	// Token: 0x02000004 RID: 4
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
	public class KeyAttribute : Attribute
	{
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000005 RID: 5 RVA: 0x00002086 File Offset: 0x00000286
		// (set) Token: 0x06000006 RID: 6 RVA: 0x0000208E File Offset: 0x0000028E
		public int? IntKey { get; private set; }

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000007 RID: 7 RVA: 0x00002097 File Offset: 0x00000297
		// (set) Token: 0x06000008 RID: 8 RVA: 0x0000209F File Offset: 0x0000029F
		public string StringKey { get; private set; }

		// Token: 0x06000009 RID: 9 RVA: 0x000020A8 File Offset: 0x000002A8
		public KeyAttribute(int x)
		{
			this.IntKey = new int?(x);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000020BC File Offset: 0x000002BC
		public KeyAttribute(string x)
		{
			this.StringKey = x;
		}
	}
}
