using System;
using Engine.Audio;

namespace Game.IContentReader
{
	// Token: 0x020004A5 RID: 1189
	public class SoundBufferReader : IContentReader
	{
		// Token: 0x1700074B RID: 1867
		// (get) Token: 0x0600299F RID: 10655 RVA: 0x001538E4 File Offset: 0x00151AE4
		public override string Type
		{
			get
			{
				return "Engine.Audio.SoundBuffer";
			}
		}

		// Token: 0x1700074C RID: 1868
		// (get) Token: 0x060029A0 RID: 10656 RVA: 0x001538EB File Offset: 0x00151AEB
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

		// Token: 0x060029A1 RID: 10657 RVA: 0x00153903 File Offset: 0x00151B03
		public override object Get(ContentInfo[] contents)
		{
			return SoundBuffer.Load(contents[0].Duplicate());
		}
	}
}
