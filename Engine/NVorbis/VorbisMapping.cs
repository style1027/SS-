using System;
using System.IO;

namespace NVorbis
{
	// Token: 0x02000011 RID: 17
	internal abstract class VorbisMapping
	{
		// Token: 0x060000AF RID: 175 RVA: 0x00005E38 File Offset: 0x00004038
		internal static VorbisMapping Init(VorbisStreamDecoder vorbis, DataPacket packet)
		{
			int num = (int)packet.ReadBits(16);
			VorbisMapping vorbisMapping = null;
			bool flag = num == 0;
			if (flag)
			{
				vorbisMapping = new VorbisMapping.Mapping0(vorbis);
			}
			bool flag2 = vorbisMapping == null;
			if (flag2)
			{
				throw new InvalidDataException();
			}
			vorbisMapping.Init(packet);
			return vorbisMapping;
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00005E81 File Offset: 0x00004081
		protected VorbisMapping(VorbisStreamDecoder vorbis)
		{
			this._vorbis = vorbis;
		}

		// Token: 0x060000B1 RID: 177
		protected abstract void Init(DataPacket packet);

		// Token: 0x04000043 RID: 67
		private VorbisStreamDecoder _vorbis;

		// Token: 0x04000044 RID: 68
		internal VorbisMapping.Submap[] Submaps;

		// Token: 0x04000045 RID: 69
		internal VorbisMapping.Submap[] ChannelSubmap;

		// Token: 0x04000046 RID: 70
		internal VorbisMapping.CouplingStep[] CouplingSteps;

		// Token: 0x02000160 RID: 352
		private class Mapping0 : VorbisMapping
		{
			// Token: 0x06000CED RID: 3309 RVA: 0x00040493 File Offset: 0x0003E693
			internal Mapping0(VorbisStreamDecoder vorbis) : base(vorbis)
			{
			}

			// Token: 0x06000CEE RID: 3310 RVA: 0x000404A0 File Offset: 0x0003E6A0
			protected override void Init(DataPacket packet)
			{
				int num = 1;
				bool flag = packet.ReadBit();
				if (flag)
				{
					num += (int)packet.ReadBits(4);
				}
				int num2 = 0;
				bool flag2 = packet.ReadBit();
				if (flag2)
				{
					num2 = (int)packet.ReadBits(8) + 1;
				}
				int count = Utils.ilog(this._vorbis._channels - 1);
				this.CouplingSteps = new VorbisMapping.CouplingStep[num2];
				for (int i = 0; i < num2; i++)
				{
					int num3 = (int)packet.ReadBits(count);
					int num4 = (int)packet.ReadBits(count);
					bool flag3 = num3 == num4 || num3 > this._vorbis._channels - 1 || num4 > this._vorbis._channels - 1;
					if (flag3)
					{
						throw new InvalidDataException();
					}
					this.CouplingSteps[i] = new VorbisMapping.CouplingStep
					{
						Angle = num4,
						Magnitude = num3
					};
				}
				bool flag4 = packet.ReadBits(2) > 0UL;
				if (flag4)
				{
					throw new InvalidDataException();
				}
				int[] array = new int[this._vorbis._channels];
				bool flag5 = num > 1;
				if (flag5)
				{
					for (int j = 0; j < this.ChannelSubmap.Length; j++)
					{
						array[j] = (int)packet.ReadBits(4);
						bool flag6 = array[j] >= num;
						if (flag6)
						{
							throw new InvalidDataException();
						}
					}
				}
				this.Submaps = new VorbisMapping.Submap[num];
				for (int k = 0; k < num; k++)
				{
					packet.ReadBits(8);
					int num5 = (int)packet.ReadBits(8);
					bool flag7 = num5 >= this._vorbis.Floors.Length;
					if (flag7)
					{
						throw new InvalidDataException();
					}
					bool flag8 = (int)packet.ReadBits(8) >= this._vorbis.Residues.Length;
					if (flag8)
					{
						throw new InvalidDataException();
					}
					this.Submaps[k] = new VorbisMapping.Submap
					{
						Floor = this._vorbis.Floors[num5],
						Residue = this._vorbis.Residues[num5]
					};
				}
				this.ChannelSubmap = new VorbisMapping.Submap[this._vorbis._channels];
				for (int l = 0; l < this.ChannelSubmap.Length; l++)
				{
					this.ChannelSubmap[l] = this.Submaps[array[l]];
				}
			}
		}

		// Token: 0x02000161 RID: 353
		internal class Submap
		{
			// Token: 0x06000CEF RID: 3311 RVA: 0x000406FF File Offset: 0x0003E8FF
			internal Submap()
			{
			}

			// Token: 0x04000652 RID: 1618
			internal VorbisFloor Floor;

			// Token: 0x04000653 RID: 1619
			internal VorbisResidue Residue;
		}

		// Token: 0x02000162 RID: 354
		internal class CouplingStep
		{
			// Token: 0x06000CF0 RID: 3312 RVA: 0x00040709 File Offset: 0x0003E909
			internal CouplingStep()
			{
			}

			// Token: 0x04000654 RID: 1620
			internal int Magnitude;

			// Token: 0x04000655 RID: 1621
			internal int Angle;
		}
	}
}
