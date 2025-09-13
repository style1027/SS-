using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Engine
{
	// Token: 0x02000081 RID: 129
	public struct BoundingBox : IEquatable<BoundingBox>
	{
		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x060004B2 RID: 1202 RVA: 0x0001B0C0 File Offset: 0x000192C0
		// (set) Token: 0x060004B3 RID: 1203 RVA: 0x0001B0D8 File Offset: 0x000192D8
		public Vector3 Max
		{
			get
			{
				return this._max;
			}
			set
			{
				bool flag = float.IsNaN(value.X) || float.IsNaN(value.Y) || float.IsNaN(value.Z);
				if (flag)
				{
					throw new Exception("NaN");
				}
				this._max = value;
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x060004B4 RID: 1204 RVA: 0x0001B128 File Offset: 0x00019328
		// (set) Token: 0x060004B5 RID: 1205 RVA: 0x0001B140 File Offset: 0x00019340
		public Vector3 Min
		{
			get
			{
				return this._min;
			}
			set
			{
				bool flag = float.IsNaN(value.X) || float.IsNaN(value.Y) || float.IsNaN(value.Z);
				if (flag)
				{
					throw new Exception("NaN");
				}
				this._min = value;
			}
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x0001B190 File Offset: 0x00019390
		public BoundingBox(float x1, float y1, float z1, float x2, float y2, float z2)
		{
			this._min = new Vector3(x1, y1, z1);
			this._max = new Vector3(x2, y2, z2);
			bool flag = float.IsNaN(this._min.X) || float.IsNaN(this._min.Y) || float.IsNaN(this._min.Z) || float.IsNaN(this._max.X) || float.IsNaN(this._max.Y) || float.IsNaN(this._max.Z);
			if (flag)
			{
				throw new Exception("NaN");
			}
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x0001B23C File Offset: 0x0001943C
		public BoundingBox(Vector3 min, Vector3 max)
		{
			this._min = min;
			this._max = max;
			bool flag = float.IsNaN(this._min.X) || float.IsNaN(this._min.Y) || float.IsNaN(this._min.Z) || float.IsNaN(this._max.X) || float.IsNaN(this._max.Y) || float.IsNaN(this._max.Z);
			if (flag)
			{
				throw new Exception("NaN");
			}
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x0001B2D8 File Offset: 0x000194D8
		public BoundingBox(IEnumerable<Vector3> points)
		{
			bool flag = points == null;
			if (flag)
			{
				throw new ArgumentNullException("points");
			}
			this._min = new Vector3(float.MaxValue);
			this._max = new Vector3(float.MinValue);
			bool flag2 = float.IsNaN(this._min.X) || float.IsNaN(this._min.Y) || float.IsNaN(this._min.Z) || float.IsNaN(this._max.X) || float.IsNaN(this._max.Y) || float.IsNaN(this._max.Z);
			if (flag2)
			{
				throw new Exception("NaN");
			}
			foreach (Vector3 point in points)
			{
				Vector3 currentMin = this.Min;
				Vector3 currentMax = this.Max;
				currentMin.X = MathUtils.Min(currentMin.X, point.X);
				currentMin.Y = MathUtils.Min(currentMin.Y, point.Y);
				currentMin.Z = MathUtils.Min(currentMin.Z, point.Z);
				currentMax.X = MathUtils.Max(currentMax.X, point.X);
				currentMax.Y = MathUtils.Max(currentMax.Y, point.Y);
				currentMax.Z = MathUtils.Max(currentMax.Z, point.Z);
				this.Min = currentMin;
				this.Max = currentMax;
			}
			bool flag3 = this.Min.X == float.MaxValue;
			if (flag3)
			{
				throw new ArgumentException("points");
			}
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x0001B4B4 File Offset: 0x000196B4
		public static implicit operator BoundingBox([TupleElementNames(new string[]
		{
			"X1",
			"Y1",
			"Z1",
			"X2",
			"Y2",
			"Z2"
		})] ValueTuple<float, float, float, float, float, float> v)
		{
			return new BoundingBox(v.Item1, v.Item2, v.Item3, v.Item4, v.Item5, v.Item6);
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x0001B4F0 File Offset: 0x000196F0
		public override bool Equals(object obj)
		{
			bool flag = !(obj is BoundingBox);
			return !flag && this.Equals((BoundingBox)obj);
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x0001B524 File Offset: 0x00019724
		public override int GetHashCode()
		{
			return this.Min.GetHashCode() + this.Max.GetHashCode();
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x0001B560 File Offset: 0x00019760
		public override string ToString()
		{
			return string.Format("{0},{1}", this.Min, this.Max);
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x0001B594 File Offset: 0x00019794
		public bool Equals(BoundingBox other)
		{
			bool flag = this.Min == other.Min;
			return flag && this.Max == other.Max;
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x0001B5D4 File Offset: 0x000197D4
		public Vector3 Center()
		{
			return new Vector3(0.5f * (this.Min.X + this.Max.X), 0.5f * (this.Min.Y + this.Max.Y), 0.5f * (this.Min.Z + this.Max.Z));
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x0001B644 File Offset: 0x00019844
		public Vector3 Size()
		{
			return this.Max - this.Min;
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x0001B668 File Offset: 0x00019868
		public float Volume()
		{
			Vector3 vector = this.Size();
			return vector.X * vector.Y * vector.Z;
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x0001B698 File Offset: 0x00019898
		public bool Contains(Vector3 p)
		{
			bool flag = p.X >= this.Min.X && p.X <= this.Max.X && p.Y >= this.Min.Y && p.Y <= this.Max.Y && p.Z >= this.Min.Z;
			return flag && p.Z <= this.Max.Z;
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x0001B730 File Offset: 0x00019930
		public bool Intersection(BoundingBox box)
		{
			bool flag = box.Max.X >= this.Min.X && box.Min.X <= this.Max.X && box.Max.Y >= this.Min.Y && box.Min.Y <= this.Max.Y && box.Max.Z >= this.Min.Z;
			return flag && box.Min.Z <= this.Max.Z;
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x0001B7EC File Offset: 0x000199EC
		public bool Intersection(BoundingSphere sphere)
		{
			bool flag = sphere.Center.X - this.Min.X > sphere.Radius && sphere.Center.Y - this.Min.Y > sphere.Radius && sphere.Center.Z - this.Min.Z > sphere.Radius && this.Max.X - sphere.Center.X > sphere.Radius && this.Max.Y - sphere.Center.Y > sphere.Radius && this.Max.Z - sphere.Center.Z > sphere.Radius;
			bool result;
			if (flag)
			{
				result = true;
			}
			else
			{
				float num = 0f;
				bool flag2 = sphere.Center.X - this.Min.X <= sphere.Radius;
				if (flag2)
				{
					num += (sphere.Center.X - this.Min.X) * (sphere.Center.X - this.Min.X);
				}
				else
				{
					bool flag3 = this.Max.X - sphere.Center.X <= sphere.Radius;
					if (flag3)
					{
						num += (sphere.Center.X - this.Max.X) * (sphere.Center.X - this.Max.X);
					}
				}
				bool flag4 = sphere.Center.Y - this.Min.Y <= sphere.Radius;
				if (flag4)
				{
					num += (sphere.Center.Y - this.Min.Y) * (sphere.Center.Y - this.Min.Y);
				}
				else
				{
					bool flag5 = this.Max.Y - sphere.Center.Y <= sphere.Radius;
					if (flag5)
					{
						num += (sphere.Center.Y - this.Max.Y) * (sphere.Center.Y - this.Max.Y);
					}
				}
				bool flag6 = sphere.Center.Z - this.Min.Z <= sphere.Radius;
				if (flag6)
				{
					num += (sphere.Center.Z - this.Min.Z) * (sphere.Center.Z - this.Min.Z);
				}
				else
				{
					bool flag7 = this.Max.Z - sphere.Center.Z <= sphere.Radius;
					if (flag7)
					{
						num += (sphere.Center.Z - this.Max.Z) * (sphere.Center.Z - this.Max.Z);
					}
				}
				bool flag8 = num <= sphere.Radius * sphere.Radius;
				result = flag8;
			}
			return result;
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x0001BB1C File Offset: 0x00019D1C
		public static BoundingBox Intersection(BoundingBox b1, BoundingBox b2)
		{
			Vector3 min = Vector3.Max(b1.Min, b2.Min);
			Vector3 max = Vector3.Min(b1.Max, b2.Max);
			bool flag = max.X <= min.X || max.Y <= min.Y || max.Z <= min.Z;
			BoundingBox result;
			if (flag)
			{
				result = default(BoundingBox);
			}
			else
			{
				result = new BoundingBox(min, max);
			}
			return result;
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x0001BBA4 File Offset: 0x00019DA4
		public static BoundingBox Union(BoundingBox b1, BoundingBox b2)
		{
			Vector3 min = Vector3.Min(b1.Min, b2.Min);
			Vector3 max = Vector3.Max(b1.Max, b2.Max);
			return new BoundingBox(min, max);
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x0001BBE8 File Offset: 0x00019DE8
		public static BoundingBox Union(BoundingBox b, Vector3 p)
		{
			Vector3 min = Vector3.Min(b.Min, p);
			Vector3 max = Vector3.Max(b.Max, p);
			return new BoundingBox(min, max);
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x0001BC20 File Offset: 0x00019E20
		public static float Distance(BoundingBox b, Vector3 p)
		{
			float num = MathUtils.Max(b.Min.X - p.X, 0f, p.X - b.Max.X);
			float num2 = MathUtils.Max(b.Min.Y - p.Y, 0f, p.Y - b.Max.Y);
			float num3 = MathUtils.Max(b.Min.Z - p.Z, 0f, p.Z - b.Max.Z);
			return MathUtils.Sqrt(num * num + num2 * num2 + num3 * num3);
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x0001BCD8 File Offset: 0x00019ED8
		public static BoundingBox Transform(BoundingBox b, Matrix m)
		{
			BoundingBox result;
			BoundingBox.Transform(ref b, ref m, out result);
			return result;
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x0001BCF8 File Offset: 0x00019EF8
		public static void Transform(ref BoundingBox b, ref Matrix m, out BoundingBox result)
		{
			Vector3[] sourceArray = new Vector3[]
			{
				new Vector3(b.Min.X, b.Min.Y, b.Min.Z),
				new Vector3(b.Max.X, b.Min.Y, b.Min.Z),
				new Vector3(b.Min.X, b.Max.Y, b.Min.Z),
				new Vector3(b.Max.X, b.Max.Y, b.Min.Z),
				new Vector3(b.Min.X, b.Min.Y, b.Max.Z),
				new Vector3(b.Max.X, b.Min.Y, b.Max.Z),
				new Vector3(b.Min.X, b.Max.Y, b.Max.Z),
				new Vector3(b.Max.X, b.Max.Y, b.Max.Z)
			};
			Vector3[] array = new Vector3[8];
			Vector3.Transform(sourceArray, 0, ref m, array, 0, 8);
			result = new BoundingBox(array);
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x0001BE94 File Offset: 0x0001A094
		public static bool operator ==(BoundingBox a, BoundingBox b)
		{
			return a.Equals(b);
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x0001BEB0 File Offset: 0x0001A0B0
		public static bool operator !=(BoundingBox a, BoundingBox b)
		{
			return !a.Equals(b);
		}

		// Token: 0x040002F0 RID: 752
		private Vector3 _max;

		// Token: 0x040002F1 RID: 753
		private Vector3 _min;
	}
}
