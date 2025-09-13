using System;
using System.Net;
using System.Threading;
using LiteNetLib.Utils;

namespace LiteNetLib
{
	// Token: 0x02000004 RID: 4
	public class ConnectionRequest
	{
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000008 RID: 8 RVA: 0x0000213B File Offset: 0x0000033B
		// (set) Token: 0x06000009 RID: 9 RVA: 0x00002143 File Offset: 0x00000343
		internal ConnectionRequestResult Result { get; private set; }

		// Token: 0x0600000A RID: 10 RVA: 0x0000214C File Offset: 0x0000034C
		private bool TryActivate()
		{
			return Interlocked.CompareExchange(ref this._used, 1, 0) == 0;
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002170 File Offset: 0x00000370
		internal void UpdateRequest(NetConnectRequestPacket connRequest)
		{
			bool flag = connRequest.ConnectionTime >= this.ConnectionTime;
			if (flag)
			{
				this.ConnectionTime = connRequest.ConnectionTime;
				this.ConnectionNumber = connRequest.ConnectionNumber;
			}
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000021AD File Offset: 0x000003AD
		internal ConnectionRequest(long connectionId, byte connectionNumber, NetDataReader netDataReader, IPEndPoint endPoint, NetManager listener)
		{
			this.ConnectionTime = connectionId;
			this.ConnectionNumber = connectionNumber;
			this.RemoteEndPoint = endPoint;
			this.Data = netDataReader;
			this._listener = listener;
		}

		// Token: 0x0600000D RID: 13 RVA: 0x000021DC File Offset: 0x000003DC
		public NetPeer AcceptIfKey(string key)
		{
			bool flag = !this.TryActivate();
			NetPeer result;
			if (flag)
			{
				result = null;
			}
			else
			{
				try
				{
					bool flag2 = this.Data.GetString() == key;
					if (flag2)
					{
						this.Result = ConnectionRequestResult.Accept;
					}
				}
				catch
				{
					NetDebug.WriteError("[AC] Invalid incoming data", new object[0]);
				}
				bool flag3 = this.Result == ConnectionRequestResult.Accept;
				if (flag3)
				{
					result = this._listener.OnConnectionSolved(this, null, 0, 0);
				}
				else
				{
					this.Result = ConnectionRequestResult.Reject;
					this._listener.OnConnectionSolved(this, null, 0, 0);
					result = null;
				}
			}
			return result;
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002280 File Offset: 0x00000480
		public NetPeer Accept()
		{
			bool flag = !this.TryActivate();
			NetPeer result;
			if (flag)
			{
				result = null;
			}
			else
			{
				this.Result = ConnectionRequestResult.Accept;
				result = this._listener.OnConnectionSolved(this, null, 0, 0);
			}
			return result;
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000022BC File Offset: 0x000004BC
		public void Reject(byte[] rejectData, int start, int length, bool force)
		{
			bool flag = !this.TryActivate();
			if (!flag)
			{
				this.Result = (force ? ConnectionRequestResult.RejectForce : ConnectionRequestResult.Reject);
				this._listener.OnConnectionSolved(this, rejectData, start, length);
			}
		}

		// Token: 0x06000010 RID: 16 RVA: 0x000022F8 File Offset: 0x000004F8
		public void Reject(byte[] rejectData, int start, int length)
		{
			this.Reject(rejectData, start, length, false);
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002306 File Offset: 0x00000506
		public void RejectForce(byte[] rejectData, int start, int length)
		{
			this.Reject(rejectData, start, length, true);
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002314 File Offset: 0x00000514
		public void RejectForce()
		{
			this.Reject(null, 0, 0, true);
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002322 File Offset: 0x00000522
		public void RejectForce(byte[] rejectData)
		{
			this.Reject(rejectData, 0, rejectData.Length, true);
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002332 File Offset: 0x00000532
		public void RejectForce(NetDataWriter rejectData)
		{
			this.Reject(rejectData.Data, 0, rejectData.Length, true);
		}

		// Token: 0x06000015 RID: 21 RVA: 0x0000234A File Offset: 0x0000054A
		public void Reject()
		{
			this.Reject(null, 0, 0, false);
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002358 File Offset: 0x00000558
		public void Reject(byte[] rejectData)
		{
			this.Reject(rejectData, 0, rejectData.Length, false);
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002368 File Offset: 0x00000568
		public void Reject(NetDataWriter rejectData)
		{
			this.Reject(rejectData.Data, 0, rejectData.Length, false);
		}

		// Token: 0x04000009 RID: 9
		private readonly NetManager _listener;

		// Token: 0x0400000A RID: 10
		private int _used;

		// Token: 0x0400000B RID: 11
		public readonly NetDataReader Data;

		// Token: 0x0400000D RID: 13
		internal long ConnectionTime;

		// Token: 0x0400000E RID: 14
		internal byte ConnectionNumber;

		// Token: 0x0400000F RID: 15
		public readonly IPEndPoint RemoteEndPoint;
	}
}
