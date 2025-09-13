using System;
using Game.NetWork;
using Game.NetWork.Packages;

namespace Game.Server
{
	// Token: 0x02000409 RID: 1033
	public abstract class AbstractProcessCmd
	{
		// Token: 0x170005BD RID: 1469
		// (get) Token: 0x060023F0 RID: 9200
		public abstract string Cmd { get; }

		// Token: 0x170005BE RID: 1470
		// (get) Token: 0x060023F1 RID: 9201
		public abstract string Introduce { get; }

		// Token: 0x170005BF RID: 1471
		// (get) Token: 0x060023F2 RID: 9202
		public abstract int AuthLevel { get; }

		// Token: 0x170005C0 RID: 1472
		// (get) Token: 0x060023F3 RID: 9203
		public abstract DisplayType Display { get; }

		// Token: 0x060023F4 RID: 9204 RVA: 0x0013CF9C File Offset: 0x0013B19C
		public virtual void Process(string username, NetNode netNode, Client client, string[] messageDatas, bool isTerminal = false)
		{
			this.m_username = username;
			this.m_netNode = netNode;
			this.m_client = client;
			this.m_messageDatas = messageDatas;
			this.m_isTerminal = isTerminal;
			this.ProcessCmd();
		}

		// Token: 0x060023F5 RID: 9205
		public abstract void ProcessCmd();

		// Token: 0x060023F6 RID: 9206 RVA: 0x0013CFCC File Offset: 0x0013B1CC
		public void SendMessage(string title, string message)
		{
			if (this.m_isTerminal)
			{
				Console.WriteLine("[" + title + "]: " + message);
				return;
			}
			MessagePackage messagePackget = new MessagePackage(title, message, 0, null);
			messagePackget.To = this.m_client;
			this.m_netNode.QueuePackage(messagePackget);
		}

		// Token: 0x040018BD RID: 6333
		protected string m_username;

		// Token: 0x040018BE RID: 6334
		protected NetNode m_netNode;

		// Token: 0x040018BF RID: 6335
		protected Client m_client;

		// Token: 0x040018C0 RID: 6336
		protected string[] m_messageDatas;

		// Token: 0x040018C1 RID: 6337
		protected bool m_isTerminal;
	}
}
