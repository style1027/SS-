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
	// Token: 0x0200044A RID: 1098
	public class PackageStreamReader : BinaryReader
	{
		// Token: 0x06002544 RID: 9540 RVA: 0x00141FD4 File Offset: 0x001401D4
		public PackageStreamReader(byte[] CompressedData) : base(new MemoryStream())
		{
			byte[] data = CommonLib.Decompress(CompressedData);
			this.BaseStream.Write(data, 0, data.Length);
			this.BaseStream.Position = 0L;
		}

		// Token: 0x06002545 RID: 9541 RVA: 0x00142010 File Offset: 0x00140210
		public float ReadSmallFloat()
		{
			byte[] d = this.ReadBytes(2);
			return HalfFloat.HalfToFloat(d);
		}

		// Token: 0x06002546 RID: 9542 RVA: 0x0014202C File Offset: 0x0014022C
		public float? ReadSingleNullable()
		{
			if (this.ReadBoolean())
			{
				return new float?(this.ReadSingle());
			}
			return null;
		}

		// Token: 0x06002547 RID: 9543 RVA: 0x00142058 File Offset: 0x00140258
		public int? ReadIntNullable()
		{
			if (this.ReadBoolean())
			{
				return new int?(this.ReadInt32());
			}
			return null;
		}

		// Token: 0x06002548 RID: 9544 RVA: 0x00142082 File Offset: 0x00140282
		public Vector4 ReadVector4()
		{
			return new Vector4(this.ReadSingle(), this.ReadSingle(), this.ReadSingle(), this.ReadSingle());
		}

		// Token: 0x06002549 RID: 9545 RVA: 0x001420A4 File Offset: 0x001402A4
		public Vector4? ReadVector4Nullable()
		{
			if (this.ReadBoolean())
			{
				return new Vector4?(new Vector4(this.ReadSingle(), this.ReadSingle(), this.ReadSingle(), this.ReadSingle()));
			}
			return null;
		}

		// Token: 0x0600254A RID: 9546 RVA: 0x001420E5 File Offset: 0x001402E5
		public Vector3 ReadVector3()
		{
			return new Vector3(this.ReadSingle(), this.ReadSingle(), this.ReadSingle());
		}

		// Token: 0x0600254B RID: 9547 RVA: 0x001420FE File Offset: 0x001402FE
		public Vector3 ReadSmallVec3()
		{
			return new Vector3(this.ReadSmallFloat(), this.ReadSmallFloat(), this.ReadSmallFloat());
		}

		// Token: 0x0600254C RID: 9548 RVA: 0x00142118 File Offset: 0x00140318
		public Vector3? ReadVector3Nullable()
		{
			if (this.ReadBoolean())
			{
				return new Vector3?(new Vector3(this.ReadSingle(), this.ReadSingle(), this.ReadSingle()));
			}
			return null;
		}

		// Token: 0x0600254D RID: 9549 RVA: 0x00142154 File Offset: 0x00140354
		public Vector3? ReadSmallVector3Nullable()
		{
			if (this.ReadBoolean())
			{
				return new Vector3?(new Vector3(this.ReadSmallFloat(), this.ReadSmallFloat(), this.ReadSmallFloat()));
			}
			return null;
		}

		// Token: 0x0600254E RID: 9550 RVA: 0x0014218F File Offset: 0x0014038F
		public Vector2 ReadVector2()
		{
			return new Vector2(this.ReadSingle(), this.ReadSingle());
		}

		// Token: 0x0600254F RID: 9551 RVA: 0x001421A2 File Offset: 0x001403A2
		public Vector2 ReadSmallVec2()
		{
			return new Vector2(this.ReadSmallFloat(), this.ReadSmallFloat());
		}

		// Token: 0x06002550 RID: 9552 RVA: 0x001421B8 File Offset: 0x001403B8
		public Vector2? ReadVector2Nullable()
		{
			if (this.ReadBoolean())
			{
				return new Vector2?(new Vector2(this.ReadSingle(), this.ReadSingle()));
			}
			return null;
		}

		// Token: 0x06002551 RID: 9553 RVA: 0x001421F0 File Offset: 0x001403F0
		public Guid ReadGuid()
		{
			byte len = this.ReadByte();
			return new Guid(this.ReadBytes((int)len));
		}

		// Token: 0x06002552 RID: 9554 RVA: 0x00142210 File Offset: 0x00140410
		public Point3 ReadPoint3()
		{
			return new Point3(this.ReadInt32(), this.ReadInt32(), this.ReadInt32());
		}

		// Token: 0x06002553 RID: 9555 RVA: 0x00142229 File Offset: 0x00140429
		public Point2 ReadPoint2()
		{
			return new Point2(this.ReadInt32(), this.ReadInt32());
		}

		// Token: 0x06002554 RID: 9556 RVA: 0x0014223C File Offset: 0x0014043C
		public Quaternion ReadQuaternion()
		{
			return new Quaternion(this.ReadSingle(), this.ReadSingle(), this.ReadSingle(), this.ReadSingle());
		}

		// Token: 0x06002555 RID: 9557 RVA: 0x0014225B File Offset: 0x0014045B
		public Quaternion ReadSmallQuaternion()
		{
			return new Quaternion(this.ReadSmallFloat(), this.ReadSmallFloat(), this.ReadSmallFloat(), this.ReadSmallFloat());
		}

		// Token: 0x06002556 RID: 9558 RVA: 0x0014227A File Offset: 0x0014047A
		public Ray3 ReadRay3()
		{
			return new Ray3(this.ReadVector3(), this.ReadVector3());
		}

		// Token: 0x06002557 RID: 9559 RVA: 0x00142290 File Offset: 0x00140490
		public Ray3? ReadRay3Nullable()
		{
			if (this.ReadBoolean())
			{
				return new Ray3?(this.ReadRay3());
			}
			return null;
		}

		// Token: 0x06002558 RID: 9560 RVA: 0x001422BA File Offset: 0x001404BA
		public Point3 ReadBlockPoint()
		{
			return new Point3(this.ReadInt32(), (int)this.ReadByte(), this.ReadInt32());
		}

		// Token: 0x06002559 RID: 9561 RVA: 0x001422D4 File Offset: 0x001404D4
		public CellFace ReadCellFace()
		{
			Point3 point = this.ReadBlockPoint();
			return new CellFace(point.X, point.Y, point.Z, (int)this.ReadByte());
		}

		// Token: 0x0600255A RID: 9562 RVA: 0x00142308 File Offset: 0x00140508
		public TerrainRaycastResult ReadTerrainRaycastResult()
		{
			return new TerrainRaycastResult
			{
				Ray = this.ReadRay3(),
				Value = this.ReadInt32(),
				CollisionBoxIndex = this.ReadInt32(),
				Distance = this.ReadSingle(),
				CellFace = this.ReadCellFace()
			};
		}

		// Token: 0x0600255B RID: 9563 RVA: 0x00142360 File Offset: 0x00140560
		public TerrainRaycastResult? ReadTerrainRaycastResultNullable()
		{
			if (this.ReadBoolean())
			{
				return new TerrainRaycastResult?(this.ReadTerrainRaycastResult());
			}
			return null;
		}

		// Token: 0x0600255C RID: 9564 RVA: 0x0014238C File Offset: 0x0014058C
		public ValuesDictionary ReadValuesDictionary()
		{
			byte[] data = this.ReadBytes(this.ReadInt32());
			ValuesDictionary dict = new ValuesDictionary();
			dict.ApplyOverridesUseMessagePack(data);
			return dict;
		}

		// Token: 0x0600255D RID: 9565 RVA: 0x001423B4 File Offset: 0x001405B4
		public byte[] ReadBuff()
		{
			int buffSize = this.ReadInt32();
			byte[] buff = new byte[buffSize];
			this.Read(buff, 0, buffSize);
			return buff;
		}

		// Token: 0x0600255E RID: 9566 RVA: 0x001423DA File Offset: 0x001405DA
		public Color ReadColor()
		{
			return new Color(this.ReadByte(), this.ReadByte(), this.ReadByte(), this.ReadByte());
		}

		// Token: 0x0600255F RID: 9567 RVA: 0x001423F9 File Offset: 0x001405F9
		public ValuesDictionary ReadPlayerData()
		{
			return this.ReadValuesDictionary();
		}

		// Token: 0x06002560 RID: 9568 RVA: 0x00142401 File Offset: 0x00140601
		public T ReadEnum<T>() where T : struct
		{
			return (T)((object)Enum.ToObject(typeof(T), (int)this.ReadByte()));
		}

		// Token: 0x06002561 RID: 9569 RVA: 0x00142420 File Offset: 0x00140620
		public XElement ReadXElement()
		{
			string str = this.ReadString();
			return XmlUtils.LoadXmlFromString(str, true);
		}

		// Token: 0x06002562 RID: 9570 RVA: 0x0014243C File Offset: 0x0014063C
		public List<Entity> ReadEntityLoadList()
		{
			byte[] messagePack = this.ReadBuff();
			ValuesDictionary vd = new ValuesDictionary();
			vd.ApplyOverridesUseMessagePack(messagePack);
			EntityDataList entityDataList = new EntityDataList(GameManager.Project.GameDatabase, vd, false);
			return ((ProjectNet)GameManager.Project).LoadEntitiesAll(entityDataList);
		}

		// Token: 0x06002563 RID: 9571 RVA: 0x00142480 File Offset: 0x00140680
		public Texture2D ReadTexture2D()
		{
			int width = this.ReadInt32();
			int height = this.ReadInt32();
			Image image = new Image(width, height);
			for (int i = 0; i < width; i++)
			{
				for (int j = 0; j < height; j++)
				{
					image.SetPixel(i, j, this.ReadColor());
				}
			}
			return Texture2D.Load(image, 1);
		}

		// Token: 0x06002564 RID: 9572 RVA: 0x001424D8 File Offset: 0x001406D8
		public Matrix ReadMatrix()
		{
			return new Matrix
			{
				M11 = this.ReadSingle(),
				M21 = this.ReadSingle(),
				M31 = this.ReadSingle(),
				M41 = this.ReadSingle(),
				M12 = this.ReadSingle(),
				M22 = this.ReadSingle(),
				M32 = this.ReadSingle(),
				M42 = this.ReadSingle(),
				M13 = this.ReadSingle(),
				M23 = this.ReadSingle(),
				M33 = this.ReadSingle(),
				M43 = this.ReadSingle(),
				M14 = this.ReadSingle(),
				M24 = this.ReadSingle(),
				M34 = this.ReadSingle(),
				M44 = this.ReadSingle()
			};
		}

		// Token: 0x06002565 RID: 9573 RVA: 0x001425C0 File Offset: 0x001407C0
		public Matrix? ReadMatrixNullable()
		{
			bool f = this.ReadBoolean();
			if (f)
			{
				return new Matrix?(this.ReadMatrix());
			}
			return null;
		}
	}
}
