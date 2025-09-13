using System;
using System.IO;
using System.Text;

namespace Engine.Serialization
{
	// Token: 0x020000BF RID: 191
	public class EngineBinaryReader : BinaryReader
	{
		// Token: 0x06000872 RID: 2162 RVA: 0x0002C082 File Offset: 0x0002A282
		public EngineBinaryReader(Stream stream, bool leaveOpen = false) : base(stream, Encoding.UTF8, leaveOpen)
		{
		}

		// Token: 0x06000873 RID: 2163 RVA: 0x0002C094 File Offset: 0x0002A294
		public new int Read7BitEncodedInt()
		{
			return base.Read7BitEncodedInt();
		}

		// Token: 0x06000874 RID: 2164 RVA: 0x0002C0AC File Offset: 0x0002A2AC
		public virtual Color ReadColor()
		{
			return new Color(this.ReadUInt32());
		}

		// Token: 0x06000875 RID: 2165 RVA: 0x0002C0CC File Offset: 0x0002A2CC
		public virtual Point2 ReadPoint2()
		{
			return new Point2(this.ReadInt32(), this.ReadInt32());
		}

		// Token: 0x06000876 RID: 2166 RVA: 0x0002C0F0 File Offset: 0x0002A2F0
		public virtual Point3 ReadPoint3()
		{
			return new Point3(this.ReadInt32(), this.ReadInt32(), this.ReadInt32());
		}

		// Token: 0x06000877 RID: 2167 RVA: 0x0002C11C File Offset: 0x0002A31C
		public virtual Rectangle ReadRectangle()
		{
			return new Rectangle(this.ReadInt32(), this.ReadInt32(), this.ReadInt32(), this.ReadInt32());
		}

		// Token: 0x06000878 RID: 2168 RVA: 0x0002C14C File Offset: 0x0002A34C
		public virtual Box ReadBox()
		{
			return new Box(this.ReadInt32(), this.ReadInt32(), this.ReadInt32(), this.ReadInt32(), this.ReadInt32(), this.ReadInt32());
		}

		// Token: 0x06000879 RID: 2169 RVA: 0x0002C188 File Offset: 0x0002A388
		public virtual Vector2 ReadVector2()
		{
			return new Vector2(this.ReadSingle(), this.ReadSingle());
		}

		// Token: 0x0600087A RID: 2170 RVA: 0x0002C1AC File Offset: 0x0002A3AC
		public virtual Vector3 ReadVector3()
		{
			return new Vector3(this.ReadSingle(), this.ReadSingle(), this.ReadSingle());
		}

		// Token: 0x0600087B RID: 2171 RVA: 0x0002C1D8 File Offset: 0x0002A3D8
		public virtual Vector4 ReadVector4()
		{
			return new Vector4(this.ReadSingle(), this.ReadSingle(), this.ReadSingle(), this.ReadSingle());
		}

		// Token: 0x0600087C RID: 2172 RVA: 0x0002C208 File Offset: 0x0002A408
		public virtual BoundingRectangle ReadBoundingRectagle()
		{
			return new BoundingRectangle(this.ReadVector2(), this.ReadVector2());
		}

		// Token: 0x0600087D RID: 2173 RVA: 0x0002C22C File Offset: 0x0002A42C
		public virtual BoundingBox ReadBoundingBox()
		{
			return new BoundingBox(this.ReadVector3(), this.ReadVector3());
		}

		// Token: 0x0600087E RID: 2174 RVA: 0x0002C250 File Offset: 0x0002A450
		public virtual Plane ReadPlane()
		{
			return new Plane(this.ReadVector3(), this.ReadSingle());
		}

		// Token: 0x0600087F RID: 2175 RVA: 0x0002C274 File Offset: 0x0002A474
		public virtual Quaternion ReadQuaternion()
		{
			return new Quaternion(this.ReadSingle(), this.ReadSingle(), this.ReadSingle(), this.ReadSingle());
		}

		// Token: 0x06000880 RID: 2176 RVA: 0x0002C2A4 File Offset: 0x0002A4A4
		public virtual Matrix ReadMatrix()
		{
			return new Matrix(this.ReadSingle(), this.ReadSingle(), this.ReadSingle(), this.ReadSingle(), this.ReadSingle(), this.ReadSingle(), this.ReadSingle(), this.ReadSingle(), this.ReadSingle(), this.ReadSingle(), this.ReadSingle(), this.ReadSingle(), this.ReadSingle(), this.ReadSingle(), this.ReadSingle(), this.ReadSingle());
		}

		// Token: 0x06000881 RID: 2177 RVA: 0x0002C31C File Offset: 0x0002A51C
		public virtual T ReadStruct<T>() where T : struct
		{
			return Utilities.ArrayToStructure<T>(this.ReadBytes(Utilities.SizeOf<T>()));
		}
	}
}
