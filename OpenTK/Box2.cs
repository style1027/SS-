using System;

namespace OpenTK
{
	// Token: 0x02000533 RID: 1331
	public struct Box2
	{
		// Token: 0x060040DA RID: 16602 RVA: 0x000AD7C0 File Offset: 0x000AB9C0
		public Box2(Vector2 topLeft, Vector2 bottomRight)
		{
			this.Left = topLeft.X;
			this.Top = topLeft.Y;
			this.Right = bottomRight.X;
			this.Bottom = bottomRight.Y;
		}

		// Token: 0x060040DB RID: 16603 RVA: 0x000AD7F8 File Offset: 0x000AB9F8
		public Box2(float left, float top, float right, float bottom)
		{
			this.Left = left;
			this.Top = top;
			this.Right = right;
			this.Bottom = bottom;
		}

		// Token: 0x060040DC RID: 16604 RVA: 0x000AD818 File Offset: 0x000ABA18
		public static Box2 FromTLRB(float top, float left, float right, float bottom)
		{
			return new Box2(left, top, right, bottom);
		}

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x060040DD RID: 16605 RVA: 0x000AD824 File Offset: 0x000ABA24
		public float Width
		{
			get
			{
				return Math.Abs(this.Right - this.Left);
			}
		}

		// Token: 0x17000352 RID: 850
		// (get) Token: 0x060040DE RID: 16606 RVA: 0x000AD83C File Offset: 0x000ABA3C
		public float Height
		{
			get
			{
				return Math.Abs(this.Bottom - this.Top);
			}
		}

		// Token: 0x060040DF RID: 16607 RVA: 0x000AD854 File Offset: 0x000ABA54
		public override string ToString()
		{
			return string.Format("({0},{1})-({2},{3})", new object[]
			{
				this.Left,
				this.Top,
				this.Right,
				this.Bottom
			});
		}

		// Token: 0x04004E21 RID: 20001
		public float Left;

		// Token: 0x04004E22 RID: 20002
		public float Right;

		// Token: 0x04004E23 RID: 20003
		public float Top;

		// Token: 0x04004E24 RID: 20004
		public float Bottom;
	}
}
