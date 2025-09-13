using System;
using System.IO;
using Engine;
using LiteNetLib.Utils;
using TemplatesDatabase;

namespace Game.NetWork
{
	// Token: 0x0200046A RID: 1130
	public static class SerializationManager
	{
		// Token: 0x060026D9 RID: 9945 RVA: 0x00147978 File Offset: 0x00145B78
		public static void PutIntNullable(this NetDataWriter w, int? num)
		{
			w.Put(num != null);
			if (num != null)
			{
				w.Put(num.Value);
			}
		}

		// Token: 0x060026DA RID: 9946 RVA: 0x001479A0 File Offset: 0x00145BA0
		public static int? GetIntNullable(this NetDataReader r)
		{
			if (r.GetBool())
			{
				return new int?(r.GetInt());
			}
			return null;
		}

		// Token: 0x060026DB RID: 9947 RVA: 0x001479CA File Offset: 0x00145BCA
		public static void PutGuid(this NetDataWriter w, Guid guid)
		{
			w.Put(guid.ToByteArray());
		}

		// Token: 0x060026DC RID: 9948 RVA: 0x001479DC File Offset: 0x00145BDC
		public static Guid GetGuid(this NetDataReader r)
		{
			byte[] buffer = new byte[16];
			r.GetBytes(buffer, 16);
			return new Guid(buffer);
		}

		// Token: 0x060026DD RID: 9949 RVA: 0x00147A00 File Offset: 0x00145C00
		public static void PutPoint2(this NetDataWriter w, Point2 point)
		{
			w.Put(point.X);
			w.Put(point.Y);
		}

		// Token: 0x060026DE RID: 9950 RVA: 0x00147A1C File Offset: 0x00145C1C
		public static Point2 GetPoint2(this NetDataReader r)
		{
			Point2 point = Point2.Zero;
			point.X = r.GetInt();
			point.Y = r.GetInt();
			return point;
		}

		// Token: 0x060026DF RID: 9951 RVA: 0x00147A4A File Offset: 0x00145C4A
		public static void PutPoint3(this NetDataWriter w, Point3 point)
		{
			w.Put(point.X);
			w.Put(point.Y);
			w.Put(point.Z);
		}

		// Token: 0x060026E0 RID: 9952 RVA: 0x00147A70 File Offset: 0x00145C70
		public static Point3 GetPoint3(this NetDataReader r)
		{
			Point3 point = Point3.Zero;
			point.X = r.GetInt();
			point.Y = r.GetInt();
			point.Z = r.GetInt();
			return point;
		}

		// Token: 0x060026E1 RID: 9953 RVA: 0x00147AAB File Offset: 0x00145CAB
		public static void PutTerrainPoint3(this NetDataWriter w, Point3 point)
		{
			w.Put(point.X);
			w.Put((byte)point.Y);
			w.Put(point.Z);
		}

		// Token: 0x060026E2 RID: 9954 RVA: 0x00147AD4 File Offset: 0x00145CD4
		public static Point3 GetTerrainPoint3(this NetDataReader r)
		{
			Point3 point = Point3.Zero;
			point.X = r.GetInt();
			point.Y = (int)r.GetByte();
			point.Z = r.GetInt();
			return point;
		}

		// Token: 0x060026E3 RID: 9955 RVA: 0x00147B0F File Offset: 0x00145D0F
		public static void PutCellFace(this NetDataWriter w, CellFace cellFace)
		{
			w.Put(cellFace.X);
			w.Put(cellFace.Y);
			w.Put(cellFace.Z);
			w.Put((byte)cellFace.Face);
		}

		// Token: 0x060026E4 RID: 9956 RVA: 0x00147B42 File Offset: 0x00145D42
		public static CellFace GetCellFace(this NetDataReader r)
		{
			return new CellFace(r.GetInt(), r.GetInt(), r.GetInt(), (int)r.GetByte());
		}

		// Token: 0x060026E5 RID: 9957 RVA: 0x00147B61 File Offset: 0x00145D61
		public static void PutStreamWithLength(this NetDataWriter w, Stream s)
		{
			w.PutBytesWithLength(ModsManager.StreamToBytes(s));
		}

		// Token: 0x060026E6 RID: 9958 RVA: 0x00147B70 File Offset: 0x00145D70
		public static void PutValuesDictionary(this NetDataWriter w, ValuesDictionary values)
		{
			w.PutBytesWithLength(values.DatabaseObject.Guid.ToByteArray());
			w.Put(values.DatabaseObject.Name);
			w.Put(CommonLib.SerializeVDict(values));
		}

		// Token: 0x060026E7 RID: 9959 RVA: 0x00147BB4 File Offset: 0x00145DB4
		public static ValuesDictionary GetValuesDictionary(this NetDataReader r)
		{
			DatabaseObjectType type = DatabaseManager.GameDatabase.Database.FindDatabaseObjectType(r.GetString(), true);
			byte[] guid = r.GetBytesWithLength();
			DatabaseObject databaseObject = DatabaseManager.GameDatabase.Database.FindDatabaseObject(new Guid(guid), type, true);
			ValuesDictionary values = CommonLib.ReadVDict(r.GetString());
			values.DatabaseObject = databaseObject;
			return values;
		}

		// Token: 0x060026E8 RID: 9960 RVA: 0x00147C0B File Offset: 0x00145E0B
		public static void PutColor(this NetDataWriter w, Color color)
		{
			w.Put(color.R);
			w.Put(color.G);
			w.Put(color.B);
			w.Put(color.A);
		}

		// Token: 0x060026E9 RID: 9961 RVA: 0x00147C41 File Offset: 0x00145E41
		public static Color GetColor(this NetDataReader r)
		{
			return new Color(r.GetByte(), r.GetByte(), r.GetByte(), r.GetByte());
		}
	}
}
