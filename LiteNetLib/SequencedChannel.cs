using System;
using System.Collections.Generic;

namespace LiteNetLib
{
	// Token: 0x0200002A RID: 42
	internal sealed class SequencedChannel : BaseChannel
	{
		// Token: 0x0600013B RID: 315 RVA: 0x000096A4 File Offset: 0x000078A4
		public SequencedChannel(NetPeer peer, bool reliable, byte id) : base(peer)
		{
			this._id = id;
			this._reliable = reliable;
			bool reliable2 = this._reliable;
			if (reliable2)
			{
				this._ackPacket = new NetPacket(PacketProperty.Ack, 0)
				{
					ChannelId = id
				};
			}
		}

		// Token: 0x0600013C RID: 316 RVA: 0x000096E8 File Offset: 0x000078E8
		protected override bool SendNextPackets()
		{
			bool flag = this._reliable && this.OutgoingQueue.Count == 0;
			if (flag)
			{
				long currentTime = DateTime.UtcNow.Ticks;
				long packetHoldTime = currentTime - this._lastPacketSendTime;
				bool flag2 = (double)packetHoldTime >= this.Peer.ResendDelay * 10000.0;
				if (flag2)
				{
					NetPacket packet = this._lastPacket;
					bool flag3 = packet != null;
					if (flag3)
					{
						this._lastPacketSendTime = currentTime;
						this.Peer.SendUserData(packet);
					}
				}
			}
			else
			{
				Queue<NetPacket> outgoingQueue = this.OutgoingQueue;
				lock (outgoingQueue)
				{
					while (this.OutgoingQueue.Count > 0)
					{
						NetPacket packet2 = this.OutgoingQueue.Dequeue();
						this._localSequence = (this._localSequence + 1) % 32768;
						packet2.Sequence = (ushort)this._localSequence;
						packet2.ChannelId = this._id;
						this.Peer.SendUserData(packet2);
						bool flag4 = this._reliable && this.OutgoingQueue.Count == 0;
						if (flag4)
						{
							this._lastPacketSendTime = DateTime.UtcNow.Ticks;
							this._lastPacket = packet2;
						}
						else
						{
							this.Peer.NetManager.NetPacketPool.Recycle(packet2);
						}
					}
				}
			}
			bool flag5 = this._reliable && this._mustSendAck;
			if (flag5)
			{
				this._mustSendAck = false;
				this._ackPacket.Sequence = this._remoteSequence;
				this.Peer.SendUserData(this._ackPacket);
			}
			return this._lastPacket != null;
		}

		// Token: 0x0600013D RID: 317 RVA: 0x000098C4 File Offset: 0x00007AC4
		public override bool ProcessPacket(NetPacket packet)
		{
			bool isFragmented = packet.IsFragmented;
			bool result;
			if (isFragmented)
			{
				result = false;
			}
			else
			{
				bool flag = packet.Property == PacketProperty.Ack;
				if (flag)
				{
					bool flag2 = this._reliable && this._lastPacket != null && packet.Sequence == this._lastPacket.Sequence;
					if (flag2)
					{
						this._lastPacket = null;
					}
					result = false;
				}
				else
				{
					int relative = NetUtils.RelativeSequenceNumber((int)packet.Sequence, (int)this._remoteSequence);
					bool packetProcessed = false;
					bool flag3 = packet.Sequence < 32768 && relative > 0;
					if (flag3)
					{
						bool enableStatistics = this.Peer.NetManager.EnableStatistics;
						if (enableStatistics)
						{
							this.Peer.Statistics.AddPacketLoss((long)(relative - 1));
							this.Peer.NetManager.Statistics.AddPacketLoss((long)(relative - 1));
						}
						this._remoteSequence = packet.Sequence;
						this.Peer.NetManager.CreateReceiveEvent(packet, this._reliable ? DeliveryMethod.ReliableSequenced : DeliveryMethod.Sequenced, 4, this.Peer);
						packetProcessed = true;
					}
					bool reliable = this._reliable;
					if (reliable)
					{
						this._mustSendAck = true;
						base.AddToPeerChannelSendQueue();
					}
					result = packetProcessed;
				}
			}
			return result;
		}

		// Token: 0x04000125 RID: 293
		private int _localSequence;

		// Token: 0x04000126 RID: 294
		private ushort _remoteSequence;

		// Token: 0x04000127 RID: 295
		private readonly bool _reliable;

		// Token: 0x04000128 RID: 296
		private NetPacket _lastPacket;

		// Token: 0x04000129 RID: 297
		private readonly NetPacket _ackPacket;

		// Token: 0x0400012A RID: 298
		private bool _mustSendAck;

		// Token: 0x0400012B RID: 299
		private readonly byte _id;

		// Token: 0x0400012C RID: 300
		private long _lastPacketSendTime;
	}
}
