using System;

namespace Engine.Graphics
{
	// Token: 0x02000134 RID: 308
	public static class ExtensionMethods
	{
		// Token: 0x06000B85 RID: 2949 RVA: 0x0003A61C File Offset: 0x0003881C
		public static int GetSize(this IndexFormat format)
		{
			int result;
			if (format != IndexFormat.SixteenBits)
			{
				if (format != IndexFormat.ThirtyTwoBits)
				{
					throw new InvalidOperationException("Unsupported IndexFormat.");
				}
				result = 4;
			}
			else
			{
				result = 2;
			}
			return result;
		}

		// Token: 0x06000B86 RID: 2950 RVA: 0x0003A650 File Offset: 0x00038850
		public static string GetSemanticString(this VertexElementSemantic semantic)
		{
			string result;
			switch (semantic)
			{
			case VertexElementSemantic.Position:
				result = "POSITION";
				break;
			case VertexElementSemantic.Color:
				result = "COLOR";
				break;
			case VertexElementSemantic.Normal:
				result = "NORMAL";
				break;
			case VertexElementSemantic.TextureCoordinate:
				result = "TEXCOORD";
				break;
			case VertexElementSemantic.TextureCoordinate0:
				result = "TEXCOORD0";
				break;
			case VertexElementSemantic.TextureCoordinate1:
				result = "TEXCOORD1";
				break;
			case VertexElementSemantic.TextureCoordinate2:
				result = "TEXCOORD2";
				break;
			case VertexElementSemantic.TextureCoordinate3:
				result = "TEXCOORD3";
				break;
			case VertexElementSemantic.TextureCoordinate4:
				result = "TEXCOORD4";
				break;
			case VertexElementSemantic.TextureCoordinate5:
				result = "TEXCOORD5";
				break;
			case VertexElementSemantic.TextureCoordinate6:
				result = "TEXCOORD6";
				break;
			case VertexElementSemantic.TextureCoordinate7:
				result = "TEXCOORD7";
				break;
			case VertexElementSemantic.Instance:
				result = "INSTANCE";
				break;
			case VertexElementSemantic.BlendIndices:
				result = "BLENDINDICES";
				break;
			case VertexElementSemantic.BlendWeights:
				result = "BLENDWEIGHTS";
				break;
			default:
				throw new InvalidOperationException("Unrecognized vertex semantic.");
			}
			return result;
		}

		// Token: 0x06000B87 RID: 2951 RVA: 0x0003A72C File Offset: 0x0003892C
		public static int GetSize(this ColorFormat format)
		{
			int result;
			switch (format)
			{
			case ColorFormat.Rgba8888:
				result = 4;
				break;
			case ColorFormat.Rgba5551:
				result = 2;
				break;
			case ColorFormat.Rgb565:
				result = 2;
				break;
			case ColorFormat.R8:
				result = 1;
				break;
			default:
				throw new InvalidOperationException("Unsupported ColorFormat.");
			}
			return result;
		}

		// Token: 0x06000B88 RID: 2952 RVA: 0x0003A774 File Offset: 0x00038974
		public static int GetSize(this DepthFormat format)
		{
			int result;
			switch (format)
			{
			case DepthFormat.None:
				result = 0;
				break;
			case DepthFormat.Depth16:
				result = 2;
				break;
			case DepthFormat.Depth24Stencil8:
				result = 4;
				break;
			default:
				throw new InvalidOperationException("Unsupported DepthFormat.");
			}
			return result;
		}

		// Token: 0x06000B89 RID: 2953 RVA: 0x0003A7B4 File Offset: 0x000389B4
		public static int GetPrimitivesCount(this PrimitiveType primitiveType, int indicesCount)
		{
			int result;
			switch (primitiveType)
			{
			case PrimitiveType.LineList:
				result = indicesCount / 2;
				break;
			case PrimitiveType.LineStrip:
				result = MathUtils.Max(indicesCount - 1, 0);
				break;
			case PrimitiveType.TriangleList:
				result = indicesCount / 3;
				break;
			case PrimitiveType.TriangleStrip:
				result = MathUtils.Max(indicesCount - 2, 0);
				break;
			default:
				throw new InvalidOperationException("Unsupported PrimitiveType.");
			}
			return result;
		}

		// Token: 0x06000B8A RID: 2954 RVA: 0x0003A810 File Offset: 0x00038A10
		public static int GetSize(this ShaderParameterType type)
		{
			int result;
			switch (type)
			{
			case ShaderParameterType.Float:
				result = 4;
				break;
			case ShaderParameterType.Vector2:
				result = 8;
				break;
			case ShaderParameterType.Vector3:
				result = 12;
				break;
			case ShaderParameterType.Vector4:
				result = 16;
				break;
			case ShaderParameterType.Matrix:
				result = 64;
				break;
			default:
				throw new InvalidOperationException("Unsupported ShaderParameterType.");
			}
			return result;
		}

		// Token: 0x06000B8B RID: 2955 RVA: 0x0003A864 File Offset: 0x00038A64
		public static int GetElementsCount(this VertexElementFormat format)
		{
			int result;
			switch (format)
			{
			case VertexElementFormat.Single:
				result = 1;
				break;
			case VertexElementFormat.Vector2:
				result = 2;
				break;
			case VertexElementFormat.Vector3:
				result = 3;
				break;
			case VertexElementFormat.Vector4:
				result = 4;
				break;
			case VertexElementFormat.Byte4:
				result = 4;
				break;
			case VertexElementFormat.NormalizedByte4:
				result = 4;
				break;
			case VertexElementFormat.Short2:
				result = 2;
				break;
			case VertexElementFormat.NormalizedShort2:
				result = 2;
				break;
			case VertexElementFormat.Short4:
				result = 4;
				break;
			case VertexElementFormat.NormalizedShort4:
				result = 4;
				break;
			default:
				throw new InvalidOperationException("Unsupported VertexElementFormat.");
			}
			return result;
		}

		// Token: 0x06000B8C RID: 2956 RVA: 0x0003A8DC File Offset: 0x00038ADC
		public static int GetElementSize(this VertexElementFormat format)
		{
			int result;
			switch (format)
			{
			case VertexElementFormat.Single:
				result = 4;
				break;
			case VertexElementFormat.Vector2:
				result = 4;
				break;
			case VertexElementFormat.Vector3:
				result = 4;
				break;
			case VertexElementFormat.Vector4:
				result = 4;
				break;
			case VertexElementFormat.Byte4:
				result = 1;
				break;
			case VertexElementFormat.NormalizedByte4:
				result = 1;
				break;
			case VertexElementFormat.Short2:
				result = 2;
				break;
			case VertexElementFormat.NormalizedShort2:
				result = 2;
				break;
			case VertexElementFormat.Short4:
				result = 2;
				break;
			case VertexElementFormat.NormalizedShort4:
				result = 2;
				break;
			default:
				throw new InvalidOperationException("Unsupported VertexElementFormat.");
			}
			return result;
		}

		// Token: 0x06000B8D RID: 2957 RVA: 0x0003A954 File Offset: 0x00038B54
		public static int GetSize(this VertexElementFormat format)
		{
			return format.GetElementsCount() * format.GetElementSize();
		}
	}
}
