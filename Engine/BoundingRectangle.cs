using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Engine
{
	// Token: 0x02000084 RID: 132
	public struct BoundingRectangle : IEquatable<BoundingRectangle>
	{
		// Token: 0x060004EA RID: 1258 RVA: 0x0001CABD File Offset: 0x0001ACBD
		public BoundingRectangle(float x1, float y1, float x2, float y2)
		{
			this.Min = new Vector2(x1, y1);
			this.Max = new Vector2(x2, y2);
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x0001CADB File Offset: 0x0001ACDB
		public BoundingRectangle(Vector2 min, Vector2 max)
		{
			this.Min = min;
			this.Max = max;
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x0001CAEC File Offset: 0x0001ACEC
		public BoundingRectangle(IEnumerable<Vector2> points)
		{
			bool flag = points == null;
			if (flag)
			{
				throw new ArgumentNullException("points");
			}
			this.Min = new Vector2(float.MaxValue);
			this.Max = new Vector2(float.MinValue);
			foreach (Vector2 point in points)
			{
				this.Min.X = MathUtils.Min(this.Min.X, point.X);
				this.Min.Y = MathUtils.Min(this.Min.Y, point.Y);
				this.Max.X = MathUtils.Max(this.Max.X, point.X);
				this.Max.Y = MathUtils.Max(this.Max.Y, point.Y);
			}
			bool flag2 = this.Min.X == float.MaxValue;
			if (flag2)
			{
				throw new ArgumentException("points");
			}
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x0001CC14 File Offset: 0x0001AE14
		public static implicit operator BoundingRectangle([TupleElementNames(new string[]
		{
			"X1",
			"Y1",
			"X2",
			"Y2"
		})] ValueTuple<float, float, float, float> v)
		{
			return new BoundingRectangle(v.Item1, v.Item2, v.Item3, v.Item4);
		}

		// Token: 0x060004EE RID: 1262 RVA: 0x0001CC44 File Offset: 0x0001AE44
		public override bool Equals(object obj)
		{
			bool flag = !(obj is BoundingRectangle);
			return !flag && this.Equals((BoundingRectangle)obj);
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x0001CC78 File Offset: 0x0001AE78
		public override int GetHashCode()
		{
			return this.Min.GetHashCode() + this.Max.GetHashCode();
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x0001CCB0 File Offset: 0x0001AEB0
		public override string ToString()
		{
			return string.Format("{0},{1}", this.Min, this.Max);
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x0001CCE4 File Offset: 0x0001AEE4
		public bool Equals(BoundingRectangle other)
		{
			bool flag = this.Min == other.Min;
			return flag && this.Max == other.Max;
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x0001CD24 File Offset: 0x0001AF24
		public Vector2 Center()
		{
			return new Vector2(0.5f * (this.Min.X + this.Max.X), 0.5f * (this.Min.Y + this.Max.Y));
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x0001CD78 File Offset: 0x0001AF78
		public Vector2 Size()
		{
			return this.Max - this.Min;
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x0001CD9C File Offset: 0x0001AF9C
		public float Area()
		{
			Vector2 vector = this.Size();
			return vector.X * vector.Y;
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x0001CDC4 File Offset: 0x0001AFC4
		public bool Contains(Vector2 p)
		{
			bool flag = p.X >= this.Min.X && p.X <= this.Max.X && p.Y >= this.Min.Y;
			return flag && p.Y <= this.Max.Y;
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x0001CE34 File Offset: 0x0001B034
		public bool Intersection(BoundingRectangle r)
		{
			bool flag = r.Max.X >= this.Min.X && r.Min.X <= this.Max.X && r.Max.Y >= this.Min.Y;
			return flag && r.Min.Y <= this.Max.Y;
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x0001CEB8 File Offset: 0x0001B0B8
		public bool Intersection(BoundingCircle circle)
		{
			float num = circle.Center.X - MathUtils.Clamp(circle.Center.X, this.Min.X, this.Max.X);
			float num2 = circle.Center.Y - MathUtils.Clamp(circle.Center.Y, this.Min.Y, this.Max.Y);
			return num * num + num2 * num2 <= circle.Radius * circle.Radius;
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x0001CF4C File Offset: 0x0001B14C
		public static BoundingRectangle Intersection(BoundingRectangle r1, BoundingRectangle r2)
		{
			Vector2 min = Vector2.Max(r1.Min, r2.Min);
			Vector2 max = Vector2.Min(r1.Max, r2.Max);
			bool flag = max.X <= min.X || max.Y <= min.Y;
			BoundingRectangle result;
			if (flag)
			{
				result = default(BoundingRectangle);
			}
			else
			{
				result = new BoundingRectangle(min, max);
			}
			return result;
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x0001CFC0 File Offset: 0x0001B1C0
		public static BoundingRectangle Union(BoundingRectangle r1, BoundingRectangle r2)
		{
			Vector2 min = Vector2.Min(r1.Min, r2.Min);
			Vector2 max = Vector2.Max(r1.Max, r2.Max);
			return new BoundingRectangle(min, max);
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x0001D000 File Offset: 0x0001B200
		public static BoundingRectangle Union(BoundingRectangle r, Vector2 p)
		{
			Vector2 min = Vector2.Min(r.Min, p);
			Vector2 max = Vector2.Max(r.Max, p);
			return new BoundingRectangle(min, max);
		}

		// Token: 0x060004FB RID: 1275 RVA: 0x0001D034 File Offset: 0x0001B234
		public static float Distance(BoundingRectangle r, Vector2 p)
		{
			float num = MathUtils.Max(r.Min.X - p.X, 0f, p.X - r.Max.X);
			float num2 = MathUtils.Max(r.Min.Y - p.Y, 0f, p.Y - r.Max.Y);
			return MathUtils.Sqrt(num * num + num2 * num2);
		}

		// Token: 0x060004FC RID: 1276 RVA: 0x0001D0B0 File Offset: 0x0001B2B0
		public static bool operator ==(BoundingRectangle a, BoundingRectangle b)
		{
			return a.Equals(b);
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x0001D0CC File Offset: 0x0001B2CC
		public static bool operator !=(BoundingRectangle a, BoundingRectangle b)
		{
			return !a.Equals(b);
		}

		// Token: 0x040002F6 RID: 758
		public Vector2 Min;

		// Token: 0x040002F7 RID: 759
		public Vector2 Max;
	}
}
