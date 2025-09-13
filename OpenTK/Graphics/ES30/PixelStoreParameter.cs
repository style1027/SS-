using System;

namespace OpenTK.Graphics.ES30
{
	// Token: 0x02000880 RID: 2176
	public enum PixelStoreParameter
	{
		// Token: 0x04008B3A RID: 35642
		UnpackSwapBytes = 3312,
		// Token: 0x04008B3B RID: 35643
		UnpackLsbFirst,
		// Token: 0x04008B3C RID: 35644
		UnpackRowLength,
		// Token: 0x04008B3D RID: 35645
		UnpackRowLengthExt = 3314,
		// Token: 0x04008B3E RID: 35646
		UnpackSkipRows,
		// Token: 0x04008B3F RID: 35647
		UnpackSkipRowsExt = 3315,
		// Token: 0x04008B40 RID: 35648
		UnpackSkipPixels,
		// Token: 0x04008B41 RID: 35649
		UnpackSkipPixelsExt = 3316,
		// Token: 0x04008B42 RID: 35650
		UnpackAlignment,
		// Token: 0x04008B43 RID: 35651
		PackSwapBytes = 3328,
		// Token: 0x04008B44 RID: 35652
		PackLsbFirst,
		// Token: 0x04008B45 RID: 35653
		PackRowLength,
		// Token: 0x04008B46 RID: 35654
		PackSkipRows,
		// Token: 0x04008B47 RID: 35655
		PackSkipPixels,
		// Token: 0x04008B48 RID: 35656
		PackAlignment,
		// Token: 0x04008B49 RID: 35657
		PackSkipImages = 32875,
		// Token: 0x04008B4A RID: 35658
		PackSkipImagesExt = 32875,
		// Token: 0x04008B4B RID: 35659
		PackImageHeight,
		// Token: 0x04008B4C RID: 35660
		PackImageHeightExt = 32876,
		// Token: 0x04008B4D RID: 35661
		UnpackSkipImages,
		// Token: 0x04008B4E RID: 35662
		UnpackSkipImagesExt = 32877,
		// Token: 0x04008B4F RID: 35663
		UnpackImageHeight,
		// Token: 0x04008B50 RID: 35664
		UnpackImageHeightExt = 32878,
		// Token: 0x04008B51 RID: 35665
		PackSkipVolumesSgis = 33072,
		// Token: 0x04008B52 RID: 35666
		PackImageDepthSgis,
		// Token: 0x04008B53 RID: 35667
		UnpackSkipVolumesSgis,
		// Token: 0x04008B54 RID: 35668
		UnpackImageDepthSgis,
		// Token: 0x04008B55 RID: 35669
		PixelTileWidthSgix = 33088,
		// Token: 0x04008B56 RID: 35670
		PixelTileHeightSgix,
		// Token: 0x04008B57 RID: 35671
		PixelTileGridWidthSgix,
		// Token: 0x04008B58 RID: 35672
		PixelTileGridHeightSgix,
		// Token: 0x04008B59 RID: 35673
		PixelTileGridDepthSgix,
		// Token: 0x04008B5A RID: 35674
		PixelTileCacheSizeSgix,
		// Token: 0x04008B5B RID: 35675
		PackResampleSgix = 33836,
		// Token: 0x04008B5C RID: 35676
		UnpackResampleSgix,
		// Token: 0x04008B5D RID: 35677
		PackSubsampleRateSgix = 34208,
		// Token: 0x04008B5E RID: 35678
		UnpackSubsampleRateSgix,
		// Token: 0x04008B5F RID: 35679
		PackResampleOml = 35204,
		// Token: 0x04008B60 RID: 35680
		UnpackResampleOml
	}
}
