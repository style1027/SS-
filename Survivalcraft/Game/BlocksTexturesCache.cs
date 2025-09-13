using System;
using System.Collections.Generic;
using Engine.Graphics;

namespace Game
{
	// Token: 0x0200027F RID: 639
	public class BlocksTexturesCache
	{
		// Token: 0x06001723 RID: 5923 RVA: 0x000DBDC8 File Offset: 0x000D9FC8
		public Texture2D GetTexture(string name)
		{
			Texture2D value;
			if (!this.m_textures.TryGetValue(name, out value))
			{
				value = BlocksTexturesManager.LoadTexture(name);
				this.m_textures.Add(name, value);
			}
			return value;
		}

		// Token: 0x06001724 RID: 5924 RVA: 0x000DBDFC File Offset: 0x000D9FFC
		public void Clear()
		{
			foreach (Texture2D value in this.m_textures.Values)
			{
				if (!ContentManager.IsContent(value))
				{
					value.Dispose();
				}
			}
			this.m_textures.Clear();
		}

		// Token: 0x04000F5F RID: 3935
		public Dictionary<string, Texture2D> m_textures = new Dictionary<string, Texture2D>();
	}
}
