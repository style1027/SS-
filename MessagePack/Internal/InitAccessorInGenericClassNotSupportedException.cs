using System;
using System.Runtime.Serialization;

namespace MessagePack.Internal
{
	/// <summary>
	/// Identifies the unsupported scenario of <see href="https://github.com/neuecc/MessagePack-CSharp/issues/1134">an
	/// <see langword="init" /> property accessor within a generic class</see>.
	/// </summary>
	// Token: 0x02000066 RID: 102
	[Serializable]
	internal class InitAccessorInGenericClassNotSupportedException : NotSupportedException
	{
		// Token: 0x06000340 RID: 832 RVA: 0x00015E66 File Offset: 0x00014066
		public InitAccessorInGenericClassNotSupportedException()
		{
		}

		// Token: 0x06000341 RID: 833 RVA: 0x00015E6E File Offset: 0x0001406E
		public InitAccessorInGenericClassNotSupportedException(string message) : base(message)
		{
		}

		// Token: 0x06000342 RID: 834 RVA: 0x00015E77 File Offset: 0x00014077
		public InitAccessorInGenericClassNotSupportedException(string message, Exception inner) : base(message, inner)
		{
		}

		// Token: 0x06000343 RID: 835 RVA: 0x00015E81 File Offset: 0x00014081
		protected InitAccessorInGenericClassNotSupportedException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
