using System;

namespace Engine
{
	// Token: 0x0200008E RID: 142
	public struct Line2 : IEquatable<Line2>
	{
		// Token: 0x06000582 RID: 1410 RVA: 0x0001F740 File Offset: 0x0001D940
		public Line2(Vector2 normal, float d)
		{
			this.Normal = normal;
			this.D = d;
		}

		// Token: 0x06000583 RID: 1411 RVA: 0x0001F754 File Offset: 0x0001D954
		public Line2(Vector2 p1, Vector2 p2)
		{
			this.Normal = Vector2.Normalize(new Vector2(p1.Y - p2.Y, p2.X - p1.X));
			this.D = 0f - Vector2.Dot(this.Normal, p1);
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x0001F7A4 File Offset: 0x0001D9A4
		public Line2(float x, float y, float d)
		{
			this = new Line2(new Vector2(x, y), d);
		}

		// Token: 0x06000585 RID: 1413 RVA: 0x0001F7B8 File Offset: 0x0001D9B8
		public override bool Equals(object obj)
		{
			bool flag = !(obj is Line2);
			return !flag && this.Equals((Line2)obj);
		}

		// Token: 0x06000586 RID: 1414 RVA: 0x0001F7EC File Offset: 0x0001D9EC
		public bool Equals(Line2 other)
		{
			bool flag = this.Normal == other.Normal;
			return flag && this.D == other.D;
		}

		// Token: 0x06000587 RID: 1415 RVA: 0x0001F828 File Offset: 0x0001DA28
		public override int GetHashCode()
		{
			return this.Normal.GetHashCode() + this.D.GetHashCode();
		}

		// Token: 0x06000588 RID: 1416 RVA: 0x0001F858 File Offset: 0x0001DA58
		public override string ToString()
		{
			return string.Format("{0},{1},{2}", this.Normal.X, this.Normal.Y, this.D);
		}

		// Token: 0x06000589 RID: 1417 RVA: 0x0001F8A0 File Offset: 0x0001DAA0
		public float SignedDistance(Vector2 p)
		{
			return Vector2.Dot(this.Normal, p) + this.D;
		}

		// Token: 0x0600058A RID: 1418 RVA: 0x0001F8C8 File Offset: 0x0001DAC8
		public static Line2 Normalize(Line2 l)
		{
			float num = l.Normal.Length();
			bool flag = num > 0f;
			Line2 result;
			if (flag)
			{
				float num2 = 1f / num;
				result = new Line2(l.Normal * num2, l.D * num2);
			}
			else
			{
				result = new Line2(Vector2.UnitX, 0f);
			}
			return result;
		}

		// Token: 0x0600058B RID: 1419 RVA: 0x0001F928 File Offset: 0x0001DB28
		public static Vector2? Intersection(Line2 l1, Line2 l2)
		{
			float num = 0f - Vector2.Cross(l1.Normal, l2.Normal);
			bool flag = num == 0f;
			Vector2? result;
			if (flag)
			{
				result = null;
			}
			else
			{
				float num2 = 1f / num;
				result = new Vector2?(new Vector2((l2.Normal.Y * l1.D - l1.Normal.Y * l2.D) * num2, (l1.Normal.X * l2.D - l2.Normal.X * l1.D) * num2));
			}
			return result;
		}

		// Token: 0x0600058C RID: 1420 RVA: 0x0001F9D0 File Offset: 0x0001DBD0
		public static bool operator ==(Line2 l1, Line2 l2)
		{
			return l1.Equals(l2);
		}

		// Token: 0x0600058D RID: 1421 RVA: 0x0001F9EC File Offset: 0x0001DBEC
		public static bool operator !=(Line2 l1, Line2 l2)
		{
			return !l1.Equals(l2);
		}

		// Token: 0x0400032F RID: 815
		public Vector2 Normal;

		// Token: 0x04000330 RID: 816
		public float D;
	}
}
