using System;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace OpenTK
{
	// Token: 0x02000532 RID: 1330
	[Serializable]
	public struct Vector3h : ISerializable, IEquatable<Vector3h>
	{
		// Token: 0x060040A8 RID: 16552 RVA: 0x000ACF3C File Offset: 0x000AB13C
		public Vector3h(Half value)
		{
			this.X = value;
			this.Y = value;
			this.Z = value;
		}

		// Token: 0x060040A9 RID: 16553 RVA: 0x000ACF54 File Offset: 0x000AB154
		public Vector3h(float value)
		{
			this.X = new Half(value);
			this.Y = new Half(value);
			this.Z = new Half(value);
		}

		// Token: 0x060040AA RID: 16554 RVA: 0x000ACF7C File Offset: 0x000AB17C
		public Vector3h(Half x, Half y, Half z)
		{
			this.X = x;
			this.Y = y;
			this.Z = z;
		}

		// Token: 0x060040AB RID: 16555 RVA: 0x000ACF94 File Offset: 0x000AB194
		public Vector3h(float x, float y, float z)
		{
			this.X = new Half(x);
			this.Y = new Half(y);
			this.Z = new Half(z);
		}

		// Token: 0x060040AC RID: 16556 RVA: 0x000ACFBC File Offset: 0x000AB1BC
		public Vector3h(float x, float y, float z, bool throwOnError)
		{
			this.X = new Half(x, throwOnError);
			this.Y = new Half(y, throwOnError);
			this.Z = new Half(z, throwOnError);
		}

		// Token: 0x060040AD RID: 16557 RVA: 0x000ACFE8 File Offset: 0x000AB1E8
		[CLSCompliant(false)]
		public Vector3h(Vector3 v)
		{
			this.X = new Half(v.X);
			this.Y = new Half(v.Y);
			this.Z = new Half(v.Z);
		}

		// Token: 0x060040AE RID: 16558 RVA: 0x000AD020 File Offset: 0x000AB220
		[CLSCompliant(false)]
		public Vector3h(Vector3 v, bool throwOnError)
		{
			this.X = new Half(v.X, throwOnError);
			this.Y = new Half(v.Y, throwOnError);
			this.Z = new Half(v.Z, throwOnError);
		}

		// Token: 0x060040AF RID: 16559 RVA: 0x000AD05C File Offset: 0x000AB25C
		public Vector3h(ref Vector3 v)
		{
			this.X = new Half(v.X);
			this.Y = new Half(v.Y);
			this.Z = new Half(v.Z);
		}

		// Token: 0x060040B0 RID: 16560 RVA: 0x000AD094 File Offset: 0x000AB294
		[CLSCompliant(false)]
		public Vector3h(ref Vector3 v, bool throwOnError)
		{
			this.X = new Half(v.X, throwOnError);
			this.Y = new Half(v.Y, throwOnError);
			this.Z = new Half(v.Z, throwOnError);
		}

		// Token: 0x060040B1 RID: 16561 RVA: 0x000AD0CC File Offset: 0x000AB2CC
		[CLSCompliant(false)]
		public Vector3h(Vector3d v)
		{
			this.X = new Half(v.X);
			this.Y = new Half(v.Y);
			this.Z = new Half(v.Z);
		}

		// Token: 0x060040B2 RID: 16562 RVA: 0x000AD104 File Offset: 0x000AB304
		[CLSCompliant(false)]
		public Vector3h(Vector3d v, bool throwOnError)
		{
			this.X = new Half(v.X, throwOnError);
			this.Y = new Half(v.Y, throwOnError);
			this.Z = new Half(v.Z, throwOnError);
		}

		// Token: 0x060040B3 RID: 16563 RVA: 0x000AD140 File Offset: 0x000AB340
		[CLSCompliant(false)]
		public Vector3h(ref Vector3d v)
		{
			this.X = new Half(v.X);
			this.Y = new Half(v.Y);
			this.Z = new Half(v.Z);
		}

		// Token: 0x060040B4 RID: 16564 RVA: 0x000AD178 File Offset: 0x000AB378
		[CLSCompliant(false)]
		public Vector3h(ref Vector3d v, bool throwOnError)
		{
			this.X = new Half(v.X, throwOnError);
			this.Y = new Half(v.Y, throwOnError);
			this.Z = new Half(v.Z, throwOnError);
		}

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x060040B5 RID: 16565 RVA: 0x000AD1B0 File Offset: 0x000AB3B0
		// (set) Token: 0x060040B6 RID: 16566 RVA: 0x000AD1C4 File Offset: 0x000AB3C4
		[XmlIgnore]
		public Vector2h Xy
		{
			get
			{
				return new Vector2h(this.X, this.Y);
			}
			set
			{
				this.X = value.X;
				this.Y = value.Y;
			}
		}

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x060040B7 RID: 16567 RVA: 0x000AD1E0 File Offset: 0x000AB3E0
		// (set) Token: 0x060040B8 RID: 16568 RVA: 0x000AD1F4 File Offset: 0x000AB3F4
		[XmlIgnore]
		public Vector2h Xz
		{
			get
			{
				return new Vector2h(this.X, this.Z);
			}
			set
			{
				this.X = value.X;
				this.Z = value.Y;
			}
		}

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x060040B9 RID: 16569 RVA: 0x000AD210 File Offset: 0x000AB410
		// (set) Token: 0x060040BA RID: 16570 RVA: 0x000AD224 File Offset: 0x000AB424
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

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x060040BB RID: 16571 RVA: 0x000AD240 File Offset: 0x000AB440
		// (set) Token: 0x060040BC RID: 16572 RVA: 0x000AD254 File Offset: 0x000AB454
		[XmlIgnore]
		public Vector2h Yz
		{
			get
			{
				return new Vector2h(this.Y, this.Z);
			}
			set
			{
				this.Y = value.X;
				this.Z = value.Y;
			}
		}

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x060040BD RID: 16573 RVA: 0x000AD270 File Offset: 0x000AB470
		// (set) Token: 0x060040BE RID: 16574 RVA: 0x000AD284 File Offset: 0x000AB484
		[XmlIgnore]
		public Vector2h Zx
		{
			get
			{
				return new Vector2h(this.Z, this.X);
			}
			set
			{
				this.Z = value.X;
				this.X = value.Y;
			}
		}

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x060040BF RID: 16575 RVA: 0x000AD2A0 File Offset: 0x000AB4A0
		// (set) Token: 0x060040C0 RID: 16576 RVA: 0x000AD2B4 File Offset: 0x000AB4B4
		[XmlIgnore]
		public Vector2h Zy
		{
			get
			{
				return new Vector2h(this.Z, this.Y);
			}
			set
			{
				this.Z = value.X;
				this.Y = value.Y;
			}
		}

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x060040C1 RID: 16577 RVA: 0x000AD2D0 File Offset: 0x000AB4D0
		// (set) Token: 0x060040C2 RID: 16578 RVA: 0x000AD2EC File Offset: 0x000AB4EC
		[XmlIgnore]
		public Vector3h Xzy
		{
			get
			{
				return new Vector3h(this.X, this.Z, this.Y);
			}
			set
			{
				this.X = value.X;
				this.Z = value.Y;
				this.Y = value.Z;
			}
		}

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x060040C3 RID: 16579 RVA: 0x000AD318 File Offset: 0x000AB518
		// (set) Token: 0x060040C4 RID: 16580 RVA: 0x000AD334 File Offset: 0x000AB534
		[XmlIgnore]
		public Vector3h Yxz
		{
			get
			{
				return new Vector3h(this.Y, this.X, this.Z);
			}
			set
			{
				this.Y = value.X;
				this.X = value.Y;
				this.Z = value.Z;
			}
		}

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x060040C5 RID: 16581 RVA: 0x000AD360 File Offset: 0x000AB560
		// (set) Token: 0x060040C6 RID: 16582 RVA: 0x000AD37C File Offset: 0x000AB57C
		[XmlIgnore]
		public Vector3h Yzx
		{
			get
			{
				return new Vector3h(this.Y, this.Z, this.X);
			}
			set
			{
				this.Y = value.X;
				this.Z = value.Y;
				this.X = value.Z;
			}
		}

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x060040C7 RID: 16583 RVA: 0x000AD3A8 File Offset: 0x000AB5A8
		// (set) Token: 0x060040C8 RID: 16584 RVA: 0x000AD3C4 File Offset: 0x000AB5C4
		[XmlIgnore]
		public Vector3h Zxy
		{
			get
			{
				return new Vector3h(this.Z, this.X, this.Y);
			}
			set
			{
				this.Z = value.X;
				this.X = value.Y;
				this.Y = value.Z;
			}
		}

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x060040C9 RID: 16585 RVA: 0x000AD3F0 File Offset: 0x000AB5F0
		// (set) Token: 0x060040CA RID: 16586 RVA: 0x000AD40C File Offset: 0x000AB60C
		[XmlIgnore]
		public Vector3h Zyx
		{
			get
			{
				return new Vector3h(this.Z, this.Y, this.X);
			}
			set
			{
				this.Z = value.X;
				this.Y = value.Y;
				this.X = value.Z;
			}
		}

		// Token: 0x060040CB RID: 16587 RVA: 0x000AD438 File Offset: 0x000AB638
		public Vector3 ToVector3()
		{
			return new Vector3(this.X, this.Y, this.Z);
		}

		// Token: 0x060040CC RID: 16588 RVA: 0x000AD464 File Offset: 0x000AB664
		public Vector3d ToVector3d()
		{
			return new Vector3d(this.X, this.Y, this.Z);
		}

		// Token: 0x060040CD RID: 16589 RVA: 0x000AD490 File Offset: 0x000AB690
		public static explicit operator Vector3h(Vector3 v3f)
		{
			return new Vector3h(v3f);
		}

		// Token: 0x060040CE RID: 16590 RVA: 0x000AD498 File Offset: 0x000AB698
		public static explicit operator Vector3h(Vector3d v3d)
		{
			return new Vector3h(v3d);
		}

		// Token: 0x060040CF RID: 16591 RVA: 0x000AD4A0 File Offset: 0x000AB6A0
		public static explicit operator Vector3(Vector3h h3)
		{
			return new Vector3
			{
				X = h3.X.ToSingle(),
				Y = h3.Y.ToSingle(),
				Z = h3.Z.ToSingle()
			};
		}

		// Token: 0x060040D0 RID: 16592 RVA: 0x000AD4F0 File Offset: 0x000AB6F0
		public static explicit operator Vector3d(Vector3h h3)
		{
			return new Vector3d
			{
				X = (double)h3.X.ToSingle(),
				Y = (double)h3.Y.ToSingle(),
				Z = (double)h3.Z.ToSingle()
			};
		}

		// Token: 0x060040D1 RID: 16593 RVA: 0x000AD544 File Offset: 0x000AB744
		public Vector3h(SerializationInfo info, StreamingContext context)
		{
			this.X = (Half)info.GetValue("X", typeof(Half));
			this.Y = (Half)info.GetValue("Y", typeof(Half));
			this.Z = (Half)info.GetValue("Z", typeof(Half));
		}

		// Token: 0x060040D2 RID: 16594 RVA: 0x000AD5B4 File Offset: 0x000AB7B4
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.AddValue("X", this.X);
			info.AddValue("Y", this.Y);
			info.AddValue("Z", this.Z);
		}

		// Token: 0x060040D3 RID: 16595 RVA: 0x000AD608 File Offset: 0x000AB808
		public void FromBinaryStream(BinaryReader bin)
		{
			this.X.FromBinaryStream(bin);
			this.Y.FromBinaryStream(bin);
			this.Z.FromBinaryStream(bin);
		}

		// Token: 0x060040D4 RID: 16596 RVA: 0x000AD630 File Offset: 0x000AB830
		public void ToBinaryStream(BinaryWriter bin)
		{
			this.X.ToBinaryStream(bin);
			this.Y.ToBinaryStream(bin);
			this.Z.ToBinaryStream(bin);
		}

		// Token: 0x060040D5 RID: 16597 RVA: 0x000AD658 File Offset: 0x000AB858
		public bool Equals(Vector3h other)
		{
			return this.X.Equals(other.X) && this.Y.Equals(other.Y) && this.Z.Equals(other.Z);
		}

		// Token: 0x060040D6 RID: 16598 RVA: 0x000AD698 File Offset: 0x000AB898
		public override string ToString()
		{
			return string.Format("({0}{3} {1}{3} {2})", new object[]
			{
				this.X.ToString(),
				this.Y.ToString(),
				this.Z.ToString(),
				Vector3h.listSeparator
			});
		}

		// Token: 0x060040D7 RID: 16599 RVA: 0x000AD6FC File Offset: 0x000AB8FC
		public static byte[] GetBytes(Vector3h h)
		{
			byte[] array = new byte[Vector3h.SizeInBytes];
			byte[] bytes = Half.GetBytes(h.X);
			array[0] = bytes[0];
			array[1] = bytes[1];
			bytes = Half.GetBytes(h.Y);
			array[2] = bytes[0];
			array[3] = bytes[1];
			bytes = Half.GetBytes(h.Z);
			array[4] = bytes[0];
			array[5] = bytes[1];
			return array;
		}

		// Token: 0x060040D8 RID: 16600 RVA: 0x000AD760 File Offset: 0x000AB960
		public static Vector3h FromBytes(byte[] value, int startIndex)
		{
			return new Vector3h
			{
				X = Half.FromBytes(value, startIndex),
				Y = Half.FromBytes(value, startIndex + 2),
				Z = Half.FromBytes(value, startIndex + 4)
			};
		}

		// Token: 0x04004E1C RID: 19996
		public Half X;

		// Token: 0x04004E1D RID: 19997
		public Half Y;

		// Token: 0x04004E1E RID: 19998
		public Half Z;

		// Token: 0x04004E1F RID: 19999
		public static readonly int SizeInBytes = 6;

		// Token: 0x04004E20 RID: 20000
		private static string listSeparator = CultureInfo.CurrentCulture.TextInfo.ListSeparator;
	}
}
