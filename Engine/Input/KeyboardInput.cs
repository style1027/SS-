using System;
using System.Collections.Generic;

namespace Engine.Input
{
	// Token: 0x02000111 RID: 273
	public class KeyboardInput
	{
		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000A23 RID: 2595 RVA: 0x000339A8 File Offset: 0x00031BA8
		// (set) Token: 0x06000A24 RID: 2596 RVA: 0x000339CC File Offset: 0x00031BCC
		public static bool DeletePressed
		{
			get
			{
				bool D = KeyboardInput._DeletePressed;
				bool flag = D;
				if (flag)
				{
					KeyboardInput._DeletePressed = false;
				}
				return D;
			}
			set
			{
				KeyboardInput._DeletePressed = value;
			}
		}

		// Token: 0x06000A25 RID: 2597 RVA: 0x000339D8 File Offset: 0x00031BD8
		public static string GetInput()
		{
			bool flag = KeyboardInput.Chars.Count > 0;
			string result;
			if (flag)
			{
				string str = new string(KeyboardInput.Chars.ToArray());
				KeyboardInput.Chars.Clear();
				result = str;
			}
			else
			{
				result = string.Empty;
			}
			return result;
		}

		// Token: 0x04000462 RID: 1122
		public static List<char> Chars = new List<char>();

		// Token: 0x04000463 RID: 1123
		public static bool _DeletePressed;
	}
}
