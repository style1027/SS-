using System;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace OpenTK
{
	// Token: 0x02000531 RID: 1329
	[Serializable]
	public struct Vector2h : ISerializable, IEquatable<Vector2h>
	{
		// Token: 0x0600408A RID: 16522 RVA: 0x000ACB20 File Offset: 0x000AAD20
		public Vector2h(Half value)
		{
			this.X = value;
			this.Y = value;
		}

		// Token: 0x0600408B RID: 16523 RVA: 0x000ACB30 File Offset: 0x000AAD30
		public Vector2h(float value)
		{
			this.X = new Half(value);
			this.Y = new Half(value);
		}

		// Token: 0x0600408C RID: 16524 RVA: 0x000ACB4C File Offset: 0x000AAD4C
		public Vector2h(Half x, Half y)
		{
			this.X = x;
			this.Y = y;
		}

		// Token: 0x0600408D RID: 16525 RVA: 0x000ACB5C File Offset: 0x000AAD5C
		public Vector2h(float x, float y)
		{
			this.X = new Half(x);
			this.Y = new Half(y);
		}

		// Token: 0x0600408E RID: 16526 RVA: 0x000ACB78 File Offset: 0x000AAD78
		public Vector2h(float x, float y, bool throwOnError)
		{
			this.X = new Half(x, throwOnError);
			this.Y = new Half(y, throwOnError);
		}

		// Token: 0x0600408F RID: 16527 RVA: 0x000ACB94 File Offset: 0x000AAD94
		[CLSCompliant(false)]
		public Vector2h(Vector2 v)
		{
			this.X = new Half(v.X);
			this.Y = new Half(v.Y);
		}

		// Token: 0x06004090 RID: 16528 RVA: 0x000ACBBC File Offset: 0x000AADBC
		[CLSCompliant(false)]
		public Vector2h(Vector2 v, bool throwOnError)
		{
			this.X = new Half(v.X, throwOnError);
			this.Y = new Half(v.Y, throwOnError);
		}

		// Token: 0x06004091 RID: 16529 RVA: 0x000ACBE4 File Offset: 0x000AADE4
		public Vector2h(ref Vector2 v)
		{
			this.X = new Half(v.X);
			this.Y = new Half(v.Y);
		}

		// Token: 0x06004092 RID: 16530 RVA: 0x000ACC08 File Offset: 0x000AAE08
		public Vector2h(ref Vector2 v, bool throwOnError)
		{
			this.X = new Half(v.X, throwOnError);
			this.Y = new Half(v.Y, throwOnError);
		}

		// Token: 0x06004093 RID: 16531 RVA: 0x000ACC30 File Offset: 0x000AAE30
		[CLSCompliant(false)]
		public Vector2h(Vector2d v)
		{
			this.X = new Half(v.X);
			this.Y = new Half(v.Y);
		}

		// Token: 0x06004094 RID: 16532 RVA: 0x000ACC58 File Offset: 0x000AAE58
		[CLSCompliant(false)]
		public Vector2h(Vector2d v, bool throwOnError)
		{
			this.X = new Half(v.X, throwOnError);
			this.Y = new Half(v.Y, throwOnError);
		}

		// Token: 0x06004095 RID: 16533 RVA: 0x000ACC80 File Offset: 0x000AAE80
		[CLSCompliant(false)]
		public Vector2h(ref Vector2d v)
		{
			this.X = new Half(v.X);
			this.Y = new Half(v.Y);
		}

		// Token: 0x06004096 RID: 16534 RVA: 0x000ACCA4 File Offset: 0x000AAEA4
		[CLSCompliant(false)]
		public Vector2h(ref Vector2d v, bool throwOnError)
		{
			this.X = new Half(v.X, throwOnError);
			this.Y = new Half(v.Y, throwOnError);
		}

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x06004097 RID: 16535 RVA: 0x000ACCCC File Offset: 0x000AAECC
		// (set) Token: 0x06004098 RID: 16536 RVA: 0x000ACCE0 File Offset: 0x000AAEE0
		[XmlIgnore]
		public Vector2h Yx
		{
			get
			{
				return new Vector2h(this.Y, this.X);
			}
			set
			{
				this.Y = value.X;
				this.X = value.Y;
			}
		}

		// Token: 0x06004099 RID: 16537 RVA: 0x000ACCFC File Offset: 0x000AAEFC
		public Vector2 ToVector2()
		{
			return new Vector2(this.X, this.Y);
		}

		// Token: 0x0600409A RID: 16538 RVA: 0x000ACD1C File Offset: 0x000AAF1C
		public Vector2d ToVector2d()
		{
			return new Vector2d(this.X, this.Y);
		}

		// Token: 0x0600409B RID: 16539 RVA: 0x000ACD3C File Offset: 0x000AAF3C
		public static explicit operator Vector2h(Vector2 v)
		{
			return new Vector2h(v);
		}

		// Token: 0x0600409C RID: 16540 RVA: 0x000ACD44 File Offset: 0x000AAF44
		public static explicit operator Vector2h(Vector2d v)
		{
			return new Vector2h(v);
		}

		// Token: 0x0600409D RID: 16541 RVA: 0x000ACD4C File Offset: 0x000AAF4C
		public static explicit operator Vector2(Vector2h h)
		{
			return new Vector2(h.X, h.Y);
		}

		// Token: 0x0600409E RID: 16542 RVA: 0x000ACD70 File Offset: 0x000AAF70
		public static explicit operator Vector2d(Vector2h h)
		{
			return new Vector2d(h.X, h.Y);
		}

		// Token: 0x0600409F RID: 16543 RVA: 0x000ACD94 File Offset: 0x000AAF94
		public Vector2h(SerializationInfo info, StreamingContext context)
		{
			this.X = (Half)info.GetValue("X", typeof(Half));
			this.Y = (Half)info.GetValue("Y", typeof(Half));
		}

		// Token: 0x060040A0 RID: 16544 RVA: 0x000ACDE4 File Offset: 0x000AAFE4
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.AddValue("X", this.X);
			info.AddValue("Y", this.Y);
		}

		// Token: 0x060040A1 RID: 16545 RVA: 0x000ACE14 File Offset: 0x000AB014
		public void FromBinaryStream(BinaryReader bin)
		{
			this.X.FromBinaryStream(bin);
			this.Y.FromBinaryStream(bin);
		}

		// Token: 0x060040A2 RID: 16546 RVA: 0x000ACE30 File Offset: 0x000AB030
		public void ToBinaryStream(BinaryWriter bin)
		{
			this.X.ToBinaryStream(bin);
			this.Y.ToBinaryStream(bin);
		}

		// Token: 0x060040A3 RID: 16547 RVA: 0x000ACE4C File Offset: 0x000AB04C
		public bool Equals(Vector2h other)
		{
			return this.X.Equals(other.X) && this.Y.Equals(other.Y);
		}

		// Token: 0x060040A4 RID: 16548 RVA: 0x000ACE78 File Offset: 0x000AB078
		public override string ToString()
		{
			return string.Format("({0}{2} {1})", this.X, this.Y, Vector2h.listSeparator);
		}

		// Token: 0x060040A5 RID: 16549 RVA: 0x000ACEA0 File Offset: 0x000AB0A0
		public static byte[] GetBytes(Vector2h h)
		{
			byte[] array = new byte[Vector2h.SizeInBytes];
			byte[] bytes = Half.GetBytes(h.X);
			array[0] = bytes[0];
			array[1] = bytes[1];
			bytes = Half.GetBytes(h.Y);
			array[2] = bytes[0];
			array[3] = bytes[1];
			return array;
		}

		// Token: 0x060040A6 RID: 16550 RVA: 0x000ACEEC File Offset: 0x000AB0EC
		public static Vector2h FromBytes(byte[] value, int startIndex)
		{
			return new Vector2h
			{
				X = Half.FromBytes(value, startIndex),
				Y = Half.FromBytes(value, startIndex + 2)
			};
		}

		// Token: 0x04004E18 RID: 19992
		public Half X;

		// Token: 0x04004E19 RID: 19993
		public Half Y;

		// Token: 0x04004E1A RID: 19994
		public static readonly int SizeInBytes = 4;

		// Token: 0x04004E1B RID: 19995
		private static string listSeparator = CultureInfo.CurrentCulture.TextInfo.ListSeparator;
	}
}
