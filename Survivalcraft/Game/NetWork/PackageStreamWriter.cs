using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Linq;
using Engine;
using Engine.Graphics;
using Engine.Media;
using GameEntitySystem;
using TemplatesDatabase;
using XmlUtilities;

namespace Game.NetWork
{
	// Token: 0x0200044B RID: 1099
	public class PackageStreamWriter : BinaryWriter
	{
		// Token: 0x06002566 RID: 9574 RVA: 0x001425EC File Offset: 0x001407EC
		public PackageStreamWriter() : base(new MemoryStream())
		{
		}

		// Token: 0x06002567 RID: 9575 RVA: 0x001425F9 File Offset: 0x001407F9
		public byte[] Data()
		{
			this.BaseStream.Seek(0L, SeekOrigin.Begin);
			return CommonLib.Compress(this.BaseStream);
		}

		// Token: 0x06002568 RID: 9576 RVA: 0x00142615 File Offset: 0x00140815
		public void WriteSmallFloat(float f)
		{
			this.Write(HalfFloat.FloatToHalf(f));
		}

		// Token: 0x06002569 RID: 9577 RVA: 0x00142623 File Offset: 0x00140823
		public void WriteNullable(float? v)
		{
			this.Write(v != null);
			if (v != null)
			{
				this.Write(v.Value);
			}
		}

		// Token: 0x0600256A RID: 9578 RVA: 0x00142648 File Offset: 0x00140848
		public void WriteNullable(int? v)
		{
			this.Write(v != null);
			if (v != null)
			{
				this.Write(v.Value);
			}
		}

		// Token: 0x0600256B RID: 9579 RVA: 0x0014266D File Offset: 0x0014086D
		public void Write(Color color)
		{
			this.Write(color.R);
			this.Write(color.G);
			this.Write(color.B);
			this.Write(color.A);
		}

		// Token: 0x0600256C RID: 9580 RVA: 0x001426A3 File Offset: 0x001408A3
		public void Write(Vector4? vector)
		{
			this.Write(vector != null);
			if (vector != null)
			{
				this.Write(vector.Value);
			}
		}

		// Token: 0x0600256D RID: 9581 RVA: 0x001426C8 File Offset: 0x001408C8
		public void Write(Vector4 vector)
		{
			this.Write(vector.X);
			this.Write(vector.Y);
			this.Write(vector.Z);
			this.Write(vector.W);
		}

		// Token: 0x0600256E RID: 9582 RVA: 0x001426FA File Offset: 0x001408FA
		public void Write(Vector3 vector)
		{
			this.Write(vector.X);
			this.Write(vector.Y);
			this.Write(vector.Z);
		}

		// Token: 0x0600256F RID: 9583 RVA: 0x00142720 File Offset: 0x00140920
		public void WriteSmallVec3(Vector3 vector)
		{
			this.WriteSmallFloat(vector.X);
			this.WriteSmallFloat(vector.Y);
			this.WriteSmallFloat(vector.Z);
		}

		// Token: 0x06002570 RID: 9584 RVA: 0x00142746 File Offset: 0x00140946
		public void Write(Vector3? vector)
		{
			this.Write(vector != null);
			if (vector != null)
			{
				this.Write(vector.Value);
			}
		}

		// Token: 0x06002571 RID: 9585 RVA: 0x0014276B File Offset: 0x0014096B
		public void WriteSmallVector3Nuallable(Vector3? vector)
		{
			this.Write(vector != null);
			if (vector != null)
			{
				this.WriteSmallVec3(vector.Value);
			}
		}

		// Token: 0x06002572 RID: 9586 RVA: 0x00142790 File Offset: 0x00140990
		public void Write(Vector2 vector)
		{
			this.Write(vector.X);
			this.Write(vector.Y);
		}

		// Token: 0x06002573 RID: 9587 RVA: 0x001427AA File Offset: 0x001409AA
		public void WriteSmallVec2(Vector2 vector)
		{
			this.WriteSmallFloat(vector.X);
			this.WriteSmallFloat(vector.Y);
		}

		// Token: 0x06002574 RID: 9588 RVA: 0x001427C4 File Offset: 0x001409C4
		public void Write(Vector2? vector)
		{
			this.Write(vector != null);
			if (vector != null)
			{
				this.Write(vector.Value);
			}
		}

		// Token: 0x06002575 RID: 9589 RVA: 0x001427EC File Offset: 0x001409EC
		public void Write(Guid guid)
		{
			byte[] data = guid.ToByteArray();
			this.Write((byte)data.Length);
			this.Write(data);
		}

		// Token: 0x06002576 RID: 9590 RVA: 0x00142812 File Offset: 0x00140A12
		public void Write(Point3 point)
		{
			this.Write(point.X);
			this.Write(point.Y);
			this.Write(point.Z);
		}

		// Token: 0x06002577 RID: 9591 RVA: 0x00142838 File Offset: 0x00140A38
		public void Write(Point2 point)
		{
			this.Write(point.X);
			this.Write(point.Y);
		}

		// Token: 0x06002578 RID: 9592 RVA: 0x00142852 File Offset: 0x00140A52
		public void Write(Quaternion quaternion)
		{
			this.Write(quaternion.X);
			this.Write(quaternion.Y);
			this.Write(quaternion.Z);
			this.Write(quaternion.W);
		}

		// Token: 0x06002579 RID: 9593 RVA: 0x00142884 File Offset: 0x00140A84
		public void WriteSmallQuaternion(Quaternion quaternion)
		{
			this.WriteSmallFloat(quaternion.X);
			this.WriteSmallFloat(quaternion.Y);
			this.WriteSmallFloat(quaternion.Z);
			this.WriteSmallFloat(quaternion.W);
		}

