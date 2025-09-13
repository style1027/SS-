using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Engine;

namespace TerminalEntry
{
	// Token: 0x0200000F RID: 15
	public class TerminalLogSink : ILogSink
	{
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600006A RID: 106 RVA: 0x00002377 File Offset: 0x00000577
		// (set) Token: 0x0600006B RID: 107 RVA: 0x0000237F File Offset: 0x0000057F
		public LogType MinimumLogType { get; set; }

		// Token: 0x0600006C RID: 108 RVA: 0x00005244 File Offset: 0x00003444
		public TerminalLogSink(Action<string> line, Action onClose)
		{
			this.ProcessLine = line;
			this.OnInputClosed = onClose;
			Console.CancelKeyPress += delegate(object sender, ConsoleCancelEventArgs e)
			{
				onClose();
			};
			Window.Frame += this.ReadLineAsync;
		}

		// Token: 0x0600006D RID: 109 RVA: 0x000052BC File Offset: 0x000034BC
		public void Log(LogType logType, string message)
		{
			if (logType >= this.MinimumLogType)
			{
				TextWriter textWriter;
				string value;
				switch (logType)
				{
				case LogType.Debug:
					value = "DEBUG: ";
					textWriter = Console.Out;
					break;
				case LogType.Verbose:
					value = "INFO: ";
					textWriter = Console.Out;
					break;
				case LogType.Information:
					value = "INFO: ";
					textWriter = Console.Out;
					break;
				case LogType.Warning:
					value = "WARNING: ";
					textWriter = Console.Out;
					break;
				case LogType.Error:
					value = "ERROR: ";
					textWriter = Console.Error;
					break;
				default:
					value = string.Empty;
					textWriter = Console.Out;
					break;
				}
				this.QueueEvent(delegate()
				{
					textWriter.Write(DateTime.Now.ToString("HH:mm:ss.fff"));
					textWriter.Write(" ");
					textWriter.Write(value);
					textWriter.WriteLine(message);
				});
			}
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00002388 File Offset: 0x00000588
		public int QueueEvent(Action a)
		{
			return this.QueueEvent(new TerminalLogSink.SimpleTask(a));
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00002396 File Offset: 0x00000596
		public int QueueEvent(Func<IEnumerator<TerminalLogSink.Task>> a)
		{
			return this.QueueEvent(new TerminalLogSink.MultiTask(a));
		}

		// Token: 0x06000070 RID: 112 RVA: 0x000053A0 File Offset: 0x000035A0
		public int QueueEvent(TerminalLogSink.Task t)
		{
			int tag = 0;
			foreach (TerminalLogSink.Task tt in this.tasks)
			{
				if (tt.Tag > tag)
				{
					tag = tt.Tag + 1;
				}
			}
			t.Tag = tag;
			this.tasks.Enqueue(t);
			return t.Tag;
		}

		// Token: 0x06000071 RID: 113 RVA: 0x0000541C File Offset: 0x0000361C
		public void DropTask(int tag)
		{
			foreach (TerminalLogSink.Task t in this.tasks)
			{
				if (t.Tag == tag)
				{
					t.Drop();
				}
			}
		}

		// Token: 0x06000072 RID: 114 RVA: 0x000023A4 File Offset: 0x000005A4
		public void ClearInputLine()
		{
			Console.CursorLeft = 0;
		}

		// Token: 0x06000073 RID: 115 RVA: 0x000023AC File Offset: 0x000005AC
		public void RestoreInputLine()
		{
			Console.Write("> ");
			Console.Write(this.consoleIn);
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00005478 File Offset: 0x00003678
		public int TriggerCmd(string line, int delay = 0)
		{
			if (this.ProcessLine == null)
			{
				return -1;
			}
			if (delay > 0)
			{
				Action <>9__2;
				return this.QueueEvent(delegate()
				{
					Console.WriteLine("> " + line);
					List<TerminalLogSink.Task> ls = new List<TerminalLogSink.Task>();
					ls.Add(new TerminalLogSink.WaitFrames(delay));
					List<TerminalLogSink.Task> list = ls;
					Action a;
					if ((a = <>9__2) == null)
					{
						a = (<>9__2 = delegate()
						{
							this.ProcessLine(line);
						});
					}
					list.Add(new TerminalLogSink.SimpleTask(a));
					return ls.GetEnumerator();
				});
			}
			return this.QueueEvent(delegate()
			{
				Console.WriteLine("> " + line);
				this.ProcessLine(line);
			});
		}

		// Token: 0x06000075 RID: 117 RVA: 0x000054D8 File Offset: 0x000036D8
		private void ReadLineAsync()
		{
			if (this.tasks.Count > 0)
			{
				if (!this.isInputHidden)
				{
					this.isInputHidden = true;
					this.ClearInputLine();
					this.tasks.Peek().Update();
				}
				else if (this.tasks.Peek().Done)
				{
					this.tasks.Dequeue();
					this.RestoreInputLine();
					this.isInputHidden = false;
				}
				else
				{
					this.tasks.Peek().Update();
				}
			}
			if (!this.isInputHidden && Console.KeyAvailable)
			{
				ConsoleKeyInfo c = Console.ReadKey(true);
				if (c.Modifiers.HasFlag(ConsoleModifiers.Control))
				{
					ConsoleKey key = c.Key;
					if (key - ConsoleKey.C <= 1)
					{
						Action onInputClosed = this.OnInputClosed;
						if (onInputClosed == null)
						{
							return;
						}
						onInputClosed();
						return;
					}
				}
				else
				{
					ConsoleKey key2 = c.Key;
					if (key2 != ConsoleKey.Backspace)
					{
						if (key2 == ConsoleKey.Enter)
						{
							Console.WriteLine();
							this.isViewingHistory = false;
							this.QueueEvent(delegate()
							{
								Action<string> processLine = this.ProcessLine;
								if (processLine != null)
								{
									processLine(this.consoleIn.ToString());
								}
								this.history.Put(this.consoleIn.ToString());
								this.consoleIn.Clear();
							});
							return;
						}
						switch (key2)
						{
						case ConsoleKey.LeftArrow:
						case ConsoleKey.RightArrow:
							break;
						case ConsoleKey.UpArrow:
						{
							string res2;
							if (!this.isViewingHistory)
							{
								string res;
								if (this.history.Current(out res))
								{
									this.ClearInputLine();
									this.consoleIn.Clear();
									this.consoleIn.Append(res);
									this.RestoreInputLine();
									this.isViewingHistory = true;
									return;
								}
							}
							else if (this.history.Backward(out res2))
							{
								this.ClearInputLine();
								this.consoleIn.Clear();
								this.consoleIn.Append(res2);
								this.RestoreInputLine();
								return;
							}
							break;
						}
						case ConsoleKey.DownArrow:
						{
							string res4;
							if (!this.isViewingHistory)
							{
								string res3;
								if (this.history.Current(out res3))
								{
									this.ClearInputLine();
									this.consoleIn.Clear();
									this.consoleIn.Append(res3);
									this.RestoreInputLine();
									this.isViewingHistory = true;
									return;
								}
							}
							else if (this.history.Forward(out res4))
							{
								this.ClearInputLine();
								this.consoleIn.Clear();
								this.consoleIn.Append(res4);
								this.RestoreInputLine();
								return;
							}
							break;
						}
						default:
							this.consoleIn.Append(c.KeyChar);
							Console.Write(c.KeyChar);
							break;
						}
					}
					else if (this.consoleIn.Length > 0)
					{
						this.consoleIn.Remove(this.consoleIn.Length - 1, 1);
						Console.CursorLeft = Math.Max(0, Console.CursorLeft - 1);
						Console.Write(' ');
						Console.CursorLeft = Math.Max(0, Console.CursorLeft - 1);
						return;
					}
				}
			}
		}

		// Token: 0x06000076 RID: 118 RVA: 0x000023C3 File Offset: 0x000005C3
		public void Dispose()
		{
			Window.Frame -= this.ReadLineAsync;
		}

		// Token: 0x0400002F RID: 47
		private const string lineStart = "> ";

		// Token: 0x04000030 RID: 48
		private StringBuilder consoleIn = new StringBuilder();

		// Token: 0x04000031 RID: 49
		private bool isInputHidden;

		// Token: 0x04000032 RID: 50
		private Queue<TerminalLogSink.Task> tasks = new Queue<TerminalLogSink.Task>();

		// Token: 0x04000033 RID: 51
		private Action<string> ProcessLine;

		// Token: 0x04000034 RID: 52
		private Action OnInputClosed;

		// Token: 0x04000035 RID: 53
		private DropOutList<string> history = new DropOutList<string>(20);

		// Token: 0x04000036 RID: 54
		private bool isViewingHistory;

		// Token: 0x02000010 RID: 16
		public abstract class Task
		{
			// Token: 0x17000006 RID: 6
			// (get) Token: 0x06000078 RID: 120 RVA: 0x00002416 File Offset: 0x00000616
			// (set) Token: 0x06000079 RID: 121 RVA: 0x0000241E File Offset: 0x0000061E
			public bool Done { get; protected set; }

			// Token: 0x0600007A RID: 122 RVA: 0x00002427 File Offset: 0x00000627
			public void Drop()
			{
				this.Done = true;
			}

			// Token: 0x0600007B RID: 123 RVA: 0x00002430 File Offset: 0x00000630
			public virtual void Update()
			{
			}

			// Token: 0x04000038 RID: 56
			public int Tag;
		}

		// Token: 0x02000011 RID: 17
		public class WaitFrames : TerminalLogSink.Task
		{
			// Token: 0x0600007D RID: 125 RVA: 0x00002432 File Offset: 0x00000632
			public WaitFrames(int n)
			{
				this.n = n;
			}

			// Token: 0x0600007E RID: 126 RVA: 0x00002441 File Offset: 0x00000641
			public override void Update()
			{
				if (this.n > 0)
				{
					this.n--;
					return;
				}
				base.Done = true;
			}

			// Token: 0x0400003A RID: 58
			private int n;
		}

		// Token: 0x02000012 RID: 18
		private class SimpleTask : TerminalLogSink.Task
		{
			// Token: 0x0600007F RID: 127 RVA: 0x00002462 File Offset: 0x00000662
			public SimpleTask(Action a)
			{
				this.a = a;
			}

			// Token: 0x06000080 RID: 128 RVA: 0x00002471 File Offset: 0x00000671
			public override void Update()
			{
				Action action = this.a;
				if (action != null)
				{
					action();
				}
				base.Done = true;
			}

			// Token: 0x0400003B RID: 59
			private Action a;
		}

		// Token: 0x02000013 RID: 19
		private class MultiTask : TerminalLogSink.Task
		{
			// Token: 0x06000081 RID: 129 RVA: 0x0000248B File Offset: 0x0000068B
			public MultiTask(Func<IEnumerator<TerminalLogSink.Task>> func)
			{
				this.func = func;
			}

			// Token: 0x06000082 RID: 130 RVA: 0x00005774 File Offset: 0x00003974
			public override void Update()
			{
				if (this.subTasks == null)
				{
					this.subTasks = this.func();
					return;
				}
				if (this.currentTask != null && !this.currentTask.Done)
				{
					this.currentTask.Update();
					return;
				}
				if (this.subTasks.MoveNext())
				{
					this.currentTask = this.subTasks.Current;
					return;
				}
				base.Done = true;
			}

			// Token: 0x0400003C RID: 60
			private Func<IEnumerator<TerminalLogSink.Task>> func;

			// Token: 0x0400003D RID: 61
			private TerminalLogSink.Task currentTask;

			// Token: 0x0400003E RID: 62
			private IEnumerator<TerminalLogSink.Task> subTasks;
		}
	}
}
