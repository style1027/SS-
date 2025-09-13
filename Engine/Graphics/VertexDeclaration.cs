using System;
using System.Collections.Generic;
using System.Linq;

namespace Engine.Graphics
{
	// Token: 0x0200014B RID: 331
	public sealed class VertexDeclaration : IEquatable<VertexDeclaration>
	{
		// Token: 0x1700019A RID: 410
		// (get) Token: 0x06000C58 RID: 3160 RVA: 0x0003DE32 File Offset: 0x0003C032
		public ReadOnlyList<VertexElement> VertexElements
		{
			get
			{
				return new ReadOnlyList<VertexElement>(this.m_elements);
			}
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x06000C59 RID: 3161 RVA: 0x0003DE3F File Offset: 0x0003C03F
		// (set) Token: 0x06000C5A RID: 3162 RVA: 0x0003DE47 File Offset: 0x0003C047
		public int VertexStride { get; private set; }

		// Token: 0x06000C5B RID: 3163 RVA: 0x0003DE50 File Offset: 0x0003C050
		public VertexDeclaration(params VertexElement[] elements)
		{
			bool flag = elements.Length == 0;
			if (flag)
			{
				throw new ArgumentException("There must be at least one VertexElement.");
			}
			foreach (VertexElement vertexElement in elements)
			{
				bool flag2 = vertexElement.Offset < 0;
				if (flag2)
				{
					vertexElement.Offset = this.VertexStride;
				}
				this.VertexStride = MathUtils.Max(this.VertexStride, vertexElement.Offset + vertexElement.Format.GetSize());
			}
			for (int i = 0; i < VertexDeclaration.m_allElements.Count; i++)
			{
				bool flag3 = elements.SequenceEqual(VertexDeclaration.m_allElements[i]);
				if (flag3)
				{
					this.m_elements = VertexDeclaration.m_allElements[i];
					break;
				}
			}
			bool flag4 = this.m_elements == null;
			if (flag4)
			{
				this.m_elements = elements.ToArray<VertexElement>();
				VertexDeclaration.m_allElements.Add(this.m_elements);
			}
		}

		// Token: 0x06000C5C RID: 3164 RVA: 0x0003DF50 File Offset: 0x0003C150
		public override int GetHashCode()
		{
			return this.m_elements.GetHashCode();
		}

		// Token: 0x06000C5D RID: 3165 RVA: 0x0003DF70 File Offset: 0x0003C170
		public override bool Equals(object other)
		{
			bool flag = !(other is VertexDeclaration);
			return !flag && this.Equals((VertexDeclaration)other);
		}

		// Token: 0x06000C5E RID: 3166 RVA: 0x0003DFA4 File Offset: 0x0003C1A4
		public bool Equals(VertexDeclaration other)
		{
			bool flag = other != null;
			return flag && this.m_elements == other.m_elements;
		}

		// Token: 0x06000C5F RID: 3167 RVA: 0x0003DFD4 File Offset: 0x0003C1D4
		public static bool operator ==(VertexDeclaration vd1, VertexDeclaration vd2)
		{
			return (vd1 != null) ? vd1.Equals(vd2) : (vd2 == null);
		}

		// Token: 0x06000C60 RID: 3168 RVA: 0x0003DFF8 File Offset: 0x0003C1F8
		public static bool operator !=(VertexDeclaration vd1, VertexDeclaration vd2)
		{
			return !(vd1 == vd2);
		}

		// Token: 0x040005B2 RID: 1458
		internal VertexElement[] m_elements;

		// Token: 0x040005B3 RID: 1459
		private static List<VertexElement[]> m_allElements = new List<VertexElement[]>();
	}
}
