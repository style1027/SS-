using System;

namespace OpenTK
{
	// Token: 0x02000048 RID: 72
	public class ToolkitOptions
	{
		// Token: 0x060004FB RID: 1275 RVA: 0x00014B50 File Offset: 0x00012D50
		static ToolkitOptions()
		{
			ToolkitOptions.Default.EnableHighResolution = true;
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060004FC RID: 1276 RVA: 0x00014B68 File Offset: 0x00012D68
		// (set) Token: 0x060004FD RID: 1277 RVA: 0x00014B70 File Offset: 0x00012D70
		public PlatformBackend Backend { get; set; }

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060004FE RID: 1278 RVA: 0x00014B7C File Offset: 0x00012D7C
		// (set) Token: 0x060004FF RID: 1279 RVA: 0x00014B84 File Offset: 0x00012D84
		public bool EnableHighResolution { get; set; }

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x06000500 RID: 1280 RVA: 0x00014B90 File Offset: 0x00012D90
		// (set) Token: 0x06000501 RID: 1281 RVA: 0x00014B98 File Offset: 0x00012D98
		public static ToolkitOptions Default { get; private set; } = new ToolkitOptions();
	}
}
