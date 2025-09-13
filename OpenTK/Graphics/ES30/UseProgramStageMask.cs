using System;

namespace OpenTK.Graphics.ES30
{
	// Token: 0x020008C3 RID: 2243
	[Flags]
	public enum UseProgramStageMask
	{
		// Token: 0x04008F04 RID: 36612
		VertexShaderBit = 1,
		// Token: 0x04008F05 RID: 36613
		VertexShaderBitExt = 1,
		// Token: 0x04008F06 RID: 36614
		FragmentShaderBit = 2,
		// Token: 0x04008F07 RID: 36615
		FragmentShaderBitExt = 2,
		// Token: 0x04008F08 RID: 36616
		GeometryShaderBit = 4,
		// Token: 0x04008F09 RID: 36617
		GeometryShaderBitExt = 4,
		// Token: 0x04008F0A RID: 36618
		TessControlShaderBit = 8,
		// Token: 0x04008F0B RID: 36619
		TessControlShaderBitExt = 8,
		// Token: 0x04008F0C RID: 36620
		TessEvaluationShaderBit = 16,
		// Token: 0x04008F0D RID: 36621
		TessEvaluationShaderBitExt = 16,
		// Token: 0x04008F0E RID: 36622
		ComputeShaderBit = 32,
		// Token: 0x04008F0F RID: 36623
		AllShaderBits = -1,
		// Token: 0x04008F10 RID: 36624
		AllShaderBitsExt = -1
	}
}
