using System;
using Engine.Media;

namespace Game.IContentReader
{
	// Token: 0x020004A6 RID: 1190
	public class StreamingSourceReader : IContentReader
	{
		// Token: 0x1700074D RID: 1869
		// (get) Token: 0x060029A3 RID: 10659 RVA: 0x0015391A File Offset: 0x00151B1A
		public override string Type
		{
			get
			{
				return "Engine.Media.StreamingSource";
			}
		}

		// Token: 0x1700074E RID: 1870
		// (get) Token: 0x060029A4 RID: 10660 RVA: 0x00153921 File Offset: 0x00151B21
		public override string[] DefaultSuffix
		{
			get
			{
				return new string[]
				{
					"wav",
					"ogg"
				};
			}
		}

		// Token: 0x060029A5 RID: 10661 RVA: 0x00153939 File Offset: 0x00151B39
		public override object Get(ContentInfo[] contents)
		{
			return SoundData.Stream(contents[0].Duplicate());
		}
	}
}
