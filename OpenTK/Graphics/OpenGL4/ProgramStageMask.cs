using System;

namespace OpenTK.Graphics.OpenGL4
{
	// Token: 0x02000717 RID: 1815
	[Flags]
	public enum ProgramStageMask
	{
		// Token: 0x04006D44 RID: 27972
		VertexShaderBit = 1,
		// Token: 0x04006D45 RID: 27973
		FragmentShaderBit = 2,
		// Token: 0x04006D46 RID: 27974
		GeometryShaderBit = 4,
		// Token: 0x04006D47 RID: 27975
		TessControlShaderBit = 8,
		// Token: 0x04006D48 RID: 27976
		TessEvaluationShaderBit = 16,
		// Token: 0x04006D49 RID: 27977
		ComputeShaderBit = 32,
		// Token: 0x04006D4A RID: 27978
		AllShaderBits = -1
	}
}
