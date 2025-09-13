using System;

namespace OpenTK.Graphics.ES30
{
	// Token: 0x020007C5 RID: 1989
	public enum EsVersion30
	{
		// Token: 0x040081F6 RID: 33270
		SyncFlushCommandsBit = 1,
		// Token: 0x040081F7 RID: 33271
		MapReadBit = 1,
		// Token: 0x040081F8 RID: 33272
		MapWriteBit,
		// Token: 0x040081F9 RID: 33273
		MapInvalidateRangeBit = 4,
		// Token: 0x040081FA RID: 33274
		MapInvalidateBufferBit = 8,
		// Token: 0x040081FB RID: 33275
		MapFlushExplicitBit = 16,
		// Token: 0x040081FC RID: 33276
		MapUnsynchronizedBit = 32,
		// Token: 0x040081FD RID: 33277
		ReadBuffer = 3074,
		// Token: 0x040081FE RID: 33278
		UnpackRowLength = 3314,
		// Token: 0x040081FF RID: 33279
		UnpackSkipRows,
		// Token: 0x04008200 RID: 33280
		UnpackSkipPixels,
		// Token: 0x04008201 RID: 33281
		PackRowLength = 3330,
		// Token: 0x04008202 RID: 33282
		PackSkipRows,
		// Token: 0x04008203 RID: 33283
		PackSkipPixels,
		// Token: 0x04008204 RID: 33284
		HalfFloat = 5131,
		// Token: 0x04008205 RID: 33285
		Color = 6144,
		// Token: 0x04008206 RID: 33286
		Depth,
		// Token: 0x04008207 RID: 33287
		Stencil,
		// Token: 0x04008208 RID: 33288
		Red = 6403,
		// Token: 0x04008209 RID: 33289
		Green,
		// Token: 0x0400820A RID: 33290
		Blue,
		// Token: 0x0400820B RID: 33291
		Min = 32775,
		// Token: 0x0400820C RID: 33292
		Max,
		// Token: 0x0400820D RID: 33293
		Rgb8 = 32849,
		// Token: 0x0400820E RID: 33294
		Rgba8 = 32856,
		// Token: 0x0400820F RID: 33295
		Rgb10A2,
		// Token: 0x04008210 RID: 33296
		TextureBinding3D = 32874,
		// Token: 0x04008211 RID: 33297
		UnpackSkipImages = 32877,
		// Token: 0x04008212 RID: 33298
		UnpackImageHeight,
		// Token: 0x04008213 RID: 33299
		Texture3D,
		// Token: 0x04008214 RID: 33300
		TextureWrapR = 32882,
		// Token: 0x04008215 RID: 33301
		Max3DTextureSize,
		// Token: 0x04008216 RID: 33302
		MaxElementsVertices = 33000,
		// Token: 0x04008217 RID: 33303
		MaxElementsIndices,
		// Token: 0x04008218 RID: 33304
		TextureMinLod = 33082,
		// Token: 0x04008219 RID: 33305
		TextureMaxLod,
		// Token: 0x0400821A RID: 33306
		TextureBaseLevel,
		// Token: 0x0400821B RID: 33307
		TextureMaxLevel,
		// Token: 0x0400821C RID: 33308
		DepthComponent24 = 33190,
		// Token: 0x0400821D RID: 33309
		FramebufferAttachmentColorEncoding = 33296,
		// Token: 0x0400821E RID: 33310
		FramebufferAttachmentComponentType,
		// Token: 0x0400821F RID: 33311
		FramebufferAttachmentRedSize,
		// Token: 0x04008220 RID: 33312
		FramebufferAttachmentGreenSize,
		// Token: 0x04008221 RID: 33313
		FramebufferAttachmentBlueSize,
		// Token: 0x04008222 RID: 33314
		FramebufferAttachmentAlphaSize,
		// Token: 0x04008223 RID: 33315
		FramebufferAttachmentDepthSize,
		// Token: 0x04008224 RID: 33316
		FramebufferAttachmentStencilSize,
		// Token: 0x04008225 RID: 33317
		FramebufferDefault,
		// Token: 0x04008226 RID: 33318
		FramebufferUndefined,
		// Token: 0x04008227 RID: 33319
		DepthStencilAttachment,
		// Token: 0x04008228 RID: 33320
		MajorVersion,
		// Token: 0x04008229 RID: 33321
		MinorVersion,
		// Token: 0x0400822A RID: 33322
		NumExtensions,
		// Token: 0x0400822B RID: 33323
		Rg = 33319,
		// Token: 0x0400822C RID: 33324
		RgInteger,
		// Token: 0x0400822D RID: 33325
		R8,
		// Token: 0x0400822E RID: 33326
		Rg8 = 33323,
		// Token: 0x0400822F RID: 33327
		R16f = 33325,
		// Token: 0x04008230 RID: 33328
		R32f,
		// Token: 0x04008231 RID: 33329
		Rg16f,
		// Token: 0x04008232 RID: 33330
		Rg32f,
		// Token: 0x04008233 RID: 33331
		R8i,
		// Token: 0x04008234 RID: 33332
		R8ui,
		// Token: 0x04008235 RID: 33333
		R16i,
		// Token: 0x04008236 RID: 33334
		R16ui,
		// Token: 0x04008237 RID: 33335
		R32i,
		// Token: 0x04008238 RID: 33336
		R32ui,
		// Token: 0x04008239 RID: 33337
		Rg8i,
		// Token: 0x0400823A RID: 33338
		Rg8ui,
		// Token: 0x0400823B RID: 33339
		Rg16i,
		// Token: 0x0400823C RID: 33340
		Rg16ui,
		// Token: 0x0400823D RID: 33341
		Rg32i,
		// Token: 0x0400823E RID: 33342
		Rg32ui,
		// Token: 0x0400823F RID: 33343
		ProgramBinaryRetrievableHint = 33367,
		// Token: 0x04008240 RID: 33344
		TextureImmutableLevels = 33503,
		// Token: 0x04008241 RID: 33345
		UnsignedInt2101010Rev = 33640,
		// Token: 0x04008242 RID: 33346
		DepthStencil = 34041,
		// Token: 0x04008243 RID: 33347
		UnsignedInt248,
		// Token: 0x04008244 RID: 33348
		MaxTextureLodBias = 34045,
		// Token: 0x04008245 RID: 33349
		VertexArrayBinding = 34229,
		// Token: 0x04008246 RID: 33350
		ProgramBinaryLength = 34625,
		// Token: 0x04008247 RID: 33351
		NumProgramBinaryFormats = 34814,
		// Token: 0x04008248 RID: 33352
		ProgramBinaryFormats,
		// Token: 0x04008249 RID: 33353
		Rgba32f = 34836,
		// Token: 0x0400824A RID: 33354
		Rgb32f,
		// Token: 0x0400824B RID: 33355
		Rgba16f = 34842,
		// Token: 0x0400824C RID: 33356
		Rgb16f,
		// Token: 0x0400824D RID: 33357
		MaxDrawBuffers = 34852,
		// Token: 0x0400824E RID: 33358
		DrawBuffer0,
		// Token: 0x0400824F RID: 33359
		DrawBuffer1,
		// Token: 0x04008250 RID: 33360
		DrawBuffer2,
		// Token: 0x04008251 RID: 33361
		DrawBuffer3,
		// Token: 0x04008252 RID: 33362
		DrawBuffer4,
		// Token: 0x04008253 RID: 33363
		DrawBuffer5,
		// Token: 0x04008254 RID: 33364
		DrawBuffer6,
		// Token: 0x04008255 RID: 33365
		DrawBuffer7,
		// Token: 0x04008256 RID: 33366
		DrawBuffer8,
		// Token: 0x04008257 RID: 33367
		DrawBuffer9,
		// Token: 0x04008258 RID: 33368
		DrawBuffer10,
		// Token: 0x04008259 RID: 33369
		DrawBuffer11,
		// Token: 0x0400825A RID: 33370
		DrawBuffer12,
		// Token: 0x0400825B RID: 33371
		DrawBuffer13,
		// Token: 0x0400825C RID: 33372
		DrawBuffer14,
		// Token: 0x0400825D RID: 33373
		DrawBuffer15,
		// Token: 0x0400825E RID: 33374
		TextureCompareMode = 34892,
		// Token: 0x0400825F RID: 33375
		TextureCompareFunc,
		// Token: 0x04008260 RID: 33376
		CompareRefToTexture,
		// Token: 0x04008261 RID: 33377
		CurrentQuery = 34917,
		// Token: 0x04008262 RID: 33378
		QueryResult,
		// Token: 0x04008263 RID: 33379
		QueryResultAvailable,
		// Token: 0x04008264 RID: 33380
		BufferMapped = 35004,
		// Token: 0x04008265 RID: 33381
		BufferMapPointer,
		// Token: 0x04008266 RID: 33382
		StreamRead = 35041,
		// Token: 0x04008267 RID: 33383
		StreamCopy,
		// Token: 0x04008268 RID: 33384
		StaticRead = 35045,
		// Token: 0x04008269 RID: 33385
		StaticCopy,
		// Token: 0x0400826A RID: 33386
		DynamicRead = 35049,
		// Token: 0x0400826B RID: 33387
		DynamicCopy,
		// Token: 0x0400826C RID: 33388
		PixelPackBuffer,
		// Token: 0x0400826D RID: 33389
		PixelUnpackBuffer,
		// Token: 0x0400826E RID: 33390
		PixelPackBufferBinding,
		// Token: 0x0400826F RID: 33391
		PixelUnpackBufferBinding = 35055,
		// Token: 0x04008270 RID: 33392
		Depth24Stencil8,
		// Token: 0x04008271 RID: 33393
		VertexAttribArrayInteger = 35069,
		// Token: 0x04008272 RID: 33394
		VertexAttribArrayDivisor,
		// Token: 0x04008273 RID: 33395
		MaxArrayTextureLayers,
		// Token: 0x04008274 RID: 33396
		MinProgramTexelOffset = 35076,
		// Token: 0x04008275 RID: 33397
		MaxProgramTexelOffset,
		// Token: 0x04008276 RID: 33398
		SamplerBinding = 35097,
		// Token: 0x04008277 RID: 33399
		UniformBuffer = 35345,
		// Token: 0x04008278 RID: 33400
		UniformBufferBinding = 35368,
		// Token: 0x04008279 RID: 33401
		UniformBufferStart,
		// Token: 0x0400827A RID: 33402
		UniformBufferSize,
		// Token: 0x0400827B RID: 33403
		MaxVertexUniformBlocks,
		// Token: 0x0400827C RID: 33404
		MaxFragmentUniformBlocks = 35373,
		// Token: 0x0400827D RID: 33405
		MaxCombinedUniformBlocks,
		// Token: 0x0400827E RID: 33406
		MaxUniformBufferBindings,
		// Token: 0x0400827F RID: 33407
		MaxUniformBlockSize,
		// Token: 0x04008280 RID: 33408
		MaxCombinedVertexUniformComponents,
		// Token: 0x04008281 RID: 33409
		MaxCombinedFragmentUniformComponents = 35379,
		// Token: 0x04008282 RID: 33410
		UniformBufferOffsetAlignment,
		// Token: 0x04008283 RID: 33411
		ActiveUniformBlockMaxNameLength,
		// Token: 0x04008284 RID: 33412
		ActiveUniformBlocks,
		// Token: 0x04008285 RID: 33413
		UniformType,
		// Token: 0x04008286 RID: 33414
		UniformSize,
		// Token: 0x04008287 RID: 33415
		UniformNameLength,
		// Token: 0x04008288 RID: 33416
		UniformBlockIndex,
		// Token: 0x04008289 RID: 33417
		UniformOffset,
		// Token: 0x0400828A RID: 33418
		UniformArrayStride,
		// Token: 0x0400828B RID: 33419
		UniformMatrixStride,
		// Token: 0x0400828C RID: 33420
		UniformIsRowMajor,
		// Token: 0x0400828D RID: 33421
		UniformBlockBinding,
		// Token: 0x0400828E RID: 33422
		UniformBlockDataSize,
		// Token: 0x0400828F RID: 33423
		UniformBlockNameLength,
		// Token: 0x04008290 RID: 33424
		UniformBlockActiveUniforms,
		// Token: 0x04008291 RID: 33425
		UniformBlockActiveUniformIndices,
		// Token: 0x04008292 RID: 33426
		UniformBlockReferencedByVertexShader,
		// Token: 0x04008293 RID: 33427
		UniformBlockReferencedByFragmentShader = 35398,
		// Token: 0x04008294 RID: 33428
		MaxFragmentUniformComponents = 35657,
		// Token: 0x04008295 RID: 33429
		MaxVertexUniformComponents,
		// Token: 0x04008296 RID: 33430
		MaxVaryingComponents,
		// Token: 0x04008297 RID: 33431
		Sampler3D = 35679,
		// Token: 0x04008298 RID: 33432
		Sampler2DShadow = 35682,
		// Token: 0x04008299 RID: 33433
		FloatMat2x3 = 35685,
		// Token: 0x0400829A RID: 33434
		FloatMat2x4,
		// Token: 0x0400829B RID: 33435
		FloatMat3x2,
		// Token: 0x0400829C RID: 33436
		FloatMat3x4,
		// Token: 0x0400829D RID: 33437
		FloatMat4x2,
		// Token: 0x0400829E RID: 33438
		FloatMat4x3,
		// Token: 0x0400829F RID: 33439
		FragmentShaderDerivativeHint = 35723,
		// Token: 0x040082A0 RID: 33440
		UnsignedNormalized = 35863,
		// Token: 0x040082A1 RID: 33441
		Texture2DArray = 35866,
		// Token: 0x040082A2 RID: 33442
		TextureBinding2DArray = 35869,
		// Token: 0x040082A3 RID: 33443
		AnySamplesPassed = 35887,
		// Token: 0x040082A4 RID: 33444
		R11fG11fB10f = 35898,
		// Token: 0x040082A5 RID: 33445
		UnsignedInt10F11F11FRev,
		// Token: 0x040082A6 RID: 33446
		Rgb9E5 = 35901,
		// Token: 0x040082A7 RID: 33447
		UnsignedInt5999Rev,
		// Token: 0x040082A8 RID: 33448
		Srgb = 35904,
		// Token: 0x040082A9 RID: 33449
		Srgb8,
		// Token: 0x040082AA RID: 33450
		Srgb8Alpha8 = 35907,
		// Token: 0x040082AB RID: 33451
		TransformFeedbackVaryingMaxLength = 35958,
		// Token: 0x040082AC RID: 33452
		TransformFeedbackBufferMode = 35967,
		// Token: 0x040082AD RID: 33453
		MaxTransformFeedbackSeparateComponents,
		// Token: 0x040082AE RID: 33454
		TransformFeedbackVaryings = 35971,
		// Token: 0x040082AF RID: 33455
		TransformFeedbackBufferStart,
		// Token: 0x040082B0 RID: 33456
		TransformFeedbackBufferSize,
		// Token: 0x040082B1 RID: 33457
		TransformFeedbackPrimitivesWritten = 35976,
		// Token: 0x040082B2 RID: 33458
		RasterizerDiscard,
		// Token: 0x040082B3 RID: 33459
		MaxTransformFeedbackInterleavedComponents,
		// Token: 0x040082B4 RID: 33460
		MaxTransformFeedbackSeparateAttribs,
		// Token: 0x040082B5 RID: 33461
		InterleavedAttribs,
		// Token: 0x040082B6 RID: 33462
		SeparateAttribs,
		// Token: 0x040082B7 RID: 33463
		TransformFeedbackBuffer,
		// Token: 0x040082B8 RID: 33464
		TransformFeedbackBufferBinding,
		// Token: 0x040082B9 RID: 33465
		DrawFramebufferBinding = 36006,
		// Token: 0x040082BA RID: 33466
		ReadFramebuffer = 36008,
		// Token: 0x040082BB RID: 33467
		DrawFramebuffer,
		// Token: 0x040082BC RID: 33468
		ReadFramebufferBinding,
		// Token: 0x040082BD RID: 33469
		RenderbufferSamples,
		// Token: 0x040082BE RID: 33470
		DepthComponent32f,
		// Token: 0x040082BF RID: 33471
		Depth32fStencil8,
		// Token: 0x040082C0 RID: 33472
		FramebufferAttachmentTextureLayer = 36052,
		// Token: 0x040082C1 RID: 33473
		MaxColorAttachments = 36063,
		// Token: 0x040082C2 RID: 33474
		ColorAttachment1 = 36065,
		// Token: 0x040082C3 RID: 33475
		ColorAttachment2,
		// Token: 0x040082C4 RID: 33476
		ColorAttachment3,
		// Token: 0x040082C5 RID: 33477
		ColorAttachment4,
		// Token: 0x040082C6 RID: 33478
		ColorAttachment5,
		// Token: 0x040082C7 RID: 33479
		ColorAttachment6,
		// Token: 0x040082C8 RID: 33480
		ColorAttachment7,
		// Token: 0x040082C9 RID: 33481
		ColorAttachment8,
		// Token: 0x040082CA RID: 33482
		ColorAttachment9,
		// Token: 0x040082CB RID: 33483
		ColorAttachment10,
		// Token: 0x040082CC RID: 33484
		ColorAttachment11,
		// Token: 0x040082CD RID: 33485
		ColorAttachment12,
		// Token: 0x040082CE RID: 33486
		ColorAttachment13,
		// Token: 0x040082CF RID: 33487
		ColorAttachment14,
		// Token: 0x040082D0 RID: 33488
		ColorAttachment15,
		// Token: 0x040082D1 RID: 33489
		FramebufferIncompleteMultisample = 36182,
		// Token: 0x040082D2 RID: 33490
		MaxSamples,
		// Token: 0x040082D3 RID: 33491
		PrimitiveRestartFixedIndex = 36201,
		// Token: 0x040082D4 RID: 33492
		AnySamplesPassedConservative,
		// Token: 0x040082D5 RID: 33493
		MaxElementIndex,
		// Token: 0x040082D6 RID: 33494
		Rgba32ui = 36208,
		// Token: 0x040082D7 RID: 33495
		Rgb32ui,
		// Token: 0x040082D8 RID: 33496
		Rgba16ui = 36214,
		// Token: 0x040082D9 RID: 33497
		Rgb16ui,
		// Token: 0x040082DA RID: 33498
		Rgba8ui = 36220,
		// Token: 0x040082DB RID: 33499
		Rgb8ui,
		// Token: 0x040082DC RID: 33500
		Rgba32i = 36226,
		// Token: 0x040082DD RID: 33501
		Rgb32i,
		// Token: 0x040082DE RID: 33502
		Rgba16i = 36232,
		// Token: 0x040082DF RID: 33503
		Rgb16i,
		// Token: 0x040082E0 RID: 33504
		Rgba8i = 36238,
		// Token: 0x040082E1 RID: 33505
		Rgb8i,
		// Token: 0x040082E2 RID: 33506
		RedInteger = 36244,
		// Token: 0x040082E3 RID: 33507
		RgbInteger = 36248,
		// Token: 0x040082E4 RID: 33508
		RgbaInteger,
		// Token: 0x040082E5 RID: 33509
		Int2101010Rev = 36255,
		// Token: 0x040082E6 RID: 33510
		Float32UnsignedInt248Rev = 36269,
		// Token: 0x040082E7 RID: 33511
		Sampler2DArray = 36289,
		// Token: 0x040082E8 RID: 33512
		Sampler2DArrayShadow = 36292,
		// Token: 0x040082E9 RID: 33513
		SamplerCubeShadow,
		// Token: 0x040082EA RID: 33514
		UnsignedIntVec2,
		// Token: 0x040082EB RID: 33515
		UnsignedIntVec3,
		// Token: 0x040082EC RID: 33516
		UnsignedIntVec4,
		// Token: 0x040082ED RID: 33517
		IntSampler2D = 36298,
		// Token: 0x040082EE RID: 33518
		IntSampler3D,
		// Token: 0x040082EF RID: 33519
		IntSamplerCube,
		// Token: 0x040082F0 RID: 33520
		IntSampler2DArray = 36303,
		// Token: 0x040082F1 RID: 33521
		UnsignedIntSampler2D = 36306,
		// Token: 0x040082F2 RID: 33522
		UnsignedIntSampler3D,
		// Token: 0x040082F3 RID: 33523
		UnsignedIntSamplerCube,
		// Token: 0x040082F4 RID: 33524
		UnsignedIntSampler2DArray = 36311,
		// Token: 0x040082F5 RID: 33525
		TransformFeedback = 36386,
		// Token: 0x040082F6 RID: 33526
		TransformFeedbackPaused,
		// Token: 0x040082F7 RID: 33527
		TransformFeedbackActive,
		// Token: 0x040082F8 RID: 33528
		TransformFeedbackBinding,
		// Token: 0x040082F9 RID: 33529
		TextureSwizzleR = 36418,
		// Token: 0x040082FA RID: 33530
		TextureSwizzleG,
		// Token: 0x040082FB RID: 33531
		TextureSwizzleB,
		// Token: 0x040082FC RID: 33532
		TextureSwizzleA,
		// Token: 0x040082FD RID: 33533
		CopyReadBuffer = 36662,
		// Token: 0x040082FE RID: 33534
		CopyReadBufferBinding = 36662,
		// Token: 0x040082FF RID: 33535
		CopyWriteBuffer,
		// Token: 0x04008300 RID: 33536
		CopyWriteBufferBinding = 36663,
		// Token: 0x04008301 RID: 33537
		R8Snorm = 36756,
		// Token: 0x04008302 RID: 33538
		Rg8Snorm,
		// Token: 0x04008303 RID: 33539
		Rgb8Snorm,
		// Token: 0x04008304 RID: 33540
		Rgba8Snorm,
		// Token: 0x04008305 RID: 33541
		SignedNormalized = 36764,
		// Token: 0x04008306 RID: 33542
		Rgb10A2ui = 36975,
		// Token: 0x04008307 RID: 33543
		MaxServerWaitTimeout = 37137,
		// Token: 0x04008308 RID: 33544
		ObjectType,
		// Token: 0x04008309 RID: 33545
		SyncCondition,
		// Token: 0x0400830A RID: 33546
		SyncStatus,
		// Token: 0x0400830B RID: 33547
		SyncFlags,
		// Token: 0x0400830C RID: 33548
		SyncFence,
		// Token: 0x0400830D RID: 33549
		SyncGpuCommandsComplete,
		// Token: 0x0400830E RID: 33550
		Unsignaled,
		// Token: 0x0400830F RID: 33551
		Signaled,
		// Token: 0x04008310 RID: 33552
		AlreadySignaled,
		// Token: 0x04008311 RID: 33553
		TimeoutExpired,
		// Token: 0x04008312 RID: 33554
		ConditionSatisfied,
		// Token: 0x04008313 RID: 33555
		WaitFailed,
		// Token: 0x04008314 RID: 33556
		BufferAccessFlags = 37151,
		// Token: 0x04008315 RID: 33557
		BufferMapLength,
		// Token: 0x04008316 RID: 33558
		BufferMapOffset,
		// Token: 0x04008317 RID: 33559
		MaxVertexOutputComponents,
		// Token: 0x04008318 RID: 33560
		MaxFragmentInputComponents = 37157,
		// Token: 0x04008319 RID: 33561
		TextureImmutableFormat = 37167,
		// Token: 0x0400831A RID: 33562
		CompressedR11Eac = 37488,
		// Token: 0x0400831B RID: 33563
		CompressedSignedR11Eac,
		// Token: 0x0400831C RID: 33564
		CompressedRg11Eac,
		// Token: 0x0400831D RID: 33565
		CompressedSignedRg11Eac,
		// Token: 0x0400831E RID: 33566
		CompressedRgb8Etc2,
		// Token: 0x0400831F RID: 33567
		CompressedSrgb8Etc2,
		// Token: 0x04008320 RID: 33568
		CompressedRgb8PunchthroughAlpha1Etc2,
		// Token: 0x04008321 RID: 33569
		CompressedSrgb8PunchthroughAlpha1Etc2,
		// Token: 0x04008322 RID: 33570
		CompressedRgba8Etc2Eac,
		// Token: 0x04008323 RID: 33571
		CompressedSrgb8Alpha8Etc2Eac,
		// Token: 0x04008324 RID: 33572
		NumSampleCounts = 37760,
		// Token: 0x04008325 RID: 33573
		InvalidIndex = -1,
		// Token: 0x04008326 RID: 33574
		TimeoutIgnored = -1
	}
}
