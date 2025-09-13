using System;

namespace Engine.Serialization
{
	// Token: 0x020000D0 RID: 208
	public interface ISerializer<T>
	{
		// Token: 0x060008E0 RID: 2272
		void Serialize(InputArchive archive, ref T value);

		// Token: 0x060008E1 RID: 2273
		void Serialize(OutputArchive archive, T value);
	}
}
