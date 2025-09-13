using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace FluxJpeg.Core
{
	// Token: 0x02000062 RID: 98
	internal class DecodedJpeg
	{
		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x060003F8 RID: 1016 RVA: 0x000152F6 File Offset: 0x000134F6
		public Image Image
		{
			get
			{
				return this._image;
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x060003F9 RID: 1017 RVA: 0x000152FE File Offset: 0x000134FE
		// (set) Token: 0x060003FA RID: 1018 RVA: 0x00015306 File Offset: 0x00013506
		public bool HasJFIF { get; private set; }

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x060003FB RID: 1019 RVA: 0x0001530F File Offset: 0x0001350F
		public IList<JpegHeader> MetaHeaders
		{
			get
			{
				return new ReadOnlyCollection<JpegHeader>(this._metaHeaders);
			}
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x0001531C File Offset: 0x0001351C
		public DecodedJpeg(Image image, IEnumerable<JpegHeader> metaHeaders)
		{
			this._image = image;
			this._metaHeaders = ((metaHeaders == null) ? new List<JpegHeader>(0) : new List<JpegHeader>(metaHeaders));
			foreach (JpegHeader metaHeader in this._metaHeaders)
			{
				bool isJFIF = metaHeader.IsJFIF;
				if (isJFIF)
				{
					this.HasJFIF = true;
					break;
				}
			}
			int componentCount = this._image.ComponentCount;
			this.compWidth = new int[componentCount];
			this.compHeight = new int[componentCount];
			this.BlockWidth = new int[componentCount];
			this.BlockHeight = new int[componentCount];
			this.Initialize();
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x00015438 File Offset: 0x00013638
		public DecodedJpeg(Image image) : this(image, null)
		{
			this._metaHeaders = new List<JpegHeader>();
			string s = "Jpeg Codec | fluxcapacity.net ";
			this._metaHeaders.Add(new JpegHeader
			{
				Marker = 254,
				Data = Encoding.UTF8.GetBytes(s)
			});
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x00015490 File Offset: 0x00013690
		private void Initialize()
		{
			int width = this._image.Width;
			int height = this._image.Height;
			this.MaxHsampFactor = 1;
			this.MaxVsampFactor = 1;
			for (int i = 0; i < this._image.ComponentCount; i++)
			{
				this.MaxHsampFactor = Math.Max(this.MaxHsampFactor, this.HsampFactor[i]);
				this.MaxVsampFactor = Math.Max(this.MaxVsampFactor, this.VsampFactor[i]);
			}
			for (int j = 0; j < this._image.ComponentCount; j++)
			{
				this.compWidth[j] = ((width % 8 != 0) ? ((int)Math.Ceiling((double)width / 8.0) * 8) : width) / this.MaxHsampFactor * this.HsampFactor[j];
				bool flag = this.compWidth[j] != width / this.MaxHsampFactor * this.HsampFactor[j];
				if (flag)
				{
					this.lastColumnIsDummy[j] = true;
				}
				this.BlockWidth[j] = (int)Math.Ceiling((double)this.compWidth[j] / 8.0);
				this.compHeight[j] = ((height % 8 != 0) ? ((int)Math.Ceiling((double)height / 8.0) * 8) : height) / this.MaxVsampFactor * this.VsampFactor[j];
				bool flag2 = this.compHeight[j] != height / this.MaxVsampFactor * this.VsampFactor[j];
				if (flag2)
				{
					this.lastRowIsDummy[j] = true;
				}
				this.BlockHeight[j] = (int)Math.Ceiling((double)this.compHeight[j] / 8.0);
			}
		}

		// Token: 0x04000212 RID: 530
		private Image _image;

		// Token: 0x04000213 RID: 531
		internal int[] BlockWidth;

		// Token: 0x04000214 RID: 532
		internal int[] BlockHeight;

		// Token: 0x04000215 RID: 533
		internal int Precision = 8;

		// Token: 0x04000216 RID: 534
		internal int[] HsampFactor = new int[]
		{
			1,
			1,
			1
		};

		// Token: 0x04000217 RID: 535
		internal int[] VsampFactor = new int[]
		{
			1,
			1,
			1
		};

		// Token: 0x04000218 RID: 536
		internal bool[] lastColumnIsDummy = new bool[3];

		// Token: 0x04000219 RID: 537
		internal bool[] lastRowIsDummy = new bool[3];

		// Token: 0x0400021A RID: 538
		internal int[] compWidth;

		// Token: 0x0400021B RID: 539
		internal int[] compHeight;

		// Token: 0x0400021C RID: 540
		internal int MaxHsampFactor;

		// Token: 0x0400021D RID: 541
		internal int MaxVsampFactor;

		// Token: 0x0400021E RID: 542
		private List<JpegHeader> _metaHeaders;
	}
}
