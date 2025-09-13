using System;
using System.Collections.Generic;
using System.Threading;

namespace Engine
{
	// Token: 0x0200008A RID: 138
	public static class Dispatcher
	{
		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x0600055A RID: 1370 RVA: 0x0001EBB4 File Offset: 0x0001CDB4
		public static int MainThreadId
		{
			get
			{
				bool flag = Dispatcher.m_mainThreadId == null;
				if (flag)
				{
					throw new InvalidOperationException("Dispatcher is not initialized.");
				}
				return Dispatcher.m_mainThreadId.Value;
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x0600055B RID: 1371 RVA: 0x0001EBED File Offset: 0x0001CDED
		public static bool IsMainThread
		{
			get
			{
				return Thread.CurrentThread.ManagedThreadId == Dispatcher.MainThreadId;
			}
		}

		// Token: 0x0600055C RID: 1372 RVA: 0x0001EC00 File Offset: 0x0001CE00
		public static void Dispatch(Action action, bool waitUntilCompleted = false)
		{
			bool flag = Dispatcher.m_mainThreadId == null;
			if (flag)
			{
				throw new InvalidOperationException("Dispatcher is not initialized.");
			}
			bool flag2 = Dispatcher.m_mainThreadId.Value == Environment.CurrentManagedThreadId;
			if (flag2)
			{
				action();
			}
			else if (waitUntilCompleted)
			{
				Dispatcher.ActionInfo item = new Dispatcher.ActionInfo
				{
					Action = action,
					Event = new ManualResetEventSlim(false)
				};
				List<Dispatcher.ActionInfo> actionInfos2 = Dispatcher.m_actionInfos;
				lock (actionInfos2)
				{
					Dispatcher.m_actionInfos.Add(item);
				}
				item.Event.Wait();
				item.Event.Dispose();
			}
			else
			{
				List<Dispatcher.ActionInfo> actionInfos3 = Dispatcher.m_actionInfos;
				lock (actionInfos3)
				{
					List<Dispatcher.ActionInfo> actionInfos = Dispatcher.m_actionInfos;
					Dispatcher.ActionInfo actionInfo = new Dispatcher.ActionInfo
					{
						Action = action
					};
					actionInfos.Add(actionInfo);
				}
			}
		}

		// Token: 0x0600055D RID: 1373 RVA: 0x0001ED2C File Offset: 0x0001CF2C
		internal static void Initialize()
		{
			Dispatcher.m_mainThreadId = new int?(Environment.CurrentManagedThreadId);
		}

		// Token: 0x0600055E RID: 1374 RVA: 0x0001ED3E File Offset: 0x0001CF3E
		internal static void Dispose()
		{
		}

		// Token: 0x0600055F RID: 1375 RVA: 0x0001ED44 File Offset: 0x0001CF44
		internal static void BeforeFrame()
		{
			Dispatcher.m_currentActionInfos.Clear();
			List<Dispatcher.ActionInfo> actionInfos = Dispatcher.m_actionInfos;
			lock (actionInfos)
			{
				Dispatcher.m_currentActionInfos.AddRange(Dispatcher.m_actionInfos);
				Dispatcher.m_actionInfos.Clear();
			}
			foreach (Dispatcher.ActionInfo currentActionInfo in Dispatcher.m_currentActionInfos)
			{
				try
				{
					currentActionInfo.Action();
				}
				catch (Exception ex)
				{
					Log.Error("Dispatched action failed. Reason: {0}", new object[]
					{
						ex
					});
				}
				finally
				{
					bool flag2 = currentActionInfo.Event != null;
					if (flag2)
					{
						currentActionInfo.Event.Set();
					}
				}
			}
		}

		// Token: 0x06000560 RID: 1376 RVA: 0x0001EE4C File Offset: 0x0001D04C
		internal static void AfterFrame()
		{
		}

		// Token: 0x04000328 RID: 808
		private static int? m_mainThreadId;

		// Token: 0x04000329 RID: 809
		private static List<Dispatcher.ActionInfo> m_actionInfos = new List<Dispatcher.ActionInfo>();

		// Token: 0x0400032A RID: 810
		private static List<Dispatcher.ActionInfo> m_currentActionInfos = new List<Dispatcher.ActionInfo>();

		// Token: 0x02000176 RID: 374
		private struct ActionInfo
		{
			// Token: 0x04000698 RID: 1688
			public Action Action;

			// Token: 0x04000699 RID: 1689
			public ManualResetEventSlim Event;
		}
	}
}
