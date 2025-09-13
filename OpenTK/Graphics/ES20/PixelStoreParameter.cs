using System;

namespace OpenTK.Graphics.ES20
{
	// Token: 0x020009CE RID: 2510
	public enum PixelStoreParameter
	{
		// Token: 0x0400A1BD RID: 41405
		UnpackSwapBytes = 3312,
		// Token: 0x0400A1BE RID: 41406
		UnpackLsbFirst,
		// Token: 0x0400A1BF RID: 41407
		UnpackRowLength,
		// Token: 0x0400A1C0 RID: 41408
		UnpackRowLengthExt = 3314,
		// Token: 0x0400A1C1 RID: 41409
		UnpackSkipRows,
		// Token: 0x0400A1C2 RID: 41410
		UnpackSkipRowsExt = 3315,
		// Token: 0x0400A1C3 RID: 41411
		UnpackSkipPixels,
		// Token: 0x0400A1C4 RID: 41412
		UnpackSkipPixelsExt = 3316,
		// Token: 0x0400A1C5 RID: 41413
		UnpackAlignment,
		// Token: 0x0400A1C6 RID: 41414
		PackSwapBytes = 3328,
		// Token: 0x0400A1C7 RID: 41415
		PackLsbFirst,
		// Token: 0x0400A1C8 RID: 41416
		PackRowLength,
		// Token: 0x0400A1C9 RID: 41417
		PackSkipRows,
		// Token: 0x0400A1CA RID: 41418
		PackSkipPixels,
		// Token: 0x0400A1CB RID: 41419
		PackAlignment,
		// Token: 0x0400A1CC RID: 41420
		PackSkipImages = 32875,
		// Token: 0x0400A1CD RID: 41421
		PackSkipImagesExt = 32875,
		// Token: 0x0400A1CE RID: 41422
		PackImageHeight,
		// Token: 0x0400A1CF RID: 41423
		PackImageHeightExt = 32876,
		// Token: 0x0400A1D0 RID: 41424
		UnpackSkipImages,
		// Token: 0x0400A1D1 RID: 41425
		UnpackSkipImagesExt = 32877,
		// Token: 0x0400A1D2 RID: 41426
		UnpackImageHeight,
		// Token: 0x0400A1D3 RID: 41427
		UnpackImageHeightExt = 32878,
		// Token: 0x0400A1D4 RID: 41428
		PackSkipVolumesSgis = 33072,
		// Token: 0x0400A1D5 RID: 41429
		PackImageDepthSgis,
		// Token: 0x0400A1D6 RID: 41430
		UnpackSkipVolumesSgis,
		// Token: 0x0400A1D7 RID: 41431
		UnpackImageDepthSgis,
		// Token: 0x0400A1D8 RID: 41432
		PixelTileWidthSgix = 33088,
		// Token: 0x0400A1D9 RID: 41433
		PixelTileHeightSgix,
		// Token: 0x0400A1DA RID: 41434
		PixelTileGridWidthSgix,
		// Token: 0x0400A1DB RID: 41435
		PixelTileGridHeightSgix,
		// Token: 0x0400A1DC RID: 41436
		PixelTileGridDepthSgix,
		// Token: 0x0400A1DD RID: 41437
		PixelTileCacheSizeSgix,
		// Token: 0x0400A1DE RID: 41438
		PackResampleSgix = 33836,
		// Token: 0x0400A1DF RID: 41439
		UnpackResampleSgix,
		// Token: 0x0400A1E0 RID: 41440
		PackSubsampleRateSgix = 34208,
		// Token: 0x0400A1E1 RID: 41441
		UnpackSubsampleRateSgix,
		// Token: 0x0400A1E2 RID: 41442
		PackResampleOml = 35204,
		// Token: 0x0400A1E3 RID: 41443
		UnpackResampleOml
	}
}
