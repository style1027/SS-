using System;

namespace OpenTK.Graphics.OpenGL4
{
	// Token: 0x02000761 RID: 1889
	public enum Version40
	{
		// Token: 0x04007319 RID: 29465
		Quads = 7,
		// Token: 0x0400731A RID: 29466
		Patches = 14,
		// Token: 0x0400731B RID: 29467
		UniformBlockReferencedByTessControlShader = 34032,
		// Token: 0x0400731C RID: 29468
		UniformBlockReferencedByTessEvaluationShader,
		// Token: 0x0400731D RID: 29469
		MaxTessControlInputComponents = 34924,
		// Token: 0x0400731E RID: 29470
		MaxTessEvaluationInputComponents,
		// Token: 0x0400731F RID: 29471
		GeometryShaderInvocations = 34943,
		// Token: 0x04007320 RID: 29472
		SampleShading = 35894,
		// Token: 0x04007321 RID: 29473
		MinSampleShadingValue,
		// Token: 0x04007322 RID: 29474
		ActiveSubroutines = 36325,
		// Token: 0x04007323 RID: 29475
		ActiveSubroutineUniforms,
		// Token: 0x04007324 RID: 29476
		MaxSubroutines,
		// Token: 0x04007325 RID: 29477
		MaxSubroutineUniformLocations,
		// Token: 0x04007326 RID: 29478
		MaxCombinedTessControlUniformComponents = 36382,
		// Token: 0x04007327 RID: 29479
		MaxCombinedTessEvaluationUniformComponents,
		// Token: 0x04007328 RID: 29480
		TransformFeedback = 36386,
		// Token: 0x04007329 RID: 29481
		TransformFeedbackBufferPaused,
		// Token: 0x0400732A RID: 29482
		TransformFeedbackBufferActive,
		// Token: 0x0400732B RID: 29483
		TransformFeedbackBinding,
		// Token: 0x0400732C RID: 29484
		ActiveSubroutineUniformLocations = 36423,
		// Token: 0x0400732D RID: 29485
		ActiveSubroutineMaxLength,
		// Token: 0x0400732E RID: 29486
		ActiveSubroutineUniformMaxLength,
		// Token: 0x0400732F RID: 29487
		NumCompatibleSubroutines,
		// Token: 0x04007330 RID: 29488
		CompatibleSubroutines,
		// Token: 0x04007331 RID: 29489
		MaxGeometryShaderInvocations = 36442,
		// Token: 0x04007332 RID: 29490
		MinFragmentInterpolationOffset,
		// Token: 0x04007333 RID: 29491
		MaxFragmentInterpolationOffset,
		// Token: 0x04007334 RID: 29492
		FragmentInterpolationOffsetBits,
		// Token: 0x04007335 RID: 29493
		MinProgramTextureGatherOffset,
		// Token: 0x04007336 RID: 29494
		MaxProgramTextureGatherOffset,
		// Token: 0x04007337 RID: 29495
		MaxTransformFeedbackBuffers = 36464,
		// Token: 0x04007338 RID: 29496
		MaxVertexStreams,
		// Token: 0x04007339 RID: 29497
		PatchVertices,
		// Token: 0x0400733A RID: 29498
		PatchDefaultInnerLevel,
		// Token: 0x0400733B RID: 29499
		PatchDefaultOuterLevel,
		// Token: 0x0400733C RID: 29500
		TessControlOutputVertices,
		// Token: 0x0400733D RID: 29501
		TessGenMode,
		// Token: 0x0400733E RID: 29502
		TessGenSpacing,
		// Token: 0x0400733F RID: 29503
		TessGenVertexOrder,
		// Token: 0x04007340 RID: 29504
		TessGenPointMode,
		// Token: 0x04007341 RID: 29505
		Isolines,
		// Token: 0x04007342 RID: 29506
		FractionalOdd,
		// Token: 0x04007343 RID: 29507
		FractionalEven,
		// Token: 0x04007344 RID: 29508
		MaxPatchVertices,
		// Token: 0x04007345 RID: 29509
		MaxTessGenLevel,
		// Token: 0x04007346 RID: 29510
		MaxTessControlUniformComponents,
		// Token: 0x04007347 RID: 29511
		MaxTessEvaluationUniformComponents,
		// Token: 0x04007348 RID: 29512
		MaxTessControlTextureImageUnits,
		// Token: 0x04007349 RID: 29513
		MaxTessEvaluationTextureImageUnits,
		// Token: 0x0400734A RID: 29514
		MaxTessControlOutputComponents,
		// Token: 0x0400734B RID: 29515
		MaxTessPatchComponents,
		// Token: 0x0400734C RID: 29516
		MaxTessControlTotalOutputComponents,
		// Token: 0x0400734D RID: 29517
		MaxTessEvaluationOutputComponents,
		// Token: 0x0400734E RID: 29518
		TessEvaluationShader,
		// Token: 0x0400734F RID: 29519
		TessControlShader,
		// Token: 0x04007350 RID: 29520
		MaxTessControlUniformBlocks,
		// Token: 0x04007351 RID: 29521
		MaxTessEvaluationUniformBlocks,
		// Token: 0x04007352 RID: 29522
		DrawIndirectBuffer = 36671,
		// Token: 0x04007353 RID: 29523
		DrawIndirectBufferBinding = 36675,
		// Token: 0x04007354 RID: 29524
		DoubleMat2 = 36678,
		// Token: 0x04007355 RID: 29525
		DoubleMat3,
		// Token: 0x04007356 RID: 29526
		DoubleMat4,
		// Token: 0x04007357 RID: 29527
		DoubleMat2x3,
		// Token: 0x04007358 RID: 29528
		DoubleMat2x4,
		// Token: 0x04007359 RID: 29529
		DoubleMat3x2,
		// Token: 0x0400735A RID: 29530
		DoubleMat3x4,
		// Token: 0x0400735B RID: 29531
		DoubleMat4x2,
		// Token: 0x0400735C RID: 29532
		DoubleMat4x3,
		// Token: 0x0400735D RID: 29533
		DoubleVec2 = 36860,
		// Token: 0x0400735E RID: 29534
		DoubleVec3,
		// Token: 0x0400735F RID: 29535
		DoubleVec4,
		// Token: 0x04007360 RID: 29536
		TextureCubeMapArray = 36873,
		// Token: 0x04007361 RID: 29537
		TextureBindingCubeMapArray,
		// Token: 0x04007362 RID: 29538
		ProxyTextureCubeMapArray,
		// Token: 0x04007363 RID: 29539
		SamplerCubeMapArray,
		// Token: 0x04007364 RID: 29540
		SamplerCubeMapArrayShadow,
		// Token: 0x04007365 RID: 29541
		IntSamplerCubeMapArray,
		// Token: 0x04007366 RID: 29542
		UnsignedIntSamplerCubeMapArray
	}
}
