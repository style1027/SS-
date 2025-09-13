using System;
using Engine;
using Engine.Input;

namespace Game
{
	// Token: 0x020002BF RID: 703
	public static class ExceptionManager
	{
		// Token: 0x1700030C RID: 780
		// (get) Token: 0x06001895 RID: 6293 RVA: 0x000E5454 File Offset: 0x000E3654
		public static Exception Error
		{
			get
			{
				return ExceptionManager.m_error;
			}
		}

		// Token: 0x06001896 RID: 6294 RVA: 0x000E545C File Offset: 0x000E365C
		public static void ReportExceptionToUser(string additionalMessage, Exception e)
		{
			string arg = ExceptionManager.MakeFullErrorMessage(additionalMessage, e);
			Log.Error(arg + "\n" + e.StackTrace);
			AnalyticsManager.LogError(additionalMessage, e);
		}

		// Token: 0x06001897 RID: 6295 RVA: 0x000E548E File Offset: 0x000E368E
		public static void DrawExceptionScreen()
		{
		}

		// Token: 0x06001898 RID: 6296 RVA: 0x000E5490 File Offset: 0x000E3690
		public static void UpdateExceptionScreen()
		{
		}

		// Token: 0x06001899 RID: 6297 RVA: 0x000E5492 File Offset: 0x000E3692
		public static string MakeFullErrorMessage(Exception e)
		{
			return ExceptionManager.MakeFullErrorMessage(null, e);
		}

		// Token: 0x0600189A RID: 6298 RVA: 0x000E549C File Offset: 0x000E369C
		public static string MakeFullErrorMessage(string additionalMessage, Exception e)
		{
			string text = string.Empty;
			if (!string.IsNullOrEmpty(additionalMessage))
			{
				text = additionalMessage;
			}
			for (Exception ex = e; ex != null; ex = ex.InnerException)
			{
				text = text + ((text.Length > 0) ? Environment.NewLine : string.Empty) + ex.Message;
			}
			return text;
		}

		// Token: 0x0600189B RID: 6299 RVA: 0x000E54EA File Offset: 0x000E36EA
		public static bool CheckContinueKey()
		{
			return Keyboard.IsKeyDown(Key.F12) || Keyboard.IsKeyDown(Key.Back);
		}

		// Token: 0x040010A0 RID: 4256
		public static Exception m_error;
	}
}
