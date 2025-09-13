using System;
using System.Runtime.CompilerServices;

namespace Engine
{
	// Token: 0x02000087 RID: 135
	public struct Color : IEquatable<Color>
	{
		// Token: 0x06000517 RID: 1303 RVA: 0x0001D710 File Offset: 0x0001B910
		public static Color LerpNotSaturated(Color c1, Color c2, float f)
		{
			return new Color((byte)MathUtils.Lerp((float)c1.R, (float)c2.R, f), (byte)MathUtils.Lerp((float)c1.G, (float)c2.G, f), (byte)MathUtils.Lerp((float)c1.B, (float)c2.B, f), (byte)MathUtils.Lerp((float)c1.A, (float)c2.A, f));
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000518 RID: 1304 RVA: 0x0001D784 File Offset: 0x0001B984
		// (set) Token: 0x06000519 RID: 1305 RVA: 0x0001D79D File Offset: 0x0001B99D
		public byte R
		{
			get
			{
				return (byte)this.PackedValue;
			}
			set
			{
				this.PackedValue = ((this.PackedValue & 4294967040U) | (uint)value);
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x0600051A RID: 1306 RVA: 0x0001D7B4 File Offset: 0x0001B9B4
		// (set) Token: 0x0600051B RID: 1307 RVA: 0x0001D7CF File Offset: 0x0001B9CF
		public byte G
		{
			get
			{
				return (byte)(this.PackedValue >> 8);
			}
			set
			{
				this.PackedValue = ((this.PackedValue & 4294902015U) | (uint)((uint)value << 8));
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x0600051C RID: 1308 RVA: 0x0001D7E8 File Offset: 0x0001B9E8
		// (set) Token: 0x0600051D RID: 1309 RVA: 0x0001D804 File Offset: 0x0001BA04
		public byte B
		{
			get
			{
				return (byte)(this.PackedValue >> 16);
			}
			set
			{
				this.PackedValue = ((this.PackedValue & 4278255615U) | (uint)((uint)value << 16));
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x0600051E RID: 1310 RVA: 0x0001D820 File Offset: 0x0001BA20
		// (set) Token: 0x0600051F RID: 1311 RVA: 0x0001D83C File Offset: 0x0001BA3C
		public byte A
		{
			get
			{
				return (byte)(this.PackedValue >> 24);
			}
			set
			{
				this.PackedValue = ((this.PackedValue & 16777215U) | (uint)((uint)value << 24));
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000520 RID: 1312 RVA: 0x0001D858 File Offset: 0x0001BA58
		// (set) Token: 0x06000521 RID: 1313 RVA: 0x0001D87B File Offset: 0x0001BA7B
		public Color RGB
		{
			get
			{
				return new Color(this.PackedValue | 4278190080U);
			}
			set
			{
				this.PackedValue = ((this.PackedValue & 4278190080U) | (value.PackedValue & 16777215U));
			}
		}

		// Token: 0x06000522 RID: 1314 RVA: 0x0001D89D File Offset: 0x0001BA9D
		public Color(uint packedValue)
		{
			this.PackedValue = packedValue;
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x0001D8A7 File Offset: 0x0001BAA7
		public Color(byte r, byte g, byte b)
		{
			this.PackedValue = (uint)(-16777216 | (int)b << 16 | (int)g << 8 | (int)r);
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x0001D8C0 File Offset: 0x0001BAC0
		public Color(byte r, byte g, byte b, byte a)
		{
			this.PackedValue = (uint)((int)a << 24 | (int)b << 16 | (int)g << 8 | (int)r);
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x0001D8DC File Offset: 0x0001BADC
		public Color(int r, int g, int b, int a)
		{
			this = new Color((byte)MathUtils.Clamp(r, 0, 255), (byte)MathUtils.Clamp(g, 0, 255), (byte)MathUtils.Clamp(b, 0, 255), (byte)MathUtils.Clamp(a, 0, 255));
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x0001D92A File Offset: 0x0001BB2A
		public Color(int r, int g, int b)
		{
			this = new Color(r, g, b, 255);
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x0001D940 File Offset: 0x0001BB40
		public Color(float r, float g, float b, float a)
		{
			this = new Color((byte)(MathUtils.Saturate(r) * 255f), (byte)(MathUtils.Saturate(g) * 255f), (byte)(MathUtils.Saturate(b) * 255f), (byte)(MathUtils.Saturate(a) * 255f));
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x0001D98E File Offset: 0x0001BB8E
		public Color(float r, float g, float b)
		{
			this = new Color((byte)(MathUtils.Saturate(r) * 255f), (byte)(MathUtils.Saturate(g) * 255f), (byte)(MathUtils.Saturate(b) * 255f), byte.MaxValue);
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x0001D9C8 File Offset: 0x0001BBC8
		public Color(Color rgb, byte a)
		{
			this.PackedValue = rgb.PackedValue;
			this.A = a;
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x0001D9DF File Offset: 0x0001BBDF
		public Color(Color rgb, int a)
		{
			this = new Color(rgb, (byte)MathUtils.Clamp(a, 0, 255));
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x0001D9FB File Offset: 0x0001BBFB
		public Color(Color rgb, float a)
		{
			this = new Color(rgb, (byte)(MathUtils.Saturate(a) * 255f));
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x0001DA17 File Offset: 0x0001BC17
		public Color(Vector4 rgba)
		{
			this = new Color(rgba.X, rgba.Y, rgba.Z, rgba.W);
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x0001DA3D File Offset: 0x0001BC3D
		public Color(Vector3 rgb)
		{
			this = new Color(rgb.X, rgb.Y, rgb.Z);
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x0001DA60 File Offset: 0x0001BC60
		public static implicit operator Color([TupleElementNames(new string[]
		{
			"R",
			"G",
			"B"
		})] ValueTuple<byte, byte, byte> v)
		{
			return new Color(v.Item1, v.Item2, v.Item3);
		}

		// Token: 0x0600052F RID: 1327 RVA: 0x0001DA8C File Offset: 0x0001BC8C
		public static implicit operator Color([TupleElementNames(new string[]
		{
			"R",
			"G",
			"B",
			"A"
		})] ValueTuple<byte, byte, byte, byte> v)
		{
			return new Color(v.Item1, v.Item2, v.Item3, v.Item4);
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x0001DABC File Offset: 0x0001BCBC
		public static implicit operator Color([TupleElementNames(new string[]
		{
			"R",
			"G",
			"B"
		})] ValueTuple<int, int, int> v)
		{
			return new Color(v.Item1, v.Item2, v.Item3);
		}

		// Token: 0x06000531 RID: 1329 RVA: 0x0001DAE8 File Offset: 0x0001BCE8
		public static implicit operator Color([TupleElementNames(new string[]
		{
			"R",
			"G",
			"B",
			"A"
		})] ValueTuple<int, int, int, int> v)
		{
			return new Color(v.Item1, v.Item2, v.Item3, v.Item4);
		}

		// Token: 0x06000532 RID: 1330 RVA: 0x0001DB18 File Offset: 0x0001BD18
		public static implicit operator Color([TupleElementNames(new string[]
		{
			"R",
			"G",
			"B"
		})] ValueTuple<float, float, float> v)
		{
			return new Color(v.Item1, v.Item2, v.Item3);
		}

		// Token: 0x06000533 RID: 1331 RVA: 0x0001DB44 File Offset: 0x0001BD44
		public static implicit operator Color([TupleElementNames(new string[]
		{
			"R",
			"G",
			"B",
			"A"
		})] ValueTuple<float, float, float, float> v)
		{
			return new Color(v.Item1, v.Item2, v.Item3, v.Item4);
		}

		// Token: 0x06000534 RID: 1332 RVA: 0x0001DB74 File Offset: 0x0001BD74
		public override int GetHashCode()
		{
			return (int)this.PackedValue;
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x0001DB8C File Offset: 0x0001BD8C
		public override bool Equals(object obj)
		{
			bool flag = !(obj is Color);
			return !flag && this.Equals((Color)obj);
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x0001DBC0 File Offset: 0x0001BDC0
		public override string ToString()
		{
			return string.Format("{0},{1},{2},{3}", new object[]
			{
				this.R,
				this.G,
				this.B,
				this.A
			});
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x0001DC1C File Offset: 0x0001BE1C
		public bool Equals(Color other)
		{
			return this.PackedValue == other.PackedValue;
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x0001DC3C File Offset: 0x0001BE3C
		public static Color Lerp(Color c1, Color c2, float f)
		{
			return new Color((int)MathUtils.Lerp((float)c1.R, (float)c2.R, f), (int)MathUtils.Lerp((float)c1.G, (float)c2.G, f), (int)MathUtils.Lerp((float)c1.B, (float)c2.B, f), (int)MathUtils.Lerp((float)c1.A, (float)c2.A, f));
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x0001DCB0 File Offset: 0x0001BEB0
		public static Color PremultiplyAlpha(Color c)
		{
			return new Color((byte)((float)(c.R * c.A) / 255f), (byte)((float)(c.G * c.A) / 255f), (byte)((float)(c.B * c.A) / 255f), c.A);
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x0001DD14 File Offset: 0x0001BF14
		public static Color MultiplyAlphaOnly(Color c, float s)
		{
			return new Color(c.R, c.G, c.B, (byte)MathUtils.Clamp((float)c.A * s, 0f, 255f));
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x0001DD5C File Offset: 0x0001BF5C
		public static Color MultiplyAlphaOnlyNotSaturated(Color c, float s)
		{
			return new Color(c.R, c.G, c.B, (byte)((float)c.A * s));
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x0001DD94 File Offset: 0x0001BF94
		public static Vector4 PremultiplyAlpha(Vector4 c)
		{
			return new Vector4(c.X * c.W, c.Y * c.W, c.Z * c.W, c.W);
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x0001DDD8 File Offset: 0x0001BFD8
		public static Color MultiplyColorOnly(Color c, float s)
		{
			return new Color((byte)MathUtils.Clamp((float)c.R * s, 0f, 255f), (byte)MathUtils.Clamp((float)c.G * s, 0f, 255f), (byte)MathUtils.Clamp((float)c.B * s, 0f, 255f), c.A);
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x0001DE44 File Offset: 0x0001C044
		public static Color MultiplyColorOnlyNotSaturated(Color c, float s)
		{
			return new Color((byte)((float)c.R * s), (byte)((float)c.G * s), (byte)((float)c.B * s), c.A);
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x0001DE84 File Offset: 0x0001C084
		public static Color MultiplyColorOnlyNotSaturated(Color c, Vector3 s)
		{
			return new Color((byte)((float)c.R * s.X), (byte)((float)c.G * s.Y), (byte)((float)c.B * s.Z), c.A);
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x0001DED4 File Offset: 0x0001C0D4
		public static Color MultiplyNotSaturated(Color c, float s)
		{
			return new Color((byte)((float)c.R * s), (byte)((float)c.G * s), (byte)((float)c.B * s), (byte)((float)c.A * s));
		}

		// Token: 0x06000541 RID: 1345 RVA: 0x0001DF18 File Offset: 0x0001C118
		public static Color MultiplyNotSaturated(Color c, Vector4 s)
		{
			return new Color((byte)((float)c.R * s.X), (byte)((float)c.G * s.Y), (byte)((float)c.B * s.Z), (byte)((float)c.A * s.W));
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x0001DF70 File Offset: 0x0001C170
		public static Vector3 RgbToHsv(Vector3 rgb)
		{
			float num = MathUtils.Min(rgb.X, rgb.Y, rgb.Z);
			float num2 = MathUtils.Max(rgb.X, rgb.Y, rgb.Z);
			float z = num2;
			float num3 = num2 - num;
			bool flag = num2 != 0f;
			Vector3 result;
			if (flag)
			{
				float y = num3 / num2;
				float num4 = (num3 == 0f) ? 0f : ((rgb.X == num2) ? ((rgb.Y - rgb.Z) / num3) : ((rgb.Y != num2) ? (4f + (rgb.X - rgb.Y) / num3) : (2f + (rgb.Z - rgb.X) / num3)));
				num4 *= 60f;
				bool flag2 = num4 < 0f;
				if (flag2)
				{
					num4 += 360f;
				}
				result = new Vector3(num4, y, z);
			}
			else
			{
				float y = 0f;
				float num4 = -1f;
				result = new Vector3(num4, y, z);
			}
			return result;
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x0001E080 File Offset: 0x0001C280
		public static Vector3 HsvToRgb(Vector3 hsv)
		{
			bool flag = hsv.Y == 0f;
			Vector3 result;
			if (flag)
			{
				result = new Vector3(hsv.Z);
			}
			else
			{
				hsv.X /= 60f;
				int num = (int)MathUtils.Floor(hsv.X);
				float num2 = hsv.X - (float)num;
				float num3 = hsv.Z * (1f - hsv.Y);
				float num4 = hsv.Z * (1f - hsv.Y * num2);
				float num5 = hsv.Z * (1f - hsv.Y * (1f - num2));
				float x;
				float y;
				float z;
				switch (num)
				{
				case 0:
					x = hsv.Z;
					y = num5;
					z = num3;
					break;
				case 1:
					x = num4;
					y = hsv.Z;
					z = num3;
					break;
				case 2:
					x = num3;
					y = hsv.Z;
					z = num5;
					break;
				case 3:
					x = num3;
					y = num4;
					z = hsv.Z;
					break;
				case 4:
					x = num5;
					y = num3;
					z = hsv.Z;
					break;
				default:
					x = hsv.Z;
					y = num3;
					z = num4;
					break;
				}
				result = new Vector3(x, y, z);
			}
			return result;
		}

		// Token: 0x06000544 RID: 1348 RVA: 0x0001E1BC File Offset: 0x0001C3BC
		public static bool operator ==(Color c1, Color c2)
		{
			return c1.Equals(c2);
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x0001E1D8 File Offset: 0x0001C3D8
		public static bool operator !=(Color c1, Color c2)
		{
			return !c1.Equals(c2);
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x0001E1F8 File Offset: 0x0001C3F8
		public static Color operator *(Color c, float s)
		{
			return new Color((byte)MathUtils.Clamp((float)c.R * s, 0f, 255f), (byte)MathUtils.Clamp((float)c.G * s, 0f, 255f), (byte)MathUtils.Clamp((float)c.B * s, 0f, 255f), (byte)MathUtils.Clamp((float)c.A * s, 0f, 255f));
		}

		// Token: 0x06000547 RID: 1351 RVA: 0x0001E278 File Offset: 0x0001C478
		public static Color operator *(float s, Color c)
		{
			return new Color((byte)MathUtils.Clamp((float)c.R * s, 0f, 255f), (byte)MathUtils.Clamp((float)c.G * s, 0f, 255f), (byte)MathUtils.Clamp((float)c.B * s, 0f, 255f), (byte)MathUtils.Clamp((float)c.A * s, 0f, 255f));
		}

		// Token: 0x06000548 RID: 1352 RVA: 0x0001E2F8 File Offset: 0x0001C4F8
		public static Color operator *(Color c, Vector4 s)
		{
			return new Color((byte)MathUtils.Clamp((float)c.R * s.X, 0f, 255f), (byte)MathUtils.Clamp((float)c.G * s.Y, 0f, 255f), (byte)MathUtils.Clamp((float)c.B * s.Z, 0f, 255f), (byte)MathUtils.Clamp((float)c.A * s.W, 0f, 255f));
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x0001E38C File Offset: 0x0001C58C
		public static Color operator *(Vector4 s, Color c)
		{
			return new Color((byte)MathUtils.Clamp((float)c.R * s.X, 0f, 255f), (byte)MathUtils.Clamp((float)c.G * s.Y, 0f, 255f), (byte)MathUtils.Clamp((float)c.B * s.Z, 0f, 255f), (byte)MathUtils.Clamp((float)c.A * s.W, 0f, 255f));
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x0001E420 File Offset: 0x0001C620
		public static Color operator /(Color c, float s)
		{
			float num = 1f / s;
			return new Color((byte)MathUtils.Clamp((float)c.R * num, 0f, 255f), (byte)MathUtils.Clamp((float)c.G * num, 0f, 255f), (byte)MathUtils.Clamp((float)c.B * num, 0f, 255f), (byte)MathUtils.Clamp((float)c.A * num, 0f, 255f));
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x0001E4A8 File Offset: 0x0001C6A8
		public static Color operator /(Color c, Vector4 s)
		{
			Vector4 vector = new Vector4(1f) / s;
			return new Color((byte)MathUtils.Clamp((float)c.R * vector.X, 0f, 255f), (byte)MathUtils.Clamp((float)c.G * vector.Y, 0f, 255f), (byte)MathUtils.Clamp((float)c.B * vector.Z, 0f, 255f), (byte)MathUtils.Clamp((float)c.A * vector.W, 0f, 255f));
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x0001E54C File Offset: 0x0001C74C
		public static Color operator +(Color c1, Color c2)
		{
			return new Color((byte)MathUtils.Min((int)(c1.R + c2.R), 255), (byte)MathUtils.Min((int)(c1.G + c2.G), 255), (byte)MathUtils.Min((int)(c1.B + c2.B), 255), (byte)MathUtils.Min((int)(c1.A + c2.A), 255));
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x0001E5CC File Offset: 0x0001C7CC
		public static Color operator -(Color c1, Color c2)
		{
			return new Color((byte)MathUtils.Max((int)(c1.R - c2.R), 0), (byte)MathUtils.Max((int)(c1.G - c2.G), 0), (byte)MathUtils.Max((int)(c1.B - c2.B), 0), (byte)MathUtils.Max((int)(c1.A - c2.A), 0));
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x0001E63C File Offset: 0x0001C83C
		public static Color operator *(Color c1, Color c2)
		{
			return new Color(c1.R * c2.R / byte.MaxValue, c1.G * c2.G / byte.MaxValue, c1.B * c2.B / byte.MaxValue, c1.A * c2.A / byte.MaxValue);
		}

		// Token: 0x04000301 RID: 769
		public uint PackedValue;

		// Token: 0x04000302 RID: 770
		public static Color Transparent = new Color(0, 0, 0, 0);

		// Token: 0x04000303 RID: 771
		public static Color Black = new Color(0, 0, 0, 255);

		// Token: 0x04000304 RID: 772
		public static Color DarkGray = new Color(64, 64, 64, 255);

		// Token: 0x04000305 RID: 773
		public static Color Gray = new Color(128, 128, 128, 255);

		// Token: 0x04000306 RID: 774
		public static Color LightGray = new Color(192, 192, 192, 255);

		// Token: 0x04000307 RID: 775
		public static Color White = new Color(255, 255, 255, 255);

		// Token: 0x04000308 RID: 776
		public static Color Red = new Color(255, 0, 0, 255);

		// Token: 0x04000309 RID: 777
		public static Color Green = new Color(0, 255, 0, 255);

		// Token: 0x0400030A RID: 778
		public static Color Yellow = new Color(255, 255, 0, 255);

		// Token: 0x0400030B RID: 779
		public static Color Blue = new Color(0, 0, 255, 255);

		// Token: 0x0400030C RID: 780
		public static Color Magenta = new Color(255, 0, 255, 255);

		// Token: 0x0400030D RID: 781
		public static Color Cyan = new Color(0, 255, 255, 255);

		// Token: 0x0400030E RID: 782
		public static Color DarkRed = new Color(128, 0, 0, 255);

		// Token: 0x0400030F RID: 783
		public static Color DarkGreen = new Color(0, 128, 0, 255);

		// Token: 0x04000310 RID: 784
		public static Color DarkYellow = new Color(128, 128, 0, 255);

		// Token: 0x04000311 RID: 785
		public static Color DarkBlue = new Color(0, 0, 128, 255);

		// Token: 0x04000312 RID: 786
		public static Color DarkMagenta = new Color(128, 0, 128, 255);

		// Token: 0x04000313 RID: 787
		public static Color DarkCyan = new Color(0, 128, 128, 255);

		// Token: 0x04000314 RID: 788
		public static Color LightRed = new Color(255, 128, 128, 255);

		// Token: 0x04000315 RID: 789
		public static Color LightGreen = new Color(128, 255, 128, 255);

		// Token: 0x04000316 RID: 790
		public static Color LightYellow = new Color(255, 255, 128, 255);

		// Token: 0x04000317 RID: 791
		public static Color LightBlue = new Color(128, 128, 255, 255);

		// Token: 0x04000318 RID: 792
		public static Color LightMagenta = new Color(255, 128, 255, 255);

		// Token: 0x04000319 RID: 793
		public static Color LightCyan = new Color(128, 255, 255, 255);

		// Token: 0x0400031A RID: 794
		public static Color Orange = new Color(255, 128, 0, 255);

		// Token: 0x0400031B RID: 795
		public static Color Pink = new Color(255, 0, 128, 255);

		// Token: 0x0400031C RID: 796
		public static Color Chartreuse = new Color(128, 255, 0, 255);

		// Token: 0x0400031D RID: 797
		public static Color Violet = new Color(128, 0, 255, 255);

		// Token: 0x0400031E RID: 798
		public static Color MintGreen = new Color(0, 255, 128, 255);

		// Token: 0x0400031F RID: 799
		public static Color SkyBlue = new Color(0, 128, 255, 255);

		// Token: 0x04000320 RID: 800
		public static Color Brown = new Color(128, 64, 0, 255);

		// Token: 0x04000321 RID: 801
		public static Color Purple = new Color(128, 0, 64, 255);

		// Token: 0x04000322 RID: 802
		public static Color Olive = new Color(64, 128, 0, 255);

		// Token: 0x04000323 RID: 803
		public static Color Indigo = new Color(64, 0, 128, 255);

		// Token: 0x04000324 RID: 804
		public static Color MutedGreen = new Color(0, 128, 64, 255);

		// Token: 0x04000325 RID: 805
		public static Color InkBlue = new Color(0, 64, 128, 255);
	}
}
