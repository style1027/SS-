using System;
using System.Runtime.Serialization;

namespace MessagePack
{
	// Token: 0x02000015 RID: 21
	[Serializable]
	public class FormatterNotRegisteredException : MessagePackSerializationException
	{
		// Token: 0x060000E3 RID: 227 RVA: 0x00006A59 File Offset: 0x00004C59
		public FormatterNotRegisteredException(string message) : base(message)
		{
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00006A62 File Offset: 0x00004C62
		protected FormatterNotRegisteredException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