		// Token: 0x0600257A RID: 9594 RVA: 0x001428B6 File Offset: 0x00140AB6
		public void Write(Ray3 ray)
		{
			this.Write(ray.Position);
			this.Write(ray.Direction);
		}

		// Token: 0x0600257B RID: 9595 RVA: 0x001428D0 File Offset: 0x00140AD0
		public void Write(Ray3? ray)
		{
			this.Write(ray != null);
			if (ray != null)
			{
				this.Write(ray.Value);
			}
		}

		// Token: 0x0600257C RID: 9596 RVA: 0x001428F5 File Offset: 0x00140AF5
		public void WriteBlockPoint(Point3 point)
		{
			this.Write(point.X);
			this.Write((byte)point.Y);
			this.Write(point.Z);
		}

		// Token: 0x0600257D RID: 9597 RVA: 0x0014291C File Offset: 0x00140B1C
		public void Write(CellFace cellFace)
		{
			this.WriteBlockPoint(cellFace.Point);
			this.Write((byte)cellFace.Face);
		}

		// Token: 0x0600257E RID: 9598 RVA: 0x00142938 File Offset: 0x00140B38
		public void Write(TerrainRaycastResult raycastResult)
		{
			this.Write(raycastResult.Ray);
			this.Write(raycastResult.Value);
			this.Write(raycastResult.CollisionBoxIndex);
			this.Write(raycastResult.Distance);
			this.Write(raycastResult.CellFace);
		}

		// Token: 0x0600257F RID: 9599 RVA: 0x00142976 File Offset: 0x00140B76
		public void Write(TerrainRaycastResult? raycastResult)
		{
			this.Write(raycastResult != null);
			if (raycastResult != null)
			{
				this.Write(raycastResult.Value);
			}
		}

		// Token: 0x06002580 RID: 9600 RVA: 0x0014299C File Offset: 0x00140B9C
		public void Write(ValuesDictionary vd)
		{
			byte[] data = vd.ToMessagePack();
			this.Write(data.Length);
			this.Write(data);
		}

		// Token: 0x06002581 RID: 9601 RVA: 0x001429C0 File Offset: 0x00140BC0
		public void WriteBuff(byte[] buff)
		{
			this.Write(buff.Length);
			this.Write(buff);
		}

		// Token: 0x06002582 RID: 9602 RVA: 0x001429D4 File Offset: 0x00140BD4
		public void WriteEnum<T>(T obj) where T : struct
		{
			byte b = Convert.ToByte(obj);
			this.Write(b);
		}

		// Token: 0x06002583 RID: 9603 RVA: 0x001429F4 File Offset: 0x00140BF4
		public void Write(XElement xElement)
		{
			string str = XmlUtils.SaveXmlToString(xElement, true);
			this.Write(str);
		}

		// Token: 0x06002584 RID: 9604 RVA: 0x00142A10 File Offset: 0x00140C10
		public void WriteEntityLoadList(List<Entity> entities)
		{
			ValuesDictionary vd = new ValuesDictionary();
			EntityDataList entityDataList = ((ProjectNet)GameManager.Project).SaveEntitiesAll(entities);
			entityDataList.Save(vd);
			this.WriteBuff(vd.ToMessagePack());
		}

		// Token: 0x06002585 RID: 9605 RVA: 0x00142A48 File Offset: 0x00140C48
		public void Write(Texture2D texture)
		{
			RenderTarget2D render = new RenderTarget2D(texture.Width, texture.Height, 1, ColorFormat.Rgba8888, DepthFormat.Depth24Stencil8);
			RenderTarget2D renderTarget = Display.RenderTarget;
			Display.RenderTarget = render;
			Display.Clear(new Color?(Color.Transparent), null, null);
			PrimitivesRenderer2D primitives = new PrimitivesRenderer2D();
			TexturedBatch2D batch2D = primitives.TexturedBatch(texture, true, 0, null, null, null, null);
			batch2D.QueueQuad(Vector2.Zero, new Vector2((float)texture.Width, (float)texture.Height), 1f, Vector2.Zero, Vector2.One, Color.White);
			primitives.Flush(true, int.MaxValue);
			Display.RenderTarget = renderTarget;
			Image image = new Image(texture.Width, texture.Height);
			render.GetData<Color>(image.Pixels, 0, new Rectangle(0, 0, texture.Width, texture.Height));
			this.Write(image.Width);
			this.Write(image.Height);
			for (int i = 0; i < image.Pixels.Length; i++)
			{
				this.Write(image.Pixels[i]);
			}
		}

		// Token: 0x06002586 RID: 9606 RVA: 0x00142B6C File Offset: 0x00140D6C
		public void Write(Matrix matrix)
		{
			this.Write(matrix.M11);
			this.Write(matrix.M21);
			this.Write(matrix.M31);
			this.Write(matrix.M41);
			this.Write(matrix.M12);
			this.Write(matrix.M22);
			this.Write(matrix.M32);
			this.Write(matrix.M42);
			this.Write(matrix.M13);
			this.Write(matrix.M23);
			this.Write(matrix.M33);
			this.Write(matrix.M43);
			this.Write(matrix.M14);
			this.Write(matrix.M24);
			this.Write(matrix.M34);
			this.Write(matrix.M44);
		}

		// Token: 0x06002587 RID: 9607 RVA: 0x00142C39 File Offset: 0x00140E39
		public void Write(Matrix? matrix)
		{
			if (matrix != null)
			{
				this.Write(true);
				this.Write(matrix.Value);
				return;
			}
			this.Write(false);
		}

		// Token: 0x04001921 RID: 6433
		public ProjectNet Project;

		// Token: 0x04001922 RID: 6434
		public bool IsServer;
	}
}
