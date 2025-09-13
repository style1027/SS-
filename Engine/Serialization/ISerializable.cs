using System;

namespace Engine.Serialization
{
	// Token: 0x020000CF RID: 207
	public interface ISerializable
	{
		// Token: 0x060008DE RID: 2270
		void Serialize(InputArchive archive);

		// Token: 0x060008DF RID: 2271
		void Serialize(OutputArchive archive);
	}
}
