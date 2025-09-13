using System;

namespace OpenTK.Graphics.OpenGL
{
	// Token: 0x02000492 RID: 1170
	[Flags]
	public enum UseProgramStageMask
	{
		// Token: 0x0400438D RID: 17293
		VertexShaderBit = 1,
		// Token: 0x0400438E RID: 17294
		VertexShaderBitExt = 1,
		// Token: 0x0400438F RID: 17295
		FragmentShaderBit = 2,
		// Token: 0x04004390 RID: 17296
		FragmentShaderBitExt = 2,
		// Token: 0x04004391 RID: 17297
		GeometryShaderBit = 4,
		// Token: 0x04004392 RID: 17298
		GeometryShaderBitExt = 4,
		// Token: 0x04004393 RID: 17299
		TessControlShaderBit = 8,
		// Token: 0x04004394 RID: 17300
		TessControlShaderBitExt = 8,
		// Token: 0x04004395 RID: 17301
		TessEvaluationShaderBit = 16,
		// Token: 0x04004396 RID: 17302
		TessEvaluationShaderBitExt = 16,
		// Token: 0x04004397 RID: 17303
		ComputeShaderBit = 32,
		// Token: 0x04004398 RID: 17304
		AllShaderBits = -1,
		// Token: 0x04004399 RID: 17305
		AllShaderBitsExt = -1
	}
}
