using System;
using System.Collections.Generic;
using System.Globalization;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x02000373 RID: 883
	public class TextureAtlas
	{
		// Token: 0x17000406 RID: 1030
		// (get) Token: 0x06001DD9 RID: 7641 RVA: 0x00112EA5 File Offset: 0x001110A5
		public Texture2D Texture
		{
			get
			{
				return this.m_texture;
			}
		}

		// Token: 0x06001DDA RID: 7642 RVA: 0x00112EB0 File Offset: 0x001110B0
		public TextureAtlas(Texture2D texture, string atlasDefinition, string prefix)
		{
			this.m_texture = texture;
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
				Rectangle value = new Rectangle
				{
					Left = int.Parse(array2[1], CultureInfo.InvariantCulture),
					Top = int.Parse(array2[2], CultureInfo.InvariantCulture),
					Width = int.Parse(array2[3], CultureInfo.InvariantCulture),
					Height = int.Parse(array2[4], CultureInfo.InvariantCulture)
				};
				this.m_rectangles.Add(key, value);
			}
		}

		// Token: 0x06001DDB RID: 7643 RVA: 0x00112F9B File Offset: 0x0011119B
		public bool ContainsTexture(string textureName)
		{
			return this.m_rectangles.ContainsKey(textureName);
		}

		// Token: 0x06001DDC RID: 7644 RVA: 0x00112FAC File Offset: 0x001111AC
		public Vector4? GetTextureCoordinates(string textureName)
		{
			Rectangle value;
			if (this.m_rectangles.TryGetValue(textureName, out value))
			{
				return new Vector4?(new Vector4
				{
					X = (float)value.Left / (float)this.m_texture.Width,
					Y = (float)value.Top / (float)this.m_texture.Height,
					Z = (float)value.Right / (float)this.m_texture.Width,
					W = (float)value.Bottom / (float)this.m_texture.Height
				});
			}
			return null;
		}

		// Token: 0x0400152A RID: 5418
		public Texture2D m_texture;

		// Token: 0x0400152B RID: 5419
		public Dictionary<string, Rectangle> m_rectangles = new Dictionary<string, Rectangle>();
	}
}
