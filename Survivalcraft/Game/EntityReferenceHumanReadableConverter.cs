using System;
using Engine.Serialization;

namespace Game
{
	// Token: 0x020002BC RID: 700
	[HumanReadableConverter(typeof(EntityReference))]
	public class EntityReferenceHumanReadableConverter : IHumanReadableConverter
	{
		// Token: 0x0600188F RID: 6287 RVA: 0x000E53D0 File Offset: 0x000E35D0
		public string ConvertToString(object value)
		{
			return ((EntityReference)value).ReferenceString;
		}

		// Token: 0x06001890 RID: 6288 RVA: 0x000E53EB File Offset: 0x000E35EB
		public object ConvertFromString(Type type, string data)
		{
			return EntityReference.FromReferenceString(data);
		}
	}
}
