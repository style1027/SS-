using System;

namespace FluxJpeg.Core
{
	// Token: 0x02000068 RID: 104
	internal sealed class JPEGMarker
	{
		// Token: 0x04000248 RID: 584
		public const byte JFIF_J = 74;

		// Token: 0x04000249 RID: 585
		public const byte JFIF_F = 70;

		// Token: 0x0400024A RID: 586
		public const byte JFIF_I = 73;

		// Token: 0x0400024B RID: 587
		public const byte JFIF_X = 70;

		// Token: 0x0400024C RID: 588
		public const byte JFXX_JPEG = 16;

		// Token: 0x0400024D RID: 589
		public const byte JFXX_ONE_BPP = 17;

		// Token: 0x0400024E RID: 590
		public const byte JFXX_THREE_BPP = 19;

		// Token: 0x0400024F RID: 591
		public const byte XFF = 255;

		// Token: 0x04000250 RID: 592
		public const byte X00 = 0;

		// Token: 0x04000251 RID: 593
		public const byte DHT = 196;

		// Token: 0x04000252 RID: 594
		public const byte DQT = 219;

		// Token: 0x04000253 RID: 595
		public const byte SOS = 218;

		// Token: 0x04000254 RID: 596
		public const byte DRI = 221;

		// Token: 0x04000255 RID: 597
		public const byte COM = 254;

		// Token: 0x04000256 RID: 598
		public const byte SOI = 216;

		// Token: 0x04000257 RID: 599
		public const byte EOI = 217;

		// Token: 0x04000258 RID: 600
		public const byte DNL = 220;

		// Token: 0x04000259 RID: 601
		public const byte APP0 = 224;

		// Token: 0x0400025A RID: 602
		public const byte APP1 = 225;

		// Token: 0x0400025B RID: 603
		public const byte APP2 = 226;

		// Token: 0x0400025C RID: 604
		public const byte APP3 = 227;

		// Token: 0x0400025D RID: 605
		public const byte APP4 = 228;

		// Token: 0x0400025E RID: 606
		public const byte APP5 = 229;

		// Token: 0x0400025F RID: 607
		public const byte APP6 = 230;

		// Token: 0x04000260 RID: 608
		public const byte APP7 = 231;

		// Token: 0x04000261 RID: 609
		public const byte APP8 = 232;

		// Token: 0x04000262 RID: 610
		public const byte APP9 = 233;

		// Token: 0x04000263 RID: 611
		public const byte APP10 = 234;

		// Token: 0x04000264 RID: 612
		public const byte APP11 = 235;

		// Token: 0x04000265 RID: 613
		public const byte APP12 = 236;

		// Token: 0x04000266 RID: 614
		public const byte APP13 = 237;

		// Token: 0x04000267 RID: 615
		public const byte APP14 = 238;

		// Token: 0x04000268 RID: 616
		public const byte APP15 = 239;

		// Token: 0x04000269 RID: 617
		public const byte RST0 = 208;

		// Token: 0x0400026A RID: 618
		public const byte RST1 = 209;

		// Token: 0x0400026B RID: 619
		public const byte RST2 = 210;

		// Token: 0x0400026C RID: 620
		public const byte RST3 = 211;

		// Token: 0x0400026D RID: 621
		public const byte RST4 = 212;

		// Token: 0x0400026E RID: 622
		public const byte RST5 = 213;

		// Token: 0x0400026F RID: 623
		public const byte RST6 = 214;

		// Token: 0x04000270 RID: 624
		public const byte RST7 = 215;

		// Token: 0x04000271 RID: 625
		public const byte SOF0 = 192;

		// Token: 0x04000272 RID: 626
		public const byte SOF1 = 193;

		// Token: 0x04000273 RID: 627
		public const byte SOF2 = 194;

		// Token: 0x04000274 RID: 628
		public const byte SOF3 = 195;

		// Token: 0x04000275 RID: 629
		public const byte SOF5 = 197;

		// Token: 0x04000276 RID: 630
		public const byte SOF6 = 198;

		// Token: 0x04000277 RID: 631
		public const byte SOF7 = 199;

		// Token: 0x04000278 RID: 632
		public const byte SOF9 = 201;

		// Token: 0x04000279 RID: 633
		public const byte SOF10 = 202;

		// Token: 0x0400027A RID: 634
		public const byte SOF11 = 203;

		// Token: 0x0400027B RID: 635
		public const byte SOF13 = 205;

		// Token: 0x0400027C RID: 636
		public const byte SOF14 = 206;

		// Token: 0x0400027D RID: 637
		public const byte SOF15 = 207;
	}
}
