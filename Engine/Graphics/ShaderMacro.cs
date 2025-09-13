using System;

namespace Engine.Graphics
{
	// Token: 0x02000141 RID: 321
	public class ShaderMacro
	{
		// Token: 0x06000C0B RID: 3083 RVA: 0x0003CFA5 File Offset: 0x0003B1A5
		public ShaderMacro(string name) : this(name, string.Empty)
		{
		}

		// Token: 0x06000C0C RID: 3084 RVA: 0x0003CFB8 File Offset: 0x0003B1B8
		public ShaderMacro(string name, string value)
		{
			bool flag = string.IsNullOrEmpty(name);
			if (flag)
			{
				throw new ArgumentNullException("name");
			}
			bool flag2 = value == null;
			if (flag2)
			{
				throw new ArgumentNullException("value");
			}
			for (int i = 0; i < name.Length; i++)
			{
				bool flag3 = (i == 0 && ShaderMacro.m_nameChars1.IndexOf(name[i]) == -1) || (i > 0 && ShaderMacro.m_nameChars2.IndexOf(name[i]) == -1);
				if (flag3)
				{
					throw new ArgumentException("Invalid shader macro name.");
				}
			}
			bool flag4 = value.IndexOf('\n') != -1 || (value.Length > 0 && (char.IsWhiteSpace(value[0]) || char.IsWhiteSpace(value[value.Length - 1])));
			if (flag4)
			{
				throw new ArgumentException("Invalid shader macro value.");
			}
			this.Name = name;
			this.Value = value;
		}

		// Token: 0x04000577 RID: 1399
		private static string m_nameChars1 = "_abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";

		// Token: 0x04000578 RID: 1400
		private static string m_nameChars2 = "_abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

		// Token: 0x04000579 RID: 1401
		public readonly string Name;

		// Token: 0x0400057A RID: 1402
		public readonly string Value;
	}
}
