using System;

namespace OpenTK.Graphics.OpenGL4
{
	// Token: 0x0200071B RID: 1819
	public enum QueryTarget
	{
		// Token: 0x04006D57 RID: 27991
		TimeElapsed = 35007,
		// Token: 0x04006D58 RID: 27992
		SamplesPassed = 35092,
		// Token: 0x04006D59 RID: 27993
		AnySamplesPassed = 35887,
		// Token: 0x04006D5A RID: 27994
		PrimitivesGenerated = 35975,
		// Token: 0x04006D5B RID: 27995
		TransformFeedbackPrimitivesWritten,
		// Token: 0x04006D5C RID: 27996
		AnySamplesPassedConservative = 36202,
		// Token: 0x04006D5D RID: 27997
		Timestamp = 36392
	}
}
