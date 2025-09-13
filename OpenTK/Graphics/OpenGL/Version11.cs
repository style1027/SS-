using System;

namespace OpenTK.Graphics.OpenGL
{
	// Token: 0x02000494 RID: 1172
	public enum Version11
	{
		// Token: 0x0400439C RID: 17308
		False,
		// Token: 0x0400439D RID: 17309
		NoError = 0,
		// Token: 0x0400439E RID: 17310
		None = 0,
		// Token: 0x0400439F RID: 17311
		Zero = 0,
		// Token: 0x040043A0 RID: 17312
		Points = 0,
		// Token: 0x040043A1 RID: 17313
		ClientPixelStoreBit,
		// Token: 0x040043A2 RID: 17314
		CurrentBit = 1,
		// Token: 0x040043A3 RID: 17315
		ClientVertexArrayBit,
		// Token: 0x040043A4 RID: 17316
		PointBit = 2,
		// Token: 0x040043A5 RID: 17317
		LineBit = 4,
		// Token: 0x040043A6 RID: 17318
		PolygonBit = 8,
		// Token: 0x040043A7 RID: 17319
		PolygonStippleBit = 16,
		// Token: 0x040043A8 RID: 17320
		PixelModeBit = 32,
		// Token: 0x040043A9 RID: 17321
		LightingBit = 64,
		// Token: 0x040043AA RID: 17322
		FogBit = 128,
		// Token: 0x040043AB RID: 17323
		DepthBufferBit = 256,
		// Token: 0x040043AC RID: 17324
		AccumBufferBit = 512,
		// Token: 0x040043AD RID: 17325
		StencilBufferBit = 1024,
		// Token: 0x040043AE RID: 17326
		ViewportBit = 2048,
		// Token: 0x040043AF RID: 17327
		TransformBit = 4096,
		// Token: 0x040043B0 RID: 17328
		EnableBit = 8192,
		// Token: 0x040043B1 RID: 17329
		ColorBufferBit = 16384,
		// Token: 0x040043B2 RID: 17330
		HintBit = 32768,
		// Token: 0x040043B3 RID: 17331
		Lines = 1,
		// Token: 0x040043B4 RID: 17332
		EvalBit = 65536,
		// Token: 0x040043B5 RID: 17333
		LineLoop = 2,
		// Token: 0x040043B6 RID: 17334
		ListBit = 131072,
		// Token: 0x040043B7 RID: 17335
		LineStrip = 3,
		// Token: 0x040043B8 RID: 17336
		Triangles,
		// Token: 0x040043B9 RID: 17337
		TextureBit = 262144,
		// Token: 0x040043BA RID: 17338
		TriangleStrip = 5,
		// Token: 0x040043BB RID: 17339
		TriangleFan,
		// Token: 0x040043BC RID: 17340
		Quads,
		// Token: 0x040043BD RID: 17341
		QuadStrip,
		// Token: 0x040043BE RID: 17342
		ScissorBit = 524288,
		// Token: 0x040043BF RID: 17343
		Polygon = 9,
		// Token: 0x040043C0 RID: 17344
		Accum = 256,
		// Token: 0x040043C1 RID: 17345
		Load,
		// Token: 0x040043C2 RID: 17346
		Return,
		// Token: 0x040043C3 RID: 17347
		Mult,
		// Token: 0x040043C4 RID: 17348
		Add,
		// Token: 0x040043C5 RID: 17349
		Never = 512,
		// Token: 0x040043C6 RID: 17350
		Less,
		// Token: 0x040043C7 RID: 17351
		Equal,
		// Token: 0x040043C8 RID: 17352
		Lequal,
		// Token: 0x040043C9 RID: 17353
		Greater,
		// Token: 0x040043CA RID: 17354
		Notequal,
		// Token: 0x040043CB RID: 17355
		Gequal,
		// Token: 0x040043CC RID: 17356
		Always,
		// Token: 0x040043CD RID: 17357
		SrcColor = 768,
		// Token: 0x040043CE RID: 17358
		OneMinusSrcColor,
		// Token: 0x040043CF RID: 17359
		SrcAlpha,
		// Token: 0x040043D0 RID: 17360
		OneMinusSrcAlpha,
		// Token: 0x040043D1 RID: 17361
		DstAlpha,
		// Token: 0x040043D2 RID: 17362
		OneMinusDstAlpha,
		// Token: 0x040043D3 RID: 17363
		DstColor,
		// Token: 0x040043D4 RID: 17364
		OneMinusDstColor,
		// Token: 0x040043D5 RID: 17365
		SrcAlphaSaturate,
		// Token: 0x040043D6 RID: 17366
		FrontLeft = 1024,
		// Token: 0x040043D7 RID: 17367
		FrontRight,
		// Token: 0x040043D8 RID: 17368
		BackLeft,
		// Token: 0x040043D9 RID: 17369
		BackRight,
		// Token: 0x040043DA RID: 17370
		Front,
		// Token: 0x040043DB RID: 17371
		Back,
		// Token: 0x040043DC RID: 17372
		Left,
		// Token: 0x040043DD RID: 17373
		Right,
		// Token: 0x040043DE RID: 17374
		FrontAndBack,
		// Token: 0x040043DF RID: 17375
		Aux0,
		// Token: 0x040043E0 RID: 17376
		Aux1,
		// Token: 0x040043E1 RID: 17377
		Aux2,
		// Token: 0x040043E2 RID: 17378
		Aux3,
		// Token: 0x040043E3 RID: 17379
		InvalidEnum = 1280,
		// Token: 0x040043E4 RID: 17380
		InvalidValue,
		// Token: 0x040043E5 RID: 17381
		InvalidOperation,
		// Token: 0x040043E6 RID: 17382
		StackOverflow,
		// Token: 0x040043E7 RID: 17383
		StackUnderflow,
		// Token: 0x040043E8 RID: 17384
		OutOfMemory,
		// Token: 0x040043E9 RID: 17385
		Gl2D = 1536,
		// Token: 0x040043EA RID: 17386
		Gl3D,
		// Token: 0x040043EB RID: 17387
		Gl3DColor,
		// Token: 0x040043EC RID: 17388
		Gl3DColorTexture,
		// Token: 0x040043ED RID: 17389
		Gl4DColorTexture,
		// Token: 0x040043EE RID: 17390
		PassThroughToken = 1792,
		// Token: 0x040043EF RID: 17391
		PointToken,
		// Token: 0x040043F0 RID: 17392
		LineToken,
		// Token: 0x040043F1 RID: 17393
		PolygonToken,
		// Token: 0x040043F2 RID: 17394
		BitmapToken,
		// Token: 0x040043F3 RID: 17395
		DrawPixelToken,
		// Token: 0x040043F4 RID: 17396
		CopyPixelToken,
		// Token: 0x040043F5 RID: 17397
		LineResetToken,
		// Token: 0x040043F6 RID: 17398
		Exp = 2048,
		// Token: 0x040043F7 RID: 17399
		Exp2,
		// Token: 0x040043F8 RID: 17400
		Cw = 2304,
		// Token: 0x040043F9 RID: 17401
		Ccw,
		// Token: 0x040043FA RID: 17402
		Coeff = 2560,
		// Token: 0x040043FB RID: 17403
		Order,
		// Token: 0x040043FC RID: 17404
		Domain,
		// Token: 0x040043FD RID: 17405
		CurrentColor = 2816,
		// Token: 0x040043FE RID: 17406
		CurrentIndex,
		// Token: 0x040043FF RID: 17407
		CurrentNormal,
		// Token: 0x04004400 RID: 17408
		CurrentTextureCoords,
		// Token: 0x04004401 RID: 17409
		CurrentRasterColor,
		// Token: 0x04004402 RID: 17410
		CurrentRasterIndex,
		// Token: 0x04004403 RID: 17411
		CurrentRasterTextureCoords,
		// Token: 0x04004404 RID: 17412
		CurrentRasterPosition,
		// Token: 0x04004405 RID: 17413
		CurrentRasterPositionValid,
		// Token: 0x04004406 RID: 17414
		CurrentRasterDistance,
		// Token: 0x04004407 RID: 17415
		PointSmooth = 2832,
		// Token: 0x04004408 RID: 17416
		PointSize,
		// Token: 0x04004409 RID: 17417
		PointSizeRange,
		// Token: 0x0400440A RID: 17418
		PointSizeGranularity,
		// Token: 0x0400440B RID: 17419
		LineSmooth = 2848,
		// Token: 0x0400440C RID: 17420
		LineWidth,
		// Token: 0x0400440D RID: 17421
		LineWidthRange,
		// Token: 0x0400440E RID: 17422
		LineWidthGranularity,
		// Token: 0x0400440F RID: 17423
		LineStipple,
		// Token: 0x04004410 RID: 17424
		LineStipplePattern,
		// Token: 0x04004411 RID: 17425
		LineStippleRepeat,
		// Token: 0x04004412 RID: 17426
		ListMode = 2864,
		// Token: 0x04004413 RID: 17427
		MaxListNesting,
		// Token: 0x04004414 RID: 17428
		ListBase,
		// Token: 0x04004415 RID: 17429
		ListIndex,
		// Token: 0x04004416 RID: 17430
		PolygonMode = 2880,
		// Token: 0x04004417 RID: 17431
		PolygonSmooth,
		// Token: 0x04004418 RID: 17432
		PolygonStipple,
		// Token: 0x04004419 RID: 17433
		EdgeFlag,
		// Token: 0x0400441A RID: 17434
		CullFace,
		// Token: 0x0400441B RID: 17435
		CullFaceMode,
		// Token: 0x0400441C RID: 17436
		FrontFace,
		// Token: 0x0400441D RID: 17437
		Lighting = 2896,
		// Token: 0x0400441E RID: 17438
		LightModelLocalViewer,
		// Token: 0x0400441F RID: 17439
		LightModelTwoSide,
		// Token: 0x04004420 RID: 17440
		LightModelAmbient,
		// Token: 0x04004421 RID: 17441
		ShadeModel,
		// Token: 0x04004422 RID: 17442
		ColorMaterialFace,
		// Token: 0x04004423 RID: 17443
		ColorMaterialParameter,
		// Token: 0x04004424 RID: 17444
		ColorMaterial,
		// Token: 0x04004425 RID: 17445
		Fog = 2912,
		// Token: 0x04004426 RID: 17446
		FogIndex,
		// Token: 0x04004427 RID: 17447
		FogDensity,
		// Token: 0x04004428 RID: 17448
		FogStart,
		// Token: 0x04004429 RID: 17449
		FogEnd,
		// Token: 0x0400442A RID: 17450
		FogMode,
		// Token: 0x0400442B RID: 17451
		FogColor,
		// Token: 0x0400442C RID: 17452
		DepthRange = 2928,
		// Token: 0x0400442D RID: 17453
		DepthTest,
		// Token: 0x0400442E RID: 17454
		DepthWritemask,
		// Token: 0x0400442F RID: 17455
		DepthClearValue,
		// Token: 0x04004430 RID: 17456
		DepthFunc,
		// Token: 0x04004431 RID: 17457
		AccumClearValue = 2944,
		// Token: 0x04004432 RID: 17458
		StencilTest = 2960,
		// Token: 0x04004433 RID: 17459
		StencilClearValue,
		// Token: 0x04004434 RID: 17460
		StencilFunc,
		// Token: 0x04004435 RID: 17461
		StencilValueMask,
		// Token: 0x04004436 RID: 17462
		StencilFail,
		// Token: 0x04004437 RID: 17463
		StencilPassDepthFail,
		// Token: 0x04004438 RID: 17464
		StencilPassDepthPass,
		// Token: 0x04004439 RID: 17465
		StencilRef,
		// Token: 0x0400443A RID: 17466
		StencilWritemask,
		// Token: 0x0400443B RID: 17467
		MatrixMode = 2976,
		// Token: 0x0400443C RID: 17468
		Normalize,
		// Token: 0x0400443D RID: 17469
		Viewport,
		// Token: 0x0400443E RID: 17470
		ModelviewStackDepth,
		// Token: 0x0400443F RID: 17471
		ProjectionStackDepth,
		// Token: 0x04004440 RID: 17472
		TextureStackDepth,
		// Token: 0x04004441 RID: 17473
		ModelviewMatrix,
		// Token: 0x04004442 RID: 17474
		ProjectionMatrix,
		// Token: 0x04004443 RID: 17475
		TextureMatrix,
		// Token: 0x04004444 RID: 17476
		AttribStackDepth = 2992,
		// Token: 0x04004445 RID: 17477
		ClientAttribStackDepth,
		// Token: 0x04004446 RID: 17478
		AlphaTest = 3008,
		// Token: 0x04004447 RID: 17479
		AlphaTestFunc,
		// Token: 0x04004448 RID: 17480
		AlphaTestRef,
		// Token: 0x04004449 RID: 17481
		Dither = 3024,
		// Token: 0x0400444A RID: 17482
		BlendDst = 3040,
		// Token: 0x0400444B RID: 17483
		BlendSrc,
		// Token: 0x0400444C RID: 17484
		Blend,
		// Token: 0x0400444D RID: 17485
		LogicOpMode = 3056,
		// Token: 0x0400444E RID: 17486
		IndexLogicOp,
		// Token: 0x0400444F RID: 17487
		LogicOp = 3057,
		// Token: 0x04004450 RID: 17488
		ColorLogicOp,
		// Token: 0x04004451 RID: 17489
		AuxBuffers = 3072,
		// Token: 0x04004452 RID: 17490
		DrawBuffer,
		// Token: 0x04004453 RID: 17491
		ReadBuffer,
		// Token: 0x04004454 RID: 17492
		ScissorBox = 3088,
		// Token: 0x04004455 RID: 17493
		ScissorTest,
		// Token: 0x04004456 RID: 17494
		IndexClearValue = 3104,
		// Token: 0x04004457 RID: 17495
		IndexWritemask,
		// Token: 0x04004458 RID: 17496
		ColorClearValue,
		// Token: 0x04004459 RID: 17497
		ColorWritemask,
		// Token: 0x0400445A RID: 17498
		IndexMode = 3120,
		// Token: 0x0400445B RID: 17499
		RgbaMode,
		// Token: 0x0400445C RID: 17500
		Doublebuffer,
		// Token: 0x0400445D RID: 17501
		Stereo,
		// Token: 0x0400445E RID: 17502
		RenderMode = 3136,
		// Token: 0x0400445F RID: 17503
		PerspectiveCorrectionHint = 3152,
		// Token: 0x04004460 RID: 17504
		PointSmoothHint,
		// Token: 0x04004461 RID: 17505
		LineSmoothHint,
		// Token: 0x04004462 RID: 17506
		PolygonSmoothHint,
		// Token: 0x04004463 RID: 17507
		FogHint,
		// Token: 0x04004464 RID: 17508
		TextureGenS = 3168,
		// Token: 0x04004465 RID: 17509
		TextureGenT,
		// Token: 0x04004466 RID: 17510
		TextureGenR,
		// Token: 0x04004467 RID: 17511
		TextureGenQ,
		// Token: 0x04004468 RID: 17512
		PixelMapIToI = 3184,
		// Token: 0x04004469 RID: 17513
		PixelMapSToS,
		// Token: 0x0400446A RID: 17514
		PixelMapIToR,
		// Token: 0x0400446B RID: 17515
		PixelMapIToG,
		// Token: 0x0400446C RID: 17516
		PixelMapIToB,
		// Token: 0x0400446D RID: 17517
		PixelMapIToA,
		// Token: 0x0400446E RID: 17518
		PixelMapRToR,
		// Token: 0x0400446F RID: 17519
		PixelMapGToG,
		// Token: 0x04004470 RID: 17520
		PixelMapBToB,
		// Token: 0x04004471 RID: 17521
		PixelMapAToA,
		// Token: 0x04004472 RID: 17522
		PixelMapIToISize = 3248,
		// Token: 0x04004473 RID: 17523
		PixelMapSToSSize,
		// Token: 0x04004474 RID: 17524
		PixelMapIToRSize,
		// Token: 0x04004475 RID: 17525
		PixelMapIToGSize,
		// Token: 0x04004476 RID: 17526
		PixelMapIToBSize,
		// Token: 0x04004477 RID: 17527
		PixelMapIToASize,
		// Token: 0x04004478 RID: 17528
		PixelMapRToRSize,
		// Token: 0x04004479 RID: 17529
		PixelMapGToGSize,
		// Token: 0x0400447A RID: 17530
		PixelMapBToBSize,
		// Token: 0x0400447B RID: 17531
		PixelMapAToASize,
		// Token: 0x0400447C RID: 17532
		UnpackSwapBytes = 3312,
		// Token: 0x0400447D RID: 17533
		UnpackLsbFirst,
		// Token: 0x0400447E RID: 17534
		UnpackRowLength,
		// Token: 0x0400447F RID: 17535
		UnpackSkipRows,
		// Token: 0x04004480 RID: 17536
		UnpackSkipPixels,
		// Token: 0x04004481 RID: 17537
		UnpackAlignment,
		// Token: 0x04004482 RID: 17538
		PackSwapBytes = 3328,
		// Token: 0x04004483 RID: 17539
		PackLsbFirst,
		// Token: 0x04004484 RID: 17540
		PackRowLength,
		// Token: 0x04004485 RID: 17541
		PackSkipRows,
		// Token: 0x04004486 RID: 17542
		PackSkipPixels,
		// Token: 0x04004487 RID: 17543
		PackAlignment,
		// Token: 0x04004488 RID: 17544
		MapColor = 3344,
		// Token: 0x04004489 RID: 17545
		MapStencil,
		// Token: 0x0400448A RID: 17546
		IndexShift,
		// Token: 0x0400448B RID: 17547
		IndexOffset,
		// Token: 0x0400448C RID: 17548
		RedScale,
		// Token: 0x0400448D RID: 17549
		RedBias,
		// Token: 0x0400448E RID: 17550
		ZoomX,
		// Token: 0x0400448F RID: 17551
		ZoomY,
		// Token: 0x04004490 RID: 17552
		GreenScale,
		// Token: 0x04004491 RID: 17553
		GreenBias,
		// Token: 0x04004492 RID: 17554
		BlueScale,
		// Token: 0x04004493 RID: 17555
		BlueBias,
		// Token: 0x04004494 RID: 17556
		AlphaScale,
		// Token: 0x04004495 RID: 17557
		AlphaBias,
		// Token: 0x04004496 RID: 17558
		DepthScale,
		// Token: 0x04004497 RID: 17559
		DepthBias,
		// Token: 0x04004498 RID: 17560
		MaxEvalOrder = 3376,
		// Token: 0x04004499 RID: 17561
		MaxLights,
		// Token: 0x0400449A RID: 17562
		MaxClipPlanes,
		// Token: 0x0400449B RID: 17563
		MaxTextureSize,
		// Token: 0x0400449C RID: 17564
		MaxPixelMapTable,
		// Token: 0x0400449D RID: 17565
		MaxAttribStackDepth,
		// Token: 0x0400449E RID: 17566
		MaxModelviewStackDepth,
		// Token: 0x0400449F RID: 17567
		MaxNameStackDepth,
		// Token: 0x040044A0 RID: 17568
		MaxProjectionStackDepth,
		// Token: 0x040044A1 RID: 17569
		MaxTextureStackDepth,
		// Token: 0x040044A2 RID: 17570
		MaxViewportDims,
		// Token: 0x040044A3 RID: 17571
		MaxClientAttribStackDepth,
		// Token: 0x040044A4 RID: 17572
		SubpixelBits = 3408,
		// Token: 0x040044A5 RID: 17573
		IndexBits,
		// Token: 0x040044A6 RID: 17574
		RedBits,
		// Token: 0x040044A7 RID: 17575
		GreenBits,
		// Token: 0x040044A8 RID: 17576
		BlueBits,
		// Token: 0x040044A9 RID: 17577
		AlphaBits,
		// Token: 0x040044AA RID: 17578
		DepthBits,
		// Token: 0x040044AB RID: 17579
		StencilBits,
		// Token: 0x040044AC RID: 17580
		AccumRedBits,
		// Token: 0x040044AD RID: 17581
		AccumGreenBits,
		// Token: 0x040044AE RID: 17582
		AccumBlueBits,
		// Token: 0x040044AF RID: 17583
		AccumAlphaBits,
		// Token: 0x040044B0 RID: 17584
		NameStackDepth = 3440,
		// Token: 0x040044B1 RID: 17585
		AutoNormal = 3456,
		// Token: 0x040044B2 RID: 17586
		Map1Color4 = 3472,
		// Token: 0x040044B3 RID: 17587
		Map1Index,
		// Token: 0x040044B4 RID: 17588
		Map1Normal,
		// Token: 0x040044B5 RID: 17589
		Map1TextureCoord1,
		// Token: 0x040044B6 RID: 17590
		Map1TextureCoord2,
		// Token: 0x040044B7 RID: 17591
		Map1TextureCoord3,
		// Token: 0x040044B8 RID: 17592
		Map1TextureCoord4,
		// Token: 0x040044B9 RID: 17593
		Map1Vertex3,
		// Token: 0x040044BA RID: 17594
		Map1Vertex4,
		// Token: 0x040044BB RID: 17595
		Map2Color4 = 3504,
		// Token: 0x040044BC RID: 17596
		Map2Index,
		// Token: 0x040044BD RID: 17597
		Map2Normal,
		// Token: 0x040044BE RID: 17598
		Map2TextureCoord1,
		// Token: 0x040044BF RID: 17599
		Map2TextureCoord2,
		// Token: 0x040044C0 RID: 17600
		Map2TextureCoord3,
		// Token: 0x040044C1 RID: 17601
		Map2TextureCoord4,
		// Token: 0x040044C2 RID: 17602
		Map2Vertex3,
		// Token: 0x040044C3 RID: 17603
		Map2Vertex4,
		// Token: 0x040044C4 RID: 17604
		Map1GridDomain = 3536,
		// Token: 0x040044C5 RID: 17605
		Map1GridSegments,
		// Token: 0x040044C6 RID: 17606
		Map2GridDomain,
		// Token: 0x040044C7 RID: 17607
		Map2GridSegments,
		// Token: 0x040044C8 RID: 17608
		Texture1D = 3552,
		// Token: 0x040044C9 RID: 17609
		Texture2D,
		// Token: 0x040044CA RID: 17610
		FeedbackBufferPointer = 3568,
		// Token: 0x040044CB RID: 17611
		FeedbackBufferSize,
		// Token: 0x040044CC RID: 17612
		FeedbackBufferType,
		// Token: 0x040044CD RID: 17613
		SelectionBufferPointer,
		// Token: 0x040044CE RID: 17614
		SelectionBufferSize,
		// Token: 0x040044CF RID: 17615
		TextureWidth = 4096,
		// Token: 0x040044D0 RID: 17616
		TextureHeight,
		// Token: 0x040044D1 RID: 17617
		TextureComponents = 4099,
		// Token: 0x040044D2 RID: 17618
		TextureInternalFormat = 4099,
		// Token: 0x040044D3 RID: 17619
		TextureBorderColor,
		// Token: 0x040044D4 RID: 17620
		TextureBorder,
		// Token: 0x040044D5 RID: 17621
		DontCare = 4352,
		// Token: 0x040044D6 RID: 17622
		Fastest,
		// Token: 0x040044D7 RID: 17623
		Nicest,
		// Token: 0x040044D8 RID: 17624
		Ambient = 4608,
		// Token: 0x040044D9 RID: 17625
		Diffuse,
		// Token: 0x040044DA RID: 17626
		Specular,
		// Token: 0x040044DB RID: 17627
		Position,
		// Token: 0x040044DC RID: 17628
		SpotDirection,
		// Token: 0x040044DD RID: 17629
		SpotExponent,
		// Token: 0x040044DE RID: 17630
		SpotCutoff,
		// Token: 0x040044DF RID: 17631
		ConstantAttenuation,
		// Token: 0x040044E0 RID: 17632
		LinearAttenuation,
		// Token: 0x040044E1 RID: 17633
		QuadraticAttenuation,
		// Token: 0x040044E2 RID: 17634
		Compile = 4864,
		// Token: 0x040044E3 RID: 17635
		CompileAndExecute,
		// Token: 0x040044E4 RID: 17636
		Byte = 5120,
		// Token: 0x040044E5 RID: 17637
		UnsignedByte,
		// Token: 0x040044E6 RID: 17638
		Short,
		// Token: 0x040044E7 RID: 17639
		UnsignedShort,
		// Token: 0x040044E8 RID: 17640
		Int,
		// Token: 0x040044E9 RID: 17641
		UnsignedInt,
		// Token: 0x040044EA RID: 17642
		Float,
		// Token: 0x040044EB RID: 17643
		Gl2Bytes,
		// Token: 0x040044EC RID: 17644
		Gl3Bytes,
		// Token: 0x040044ED RID: 17645
		Gl4Bytes,
		// Token: 0x040044EE RID: 17646
		Double,
		// Token: 0x040044EF RID: 17647
		Clear = 5376,
		// Token: 0x040044F0 RID: 17648
		And,
		// Token: 0x040044F1 RID: 17649
		AndReverse,
		// Token: 0x040044F2 RID: 17650
		Copy,
		// Token: 0x040044F3 RID: 17651
		AndInverted,
		// Token: 0x040044F4 RID: 17652
		Noop,
		// Token: 0x040044F5 RID: 17653
		Xor,
		// Token: 0x040044F6 RID: 17654
		Or,
		// Token: 0x040044F7 RID: 17655
		Nor,
		// Token: 0x040044F8 RID: 17656
		Equiv,
		// Token: 0x040044F9 RID: 17657
		Invert,
		// Token: 0x040044FA RID: 17658
		OrReverse,
		// Token: 0x040044FB RID: 17659
		CopyInverted,
		// Token: 0x040044FC RID: 17660
		OrInverted,
		// Token: 0x040044FD RID: 17661
		Nand,
		// Token: 0x040044FE RID: 17662
		Set,
		// Token: 0x040044FF RID: 17663
		Emission = 5632,
		// Token: 0x04004500 RID: 17664
		Shininess,
		// Token: 0x04004501 RID: 17665
		AmbientAndDiffuse,
		// Token: 0x04004502 RID: 17666
		ColorIndexes,
		// Token: 0x04004503 RID: 17667
		Modelview = 5888,
		// Token: 0x04004504 RID: 17668
		Projection,
		// Token: 0x04004505 RID: 17669
		Texture,
		// Token: 0x04004506 RID: 17670
		Color = 6144,
		// Token: 0x04004507 RID: 17671
		Depth,
		// Token: 0x04004508 RID: 17672
		Stencil,
		// Token: 0x04004509 RID: 17673
		ColorIndex = 6400,
		// Token: 0x0400450A RID: 17674
		StencilIndex,
		// Token: 0x0400450B RID: 17675
		DepthComponent,
		// Token: 0x0400450C RID: 17676
		Red,
		// Token: 0x0400450D RID: 17677
		Green,
		// Token: 0x0400450E RID: 17678
		Blue,
		// Token: 0x0400450F RID: 17679
		Alpha,
		// Token: 0x04004510 RID: 17680
		Rgb,
		// Token: 0x04004511 RID: 17681
		Rgba,
		// Token: 0x04004512 RID: 17682
		Luminance,
		// Token: 0x04004513 RID: 17683
		LuminanceAlpha,
		// Token: 0x04004514 RID: 17684
		Bitmap = 6656,
		// Token: 0x04004515 RID: 17685
		Point = 6912,
		// Token: 0x04004516 RID: 17686
		Line,
		// Token: 0x04004517 RID: 17687
		Fill,
		// Token: 0x04004518 RID: 17688
		Render = 7168,
		// Token: 0x04004519 RID: 17689
		Feedback,
		// Token: 0x0400451A RID: 17690
		Select,
		// Token: 0x0400451B RID: 17691
		Flat = 7424,
		// Token: 0x0400451C RID: 17692
		Smooth,
		// Token: 0x0400451D RID: 17693
		Keep = 7680,
		// Token: 0x0400451E RID: 17694
		Replace,
		// Token: 0x0400451F RID: 17695
		Incr,
		// Token: 0x04004520 RID: 17696
		Decr,
		// Token: 0x04004521 RID: 17697
		Vendor = 7936,
		// Token: 0x04004522 RID: 17698
		Renderer,
		// Token: 0x04004523 RID: 17699
		Version,
		// Token: 0x04004524 RID: 17700
		Extensions,
		// Token: 0x04004525 RID: 17701
		S = 8192,
		// Token: 0x04004526 RID: 17702
		T,
		// Token: 0x04004527 RID: 17703
		R,
		// Token: 0x04004528 RID: 17704
		Q,
		// Token: 0x04004529 RID: 17705
		Modulate = 8448,
		// Token: 0x0400452A RID: 17706
		Decal,
		// Token: 0x0400452B RID: 17707
		TextureEnvMode = 8704,
		// Token: 0x0400452C RID: 17708
		TextureEnvColor,
		// Token: 0x0400452D RID: 17709
		TextureEnv = 8960,
		// Token: 0x0400452E RID: 17710
		EyeLinear = 9216,
		// Token: 0x0400452F RID: 17711
		ObjectLinear,
		// Token: 0x04004530 RID: 17712
		SphereMap,
		// Token: 0x04004531 RID: 17713
		TextureGenMode = 9472,
		// Token: 0x04004532 RID: 17714
		ObjectPlane,
		// Token: 0x04004533 RID: 17715
		EyePlane,
		// Token: 0x04004534 RID: 17716
		Nearest = 9728,
		// Token: 0x04004535 RID: 17717
		Linear,
		// Token: 0x04004536 RID: 17718
		NearestMipmapNearest = 9984,
		// Token: 0x04004537 RID: 17719
		LinearMipmapNearest,
		// Token: 0x04004538 RID: 17720
		NearestMipmapLinear,
		// Token: 0x04004539 RID: 17721
		LinearMipmapLinear,
		// Token: 0x0400453A RID: 17722
		TextureMagFilter = 10240,
		// Token: 0x0400453B RID: 17723
		TextureMinFilter,
		// Token: 0x0400453C RID: 17724
		TextureWrapS,
		// Token: 0x0400453D RID: 17725
		TextureWrapT,
		// Token: 0x0400453E RID: 17726
		Clamp = 10496,
		// Token: 0x0400453F RID: 17727
		Repeat,
		// Token: 0x04004540 RID: 17728
		PolygonOffsetUnits = 10752,
		// Token: 0x04004541 RID: 17729
		PolygonOffsetPoint,
		// Token: 0x04004542 RID: 17730
		PolygonOffsetLine,
		// Token: 0x04004543 RID: 17731
		R3G3B2 = 10768,
		// Token: 0x04004544 RID: 17732
		V2f = 10784,
		// Token: 0x04004545 RID: 17733
		V3f,
		// Token: 0x04004546 RID: 17734
		C4ubV2f,
		// Token: 0x04004547 RID: 17735
		C4ubV3f,
		// Token: 0x04004548 RID: 17736
		C3fV3f,
		// Token: 0x04004549 RID: 17737
		N3fV3f,
		// Token: 0x0400454A RID: 17738
		C4fN3fV3f,
		// Token: 0x0400454B RID: 17739
		T2fV3f,
		// Token: 0x0400454C RID: 17740
		T4fV4f,
		// Token: 0x0400454D RID: 17741
		T2fC4ubV3f,
		// Token: 0x0400454E RID: 17742
		T2fC3fV3f,
		// Token: 0x0400454F RID: 17743
		T2fN3fV3f,
		// Token: 0x04004550 RID: 17744
		T2fC4fN3fV3f,
		// Token: 0x04004551 RID: 17745
		T4fC4fN3fV4f,
		// Token: 0x04004552 RID: 17746
		ClipPlane0 = 12288,
		// Token: 0x04004553 RID: 17747
		ClipPlane1,
		// Token: 0x04004554 RID: 17748
		ClipPlane2,
		// Token: 0x04004555 RID: 17749
		ClipPlane3,
		// Token: 0x04004556 RID: 17750
		ClipPlane4,
		// Token: 0x04004557 RID: 17751
		ClipPlane5,
		// Token: 0x04004558 RID: 17752
		Light0 = 16384,
		// Token: 0x04004559 RID: 17753
		Light1,
		// Token: 0x0400455A RID: 17754
		Light2,
		// Token: 0x0400455B RID: 17755
		Light3,
		// Token: 0x0400455C RID: 17756
		Light4,
		// Token: 0x0400455D RID: 17757
		Light5,
		// Token: 0x0400455E RID: 17758
		Light6,
		// Token: 0x0400455F RID: 17759
		Light7,
		// Token: 0x04004560 RID: 17760
		PolygonOffsetFill = 32823,
		// Token: 0x04004561 RID: 17761
		PolygonOffsetFactor,
		// Token: 0x04004562 RID: 17762
		Alpha4 = 32827,
		// Token: 0x04004563 RID: 17763
		Alpha8,
		// Token: 0x04004564 RID: 17764
		Alpha12,
		// Token: 0x04004565 RID: 17765
		Alpha16,
		// Token: 0x04004566 RID: 17766
		Luminance4,
		// Token: 0x04004567 RID: 17767
		Luminance8,
		// Token: 0x04004568 RID: 17768
		Luminance12,
		// Token: 0x04004569 RID: 17769
		Luminance16,
		// Token: 0x0400456A RID: 17770
		Luminance4Alpha4,
		// Token: 0x0400456B RID: 17771
		Luminance6Alpha2,
		// Token: 0x0400456C RID: 17772
		Luminance8Alpha8,
		// Token: 0x0400456D RID: 17773
		Luminance12Alpha4,
		// Token: 0x0400456E RID: 17774
		Luminance12Alpha12,
		// Token: 0x0400456F RID: 17775
		Luminance16Alpha16,
		// Token: 0x04004570 RID: 17776
		Intensity,
		// Token: 0x04004571 RID: 17777
		Intensity4,
		// Token: 0x04004572 RID: 17778
		Intensity8,
		// Token: 0x04004573 RID: 17779
		Intensity12,
		// Token: 0x04004574 RID: 17780
		Intensity16,
		// Token: 0x04004575 RID: 17781
		Rgb4 = 32847,
		// Token: 0x04004576 RID: 17782
		Rgb5,
		// Token: 0x04004577 RID: 17783
		Rgb8,
		// Token: 0x04004578 RID: 17784
		Rgb10,
		// Token: 0x04004579 RID: 17785
		Rgb12,
		// Token: 0x0400457A RID: 17786
		Rgb16,
		// Token: 0x0400457B RID: 17787
		Rgba2,
		// Token: 0x0400457C RID: 17788
		Rgba4,
		// Token: 0x0400457D RID: 17789
		Rgb5A1,
		// Token: 0x0400457E RID: 17790
		Rgba8,
		// Token: 0x0400457F RID: 17791
		Rgb10A2,
		// Token: 0x04004580 RID: 17792
		Rgba12,
		// Token: 0x04004581 RID: 17793
		Rgba16,
		// Token: 0x04004582 RID: 17794
		TextureRedSize,
		// Token: 0x04004583 RID: 17795
		TextureGreenSize,
		// Token: 0x04004584 RID: 17796
		TextureBlueSize,
		// Token: 0x04004585 RID: 17797
		TextureAlphaSize,
		// Token: 0x04004586 RID: 17798
		TextureLuminanceSize,
		// Token: 0x04004587 RID: 17799
		TextureIntensitySize,
		// Token: 0x04004588 RID: 17800
		ProxyTexture1D = 32867,
		// Token: 0x04004589 RID: 17801
		ProxyTexture2D,
		// Token: 0x0400458A RID: 17802
		TexturePriority = 32870,
		// Token: 0x0400458B RID: 17803
		TextureResident,
		// Token: 0x0400458C RID: 17804
		TextureBinding1D,
		// Token: 0x0400458D RID: 17805
		TextureBinding2D,
		// Token: 0x0400458E RID: 17806
		VertexArray = 32884,
		// Token: 0x0400458F RID: 17807
		NormalArray,
		// Token: 0x04004590 RID: 17808
		ColorArray,
		// Token: 0x04004591 RID: 17809
		IndexArray,
		// Token: 0x04004592 RID: 17810
		TextureCoordArray,
		// Token: 0x04004593 RID: 17811
		EdgeFlagArray,
		// Token: 0x04004594 RID: 17812
		VertexArraySize,
		// Token: 0x04004595 RID: 17813
		VertexArrayType,
		// Token: 0x04004596 RID: 17814
		VertexArrayStride,
		// Token: 0x04004597 RID: 17815
		NormalArrayType = 32894,
		// Token: 0x04004598 RID: 17816
		NormalArrayStride,
		// Token: 0x04004599 RID: 17817
		ColorArraySize = 32897,
		// Token: 0x0400459A RID: 17818
		ColorArrayType,
		// Token: 0x0400459B RID: 17819
		ColorArrayStride,
		// Token: 0x0400459C RID: 17820
		IndexArrayType = 32901,
		// Token: 0x0400459D RID: 17821
		IndexArrayStride,
		// Token: 0x0400459E RID: 17822
		TextureCoordArraySize = 32904,
		// Token: 0x0400459F RID: 17823
		TextureCoordArrayType,
		// Token: 0x040045A0 RID: 17824
		TextureCoordArrayStride,
		// Token: 0x040045A1 RID: 17825
		EdgeFlagArrayStride = 32908,
		// Token: 0x040045A2 RID: 17826
		VertexArrayPointer = 32910,
		// Token: 0x040045A3 RID: 17827
		NormalArrayPointer,
		// Token: 0x040045A4 RID: 17828
		ColorArrayPointer,
		// Token: 0x040045A5 RID: 17829
		IndexArrayPointer,
		// Token: 0x040045A6 RID: 17830
		TextureCoordArrayPointer,
		// Token: 0x040045A7 RID: 17831
		EdgeFlagArrayPointer,
		// Token: 0x040045A8 RID: 17832
		AllAttribBits = -1,
		// Token: 0x040045A9 RID: 17833
		ClientAllAttribBits = -1,
		// Token: 0x040045AA RID: 17834
		One = 1,
		// Token: 0x040045AB RID: 17835
		True = 1
	}
}
