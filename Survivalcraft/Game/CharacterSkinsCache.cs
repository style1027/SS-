using System;
using System.Collections.Generic;
using Engine.Graphics;

namespace Game
{
	// Token: 0x0200028D RID: 653
	public class CharacterSkinsCache
	{
		// Token: 0x06001799 RID: 6041 RVA: 0x000DDF75 File Offset: 0x000DC175
		public bool ContainsTexture(Texture2D texture)
		{
			return this.m_textures.ContainsValue(texture);
		}

		// Token: 0x0600179A RID: 6042 RVA: 0x000DDF84 File Offset: 0x000DC184
		public Texture2D GetTexture(string name)
		{
			Texture2D value;
			if (!this.m_textures.TryGetValue(name, out value))
			{
				value = CharacterSkinsManager.LoadTexture(name);
				this.m_textures.Add(name, value);
			}
			return value;
		}

		// Token: 0x0600179B RID: 6043 RVA: 0x000DDFB8 File Offset: 0x000DC1B8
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

		// Token: 0x04000F9F RID: 3999
		public Dictionary<string, Texture2D> m_textures = new Dictionary<string, Texture2D>();
	}
}
