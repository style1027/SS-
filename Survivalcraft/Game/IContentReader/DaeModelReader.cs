using System;
using Engine.Graphics;

namespace Game.IContentReader
{
	// Token: 0x0200049C RID: 1180
	public class DaeModelReader : IContentReader
	{
		// Token: 0x17000739 RID: 1849
		// (get) Token: 0x0600297B RID: 10619 RVA: 0x001536E4 File Offset: 0x001518E4
		public override string Type
		{
			get
			{
				return "Engine.Graphics.Model";
			}
		}

		// Token: 0x1700073A RID: 1850
		// (get) Token: 0x0600297C RID: 10620 RVA: 0x001536EB File Offset: 0x001518EB
		public override string[] DefaultSuffix
		{
			get
			{
				return new string[]
				{
					"dae"
				};
			}
		}

		// Token: 0x0600297D RID: 10621 RVA: 0x001536FB File Offset: 0x001518FB
		public override object Get(ContentInfo[] contents)
		{
			return Model.Load(contents[0].Duplicate(), true);
		}
	}
}
