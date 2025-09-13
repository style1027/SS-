using System;
using System.IO;
using Engine.Graphics;

namespace Game.IContentReader
{
	// Token: 0x020004A4 RID: 1188
	public class ShaderReader : IContentReader
	{
		// Token: 0x17000749 RID: 1865
		// (get) Token: 0x0600299B RID: 10651 RVA: 0x00153853 File Offset: 0x00151A53
		public override string Type
		{
			get
			{
				return "Engine.Graphics.Shader";
			}
		}

		// Token: 0x1700074A RID: 1866
		// (get) Token: 0x0600299C RID: 10652 RVA: 0x0015385A File Offset: 0x00151A5A
		public override string[] DefaultSuffix
		{
			get
			{
				return new string[]
				{
					"vsh",
					"psh"
				};
			}
		}

		// Token: 0x0600299D RID: 10653 RVA: 0x00153874 File Offset: 0x00151A74
		public override object Get(ContentInfo[] contents)
		{
			ShaderMacro[] shaderMacros;
			if (contents[0].Filename.StartsWith("AlphaTested"))
			{
				shaderMacros = new ShaderMacro[]
				{
					new ShaderMacro("ALPHATESTED")
				};
			}
			else
			{
				shaderMacros = new ShaderMacro[0];
			}
			return new Shader(new StreamReader(contents[0].Duplicate()).ReadToEnd(), new StreamReader(contents[1].Duplicate()).ReadToEnd(), shaderMacros);
		}
	}
}
