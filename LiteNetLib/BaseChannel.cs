using System;
using System.Collections.Generic;
using System.Threading;

namespace LiteNetLib
{
	// Token: 0x02000002 RID: 2
	internal abstract class BaseChannel
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public int PacketsInQueue
		{
			get
			{
				return this.OutgoingQueue.Count;
			}
		}

		// Token: 0x06000002 RID: 2 RVA: 0x0000206D File Offset: 0x0000026D
		protected BaseChannel(NetPeer peer)
		{
			this.Peer = peer;
			this.OutgoingQueue = new Queue<NetPacket>(64);
		}

		// Token: 0x06000003 RID: 3 RVA: 0x0000208C File Offset: 0x0000028C
		public void AddToQueue(NetPacket packet)
		{
			Queue<NetPacket> outgoingQueue = this.OutgoingQueue;
			lock (outgoingQueue)
			{
				this.OutgoingQueue.Enqueue(packet);
			}
			this.AddToPeerChannelSendQueue();
		}

		// Token: 0x06000004 RID: 4 RVA: 0x000020D8 File Offset: 0x000002D8
		protected void AddToPeerChannelSendQueue()
		{
			bool flag = Interlocked.CompareExchange(ref this._isAddedToPeerChannelSendQueue, 1, 0) == 0;
			if (flag)
			{
				this.Peer.AddToReliableChannelSendQueue(this);
			}
		}

		// Token: 0x06000005 RID: 5 RVA: 0x0000210C File Offset: 0x0000030C
		public bool SendAndCheckQueue()
		{
			bool hasPacketsToSend = this.SendNextPackets();
			bool flag = !hasPacketsToSend;
			if (flag)
			{
				Interlocked.Exchange(ref this._isAddedToPeerChannelSendQueue, 0);
			}
			return hasPacketsToSend;
		}

		// Token: 0x06000006 RID: 6
		protected abstract bool SendNextPackets();

		// Token: 0x06000007 RID: 7
		public abstract bool ProcessPacket(NetPacket packet);

		// Token: 0x04000001 RID: 1
		protected readonly NetPeer Peer;

		// Token: 0x04000002 RID: 2
		protected readonly Queue<NetPacket> OutgoingQueue;

		// Token: 0x04000003 RID: 3
		private int _isAddedToPeerChannelSendQueue;
	}
}
