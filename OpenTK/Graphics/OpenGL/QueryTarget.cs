using System;

namespace OpenTK.Graphics.OpenGL
{
	// Token: 0x02000418 RID: 1048
	public enum QueryTarget
	{
		// Token: 0x04003F9D RID: 16285
		TimeElapsed = 35007,
		// Token: 0x04003F9E RID: 16286
		SamplesPassed = 35092,
		// Token: 0x04003F9F RID: 16287
		AnySamplesPassed = 35887,
		// Token: 0x04003FA0 RID: 16288
		PrimitivesGenerated = 35975,
		// Token: 0x04003FA1 RID: 16289
		TransformFeedbackPrimitivesWritten,
		// Token: 0x04003FA2 RID: 16290
		AnySamplesPassedConservative = 36202,
		// Token: 0x04003FA3 RID: 16291
		Timestamp = 36392
	}
}
