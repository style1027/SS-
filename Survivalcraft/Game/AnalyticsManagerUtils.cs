using System;
using System.Collections.Generic;
using Engine;

namespace Game
{
	// Token: 0x0200026B RID: 619
	public static class AnalyticsManagerUtils
	{
		// Token: 0x06001650 RID: 5712 RVA: 0x000D31A4 File Offset: 0x000D13A4
		public static string AbbreviateStackTrace(string stackTrace)
		{
			stackTrace = stackTrace.Replace("System.Collections.Generic.", "");
			stackTrace = stackTrace.Replace("System.Collections.", "");
			stackTrace = stackTrace.Replace("System.IO.", "");
			stackTrace = stackTrace.Replace("Engine.Audio.", "");
			stackTrace = stackTrace.Replace("Engine.Input.", "");
			stackTrace = stackTrace.Replace("Engine.Graphics.", "");
			stackTrace = stackTrace.Replace("Engine.", "");
			if (stackTrace.StartsWith("Engine."))
			{
				stackTrace = stackTrace.Substring("Engine.".Length);
			}
			if (stackTrace.StartsWith("Game."))
			{
				stackTrace = stackTrace.Substring("Game.".Length);
			}
			if (stackTrace.StartsWith("System."))
			{
				stackTrace = stackTrace.Substring("System.".Length);
			}
			return stackTrace;
		}

		// Token: 0x06001651 RID: 5713 RVA: 0x000D3290 File Offset: 0x000D1490
		public static string[] SplitStackTrace(string stackTrace)
		{
			List<string> list = new List<string>();
			do
			{
				string text = stackTrace.Substring(0, MathUtils.Min(stackTrace.Length, 254));
				list.Add(text);
				stackTrace = stackTrace.Remove(0, text.Length);
			}
			while (stackTrace.Length > 0 && list.Count < 4);
			return list.ToArray();
		}

		// Token: 0x06001652 RID: 5714 RVA: 0x000D32EC File Offset: 0x000D14EC
		public static AnalyticsParameter[] CreateAnalyticsParametersForError(string message, Exception error)
		{
			string text = ExceptionManager.MakeFullErrorMessage(message, error);
			if (text.Length > 254)
			{
				text = text.Substring(0, 254);
			}
			string[] array = AnalyticsManagerUtils.SplitStackTrace(AnalyticsManagerUtils.AbbreviateStackTrace(error.StackTrace));
			return new AnalyticsParameter[]
			{
				new AnalyticsParameter("FullMessage", text),
				new AnalyticsParameter("StackTrace1", (array.Length >= 1) ? array[0] : string.Empty),
				new AnalyticsParameter("StackTrace2", (array.Length >= 2) ? array[1] : string.Empty),
				new AnalyticsParameter("StackTrace3", (array.Length >= 3) ? array[2] : string.Empty),
				new AnalyticsParameter("StackTrace4", (array.Length >= 4) ? array[3] : string.Empty),
				new AnalyticsParameter("Time", DateTime.Now.ToString("HH:mm:ss.fff"))
			};
		}
	}
}
