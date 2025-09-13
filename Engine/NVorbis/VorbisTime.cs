using System;
using System.IO;

namespace NVorbis
{
	// Token: 0x02000016 RID: 22
	internal abstract class VorbisTime
	{
		// Token: 0x06000101 RID: 257 RVA: 0x0000831C File Offset: 0x0000651C
		internal static VorbisTime Init(VorbisStreamDecoder vorbis, DataPacket packet)
		{
			int num = (int)packet.ReadBits(16);
			VorbisTime vorbisTime = null;
			bool flag = num == 0;
			if (flag)
			{
				vorbisTime = new VorbisTime.Time0(vorbis);
			}
			bool flag2 = vorbisTime == null;
			if (flag2)
			{
				throw new InvalidDataException();
			}
			vorbisTime.Init(packet);
			return vorbisTime;
		}

		// Token: 0x06000102 RID: 258 RVA: 0x00008365 File Offset: 0x00006565
		protected VorbisTime(VorbisStreamDecoder vorbis)
		{
		}

		// Token: 0x06000103 RID: 259
		protected abstract void Init(DataPacket packet);

		// Token: 0x02000167 RID: 359
		private class Time0 : VorbisTime
		{
			// Token: 0x06000CFD RID: 3325 RVA: 0x00040EF3 File Offset: 0x0003F0F3
			internal Time0(VorbisStreamDecoder vorbis) : base(vorbis)
			{
			}

			// Token: 0x06000CFE RID: 3326 RVA: 0x00040EFE File Offset: 0x0003F0FE
			protected override void Init(DataPacket packet)
			{
			}
		}
	}
}
