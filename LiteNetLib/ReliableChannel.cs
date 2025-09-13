using System;
using System.Collections.Generic;

namespace LiteNetLib
{
	// Token: 0x02000029 RID: 41
	internal sealed class ReliableChannel : BaseChannel
	{
		// Token: 0x06000137 RID: 311 RVA: 0x00008DD0 File Offset: 0x00006FD0
		public ReliableChannel(NetPeer peer, bool ordered, byte id) : base(peer)
		{
			this._id = id;
			this._windowSize = 64;
			this._ordered = ordered;
			this._pendingPackets = new ReliableChannel.PendingPacket[this._windowSize];
			for (int i = 0; i < this._pendingPackets.Length; i++)
			{
				this._pendingPackets[i] = default(ReliableChannel.PendingPacket);
			}
			bool ordered2 = this._ordered;
			if (ordered2)
			{
				this._deliveryMethod = DeliveryMethod.ReliableOrdered;
				this._receivedPackets = new NetPacket[this._windowSize];
			}
			else
			{
				this._deliveryMethod = DeliveryMethod.ReliableUnordered;
				this._earlyReceived = new bool[this._windowSize];
			}
			this._localWindowStart = 0;
			this._localSeqence = 0;
			this._remoteSequence = 0;
			this._remoteWindowStart = 0;
			this._outgoingAcks = new NetPacket(PacketProperty.Ack, (this._windowSize - 1) / 8 + 2)
			{
				ChannelId = id
			};
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00008EB4 File Offset: 0x000070B4
		private void ProcessAck(NetPacket packet)
		{
			bool flag = packet.Size != this._outgoingAcks.Size;
			if (flag)
			{
				NetDebug.Write("[PA]Invalid acks packet size", new object[0]);
			}
			else
			{
				ushort ackWindowStart = packet.Sequence;
				int windowRel = NetUtils.RelativeSequenceNumber(this._localWindowStart, (int)ackWindowStart);
				bool flag2 = ackWindowStart >= 32768 || windowRel < 0;
				if (flag2)
				{
					NetDebug.Write("[PA]Bad window start", new object[0]);
				}
				else
				{
					bool flag3 = windowRel >= this._windowSize;
					if (flag3)
					{
						NetDebug.Write("[PA]Old acks", new object[0]);
					}
					else
					{
						byte[] acksData = packet.RawData;
						ReliableChannel.PendingPacket[] pendingPackets = this._pendingPackets;
						lock (pendingPackets)
						{
							for (int pendingSeq = this._localWindowStart; pendingSeq != this._localSeqence; pendingSeq = (pendingSeq + 1) % 32768)
							{
								int rel = NetUtils.RelativeSequenceNumber(pendingSeq, (int)ackWindowStart);
								bool flag4 = rel >= this._windowSize;
								if (flag4)
								{
									NetDebug.Write("[PA]REL: " + rel.ToString(), new object[0]);
									break;
								}
								int pendingIdx = pendingSeq % this._windowSize;
								int currentByte = 4 + pendingIdx / 8;
								int currentBit = pendingIdx % 8;
								bool flag5 = ((int)acksData[currentByte] & 1 << currentBit) == 0;
								if (flag5)
								{
									bool enableStatistics = this.Peer.NetManager.EnableStatistics;
									if (enableStatistics)
									{
										this.Peer.Statistics.IncrementPacketLoss();
										this.Peer.NetManager.Statistics.IncrementPacketLoss();
									}
									NetDebug.Write("[PA]False ack: {0}", new object[]
									{
										pendingSeq
									});
								}
								else
								{
									bool flag6 = pendingSeq == this._localWindowStart;
									if (flag6)
									{
										this._localWindowStart = (this._localWindowStart + 1) % 32768;
									}
									bool flag7 = this._pendingPackets[pendingIdx].Clear(this.Peer);
									if (flag7)
									{
										NetDebug.Write("[PA]Removing reliableInOrder ack: {0} - true", new object[]
										{
											pendingSeq
										});
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000139 RID: 313 RVA: 0x000090F8 File Offset: 0x000072F8
		protected override bool SendNextPackets()
		{
			bool mustSendAcks = this._mustSendAcks;
			if (mustSendAcks)
			{
				this._mustSendAcks = false;
				NetDebug.Write("[RR]SendAcks", new object[0]);
				NetPacket outgoingAcks = this._outgoingAcks;
				lock (outgoingAcks)
				{
					this.Peer.SendUserData(this._outgoingAcks);
				}
			}
			long currentTime = DateTime.UtcNow.Ticks;
			bool hasPendingPackets = false;
			ReliableChannel.PendingPacket[] pendingPackets = this._pendingPackets;
			lock (pendingPackets)
			{
				Queue<NetPacket> outgoingQueue = this.OutgoingQueue;
				lock (outgoingQueue)
				{
					while (this.OutgoingQueue.Count > 0)
					{
						int relate = NetUtils.RelativeSequenceNumber(this._localSeqence, this._localWindowStart);
						bool flag = relate >= this._windowSize;
						if (flag)
						{
							break;
						}
						NetPacket netPacket = this.OutgoingQueue.Dequeue();
						netPacket.Sequence = (ushort)this._localSeqence;
						netPacket.ChannelId = this._id;
						this._pendingPackets[this._localSeqence % this._windowSize].Init(netPacket);
						this._localSeqence = (this._localSeqence + 1) % 32768;
					}
				}
				for (int pendingSeq = this._localWindowStart; pendingSeq != this._localSeqence; pendingSeq = (pendingSeq + 1) % 32768)
				{
					bool hasPacket;
					this._pendingPackets[pendingSeq % this._windowSize].TrySend(currentTime, this.Peer, out hasPacket);
					bool flag2 = hasPacket;
					if (flag2)
					{
						hasPendingPackets = true;
					}
				}
			}
			return hasPendingPackets || this._mustSendAcks || this.OutgoingQueue.Count > 0;
		}

		// Token: 0x0600013A RID: 314 RVA: 0x0000930C File Offset: 0x0000750C
		public override bool ProcessPacket(NetPacket packet)
		{
			bool flag = packet.Property == PacketProperty.Ack;
			bool result;
			if (flag)
			{
				this.ProcessAck(packet);
				result = false;
			}
			else
			{
				int seq = (int)packet.Sequence;
				bool flag2 = seq >= 32768;
				if (flag2)
				{
					NetDebug.Write("[RR]Bad sequence", new object[0]);
					result = false;
				}
				else
				{
					int relate = NetUtils.RelativeSequenceNumber(seq, this._remoteWindowStart);
					int relateSeq = NetUtils.RelativeSequenceNumber(seq, this._remoteSequence);
					bool flag3 = relateSeq > this._windowSize;
					if (flag3)
					{
						NetDebug.Write("[RR]Bad sequence", new object[0]);
						result = false;
					}
					else
					{
						bool flag4 = relate < 0;
						if (flag4)
						{
							NetDebug.Write("[RR]ReliableInOrder too old", new object[0]);
							result = false;
						}
						else
						{
							bool flag5 = relate >= this._windowSize * 2;
							if (flag5)
							{
								NetDebug.Write("[RR]ReliableInOrder too new", new object[0]);
								result = false;
							}
							else
							{
								NetPacket outgoingAcks = this._outgoingAcks;
								int ackIdx;
								lock (outgoingAcks)
								{
									bool flag6 = relate >= this._windowSize;
									int ackByte;
									int ackBit;
									if (flag6)
									{
										int newWindowStart = (this._remoteWindowStart + relate - this._windowSize + 1) % 32768;
										this._outgoingAcks.Sequence = (ushort)newWindowStart;
										while (this._remoteWindowStart != newWindowStart)
										{
											ackIdx = this._remoteWindowStart % this._windowSize;
											ackByte = 4 + ackIdx / 8;
											ackBit = ackIdx % 8;
											byte[] rawData = this._outgoingAcks.RawData;
											int num = ackByte;
											rawData[num] &= (byte)(~(byte)(1 << ackBit));
											this._remoteWindowStart = (this._remoteWindowStart + 1) % 32768;
										}
									}
									this._mustSendAcks = true;
									ackIdx = seq % this._windowSize;
									ackByte = 4 + ackIdx / 8;
									ackBit = ackIdx % 8;
									bool flag7 = ((int)this._outgoingAcks.RawData[ackByte] & 1 << ackBit) != 0;
									if (flag7)
									{
										NetDebug.Write("[RR]ReliableInOrder duplicate", new object[0]);
										return false;
									}
									byte[] rawData2 = this._outgoingAcks.RawData;
									int num2 = ackByte;
									rawData2[num2] |= (byte)(1 << ackBit);
								}
								base.AddToPeerChannelSendQueue();
								bool flag8 = seq == this._remoteSequence;
								if (flag8)
								{
									NetDebug.Write("[RR]ReliableInOrder packet succes", new object[0]);
									this.Peer.AddReliablePacket(this._deliveryMethod, packet);
									this._remoteSequence = (this._remoteSequence + 1) % 32768;
									bool ordered = this._ordered;
									if (ordered)
									{
										NetPacket p;
										while ((p = this._receivedPackets[this._remoteSequence % this._windowSize]) != null)
										{
											this._receivedPackets[this._remoteSequence % this._windowSize] = null;
											this.Peer.AddReliablePacket(this._deliveryMethod, p);
											this._remoteSequence = (this._remoteSequence + 1) % 32768;
										}
									}
									else
									{
										while (this._earlyReceived[this._remoteSequence % this._windowSize])
										{
											this._earlyReceived[this._remoteSequence % this._windowSize] = false;
											this._remoteSequence = (this._remoteSequence + 1) % 32768;
										}
									}
									result = true;
								}
								else
								{
									bool ordered2 = this._ordered;
									if (ordered2)
									{
										this._receivedPackets[ackIdx] = packet;
									}
									else
									{
										this._earlyReceived[ackIdx] = true;
										this.Peer.AddReliablePacket(this._deliveryMethod, packet);
									}
									result = true;
								}
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x04000117 RID: 279
		private readonly NetPacket _outgoingAcks;

		// Token: 0x04000118 RID: 280
		private readonly ReliableChannel.PendingPacket[] _pendingPackets;

		// Token: 0x04000119 RID: 281
		private readonly NetPacket[] _receivedPackets;

		// Token: 0x0400011A RID: 282
		private readonly bool[] _earlyReceived;

		// Token: 0x0400011B RID: 283
		private int _localSeqence;

		// Token: 0x0400011C RID: 284
		private int _remoteSequence;

		// Token: 0x0400011D RID: 285
		private int _localWindowStart;

		// Token: 0x0400011E RID: 286
		private int _remoteWindowStart;

		// Token: 0x0400011F RID: 287
		private bool _mustSendAcks;

		// Token: 0x04000120 RID: 288
		private readonly DeliveryMethod _deliveryMethod;

		// Token: 0x04000121 RID: 289
		private readonly bool _ordered;

		// Token: 0x04000122 RID: 290
		private readonly int _windowSize;

		// Token: 0x04000123 RID: 291
		private const int BitsInByte = 8;

		// Token: 0x04000124 RID: 292
		private readonly byte _id;

		// Token: 0x02000051 RID: 81
		private struct PendingPacket
		{
			// Token: 0x06000275 RID: 629 RVA: 0x0000CDEC File Offset: 0x0000AFEC
			public override string ToString()
			{
				return (this._packet == null) ? "Empty" : this._packet.Sequence.ToString();
			}

			// Token: 0x06000276 RID: 630 RVA: 0x0000CE20 File Offset: 0x0000B020
			public void Init(NetPacket packet)
			{
				this._packet = packet;
				this._isSent = false;
			}

			// Token: 0x06000277 RID: 631 RVA: 0x0000CE34 File Offset: 0x0000B034
			public void TrySend(long currentTime, NetPeer peer, out bool hasPacket)
			{
				bool flag = this._packet == null;
				if (flag)
				{
					hasPacket = false;
				}
				else
				{
					hasPacket = true;
					bool isSent = this._isSent;
					if (isSent)
					{
						double resendDelay = peer.ResendDelay * 10000.0;
						double packetHoldTime = (double)(currentTime - this._timeStamp);
						bool flag2 = packetHoldTime < resendDelay;
						if (flag2)
						{
							return;
						}
						NetDebug.Write("[RC]Resend: {0} > {1}", new object[]
						{
							(int)packetHoldTime,
							resendDelay
						});
					}
					this._timeStamp = currentTime;
					this._isSent = true;
					peer.SendUserData(this._packet);
				}
			}

			// Token: 0x06000278 RID: 632 RVA: 0x0000CECC File Offset: 0x0000B0CC
			public bool Clear(NetPeer peer)
			{
				bool flag = this._packet != null;
				bool result;
				if (flag)
				{
					peer.RecycleAndDeliver(this._packet);
					this._packet = null;
					result = true;
				}
				else
				{
					result = false;
				}
				return result;
			}

			// Token: 0x04000172 RID: 370
			private NetPacket _packet;

			// Token: 0x04000173 RID: 371
			private long _timeStamp;

			// Token: 0x04000174 RID: 372
			private bool _isSent;
		}
	}
}
