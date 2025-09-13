using System;

namespace OpenTK.Graphics.ES30
{
	// Token: 0x0200080E RID: 2062
	public enum GetPName
	{
		// Token: 0x04008535 RID: 34101
		CurrentColor = 2816,
		// Token: 0x04008536 RID: 34102
		CurrentIndex,
		// Token: 0x04008537 RID: 34103
		CurrentNormal,
		// Token: 0x04008538 RID: 34104
		CurrentTextureCoords,
		// Token: 0x04008539 RID: 34105
		CurrentRasterColor,
		// Token: 0x0400853A RID: 34106
		CurrentRasterIndex,
		// Token: 0x0400853B RID: 34107
		CurrentRasterTextureCoords,
		// Token: 0x0400853C RID: 34108
		CurrentRasterPosition,
		// Token: 0x0400853D RID: 34109
		CurrentRasterPositionValid,
		// Token: 0x0400853E RID: 34110
		CurrentRasterDistance,
		// Token: 0x0400853F RID: 34111
		PointSmooth = 2832,
		// Token: 0x04008540 RID: 34112
		PointSize,
		// Token: 0x04008541 RID: 34113
		PointSizeRange,
		// Token: 0x04008542 RID: 34114
		SmoothPointSizeRange = 2834,
		// Token: 0x04008543 RID: 34115
		PointSizeGranularity,
		// Token: 0x04008544 RID: 34116
		SmoothPointSizeGranularity = 2835,
		// Token: 0x04008545 RID: 34117
		LineSmooth = 2848,
		// Token: 0x04008546 RID: 34118
		LineWidth,
		// Token: 0x04008547 RID: 34119
		LineWidthRange,
		// Token: 0x04008548 RID: 34120
		SmoothLineWidthRange = 2850,
		// Token: 0x04008549 RID: 34121
		LineWidthGranularity,
		// Token: 0x0400854A RID: 34122
		SmoothLineWidthGranularity = 2851,
		// Token: 0x0400854B RID: 34123
		LineStipple,
		// Token: 0x0400854C RID: 34124
		LineStipplePattern,
		// Token: 0x0400854D RID: 34125
		LineStippleRepeat,
		// Token: 0x0400854E RID: 34126
		ListMode = 2864,
		// Token: 0x0400854F RID: 34127
		MaxListNesting,
		// Token: 0x04008550 RID: 34128
		ListBase,
		// Token: 0x04008551 RID: 34129
		ListIndex,
		// Token: 0x04008552 RID: 34130
		PolygonMode = 2880,
		// Token: 0x04008553 RID: 34131
		PolygonSmooth,
		// Token: 0x04008554 RID: 34132
		PolygonStipple,
		// Token: 0x04008555 RID: 34133
		EdgeFlag,
		// Token: 0x04008556 RID: 34134
		CullFace,
		// Token: 0x04008557 RID: 34135
		CullFaceMode,
		// Token: 0x04008558 RID: 34136
		FrontFace,
		// Token: 0x04008559 RID: 34137
		Lighting = 2896,
		// Token: 0x0400855A RID: 34138
		LightModelLocalViewer,
		// Token: 0x0400855B RID: 34139
		LightModelTwoSide,
		// Token: 0x0400855C RID: 34140
		LightModelAmbient,
		// Token: 0x0400855D RID: 34141
		ShadeModel,
		// Token: 0x0400855E RID: 34142
		ColorMaterialFace,
		// Token: 0x0400855F RID: 34143
		ColorMaterialParameter,
		// Token: 0x04008560 RID: 34144
		ColorMaterial,
		// Token: 0x04008561 RID: 34145
		Fog = 2912,
		// Token: 0x04008562 RID: 34146
		FogIndex,
		// Token: 0x04008563 RID: 34147
		FogDensity,
		// Token: 0x04008564 RID: 34148
		FogStart,
		// Token: 0x04008565 RID: 34149
		FogEnd,
		// Token: 0x04008566 RID: 34150
		FogMode,
		// Token: 0x04008567 RID: 34151
		FogColor,
		// Token: 0x04008568 RID: 34152
		DepthRange = 2928,
		// Token: 0x04008569 RID: 34153
		DepthTest,
		// Token: 0x0400856A RID: 34154
		DepthWritemask,
		// Token: 0x0400856B RID: 34155
		DepthClearValue,
		// Token: 0x0400856C RID: 34156
		DepthFunc,
		// Token: 0x0400856D RID: 34157
		AccumClearValue = 2944,
		// Token: 0x0400856E RID: 34158
		StencilTest = 2960,
		// Token: 0x0400856F RID: 34159
		StencilClearValue,
		// Token: 0x04008570 RID: 34160
		StencilFunc,
		// Token: 0x04008571 RID: 34161
		StencilValueMask,
		// Token: 0x04008572 RID: 34162
		StencilFail,
		// Token: 0x04008573 RID: 34163
		StencilPassDepthFail,
		// Token: 0x04008574 RID: 34164
		StencilPassDepthPass,
		// Token: 0x04008575 RID: 34165
		StencilRef,
		// Token: 0x04008576 RID: 34166
		StencilWritemask,
		// Token: 0x04008577 RID: 34167
		MatrixMode = 2976,
		// Token: 0x04008578 RID: 34168
		Normalize,
		// Token: 0x04008579 RID: 34169
		Viewport,
		// Token: 0x0400857A RID: 34170
		Modelview0StackDepthExt,
		// Token: 0x0400857B RID: 34171
		ModelviewStackDepth = 2979,
		// Token: 0x0400857C RID: 34172
		ProjectionStackDepth,
		// Token: 0x0400857D RID: 34173
		TextureStackDepth,
		// Token: 0x0400857E RID: 34174
		Modelview0MatrixExt,
		// Token: 0x0400857F RID: 34175
		ModelviewMatrix = 2982,
		// Token: 0x04008580 RID: 34176
		ProjectionMatrix,
		// Token: 0x04008581 RID: 34177
		TextureMatrix,
		// Token: 0x04008582 RID: 34178
		AttribStackDepth = 2992,
		// Token: 0x04008583 RID: 34179
		ClientAttribStackDepth,
		// Token: 0x04008584 RID: 34180
		AlphaTest = 3008,
		// Token: 0x04008585 RID: 34181
		AlphaTestQcom = 3008,
		// Token: 0x04008586 RID: 34182
		AlphaTestFunc,
		// Token: 0x04008587 RID: 34183
		AlphaTestFuncQcom = 3009,
		// Token: 0x04008588 RID: 34184
		AlphaTestRef,
		// Token: 0x04008589 RID: 34185
		AlphaTestRefQcom = 3010,
		// Token: 0x0400858A RID: 34186
		Dither = 3024,
		// Token: 0x0400858B RID: 34187
		BlendDst = 3040,
		// Token: 0x0400858C RID: 34188
		BlendSrc,
		// Token: 0x0400858D RID: 34189
		Blend,
		// Token: 0x0400858E RID: 34190
		LogicOpMode = 3056,
		// Token: 0x0400858F RID: 34191
		IndexLogicOp,
		// Token: 0x04008590 RID: 34192
		LogicOp = 3057,
		// Token: 0x04008591 RID: 34193
		ColorLogicOp,
		// Token: 0x04008592 RID: 34194
		AuxBuffers = 3072,
		// Token: 0x04008593 RID: 34195
		DrawBuffer,
		// Token: 0x04008594 RID: 34196
		DrawBufferExt = 3073,
		// Token: 0x04008595 RID: 34197
		ReadBuffer,
		// Token: 0x04008596 RID: 34198
		ReadBufferExt = 3074,
		// Token: 0x04008597 RID: 34199
		ReadBufferNv = 3074,
		// Token: 0x04008598 RID: 34200
		ScissorBox = 3088,
		// Token: 0x04008599 RID: 34201
		ScissorTest,
		// Token: 0x0400859A RID: 34202
		IndexClearValue = 3104,
		// Token: 0x0400859B RID: 34203
		IndexWritemask,
		// Token: 0x0400859C RID: 34204
		ColorClearValue,
		// Token: 0x0400859D RID: 34205
		ColorWritemask,
		// Token: 0x0400859E RID: 34206
		IndexMode = 3120,
		// Token: 0x0400859F RID: 34207
		RgbaMode,
		// Token: 0x040085A0 RID: 34208
		Doublebuffer,
		// Token: 0x040085A1 RID: 34209
		Stereo,
		// Token: 0x040085A2 RID: 34210
		RenderMode = 3136,
		// Token: 0x040085A3 RID: 34211
		PerspectiveCorrectionHint = 3152,
		// Token: 0x040085A4 RID: 34212
		PointSmoothHint,
		// Token: 0x040085A5 RID: 34213
		LineSmoothHint,
		// Token: 0x040085A6 RID: 34214
		PolygonSmoothHint,
		// Token: 0x040085A7 RID: 34215
		FogHint,
		// Token: 0x040085A8 RID: 34216
		TextureGenS = 3168,
		// Token: 0x040085A9 RID: 34217
		TextureGenT,
		// Token: 0x040085AA RID: 34218
		TextureGenR,
		// Token: 0x040085AB RID: 34219
		TextureGenQ,
		// Token: 0x040085AC RID: 34220
		PixelMapIToISize = 3248,
		// Token: 0x040085AD RID: 34221
		PixelMapSToSSize,
		// Token: 0x040085AE RID: 34222
		PixelMapIToRSize,
		// Token: 0x040085AF RID: 34223
		PixelMapIToGSize,
		// Token: 0x040085B0 RID: 34224
		PixelMapIToBSize,
		// Token: 0x040085B1 RID: 34225
		PixelMapIToASize,
		// Token: 0x040085B2 RID: 34226
		PixelMapRToRSize,
		// Token: 0x040085B3 RID: 34227
		PixelMapGToGSize,
		// Token: 0x040085B4 RID: 34228
		PixelMapBToBSize,
		// Token: 0x040085B5 RID: 34229
		PixelMapAToASize,
		// Token: 0x040085B6 RID: 34230
		UnpackSwapBytes = 3312,
		// Token: 0x040085B7 RID: 34231
		UnpackLsbFirst,
		// Token: 0x040085B8 RID: 34232
		UnpackRowLength,
		// Token: 0x040085B9 RID: 34233
		UnpackSkipRows,
		// Token: 0x040085BA RID: 34234
		UnpackSkipPixels,
		// Token: 0x040085BB RID: 34235
		UnpackAlignment,
		// Token: 0x040085BC RID: 34236
		PackSwapBytes = 3328,
		// Token: 0x040085BD RID: 34237
		PackLsbFirst,
		// Token: 0x040085BE RID: 34238
		PackRowLength,
		// Token: 0x040085BF RID: 34239
		PackSkipRows,
		// Token: 0x040085C0 RID: 34240
		PackSkipPixels,
		// Token: 0x040085C1 RID: 34241
		PackAlignment,
		// Token: 0x040085C2 RID: 34242
		MapColor = 3344,
		// Token: 0x040085C3 RID: 34243
		MapStencil,
		// Token: 0x040085C4 RID: 34244
		IndexShift,
		// Token: 0x040085C5 RID: 34245
		IndexOffset,
		// Token: 0x040085C6 RID: 34246
		RedScale,
		// Token: 0x040085C7 RID: 34247
		RedBias,
		// Token: 0x040085C8 RID: 34248
		ZoomX,
		// Token: 0x040085C9 RID: 34249
		ZoomY,
		// Token: 0x040085CA RID: 34250
		GreenScale,
		// Token: 0x040085CB RID: 34251
		GreenBias,
		// Token: 0x040085CC RID: 34252
		BlueScale,
		// Token: 0x040085CD RID: 34253
		BlueBias,
		// Token: 0x040085CE RID: 34254
		AlphaScale,
		// Token: 0x040085CF RID: 34255
		AlphaBias,
		// Token: 0x040085D0 RID: 34256
		DepthScale,
		// Token: 0x040085D1 RID: 34257
		DepthBias,
		// Token: 0x040085D2 RID: 34258
		MaxEvalOrder = 3376,
		// Token: 0x040085D3 RID: 34259
		MaxLights,
		// Token: 0x040085D4 RID: 34260
		MaxClipDistances,
		// Token: 0x040085D5 RID: 34261
		MaxClipPlanes = 3378,
		// Token: 0x040085D6 RID: 34262
		MaxTextureSize,
		// Token: 0x040085D7 RID: 34263
		MaxPixelMapTable,
		// Token: 0x040085D8 RID: 34264
		MaxAttribStackDepth,
		// Token: 0x040085D9 RID: 34265
		MaxModelviewStackDepth,
		// Token: 0x040085DA RID: 34266
		MaxNameStackDepth,
		// Token: 0x040085DB RID: 34267
		MaxProjectionStackDepth,
		// Token: 0x040085DC RID: 34268
		MaxTextureStackDepth,
		// Token: 0x040085DD RID: 34269
		MaxViewportDims,
		// Token: 0x040085DE RID: 34270
		MaxClientAttribStackDepth,
		// Token: 0x040085DF RID: 34271
		SubpixelBits = 3408,
		// Token: 0x040085E0 RID: 34272
		IndexBits,
		// Token: 0x040085E1 RID: 34273
		RedBits,
		// Token: 0x040085E2 RID: 34274
		GreenBits,
		// Token: 0x040085E3 RID: 34275
		BlueBits,
		// Token: 0x040085E4 RID: 34276
		AlphaBits,
		// Token: 0x040085E5 RID: 34277
		DepthBits,
		// Token: 0x040085E6 RID: 34278
		StencilBits,
		// Token: 0x040085E7 RID: 34279
		AccumRedBits,
		// Token: 0x040085E8 RID: 34280
		AccumGreenBits,
		// Token: 0x040085E9 RID: 34281
		AccumBlueBits,
		// Token: 0x040085EA RID: 34282
		AccumAlphaBits,
		// Token: 0x040085EB RID: 34283
		NameStackDepth = 3440,
		// Token: 0x040085EC RID: 34284
		AutoNormal = 3456,
		// Token: 0x040085ED RID: 34285
		Map1Color4 = 3472,
		// Token: 0x040085EE RID: 34286
		Map1Index,
		// Token: 0x040085EF RID: 34287
		Map1Normal,
		// Token: 0x040085F0 RID: 34288
		Map1TextureCoord1,
		// Token: 0x040085F1 RID: 34289
		Map1TextureCoord2,
		// Token: 0x040085F2 RID: 34290
		Map1TextureCoord3,
		// Token: 0x040085F3 RID: 34291
		Map1TextureCoord4,
		// Token: 0x040085F4 RID: 34292
		Map1Vertex3,
		// Token: 0x040085F5 RID: 34293
		Map1Vertex4,
		// Token: 0x040085F6 RID: 34294
		Map2Color4 = 3504,
		// Token: 0x040085F7 RID: 34295
		Map2Index,
		// Token: 0x040085F8 RID: 34296
		Map2Normal,
		// Token: 0x040085F9 RID: 34297
		Map2TextureCoord1,
		// Token: 0x040085FA RID: 34298
		Map2TextureCoord2,
		// Token: 0x040085FB RID: 34299
		Map2TextureCoord3,
		// Token: 0x040085FC RID: 34300
		Map2TextureCoord4,
		// Token: 0x040085FD RID: 34301
		Map2Vertex3,
		// Token: 0x040085FE RID: 34302
		Map2Vertex4,
		// Token: 0x040085FF RID: 34303
		Map1GridDomain = 3536,
		// Token: 0x04008600 RID: 34304
		Map1GridSegments,
		// Token: 0x04008601 RID: 34305
		Map2GridDomain,
		// Token: 0x04008602 RID: 34306
		Map2GridSegments,
		// Token: 0x04008603 RID: 34307
		Texture1D = 3552,
		// Token: 0x04008604 RID: 34308
		Texture2D,
		// Token: 0x04008605 RID: 34309
		FeedbackBufferSize = 3569,
		// Token: 0x04008606 RID: 34310
		FeedbackBufferType,
		// Token: 0x04008607 RID: 34311
		SelectionBufferSize = 3572,
		// Token: 0x04008608 RID: 34312
		PolygonOffsetUnits = 10752,
		// Token: 0x04008609 RID: 34313
		PolygonOffsetPoint,
		// Token: 0x0400860A RID: 34314
		PolygonOffsetLine,
		// Token: 0x0400860B RID: 34315
		ClipPlane0 = 12288,
		// Token: 0x0400860C RID: 34316
		ClipPlane1,
		// Token: 0x0400860D RID: 34317
		ClipPlane2,
		// Token: 0x0400860E RID: 34318
		ClipPlane3,
		// Token: 0x0400860F RID: 34319
		ClipPlane4,
		// Token: 0x04008610 RID: 34320
		ClipPlane5,
		// Token: 0x04008611 RID: 34321
		Light0 = 16384,
		// Token: 0x04008612 RID: 34322
		Light1,
		// Token: 0x04008613 RID: 34323
		Light2,
		// Token: 0x04008614 RID: 34324
		Light3,
		// Token: 0x04008615 RID: 34325
		Light4,
		// Token: 0x04008616 RID: 34326
		Light5,
		// Token: 0x04008617 RID: 34327
		Light6,
		// Token: 0x04008618 RID: 34328
		Light7,
		// Token: 0x04008619 RID: 34329
		BlendColor = 32773,
		// Token: 0x0400861A RID: 34330
		BlendColorExt = 32773,
		// Token: 0x0400861B RID: 34331
		BlendEquationExt = 32777,
		// Token: 0x0400861C RID: 34332
		BlendEquationRgb = 32777,
		// Token: 0x0400861D RID: 34333
		BlendEquation = 32777,
		// Token: 0x0400861E RID: 34334
		PackCmykHintExt = 32782,
		// Token: 0x0400861F RID: 34335
		UnpackCmykHintExt,
		// Token: 0x04008620 RID: 34336
		Convolution1DExt,
		// Token: 0x04008621 RID: 34337
		Convolution2DExt,
		// Token: 0x04008622 RID: 34338
		Separable2DExt,
		// Token: 0x04008623 RID: 34339
		PostConvolutionRedScaleExt = 32796,
		// Token: 0x04008624 RID: 34340
		PostConvolutionGreenScaleExt,
		// Token: 0x04008625 RID: 34341
		PostConvolutionBlueScaleExt,
		// Token: 0x04008626 RID: 34342
		PostConvolutionAlphaScaleExt,
		// Token: 0x04008627 RID: 34343
		PostConvolutionRedBiasExt,
		// Token: 0x04008628 RID: 34344
		PostConvolutionGreenBiasExt,
		// Token: 0x04008629 RID: 34345
		PostConvolutionBlueBiasExt,
		// Token: 0x0400862A RID: 34346
		PostConvolutionAlphaBiasExt,
		// Token: 0x0400862B RID: 34347
		HistogramExt,
		// Token: 0x0400862C RID: 34348
		MinmaxExt = 32814,
		// Token: 0x0400862D RID: 34349
		PolygonOffsetFill = 32823,
		// Token: 0x0400862E RID: 34350
		PolygonOffsetFactor,
		// Token: 0x0400862F RID: 34351
		PolygonOffsetBiasExt,
		// Token: 0x04008630 RID: 34352
		RescaleNormalExt,
		// Token: 0x04008631 RID: 34353
		TextureBinding1D = 32872,
		// Token: 0x04008632 RID: 34354
		TextureBinding2D,
		// Token: 0x04008633 RID: 34355
		Texture3DBindingExt,
		// Token: 0x04008634 RID: 34356
		TextureBinding3D = 32874,
		// Token: 0x04008635 RID: 34357
		TextureBinding3DOes = 32874,
		// Token: 0x04008636 RID: 34358
		PackSkipImagesExt,
		// Token: 0x04008637 RID: 34359
		PackImageHeightExt,
		// Token: 0x04008638 RID: 34360
		UnpackSkipImages,
		// Token: 0x04008639 RID: 34361
		UnpackSkipImagesExt = 32877,
		// Token: 0x0400863A RID: 34362
		UnpackImageHeight,
		// Token: 0x0400863B RID: 34363
		UnpackImageHeightExt = 32878,
		// Token: 0x0400863C RID: 34364
		Texture3DExt,
		// Token: 0x0400863D RID: 34365
		Max3DTextureSize = 32883,
		// Token: 0x0400863E RID: 34366
		Max3DTextureSizeExt = 32883,
		// Token: 0x0400863F RID: 34367
		Max3DTextureSizeOes = 32883,
		// Token: 0x04008640 RID: 34368
		VertexArray,
		// Token: 0x04008641 RID: 34369
		NormalArray,
		// Token: 0x04008642 RID: 34370
		ColorArray,
		// Token: 0x04008643 RID: 34371
		IndexArray,
		// Token: 0x04008644 RID: 34372
		TextureCoordArray,
		// Token: 0x04008645 RID: 34373
		EdgeFlagArray,
		// Token: 0x04008646 RID: 34374
		VertexArraySize,
		// Token: 0x04008647 RID: 34375
		VertexArrayType,
		// Token: 0x04008648 RID: 34376
		VertexArrayStride,
		// Token: 0x04008649 RID: 34377
		VertexArrayCountExt,
		// Token: 0x0400864A RID: 34378
		NormalArrayType,
		// Token: 0x0400864B RID: 34379
		NormalArrayStride,
		// Token: 0x0400864C RID: 34380
		NormalArrayCountExt,
		// Token: 0x0400864D RID: 34381
		ColorArraySize,
		// Token: 0x0400864E RID: 34382
		ColorArrayType,
		// Token: 0x0400864F RID: 34383
		ColorArrayStride,
		// Token: 0x04008650 RID: 34384
		ColorArrayCountExt,
		// Token: 0x04008651 RID: 34385
		IndexArrayType,
		// Token: 0x04008652 RID: 34386
		IndexArrayStride,
		// Token: 0x04008653 RID: 34387
		IndexArrayCountExt,
		// Token: 0x04008654 RID: 34388
		TextureCoordArraySize,
		// Token: 0x04008655 RID: 34389
		TextureCoordArrayType,
		// Token: 0x04008656 RID: 34390
		TextureCoordArrayStride,
		// Token: 0x04008657 RID: 34391
		TextureCoordArrayCountExt,
		// Token: 0x04008658 RID: 34392
		EdgeFlagArrayStride,
		// Token: 0x04008659 RID: 34393
		EdgeFlagArrayCountExt,
		// Token: 0x0400865A RID: 34394
		InterlaceSgix = 32916,
		// Token: 0x0400865B RID: 34395
		DetailTexture2DBindingSgis = 32918,
		// Token: 0x0400865C RID: 34396
		MultisampleSgis = 32925,
		// Token: 0x0400865D RID: 34397
		SampleAlphaToCoverage,
		// Token: 0x0400865E RID: 34398
		SampleAlphaToMaskSgis = 32926,
		// Token: 0x0400865F RID: 34399
		SampleAlphaToOneSgis,
		// Token: 0x04008660 RID: 34400
		SampleCoverage,
		// Token: 0x04008661 RID: 34401
		SampleMaskSgis = 32928,
		// Token: 0x04008662 RID: 34402
		SampleBuffers = 32936,
		// Token: 0x04008663 RID: 34403
		SampleBuffersSgis = 32936,
		// Token: 0x04008664 RID: 34404
		SamplesSgis,
		// Token: 0x04008665 RID: 34405
		Samples = 32937,
		// Token: 0x04008666 RID: 34406
		SampleCoverageValue,
		// Token: 0x04008667 RID: 34407
		SampleMaskValueSgis = 32938,
		// Token: 0x04008668 RID: 34408
		SampleCoverageInvert,
		// Token: 0x04008669 RID: 34409
		SampleMaskInvertSgis = 32939,
		// Token: 0x0400866A RID: 34410
		SamplePatternSgis,
		// Token: 0x0400866B RID: 34411
		ColorMatrixSgi = 32945,
		// Token: 0x0400866C RID: 34412
		ColorMatrixStackDepthSgi,
		// Token: 0x0400866D RID: 34413
		MaxColorMatrixStackDepthSgi,
		// Token: 0x0400866E RID: 34414
		PostColorMatrixRedScaleSgi,
		// Token: 0x0400866F RID: 34415
		PostColorMatrixGreenScaleSgi,
		// Token: 0x04008670 RID: 34416
		PostColorMatrixBlueScaleSgi,
		// Token: 0x04008671 RID: 34417
		PostColorMatrixAlphaScaleSgi,
		// Token: 0x04008672 RID: 34418
		PostColorMatrixRedBiasSgi,
		// Token: 0x04008673 RID: 34419
		PostColorMatrixGreenBiasSgi,
		// Token: 0x04008674 RID: 34420
		PostColorMatrixBlueBiasSgi,
		// Token: 0x04008675 RID: 34421
		PostColorMatrixAlphaBiasSgi,
		// Token: 0x04008676 RID: 34422
		TextureColorTableSgi,
		// Token: 0x04008677 RID: 34423
		BlendDstRgb = 32968,
		// Token: 0x04008678 RID: 34424
		BlendSrcRgb,
		// Token: 0x04008679 RID: 34425
		BlendDstAlpha,
		// Token: 0x0400867A RID: 34426
		BlendSrcAlpha,
		// Token: 0x0400867B RID: 34427
		ColorTableSgi = 32976,
		// Token: 0x0400867C RID: 34428
		PostConvolutionColorTableSgi,
		// Token: 0x0400867D RID: 34429
		PostColorMatrixColorTableSgi,
		// Token: 0x0400867E RID: 34430
		MaxElementsVertices = 33000,
		// Token: 0x0400867F RID: 34431
		MaxElementsIndices,
		// Token: 0x04008680 RID: 34432
		PointSizeMinSgis = 33062,
		// Token: 0x04008681 RID: 34433
		PointSizeMaxSgis,
		// Token: 0x04008682 RID: 34434
		PointFadeThresholdSizeSgis,
		// Token: 0x04008683 RID: 34435
		DistanceAttenuationSgis,
		// Token: 0x04008684 RID: 34436
		FogFuncPointsSgis = 33067,
		// Token: 0x04008685 RID: 34437
		MaxFogFuncPointsSgis,
		// Token: 0x04008686 RID: 34438
		PackSkipVolumesSgis = 33072,
		// Token: 0x04008687 RID: 34439
		PackImageDepthSgis,
		// Token: 0x04008688 RID: 34440
		UnpackSkipVolumesSgis,
		// Token: 0x04008689 RID: 34441
		UnpackImageDepthSgis,
		// Token: 0x0400868A RID: 34442
		Texture4DSgis,
		// Token: 0x0400868B RID: 34443
		Max4DTextureSizeSgis = 33080,
		// Token: 0x0400868C RID: 34444
		PixelTexGenSgix,
		// Token: 0x0400868D RID: 34445
		PixelTileBestAlignmentSgix = 33086,
		// Token: 0x0400868E RID: 34446
		PixelTileCacheIncrementSgix,
		// Token: 0x0400868F RID: 34447
		PixelTileWidthSgix,
		// Token: 0x04008690 RID: 34448
		PixelTileHeightSgix,
		// Token: 0x04008691 RID: 34449
		PixelTileGridWidthSgix,
		// Token: 0x04008692 RID: 34450
		PixelTileGridHeightSgix,
		// Token: 0x04008693 RID: 34451
		PixelTileGridDepthSgix,
		// Token: 0x04008694 RID: 34452
		PixelTileCacheSizeSgix,
		// Token: 0x04008695 RID: 34453
		SpriteSgix = 33096,
		// Token: 0x04008696 RID: 34454
		SpriteModeSgix,
		// Token: 0x04008697 RID: 34455
		SpriteAxisSgix,
		// Token: 0x04008698 RID: 34456
		SpriteTranslationSgix,
		// Token: 0x04008699 RID: 34457
		Texture4DBindingSgis = 33103,
		// Token: 0x0400869A RID: 34458
		MaxClipmapDepthSgix = 33143,
		// Token: 0x0400869B RID: 34459
		MaxClipmapVirtualDepthSgix,
		// Token: 0x0400869C RID: 34460
		PostTextureFilterBiasRangeSgix = 33147,
		// Token: 0x0400869D RID: 34461
		PostTextureFilterScaleRangeSgix,
		// Token: 0x0400869E RID: 34462
		ReferencePlaneSgix,
		// Token: 0x0400869F RID: 34463
		ReferencePlaneEquationSgix,
		// Token: 0x040086A0 RID: 34464
		IrInstrument1Sgix,
		// Token: 0x040086A1 RID: 34465
		InstrumentMeasurementsSgix = 33153,
		// Token: 0x040086A2 RID: 34466
		CalligraphicFragmentSgix = 33155,
		// Token: 0x040086A3 RID: 34467
		FramezoomSgix = 33163,
		// Token: 0x040086A4 RID: 34468
		FramezoomFactorSgix,
		// Token: 0x040086A5 RID: 34469
		MaxFramezoomFactorSgix,
		// Token: 0x040086A6 RID: 34470
		GenerateMipmapHint = 33170,
		// Token: 0x040086A7 RID: 34471
		GenerateMipmapHintSgis = 33170,
		// Token: 0x040086A8 RID: 34472
		DeformationsMaskSgix = 33174,
		// Token: 0x040086A9 RID: 34473
		FogOffsetSgix = 33176,
		// Token: 0x040086AA RID: 34474
		FogOffsetValueSgix,
		// Token: 0x040086AB RID: 34475
		LightModelColorControl = 33272,
		// Token: 0x040086AC RID: 34476
		SharedTexturePaletteExt = 33275,
		// Token: 0x040086AD RID: 34477
		MajorVersion = 33307,
		// Token: 0x040086AE RID: 34478
		MinorVersion,
		// Token: 0x040086AF RID: 34479
		NumExtensions,
		// Token: 0x040086B0 RID: 34480
		ConvolutionHintSgix = 33558,
		// Token: 0x040086B1 RID: 34481
		AsyncMarkerSgix = 33577,
		// Token: 0x040086B2 RID: 34482
		PixelTexGenModeSgix = 33579,
		// Token: 0x040086B3 RID: 34483
		AsyncHistogramSgix,
		// Token: 0x040086B4 RID: 34484
		MaxAsyncHistogramSgix,
		// Token: 0x040086B5 RID: 34485
		PixelTextureSgis = 33619,
		// Token: 0x040086B6 RID: 34486
		AsyncTexImageSgix = 33628,
		// Token: 0x040086B7 RID: 34487
		AsyncDrawPixelsSgix,
		// Token: 0x040086B8 RID: 34488
		AsyncReadPixelsSgix,
		// Token: 0x040086B9 RID: 34489
		MaxAsyncTexImageSgix,
		// Token: 0x040086BA RID: 34490
		MaxAsyncDrawPixelsSgix,
		// Token: 0x040086BB RID: 34491
		MaxAsyncReadPixelsSgix,
		// Token: 0x040086BC RID: 34492
		VertexPreclipSgix = 33774,
		// Token: 0x040086BD RID: 34493
		VertexPreclipHintSgix,
		// Token: 0x040086BE RID: 34494
		FragmentLightingSgix = 33792,
		// Token: 0x040086BF RID: 34495
		FragmentColorMaterialSgix,
		// Token: 0x040086C0 RID: 34496
		FragmentColorMaterialFaceSgix,
		// Token: 0x040086C1 RID: 34497
		FragmentColorMaterialParameterSgix,
		// Token: 0x040086C2 RID: 34498
		MaxFragmentLightsSgix,
		// Token: 0x040086C3 RID: 34499
		MaxActiveLightsSgix,
		// Token: 0x040086C4 RID: 34500
		LightEnvModeSgix = 33799,
		// Token: 0x040086C5 RID: 34501
		FragmentLightModelLocalViewerSgix,
		// Token: 0x040086C6 RID: 34502
		FragmentLightModelTwoSideSgix,
		// Token: 0x040086C7 RID: 34503
		FragmentLightModelAmbientSgix,
		// Token: 0x040086C8 RID: 34504
		FragmentLightModelNormalInterpolationSgix,
		// Token: 0x040086C9 RID: 34505
		FragmentLight0Sgix,
		// Token: 0x040086CA RID: 34506
		PackResampleSgix = 33836,
		// Token: 0x040086CB RID: 34507
		UnpackResampleSgix,
		// Token: 0x040086CC RID: 34508
		AliasedPointSizeRange = 33901,
		// Token: 0x040086CD RID: 34509
		AliasedLineWidthRange,
		// Token: 0x040086CE RID: 34510
		ActiveTexture = 34016,
		// Token: 0x040086CF RID: 34511
		MaxRenderbufferSize = 34024,
		// Token: 0x040086D0 RID: 34512
		MaxTextureLodBias = 34045,
		// Token: 0x040086D1 RID: 34513
		TextureBindingCubeMap = 34068,
		// Token: 0x040086D2 RID: 34514
		MaxCubeMapTextureSize = 34076,
		// Token: 0x040086D3 RID: 34515
		PackSubsampleRateSgix = 34208,
		// Token: 0x040086D4 RID: 34516
		UnpackSubsampleRateSgix,
		// Token: 0x040086D5 RID: 34517
		VertexArrayBinding = 34229,
		// Token: 0x040086D6 RID: 34518
		NumCompressedTextureFormats = 34466,
		// Token: 0x040086D7 RID: 34519
		CompressedTextureFormats,
		// Token: 0x040086D8 RID: 34520
		NumProgramBinaryFormats = 34814,
		// Token: 0x040086D9 RID: 34521
		ProgramBinaryFormats,
		// Token: 0x040086DA RID: 34522
		StencilBackFunc,
		// Token: 0x040086DB RID: 34523
		StencilBackFail,
		// Token: 0x040086DC RID: 34524
		StencilBackPassDepthFail,
		// Token: 0x040086DD RID: 34525
		StencilBackPassDepthPass,
		// Token: 0x040086DE RID: 34526
		MaxDrawBuffers = 34852,
		// Token: 0x040086DF RID: 34527
		DrawBuffer0,
		// Token: 0x040086E0 RID: 34528
		DrawBuffer1,
		// Token: 0x040086E1 RID: 34529
		DrawBuffer2,
		// Token: 0x040086E2 RID: 34530
		DrawBuffer3,
		// Token: 0x040086E3 RID: 34531
		DrawBuffer4,
		// Token: 0x040086E4 RID: 34532
		DrawBuffer5,
		// Token: 0x040086E5 RID: 34533
		DrawBuffer6,
		// Token: 0x040086E6 RID: 34534
		DrawBuffer7,
		// Token: 0x040086E7 RID: 34535
		DrawBuffer8,
		// Token: 0x040086E8 RID: 34536
		DrawBuffer9,
		// Token: 0x040086E9 RID: 34537
		DrawBuffer10,
		// Token: 0x040086EA RID: 34538
		DrawBuffer11,
		// Token: 0x040086EB RID: 34539
		DrawBuffer12,
		// Token: 0x040086EC RID: 34540
		DrawBuffer13,
		// Token: 0x040086ED RID: 34541
		DrawBuffer14,
		// Token: 0x040086EE RID: 34542
		DrawBuffer15,
		// Token: 0x040086EF RID: 34543
		BlendEquationAlpha = 34877,
		// Token: 0x040086F0 RID: 34544
		MaxVertexAttribs = 34921,
		// Token: 0x040086F1 RID: 34545
		MaxTextureImageUnits = 34930,
		// Token: 0x040086F2 RID: 34546
		ArrayBufferBinding = 34964,
		// Token: 0x040086F3 RID: 34547
		ElementArrayBufferBinding,
		// Token: 0x040086F4 RID: 34548
		PixelPackBufferBinding = 35053,
		// Token: 0x040086F5 RID: 34549
		PixelUnpackBufferBinding = 35055,
		// Token: 0x040086F6 RID: 34550
		MaxArrayTextureLayers = 35071,
		// Token: 0x040086F7 RID: 34551
		MinProgramTexelOffset = 35076,
		// Token: 0x040086F8 RID: 34552
		MaxProgramTexelOffset,
		// Token: 0x040086F9 RID: 34553
		UniformBufferBinding = 35368,
		// Token: 0x040086FA RID: 34554
		MaxVertexUniformBlocks = 35371,
		// Token: 0x040086FB RID: 34555
		MaxFragmentUniformBlocks = 35373,
		// Token: 0x040086FC RID: 34556
		MaxCombinedUniformBlocks,
		// Token: 0x040086FD RID: 34557
		MaxUniformBufferBindings,
		// Token: 0x040086FE RID: 34558
		MaxUniformBlockSize,
		// Token: 0x040086FF RID: 34559
		MaxCombinedVertexUniformComponents,
		// Token: 0x04008700 RID: 34560
		MaxCombinedFragmentUniformComponents = 35379,
		// Token: 0x04008701 RID: 34561
		UniformBufferOffsetAlignment,
		// Token: 0x04008702 RID: 34562
		MaxFragmentUniformComponents = 35657,
		// Token: 0x04008703 RID: 34563
		MaxVertexUniformComponents,
		// Token: 0x04008704 RID: 34564
		MaxVaryingComponents,
		// Token: 0x04008705 RID: 34565
		MaxVertexTextureImageUnits,
		// Token: 0x04008706 RID: 34566
		MaxCombinedTextureImageUnits,
		// Token: 0x04008707 RID: 34567
		FragmentShaderDerivativeHint = 35723,
		// Token: 0x04008708 RID: 34568
		CurrentProgram = 35725,
		// Token: 0x04008709 RID: 34569
		ImplementationColorReadType = 35738,
		// Token: 0x0400870A RID: 34570
		ImplementationColorReadFormat,
		// Token: 0x0400870B RID: 34571
		TextureBinding2DArray = 35869,
		// Token: 0x0400870C RID: 34572
		MaxTransformFeedbackSeparateComponents = 35968,
		// Token: 0x0400870D RID: 34573
		RasterizerDiscard = 35977,
		// Token: 0x0400870E RID: 34574
		MaxTransformFeedbackInterleavedComponents,
		// Token: 0x0400870F RID: 34575
		MaxTransformFeedbackSeparateAttribs,
		// Token: 0x04008710 RID: 34576
		TransformFeedbackBufferBinding = 35983,
		// Token: 0x04008711 RID: 34577
		StencilBackRef = 36003,
		// Token: 0x04008712 RID: 34578
		StencilBackValueMask,
		// Token: 0x04008713 RID: 34579
		StencilBackWritemask,
		// Token: 0x04008714 RID: 34580
		DrawFramebufferBinding,
		// Token: 0x04008715 RID: 34581
		FramebufferBinding = 36006,
		// Token: 0x04008716 RID: 34582
		RenderbufferBinding,
		// Token: 0x04008717 RID: 34583
		ReadFramebufferBinding = 36010,
		// Token: 0x04008718 RID: 34584
		MaxColorAttachments = 36063,
		// Token: 0x04008719 RID: 34585
		MaxSamples = 36183,
		// Token: 0x0400871A RID: 34586
		PrimitiveRestartFixedIndex = 36201,
		// Token: 0x0400871B RID: 34587
		MaxElementIndex = 36203,
		// Token: 0x0400871C RID: 34588
		ShaderBinaryFormats = 36344,
		// Token: 0x0400871D RID: 34589
		NumShaderBinaryFormats,
		// Token: 0x0400871E RID: 34590
		ShaderCompiler,
		// Token: 0x0400871F RID: 34591
		MaxVertexUniformVectors,
		// Token: 0x04008720 RID: 34592
		MaxVaryingVectors,
		// Token: 0x04008721 RID: 34593
		MaxFragmentUniformVectors,
		// Token: 0x04008722 RID: 34594
		TransformFeedbackPaused = 36387,
		// Token: 0x04008723 RID: 34595
		TransformFeedbackActive,
		// Token: 0x04008724 RID: 34596
		TransformFeedbackBinding,
		// Token: 0x04008725 RID: 34597
		TimestampExt = 36392,
		// Token: 0x04008726 RID: 34598
		CopyReadBufferBinding = 36662,
		// Token: 0x04008727 RID: 34599
		CopyWriteBufferBinding,
		// Token: 0x04008728 RID: 34600
		GpuDisjointExt = 36795,
		// Token: 0x04008729 RID: 34601
		MaxMultiviewBuffersExt = 37106,
		// Token: 0x0400872A RID: 34602
		MaxServerWaitTimeout = 37137,
		// Token: 0x0400872B RID: 34603
		MaxVertexOutputComponents = 37154,
		// Token: 0x0400872C RID: 34604
		MaxFragmentInputComponents = 37157
	}
}
