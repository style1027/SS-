using System;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using Engine.Media;

namespace Engine.Graphics
{
	// Token: 0x02000146 RID: 326
	public class Texture2D : GraphicsResource
	{
		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06000C26 RID: 3110 RVA: 0x0003D357 File Offset: 0x0003B557
		public IntPtr NativeHandle
		{
			get
			{
				return (IntPtr)this.m_texture;
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06000C27 RID: 3111 RVA: 0x0003D364 File Offset: 0x0003B564
		// (set) Token: 0x06000C28 RID: 3112 RVA: 0x0003D37B File Offset: 0x0003B57B
		public string DebugName
		{
			get
			{
				return string.Empty;
			}
			set
			{
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06000C29 RID: 3113 RVA: 0x0003D37E File Offset: 0x0003B57E
		// (set) Token: 0x06000C2A RID: 3114 RVA: 0x0003D386 File Offset: 0x0003B586
		public int Width { get; private set; }

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06000C2B RID: 3115 RVA: 0x0003D38F File Offset: 0x0003B58F
		// (set) Token: 0x06000C2C RID: 3116 RVA: 0x0003D397 File Offset: 0x0003B597
		public int Height { get; private set; }

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06000C2D RID: 3117 RVA: 0x0003D3A0 File Offset: 0x0003B5A0
		// (set) Token: 0x06000C2E RID: 3118 RVA: 0x0003D3A8 File Offset: 0x0003B5A8
		public ColorFormat ColorFormat { get; private set; }

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x06000C2F RID: 3119 RVA: 0x0003D3B1 File Offset: 0x0003B5B1
		// (set) Token: 0x06000C30 RID: 3120 RVA: 0x0003D3B9 File Offset: 0x0003B5B9
		public int MipLevelsCount { get; private set; }

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000C31 RID: 3121 RVA: 0x0003D3C2 File Offset: 0x0003B5C2
		// (set) Token: 0x06000C32 RID: 3122 RVA: 0x0003D3CA File Offset: 0x0003B5CA
		public object Tag { get; set; }

		// Token: 0x06000C33 RID: 3123 RVA: 0x0003D3D3 File Offset: 0x0003B5D3
		public Texture2D(int width, int height, int mipLevelsCount, ColorFormat colorFormat)
		{
			this.InitializeTexture2D(width, height, mipLevelsCount, colorFormat);
			this.AllocateTexture();
		}

		// Token: 0x06000C34 RID: 3124 RVA: 0x0003D3F0 File Offset: 0x0003B5F0
		public override void Dispose()
		{
			base.Dispose();
			this.DeleteTexture();
		}

		// Token: 0x06000C35 RID: 3125 RVA: 0x0003D404 File Offset: 0x0003B604
		public void SetData<T>(int mipLevel, T[] source, int sourceStartIndex = 0) where T : struct
		{
			this.VerifyParametersSetData<T>(mipLevel, source, sourceStartIndex);
			GCHandle gCHandle = GCHandle.Alloc(source, GCHandleType.Pinned);
			try
			{
				int width = MathUtils.Max(this.Width >> mipLevel, 1);
				int height = MathUtils.Max(this.Height >> mipLevel, 1);
				IntPtr pixels = gCHandle.AddrOfPinnedObject() + sourceStartIndex * Utilities.SizeOf<T>();
			}
			finally
			{
				gCHandle.Free();
			}
		}

		// Token: 0x06000C36 RID: 3126 RVA: 0x0003D47C File Offset: 0x0003B67C
		public override void HandleDeviceLost()
		{
			this.DeleteTexture();
		}

		// Token: 0x06000C37 RID: 3127 RVA: 0x0003D486 File Offset: 0x0003B686
		public override void HandleDeviceReset()
		{
			this.AllocateTexture();
		}

		// Token: 0x06000C38 RID: 3128 RVA: 0x0003D490 File Offset: 0x0003B690
		private void AllocateTexture()
		{
		}

		// Token: 0x06000C39 RID: 3129 RVA: 0x0003D494 File Offset: 0x0003B694
		private void DeleteTexture()
		{
			bool flag = this.m_texture != 0;
			if (flag)
			{
				GLWrapper.DeleteTexture(this.m_texture);
				this.m_texture = 0;
			}
		}

		// Token: 0x06000C3A RID: 3130 RVA: 0x0003D4C4 File Offset: 0x0003B6C4
		public override int GetGpuMemoryUsage()
		{
			int num = 0;
			for (int i = 0; i < this.MipLevelsCount; i++)
			{
				int num2 = MathUtils.Max(this.Width >> i, 1);
				int num3 = MathUtils.Max(this.Height >> i, 1);
				num += this.ColorFormat.GetSize() * num2 * num3;
			}
			return num;
		}

		// Token: 0x06000C3B RID: 3131 RVA: 0x0003D52C File Offset: 0x0003B72C
		public static Texture2D Load(Image image, int mipLevelsCount = 1)
		{
			Texture2D texture2D = new Texture2D(image.Width, image.Height, mipLevelsCount, ColorFormat.Rgba8888);
			bool flag = mipLevelsCount > 1;
			if (flag)
			{
				Image[] array = Image.GenerateMipmaps(image, mipLevelsCount).ToArray<Image>();
				for (int i = 0; i < array.Length; i++)
				{
					texture2D.SetData<Color>(i, array[i].Pixels, 0);
				}
			}
			else
			{
				texture2D.SetData<Color>(0, image.Pixels, 0);
			}
			texture2D.Tag = image;
			return texture2D;
		}

		// Token: 0x06000C3C RID: 3132 RVA: 0x0003D5B0 File Offset: 0x0003B7B0
		public static Texture2D Load(Stream stream, bool premultiplyAlpha = false, int mipLevelsCount = 1)
		{
			Image image = Image.Load(stream);
			if (premultiplyAlpha)
			{
				Image.PremultiplyAlpha(image);
			}
			return Texture2D.Load(image, mipLevelsCount);
		}

		// Token: 0x06000C3D RID: 3133 RVA: 0x0003D5E0 File Offset: 0x0003B7E0
		public static Texture2D Load(string fileName, bool premultiplyAlpha = false, int mipLevelsCount = 1)
		{
			Texture2D result;
			using (Stream stream = Storage.OpenFile(fileName, OpenFileMode.Read))
			{
				result = Texture2D.Load(stream, premultiplyAlpha, mipLevelsCount);
			}
			return result;
		}

		// Token: 0x06000C3E RID: 3134 RVA: 0x0003D620 File Offset: 0x0003B820
		internal void InitializeTexture2D(int width, int height, int mipLevelsCount, ColorFormat colorFormat)
		{
			bool flag = width < 1;
			if (flag)
			{
				throw new ArgumentOutOfRangeException("width");
			}
			bool flag2 = height < 1;
			if (flag2)
			{
				throw new ArgumentOutOfRangeException("height");
			}
			bool flag3 = mipLevelsCount < 1;
			if (flag3)
			{
				throw new ArgumentOutOfRangeException("mipLevelsCount");
			}
			this.Width = width;
			this.Height = height;
			this.ColorFormat = colorFormat;
			bool flag4 = mipLevelsCount > 1;
			if (flag4)
			{
				int num = 0;
				for (int num2 = MathUtils.Max(width, height); num2 >= 1; num2 /= 2)
				{
					num++;
				}
				this.MipLevelsCount = MathUtils.Min(num, mipLevelsCount);
			}
			else
			{
				this.MipLevelsCount = 1;
			}
		}

		// Token: 0x06000C3F RID: 3135 RVA: 0x0003D6D4 File Offset: 0x0003B8D4
		private void VerifyParametersSetData<T>(int mipLevel, T[] source, int sourceStartIndex = 0) where T : struct
		{
			base.VerifyNotDisposed();
			int num = Utilities.SizeOf<T>();
			int size = this.ColorFormat.GetSize();
			int num2 = MathUtils.Max(this.Width >> mipLevel, 1);
			int num3 = MathUtils.Max(this.Height >> mipLevel, 1);
			int num4 = size * num2 * num3;
			bool flag = source == null;
			if (flag)
			{
				throw new ArgumentNullException("source");
			}
			bool flag2 = mipLevel < 0 || mipLevel >= this.MipLevelsCount;
			if (flag2)
			{
				throw new ArgumentOutOfRangeException("mipLevel");
			}
			bool flag3 = num > size;
			if (flag3)
			{
				throw new ArgumentNullException("Source array element size is larger than pixel size.");
			}
			bool flag4 = size % num != 0;
			if (flag4)
			{
				throw new ArgumentNullException("Pixel size is not an integer multiple of source array element size.");
			}
			bool flag5 = sourceStartIndex < 0 || (source.Length - sourceStartIndex) * num < num4;
			if (flag5)
			{
				throw new InvalidOperationException("Not enough data in source array.");
			}
		}

		// Token: 0x0400059B RID: 1435
		internal int m_texture;
	}
}
