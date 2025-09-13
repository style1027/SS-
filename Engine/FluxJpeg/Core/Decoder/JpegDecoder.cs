using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using FluxJpeg.Core.IO;

namespace FluxJpeg.Core.Decoder
{
	// Token: 0x0200007E RID: 126
	internal class JpegDecoder
	{
		// Token: 0x170000BA RID: 186
		// (get) Token: 0x0600048E RID: 1166 RVA: 0x00019CA7 File Offset: 0x00017EA7
		// (set) Token: 0x0600048F RID: 1167 RVA: 0x00019CAF File Offset: 0x00017EAF
		public BlockUpsamplingMode BlockUpsamplingMode { get; set; }

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x06000490 RID: 1168 RVA: 0x00019CB8 File Offset: 0x00017EB8
		// (remove) Token: 0x06000491 RID: 1169 RVA: 0x00019CF0 File Offset: 0x00017EF0
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event EventHandler<JpegDecodeProgressChangedArgs> DecodeProgressChanged;

		// Token: 0x06000492 RID: 1170 RVA: 0x00019D28 File Offset: 0x00017F28
		public JpegDecoder(Stream input)
		{
			this.jpegReader = new JPEGBinaryReader(input);
			bool flag = this.jpegReader.GetNextMarker() != 216;
			if (flag)
			{
				throw new Exception("Failed to find SOI marker.");
			}
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x00019DA8 File Offset: 0x00017FA8
		private bool TryParseJFIF(byte[] data)
		{
			FluxJpeg.Core.IO.BinaryReader binaryReader = new FluxJpeg.Core.IO.BinaryReader(new MemoryStream(data));
			int num = data.Length + 2;
			bool flag = num < (int)JpegDecoder.JFIF_FIXED_LENGTH;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				byte[] array = new byte[5];
				binaryReader.Read(array, 0, array.Length);
				bool flag2 = array[0] != 74 || array[1] != 70 || array[2] != 73 || array[3] != 70 || array[4] > 0;
				if (flag2)
				{
					result = false;
				}
				else
				{
					this.majorVersion = binaryReader.ReadByte();
					this.minorVersion = binaryReader.ReadByte();
					bool flag3 = this.majorVersion != 1 || (this.majorVersion == 1 && this.minorVersion > 2);
					if (flag3)
					{
						result = false;
					}
					else
					{
						this.Units = (JpegDecoder.UnitType)binaryReader.ReadByte();
						bool flag4 = this.Units != JpegDecoder.UnitType.None && this.Units != JpegDecoder.UnitType.Inches && this.Units != JpegDecoder.UnitType.Centimeters;
						if (flag4)
						{
							result = false;
						}
						else
						{
							this.XDensity = binaryReader.ReadShort();
							this.YDensity = binaryReader.ReadShort();
							this.Xthumbnail = binaryReader.ReadByte();
							this.Ythumbnail = binaryReader.ReadByte();
							int num2 = (int)(3 * this.Xthumbnail * this.Ythumbnail);
							bool flag5 = num > (int)JpegDecoder.JFIF_FIXED_LENGTH && num2 != num - (int)JpegDecoder.JFIF_FIXED_LENGTH;
							if (flag5)
							{
								result = false;
							}
							else
							{
								bool flag6 = num2 > 0;
								if (flag6)
								{
									this.thumbnail = new byte[num2];
									bool flag7 = binaryReader.Read(this.thumbnail, 0, num2) != num2;
									if (flag7)
									{
										return false;
									}
								}
								result = true;
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x00019F4C File Offset: 0x0001814C
		public DecodedJpeg Decode()
		{
			JPEGFrame jPEGFrame = null;
			int resetInterval = 0;
			bool flag = false;
			bool flag2 = false;
			List<JpegHeader> list = new List<JpegHeader>();
			for (;;)
			{
				bool abort = this.DecodeProgress.Abort;
				if (abort)
				{
					break;
				}
				switch (this.marker)
				{
				case 192:
				case 194:
				{
					this.progressive = (this.marker == 194);
					this.jpegFrames.Add(new JPEGFrame());
					jPEGFrame = this.jpegFrames[this.jpegFrames.Count - 1];
					jPEGFrame.ProgressUpdateMethod = new Action<long>(this.UpdateStreamProgress);
					this.jpegReader.ReadShort();
					jPEGFrame.setPrecision(this.jpegReader.ReadByte());
					jPEGFrame.ScanLines = this.jpegReader.ReadShort();
					jPEGFrame.SamplesPerLine = this.jpegReader.ReadShort();
					jPEGFrame.ComponentCount = this.jpegReader.ReadByte();
					this.DecodeProgress.Height = (int)jPEGFrame.Height;
					this.DecodeProgress.Width = (int)jPEGFrame.Width;
					this.DecodeProgress.SizeReady = true;
					bool flag3 = this.DecodeProgressChanged != null;
					if (flag3)
					{
						this.DecodeProgressChanged(this, this.DecodeProgress);
						bool abort2 = this.DecodeProgress.Abort;
						if (abort2)
						{
							goto Block_17;
						}
					}
					for (int i = 0; i < (int)jPEGFrame.ComponentCount; i++)
					{
						byte componentID = this.jpegReader.ReadByte();
						byte num5 = this.jpegReader.ReadByte();
						byte quantizationTableID = this.jpegReader.ReadByte();
						byte sampleHFactor = (byte)(num5 >> 4);
						byte sampleVFactor = num5 & 15;
						jPEGFrame.AddComponent(componentID, sampleHFactor, sampleVFactor, quantizationTableID);
					}
					break;
				}
				case 193:
				case 195:
				case 197:
				case 198:
				case 199:
				case 201:
				case 202:
				case 203:
				case 205:
				case 206:
				case 207:
					goto IL_956;
				case 196:
				{
					int num6 = (int)(this.jpegReader.ReadShort() - 2);
					while (num6 > 0)
					{
						byte num7 = this.jpegReader.ReadByte();
						byte b = (byte)(num7 >> 4);
						byte b2 = num7 & 15;
						short[] array = new short[16];
						for (int j = 0; j < array.Length; j++)
						{
							array[j] = (short)this.jpegReader.ReadByte();
						}
						int num8 = 0;
						for (int k = 0; k < 16; k++)
						{
							num8 += (int)array[k];
						}
						num6 -= num8 + 17;
						short[] array2 = new short[num8];
						for (int l = 0; l < array2.Length; l++)
						{
							array2[l] = (short)this.jpegReader.ReadByte();
						}
						bool flag4 = b == HuffmanTable.JPEG_DC_TABLE;
						if (flag4)
						{
							this.dcTables[(int)b2] = new JpegHuffmanTable(array, array2);
						}
						else
						{
							bool flag5 = b == HuffmanTable.JPEG_AC_TABLE;
							if (flag5)
							{
								this.acTables[(int)b2] = new JpegHuffmanTable(array, array2);
							}
						}
					}
					break;
				}
				case 217:
				{
					bool flag6 = this.jpegFrames.Count == 0;
					if (flag6)
					{
						goto Block_32;
					}
					bool flag7 = this.jpegFrames.Count > 1;
					if (flag7)
					{
						jPEGFrame = (from f in this.jpegFrames
						orderby (int)(f.Width * f.Height) descending
						select f).FirstOrDefault<JPEGFrame>();
					}
					byte[][,] raster = Image.CreateRaster((int)jPEGFrame.Width, (int)jPEGFrame.Height, (int)jPEGFrame.ComponentCount);
					IList<JpegComponent> components = jPEGFrame.Scan.Components;
					int stepsTotal = components.Count * 3;
					int num9 = 0;
					for (int m = 0; m < components.Count; m++)
					{
						JpegComponent jpegComponent = components[m];
						jpegComponent.QuantizationTable = this.qTables[(int)jpegComponent.quant_id].Table;
						jpegComponent.quantizeData();
						this.UpdateProgress(++num9, stepsTotal);
						jpegComponent.idctData();
						this.UpdateProgress(++num9, stepsTotal);
						jpegComponent.writeDataScaled(raster, m, this.BlockUpsamplingMode);
						this.UpdateProgress(++num9, stepsTotal);
						GC.Collect();
					}
					bool flag8 = jPEGFrame.ComponentCount == 1;
					if (flag8)
					{
						ColorModel cm = new ColorModel
						{
							colorspace = ColorSpace.Gray,
							Opaque = true
						};
						this.image = new Image(cm, raster);
					}
					else
					{
						bool flag9 = jPEGFrame.ComponentCount != 3;
						if (flag9)
						{
							goto Block_37;
						}
						ColorModel cm2 = new ColorModel
						{
							colorspace = ColorSpace.YCbCr,
							Opaque = true
						};
						this.image = new Image(cm2, raster);
					}
					Func<double, double> func = (double x) => (this.Units != JpegDecoder.UnitType.Inches) ? (x / 2.54) : x;
					this.image.DensityX = func((double)this.XDensity);
					this.image.DensityY = func((double)this.YDensity);
					break;
				}
				case 218:
				{
					this.jpegReader.ReadShort();
					byte b3 = this.jpegReader.ReadByte();
					byte[] array3 = new byte[(int)b3];
					for (int n = 0; n < (int)b3; n++)
					{
						byte b4 = this.jpegReader.ReadByte();
						byte num10 = this.jpegReader.ReadByte();
						int num11 = num10 >> 4 & 15;
						int num12 = (int)(num10 & 15);
						jPEGFrame.setHuffmanTables(b4, this.acTables[(int)((byte)num12)], this.dcTables[(int)((byte)num11)]);
						array3[n] = b4;
					}
					byte startSpectralSelection = this.jpegReader.ReadByte();
					byte endSpectralSelection = this.jpegReader.ReadByte();
					byte successiveApproximation = this.jpegReader.ReadByte();
					bool flag10 = !this.progressive;
					if (flag10)
					{
						jPEGFrame.DecodeScanBaseline(b3, array3, resetInterval, this.jpegReader, ref this.marker);
						flag = true;
					}
					bool flag11 = this.progressive;
					if (flag11)
					{
						jPEGFrame.DecodeScanProgressive(successiveApproximation, startSpectralSelection, endSpectralSelection, b3, array3, resetInterval, this.jpegReader, ref this.marker);
						flag = true;
					}
					break;
				}
				case 219:
				{
					short num13 = (short)(this.jpegReader.ReadShort() - 2);
					for (int num14 = 0; num14 < (int)(num13 / 65); num14++)
					{
						byte b5 = this.jpegReader.ReadByte();
						int[] array4 = new int[64];
						bool flag12 = (byte)(b5 >> 4) == 0;
						if (flag12)
						{
							for (int num15 = 0; num15 < 64; num15++)
							{
								array4[num15] = (int)this.jpegReader.ReadByte();
							}
						}
						else
						{
							bool flag13 = (byte)(b5 >> 4) == 1;
							if (flag13)
							{
								for (int num16 = 0; num16 < 64; num16++)
								{
									array4[num16] = (int)this.jpegReader.ReadShort();
								}
							}
						}
						this.qTables[(int)(b5 & 15)] = new JpegQuantizationTable(array4);
					}
					break;
				}
				case 220:
					jPEGFrame.ScanLines = this.jpegReader.ReadShort();
					break;
				case 221:
					this.jpegReader.BaseStream.Seek(2L, SeekOrigin.Current);
					resetInterval = (int)this.jpegReader.ReadShort();
					break;
				case 224:
				case 225:
				case 226:
				case 227:
				case 228:
				case 229:
				case 230:
				case 231:
				case 232:
				case 233:
				case 234:
				case 235:
				case 236:
				case 237:
				case 238:
				case 239:
				case 254:
				{
					JpegHeader jpegHeader = this.ExtractHeader();
					bool flag14 = jpegHeader.Marker == 225 && jpegHeader.Data.Length >= 6;
					if (flag14)
					{
						byte[] data = jpegHeader.Data;
						bool flag15 = data[0] == 69 && data[1] == 120 && data[2] == 105 && data[3] == 102 && data[4] == 0;
						if (flag15)
						{
							byte b6 = data[5];
						}
					}
					bool flag16 = jpegHeader.Data.Length >= 5 && jpegHeader.Marker == 238;
					if (flag16)
					{
						Encoding.UTF8.GetString(jpegHeader.Data, 0, 5) == "Adobe";
					}
					list.Add(jpegHeader);
					bool flag17 = flag2 || this.marker != 224;
					if (!flag17)
					{
						flag2 = this.TryParseJFIF(jpegHeader.Data);
						bool flag18 = flag2;
						if (flag18)
						{
							jpegHeader.IsJFIF = true;
							this.marker = this.jpegReader.GetNextMarker();
							bool flag19 = this.marker == 224;
							if (flag19)
							{
								jpegHeader = this.ExtractHeader();
								list.Add(jpegHeader);
							}
							else
							{
								flag = true;
							}
						}
					}
					break;
				}
				}
				bool flag20 = flag;
				if (flag20)
				{
					flag = false;
				}
				else
				{
					try
					{
						this.marker = this.jpegReader.GetNextMarker();
					}
					catch (EndOfStreamException)
					{
						goto IL_992;
					}
				}
			}
			return null;
			Block_17:
			return null;
			Block_32:
			throw new NotSupportedException("No JPEG frames could be located.");
			Block_37:
			throw new NotSupportedException("Unsupported Color Mode: 4 Component Color Mode found.");
			IL_956:
			throw new NotSupportedException("Unsupported codec type.");
			IL_992:
			return new DecodedJpeg(this.image, list);
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x0001A910 File Offset: 0x00018B10
		private JpegHeader ExtractHeader()
		{
			int num = (int)(this.jpegReader.ReadShort() - 2);
			byte[] array = new byte[num];
			this.jpegReader.Read(array, 0, num);
			return new JpegHeader
			{
				Marker = this.marker,
				Data = array
			};
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x0001A960 File Offset: 0x00018B60
		private void UpdateStreamProgress(long StreamPosition)
		{
			bool flag = this.DecodeProgressChanged != null;
			if (flag)
			{
				this.DecodeProgress.ReadPosition = StreamPosition;
				this.DecodeProgressChanged(this, this.DecodeProgress);
			}
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x0001A99C File Offset: 0x00018B9C
		private void UpdateProgress(int stepsFinished, int stepsTotal)
		{
			bool flag = this.DecodeProgressChanged != null;
			if (flag)
			{
				this.DecodeProgress.DecodeProgress = (double)stepsFinished / (double)stepsTotal;
				this.DecodeProgressChanged(this, this.DecodeProgress);
			}
		}

		// Token: 0x040002CA RID: 714
		public static long ProgressUpdateByteInterval = 100L;

		// Token: 0x040002CB RID: 715
		private JpegDecodeProgressChangedArgs DecodeProgress = new JpegDecodeProgressChangedArgs();

		// Token: 0x040002CC RID: 716
		private byte majorVersion;

		// Token: 0x040002CD RID: 717
		private byte minorVersion;

		// Token: 0x040002CE RID: 718
		private JpegDecoder.UnitType Units;

		// Token: 0x040002CF RID: 719
		private ushort XDensity;

		// Token: 0x040002D0 RID: 720
		private ushort YDensity;

		// Token: 0x040002D1 RID: 721
		private byte Xthumbnail;

		// Token: 0x040002D2 RID: 722
		private byte Ythumbnail;

		// Token: 0x040002D3 RID: 723
		private byte[] thumbnail;

		// Token: 0x040002D4 RID: 724
		private Image image;

		// Token: 0x040002D5 RID: 725
		private bool progressive;

		// Token: 0x040002D6 RID: 726
		private byte marker;

		// Token: 0x040002D7 RID: 727
		internal const byte MAJOR_VERSION = 1;

		// Token: 0x040002D8 RID: 728
		internal const byte MINOR_VERSION = 2;

		// Token: 0x040002D9 RID: 729
		internal static short JFIF_FIXED_LENGTH = 16;

		// Token: 0x040002DA RID: 730
		internal static short JFXX_FIXED_LENGTH = 8;

		// Token: 0x040002DB RID: 731
		private JPEGBinaryReader jpegReader;

		// Token: 0x040002DC RID: 732
		private List<JPEGFrame> jpegFrames = new List<JPEGFrame>();

		// Token: 0x040002DD RID: 733
		private JpegHuffmanTable[] dcTables = new JpegHuffmanTable[4];

		// Token: 0x040002DE RID: 734
		private JpegHuffmanTable[] acTables = new JpegHuffmanTable[4];

		// Token: 0x040002DF RID: 735
		private JpegQuantizationTable[] qTables = new JpegQuantizationTable[4];

		// Token: 0x02000172 RID: 370
		private enum UnitType
		{
			// Token: 0x0400068F RID: 1679
			None,
			// Token: 0x04000690 RID: 1680
			Inches,
			// Token: 0x04000691 RID: 1681
			Centimeters
		}
	}
}
