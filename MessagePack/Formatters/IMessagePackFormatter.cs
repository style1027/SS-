using System;
using System.ComponentModel;

namespace MessagePack.Formatters
{
	/// <summary>
	/// A base interface for <see cref="T:MessagePack.Formatters.IMessagePackFormatter`1" /> so that all generic implementations
	/// can be detected by a common base type.
	/// </summary>
	// Token: 0x02000107 RID: 263
	[EditorBrowsable(EditorBrowsableState.Never)]
	public interface IMessagePackFormatter
	{
	}
}
