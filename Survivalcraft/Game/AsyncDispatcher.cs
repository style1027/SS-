using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace Game
{
	// Token: 0x02000185 RID: 389
	public static class AsyncDispatcher
	{
		// Token: 0x060009BC RID: 2492 RVA: 0x00063A64 File Offset: 0x00061C64
		public static void Update()
		{
			if (ScreensManager.CurrentScreen == null)
			{
				return;
			}
			AsyncDispatcher.ITask tsk;
			while (AsyncDispatcher.actions.TryDequeue(out tsk))
			{
				try
				{
					if (!tsk.Update())
					{
						AsyncDispatcher.toAdd.Add(tsk);
					}
					continue;
				}
				catch
				{
					continue;
				}
				break;
			}
			foreach (AsyncDispatcher.ITask tsk2 in AsyncDispatcher.toAdd)
			{
				AsyncDispatcher.Dispatch(tsk2);
			}
			AsyncDispatcher.toAdd.Clear();
		}

		// Token: 0x060009BD RID: 2493 RVA: 0x00063AFC File Offset: 0x00061CFC
		public static void Dispatch(Action action)
		{
			AsyncDispatcher.Dispatch(new AsyncDispatcher.SimpleTask(action));
		}

		// Token: 0x060009BE RID: 2494 RVA: 0x00063B09 File Offset: 0x00061D09
		public static void Dispatch(Func<IEnumerator<bool>> func)
		{
			AsyncDispatcher.Dispatch(func());
		}

		// Token: 0x060009BF RID: 2495 RVA: 0x00063B16 File Offset: 0x00061D16
		public static void Dispatch(IEnumerator<bool> action)
		{
			AsyncDispatcher.Dispatch(new AsyncDispatcher.Task(action));
		}

		// Token: 0x060009C0 RID: 2496 RVA: 0x00063B23 File Offset: 0x00061D23
		public static void Dispatch(Func<bool> func)
		{
			AsyncDispatcher.Dispatch(new AsyncDispatcher.RepeatTask(func));
		}

		// Token: 0x060009C1 RID: 2497 RVA: 0x00063B30 File Offset: 0x00061D30
		public static void Dispatch(AsyncDispatcher.ITask task)
		{
			AsyncDispatcher.actions.Enqueue(task);
		}

		// Token: 0x040005C7 RID: 1479
		private static ConcurrentQueue<AsyncDispatcher.ITask> actions = new ConcurrentQueue<AsyncDispatcher.ITask>();

		// Token: 0x040005C8 RID: 1480
		private static List<AsyncDispatcher.ITask> toAdd = new List<AsyncDispatcher.ITask>();

		// Token: 0x02000572 RID: 1394
		public interface ITask
		{
			// Token: 0x06002CCF RID: 11471
			bool Update();
		}

		// Token: 0x02000573 RID: 1395
		public class WaitUntil : AsyncDispatcher.ITask
		{
			// Token: 0x06002CD0 RID: 11472 RVA: 0x0015DA11 File Offset: 0x0015BC11
			public WaitUntil(Func<bool> predicate, Action action)
			{
				this.predicate = predicate;
				this.action = action;
			}

			// Token: 0x06002CD1 RID: 11473 RVA: 0x0015DA27 File Offset: 0x0015BC27
			public bool Update()
			{
				if (this.predicate())
				{
					Action action = this.action;
					if (action != null)
					{
						action();
					}
					return true;
				}
				return false;
			}

			// Token: 0x04001E60 RID: 7776
			private Func<bool> predicate;

			// Token: 0x04001E61 RID: 7777
			private Action action;
		}

		// Token: 0x02000574 RID: 1396
		public class SimpleTask : AsyncDispatcher.ITask
		{
			// Token: 0x06002CD2 RID: 11474 RVA: 0x0015DA4A File Offset: 0x0015BC4A
			public SimpleTask(Action action)
			{
				this.action = action;
			}

			// Token: 0x06002CD3 RID: 11475 RVA: 0x0015DA59 File Offset: 0x0015BC59
			public bool Update()
			{
				Action action = this.action;
				if (action != null)
				{
					action();
				}
				return true;
			}

			// Token: 0x04001E62 RID: 7778
			private Action action;
		}

		// Token: 0x02000575 RID: 1397
		public class RepeatTask : AsyncDispatcher.ITask
		{
			// Token: 0x06002CD4 RID: 11476 RVA: 0x0015DA6D File Offset: 0x0015BC6D
			public RepeatTask(Func<bool> func)
			{
				this.func = func;
			}

			// Token: 0x06002CD5 RID: 11477 RVA: 0x0015DA7C File Offset: 0x0015BC7C
			public bool Update()
			{
				return this.func();
			}

			// Token: 0x04001E63 RID: 7779
			private Func<bool> func;
		}

		// Token: 0x02000576 RID: 1398
		public class Task : AsyncDispatcher.ITask
		{
			// Token: 0x06002CD6 RID: 11478 RVA: 0x0015DA89 File Offset: 0x0015BC89
			public Task(IEnumerator<bool> generator)
			{
				this.generator = generator;
			}

			// Token: 0x06002CD7 RID: 11479 RVA: 0x0015DA98 File Offset: 0x0015BC98
			public bool Update()
			{
				if (!this.generator.MoveNext() || this.generator.Current)
				{
					if (this.next == null)
					{
						return true;
					}
					this.generator = this.next.generator;
					this.next = this.next.next;
				}
				return false;
			}

			// Token: 0x06002CD8 RID: 11480 RVA: 0x0015DAEE File Offset: 0x0015BCEE
			public AsyncDispatcher.Task ContinueWith(IEnumerator<bool> generator)
			{
				this.next = new AsyncDispatcher.Task(generator);
				return this.next;
			}

			// Token: 0x04001E64 RID: 7780
			private IEnumerator<bool> generator;

			// Token: 0x04001E65 RID: 7781
			private AsyncDispatcher.Task next;
		}
	}
}
