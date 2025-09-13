using System;
using System.Drawing;

namespace OpenTK.Graphics
{
	// Token: 0x020001B6 RID: 438
	[Serializable]
	public struct Color4 : IEquatable<Color4>
	{
		// Token: 0x06000B44 RID: 2884 RVA: 0x00026208 File Offset: 0x00024408
		public Color4(float r, float g, float b, float a)
		{
			this.R = r;
			this.G = g;
			this.B = b;
			this.A = a;
		}

		// Token: 0x06000B45 RID: 2885 RVA: 0x00026228 File Offset: 0x00024428
		public Color4(byte r, byte g, byte b, byte a)
		{
			this.R = (float)r / 255f;
			this.G = (float)g / 255f;
			this.B = (float)b / 255f;
			this.A = (float)a / 255f;
		}

		// Token: 0x06000B46 RID: 2886 RVA: 0x00026264 File Offset: 0x00024464
		[Obsolete("Use new Color4(r, g, b, a) instead.")]
		public Color4(Color color)
		{
			this = new Color4(color.R, color.G, color.B, color.A);
		}

		// Token: 0x06000B47 RID: 2887 RVA: 0x00026288 File Offset: 0x00024488
		public int ToArgb()
		{
			return (int)((uint)(this.A * 255f) << 24 | (uint)(this.R * 255f) << 16 | (uint)(this.G * 255f) << 8 | (uint)(this.B * 255f));
		}

		// Token: 0x06000B48 RID: 2888 RVA: 0x000262D8 File Offset: 0x000244D8
		public static bool operator ==(Color4 left, Color4 right)
		{
			return left.Equals(right);
		}

		// Token: 0x06000B49 RID: 2889 RVA: 0x000262E4 File Offset: 0x000244E4
		public static bool operator !=(Color4 left, Color4 right)
		{
			return !left.Equals(right);
		}

		// Token: 0x06000B4A RID: 2890 RVA: 0x000262F4 File Offset: 0x000244F4
		public static implicit operator Color4(Color color)
		{
			return new Color4(color.R, color.G, color.B, color.A);
		}

		// Token: 0x06000B4B RID: 2891 RVA: 0x00026318 File Offset: 0x00024518
		public static explicit operator Color(Color4 color)
		{
			return Color.FromArgb((int)(color.A * 255f), (int)(color.R * 255f), (int)(color.G * 255f), (int)(color.B * 255f));
		}

		// Token: 0x06000B4C RID: 2892 RVA: 0x00026358 File Offset: 0x00024558
		public override bool Equals(object obj)
		{
			return obj is Color4 && this.Equals((Color4)obj);
		}

		// Token: 0x06000B4D RID: 2893 RVA: 0x00026370 File Offset: 0x00024570
		public override int GetHashCode()
		{
			return this.ToArgb();
		}

