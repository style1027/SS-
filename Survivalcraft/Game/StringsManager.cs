using System;

namespace Game
{
	// Token: 0x02000358 RID: 856
	public static class StringsManager
	{
		// Token: 0x06001C87 RID: 7303 RVA: 0x00100543 File Offset: 0x000FE743
		public static string GetString(string name)
		{
			return LanguageControl.Get(new string[]
			{
				"Strings",
				name
			});
		}

		// Token: 0x06001C88 RID: 7304 RVA: 0x0010055C File Offset: 0x000FE75C
		public static void LoadStrings()
		{
		}
	}
}
