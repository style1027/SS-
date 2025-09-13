using System;

namespace OpenTK.Graphics
{
	// Token: 0x020001B7 RID: 439
	public sealed class GraphicsContextVersion
	{
		// Token: 0x06000BDD RID: 3037 RVA: 0x000271CC File Offset: 0x000253CC
		internal GraphicsContextVersion(int minor, int major, string vendor, string renderer)
		{
			this.Minor = minor;
			this.Major = major;
			this.Vendor = vendor;
			this.Renderer = renderer;
		}

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x06000BDE RID: 3038 RVA: 0x00027208 File Offset: 0x00025408
		// (set) Token: 0x06000BDF RID: 3039 RVA: 0x00027210 File Offset: 0x00025410
		public int Minor
		{
			get
			{
				return this.minor;
			}
			private set
			{
				this.minor = value;
			}
		}

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x06000BE0 RID: 3040 RVA: 0x0002721C File Offset: 0x0002541C
		// (set) Token: 0x06000BE1 RID: 3041 RVA: 0x00027224 File Offset: 0x00025424
		public int Major
		{
			get
			{
				return this.major;
			}
			private set
			{
				this.major = value;
			}
		}

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x06000BE2 RID: 3042 RVA: 0x00027230 File Offset: 0x00025430
		// (set) Token: 0x06000BE3 RID: 3043 RVA: 0x00027238 File Offset: 0x00025438
		public string Vendor
		{
			get
			{
				return this.vendor;
			}
			private set
			{
				this.vendor = value;
			}
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x06000BE4 RID: 3044 RVA: 0x00027244 File Offset: 0x00025444
		// (set) Token: 0x06000BE5 RID: 3045 RVA: 0x0002724C File Offset: 0x0002544C
		public string Renderer
		{
			get
			{
				return this.renderer;
			}
			private set
			{
				this.renderer = value;
			}
		}

		// Token: 0x0400120B RID: 4619
		private int minor;

		// Token: 0x0400120C RID: 4620
		private int major;

		// Token: 0x0400120D RID: 4621
		private string vendor = string.Empty;

		// Token: 0x0400120E RID: 4622
		private string renderer = string.Empty;
	}
}