		// Token: 0x06000B4E RID: 2894 RVA: 0x00026378 File Offset: 0x00024578
		public override string ToString()
		{
			return string.Format("{{(R, G, B, A) = ({0}, {1}, {2}, {3})}}", new object[]
			{
				this.R.ToString(),
				this.G.ToString(),
				this.B.ToString(),
				this.A.ToString()
			});
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000B4F RID: 2895 RVA: 0x000263D0 File Offset: 0x000245D0
		public static Color4 Transparent
		{
			get
			{
				return new Color4(byte.MaxValue, byte.MaxValue, byte.MaxValue, 0);
			}
		}

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x06000B50 RID: 2896 RVA: 0x000263E8 File Offset: 0x000245E8
		public static Color4 AliceBlue
		{
			get
			{
				return new Color4(240, 248, byte.MaxValue, byte.MaxValue);
			}
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x06000B51 RID: 2897 RVA: 0x00026404 File Offset: 0x00024604
		public static Color4 AntiqueWhite
		{
			get
			{
				return new Color4(250, 235, 215, byte.MaxValue);
			}
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06000B52 RID: 2898 RVA: 0x00026420 File Offset: 0x00024620
		public static Color4 Aqua
		{
			get
			{
				return new Color4(0, byte.MaxValue, byte.MaxValue, byte.MaxValue);
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x06000B53 RID: 2899 RVA: 0x00026438 File Offset: 0x00024638
		public static Color4 Aquamarine
		{
			get
			{
				return new Color4(127, byte.MaxValue, 212, byte.MaxValue);
			}
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x06000B54 RID: 2900 RVA: 0x00026450 File Offset: 0x00024650
		public static Color4 Azure
		{
			get
			{
				return new Color4(240, byte.MaxValue, byte.MaxValue, byte.MaxValue);
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x06000B55 RID: 2901 RVA: 0x0002646C File Offset: 0x0002466C
		public static Color4 Beige
		{
			get
			{
				return new Color4(245, 245, 220, byte.MaxValue);
			}
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06000B56 RID: 2902 RVA: 0x00026488 File Offset: 0x00024688
		public static Color4 Bisque
		{
			get
			{
				return new Color4(byte.MaxValue, 228, 196, byte.MaxValue);
			}
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06000B57 RID: 2903 RVA: 0x000264A4 File Offset: 0x000246A4
		public static Color4 Black
		{
			get
			{
				return new Color4(0, 0, 0, byte.MaxValue);
			}
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x06000B58 RID: 2904 RVA: 0x000264B4 File Offset: 0x000246B4
		public static Color4 BlanchedAlmond
		{
			get
			{
				return new Color4(byte.MaxValue, 235, 205, byte.MaxValue);
			}
		}

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x06000B59 RID: 2905 RVA: 0x000264D0 File Offset: 0x000246D0
		public static Color4 Blue
		{
			get
			{
				return new Color4(0, 0, byte.MaxValue, byte.MaxValue);
			}
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06000B5A RID: 2906 RVA: 0x000264E4 File Offset: 0x000246E4
		public static Color4 BlueViolet
		{
			get
			{
				return new Color4(138, 43, 226, byte.MaxValue);
			}
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06000B5B RID: 2907 RVA: 0x000264FC File Offset: 0x000246FC
		public static Color4 Brown
		{
			get
			{
				return new Color4(165, 42, 42, byte.MaxValue);
			}
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x06000B5C RID: 2908 RVA: 0x00026514 File Offset: 0x00024714
		public static Color4 BurlyWood
		{
			get
			{
				return new Color4(222, 184, 135, byte.MaxValue);
			}
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x06000B5D RID: 2909 RVA: 0x00026530 File Offset: 0x00024730
		public static Color4 CadetBlue
		{
			get
			{
				return new Color4(95, 158, 160, byte.MaxValue);
			}
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x06000B5E RID: 2910 RVA: 0x00026548 File Offset: 0x00024748
		public static Color4 Chartreuse
		{
			get
			{
				return new Color4(127, byte.MaxValue, 0, byte.MaxValue);
			}
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x06000B5F RID: 2911 RVA: 0x0002655C File Offset: 0x0002475C
		public static Color4 Chocolate
		{
			get
			{
				return new Color4(210, 105, 30, byte.MaxValue);
			}
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x06000B60 RID: 2912 RVA: 0x00026574 File Offset: 0x00024774
		public static Color4 Coral
		{
			get
			{
				return new Color4(byte.MaxValue, 127, 80, byte.MaxValue);
			}
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06000B61 RID: 2913 RVA: 0x0002658C File Offset: 0x0002478C
		public static Color4 CornflowerBlue
		{
			get
			{
				return new Color4(100, 149, 237, byte.MaxValue);
			}
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x06000B62 RID: 2914 RVA: 0x000265A4 File Offset: 0x000247A4
		public static Color4 Cornsilk
		{
			get
			{
				return new Color4(byte.MaxValue, 248, 220, byte.MaxValue);
			}
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06000B63 RID: 2915 RVA: 0x000265C0 File Offset: 0x000247C0
		public static Color4 Crimson
		{
			get
			{
				return new Color4(220, 20, 60, byte.MaxValue);
			}
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x06000B64 RID: 2916 RVA: 0x000265D8 File Offset: 0x000247D8
		public static Color4 Cyan
		{
			get
			{
				return new Color4(0, byte.MaxValue, byte.MaxValue, byte.MaxValue);
			}
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x06000B65 RID: 2917 RVA: 0x000265F0 File Offset: 0x000247F0
		public static Color4 DarkBlue
		{
			get
			{
				return new Color4(0, 0, 139, byte.MaxValue);
			}
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x06000B66 RID: 2918 RVA: 0x00026604 File Offset: 0x00024804
		public static Color4 DarkCyan
		{
			get
			{
				return new Color4(0, 139, 139, byte.MaxValue);
			}
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06000B67 RID: 2919 RVA: 0x0002661C File Offset: 0x0002481C
		public static Color4 DarkGoldenrod
		{
			get
			{
				return new Color4(184, 134, 11, byte.MaxValue);
			}
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06000B68 RID: 2920 RVA: 0x00026634 File Offset: 0x00024834
		public static Color4 DarkGray
		{
			get
			{
				return new Color4(169, 169, 169, byte.MaxValue);
			}
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06000B69 RID: 2921 RVA: 0x00026650 File Offset: 0x00024850
		public static Color4 DarkGreen
		{
			get
			{
				return new Color4(0, 100, 0, byte.MaxValue);
			}
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x06000B6A RID: 2922 RVA: 0x00026660 File Offset: 0x00024860
		public static Color4 DarkKhaki
		{
			get
			{
				return new Color4(189, 183, 107, byte.MaxValue);
			}
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000B6B RID: 2923 RVA: 0x00026678 File Offset: 0x00024878
		public static Color4 DarkMagenta
		{
			get
			{
				return new Color4(139, 0, 139, byte.MaxValue);
			}
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x06000B6C RID: 2924 RVA: 0x00026690 File Offset: 0x00024890
		public static Color4 DarkOliveGreen
		{
			get
			{
				return new Color4(85, 107, 47, byte.MaxValue);
			}
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06000B6D RID: 2925 RVA: 0x000266A4 File Offset: 0x000248A4
		public static Color4 DarkOrange
		{
			get
			{
				return new Color4(byte.MaxValue, 140, 0, byte.MaxValue);
			}
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x06000B6E RID: 2926 RVA: 0x000266BC File Offset: 0x000248BC
		public static Color4 DarkOrchid
		{
			get
			{
				return new Color4(153, 50, 204, byte.MaxValue);
			}
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x06000B6F RID: 2927 RVA: 0x000266D4 File Offset: 0x000248D4
		public static Color4 DarkRed
		{
			get
			{
				return new Color4(139, 0, 0, byte.MaxValue);
			}
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x06000B70 RID: 2928 RVA: 0x000266E8 File Offset: 0x000248E8
		public static Color4 DarkSalmon
		{
			get
			{
				return new Color4(233, 150, 122, byte.MaxValue);
			}
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x06000B71 RID: 2929 RVA: 0x00026700 File Offset: 0x00024900
		public static Color4 DarkSeaGreen
		{
			get
			{
				return new Color4(143, 188, 139, byte.MaxValue);
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x06000B72 RID: 2930 RVA: 0x0002671C File Offset: 0x0002491C
		public static Color4 DarkSlateBlue
		{
			get
			{
				return new Color4(72, 61, 139, byte.MaxValue);
			}
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06000B73 RID: 2931 RVA: 0x00026734 File Offset: 0x00024934
		public static Color4 DarkSlateGray
		{
			get
			{
				return new Color4(47, 79, 79, byte.MaxValue);
			}
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06000B74 RID: 2932 RVA: 0x00026748 File Offset: 0x00024948
		public static Color4 DarkTurquoise
		{
			get
			{
				return new Color4(0, 206, 209, byte.MaxValue);
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x06000B75 RID: 2933 RVA: 0x00026760 File Offset: 0x00024960
		public static Color4 DarkViolet
		{
			get
			{
				return new Color4(148, 0, 211, byte.MaxValue);
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x06000B76 RID: 2934 RVA: 0x00026778 File Offset: 0x00024978
		public static Color4 DeepPink
		{
			get
			{
				return new Color4(byte.MaxValue, 20, 147, byte.MaxValue);
			}
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x06000B77 RID: 2935 RVA: 0x00026790 File Offset: 0x00024990
		public static Color4 DeepSkyBlue
		{
			get
			{
				return new Color4(0, 191, byte.MaxValue, byte.MaxValue);
			}
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x06000B78 RID: 2936 RVA: 0x000267A8 File Offset: 0x000249A8
		public static Color4 DimGray
		{
			get
			{
				return new Color4(105, 105, 105, byte.MaxValue);
			}
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x06000B79 RID: 2937 RVA: 0x000267BC File Offset: 0x000249BC
		public static Color4 DodgerBlue
		{
			get
			{
				return new Color4(30, 144, byte.MaxValue, byte.MaxValue);
			}
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x06000B7A RID: 2938 RVA: 0x000267D4 File Offset: 0x000249D4
		public static Color4 Firebrick
		{
			get
			{
				return new Color4(178, 34, 34, byte.MaxValue);
			}
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06000B7B RID: 2939 RVA: 0x000267EC File Offset: 0x000249EC
		public static Color4 FloralWhite
		{
			get
			{
				return new Color4(byte.MaxValue, 250, 240, byte.MaxValue);
			}
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06000B7C RID: 2940 RVA: 0x00026808 File Offset: 0x00024A08
		public static Color4 ForestGreen
		{
			get
			{
				return new Color4(34, 139, 34, byte.MaxValue);
			}
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x06000B7D RID: 2941 RVA: 0x00026820 File Offset: 0x00024A20
		public static Color4 Fuchsia
		{
			get
			{
				return new Color4(byte.MaxValue, 0, byte.MaxValue, byte.MaxValue);
			}
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x06000B7E RID: 2942 RVA: 0x00026838 File Offset: 0x00024A38
		public static Color4 Gainsboro
		{
			get
			{
				return new Color4(220, 220, 220, byte.MaxValue);
			}
		}

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x06000B7F RID: 2943 RVA: 0x00026854 File Offset: 0x00024A54
		public static Color4 GhostWhite
		{
			get
			{
				return new Color4(248, 248, byte.MaxValue, byte.MaxValue);
			}
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x06000B80 RID: 2944 RVA: 0x00026870 File Offset: 0x00024A70
		public static Color4 Gold
		{
			get
			{
				return new Color4(byte.MaxValue, 215, 0, byte.MaxValue);
			}
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x06000B81 RID: 2945 RVA: 0x00026888 File Offset: 0x00024A88
		public static Color4 Goldenrod
		{
			get
			{
				return new Color4(218, 165, 32, byte.MaxValue);
			}
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x06000B82 RID: 2946 RVA: 0x000268A0 File Offset: 0x00024AA0
		public static Color4 Gray
		{
			get
			{
				return new Color4(128, 128, 128, byte.MaxValue);
			}
		}

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x06000B83 RID: 2947 RVA: 0x000268BC File Offset: 0x00024ABC
		public static Color4 Green
		{
			get
			{
				return new Color4(0, 128, 0, byte.MaxValue);
			}
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x06000B84 RID: 2948 RVA: 0x000268D0 File Offset: 0x00024AD0
		public static Color4 GreenYellow
		{
			get
			{
				return new Color4(173, byte.MaxValue, 47, byte.MaxValue);
			}
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x06000B85 RID: 2949 RVA: 0x000268E8 File Offset: 0x00024AE8
		public static Color4 Honeydew
		{
			get
			{
				return new Color4(240, byte.MaxValue, 240, byte.MaxValue);
			}
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x06000B86 RID: 2950 RVA: 0x00026904 File Offset: 0x00024B04
		public static Color4 HotPink
		{
			get
			{
				return new Color4(byte.MaxValue, 105, 180, byte.MaxValue);
			}
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x06000B87 RID: 2951 RVA: 0x0002691C File Offset: 0x00024B1C
		public static Color4 IndianRed
		{
			get
			{
				return new Color4(205, 92, 92, byte.MaxValue);
			}
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x06000B88 RID: 2952 RVA: 0x00026934 File Offset: 0x00024B34
		public static Color4 Indigo
		{
			get
			{
				return new Color4(75, 0, 130, byte.MaxValue);
			}
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x06000B89 RID: 2953 RVA: 0x00026948 File Offset: 0x00024B48
		public static Color4 Ivory
		{
			get
			{
				return new Color4(byte.MaxValue, byte.MaxValue, 240, byte.MaxValue);
			}
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x06000B8A RID: 2954 RVA: 0x00026964 File Offset: 0x00024B64
		public static Color4 Khaki
		{
			get
			{
				return new Color4(240, 230, 140, byte.MaxValue);
			}
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x06000B8B RID: 2955 RVA: 0x00026980 File Offset: 0x00024B80
		public static Color4 Lavender
		{
			get
			{
				return new Color4(230, 230, 250, byte.MaxValue);
			}
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x06000B8C RID: 2956 RVA: 0x0002699C File Offset: 0x00024B9C
		public static Color4 LavenderBlush
		{
			get
			{
				return new Color4(byte.MaxValue, 240, 245, byte.MaxValue);
			}
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x06000B8D RID: 2957 RVA: 0x000269B8 File Offset: 0x00024BB8
		public static Color4 LawnGreen
		{
			get
			{
				return new Color4(124, 252, 0, byte.MaxValue);
			}
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x06000B8E RID: 2958 RVA: 0x000269CC File Offset: 0x00024BCC
		public static Color4 LemonChiffon
		{
			get
			{
				return new Color4(byte.MaxValue, 250, 205, byte.MaxValue);
			}
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x06000B8F RID: 2959 RVA: 0x000269E8 File Offset: 0x00024BE8
		public static Color4 LightBlue
		{
			get
			{
				return new Color4(173, 216, 230, byte.MaxValue);
			}
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x06000B90 RID: 2960 RVA: 0x00026A04 File Offset: 0x00024C04
		public static Color4 LightCoral
		{
			get
			{
				return new Color4(240, 128, 128, byte.MaxValue);
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x06000B91 RID: 2961 RVA: 0x00026A20 File Offset: 0x00024C20
		public static Color4 LightCyan
		{
			get
			{
				return new Color4(224, byte.MaxValue, byte.MaxValue, byte.MaxValue);
			}
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x06000B92 RID: 2962 RVA: 0x00026A3C File Offset: 0x00024C3C
		public static Color4 LightGoldenrodYellow
		{
			get
			{
				return new Color4(250, 250, 210, byte.MaxValue);
			}
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x06000B93 RID: 2963 RVA: 0x00026A58 File Offset: 0x00024C58
		public static Color4 LightGreen
		{
			get
			{
				return new Color4(144, 238, 144, byte.MaxValue);
			}
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x06000B94 RID: 2964 RVA: 0x00026A74 File Offset: 0x00024C74
		public static Color4 LightGray
		{
			get
			{
				return new Color4(211, 211, 211, byte.MaxValue);
			}
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x06000B95 RID: 2965 RVA: 0x00026A90 File Offset: 0x00024C90
		public static Color4 LightPink
		{
			get
			{
				return new Color4(byte.MaxValue, 182, 193, byte.MaxValue);
			}
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x06000B96 RID: 2966 RVA: 0x00026AAC File Offset: 0x00024CAC
		public static Color4 LightSalmon
		{
			get
			{
				return new Color4(byte.MaxValue, 160, 122, byte.MaxValue);
			}
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x06000B97 RID: 2967 RVA: 0x00026AC4 File Offset: 0x00024CC4
		public static Color4 LightSeaGreen
		{
			get
			{
				return new Color4(32, 178, 170, byte.MaxValue);
			}
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06000B98 RID: 2968 RVA: 0x00026ADC File Offset: 0x00024CDC
		public static Color4 LightSkyBlue
		{
			get
			{
				return new Color4(135, 206, 250, byte.MaxValue);
			}
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x06000B99 RID: 2969 RVA: 0x00026AF8 File Offset: 0x00024CF8
		public static Color4 LightSlateGray
		{
			get
			{
				return new Color4(119, 136, 153, byte.MaxValue);
			}
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x06000B9A RID: 2970 RVA: 0x00026B10 File Offset: 0x00024D10
		public static Color4 LightSteelBlue
		{
			get
			{
				return new Color4(176, 196, 222, byte.MaxValue);
			}
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x06000B9B RID: 2971 RVA: 0x00026B2C File Offset: 0x00024D2C
		public static Color4 LightYellow
		{
			get
			{
				return new Color4(byte.MaxValue, byte.MaxValue, 224, byte.MaxValue);
			}
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x06000B9C RID: 2972 RVA: 0x00026B48 File Offset: 0x00024D48
		public static Color4 Lime
		{
			get
			{
				return new Color4(0, byte.MaxValue, 0, byte.MaxValue);
			}
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06000B9D RID: 2973 RVA: 0x00026B5C File Offset: 0x00024D5C
		public static Color4 LimeGreen
		{
			get
			{
				return new Color4(50, 205, 50, byte.MaxValue);
			}
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06000B9E RID: 2974 RVA: 0x00026B74 File Offset: 0x00024D74
		public static Color4 Linen
		{
			get
			{
				return new Color4(250, 240, 230, byte.MaxValue);
			}
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06000B9F RID: 2975 RVA: 0x00026B90 File Offset: 0x00024D90
		public static Color4 Magenta
		{
			get
			{
				return new Color4(byte.MaxValue, 0, byte.MaxValue, byte.MaxValue);
			}
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x06000BA0 RID: 2976 RVA: 0x00026BA8 File Offset: 0x00024DA8
		public static Color4 Maroon
		{
			get
			{
				return new Color4(128, 0, 0, byte.MaxValue);
			}
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x06000BA1 RID: 2977 RVA: 0x00026BBC File Offset: 0x00024DBC
		public static Color4 MediumAquamarine
		{
			get
			{
				return new Color4(102, 205, 170, byte.MaxValue);
			}
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x06000BA2 RID: 2978 RVA: 0x00026BD4 File Offset: 0x00024DD4
		public static Color4 MediumBlue
		{
			get
			{
				return new Color4(0, 0, 205, byte.MaxValue);
			}
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06000BA3 RID: 2979 RVA: 0x00026BE8 File Offset: 0x00024DE8
		public static Color4 MediumOrchid
		{
			get
			{
				return new Color4(186, 85, 211, byte.MaxValue);
			}
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000BA4 RID: 2980 RVA: 0x00026C00 File Offset: 0x00024E00
		public static Color4 MediumPurple
		{
			get
			{
				return new Color4(147, 112, 219, byte.MaxValue);
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000BA5 RID: 2981 RVA: 0x00026C18 File Offset: 0x00024E18
		public static Color4 MediumSeaGreen
		{
			get
			{
				return new Color4(60, 179, 113, byte.MaxValue);
			}
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000BA6 RID: 2982 RVA: 0x00026C30 File Offset: 0x00024E30
		public static Color4 MediumSlateBlue
		{
			get
			{
				return new Color4(123, 104, 238, byte.MaxValue);
			}
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000BA7 RID: 2983 RVA: 0x00026C48 File Offset: 0x00024E48
		public static Color4 MediumSpringGreen
		{
			get
			{
				return new Color4(0, 250, 154, byte.MaxValue);
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06000BA8 RID: 2984 RVA: 0x00026C60 File Offset: 0x00024E60
		public static Color4 MediumTurquoise
		{
			get
			{
				return new Color4(72, 209, 204, byte.MaxValue);
			}
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06000BA9 RID: 2985 RVA: 0x00026C78 File Offset: 0x00024E78
		public static Color4 MediumVioletRed
		{
			get
			{
				return new Color4(199, 21, 133, byte.MaxValue);
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06000BAA RID: 2986 RVA: 0x00026C90 File Offset: 0x00024E90
		public static Color4 MidnightBlue
		{
			get
			{
				return new Color4(25, 25, 112, byte.MaxValue);
			}
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x06000BAB RID: 2987 RVA: 0x00026CA4 File Offset: 0x00024EA4
		public static Color4 MintCream
		{
			get
			{
				return new Color4(245, byte.MaxValue, 250, byte.MaxValue);
			}
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06000BAC RID: 2988 RVA: 0x00026CC0 File Offset: 0x00024EC0
		public static Color4 MistyRose
		{
			get
			{
				return new Color4(byte.MaxValue, 228, 225, byte.MaxValue);
			}
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06000BAD RID: 2989 RVA: 0x00026CDC File Offset: 0x00024EDC
		public static Color4 Moccasin
		{
			get
			{
				return new Color4(byte.MaxValue, 228, 181, byte.MaxValue);
			}
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x06000BAE RID: 2990 RVA: 0x00026CF8 File Offset: 0x00024EF8
		public static Color4 NavajoWhite
		{
			get
			{
				return new Color4(byte.MaxValue, 222, 173, byte.MaxValue);
			}
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x06000BAF RID: 2991 RVA: 0x00026D14 File Offset: 0x00024F14
		public static Color4 Navy
		{
			get
			{
				return new Color4(0, 0, 128, byte.MaxValue);
			}
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x06000BB0 RID: 2992 RVA: 0x00026D28 File Offset: 0x00024F28
		public static Color4 OldLace
		{
			get
			{
				return new Color4(253, 245, 230, byte.MaxValue);
			}
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x06000BB1 RID: 2993 RVA: 0x00026D44 File Offset: 0x00024F44
		public static Color4 Olive
		{
			get
			{
				return new Color4(128, 128, 0, byte.MaxValue);
			}
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x06000BB2 RID: 2994 RVA: 0x00026D5C File Offset: 0x00024F5C
		public static Color4 OliveDrab
		{
			get
			{
				return new Color4(107, 142, 35, byte.MaxValue);
			}
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06000BB3 RID: 2995 RVA: 0x00026D74 File Offset: 0x00024F74
		public static Color4 Orange
		{
			get
			{
				return new Color4(byte.MaxValue, 165, 0, byte.MaxValue);
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06000BB4 RID: 2996 RVA: 0x00026D8C File Offset: 0x00024F8C
		public static Color4 OrangeRed
		{
			get
			{
				return new Color4(byte.MaxValue, 69, 0, byte.MaxValue);
			}
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x06000BB5 RID: 2997 RVA: 0x00026DA0 File Offset: 0x00024FA0
		public static Color4 Orchid
		{
			get
			{
				return new Color4(218, 112, 214, byte.MaxValue);
			}
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06000BB6 RID: 2998 RVA: 0x00026DB8 File Offset: 0x00024FB8
		public static Color4 PaleGoldenrod
		{
			get
			{
				return new Color4(238, 232, 170, byte.MaxValue);
			}
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06000BB7 RID: 2999 RVA: 0x00026DD4 File Offset: 0x00024FD4
		public static Color4 PaleGreen
		{
			get
			{
				return new Color4(152, 251, 152, byte.MaxValue);
			}
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06000BB8 RID: 3000 RVA: 0x00026DF0 File Offset: 0x00024FF0
		public static Color4 PaleTurquoise
		{
			get
			{
				return new Color4(175, 238, 238, byte.MaxValue);
			}
		}

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x06000BB9 RID: 3001 RVA: 0x00026E0C File Offset: 0x0002500C
		public static Color4 PaleVioletRed
		{
			get
			{
				return new Color4(219, 112, 147, byte.MaxValue);
			}
		}

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x06000BBA RID: 3002 RVA: 0x00026E24 File Offset: 0x00025024
		public static Color4 PapayaWhip
		{
			get
			{
				return new Color4(byte.MaxValue, 239, 213, byte.MaxValue);
			}
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x06000BBB RID: 3003 RVA: 0x00026E40 File Offset: 0x00025040
		public static Color4 PeachPuff
		{
			get
			{
				return new Color4(byte.MaxValue, 218, 185, byte.MaxValue);
			}
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x06000BBC RID: 3004 RVA: 0x00026E5C File Offset: 0x0002505C
		public static Color4 Peru
		{
			get
			{
				return new Color4(205, 133, 63, byte.MaxValue);
			}
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x06000BBD RID: 3005 RVA: 0x00026E74 File Offset: 0x00025074
		public static Color4 Pink
		{
			get
			{
				return new Color4(byte.MaxValue, 192, 203, byte.MaxValue);
			}
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06000BBE RID: 3006 RVA: 0x00026E90 File Offset: 0x00025090
		public static Color4 Plum
		{
			get
			{
				return new Color4(221, 160, 221, byte.MaxValue);
			}
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x06000BBF RID: 3007 RVA: 0x00026EAC File Offset: 0x000250AC
		public static Color4 PowderBlue
		{
			get
			{
				return new Color4(176, 224, 230, byte.MaxValue);
			}
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x06000BC0 RID: 3008 RVA: 0x00026EC8 File Offset: 0x000250C8
		public static Color4 Purple
		{
			get
			{
				return new Color4(128, 0, 128, byte.MaxValue);
			}
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x06000BC1 RID: 3009 RVA: 0x00026EE0 File Offset: 0x000250E0
		public static Color4 Red
		{
			get
			{
				return new Color4(byte.MaxValue, 0, 0, byte.MaxValue);
			}
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x06000BC2 RID: 3010 RVA: 0x00026EF4 File Offset: 0x000250F4
		public static Color4 RosyBrown
		{
			get
			{
				return new Color4(188, 143, 143, byte.MaxValue);
			}
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x06000BC3 RID: 3011 RVA: 0x00026F10 File Offset: 0x00025110
		public static Color4 RoyalBlue
		{
			get
			{
				return new Color4(65, 105, 225, byte.MaxValue);
			}
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x06000BC4 RID: 3012 RVA: 0x00026F28 File Offset: 0x00025128
		public static Color4 SaddleBrown
		{
			get
			{
				return new Color4(139, 69, 19, byte.MaxValue);
			}
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x06000BC5 RID: 3013 RVA: 0x00026F40 File Offset: 0x00025140
		public static Color4 Salmon
		{
			get
			{
				return new Color4(250, 128, 114, byte.MaxValue);
			}
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x06000BC6 RID: 3014 RVA: 0x00026F58 File Offset: 0x00025158
		public static Color4 SandyBrown
		{
			get
			{
				return new Color4(244, 164, 96, byte.MaxValue);
			}
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x06000BC7 RID: 3015 RVA: 0x00026F70 File Offset: 0x00025170
		public static Color4 SeaGreen
		{
			get
			{
				return new Color4(46, 139, 87, byte.MaxValue);
			}
		}

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06000BC8 RID: 3016 RVA: 0x00026F88 File Offset: 0x00025188
		public static Color4 SeaShell
		{
			get
			{
				return new Color4(byte.MaxValue, 245, 238, byte.MaxValue);
			}
		}

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x06000BC9 RID: 3017 RVA: 0x00026FA4 File Offset: 0x000251A4
		public static Color4 Sienna
		{
			get
			{
				return new Color4(160, 82, 45, byte.MaxValue);
			}
		}

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x06000BCA RID: 3018 RVA: 0x00026FBC File Offset: 0x000251BC
		public static Color4 Silver
		{
			get
			{
				return new Color4(192, 192, 192, byte.MaxValue);
			}
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x06000BCB RID: 3019 RVA: 0x00026FD8 File Offset: 0x000251D8
		public static Color4 SkyBlue
		{
			get
			{
				return new Color4(135, 206, 235, byte.MaxValue);
			}
		}

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x06000BCC RID: 3020 RVA: 0x00026FF4 File Offset: 0x000251F4
		public static Color4 SlateBlue
		{
			get
			{
				return new Color4(106, 90, 205, byte.MaxValue);
			}
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x06000BCD RID: 3021 RVA: 0x0002700C File Offset: 0x0002520C
		public static Color4 SlateGray
		{
			get
			{
				return new Color4(112, 128, 144, byte.MaxValue);
			}
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x06000BCE RID: 3022 RVA: 0x00027024 File Offset: 0x00025224
		public static Color4 Snow
		{
			get
			{
				return new Color4(byte.MaxValue, 250, 250, byte.MaxValue);
			}
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x06000BCF RID: 3023 RVA: 0x00027040 File Offset: 0x00025240
		public static Color4 SpringGreen
		{
			get
			{
				return new Color4(0, byte.MaxValue, 127, byte.MaxValue);
			}
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x06000BD0 RID: 3024 RVA: 0x00027054 File Offset: 0x00025254
		public static Color4 SteelBlue
		{
			get
			{
				return new Color4(70, 130, 180, byte.MaxValue);
			}
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x06000BD1 RID: 3025 RVA: 0x0002706C File Offset: 0x0002526C
		public static Color4 Tan
		{
			get
			{
				return new Color4(210, 180, 140, byte.MaxValue);
			}
		}

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x06000BD2 RID: 3026 RVA: 0x00027088 File Offset: 0x00025288
		public static Color4 Teal
		{
			get
			{
				return new Color4(0, 128, 128, byte.MaxValue);
			}
		}

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x06000BD3 RID: 3027 RVA: 0x000270A0 File Offset: 0x000252A0
		public static Color4 Thistle
		{
			get
			{
				return new Color4(216, 191, 216, byte.MaxValue);
			}
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x06000BD4 RID: 3028 RVA: 0x000270BC File Offset: 0x000252BC
		public static Color4 Tomato
		{
			get
			{
				return new Color4(byte.MaxValue, 99, 71, byte.MaxValue);
			}
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x06000BD5 RID: 3029 RVA: 0x000270D4 File Offset: 0x000252D4
		public static Color4 Turquoise
		{
			get
			{
				return new Color4(64, 224, 208, byte.MaxValue);
			}
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x06000BD6 RID: 3030 RVA: 0x000270EC File Offset: 0x000252EC
		public static Color4 Violet
		{
			get
			{
				return new Color4(238, 130, 238, byte.MaxValue);
			}
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x06000BD7 RID: 3031 RVA: 0x00027108 File Offset: 0x00025308
		public static Color4 Wheat
		{
			get
			{
				return new Color4(245, 222, 179, byte.MaxValue);
			}
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x06000BD8 RID: 3032 RVA: 0x00027124 File Offset: 0x00025324
		public static Color4 White
		{
			get
			{
				return new Color4(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
			}
		}

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x06000BD9 RID: 3033 RVA: 0x00027140 File Offset: 0x00025340
		public static Color4 WhiteSmoke
		{
			get
			{
				return new Color4(245, 245, 245, byte.MaxValue);
			}
		}

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x06000BDA RID: 3034 RVA: 0x0002715C File Offset: 0x0002535C
		public static Color4 Yellow
		{
			get
			{
				return new Color4(byte.MaxValue, byte.MaxValue, 0, byte.MaxValue);
			}
		}

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x06000BDB RID: 3035 RVA: 0x00027174 File Offset: 0x00025374
		public static Color4 YellowGreen
		{
			get
			{
				return new Color4(154, 205, 50, byte.MaxValue);
			}
		}

		// Token: 0x06000BDC RID: 3036 RVA: 0x0002718C File Offset: 0x0002538C
		public bool Equals(Color4 other)
		{
			return this.R == other.R && this.G == other.G && this.B == other.B && this.A == other.A;
		}

		// Token: 0x04001207 RID: 4615
		public float R;

		// Token: 0x04001208 RID: 4616
		public float G;

		// Token: 0x04001209 RID: 4617
		public float B;

		// Token: 0x0400120A RID: 4618
		public float A;
	}
}
