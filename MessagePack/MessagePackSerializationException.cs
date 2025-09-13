using System;
using System.Runtime.Serialization;

namespace MessagePack
{
	/// <summary>
	/// An exception thrown during serializing an object graph or deserializing a messagepack sequence.
	/// </summary>
	// Token: 0x02000021 RID: 33
	[Serializable]
	public class MessagePackSerializationException : Exception
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:MessagePack.MessagePackSerializationException" /> class.
		/// </summary>
		// Token: 0x06000113 RID: 275 RVA: 0x00007B7B File Offset: 0x00005D7B
		public MessagePackSerializationException()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:MessagePack.MessagePackSerializationException" /> class.
		/// </summary>
		/// <param name="message">The exception message.</param>
		// Token: 0x06000114 RID: 276 RVA: 0x00007B83 File Offset: 0x00005D83
		public MessagePackSerializationException(string message) : base(message)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:MessagePack.MessagePackSerializationException" /> class.
		/// </summary>
		/// <param name="message">The exception message.</param>
		/// <param name="inner">The inner exception.</param>
		// Token: 0x06000115 RID: 277 RVA: 0x00007B8C File Offset: 0x00005D8C
		public MessagePackSerializationException(string message, Exception inner) : base(message, inner)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:MessagePack.MessagePackSerializationException" /> class.
		/// </summary>
		/// <param name="info">Serialization info.</param>
		/// <param name="context">Serialization context.</param>
		// Token: 0x06000116 RID: 278 RVA: 0x00007B96 File Offset: 0x00005D96
		protected MessagePackSerializationException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
