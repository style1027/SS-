using System;

namespace OpenTK.Platform.Linux
{
	// Token: 0x02000B6E RID: 2926
	internal struct ModeConnector
	{
		// Token: 0x0400B804 RID: 47108
		public int connector_id;

		// Token: 0x0400B805 RID: 47109
		public int encoder_id;

		// Token: 0x0400B806 RID: 47110
		public int connector_type;

		// Token: 0x0400B807 RID: 47111
		public int connector_type_id;

		// Token: 0x0400B808 RID: 47112
		public ModeConnection connection;

		// Token: 0x0400B809 RID: 47113
		public int mmWidth;

		// Token: 0x0400B80A RID: 47114
		public int mmHeight;

		// Token: 0x0400B80B RID: 47115
		public ModeSubPixel subpixel;

		// Token: 0x0400B80C RID: 47116
		public int count_modes;

		// Token: 0x0400B80D RID: 47117
		public unsafe ModeInfo* modes;

		// Token: 0x0400B80E RID: 47118
		public int count_props;

		// Token: 0x0400B80F RID: 47119
		public unsafe int* props;

		// Token: 0x0400B810 RID: 47120
		public unsafe long* prop_values;

		// Token: 0x0400B811 RID: 47121
		public int count_encoders;

		// Token: 0x0400B812 RID: 47122
		public unsafe int* encoders;
	}
}
