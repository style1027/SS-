using System;

namespace MessagePack
{
	// Token: 0x02000009 RID: 9
	public interface IMessagePackSerializationCallbackReceiver
	{
		// Token: 0x06000019 RID: 25
		void OnBeforeSerialize();

		// Token: 0x0600001A RID: 26
		void OnAfterDeserialize();
	}
}
