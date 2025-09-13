using System;

namespace Engine.Serialization
{
	// Token: 0x020000C7 RID: 199
	public interface IHumanReadableConverter
	{
		// Token: 0x060008AA RID: 2218
		string ConvertToString(object value);

		// Token: 0x060008AB RID: 2219
		object ConvertFromString(Type type, string data);
	}
}
