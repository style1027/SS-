using System;

namespace Game.IContentReader
{
	// Token: 0x020004A3 RID: 1187
	public class ObjModelReader : IContentReader
	{
		// Token: 0x17000747 RID: 1863
		// (get) Token: 0x06002997 RID: 10647 RVA: 0x00153825 File Offset: 0x00151A25
		public override string Type
		{
			get
			{
				return "Game.ObjModel";
			}
		}

		// Token: 0x17000748 RID: 1864
		// (get) Token: 0x06002998 RID: 10648 RVA: 0x0015382C File Offset: 0x00151A2C
		public override string[] DefaultSuffix
		{
			get
			{
				return new string[]
				{
					"obj"
				};
			}
		}

		// Token: 0x06002999 RID: 10649 RVA: 0x0015383C File Offset: 0x00151A3C
		public override object Get(ContentInfo[] contents)
		{
			return ObjModelReader.Load(contents[0].Duplicate());
		}
	}
}
