using System;

namespace OpenTK.Graphics.OpenGL4
{
	// Token: 0x020006D0 RID: 1744
	public enum GetPName
	{
		// Token: 0x04006694 RID: 26260
		PointSmooth = 2832,
		// Token: 0x04006695 RID: 26261
		PointSize,
		// Token: 0x04006696 RID: 26262
		PointSizeRange,
		// Token: 0x04006697 RID: 26263
		SmoothPointSizeRange = 2834,
		// Token: 0x04006698 RID: 26264
		PointSizeGranularity,
		// Token: 0x04006699 RID: 26265
		SmoothPointSizeGranularity = 2835,
		// Token: 0x0400669A RID: 26266
		LineSmooth = 2848,
		// Token: 0x0400669B RID: 26267
		LineWidth,
		// Token: 0x0400669C RID: 26268
		LineWidthRange,
		// Token: 0x0400669D RID: 26269
		SmoothLineWidthRange = 2850,
		// Token: 0x0400669E RID: 26270
		LineWidthGranularity,
		// Token: 0x0400669F RID: 26271
		SmoothLineWidthGranularity = 2851,
		// Token: 0x040066A0 RID: 26272
		LineStipple,
		// Token: 0x040066A1 RID: 26273
		PolygonMode = 2880,
		// Token: 0x040066A2 RID: 26274
		PolygonSmooth,
		// Token: 0x040066A3 RID: 26275
		PolygonStipple,
		// Token: 0x040066A4 RID: 26276
		CullFace = 2884,
		// Token: 0x040066A5 RID: 26277
		CullFaceMode,
		// Token: 0x040066A6 RID: 26278
		FrontFace,
		// Token: 0x040066A7 RID: 26279
		Lighting = 2896,
		// Token: 0x040066A8 RID: 26280
		ColorMaterial = 2903,
		// Token: 0x040066A9 RID: 26281
		Fog = 2912,
		// Token: 0x040066AA RID: 26282
		FogIndex,
		// Token: 0x040066AB RID: 26283
		FogDensity,
		// Token: 0x040066AC RID: 26284
		FogStart,
		// Token: 0x040066AD RID: 26285
		FogEnd,
		// Token: 0x040066AE RID: 26286
		FogMode,
		// Token: 0x040066AF RID: 26287
		FogColor,
		// Token: 0x040066B0 RID: 26288
		DepthRange = 2928,
		// Token: 0x040066B1 RID: 26289
		DepthTest,
		// Token: 0x040066B2 RID: 26290
		DepthWritemask,
		// Token: 0x040066B3 RID: 26291
		DepthClearValue,
		// Token: 0x040066B4 RID: 26292
		DepthFunc,
		// Token: 0x040066B5 RID: 26293
		StencilTest = 2960,
		// Token: 0x040066B6 RID: 26294
		StencilClearValue,
		// Token: 0x040066B7 RID: 26295
		StencilFunc,
		// Token: 0x040066B8 RID: 26296
		StencilValueMask,
		// Token: 0x040066B9 RID: 26297
		StencilFail,
		// Token: 0x040066BA RID: 26298
		StencilPassDepthFail,
		// Token: 0x040066BB RID: 26299
		StencilPassDepthPass,
		// Token: 0x040066BC RID: 26300
		StencilRef,
		// Token: 0x040066BD RID: 26301
		StencilWritemask,
		// Token: 0x040066BE RID: 26302
		Normalize = 2977,
		// Token: 0x040066BF RID: 26303
		Viewport,
		// Token: 0x040066C0 RID: 26304
		Modelview0StackDepthExt,
		// Token: 0x040066C1 RID: 26305
		Modelview0MatrixExt = 2982,
		// Token: 0x040066C2 RID: 26306
		AlphaTest = 3008,
		// Token: 0x040066C3 RID: 26307
		AlphaTestQcom = 3008,
		// Token: 0x040066C4 RID: 26308
		AlphaTestFuncQcom,
		// Token: 0x040066C5 RID: 26309
		AlphaTestRefQcom,
		// Token: 0x040066C6 RID: 26310
		Dither = 3024,
		// Token: 0x040066C7 RID: 26311
		BlendDst = 3040,
		// Token: 0x040066C8 RID: 26312
		BlendSrc,
		// Token: 0x040066C9 RID: 26313
		Blend,
		// Token: 0x040066CA RID: 26314
		LogicOpMode = 3056,
		// Token: 0x040066CB RID: 26315
		IndexLogicOp,
		// Token: 0x040066CC RID: 26316
		LogicOp = 3057,
		// Token: 0x040066CD RID: 26317
		ColorLogicOp,
		// Token: 0x040066CE RID: 26318
		DrawBuffer = 3073,
		// Token: 0x040066CF RID: 26319
		DrawBufferExt = 3073,
		// Token: 0x040066D0 RID: 26320
		ReadBuffer,
		// Token: 0x040066D1 RID: 26321
		ReadBufferExt = 3074,
		// Token: 0x040066D2 RID: 26322
		ReadBufferNv = 3074,
		// Token: 0x040066D3 RID: 26323
		ScissorBox = 3088,
		// Token: 0x040066D4 RID: 26324
		ScissorTest,
		// Token: 0x040066D5 RID: 26325
		ColorClearValue = 3106,
		// Token: 0x040066D6 RID: 26326
		ColorWritemask,
		// Token: 0x040066D7 RID: 26327
		Doublebuffer = 3122,
		// Token: 0x040066D8 RID: 26328
		Stereo,
		// Token: 0x040066D9 RID: 26329
		LineSmoothHint = 3154,
		// Token: 0x040066DA RID: 26330
		PolygonSmoothHint,
		// Token: 0x040066DB RID: 26331
		TextureGenS = 3168,
		// Token: 0x040066DC RID: 26332
		TextureGenT,
		// Token: 0x040066DD RID: 26333
		TextureGenR,
		// Token: 0x040066DE RID: 26334
		TextureGenQ,
		// Token: 0x040066DF RID: 26335
		UnpackSwapBytes = 3312,
		// Token: 0x040066E0 RID: 26336
		UnpackLsbFirst,
		// Token: 0x040066E1 RID: 26337
		UnpackRowLength,
		// Token: 0x040066E2 RID: 26338
		UnpackSkipRows,
		// Token: 0x040066E3 RID: 26339
		UnpackSkipPixels,
		// Token: 0x040066E4 RID: 26340
		UnpackAlignment,
		// Token: 0x040066E5 RID: 26341
		PackSwapBytes = 3328,
		// Token: 0x040066E6 RID: 26342
		PackLsbFirst,
		// Token: 0x040066E7 RID: 26343
		PackRowLength,
		// Token: 0x040066E8 RID: 26344
		PackSkipRows,
		// Token: 0x040066E9 RID: 26345
		PackSkipPixels,
		// Token: 0x040066EA RID: 26346
		PackAlignment,
		// Token: 0x040066EB RID: 26347
		MaxClipDistances = 3378,
		// Token: 0x040066EC RID: 26348
		MaxTextureSize,
		// Token: 0x040066ED RID: 26349
		MaxViewportDims = 3386,
		// Token: 0x040066EE RID: 26350
		SubpixelBits = 3408,
		// Token: 0x040066EF RID: 26351
		AutoNormal = 3456,
		// Token: 0x040066F0 RID: 26352
		Map1Color4 = 3472,
		// Token: 0x040066F1 RID: 26353
		Map1Index,
		// Token: 0x040066F2 RID: 26354
		Map1Normal,
		// Token: 0x040066F3 RID: 26355
		Map1TextureCoord1,
		// Token: 0x040066F4 RID: 26356
		Map1TextureCoord2,
		// Token: 0x040066F5 RID: 26357
		Map1TextureCoord3,
		// Token: 0x040066F6 RID: 26358
		Map1TextureCoord4,
		// Token: 0x040066F7 RID: 26359
		Map1Vertex3,
		// Token: 0x040066F8 RID: 26360
		Map1Vertex4,
		// Token: 0x040066F9 RID: 26361
		Map2Color4 = 3504,
		// Token: 0x040066FA RID: 26362
		Map2Index,
		// Token: 0x040066FB RID: 26363
		Map2Normal,
		// Token: 0x040066FC RID: 26364
		Map2TextureCoord1,
		// Token: 0x040066FD RID: 26365
		Map2TextureCoord2,
		// Token: 0x040066FE RID: 26366
		Map2TextureCoord3,
		// Token: 0x040066FF RID: 26367
		Map2TextureCoord4,
		// Token: 0x04006700 RID: 26368
		Map2Vertex3,
		// Token: 0x04006701 RID: 26369
		Map2Vertex4,
		// Token: 0x04006702 RID: 26370
		Texture1D = 3552,
		// Token: 0x04006703 RID: 26371
		Texture2D,
		// Token: 0x04006704 RID: 26372
		PolygonOffsetUnits = 10752,
		// Token: 0x04006705 RID: 26373
		PolygonOffsetPoint,
		// Token: 0x04006706 RID: 26374
		PolygonOffsetLine,
		// Token: 0x04006707 RID: 26375
		ClipPlane0 = 12288,
		// Token: 0x04006708 RID: 26376
		ClipPlane1,
		// Token: 0x04006709 RID: 26377
		ClipPlane2,
		// Token: 0x0400670A RID: 26378
		ClipPlane3,
		// Token: 0x0400670B RID: 26379
		ClipPlane4,
		// Token: 0x0400670C RID: 26380
		ClipPlane5,
		// Token: 0x0400670D RID: 26381
		Light0 = 16384,
		// Token: 0x0400670E RID: 26382
		Light1,
		// Token: 0x0400670F RID: 26383
		Light2,
		// Token: 0x04006710 RID: 26384
		Light3,
		// Token: 0x04006711 RID: 26385
		Light4,
		// Token: 0x04006712 RID: 26386
		Light5,
		// Token: 0x04006713 RID: 26387
		Light6,
		// Token: 0x04006714 RID: 26388
		Light7,
		// Token: 0x04006715 RID: 26389
		BlendColorExt = 32773,
		// Token: 0x04006716 RID: 26390
		BlendEquationExt = 32777,
		// Token: 0x04006717 RID: 26391
		BlendEquationRgb = 32777,
		// Token: 0x04006718 RID: 26392
		PackCmykHintExt = 32782,
		// Token: 0x04006719 RID: 26393
		UnpackCmykHintExt,
		// Token: 0x0400671A RID: 26394
		Convolution1DExt,
		// Token: 0x0400671B RID: 26395
		Convolution2DExt,
		// Token: 0x0400671C RID: 26396
		Separable2DExt,
		// Token: 0x0400671D RID: 26397
		PostConvolutionRedScaleExt = 32796,
		// Token: 0x0400671E RID: 26398
		PostConvolutionGreenScaleExt,
		// Token: 0x0400671F RID: 26399
		PostConvolutionBlueScaleExt,
		// Token: 0x04006720 RID: 26400
		PostConvolutionAlphaScaleExt,
		// Token: 0x04006721 RID: 26401
		PostConvolutionRedBiasExt,
		// Token: 0x04006722 RID: 26402
		PostConvolutionGreenBiasExt,
		// Token: 0x04006723 RID: 26403
		PostConvolutionBlueBiasExt,
		// Token: 0x04006724 RID: 26404
		PostConvolutionAlphaBiasExt,
		// Token: 0x04006725 RID: 26405
		HistogramExt,
		// Token: 0x04006726 RID: 26406
		MinmaxExt = 32814,
		// Token: 0x04006727 RID: 26407
		PolygonOffsetFill = 32823,
		// Token: 0x04006728 RID: 26408
		PolygonOffsetFactor,
		// Token: 0x04006729 RID: 26409
		PolygonOffsetBiasExt,
		// Token: 0x0400672A RID: 26410
		RescaleNormalExt,
		// Token: 0x0400672B RID: 26411
		TextureBinding1D = 32872,
		// Token: 0x0400672C RID: 26412
		TextureBinding2D,
		// Token: 0x0400672D RID: 26413
		Texture3DBindingExt,
		// Token: 0x0400672E RID: 26414
		TextureBinding3D = 32874,
		// Token: 0x0400672F RID: 26415
		PackSkipImagesExt,
		// Token: 0x04006730 RID: 26416
		PackImageHeightExt,
		// Token: 0x04006731 RID: 26417
		UnpackSkipImagesExt,
		// Token: 0x04006732 RID: 26418
		UnpackImageHeightExt,
		// Token: 0x04006733 RID: 26419
		Texture3DExt,
		// Token: 0x04006734 RID: 26420
		Max3DTextureSize = 32883,
		// Token: 0x04006735 RID: 26421
		Max3DTextureSizeExt = 32883,
		// Token: 0x04006736 RID: 26422
		VertexArray,
		// Token: 0x04006737 RID: 26423
		NormalArray,
		// Token: 0x04006738 RID: 26424
		ColorArray,
		// Token: 0x04006739 RID: 26425
		IndexArray,
		// Token: 0x0400673A RID: 26426
		TextureCoordArray,
		// Token: 0x0400673B RID: 26427
		EdgeFlagArray,
		// Token: 0x0400673C RID: 26428
		VertexArrayCountExt = 32893,
		// Token: 0x0400673D RID: 26429
		NormalArrayCountExt = 32896,
		// Token: 0x0400673E RID: 26430
		ColorArrayCountExt = 32900,
		// Token: 0x0400673F RID: 26431
		IndexArrayCountExt = 32903,
		// Token: 0x04006740 RID: 26432
		TextureCoordArrayCountExt = 32907,
		// Token: 0x04006741 RID: 26433
		EdgeFlagArrayCountExt = 32909,
		// Token: 0x04006742 RID: 26434
		InterlaceSgix = 32916,
		// Token: 0x04006743 RID: 26435
		DetailTexture2DBindingSgis = 32918,
		// Token: 0x04006744 RID: 26436
		Multisample = 32925,
		// Token: 0x04006745 RID: 26437
		MultisampleSgis = 32925,
		// Token: 0x04006746 RID: 26438
		SampleAlphaToCoverage,
		// Token: 0x04006747 RID: 26439
		SampleAlphaToMaskSgis = 32926,
		// Token: 0x04006748 RID: 26440
		SampleAlphaToOne,
		// Token: 0x04006749 RID: 26441
		SampleAlphaToOneSgis = 32927,
		// Token: 0x0400674A RID: 26442
		SampleCoverage,
		// Token: 0x0400674B RID: 26443
		SampleMaskSgis = 32928,
		// Token: 0x0400674C RID: 26444
		SampleBuffers = 32936,
		// Token: 0x0400674D RID: 26445
		SampleBuffersSgis = 32936,
		// Token: 0x0400674E RID: 26446
		Samples,
		// Token: 0x0400674F RID: 26447
		SamplesSgis = 32937,
		// Token: 0x04006750 RID: 26448
		SampleCoverageValue,
		// Token: 0x04006751 RID: 26449
		SampleMaskValueSgis = 32938,
		// Token: 0x04006752 RID: 26450
		SampleCoverageInvert,
		// Token: 0x04006753 RID: 26451
		SampleMaskInvertSgis = 32939,
		// Token: 0x04006754 RID: 26452
		SamplePatternSgis,
		// Token: 0x04006755 RID: 26453
		ColorMatrixSgi = 32945,
		// Token: 0x04006756 RID: 26454
		ColorMatrixStackDepthSgi,
		// Token: 0x04006757 RID: 26455
		MaxColorMatrixStackDepthSgi,
		// Token: 0x04006758 RID: 26456
		PostColorMatrixRedScaleSgi,
		// Token: 0x04006759 RID: 26457
		PostColorMatrixGreenScaleSgi,
		// Token: 0x0400675A RID: 26458
		PostColorMatrixBlueScaleSgi,
		// Token: 0x0400675B RID: 26459
		PostColorMatrixAlphaScaleSgi,
		// Token: 0x0400675C RID: 26460
		PostColorMatrixRedBiasSgi,
		// Token: 0x0400675D RID: 26461
		PostColorMatrixGreenBiasSgi,
		// Token: 0x0400675E RID: 26462
		PostColorMatrixBlueBiasSgi,
		// Token: 0x0400675F RID: 26463
		PostColorMatrixAlphaBiasSgi,
		// Token: 0x04006760 RID: 26464
		TextureColorTableSgi,
		// Token: 0x04006761 RID: 26465
		BlendDstRgb = 32968,
		// Token: 0x04006762 RID: 26466
		BlendSrcRgb,
		// Token: 0x04006763 RID: 26467
		BlendDstAlpha,
		// Token: 0x04006764 RID: 26468
		BlendSrcAlpha,
		// Token: 0x04006765 RID: 26469
		ColorTableSgi = 32976,
		// Token: 0x04006766 RID: 26470
		PostConvolutionColorTableSgi,
		// Token: 0x04006767 RID: 26471
		PostColorMatrixColorTableSgi,
		// Token: 0x04006768 RID: 26472
		MaxElementsVertices = 33000,
		// Token: 0x04006769 RID: 26473
		MaxElementsIndices,
		// Token: 0x0400676A RID: 26474
		PointSizeMin = 33062,
		// Token: 0x0400676B RID: 26475
		PointSizeMinSgis = 33062,
		// Token: 0x0400676C RID: 26476
		PointSizeMax,
		// Token: 0x0400676D RID: 26477
		PointSizeMaxSgis = 33063,
		// Token: 0x0400676E RID: 26478
		PointFadeThresholdSize,
		// Token: 0x0400676F RID: 26479
		PointFadeThresholdSizeSgis = 33064,
		// Token: 0x04006770 RID: 26480
		DistanceAttenuationSgis,
		// Token: 0x04006771 RID: 26481
		PointDistanceAttenuation = 33065,
		// Token: 0x04006772 RID: 26482
		FogFuncPointsSgis = 33067,
		// Token: 0x04006773 RID: 26483
		MaxFogFuncPointsSgis,
		// Token: 0x04006774 RID: 26484
		PackSkipVolumesSgis = 33072,
		// Token: 0x04006775 RID: 26485
		PackImageDepthSgis,
		// Token: 0x04006776 RID: 26486
		UnpackSkipVolumesSgis,
		// Token: 0x04006777 RID: 26487
		UnpackImageDepthSgis,
		// Token: 0x04006778 RID: 26488
		Texture4DSgis,
		// Token: 0x04006779 RID: 26489
		Max4DTextureSizeSgis = 33080,
		// Token: 0x0400677A RID: 26490
		PixelTexGenSgix,
		// Token: 0x0400677B RID: 26491
		PixelTileBestAlignmentSgix = 33086,
		// Token: 0x0400677C RID: 26492
		PixelTileCacheIncrementSgix,
		// Token: 0x0400677D RID: 26493
		PixelTileWidthSgix,
		// Token: 0x0400677E RID: 26494
		PixelTileHeightSgix,
		// Token: 0x0400677F RID: 26495
		PixelTileGridWidthSgix,
		// Token: 0x04006780 RID: 26496
		PixelTileGridHeightSgix,
		// Token: 0x04006781 RID: 26497
		PixelTileGridDepthSgix,
		// Token: 0x04006782 RID: 26498
		PixelTileCacheSizeSgix,
		// Token: 0x04006783 RID: 26499
		SpriteSgix = 33096,
		// Token: 0x04006784 RID: 26500
		SpriteModeSgix,
		// Token: 0x04006785 RID: 26501
		SpriteAxisSgix,
		// Token: 0x04006786 RID: 26502
		SpriteTranslationSgix,
		// Token: 0x04006787 RID: 26503
		Texture4DBindingSgis = 33103,
		// Token: 0x04006788 RID: 26504
		MaxClipmapDepthSgix = 33143,
		// Token: 0x04006789 RID: 26505
		MaxClipmapVirtualDepthSgix,
		// Token: 0x0400678A RID: 26506
		PostTextureFilterBiasRangeSgix = 33147,
		// Token: 0x0400678B RID: 26507
		PostTextureFilterScaleRangeSgix,
		// Token: 0x0400678C RID: 26508
		ReferencePlaneSgix,
		// Token: 0x0400678D RID: 26509
		ReferencePlaneEquationSgix,
		// Token: 0x0400678E RID: 26510
		IrInstrument1Sgix,
		// Token: 0x0400678F RID: 26511
		InstrumentMeasurementsSgix = 33153,
		// Token: 0x04006790 RID: 26512
		CalligraphicFragmentSgix = 33155,
		// Token: 0x04006791 RID: 26513
		FramezoomSgix = 33163,
		// Token: 0x04006792 RID: 26514
		FramezoomFactorSgix,
		// Token: 0x04006793 RID: 26515
		MaxFramezoomFactorSgix,
		// Token: 0x04006794 RID: 26516
		GenerateMipmapHint = 33170,
		// Token: 0x04006795 RID: 26517
		GenerateMipmapHintSgis = 33170,
		// Token: 0x04006796 RID: 26518
		DeformationsMaskSgix = 33174,
		// Token: 0x04006797 RID: 26519
		FogOffsetSgix = 33176,
		// Token: 0x04006798 RID: 26520
		FogOffsetValueSgix,
		// Token: 0x04006799 RID: 26521
		LightModelColorControl = 33272,
		// Token: 0x0400679A RID: 26522
		SharedTexturePaletteExt = 33275,
		// Token: 0x0400679B RID: 26523
		MajorVersion = 33307,
		// Token: 0x0400679C RID: 26524
		MinorVersion,
		// Token: 0x0400679D RID: 26525
		NumExtensions,
		// Token: 0x0400679E RID: 26526
		ContextFlags,
		// Token: 0x0400679F RID: 26527
		ProgramPipelineBinding = 33370,
		// Token: 0x040067A0 RID: 26528
		MaxViewports,
		// Token: 0x040067A1 RID: 26529
		ViewportSubpixelBits,
		// Token: 0x040067A2 RID: 26530
		ViewportBoundsRange,
		// Token: 0x040067A3 RID: 26531
		LayerProvokingVertex,
		// Token: 0x040067A4 RID: 26532
		ViewportIndexProvokingVertex,
		// Token: 0x040067A5 RID: 26533
		ConvolutionHintSgix = 33558,
		// Token: 0x040067A6 RID: 26534
		AsyncMarkerSgix = 33577,
		// Token: 0x040067A7 RID: 26535
		PixelTexGenModeSgix = 33579,
		// Token: 0x040067A8 RID: 26536
		AsyncHistogramSgix,
		// Token: 0x040067A9 RID: 26537
		MaxAsyncHistogramSgix,
		// Token: 0x040067AA RID: 26538
		PixelTextureSgis = 33619,
		// Token: 0x040067AB RID: 26539
		AsyncTexImageSgix = 33628,
		// Token: 0x040067AC RID: 26540
		AsyncDrawPixelsSgix,
		// Token: 0x040067AD RID: 26541
		AsyncReadPixelsSgix,
		// Token: 0x040067AE RID: 26542
		MaxAsyncTexImageSgix,
		// Token: 0x040067AF RID: 26543
		MaxAsyncDrawPixelsSgix,
		// Token: 0x040067B0 RID: 26544
		MaxAsyncReadPixelsSgix,
		// Token: 0x040067B1 RID: 26545
		VertexPreclipSgix = 33774,
		// Token: 0x040067B2 RID: 26546
		VertexPreclipHintSgix,
		// Token: 0x040067B3 RID: 26547
		FragmentLightingSgix = 33792,
		// Token: 0x040067B4 RID: 26548
		FragmentColorMaterialSgix,
		// Token: 0x040067B5 RID: 26549
		FragmentColorMaterialFaceSgix,
		// Token: 0x040067B6 RID: 26550
		FragmentColorMaterialParameterSgix,
		// Token: 0x040067B7 RID: 26551
		MaxFragmentLightsSgix,
		// Token: 0x040067B8 RID: 26552
		MaxActiveLightsSgix,
		// Token: 0x040067B9 RID: 26553
		LightEnvModeSgix = 33799,
		// Token: 0x040067BA RID: 26554
		FragmentLightModelLocalViewerSgix,
		// Token: 0x040067BB RID: 26555
		FragmentLightModelTwoSideSgix,
		// Token: 0x040067BC RID: 26556
		FragmentLightModelAmbientSgix,
		// Token: 0x040067BD RID: 26557
		FragmentLightModelNormalInterpolationSgix,
		// Token: 0x040067BE RID: 26558
		FragmentLight0Sgix,
		// Token: 0x040067BF RID: 26559
		PackResampleSgix = 33836,
		// Token: 0x040067C0 RID: 26560
		UnpackResampleSgix,
		// Token: 0x040067C1 RID: 26561
		CurrentFogCoord = 33875,
		// Token: 0x040067C2 RID: 26562
		FogCoordArrayType,
		// Token: 0x040067C3 RID: 26563
		FogCoordArrayStride,
		// Token: 0x040067C4 RID: 26564
		ColorSum = 33880,
		// Token: 0x040067C5 RID: 26565
		CurrentSecondaryColor,
		// Token: 0x040067C6 RID: 26566
		SecondaryColorArraySize,
		// Token: 0x040067C7 RID: 26567
		SecondaryColorArrayType,
		// Token: 0x040067C8 RID: 26568
		SecondaryColorArrayStride,
		// Token: 0x040067C9 RID: 26569
		CurrentRasterSecondaryColor = 33887,
		// Token: 0x040067CA RID: 26570
		AliasedPointSizeRange = 33901,
		// Token: 0x040067CB RID: 26571
		AliasedLineWidthRange,
		// Token: 0x040067CC RID: 26572
		ActiveTexture = 34016,
		// Token: 0x040067CD RID: 26573
		ClientActiveTexture,
		// Token: 0x040067CE RID: 26574
		MaxTextureUnits,
		// Token: 0x040067CF RID: 26575
		TransposeModelviewMatrix,
		// Token: 0x040067D0 RID: 26576
		TransposeProjectionMatrix,
		// Token: 0x040067D1 RID: 26577
		TransposeTextureMatrix,
		// Token: 0x040067D2 RID: 26578
		TransposeColorMatrix,
		// Token: 0x040067D3 RID: 26579
		MaxRenderbufferSize = 34024,
		// Token: 0x040067D4 RID: 26580
		MaxRenderbufferSizeExt = 34024,
		// Token: 0x040067D5 RID: 26581
		TextureCompressionHint = 34031,
		// Token: 0x040067D6 RID: 26582
		TextureBindingRectangle = 34038,
		// Token: 0x040067D7 RID: 26583
		MaxRectangleTextureSize = 34040,
		// Token: 0x040067D8 RID: 26584
		MaxTextureLodBias = 34045,
		// Token: 0x040067D9 RID: 26585
		TextureCubeMap = 34067,
		// Token: 0x040067DA RID: 26586
		TextureBindingCubeMap,
		// Token: 0x040067DB RID: 26587
		MaxCubeMapTextureSize = 34076,
		// Token: 0x040067DC RID: 26588
		PackSubsampleRateSgix = 34208,
		// Token: 0x040067DD RID: 26589
		UnpackSubsampleRateSgix,
		// Token: 0x040067DE RID: 26590
		VertexArrayBinding = 34229,
		// Token: 0x040067DF RID: 26591
		ProgramPointSize = 34370,
		// Token: 0x040067E0 RID: 26592
		DepthClamp = 34383,
		// Token: 0x040067E1 RID: 26593
		NumCompressedTextureFormats = 34466,
		// Token: 0x040067E2 RID: 26594
		CompressedTextureFormats,
		// Token: 0x040067E3 RID: 26595
		NumProgramBinaryFormats = 34814,
		// Token: 0x040067E4 RID: 26596
		ProgramBinaryFormats,
		// Token: 0x040067E5 RID: 26597
		StencilBackFunc,
		// Token: 0x040067E6 RID: 26598
		StencilBackFail,
		// Token: 0x040067E7 RID: 26599
		StencilBackPassDepthFail,
		// Token: 0x040067E8 RID: 26600
		StencilBackPassDepthPass,
		// Token: 0x040067E9 RID: 26601
		RgbaFloatMode = 34848,
		// Token: 0x040067EA RID: 26602
		MaxDrawBuffers = 34852,
		// Token: 0x040067EB RID: 26603
		DrawBuffer0,
		// Token: 0x040067EC RID: 26604
		DrawBuffer1,
		// Token: 0x040067ED RID: 26605
		DrawBuffer2,
		// Token: 0x040067EE RID: 26606
		DrawBuffer3,
		// Token: 0x040067EF RID: 26607
		DrawBuffer4,
		// Token: 0x040067F0 RID: 26608
		DrawBuffer5,
		// Token: 0x040067F1 RID: 26609
		DrawBuffer6,
		// Token: 0x040067F2 RID: 26610
		DrawBuffer7,
		// Token: 0x040067F3 RID: 26611
		DrawBuffer8,
		// Token: 0x040067F4 RID: 26612
		DrawBuffer9,
		// Token: 0x040067F5 RID: 26613
		DrawBuffer10,
		// Token: 0x040067F6 RID: 26614
		DrawBuffer11,
		// Token: 0x040067F7 RID: 26615
		DrawBuffer12,
		// Token: 0x040067F8 RID: 26616
		DrawBuffer13,
		// Token: 0x040067F9 RID: 26617
		DrawBuffer14,
		// Token: 0x040067FA RID: 26618
		DrawBuffer15,
		// Token: 0x040067FB RID: 26619
		BlendEquationAlpha = 34877,
		// Token: 0x040067FC RID: 26620
		TextureCubeMapSeamless = 34895,
		// Token: 0x040067FD RID: 26621
		PointSprite = 34913,
		// Token: 0x040067FE RID: 26622
		MaxVertexAttribs = 34921,
		// Token: 0x040067FF RID: 26623
		MaxTessControlInputComponents = 34924,
		// Token: 0x04006800 RID: 26624
		MaxTessEvaluationInputComponents,
		// Token: 0x04006801 RID: 26625
		MaxTextureCoords = 34929,
		// Token: 0x04006802 RID: 26626
		MaxTextureImageUnits,
		// Token: 0x04006803 RID: 26627
		ArrayBufferBinding = 34964,
		// Token: 0x04006804 RID: 26628
		ElementArrayBufferBinding,
		// Token: 0x04006805 RID: 26629
		VertexArrayBufferBinding,
		// Token: 0x04006806 RID: 26630
		NormalArrayBufferBinding,
		// Token: 0x04006807 RID: 26631
		ColorArrayBufferBinding,
		// Token: 0x04006808 RID: 26632
		IndexArrayBufferBinding,
		// Token: 0x04006809 RID: 26633
		TextureCoordArrayBufferBinding,
		// Token: 0x0400680A RID: 26634
		EdgeFlagArrayBufferBinding,
		// Token: 0x0400680B RID: 26635
		SecondaryColorArrayBufferBinding,
		// Token: 0x0400680C RID: 26636
		FogCoordArrayBufferBinding,
		// Token: 0x0400680D RID: 26637
		WeightArrayBufferBinding,
		// Token: 0x0400680E RID: 26638
		VertexAttribArrayBufferBinding,
		// Token: 0x0400680F RID: 26639
		PixelPackBufferBinding = 35053,
		// Token: 0x04006810 RID: 26640
		PixelUnpackBufferBinding = 35055,
		// Token: 0x04006811 RID: 26641
		MaxDualSourceDrawBuffers = 35068,
		// Token: 0x04006812 RID: 26642
		MaxArrayTextureLayers = 35071,
		// Token: 0x04006813 RID: 26643
		MinProgramTexelOffset = 35076,
		// Token: 0x04006814 RID: 26644
		MaxProgramTexelOffset,
		// Token: 0x04006815 RID: 26645
		SamplerBinding = 35097,
		// Token: 0x04006816 RID: 26646
		ClampVertexColor,
		// Token: 0x04006817 RID: 26647
		ClampFragmentColor,
		// Token: 0x04006818 RID: 26648
		ClampReadColor,
		// Token: 0x04006819 RID: 26649
		MaxVertexUniformBlocks = 35371,
		// Token: 0x0400681A RID: 26650
		MaxGeometryUniformBlocks,
		// Token: 0x0400681B RID: 26651
		MaxFragmentUniformBlocks,
		// Token: 0x0400681C RID: 26652
		MaxCombinedUniformBlocks,
		// Token: 0x0400681D RID: 26653
		MaxUniformBufferBindings,
		// Token: 0x0400681E RID: 26654
		MaxUniformBlockSize,
		// Token: 0x0400681F RID: 26655
		MaxCombinedVertexUniformComponents,
		// Token: 0x04006820 RID: 26656
		MaxCombinedGeometryUniformComponents,
		// Token: 0x04006821 RID: 26657
		MaxCombinedFragmentUniformComponents,
		// Token: 0x04006822 RID: 26658
		UniformBufferOffsetAlignment,
		// Token: 0x04006823 RID: 26659
		MaxFragmentUniformComponents = 35657,
		// Token: 0x04006824 RID: 26660
		MaxVertexUniformComponents,
		// Token: 0x04006825 RID: 26661
		MaxVaryingComponents,
		// Token: 0x04006826 RID: 26662
		MaxVaryingFloats = 35659,
		// Token: 0x04006827 RID: 26663
		MaxVertexTextureImageUnits,
		// Token: 0x04006828 RID: 26664
		MaxCombinedTextureImageUnits,
		// Token: 0x04006829 RID: 26665
		FragmentShaderDerivativeHint = 35723,
		// Token: 0x0400682A RID: 26666
		CurrentProgram = 35725,
		// Token: 0x0400682B RID: 26667
		ImplementationColorReadType = 35738,
		// Token: 0x0400682C RID: 26668
		ImplementationColorReadFormat,
		// Token: 0x0400682D RID: 26669
		TextureBinding1DArray = 35868,
		// Token: 0x0400682E RID: 26670
		TextureBinding2DArray,
		// Token: 0x0400682F RID: 26671
		MaxGeometryTextureImageUnits = 35881,
		// Token: 0x04006830 RID: 26672
		TextureBuffer,
		// Token: 0x04006831 RID: 26673
		MaxTextureBufferSize,
		// Token: 0x04006832 RID: 26674
		TextureBindingBuffer,
		// Token: 0x04006833 RID: 26675
		TextureBufferDataStoreBinding,
		// Token: 0x04006834 RID: 26676
		SampleShading = 35894,
		// Token: 0x04006835 RID: 26677
		MinSampleShadingValue,
		// Token: 0x04006836 RID: 26678
		MaxTransformFeedbackSeparateComponents = 35968,
		// Token: 0x04006837 RID: 26679
		MaxTransformFeedbackInterleavedComponents = 35978,
		// Token: 0x04006838 RID: 26680
		MaxTransformFeedbackSeparateAttribs,
		// Token: 0x04006839 RID: 26681
		StencilBackRef = 36003,
		// Token: 0x0400683A RID: 26682
		StencilBackValueMask,
		// Token: 0x0400683B RID: 26683
		StencilBackWritemask,
		// Token: 0x0400683C RID: 26684
		DrawFramebufferBinding,
		// Token: 0x0400683D RID: 26685
		FramebufferBinding = 36006,
		// Token: 0x0400683E RID: 26686
		FramebufferBindingExt = 36006,
		// Token: 0x0400683F RID: 26687
		RenderbufferBinding,
		// Token: 0x04006840 RID: 26688
		RenderbufferBindingExt = 36007,
		// Token: 0x04006841 RID: 26689
		ReadFramebufferBinding = 36010,
		// Token: 0x04006842 RID: 26690
		MaxColorAttachments = 36063,
		// Token: 0x04006843 RID: 26691
		MaxColorAttachmentsExt = 36063,
		// Token: 0x04006844 RID: 26692
		MaxSamples = 36183,
		// Token: 0x04006845 RID: 26693
		FramebufferSrgb = 36281,
		// Token: 0x04006846 RID: 26694
		MaxGeometryVaryingComponents = 36317,
		// Token: 0x04006847 RID: 26695
		MaxVertexVaryingComponents,
		// Token: 0x04006848 RID: 26696
		MaxGeometryUniformComponents,
		// Token: 0x04006849 RID: 26697
		MaxGeometryOutputVertices,
		// Token: 0x0400684A RID: 26698
		MaxGeometryTotalOutputComponents,
		// Token: 0x0400684B RID: 26699
		MaxSubroutines = 36327,
		// Token: 0x0400684C RID: 26700
		MaxSubroutineUniformLocations,
		// Token: 0x0400684D RID: 26701
		ShaderBinaryFormats = 36344,
		// Token: 0x0400684E RID: 26702
		NumShaderBinaryFormats,
		// Token: 0x0400684F RID: 26703
		ShaderCompiler,
		// Token: 0x04006850 RID: 26704
		MaxVertexUniformVectors,
		// Token: 0x04006851 RID: 26705
		MaxVaryingVectors,
		// Token: 0x04006852 RID: 26706
		MaxFragmentUniformVectors,
		// Token: 0x04006853 RID: 26707
		MaxCombinedTessControlUniformComponents = 36382,
		// Token: 0x04006854 RID: 26708
		MaxCombinedTessEvaluationUniformComponents,
		// Token: 0x04006855 RID: 26709
		TransformFeedbackBufferPaused = 36387,
		// Token: 0x04006856 RID: 26710
		TransformFeedbackBufferActive,
		// Token: 0x04006857 RID: 26711
		TransformFeedbackBinding,
		// Token: 0x04006858 RID: 26712
		Timestamp = 36392,
		// Token: 0x04006859 RID: 26713
		QuadsFollowProvokingVertexConvention = 36428,
		// Token: 0x0400685A RID: 26714
		ProvokingVertex = 36431,
		// Token: 0x0400685B RID: 26715
		SampleMask = 36433,
		// Token: 0x0400685C RID: 26716
		MaxSampleMaskWords = 36441,
		// Token: 0x0400685D RID: 26717
		MaxGeometryShaderInvocations,
		// Token: 0x0400685E RID: 26718
		MinFragmentInterpolationOffset,
		// Token: 0x0400685F RID: 26719
		MaxFragmentInterpolationOffset,
		// Token: 0x04006860 RID: 26720
		FragmentInterpolationOffsetBits,
		// Token: 0x04006861 RID: 26721
		MinProgramTextureGatherOffset,
		// Token: 0x04006862 RID: 26722
		MaxProgramTextureGatherOffset,
		// Token: 0x04006863 RID: 26723
		MaxTransformFeedbackBuffers = 36464,
		// Token: 0x04006864 RID: 26724
		MaxVertexStreams,
		// Token: 0x04006865 RID: 26725
		PatchVertices,
		// Token: 0x04006866 RID: 26726
		PatchDefaultInnerLevel,
		// Token: 0x04006867 RID: 26727
		PatchDefaultOuterLevel,
		// Token: 0x04006868 RID: 26728
		MaxPatchVertices = 36477,
		// Token: 0x04006869 RID: 26729
		MaxTessGenLevel,
		// Token: 0x0400686A RID: 26730
		MaxTessControlUniformComponents,
		// Token: 0x0400686B RID: 26731
		MaxTessEvaluationUniformComponents,
		// Token: 0x0400686C RID: 26732
		MaxTessControlTextureImageUnits,
		// Token: 0x0400686D RID: 26733
		MaxTessEvaluationTextureImageUnits,
		// Token: 0x0400686E RID: 26734
		MaxTessControlOutputComponents,
		// Token: 0x0400686F RID: 26735
		MaxTessPatchComponents,
		// Token: 0x04006870 RID: 26736
		MaxTessControlTotalOutputComponents,
		// Token: 0x04006871 RID: 26737
		MaxTessEvaluationOutputComponents,
		// Token: 0x04006872 RID: 26738
		MaxTessControlUniformBlocks = 36489,
		// Token: 0x04006873 RID: 26739
		MaxTessEvaluationUniformBlocks,
		// Token: 0x04006874 RID: 26740
		DrawIndirectBufferBinding = 36675,
		// Token: 0x04006875 RID: 26741
		MaxVertexImageUniforms = 37066,
		// Token: 0x04006876 RID: 26742
		MaxTessControlImageUniforms,
		// Token: 0x04006877 RID: 26743
		MaxTessEvaluationImageUniforms,
		// Token: 0x04006878 RID: 26744
		MaxGeometryImageUniforms,
		// Token: 0x04006879 RID: 26745
		MaxFragmentImageUniforms,
		// Token: 0x0400687A RID: 26746
		MaxCombinedImageUniforms,
		// Token: 0x0400687B RID: 26747
		TextureBinding2DMultisample = 37124,
		// Token: 0x0400687C RID: 26748
		TextureBinding2DMultisampleArray,
		// Token: 0x0400687D RID: 26749
		MaxColorTextureSamples = 37134,
		// Token: 0x0400687E RID: 26750
		MaxDepthTextureSamples,
		// Token: 0x0400687F RID: 26751
		MaxIntegerSamples,
		// Token: 0x04006880 RID: 26752
		MaxVertexOutputComponents = 37154,
		// Token: 0x04006881 RID: 26753
		MaxGeometryInputComponents,
		// Token: 0x04006882 RID: 26754
		MaxGeometryOutputComponents,
		// Token: 0x04006883 RID: 26755
		MaxFragmentInputComponents,
		// Token: 0x04006884 RID: 26756
		MaxComputeImageUniforms = 37309
	}
}
