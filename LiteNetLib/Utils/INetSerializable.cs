using System;

namespace LiteNetLib.Utils
{
	// Token: 0x0200002D RID: 45
	public interface INetSerializable
	{
		// Token: 0x0600014B RID: 331
		void Serialize(NetDataWriter writer);

		// Token: 0x0600014C RID: 332
		void Deserialize(NetDataReader reader);
	}
}
