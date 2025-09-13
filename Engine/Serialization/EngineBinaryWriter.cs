using System;
using System.IO;
using System.Text;

namespace Engine.Serialization
{
	// Token: 0x020000C0 RID: 192
	public class EngineBinaryWriter : BinaryWriter
	{
		// Token: 0x06000882 RID: 2178 RVA: 0x0002C33E File Offset: 0x0002A53E
		public EngineBinaryWriter(Stream stream, bool leaveOpen = false) : base(stream, Encoding.UTF8, leaveOpen)
		{
		}

		// Token: 0x06000883 RID: 2179 RVA: 0x0002C34F File Offset: 0x0002A54F
		public new void Write7BitEncodedInt(int value)
		{
			base.Write7BitEncodedInt(value);
		}

		// Token: 0x06000884 RID: 2180 RVA: 0x0002C35A File Offset: 0x0002A55A
		public virtual void Write(Color value)
		{
			this.Write(value.PackedValue);
		}

		// Token: 0x06000885 RID: 2181 RVA: 0x0002C36A File Offset: 0x0002A56A
		public virtual void Write(Point2 value)
		{
			this.Write(value.X);
			this.Write(value.Y);
		}

		// Token: 0x06000886 RID: 2182 RVA: 0x0002C387 File Offset: 0x0002A587
		public virtual void Write(Point3 value)
		{
			this.Write(value.X);
			this.Write(value.Y);
			this.Write(value.Z);
		}

		// Token: 0x06000887 RID: 2183 RVA: 0x0002C3B1 File Offset: 0x0002A5B1
		public virtual void Write(Rectangle value)
		{
			this.Write(value.Left);
			this.Write(value.Top);
			this.Write(value.Width);
			this.Write(value.Height);
		}

		// Token: 0x06000888 RID: 2184 RVA: 0x0002C3E8 File Offset: 0x0002A5E8
		public virtual void Write(Box value)
		{
			this.Write(value.Left);
			this.Write(value.Top);
			this.Write(value.Near);
			this.Write(value.Width);
			this.Write(value.Height);
			this.Write(value.Depth);
		}

		// Token: 0x06000889 RID: 2185 RVA: 0x0002C444 File Offset: 0x0002A644
		public virtual void Write(Vector2 value)
		{
			this.Write(value.X);
			this.Write(value.Y);
		}

		// Token: 0x0600088A RID: 2186 RVA: 0x0002C461 File Offset: 0x0002A661
		public virtual void Write(Vector3 value)
		{
			this.Write(value.X);
			this.Write(value.Y);
			this.Write(value.Z);
		}

		// Token: 0x0600088B RID: 2187 RVA: 0x0002C48B File Offset: 0x0002A68B
		public virtual void Write(Vector4 value)
		{
			this.Write(value.X);
			this.Write(value.Y);
			this.Write(value.Z);
			this.Write(value.W);
		}

		// Token: 0x0600088C RID: 2188 RVA: 0x0002C4C2 File Offset: 0x0002A6C2
		public virtual void Write(BoundingRectangle value)
		{
			this.Write(value.Min);
			this.Write(value.Max);
		}

		// Token: 0x0600088D RID: 2189 RVA: 0x0002C4DF File Offset: 0x0002A6DF
		public virtual void Write(BoundingBox value)
		{
			this.Write(value.Min);
			this.Write(value.Max);
		}

		// Token: 0x0600088E RID: 2190 RVA: 0x0002C4FE File Offset: 0x0002A6FE
		public virtual void Write(Plane value)
		{
			this.Write(value.Normal);
			this.Write(value.D);
		}

		// Token: 0x0600088F RID: 2191 RVA: 0x0002C51B File Offset: 0x0002A71B
		public virtual void Write(Quaternion value)
		{
			this.Write(value.X);
			this.Write(value.Y);
			this.Write(value.Z);
			this.Write(value.W);
		}

		// Token: 0x06000890 RID: 2192 RVA: 0x0002C554 File Offset: 0x0002A754
		public virtual void Write(Matrix value)
		{
			this.Write(value.M11);
			this.Write(value.M12);
			this.Write(value.M13);
			this.Write(value.M14);
			this.Write(value.M21);
			this.Write(value.M22);
			this.Write(value.M23);
			this.Write(value.M24);
			this.Write(value.M31);
			this.Write(value.M32);
			this.Write(value.M33);
			this.Write(value.M34);
			this.Write(value.M41);
			this.Write(value.M42);
			this.Write(value.M43);
			this.Write(value.M44);
		}

		// Token: 0x06000891 RID: 2193 RVA: 0x0002C634 File Offset: 0x0002A834
		public virtual void WriteStruct<T>(T structure) where T : struct
		{
			byte[] array = Utilities.StructureToArray<T>(structure);
			this.Write(array, 0, array.Length);
		}
	}
}
