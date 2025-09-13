using System;
using System.Collections.Generic;
using System.Globalization;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x02000374 RID: 884
	public static class TextureAtlasManager
	{
		// Token: 0x06001DDD RID: 7645 RVA: 0x0011304F File Offset: 0x0011124F
		public static void Clear()
		{
			TextureAtlasManager.m_subtextures.Clear();
		}

		// Token: 0x06001DDE RID: 7646 RVA: 0x0011305C File Offset: 0x0011125C
		public static void Initialize()
		{
			Texture2D texture = ContentManager.Get<Texture2D>("Atlases/AtlasTexture", null);
			string s = ContentManager.Get<string>("Atlases/Atlas", null);
			TextureAtlasManager.LoadAtlases(texture, s);
		}

		// Token: 0x06001DDF RID: 7647 RVA: 0x00113088 File Offset: 0x00111288
		public static void LoadAtlases(Texture2D AtlasTexture_, string Atlas)
		{
			TextureAtlasManager.Clear();
			TextureAtlasManager.AtlasTexture = AtlasTexture_;
			TextureAtlasManager.LoadTextureAtlas(TextureAtlasManager.AtlasTexture, Atlas, "Textures/Atlas/");
		}

		// Token: 0x06001DE0 RID: 7648 RVA: 0x001130A8 File Offset: 0x001112A8
		public static Subtexture GetSubtexture(string name)
		{
			Subtexture value;
			if (!TextureAtlasManager.m_subtextures.TryGetValue(name, out value))
			{
				try
				{
					value = new Subtexture(ContentManager.Get(typeof(Texture2D), name, null) as Texture2D, Vector2.Zero, Vector2.One);
					TextureAtlasManager.m_subtextures.Add(name, value);
					return value;
				}
				catch (Exception innerException)
				{
					throw new InvalidOperationException("Required subtexture " + name + " not found in TextureAtlasManager.", innerException);
				}
				return value;
			}
			return value;
		}

		// Token: 0x06001DE1 RID: 7649 RVA: 0x00113128 File Offset: 0x00111328
		public static void LoadTextureAtlas(Texture2D texture, string atlasDefinition, string prefix)
		{
			string[] array = atlasDefinition.Split(new char[]
			{
				'\n',
				'\r'
			}, StringSplitOptions.RemoveEmptyEntries);
			for (int num = 0; num < array.Length; num++)
			{
				string[] array2 = array[num].Split(new char[]
				{
					' '
				}, StringSplitOptions.RemoveEmptyEntries);
				if (array2.Length < 5)
				{
					throw new InvalidOperationException("Invalid texture atlas definition.");
				}
				string key = prefix + array2[0];
				int num2 = int.Parse(array2[1], CultureInfo.InvariantCulture);
				int num3 = int.Parse(array2[2], CultureInfo.InvariantCulture);
				int num4 = int.Parse(array2[3], CultureInfo.InvariantCulture);
				int num5 = int.Parse(array2[4], CultureInfo.InvariantCulture);
				Vector2 topLeft = new Vector2((float)num2 / (float)texture.Width, (float)num3 / (float)texture.Height);
				Vector2 bottomRight = new Vector2((float)(num2 + num4) / (float)texture.Width, (float)(num3 + num5) / (float)texture.Height);
				Subtexture value = new Subtexture(texture, topLeft, bottomRight);
				TextureAtlasManager.m_subtextures.Add(key, value);
			}
		}

		// Token: 0x0400152C RID: 5420
		public static Dictionary<string, Subtexture> m_subtextures = new Dictionary<string, Subtexture>();

		// Token: 0x0400152D RID: 5421
		public static Texture2D AtlasTexture;
	}
}
