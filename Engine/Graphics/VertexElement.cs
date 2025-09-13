using System;

namespace Engine.Graphics
{
	// Token: 0x0200014C RID: 332
	public class VertexElement : IEquatable<VertexElement>
	{
		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000C62 RID: 3170 RVA: 0x0003E020 File Offset: 0x0003C220
		// (set) Token: 0x06000C63 RID: 3171 RVA: 0x0003E028 File Offset: 0x0003C228
		public int Offset { get; internal set; }

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06000C64 RID: 3172 RVA: 0x0003E031 File Offset: 0x0003C231
		public VertexElementFormat Format { get; }

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06000C65 RID: 3173 RVA: 0x0003E039 File Offset: 0x0003C239
		public string Semantic { get; }

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x06000C66 RID: 3174 RVA: 0x0003E041 File Offset: 0x0003C241
		public string SemanticName { get; }

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06000C67 RID: 3175 RVA: 0x0003E049 File Offset: 0x0003C249
		public int SemanticIndex { get; }

		// Token: 0x06000C68 RID: 3176 RVA: 0x0003E051 File Offset: 0x0003C251
		public VertexElement(VertexElementFormat format, string semantic) : this(-1, format, semantic)
		{
		}

		// Token: 0x06000C69 RID: 3177 RVA: 0x0003E05E File Offset: 0x0003C25E
		public VertexElement(VertexElementFormat format, VertexElementSemantic semantic) : this(-1, format, semantic)
		{
		}

		// Token: 0x06000C6A RID: 3178 RVA: 0x0003E06C File Offset: 0x0003C26C
		public VertexElement(int offset, VertexElementFormat format, string semantic)
		{
			bool flag = string.IsNullOrEmpty(semantic);
			if (flag)
			{
				throw new ArgumentException("semantic cannot be empty or null.");
			}
			int num = semantic.Length;
			while (num > 0 && char.IsDigit(semantic[num - 1]))
			{
				num--;
			}
			bool flag2 = num == 0;
			if (flag2)
			{
				throw new ArgumentException("semantic cannot start with a digit.");
			}
			this.Offset = offset;
			this.Format = format;
			this.Semantic = semantic;
			this.SemanticName = semantic.Substring(0, num);
			this.SemanticIndex = ((num < semantic.Length) ? int.Parse(semantic.Substring(num)) : 0);
			this.m_hashCode = this.Offset.GetHashCode() + this.Format.GetHashCode() + this.Semantic.GetHashCode();
		}

		// Token: 0x06000C6B RID: 3179 RVA: 0x0003E14C File Offset: 0x0003C34C
		public VertexElement(int offset, VertexElementFormat format, VertexElementSemantic semantic) : this(offset, format, semantic.GetSemanticString())
		{
		}

		// Token: 0x06000C6C RID: 3180 RVA: 0x0003E160 File Offset: 0x0003C360
		public override int GetHashCode()
		{
			return this.m_hashCode;
		}

		// Token: 0x06000C6D RID: 3181 RVA: 0x0003E178 File Offset: 0x0003C378
		public override bool Equals(object other)
		{
			bool flag = !(other is VertexElement);
			return !flag && this.Equals((VertexElement)other);
		}

		// Token: 0x06000C6E RID: 3182 RVA: 0x0003E1AC File Offset: 0x0003C3AC
		public bool Equals(VertexElement other)
		{
			bool flag = other != null && other.Offset == this.Offset && other.Format == this.Format;
			return flag && other.Semantic == this.Semantic;
		}

		// Token: 0x06000C6F RID: 3183 RVA: 0x0003E200 File Offset: 0x0003C400
		public static bool operator ==(VertexElement ve1, VertexElement ve2)
		{
			return (ve1 != null) ? ve1.Equals(ve2) : (ve2 == null);
		}

		// Token: 0x06000C70 RID: 3184 RVA: 0x0003E224 File Offset: 0x0003C424
		public static bool operator !=(VertexElement ve1, VertexElement ve2)
		{
			return !(ve1 == ve2);
		}

		// Token: 0x040005B5 RID: 1461
		private int m_hashCode;
	}
}
