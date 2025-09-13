using System;

namespace OpenTK.Graphics.OpenGL
{
	// Token: 0x02000414 RID: 1044
	[Flags]
	public enum ProgramStageMask
	{
		// Token: 0x04003F8A RID: 16266
		VertexShaderBit = 1,
		// Token: 0x04003F8B RID: 16267
		FragmentShaderBit = 2,
		// Token: 0x04003F8C RID: 16268
		GeometryShaderBit = 4,
		// Token: 0x04003F8D RID: 16269
		TessControlShaderBit = 8,
		// Token: 0x04003F8E RID: 16270
		TessEvaluationShaderBit = 16,
		// Token: 0x04003F8F RID: 16271
		ComputeShaderBit = 32,
		// Token: 0x04003F90 RID: 16272
		AllShaderBits = -1
	}
}
