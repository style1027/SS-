using System;

namespace Engine.Graphics
{
	// Token: 0x0200013F RID: 319
	public sealed class SamplerState : LockOnFirstUse
	{
		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000BE7 RID: 3047 RVA: 0x0003C66C File Offset: 0x0003A86C
		// (set) Token: 0x06000BE8 RID: 3048 RVA: 0x0003C684 File Offset: 0x0003A884
		public TextureFilterMode FilterMode
		{
			get
			{
				return this.m_filterMode;
			}
			set
			{
				base.ThrowIfLocked();
				this.m_filterMode = value;
			}
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x06000BE9 RID: 3049 RVA: 0x0003C698 File Offset: 0x0003A898
		// (set) Token: 0x06000BEA RID: 3050 RVA: 0x0003C6B0 File Offset: 0x0003A8B0
		public TextureAddressMode AddressModeU
		{
			get
			{
				return this.m_addressModeU;
			}
			set
			{
				base.ThrowIfLocked();
				this.m_addressModeU = value;
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x06000BEB RID: 3051 RVA: 0x0003C6C4 File Offset: 0x0003A8C4
		// (set) Token: 0x06000BEC RID: 3052 RVA: 0x0003C6DC File Offset: 0x0003A8DC
		public TextureAddressMode AddressModeV
		{
			get
			{
				return this.m_addressModeV;
			}
			set
			{
				base.ThrowIfLocked();
				this.m_addressModeV = value;
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x06000BED RID: 3053 RVA: 0x0003C6F0 File Offset: 0x0003A8F0
		// (set) Token: 0x06000BEE RID: 3054 RVA: 0x0003C708 File Offset: 0x0003A908
		public int MaxAnisotropy
		{
			get
			{
				return this.m_maxAnisotropy;
			}
			set
			{
				base.ThrowIfLocked();
				this.m_maxAnisotropy = MathUtils.Max(value, 1);
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06000BEF RID: 3055 RVA: 0x0003C720 File Offset: 0x0003A920
		// (set) Token: 0x06000BF0 RID: 3056 RVA: 0x0003C738 File Offset: 0x0003A938
		public float MinLod
		{
			get
			{
				return this.m_minLod;
			}
			set
			{
				base.ThrowIfLocked();
				this.m_minLod = value;
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000BF1 RID: 3057 RVA: 0x0003C74C File Offset: 0x0003A94C
		// (set) Token: 0x06000BF2 RID: 3058 RVA: 0x0003C764 File Offset: 0x0003A964
		public float MaxLod
		{
			get
			{
				return this.m_maxLod;
			}
			set
			{
				base.ThrowIfLocked();
				this.m_maxLod = value;
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x06000BF3 RID: 3059 RVA: 0x0003C778 File Offset: 0x0003A978
		// (set) Token: 0x06000BF4 RID: 3060 RVA: 0x0003C790 File Offset: 0x0003A990
		public float MipLodBias
		{
			get
			{
				return this.m_mipLodBias;
			}
			set
			{
				base.ThrowIfLocked();
				this.m_mipLodBias = value;
			}
		}

		// Token: 0x0400055E RID: 1374
		private TextureFilterMode m_filterMode;

		// Token: 0x0400055F RID: 1375
		private TextureAddressMode m_addressModeU;

		// Token: 0x04000560 RID: 1376
		private TextureAddressMode m_addressModeV;

		// Token: 0x04000561 RID: 1377
		private int m_maxAnisotropy;

		// Token: 0x04000562 RID: 1378
		private float m_minLod = -1000f;

		// Token: 0x04000563 RID: 1379
		private float m_maxLod = 1000f;

		// Token: 0x04000564 RID: 1380
		private float m_mipLodBias;

		// Token: 0x04000565 RID: 1381
		public static SamplerState PointClamp = new SamplerState
		{
			FilterMode = TextureFilterMode.Point,
			AddressModeU = TextureAddressMode.Clamp,
			AddressModeV = TextureAddressMode.Clamp,
			IsLocked = true
		};

		// Token: 0x04000566 RID: 1382
		public static SamplerState PointWrap = new SamplerState
		{
			FilterMode = TextureFilterMode.Point,
			AddressModeU = TextureAddressMode.Wrap,
			AddressModeV = TextureAddressMode.Wrap,
			IsLocked = true
		};

		// Token: 0x04000567 RID: 1383
		public static SamplerState LinearClamp = new SamplerState
		{
			FilterMode = TextureFilterMode.Linear,
			AddressModeU = TextureAddressMode.Clamp,
			AddressModeV = TextureAddressMode.Clamp,
			IsLocked = true
		};

		// Token: 0x04000568 RID: 1384
		public static SamplerState LinearWrap = new SamplerState
		{
			FilterMode = TextureFilterMode.Linear,
			AddressModeU = TextureAddressMode.Wrap,
			AddressModeV = TextureAddressMode.Wrap,
			IsLocked = true
		};

		// Token: 0x04000569 RID: 1385
		public static SamplerState AnisotropicClamp = new SamplerState
		{
			FilterMode = TextureFilterMode.Anisotropic,
			AddressModeU = TextureAddressMode.Clamp,
			AddressModeV = TextureAddressMode.Clamp,
			MaxAnisotropy = 16,
			IsLocked = true
		};

		// Token: 0x0400056A RID: 1386
		public static SamplerState AnisotropicWrap = new SamplerState
		{
			FilterMode = TextureFilterMode.Anisotropic,
			AddressModeU = TextureAddressMode.Wrap,
			AddressModeV = TextureAddressMode.Wrap,
			MaxAnisotropy = 16,
			IsLocked = true
		};
	}
}
