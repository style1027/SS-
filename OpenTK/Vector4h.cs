using System;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace OpenTK
{
	// Token: 0x0200053B RID: 1339
	[Serializable]
	public struct Vector4h : ISerializable, IEquatable<Vector4h>
	{
		// Token: 0x060042E6 RID: 17126 RVA: 0x000B4E90 File Offset: 0x000B3090
		public Vector4h(Half value)
		{
			this.X = value;
			this.Y = value;
			this.Z = value;
			this.W = value;
		}

		// Token: 0x060042E7 RID: 17127 RVA: 0x000B4EB0 File Offset: 0x000B30B0
		public Vector4h(float value)
		{
			this.X = new Half(value);
			this.Y = new Half(value);
			this.Z = new Half(value);
			this.W = new Half(value);
		}

		// Token: 0x060042E8 RID: 17128 RVA: 0x000B4EE4 File Offset: 0x000B30E4
		public Vector4h(Half x, Half y, Half z, Half w)
		{
			this.X = x;
			this.Y = y;
			this.Z = z;
			this.W = w;
		}

		// Token: 0x060042E9 RID: 17129 RVA: 0x000B4F04 File Offset: 0x000B3104
		public Vector4h(float x, float y, float z, float w)
		{
			this.X = new Half(x);
			this.Y = new Half(y);
			this.Z = new Half(z);
			this.W = new Half(w);
		}

		// Token: 0x060042EA RID: 17130 RVA: 0x000B4F38 File Offset: 0x000B3138
		public Vector4h(float x, float y, float z, float w, bool throwOnError)
		{
			this.X = new Half(x, throwOnError);
			this.Y = new Half(y, throwOnError);
			this.Z = new Half(z, throwOnError);
			this.W = new Half(w, throwOnError);
		}

		// Token: 0x060042EB RID: 17131 RVA: 0x000B4F74 File Offset: 0x000B3174
		[CLSCompliant(false)]
		public Vector4h(Vector4 v)
		{
			this.X = new Half(v.X);
			this.Y = new Half(v.Y);
			this.Z = new Half(v.Z);
			this.W = new Half(v.W);
		}

		// Token: 0x060042EC RID: 17132 RVA: 0x000B4FCC File Offset: 0x000B31CC
		[CLSCompliant(false)]
		public Vector4h(Vector4 v, bool throwOnError)
		{
			this.X = new Half(v.X, throwOnError);
			this.Y = new Half(v.Y, throwOnError);
			this.Z = new Half(v.Z, throwOnError);
			this.W = new Half(v.W, throwOnError);
		}

		// Token: 0x060042ED RID: 17133 RVA: 0x000B5028 File Offset: 0x000B3228
		public Vector4h(ref Vector4 v)
		{
			this.X = new Half(v.X);
			this.Y = new Half(v.Y);
			this.Z = new Half(v.Z);
			this.W = new Half(v.W);
		}

		// Token: 0x060042EE RID: 17134 RVA: 0x000B507C File Offset: 0x000B327C
		public Vector4h(ref Vector4 v, bool throwOnError)
		{
			this.X = new Half(v.X, throwOnError);
			this.Y = new Half(v.Y, throwOnError);
			this.Z = new Half(v.Z, throwOnError);
			this.W = new Half(v.W, throwOnError);
		}

		// Token: 0x060042EF RID: 17135 RVA: 0x000B50D4 File Offset: 0x000B32D4
		[CLSCompliant(false)]
		public Vector4h(Vector4d v)
		{
			this.X = new Half(v.X);
			this.Y = new Half(v.Y);
			this.Z = new Half(v.Z);
			this.W = new Half(v.W);
		}

		// Token: 0x060042F0 RID: 17136 RVA: 0x000B512C File Offset: 0x000B332C
		[CLSCompliant(false)]
		public Vector4h(Vector4d v, bool throwOnError)
		{
			this.X = new Half(v.X, throwOnError);
			this.Y = new Half(v.Y, throwOnError);
			this.Z = new Half(v.Z, throwOnError);
			this.W = new Half(v.W, throwOnError);
		}

		// Token: 0x060042F1 RID: 17137 RVA: 0x000B5188 File Offset: 0x000B3388
		[CLSCompliant(false)]
		public Vector4h(ref Vector4d v)
		{
			this.X = new Half(v.X);
			this.Y = new Half(v.Y);
			this.Z = new Half(v.Z);
			this.W = new Half(v.W);
		}

		// Token: 0x060042F2 RID: 17138 RVA: 0x000B51DC File Offset: 0x000B33DC
		[CLSCompliant(false)]
		public Vector4h(ref Vector4d v, bool throwOnError)
		{
			this.X = new Half(v.X, throwOnError);
			this.Y = new Half(v.Y, throwOnError);
			this.Z = new Half(v.Z, throwOnError);
			this.W = new Half(v.W, throwOnError);
		}

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x060042F3 RID: 17139 RVA: 0x000B5234 File Offset: 0x000B3434
		// (set) Token: 0x060042F4 RID: 17140 RVA: 0x000B5248 File Offset: 0x000B3448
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

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x060042F5 RID: 17141 RVA: 0x000B5264 File Offset: 0x000B3464
		// (set) Token: 0x060042F6 RID: 17142 RVA: 0x000B5278 File Offset: 0x000B3478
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

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x060042F7 RID: 17143 RVA: 0x000B5294 File Offset: 0x000B3494
		// (set) Token: 0x060042F8 RID: 17144 RVA: 0x000B52A8 File Offset: 0x000B34A8
		[XmlIgnore]
		public Vector2h Xw
		{
			get
			{
				return new Vector2h(this.X, this.W);
			}
			set
			{
				this.X = value.X;
				this.W = value.Y;
			}
		}

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x060042F9 RID: 17145 RVA: 0x000B52C4 File Offset: 0x000B34C4
		// (set) Token: 0x060042FA RID: 17146 RVA: 0x000B52D8 File Offset: 0x000B34D8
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

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x060042FB RID: 17147 RVA: 0x000B52F4 File Offset: 0x000B34F4
		// (set) Token: 0x060042FC RID: 17148 RVA: 0x000B5308 File Offset: 0x000B3508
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

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x060042FD RID: 17149 RVA: 0x000B5324 File Offset: 0x000B3524
		// (set) Token: 0x060042FE RID: 17150 RVA: 0x000B5338 File Offset: 0x000B3538
		[XmlIgnore]
		public Vector2h Yw
		{
			get
			{
				return new Vector2h(this.Y, this.W);
			}
			set
			{
				this.Y = value.X;
				this.W = value.Y;
			}
		}

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x060042FF RID: 17151 RVA: 0x000B5354 File Offset: 0x000B3554
		// (set) Token: 0x06004300 RID: 17152 RVA: 0x000B5368 File Offset: 0x000B3568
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

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x06004301 RID: 17153 RVA: 0x000B5384 File Offset: 0x000B3584
		// (set) Token: 0x06004302 RID: 17154 RVA: 0x000B5398 File Offset: 0x000B3598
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

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x06004303 RID: 17155 RVA: 0x000B53B4 File Offset: 0x000B35B4
		// (set) Token: 0x06004304 RID: 17156 RVA: 0x000B53C8 File Offset: 0x000B35C8
		[XmlIgnore]
		public Vector2h Zw
		{
			get
			{
				return new Vector2h(this.Z, this.W);
			}
			set
			{
				this.Z = value.X;
				this.W = value.Y;
			}
		}

		// Token: 0x170003CA RID: 970
		// (get) Token: 0x06004305 RID: 17157 RVA: 0x000B53E4 File Offset: 0x000B35E4
		// (set) Token: 0x06004306 RID: 17158 RVA: 0x000B53F8 File Offset: 0x000B35F8
		[XmlIgnore]
		public Vector2h Wx
		{
			get
			{
				return new Vector2h(this.W, this.X);
			}
			set
			{
				this.W = value.X;
				this.X = value.Y;
			}
		}

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x06004307 RID: 17159 RVA: 0x000B5414 File Offset: 0x000B3614
		// (set) Token: 0x06004308 RID: 17160 RVA: 0x000B5428 File Offset: 0x000B3628
		[XmlIgnore]
		public Vector2h Wy
		{
			get
			{
				return new Vector2h(this.W, this.Y);
			}
			set
			{
				this.W = value.X;
				this.Y = value.Y;
			}
		}

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x06004309 RID: 17161 RVA: 0x000B5444 File Offset: 0x000B3644
		// (set) Token: 0x0600430A RID: 17162 RVA: 0x000B5458 File Offset: 0x000B3658
		[XmlIgnore]
		public Vector2h Wz
		{
			get
			{
				return new Vector2h(this.W, this.Z);
			}
			set
			{
				this.W = value.X;
				this.Z = value.Y;
			}
		}

		// Token: 0x170003CD RID: 973
		// (get) Token: 0x0600430B RID: 17163 RVA: 0x000B5474 File Offset: 0x000B3674
		// (set) Token: 0x0600430C RID: 17164 RVA: 0x000B5490 File Offset: 0x000B3690
		[XmlIgnore]
		public Vector3h Xyz
		{
			get
			{
				return new Vector3h(this.X, this.Y, this.Z);
			}
			set
			{
				this.X = value.X;
				this.Y = value.Y;
				this.Z = value.Z;
			}
		}

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x0600430D RID: 17165 RVA: 0x000B54BC File Offset: 0x000B36BC
		// (set) Token: 0x0600430E RID: 17166 RVA: 0x000B54D8 File Offset: 0x000B36D8
		[XmlIgnore]
		public Vector3h Xyw
		{
			get
			{
				return new Vector3h(this.X, this.Y, this.W);
			}
			set
			{
				this.X = value.X;
				this.Y = value.Y;
				this.W = value.Z;
			}
		}

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x0600430F RID: 17167 RVA: 0x000B5504 File Offset: 0x000B3704
		// (set) Token: 0x06004310 RID: 17168 RVA: 0x000B5520 File Offset: 0x000B3720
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

		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x06004311 RID: 17169 RVA: 0x000B554C File Offset: 0x000B374C
		// (set) Token: 0x06004312 RID: 17170 RVA: 0x000B5568 File Offset: 0x000B3768
		[XmlIgnore]
		public Vector3h Xzw
		{
			get
			{
				return new Vector3h(this.X, this.Z, this.W);
			}
			set
			{
				this.X = value.X;
				this.Z = value.Y;
				this.W = value.Z;
			}
		}

		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x06004313 RID: 17171 RVA: 0x000B5594 File Offset: 0x000B3794
		// (set) Token: 0x06004314 RID: 17172 RVA: 0x000B55B0 File Offset: 0x000B37B0
		[XmlIgnore]
		public Vector3h Xwy
		{
			get
			{
				return new Vector3h(this.X, this.W, this.Y);
			}
			set
			{
				this.X = value.X;
				this.W = value.Y;
				this.Y = value.Z;
			}
		}

		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x06004315 RID: 17173 RVA: 0x000B55DC File Offset: 0x000B37DC
		// (set) Token: 0x06004316 RID: 17174 RVA: 0x000B55F8 File Offset: 0x000B37F8
		[XmlIgnore]
		public Vector3h Xwz
		{
			get
			{
				return new Vector3h(this.X, this.W, this.Z);
			}
			set
			{
				this.X = value.X;
				this.W = value.Y;
				this.Z = value.Z;
			}
		}

		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x06004317 RID: 17175 RVA: 0x000B5624 File Offset: 0x000B3824
		// (set) Token: 0x06004318 RID: 17176 RVA: 0x000B5640 File Offset: 0x000B3840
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

		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x06004319 RID: 17177 RVA: 0x000B566C File Offset: 0x000B386C
		// (set) Token: 0x0600431A RID: 17178 RVA: 0x000B5688 File Offset: 0x000B3888
		[XmlIgnore]
		public Vector3h Yxw
		{
			get
			{
				return new Vector3h(this.Y, this.X, this.W);
			}
			set
			{
				this.Y = value.X;
				this.X = value.Y;
				this.W = value.Z;
			}
		}

		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x0600431B RID: 17179 RVA: 0x000B56B4 File Offset: 0x000B38B4
		// (set) Token: 0x0600431C RID: 17180 RVA: 0x000B56D0 File Offset: 0x000B38D0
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

		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x0600431D RID: 17181 RVA: 0x000B56FC File Offset: 0x000B38FC
		// (set) Token: 0x0600431E RID: 17182 RVA: 0x000B5718 File Offset: 0x000B3918
		[XmlIgnore]
		public Vector3h Yzw
		{
			get
			{
				return new Vector3h(this.Y, this.Z, this.W);
			}
			set
			{
				this.Y = value.X;
				this.Z = value.Y;
				this.W = value.Z;
			}
		}

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x0600431F RID: 17183 RVA: 0x000B5744 File Offset: 0x000B3944
		// (set) Token: 0x06004320 RID: 17184 RVA: 0x000B5760 File Offset: 0x000B3960
		[XmlIgnore]
		public Vector3h Ywx
		{
			get
			{
				return new Vector3h(this.Y, this.W, this.X);
			}
			set
			{
				this.Y = value.X;
				this.W = value.Y;
				this.X = value.Z;
			}
		}

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x06004321 RID: 17185 RVA: 0x000B578C File Offset: 0x000B398C
		// (set) Token: 0x06004322 RID: 17186 RVA: 0x000B57A8 File Offset: 0x000B39A8
		[XmlIgnore]
		public Vector3h Ywz
		{
			get
			{
				return new Vector3h(this.Y, this.W, this.Z);
			}
			set
			{
				this.Y = value.X;
				this.W = value.Y;
				this.Z = value.Z;
			}
		}

		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x06004323 RID: 17187 RVA: 0x000B57D4 File Offset: 0x000B39D4
		// (set) Token: 0x06004324 RID: 17188 RVA: 0x000B57F0 File Offset: 0x000B39F0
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

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x06004325 RID: 17189 RVA: 0x000B581C File Offset: 0x000B3A1C
		// (set) Token: 0x06004326 RID: 17190 RVA: 0x000B5838 File Offset: 0x000B3A38
		[XmlIgnore]
		public Vector3h Zxw
		{
			get
			{
				return new Vector3h(this.Z, this.X, this.W);
			}
			set
			{
				this.Z = value.X;
				this.X = value.Y;
				this.W = value.Z;
			}
		}

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x06004327 RID: 17191 RVA: 0x000B5864 File Offset: 0x000B3A64
		// (set) Token: 0x06004328 RID: 17192 RVA: 0x000B5880 File Offset: 0x000B3A80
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

		// Token: 0x170003DC RID: 988
		// (get) Token: 0x06004329 RID: 17193 RVA: 0x000B58AC File Offset: 0x000B3AAC
		// (set) Token: 0x0600432A RID: 17194 RVA: 0x000B58C8 File Offset: 0x000B3AC8
		[XmlIgnore]
		public Vector3h Zyw
		{
			get
			{
				return new Vector3h(this.Z, this.Y, this.W);
			}
			set
			{
				this.Z = value.X;
				this.Y = value.Y;
				this.W = value.Z;
			}
		}

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x0600432B RID: 17195 RVA: 0x000B58F4 File Offset: 0x000B3AF4
		// (set) Token: 0x0600432C RID: 17196 RVA: 0x000B5910 File Offset: 0x000B3B10
		[XmlIgnore]
		public Vector3h Zwx
		{
			get
			{
				return new Vector3h(this.Z, this.W, this.X);
			}
			set
			{
				this.Z = value.X;
				this.W = value.Y;
				this.X = value.Z;
			}
		}

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x0600432D RID: 17197 RVA: 0x000B593C File Offset: 0x000B3B3C
		// (set) Token: 0x0600432E RID: 17198 RVA: 0x000B5958 File Offset: 0x000B3B58
		[XmlIgnore]
		public Vector3h Zwy
		{
			get
			{
				return new Vector3h(this.Z, this.W, this.Y);
			}
			set
			{
				this.Z = value.X;
				this.W = value.Y;
				this.Y = value.Z;
			}
		}

		// Token: 0x170003DF RID: 991
		// (get) Token: 0x0600432F RID: 17199 RVA: 0x000B5984 File Offset: 0x000B3B84
		// (set) Token: 0x06004330 RID: 17200 RVA: 0x000B59A0 File Offset: 0x000B3BA0
		[XmlIgnore]
		public Vector3h Wxy
		{
			get
			{
				return new Vector3h(this.W, this.X, this.Y);
			}
			set
			{
				this.W = value.X;
				this.X = value.Y;
				this.Y = value.Z;
			}
		}

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x06004331 RID: 17201 RVA: 0x000B59CC File Offset: 0x000B3BCC
		// (set) Token: 0x06004332 RID: 17202 RVA: 0x000B59E8 File Offset: 0x000B3BE8
		[XmlIgnore]
		public Vector3h Wxz
		{
			get
			{
				return new Vector3h(this.W, this.X, this.Z);
			}
			set
			{
				this.W = value.X;
				this.X = value.Y;
				this.Z = value.Z;
			}
		}

		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x06004333 RID: 17203 RVA: 0x000B5A14 File Offset: 0x000B3C14
		// (set) Token: 0x06004334 RID: 17204 RVA: 0x000B5A30 File Offset: 0x000B3C30
		[XmlIgnore]
		public Vector3h Wyx
		{
			get
			{
				return new Vector3h(this.W, this.Y, this.X);
			}
			set
			{
				this.W = value.X;
				this.Y = value.Y;
				this.X = value.Z;
			}
		}

		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x06004335 RID: 17205 RVA: 0x000B5A5C File Offset: 0x000B3C5C
		// (set) Token: 0x06004336 RID: 17206 RVA: 0x000B5A78 File Offset: 0x000B3C78
		[XmlIgnore]
		public Vector3h Wyz
		{
			get
			{
				return new Vector3h(this.W, this.Y, this.Z);
			}
			set
			{
				this.W = value.X;
				this.Y = value.Y;
				this.Z = value.Z;
			}
		}

		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x06004337 RID: 17207 RVA: 0x000B5AA4 File Offset: 0x000B3CA4
		// (set) Token: 0x06004338 RID: 17208 RVA: 0x000B5AC0 File Offset: 0x000B3CC0
		[XmlIgnore]
		public Vector3h Wzx
		{
			get
			{
				return new Vector3h(this.W, this.Z, this.X);
			}
			set
			{
				this.W = value.X;
				this.Z = value.Y;
				this.X = value.Z;
			}
		}

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x06004339 RID: 17209 RVA: 0x000B5AEC File Offset: 0x000B3CEC
		// (set) Token: 0x0600433A RID: 17210 RVA: 0x000B5B08 File Offset: 0x000B3D08
		[XmlIgnore]
		public Vector3h Wzy
		{
			get
			{
				return new Vector3h(this.W, this.Z, this.Y);
			}
			set
			{
				this.W = value.X;
				this.Z = value.Y;
				this.Y = value.Z;
			}
		}

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x0600433B RID: 17211 RVA: 0x000B5B34 File Offset: 0x000B3D34
		// (set) Token: 0x0600433C RID: 17212 RVA: 0x000B5B54 File Offset: 0x000B3D54
		[XmlIgnore]
		public Vector4h Xywz
		{
			get
			{
				return new Vector4h(this.X, this.Y, this.W, this.Z);
			}
			set
			{
				this.X = value.X;
				this.Y = value.Y;
				this.W = value.Z;
				this.Z = value.W;
			}
		}

		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x0600433D RID: 17213 RVA: 0x000B5B8C File Offset: 0x000B3D8C
		// (set) Token: 0x0600433E RID: 17214 RVA: 0x000B5BAC File Offset: 0x000B3DAC
		[XmlIgnore]
		public Vector4h Xzyw
		{
			get
			{
				return new Vector4h(this.X, this.Z, this.Y, this.W);
			}
			set
			{
				this.X = value.X;
				this.Z = value.Y;
				this.Y = value.Z;
				this.W = value.W;
			}
		}

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x0600433F RID: 17215 RVA: 0x000B5BE4 File Offset: 0x000B3DE4
		// (set) Token: 0x06004340 RID: 17216 RVA: 0x000B5C04 File Offset: 0x000B3E04
		[XmlIgnore]
		public Vector4h Xzwy
		{
			get
			{
				return new Vector4h(this.X, this.Z, this.W, this.Y);
			}
			set
			{
				this.X = value.X;
				this.Z = value.Y;
				this.W = value.Z;
				this.Y = value.W;
			}
		}

		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x06004341 RID: 17217 RVA: 0x000B5C3C File Offset: 0x000B3E3C
		// (set) Token: 0x06004342 RID: 17218 RVA: 0x000B5C5C File Offset: 0x000B3E5C
		[XmlIgnore]
		public Vector4h Xwyz
		{
			get
			{
				return new Vector4h(this.X, this.W, this.Y, this.Z);
			}
			set
			{
				this.X = value.X;
				this.W = value.Y;
				this.Y = value.Z;
				this.Z = value.W;
			}
		}

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x06004343 RID: 17219 RVA: 0x000B5C94 File Offset: 0x000B3E94
		// (set) Token: 0x06004344 RID: 17220 RVA: 0x000B5CB4 File Offset: 0x000B3EB4
		[XmlIgnore]
		public Vector4h Xwzy
		{
			get
			{
				return new Vector4h(this.X, this.W, this.Z, this.Y);
			}
			set
			{
				this.X = value.X;
				this.W = value.Y;
				this.Z = value.Z;
				this.Y = value.W;
			}
		}

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x06004345 RID: 17221 RVA: 0x000B5CEC File Offset: 0x000B3EEC
		// (set) Token: 0x06004346 RID: 17222 RVA: 0x000B5D0C File Offset: 0x000B3F0C
		[XmlIgnore]
		public Vector4h Yxzw
		{
			get
			{
				return new Vector4h(this.Y, this.X, this.Z, this.W);
			}
			set
			{
				this.Y = value.X;
				this.X = value.Y;
				this.Z = value.Z;
				this.W = value.W;
			}
		}

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x06004347 RID: 17223 RVA: 0x000B5D44 File Offset: 0x000B3F44
		// (set) Token: 0x06004348 RID: 17224 RVA: 0x000B5D64 File Offset: 0x000B3F64
		[XmlIgnore]
		public Vector4h Yxwz
		{
			get
			{
				return new Vector4h(this.Y, this.X, this.W, this.Z);
			}
			set
			{
				this.Y = value.X;
				this.X = value.Y;
				this.W = value.Z;
				this.Z = value.W;
			}
		}

		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x06004349 RID: 17225 RVA: 0x000B5D9C File Offset: 0x000B3F9C
		// (set) Token: 0x0600434A RID: 17226 RVA: 0x000B5DBC File Offset: 0x000B3FBC
		[XmlIgnore]
		public Vector4h Yyzw
		{
			get
			{
				return new Vector4h(this.Y, this.Y, this.Z, this.W);
			}
			set
			{
				this.X = value.X;
				this.Y = value.Y;
				this.Z = value.Z;
				this.W = value.W;
			}
		}

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x0600434B RID: 17227 RVA: 0x000B5DF4 File Offset: 0x000B3FF4
		// (set) Token: 0x0600434C RID: 17228 RVA: 0x000B5E14 File Offset: 0x000B4014
		[XmlIgnore]
		public Vector4h Yywz
		{
			get
			{
				return new Vector4h(this.Y, this.Y, this.W, this.Z);
			}
			set
			{
				this.X = value.X;
				this.Y = value.Y;
				this.W = value.Z;
				this.Z = value.W;
			}
		}

		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x0600434D RID: 17229 RVA: 0x000B5E4C File Offset: 0x000B404C
		// (set) Token: 0x0600434E RID: 17230 RVA: 0x000B5E6C File Offset: 0x000B406C
		[XmlIgnore]
		public Vector4h Yzxw
		{
			get
			{
				return new Vector4h(this.Y, this.Z, this.X, this.W);
			}
			set
			{
				this.Y = value.X;
				this.Z = value.Y;
				this.X = value.Z;
				this.W = value.W;
			}
		}

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x0600434F RID: 17231 RVA: 0x000B5EA4 File Offset: 0x000B40A4
		// (set) Token: 0x06004350 RID: 17232 RVA: 0x000B5EC4 File Offset: 0x000B40C4
		[XmlIgnore]
		public Vector4h Yzwx
		{
			get
			{
				return new Vector4h(this.Y, this.Z, this.W, this.X);
			}
			set
			{
				this.Y = value.X;
				this.Z = value.Y;
				this.W = value.Z;
				this.X = value.W;
			}
		}

		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x06004351 RID: 17233 RVA: 0x000B5EFC File Offset: 0x000B40FC
		// (set) Token: 0x06004352 RID: 17234 RVA: 0x000B5F1C File Offset: 0x000B411C
		[XmlIgnore]
		public Vector4h Ywxz
		{
			get
			{
				return new Vector4h(this.Y, this.W, this.X, this.Z);
			}
			set
			{
				this.Y = value.X;
				this.W = value.Y;
				this.X = value.Z;
				this.Z = value.W;
			}
		}

		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x06004353 RID: 17235 RVA: 0x000B5F54 File Offset: 0x000B4154
		// (set) Token: 0x06004354 RID: 17236 RVA: 0x000B5F74 File Offset: 0x000B4174
		[XmlIgnore]
		public Vector4h Ywzx
		{
			get
			{
				return new Vector4h(this.Y, this.W, this.Z, this.X);
			}
			set
			{
				this.Y = value.X;
				this.W = value.Y;
				this.Z = value.Z;
				this.X = value.W;
			}
		}

		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x06004355 RID: 17237 RVA: 0x000B5FAC File Offset: 0x000B41AC
		// (set) Token: 0x06004356 RID: 17238 RVA: 0x000B5FCC File Offset: 0x000B41CC
		[XmlIgnore]
		public Vector4h Zxyw
		{
			get
			{
				return new Vector4h(this.Z, this.X, this.Y, this.W);
			}
			set
			{
				this.Z = value.X;
				this.X = value.Y;
				this.Y = value.Z;
				this.W = value.W;
			}
		}

		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x06004357 RID: 17239 RVA: 0x000B6004 File Offset: 0x000B4204
		// (set) Token: 0x06004358 RID: 17240 RVA: 0x000B6024 File Offset: 0x000B4224
		[XmlIgnore]
		public Vector4h Zxwy
		{
			get
			{
				return new Vector4h(this.Z, this.X, this.W, this.Y);
			}
			set
			{
				this.Z = value.X;
				this.X = value.Y;
				this.W = value.Z;
				this.Y = value.W;
			}
		}

		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x06004359 RID: 17241 RVA: 0x000B605C File Offset: 0x000B425C
		// (set) Token: 0x0600435A RID: 17242 RVA: 0x000B607C File Offset: 0x000B427C
		[XmlIgnore]
		public Vector4h Zyxw
		{
			get
			{
				return new Vector4h(this.Z, this.Y, this.X, this.W);
			}
			set
			{
				this.Z = value.X;
				this.Y = value.Y;
				this.X = value.Z;
				this.W = value.W;
			}
		}

		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x0600435B RID: 17243 RVA: 0x000B60B4 File Offset: 0x000B42B4
		// (set) Token: 0x0600435C RID: 17244 RVA: 0x000B60D4 File Offset: 0x000B42D4
		[XmlIgnore]
		public Vector4h Zywx
		{
			get
			{
				return new Vector4h(this.Z, this.Y, this.W, this.X);
			}
			set
			{
				this.Z = value.X;
				this.Y = value.Y;
				this.W = value.Z;
				this.X = value.W;
			}
		}

		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x0600435D RID: 17245 RVA: 0x000B610C File Offset: 0x000B430C
		// (set) Token: 0x0600435E RID: 17246 RVA: 0x000B612C File Offset: 0x000B432C
		[XmlIgnore]
		public Vector4h Zwxy
		{
			get
			{
				return new Vector4h(this.Z, this.W, this.X, this.Y);
			}
			set
			{
				this.Z = value.X;
				this.W = value.Y;
				this.X = value.Z;
				this.Y = value.W;
			}
		}

		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x0600435F RID: 17247 RVA: 0x000B6164 File Offset: 0x000B4364
		// (set) Token: 0x06004360 RID: 17248 RVA: 0x000B6184 File Offset: 0x000B4384
		[XmlIgnore]
		public Vector4h Zwyx
		{
			get
			{
				return new Vector4h(this.Z, this.W, this.Y, this.X);
			}
			set
			{
				this.Z = value.X;
				this.W = value.Y;
				this.Y = value.Z;
				this.X = value.W;
			}
		}

		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x06004361 RID: 17249 RVA: 0x000B61BC File Offset: 0x000B43BC
		// (set) Token: 0x06004362 RID: 17250 RVA: 0x000B61DC File Offset: 0x000B43DC
		[XmlIgnore]
		public Vector4h Zwzy
		{
			get
			{
				return new Vector4h(this.Z, this.W, this.Z, this.Y);
			}
			set
			{
				this.X = value.X;
				this.W = value.Y;
				this.Z = value.Z;
				this.Y = value.W;
			}
		}

		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x06004363 RID: 17251 RVA: 0x000B6214 File Offset: 0x000B4414
		// (set) Token: 0x06004364 RID: 17252 RVA: 0x000B6234 File Offset: 0x000B4434
		[XmlIgnore]
		public Vector4h Wxyz
		{
			get
			{
				return new Vector4h(this.W, this.X, this.Y, this.Z);
			}
			set
			{
				this.W = value.X;
				this.X = value.Y;
				this.Y = value.Z;
				this.Z = value.W;
			}
		}

		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x06004365 RID: 17253 RVA: 0x000B626C File Offset: 0x000B446C
		// (set) Token: 0x06004366 RID: 17254 RVA: 0x000B628C File Offset: 0x000B448C
		[XmlIgnore]
		public Vector4h Wxzy
		{
			get
			{
				return new Vector4h(this.W, this.X, this.Z, this.Y);
			}
			set
			{
				this.W = value.X;
				this.X = value.Y;
				this.Z = value.Z;
				this.Y = value.W;
			}
		}

		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x06004367 RID: 17255 RVA: 0x000B62C4 File Offset: 0x000B44C4
		// (set) Token: 0x06004368 RID: 17256 RVA: 0x000B62E4 File Offset: 0x000B44E4
		[XmlIgnore]
		public Vector4h Wyxz
		{
			get
			{
				return new Vector4h(this.W, this.Y, this.X, this.Z);
			}
			set
			{
				this.W = value.X;
				this.Y = value.Y;
				this.X = value.Z;
				this.Z = value.W;
			}
		}

		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x06004369 RID: 17257 RVA: 0x000B631C File Offset: 0x000B451C
		// (set) Token: 0x0600436A RID: 17258 RVA: 0x000B633C File Offset: 0x000B453C
		[XmlIgnore]
		public Vector4h Wyzx
		{
			get
			{
				return new Vector4h(this.W, this.Y, this.Z, this.X);
			}
			set
			{
				this.W = value.X;
				this.Y = value.Y;
				this.Z = value.Z;
				this.X = value.W;
			}
		}

		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x0600436B RID: 17259 RVA: 0x000B6374 File Offset: 0x000B4574
		// (set) Token: 0x0600436C RID: 17260 RVA: 0x000B6394 File Offset: 0x000B4594
		[XmlIgnore]
		public Vector4h Wzxy
		{
			get
			{
				return new Vector4h(this.W, this.Z, this.X, this.Y);
			}
			set
			{
				this.W = value.X;
				this.Z = value.Y;
				this.X = value.Z;
				this.Y = value.W;
			}
		}

		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x0600436D RID: 17261 RVA: 0x000B63CC File Offset: 0x000B45CC
		// (set) Token: 0x0600436E RID: 17262 RVA: 0x000B63EC File Offset: 0x000B45EC
		[XmlIgnore]
		public Vector4h Wzyx
		{
			get
			{
				return new Vector4h(this.W, this.Z, this.Y, this.X);
			}
			set
			{
				this.W = value.X;
				this.Z = value.Y;
				this.Y = value.Z;
				this.X = value.W;
			}
		}

		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x0600436F RID: 17263 RVA: 0x000B6424 File Offset: 0x000B4624
		// (set) Token: 0x06004370 RID: 17264 RVA: 0x000B6444 File Offset: 0x000B4644
		[XmlIgnore]
		public Vector4h Wzyw
		{
			get
			{
				return new Vector4h(this.W, this.Z, this.Y, this.W);
			}
			set
			{
				this.X = value.X;
				this.Z = value.Y;
				this.Y = value.Z;
				this.W = value.W;
			}
		}

		// Token: 0x06004371 RID: 17265 RVA: 0x000B647C File Offset: 0x000B467C
		public Vector4 ToVector4()
		{
			return new Vector4(this.X, this.Y, this.Z, this.W);
		}

		// Token: 0x06004372 RID: 17266 RVA: 0x000B64B4 File Offset: 0x000B46B4
		public Vector4d ToVector4d()
		{
			return new Vector4d(this.X, this.Y, this.Z, this.W);
		}

		// Token: 0x06004373 RID: 17267 RVA: 0x000B64EC File Offset: 0x000B46EC
		public static explicit operator Vector4h(Vector4 v4f)
		{
			return new Vector4h(v4f);
		}

		// Token: 0x06004374 RID: 17268 RVA: 0x000B64F4 File Offset: 0x000B46F4
		public static explicit operator Vector4h(Vector4d v4d)
		{
			return new Vector4h(v4d);
		}

		// Token: 0x06004375 RID: 17269 RVA: 0x000B64FC File Offset: 0x000B46FC
		public static explicit operator Vector4(Vector4h h4)
		{
			return new Vector4
			{
				X = h4.X.ToSingle(),
				Y = h4.Y.ToSingle(),
				Z = h4.Z.ToSingle(),
				W = h4.W.ToSingle()
			};
		}

		// Token: 0x06004376 RID: 17270 RVA: 0x000B6560 File Offset: 0x000B4760
		public static explicit operator Vector4d(Vector4h h4)
		{
			return new Vector4d
			{
				X = (double)h4.X.ToSingle(),
				Y = (double)h4.Y.ToSingle(),
				Z = (double)h4.Z.ToSingle(),
				W = (double)h4.W.ToSingle()
			};
		}

		// Token: 0x06004377 RID: 17271 RVA: 0x000B65C8 File Offset: 0x000B47C8
		public Vector4h(SerializationInfo info, StreamingContext context)
		{
			this.X = (Half)info.GetValue("X", typeof(Half));
			this.Y = (Half)info.GetValue("Y", typeof(Half));
			this.Z = (Half)info.GetValue("Z", typeof(Half));
			this.W = (Half)info.GetValue("W", typeof(Half));
		}

		// Token: 0x06004378 RID: 17272 RVA: 0x000B6658 File Offset: 0x000B4858
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.AddValue("X", this.X);
			info.AddValue("Y", this.Y);
			info.AddValue("Z", this.Z);
			info.AddValue("W", this.W);
		}

		// Token: 0x06004379 RID: 17273 RVA: 0x000B66C4 File Offset: 0x000B48C4
		public void FromBinaryStream(BinaryReader bin)
		{
			this.X.FromBinaryStream(bin);
			this.Y.FromBinaryStream(bin);
			this.Z.FromBinaryStream(bin);
			this.W.FromBinaryStream(bin);
		}

		// Token: 0x0600437A RID: 17274 RVA: 0x000B66F8 File Offset: 0x000B48F8
		public void ToBinaryStream(BinaryWriter bin)
		{
			this.X.ToBinaryStream(bin);
			this.Y.ToBinaryStream(bin);
			this.Z.ToBinaryStream(bin);
			this.W.ToBinaryStream(bin);
		}

		// Token: 0x0600437B RID: 17275 RVA: 0x000B672C File Offset: 0x000B492C
		public bool Equals(Vector4h other)
		{
			return this.X.Equals(other.X) && this.Y.Equals(other.Y) && this.Z.Equals(other.Z) && this.W.Equals(other.W);
		}

		// Token: 0x0600437C RID: 17276 RVA: 0x000B678C File Offset: 0x000B498C
		public override string ToString()
		{
			return string.Format("({0}{4} {1}{4} {2}{4} {3})", new object[]
			{
				this.X.ToString(),
				this.Y.ToString(),
				this.Z.ToString(),
				this.W.ToString(),
				Vector4h.listSeparator
			});
		}

		// Token: 0x0600437D RID: 17277 RVA: 0x000B6804 File Offset: 0x000B4A04
		public static byte[] GetBytes(Vector4h h)
		{
			byte[] array = new byte[Vector4h.SizeInBytes];
			byte[] bytes = Half.GetBytes(h.X);
			array[0] = bytes[0];
			array[1] = bytes[1];
			bytes = Half.GetBytes(h.Y);
			array[2] = bytes[0];
			array[3] = bytes[1];
			bytes = Half.GetBytes(h.Z);
			array[4] = bytes[0];
			array[5] = bytes[1];
			bytes = Half.GetBytes(h.W);
			array[6] = bytes[0];
			array[7] = bytes[1];
			return array;
		}

		// Token: 0x0600437E RID: 17278 RVA: 0x000B6884 File Offset: 0x000B4A84
		public static Vector4h FromBytes(byte[] value, int startIndex)
		{
			return new Vector4h
			{
				X = Half.FromBytes(value, startIndex),
				Y = Half.FromBytes(value, startIndex + 2),
				Z = Half.FromBytes(value, startIndex + 4),
				W = Half.FromBytes(value, startIndex + 6)
			};
		}

		// Token: 0x04004E57 RID: 20055
		public Half X;

		// Token: 0x04004E58 RID: 20056
		public Half Y;

		// Token: 0x04004E59 RID: 20057
		public Half Z;

		// Token: 0x04004E5A RID: 20058
		public Half W;

		// Token: 0x04004E5B RID: 20059
		public static readonly int SizeInBytes = 8;

		// Token: 0x04004E5C RID: 20060
		private static string listSeparator = CultureInfo.CurrentCulture.TextInfo.ListSeparator;
	}
}
