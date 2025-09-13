using System;

namespace Engine.Graphics
{
	// Token: 0x02000151 RID: 337
	public struct Viewport : IEquatable<Viewport>
	{
		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x06000C75 RID: 3189 RVA: 0x0003E2E8 File Offset: 0x0003C4E8
		public Rectangle Rectangle
		{
			get
			{
				return new Rectangle(this.X, this.Y, this.Width, this.Height);
			}
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x06000C76 RID: 3190 RVA: 0x0003E307 File Offset: 0x0003C507
		public float AspectRatio
		{
			get
			{
				return (float)this.Width / (float)this.Height;
			}
		}

		// Token: 0x06000C77 RID: 3191 RVA: 0x0003E318 File Offset: 0x0003C518
		public Viewport(int x, int y, int width, int height, float minDepth = 0f, float maxDepth = 1f)
		{
			this.X = x;
			this.Y = y;
			this.Width = width;
			this.Height = height;
			this.MinDepth = minDepth;
			this.MaxDepth = maxDepth;
		}

		// Token: 0x06000C78 RID: 3192 RVA: 0x0003E348 File Offset: 0x0003C548
		public bool Equals(Viewport other)
		{
			bool flag = this.X == other.X && this.Y == other.Y && this.Width == other.Width && this.Height == other.Height && this.MinDepth == other.MinDepth;
			return flag && this.MaxDepth == other.MaxDepth;
		}

		// Token: 0x06000C79 RID: 3193 RVA: 0x0003E3BC File Offset: 0x0003C5BC
		public override bool Equals(object obj)
		{
			bool flag = !(obj is Viewport);
			return !flag && this.Equals(this);
		}

		// Token: 0x06000C7A RID: 3194 RVA: 0x0003E3F0 File Offset: 0x0003C5F0
		public override int GetHashCode()
		{
			return this.X.GetHashCode() + this.Y.GetHashCode() + this.Width.GetHashCode() + this.Height.GetHashCode() + this.MinDepth.GetHashCode() + this.MaxDepth.GetHashCode();
		}

		// Token: 0x06000C7B RID: 3195 RVA: 0x0003E44C File Offset: 0x0003C64C
		public override string ToString()
		{
			return string.Format("{0}, {1}, {2}, {3}, {4}, {5}", new object[]
			{
				this.X,
				this.Y,
				this.Width,
				this.Height,
				this.MinDepth,
				this.MaxDepth
			});
		}

		// Token: 0x06000C7C RID: 3196 RVA: 0x0003E4C4 File Offset: 0x0003C6C4
		public Vector3 Project(Vector3 source, Matrix worldViewProjection)
		{
			Vector3 result = Vector3.Transform(source, worldViewProjection);
			result /= source.X * worldViewProjection.M14 + source.Y * worldViewProjection.M24 + source.Z * worldViewProjection.M34 + worldViewProjection.M44;
			result.X = (result.X + 1f) * 0.5f * (float)this.Width + (float)this.X;
			result.Y = (0f - result.Y + 1f) * 0.5f * (float)this.Height + (float)this.Y;
			result.Z = result.Z * (this.MaxDepth - this.MinDepth) + this.MinDepth;
			return result;
		}

		// Token: 0x06000C7D RID: 3197 RVA: 0x0003E590 File Offset: 0x0003C790
		public Vector3 Project(Vector3 source, Matrix projection, Matrix view, Matrix world)
		{
			return this.Project(source, world * view * projection);
		}

		// Token: 0x06000C7E RID: 3198 RVA: 0x0003E5B8 File Offset: 0x0003C7B8
		public Vector3 Unproject(Vector3 source, Matrix worldViewProjection)
		{
			Matrix i = Matrix.Invert(worldViewProjection);
			source.X = (source.X - (float)this.X) / (float)this.Width * 2f - 1f;
			source.Y = 0f - ((source.Y - (float)this.Y) / (float)this.Height * 2f - 1f);
			source.Z = (source.Z - this.MinDepth) / (this.MaxDepth - this.MinDepth);
			return Vector3.Transform(source, i) / (source.X * i.M14 + source.Y * i.M24 + source.Z * i.M34 + i.M44);
		}

		// Token: 0x06000C7F RID: 3199 RVA: 0x0003E688 File Offset: 0x0003C888
		public Vector3 Unproject(Vector3 source, Matrix projection, Matrix view, Matrix world)
		{
			return this.Unproject(source, world * view * projection);
		}

		// Token: 0x06000C80 RID: 3200 RVA: 0x0003E6B0 File Offset: 0x0003C8B0
		public static bool operator ==(Viewport v1, Viewport v2)
		{
			return v1.Equals(v2);
		}

		// Token: 0x06000C81 RID: 3201 RVA: 0x0003E6CC File Offset: 0x0003C8CC
		public static bool operator !=(Viewport v1, Viewport v2)
		{
			return !v1.Equals(v2);
		}

		// Token: 0x040005DD RID: 1501
		public int X;

		// Token: 0x040005DE RID: 1502
		public int Y;

		// Token: 0x040005DF RID: 1503
		public int Width;

		// Token: 0x040005E0 RID: 1504
		public int Height;

		// Token: 0x040005E1 RID: 1505
		public float MinDepth;

		// Token: 0x040005E2 RID: 1506
		public float MaxDepth;
	}
}
