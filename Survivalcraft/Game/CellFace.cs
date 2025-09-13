using System;
using Engine;

namespace Game
{
	// Token: 0x0200028C RID: 652
	public struct CellFace : IEquatable<CellFace>
	{
		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x06001788 RID: 6024 RVA: 0x000DDAB2 File Offset: 0x000DBCB2
		// (set) Token: 0x06001789 RID: 6025 RVA: 0x000DDACB File Offset: 0x000DBCCB
		public Point3 Point
		{
			get
			{
				return new Point3(this.X, this.Y, this.Z);
			}
			set
			{
				this.X = value.X;
				this.Y = value.Y;
				this.Z = value.Z;
			}
		}

		// Token: 0x0600178A RID: 6026 RVA: 0x000DDAF1 File Offset: 0x000DBCF1
		public CellFace(int x, int y, int z, int face)
		{
			this.X = x;
			this.Y = y;
			this.Z = z;
			this.Face = face;
		}

		// Token: 0x0600178B RID: 6027 RVA: 0x000DDB10 File Offset: 0x000DBD10
		public static int OppositeFace(int face)
		{
			return CellFace.m_oppositeFaces[face];
		}

		// Token: 0x0600178C RID: 6028 RVA: 0x000DDB19 File Offset: 0x000DBD19
		public static Point3 FaceToPoint3(int face)
		{
			return CellFace.m_faceToPoint3[face];
		}

		// Token: 0x0600178D RID: 6029 RVA: 0x000DDB26 File Offset: 0x000DBD26
		public static Vector3 FaceToVector3(int face)
		{
			return CellFace.m_faceToVector3[face];
		}

		// Token: 0x0600178E RID: 6030 RVA: 0x000DDB34 File Offset: 0x000DBD34
		public static int Point3ToFace(Point3 p, int maxFace = 5)
		{
			maxFace = MathUtils.Clamp(maxFace, 0, 5);
			for (int i = 0; i < maxFace; i++)
			{
				if (CellFace.m_faceToPoint3[i] == p)
				{
					return i;
				}
			}
			throw new InvalidOperationException("Invalid Point3.");
		}

		// Token: 0x0600178F RID: 6031 RVA: 0x000DDB78 File Offset: 0x000DBD78
		public static int Vector3ToFace(Vector3 v, int maxFace = 5)
		{
			maxFace = MathUtils.Clamp(maxFace, 0, 5);
			float num = float.NegativeInfinity;
			int result = 0;
			for (int i = 0; i <= maxFace; i++)
			{
				float num2 = Vector3.Dot(CellFace.m_faceToVector3[i], v);
				if (num2 > num)
				{
					result = i;
					num = num2;
				}
			}
			return result;
		}

		// Token: 0x06001790 RID: 6032 RVA: 0x000DDBC0 File Offset: 0x000DBDC0
		public static CellFace FromAxisAndDirection(int x, int y, int z, int axis, float direction)
		{
			CellFace result = default(CellFace);
			result.X = x;
			result.Y = y;
			result.Z = z;
			switch (axis)
			{
			case 0:
				result.Face = ((direction > 0f) ? 1 : 3);
				break;
			case 1:
				result.Face = ((direction > 0f) ? 4 : 5);
				break;
			case 2:
				result.Face = ((direction <= 0f) ? 2 : 0);
				break;
			}
			return result;
		}

		// Token: 0x06001791 RID: 6033 RVA: 0x000DDC44 File Offset: 0x000DBE44
		public Plane CalculatePlane()
		{
			switch (this.Face)
			{
			case 0:
				return new Plane(new Vector3(0f, 0f, 1f), (float)(-(float)(this.Z + 1)));
			case 1:
				return new Plane(new Vector3(-1f, 0f, 0f), (float)(this.X + 1));
			case 2:
				return new Plane(new Vector3(0f, 0f, -1f), (float)this.Z);
			case 3:
				return new Plane(new Vector3(1f, 0f, 0f), (float)(-(float)this.X));
			case 4:
				return new Plane(new Vector3(0f, 1f, 0f), (float)(-(float)(this.Y + 1)));
			default:
				return new Plane(new Vector3(0f, -1f, 0f), (float)this.Y);
			}
		}

		// Token: 0x06001792 RID: 6034 RVA: 0x000DDD45 File Offset: 0x000DBF45
		public override int GetHashCode()
		{
			return (this.X << 11) + (this.Y << 7) + (this.Z << 3) + this.Face;
		}

		// Token: 0x06001793 RID: 6035 RVA: 0x000DDD69 File Offset: 0x000DBF69
		public override bool Equals(object obj)
		{
			return obj is CellFace && this.Equals((CellFace)obj);
		}

		// Token: 0x06001794 RID: 6036 RVA: 0x000DDD81 File Offset: 0x000DBF81
		public bool Equals(CellFace other)
		{
			return other.X == this.X && other.Y == this.Y && other.Z == this.Z && other.Face == this.Face;
		}

		// Token: 0x06001795 RID: 6037 RVA: 0x000DDDC0 File Offset: 0x000DBFC0
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				this.X.ToString(),
				", ",
				this.Y.ToString(),
				", ",
				this.Z.ToString(),
				", face ",
				this.Face.ToString()
			});
		}

		// Token: 0x06001796 RID: 6038 RVA: 0x000DDE28 File Offset: 0x000DC028
		public static bool operator ==(CellFace c1, CellFace c2)
		{
			return c1.Equals(c2);
		}

		// Token: 0x06001797 RID: 6039 RVA: 0x000DDE32 File Offset: 0x000DC032
		public static bool operator !=(CellFace c1, CellFace c2)
		{
			return !c1.Equals(c2);
		}

		// Token: 0x04000F98 RID: 3992
		public int X;

		// Token: 0x04000F99 RID: 3993
		public int Y;

		// Token: 0x04000F9A RID: 3994
		public int Z;

		// Token: 0x04000F9B RID: 3995
		public int Face;

		// Token: 0x04000F9C RID: 3996
		public static readonly int[] m_oppositeFaces = new int[]
		{
			2,
			3,
			0,
			1,
			5,
			4
		};

		// Token: 0x04000F9D RID: 3997
		public static readonly Point3[] m_faceToPoint3 = new Point3[]
		{
			new Point3(0, 0, 1),
			new Point3(1, 0, 0),
			new Point3(0, 0, -1),
			new Point3(-1, 0, 0),
			new Point3(0, 1, 0),
			new Point3(0, -1, 0)
		};

		// Token: 0x04000F9E RID: 3998
		public static readonly Vector3[] m_faceToVector3 = new Vector3[]
		{
			new Vector3(0f, 0f, 1f),
			new Vector3(1f, 0f, 0f),
			new Vector3(0f, 0f, -1f),
			new Vector3(-1f, 0f, 0f),
			new Vector3(0f, 1f, 0f),
			new Vector3(0f, -1f, 0f)
		};
	}
}
