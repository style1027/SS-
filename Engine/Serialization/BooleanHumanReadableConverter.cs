using System;

namespace Engine.Serialization
{
	// Token: 0x020000AB RID: 171
	[HumanReadableConverter(typeof(bool))]
	internal class BooleanHumanReadableConverter : IHumanReadableConverter
	{
		// Token: 0x06000835 RID: 2101 RVA: 0x0002B588 File Offset: 0x00029788
		public string ConvertToString(object value)
		{
			bool flag = !(bool)value;
			string result;
			if (flag)
			{
				result = "False";
			}
			else
			{
				result = "True";
			}
			return result;
		}

		// Token: 0x06000836 RID: 2102 RVA: 0x0002B5B8 File Offset: 0x000297B8
		public object ConvertFromString(Type type, string data)
		{
			bool flag = string.Equals(data, "True", StringComparison.OrdinalIgnoreCase);
			object result;
			if (flag)
			{
				result = true;
			}
			else
			{
				bool flag2 = string.Equals(data, "False", StringComparison.OrdinalIgnoreCase);
				if (!flag2)
				{
					throw new Exception();
				}
				result = false;
			}
			return result;
		}
	}
}
