using System;

namespace LiteNetLib.Utils
{
	// Token: 0x02000034 RID: 52
	public class NtpPacket
	{
		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060001F8 RID: 504 RVA: 0x0000C327 File Offset: 0x0000A527
		// (set) Token: 0x060001F9 RID: 505 RVA: 0x0000C32F File Offset: 0x0000A52F
		public byte[] Bytes { get; private set; }

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060001FA RID: 506 RVA: 0x0000C338 File Offset: 0x0000A538
		public NtpLeapIndicator LeapIndicator
		{
			get
			{
				return (NtpLeapIndicator)((this.Bytes[0] & 192) >> 6);
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060001FB RID: 507 RVA: 0x0000C35C File Offset: 0x0000A55C
		// (set) Token: 0x060001FC RID: 508 RVA: 0x0000C37B File Offset: 0x0000A57B
		public int VersionNumber
		{
			get
			{
				return (this.Bytes[0] & 56) >> 3;
			}
			private set
			{
				this.Bytes[0] = (byte)(((int)this.Bytes[0] & -57) | value << 3);
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060001FD RID: 509 RVA: 0x0000C398 File Offset: 0x0000A598
		// (set) Token: 0x060001FE RID: 510 RVA: 0x0000C3B4 File Offset: 0x0000A5B4
		public NtpMode Mode
		{
			get
			{
				return (NtpMode)(this.Bytes[0] & 7);
			}
			private set
			{
				this.Bytes[0] = (byte)(((NtpMode)this.Bytes[0] & (NtpMode)(-8)) | value);
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060001FF RID: 511 RVA: 0x0000C3D0 File Offset: 0x0000A5D0
		public int Stratum
		{
			get
			{
				return (int)this.Bytes[1];
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000200 RID: 512 RVA: 0x0000C3EC File Offset: 0x0000A5EC
		public int Poll
		{
			get
			{
				return (int)this.Bytes[2];
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000201 RID: 513 RVA: 0x0000C408 File Offset: 0x0000A608
		public int Precision
		{
			get
			{
				return (int)((sbyte)this.Bytes[3]);
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000202 RID: 514 RVA: 0x0000C424 File Offset: 0x0000A624
		public TimeSpan RootDelay
		{
			get
			{
				return this.GetTimeSpan32(4);
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000203 RID: 515 RVA: 0x0000C440 File Offset: 0x0000A640
		public TimeSpan RootDispersion
		{
			get
			{
				return this.GetTimeSpan32(8);
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000204 RID: 516 RVA: 0x0000C45C File Offset: 0x0000A65C
		public uint ReferenceId
		{
			get
			{
				return this.GetUInt32BE(12);
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000205 RID: 517 RVA: 0x0000C478 File Offset: 0x0000A678
		public DateTime? ReferenceTimestamp
		{
			get
			{
				return this.GetDateTime64(16);
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000206 RID: 518 RVA: 0x0000C494 File Offset: 0x0000A694
		public DateTime? OriginTimestamp
		{
			get
			{
				return this.GetDateTime64(24);
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000207 RID: 519 RVA: 0x0000C4B0 File Offset: 0x0000A6B0
		public DateTime? ReceiveTimestamp
		{
			get
			{
				return this.GetDateTime64(32);
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000208 RID: 520 RVA: 0x0000C4CC File Offset: 0x0000A6CC
		// (set) Token: 0x06000209 RID: 521 RVA: 0x0000C4E6 File Offset: 0x0000A6E6
		public DateTime? TransmitTimestamp
		{
			get
			{
				return this.GetDateTime64(40);
			}
			private set
			{
				this.SetDateTime64(40, value);
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600020A RID: 522 RVA: 0x0000C4F3 File Offset: 0x0000A6F3
		// (set) Token: 0x0600020B RID: 523 RVA: 0x0000C4FB File Offset: 0x0000A6FB
		public DateTime? DestinationTimestamp { get; private set; }

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x0600020C RID: 524 RVA: 0x0000C504 File Offset: 0x0000A704
		public TimeSpan RoundTripTime
		{
			get
			{
				this.CheckTimestamps();
				return this.ReceiveTimestamp.Value - this.OriginTimestamp.Value + (this.DestinationTimestamp.Value - this.TransmitTimestamp.Value);
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x0600020D RID: 525 RVA: 0x0000C564 File Offset: 0x0000A764
		public TimeSpan CorrectionOffset
		{
			get
			{
				this.CheckTimestamps();
				return TimeSpan.FromTicks((this.ReceiveTimestamp.Value - this.OriginTimestamp.Value - (this.DestinationTimestamp.Value - this.TransmitTimestamp.Value)).Ticks / 2L);
			}
		}

		// Token: 0x0600020E RID: 526 RVA: 0x0000C5D4 File Offset: 0x0000A7D4
		public NtpPacket() : this(new byte[48])
		{
			this.Mode = NtpMode.Client;
			this.VersionNumber = 4;
			this.TransmitTimestamp = new DateTime?(DateTime.UtcNow);
		}

		// Token: 0x0600020F RID: 527 RVA: 0x0000C608 File Offset: 0x0000A808
		internal NtpPacket(byte[] bytes)
		{
			bool flag = bytes.Length < 48;
			if (flag)
			{
				throw new ArgumentException("SNTP reply packet must be at least 48 bytes long.", "bytes");
			}
			this.Bytes = bytes;
		}

		// Token: 0x06000210 RID: 528 RVA: 0x0000C640 File Offset: 0x0000A840
		public static NtpPacket FromServerResponse(byte[] bytes, DateTime destinationTimestamp)
		{
			return new NtpPacket(bytes)
			{
				DestinationTimestamp = new DateTime?(destinationTimestamp)
			};
		}

		// Token: 0x06000211 RID: 529 RVA: 0x0000C668 File Offset: 0x0000A868
		internal void ValidateRequest()
		{
			bool flag = this.Mode != NtpMode.Client;
			if (flag)
			{
				throw new InvalidOperationException("This is not a request SNTP packet.");
			}
			bool flag2 = this.VersionNumber == 0;
			if (flag2)
			{
				throw new InvalidOperationException("Protocol version of the request is not specified.");
			}
			bool flag3 = this.TransmitTimestamp == null;
			if (flag3)
			{
				throw new InvalidOperationException("TransmitTimestamp must be set in request packet.");
			}
		}

		// Token: 0x06000212 RID: 530 RVA: 0x0000C6CC File Offset: 0x0000A8CC
		internal void ValidateReply()
		{
			bool flag = this.Mode != NtpMode.Server;
			if (flag)
			{
				throw new InvalidOperationException("This is not a reply SNTP packet.");
			}
			bool flag2 = this.VersionNumber == 0;
			if (flag2)
			{
				throw new InvalidOperationException("Protocol version of the reply is not specified.");
			}
			bool flag3 = this.Stratum == 0;
			if (flag3)
			{
				throw new InvalidOperationException(string.Format("Received Kiss-o'-Death SNTP packet with code 0x{0:x}.", this.ReferenceId));
			}
			bool flag4 = this.LeapIndicator == NtpLeapIndicator.AlarmCondition;
			if (flag4)
			{
				throw new InvalidOperationException("SNTP server has unsynchronized clock.");
			}
			this.CheckTimestamps();
		}

		// Token: 0x06000213 RID: 531 RVA: 0x0000C754 File Offset: 0x0000A954
		private void CheckTimestamps()
		{
			bool flag = this.OriginTimestamp == null;
			if (flag)
			{
				throw new InvalidOperationException("Origin timestamp is missing.");
			}
			bool flag2 = this.ReceiveTimestamp == null;
			if (flag2)
			{
				throw new InvalidOperationException("Receive timestamp is missing.");
			}
			bool flag3 = this.TransmitTimestamp == null;
			if (flag3)
			{
				throw new InvalidOperationException("Transmit timestamp is missing.");
			}
			bool flag4 = this.DestinationTimestamp == null;
			if (flag4)
			{
				throw new InvalidOperationException("Destination timestamp is missing.");
			}
		}

		// Token: 0x06000214 RID: 532 RVA: 0x0000C7E4 File Offset: 0x0000A9E4
		private DateTime? GetDateTime64(int offset)
		{
			ulong field = this.GetUInt64BE(offset);
			bool flag = field == 0UL;
			DateTime? result;
			if (flag)
			{
				result = null;
			}
			else
			{
				result = new DateTime?(new DateTime(NtpPacket.Epoch.Ticks + Convert.ToInt64(field * 0.0023283064365386963)));
			}
			return result;
		}

		// Token: 0x06000215 RID: 533 RVA: 0x0000C840 File Offset: 0x0000AA40
		private void SetDateTime64(int offset, DateTime? value)
		{
			this.SetUInt64BE(offset, (value == null) ? 0UL : Convert.ToUInt64((double)(value.Value.Ticks - NtpPacket.Epoch.Ticks) * 429.4967296));
		}

		// Token: 0x06000216 RID: 534 RVA: 0x0000C890 File Offset: 0x0000AA90
		private TimeSpan GetTimeSpan32(int offset)
		{
			return TimeSpan.FromSeconds((double)this.GetInt32BE(offset) / 65536.0);
		}

		// Token: 0x06000217 RID: 535 RVA: 0x0000C8BC File Offset: 0x0000AABC
		private ulong GetUInt64BE(int offset)
		{
			return NtpPacket.SwapEndianness(BitConverter.ToUInt64(this.Bytes, offset));
		}

		// Token: 0x06000218 RID: 536 RVA: 0x0000C8DF File Offset: 0x0000AADF
		private void SetUInt64BE(int offset, ulong value)
		{
			FastBitConverter.GetBytes(this.Bytes, offset, NtpPacket.SwapEndianness(value));
		}

		// Token: 0x06000219 RID: 537 RVA: 0x0000C8F8 File Offset: 0x0000AAF8
		private int GetInt32BE(int offset)
		{
			return (int)this.GetUInt32BE(offset);
		}

		// Token: 0x0600021A RID: 538 RVA: 0x0000C914 File Offset: 0x0000AB14
		private uint GetUInt32BE(int offset)
		{
			return NtpPacket.SwapEndianness(BitConverter.ToUInt32(this.Bytes, offset));
		}

		// Token: 0x0600021B RID: 539 RVA: 0x0000C938 File Offset: 0x0000AB38
		private static uint SwapEndianness(uint x)
		{
			return (x & 255U) << 24 | (x & 65280U) << 8 | (x & 16711680U) >> 8 | (x & 4278190080U) >> 24;
		}

		// Token: 0x0600021C RID: 540 RVA: 0x0000C974 File Offset: 0x0000AB74
		private static ulong SwapEndianness(ulong x)
		{
			return (ulong)NtpPacket.SwapEndianness((uint)x) << 32 | (ulong)NtpPacket.SwapEndianness((uint)(x >> 32));
		}

		// Token: 0x0400013E RID: 318
		private static readonly DateTime Epoch = new DateTime(1900, 1, 1);
	}
}
