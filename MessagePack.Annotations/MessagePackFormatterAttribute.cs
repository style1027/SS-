using System;

namespace MessagePack
{
	// Token: 0x02000008 RID: 8
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Interface, AllowMultiple = false, Inherited = true)]
	public class MessagePackFormatterAttribute : Attribute
	{
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000013 RID: 19 RVA: 0x0000212F File Offset: 0x0000032F
		// (set) Token: 0x06000014 RID: 20 RVA: 0x00002137 File Offset: 0x00000337
		public Type FormatterType { get; private set; }

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000015 RID: 21 RVA: 0x00002140 File Offset: 0x00000340
		// (set) Token: 0x06000016 RID: 22 RVA: 0x00002148 File Offset: 0x00000348
		public object[] Arguments { get; private set; }

		// Token: 0x06000017 RID: 23 RVA: 0x00002151 File Offset: 0x00000351
		public MessagePackFormatterAttribute(Type formatterType)
		{
			this.FormatterType = formatterType;
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002160 File Offset: 0x00000360
		public MessagePackFormatterAttribute(Type formatterType, params object[] arguments)
		{
			this.FormatterType = formatterType;
			this.Arguments = arguments;
		}
	}
}
