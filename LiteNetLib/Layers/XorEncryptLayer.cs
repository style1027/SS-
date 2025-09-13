using System;
using System.Net;
using System.Text;

namespace LiteNetLib.Layers
{
	// Token: 0x0200003A RID: 58
	public class XorEncryptLayer : PacketLayerBase
	{
		// Token: 0x06000227 RID: 551 RVA: 0x0000CB28 File Offset: 0x0000AD28
		public XorEncryptLayer() : base(0)
		{
		}

		// Token: 0x06000228 RID: 552 RVA: 0x0000CB33 File Offset: 0x0000AD33
		public XorEncryptLayer(byte[] key) : this()
		{
			this.SetKey(key);
		}

		// Token: 0x06000229 RID: 553 RVA: 0x0000CB45 File Offset: 0x0000AD45
		public XorEncryptLayer(string key) : this()
		{
			this.SetKey(key);
		}

		// Token: 0x0600022A RID: 554 RVA: 0x0000CB57 File Offset: 0x0000AD57
		public void SetKey(string key)
		{
			this._byteKey = Encoding.UTF8.GetBytes(key);
		}

		// Token: 0x0600022B RID: 555 RVA: 0x0000CB6C File Offset: 0x0000AD6C
		public void SetKey(byte[] key)
		{
			bool flag = this._byteKey == null || this._byteKey.Length != key.Length;
			if (flag)
			{
				this._byteKey = new byte[key.Length];
			}
			Buffer.BlockCopy(key, 0, this._byteKey, 0, key.Length);
		}

		// Token: 0x0600022C RID: 556 RVA: 0x0000CBBC File Offset: 0x0000ADBC
		public override void ProcessInboundPacket(IPEndPoint endPoint, ref byte[] data, ref int offset, ref int length)
		{
			bool flag = this._byteKey == null;
			if (!flag)
			{
				int cur = offset;
				int i = 0;
				while (i < length)
				{
					data[cur] ^= this._byteKey[i % this._byteKey.Length];
					i++;
					cur++;
				}
			}
		}

		// Token: 0x0600022D RID: 557 RVA: 0x0000CC10 File Offset: 0x0000AE10
		public override void ProcessOutBoundPacket(IPEndPoint endPoint, ref byte[] data, ref int offset, ref int length)
		{
			bool flag = this._byteKey == null;
			if (!flag)
			{
				int cur = offset;
				int i = 0;
				while (i < length)
				{
					data[cur] ^= this._byteKey[i % this._byteKey.Length];
					i++;
					cur++;
				}
			}
		}

		// Token: 0x04000150 RID: 336
		private byte[] _byteKey;
	}
}
