using System;
using FluxJpeg.Core.IO;

namespace FluxJpeg.Core.Decoder
{
	// Token: 0x0200007F RID: 127
	internal class JPEGFrame
	{
		// Token: 0x170000BB RID: 187
		// (get) Token: 0x0600049A RID: 1178 RVA: 0x0001AA0C File Offset: 0x00018C0C
		// (set) Token: 0x0600049B RID: 1179 RVA: 0x0001AA14 File Offset: 0x00018C14
		public ushort Width { get; private set; }

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x0600049C RID: 1180 RVA: 0x0001AA1D File Offset: 0x00018C1D
		// (set) Token: 0x0600049D RID: 1181 RVA: 0x0001AA25 File Offset: 0x00018C25
		public ushort Height { get; private set; }

		// Token: 0x170000BD RID: 189
		// (set) Token: 0x0600049E RID: 1182 RVA: 0x0001AA2E File Offset: 0x00018C2E
		public ushort ScanLines
		{
			set
			{
				this.Height = value;
			}
		}

		// Token: 0x170000BE RID: 190
		// (set) Token: 0x0600049F RID: 1183 RVA: 0x0001AA39 File Offset: 0x00018C39
		public ushort SamplesPerLine
		{
			set
			{
				this.Width = value;
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x060004A0 RID: 1184 RVA: 0x0001AA44 File Offset: 0x00018C44
		public byte ColorMode
		{
			get
			{
				bool flag = this.ComponentCount != 1;
				byte result;
				if (flag)
				{
					result = JPEGFrame.JPEG_COLOR_YCbCr;
				}
				else
				{
					result = JPEGFrame.JPEG_COLOR_GRAY;
				}
				return result;
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x060004A1 RID: 1185 RVA: 0x0001AA74 File Offset: 0x00018C74
		// (set) Token: 0x060004A2 RID: 1186 RVA: 0x0001AA7C File Offset: 0x00018C7C
		public byte ComponentCount { get; set; }

		// Token: 0x060004A3 RID: 1187 RVA: 0x0001AA85 File Offset: 0x00018C85
		public void AddComponent(byte componentID, byte sampleHFactor, byte sampleVFactor, byte quantizationTableID)
		{
			this.Scan.AddComponent(componentID, sampleHFactor, sampleVFactor, quantizationTableID, this.colorMode);
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x0001AA9F File Offset: 0x00018C9F
		public void setPrecision(byte data)
		{
			this.precision = data;
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x0001AAAC File Offset: 0x00018CAC
		public void setHuffmanTables(byte componentID, JpegHuffmanTable ACTable, JpegHuffmanTable DCTable)
		{
			JpegComponent componentById = this.Scan.GetComponentById(componentID);
			bool flag = DCTable != null;
			if (flag)
			{
				componentById.setDCTable(DCTable);
			}
			bool flag2 = ACTable != null;
			if (flag2)
			{
				componentById.setACTable(ACTable);
			}
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x0001AAEC File Offset: 0x00018CEC
		public void DecodeScanBaseline(byte numberOfComponents, byte[] componentSelector, int resetInterval, JPEGBinaryReader jpegReader, ref byte marker)
		{
			for (int i = 0; i < (int)numberOfComponents; i++)
			{
				JpegComponent componentById = this.Scan.GetComponentById(componentSelector[i]);
				componentById.Decode = new JpegComponent.DecodeFunction(componentById.DecodeBaseline);
			}
			this.DecodeScan(numberOfComponents, componentSelector, resetInterval, jpegReader, ref marker);
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x0001AB3C File Offset: 0x00018D3C
		private int mcus_per_row(JpegComponent c)
		{
			return (((int)(this.Width * (ushort)c.factorH) + (this.Scan.MaxH - 1)) / this.Scan.MaxH + 7) / 8;
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x0001AB7C File Offset: 0x00018D7C
		private void DecodeScan(byte numberOfComponents, byte[] componentSelector, int resetInterval, JPEGBinaryReader jpegReader, ref byte marker)
		{
			jpegReader.eob_run = 0;
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			long position = jpegReader.BaseStream.Position;
			for (;;)
			{
				bool flag = this.ProgressUpdateMethod != null && jpegReader.BaseStream.Position >= position + JpegDecoder.ProgressUpdateByteInterval;
				if (flag)
				{
					position = jpegReader.BaseStream.Position;
					this.ProgressUpdateMethod(position);
				}
				try
				{
					bool flag2 = numberOfComponents == 1;
					if (flag2)
					{
						JpegComponent componentById = this.Scan.GetComponentById(componentSelector[0]);
						componentById.SetBlock(num);
						componentById.DecodeMCU(jpegReader, num3, num4);
						int num6 = this.mcus_per_row(componentById);
						int num7 = (int)Math.Ceiling((double)this.Width / (double)(8 * componentById.factorH));
						num3++;
						num5++;
						bool flag3 = num3 == (int)componentById.factorH;
						if (flag3)
						{
							num3 = 0;
							num++;
						}
						bool flag4 = num5 % num6 == 0;
						if (flag4)
						{
							num5 = 0;
							num4++;
							bool flag5 = num4 == (int)componentById.factorV;
							if (flag5)
							{
								bool flag6 = num3 != 0;
								if (flag6)
								{
									num++;
									num3 = 0;
								}
								num4 = 0;
							}
							else
							{
								num -= num7;
								bool flag7 = num3 != 0;
								if (flag7)
								{
									num++;
									num3 = 0;
								}
							}
						}
					}
					else
					{
						for (int i = 0; i < (int)numberOfComponents; i++)
						{
							JpegComponent componentById2 = this.Scan.GetComponentById(componentSelector[i]);
							componentById2.SetBlock(num2);
							for (int j = 0; j < (int)componentById2.factorV; j++)
							{
								for (int k = 0; k < (int)componentById2.factorH; k++)
								{
									componentById2.DecodeMCU(jpegReader, k, j);
								}
							}
						}
						num++;
						num2++;
					}
				}
				catch (JPEGMarkerFoundException ex)
				{
					marker = ex.Marker;
					bool flag8 = marker != 208 && marker != 209 && marker != 210 && marker != 211 && marker != 212 && marker != 213 && marker != 214 && marker != 215;
					if (flag8)
					{
						break;
					}
					for (int l = 0; l < (int)numberOfComponents; l++)
					{
						JpegComponent componentById3 = this.Scan.GetComponentById(componentSelector[l]);
						bool flag9 = l > 1;
						if (flag9)
						{
							componentById3.padMCU(num2, resetInterval - num);
						}
						componentById3.resetInterval();
					}
					num2 += resetInterval - num;
					num = 0;
				}
			}
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x0001AE44 File Offset: 0x00019044
		public void DecodeScanProgressive(byte successiveApproximation, byte startSpectralSelection, byte endSpectralSelection, byte numberOfComponents, byte[] componentSelector, int resetInterval, JPEGBinaryReader jpegReader, ref byte marker)
		{
			byte b = (byte)(successiveApproximation >> 4);
			byte successiveLow = successiveApproximation & 15;
			bool flag3 = startSpectralSelection > endSpectralSelection || endSpectralSelection > 63;
			if (flag3)
			{
				throw new Exception("Bad spectral selection.");
			}
			bool flag = startSpectralSelection == 0;
			bool flag2 = b > 0;
			bool flag4 = flag;
			if (flag4)
			{
				bool flag5 = endSpectralSelection > 0;
				if (flag5)
				{
					throw new Exception("Bad spectral selection for DC only scan.");
				}
			}
			else
			{
				bool flag6 = numberOfComponents > 1;
				if (flag6)
				{
					throw new Exception("Too many components for AC scan!");
				}
			}
			for (int i = 0; i < (int)numberOfComponents; i++)
			{
				JpegComponent componentById = this.Scan.GetComponentById(componentSelector[i]);
				componentById.successiveLow = (int)successiveLow;
				bool flag7 = flag;
				if (flag7)
				{
					bool flag8 = flag2;
					if (flag8)
					{
						componentById.Decode = new JpegComponent.DecodeFunction(componentById.DecodeDCRefine);
					}
					else
					{
						componentById.Decode = new JpegComponent.DecodeFunction(componentById.DecodeDCFirst);
					}
				}
				else
				{
					componentById.spectralStart = (int)startSpectralSelection;
					componentById.spectralEnd = (int)endSpectralSelection;
					bool flag9 = flag2;
					if (flag9)
					{
						componentById.Decode = new JpegComponent.DecodeFunction(componentById.DecodeACRefine);
					}
					else
					{
						componentById.Decode = new JpegComponent.DecodeFunction(componentById.DecodeACFirst);
					}
				}
			}
			this.DecodeScan(numberOfComponents, componentSelector, resetInterval, jpegReader, ref marker);
		}

		// Token: 0x040002E2 RID: 738
		public static byte JPEG_COLOR_GRAY = 1;

		// Token: 0x040002E3 RID: 739
		public static byte JPEG_COLOR_RGB = 2;

		// Token: 0x040002E4 RID: 740
		public static byte JPEG_COLOR_YCbCr = 3;

		// Token: 0x040002E5 RID: 741
		public static byte JPEG_COLOR_CMYK = 4;

		// Token: 0x040002E6 RID: 742
		public byte precision = 8;

		// Token: 0x040002E7 RID: 743
		public byte colorMode = JPEGFrame.JPEG_COLOR_YCbCr;

		// Token: 0x040002E8 RID: 744
		public JpegScan Scan = new JpegScan();

		// Token: 0x040002E9 RID: 745
		public Action<long> ProgressUpdateMethod;
	}
}
