using System;

namespace OpenTK.Graphics.OpenGL
{
	// Token: 0x020004A2 RID: 1186
	public enum Version43
	{
		// Token: 0x04004957 RID: 18775
		ContextFlagDebugBit = 2,
		// Token: 0x04004958 RID: 18776
		ComputeShaderBit = 32,
		// Token: 0x04004959 RID: 18777
		ShaderStorageBarrierBit = 8192,
		// Token: 0x0400495A RID: 18778
		StackOverflow = 1283,
		// Token: 0x0400495B RID: 18779
		StackUnderflow,
		// Token: 0x0400495C RID: 18780
		VertexArray = 32884,
		// Token: 0x0400495D RID: 18781
		DebugOutputSynchronous = 33346,
		// Token: 0x0400495E RID: 18782
		DebugNextLoggedMessageLength,
		// Token: 0x0400495F RID: 18783
		DebugCallbackFunction,
		// Token: 0x04004960 RID: 18784
		DebugCallbackUserParam,
		// Token: 0x04004961 RID: 18785
		DebugSourceApi,
		// Token: 0x04004962 RID: 18786
		DebugSourceWindowSystem,
		// Token: 0x04004963 RID: 18787
		DebugSourceShaderCompiler,
		// Token: 0x04004964 RID: 18788
		DebugSourceThirdParty,
		// Token: 0x04004965 RID: 18789
		DebugSourceApplication,
		// Token: 0x04004966 RID: 18790
		DebugSourceOther,
		// Token: 0x04004967 RID: 18791
		DebugTypeError,
		// Token: 0x04004968 RID: 18792
		DebugTypeDeprecatedBehavior,
		// Token: 0x04004969 RID: 18793
		DebugTypeUndefinedBehavior,
		// Token: 0x0400496A RID: 18794
		DebugTypePortability,
		// Token: 0x0400496B RID: 18795
		DebugTypePerformance,
		// Token: 0x0400496C RID: 18796
		DebugTypeOther,
		// Token: 0x0400496D RID: 18797
		MaxComputeSharedMemorySize = 33378,
		// Token: 0x0400496E RID: 18798
		MaxComputeUniformComponents,
		// Token: 0x0400496F RID: 18799
		MaxComputeAtomicCounterBuffers,
		// Token: 0x04004970 RID: 18800
		MaxComputeAtomicCounters,
		// Token: 0x04004971 RID: 18801
		MaxCombinedComputeUniformComponents,
		// Token: 0x04004972 RID: 18802
		ComputeWorkGroupSize,
		// Token: 0x04004973 RID: 18803
		DebugTypeMarker,
		// Token: 0x04004974 RID: 18804
		DebugTypePushGroup,
		// Token: 0x04004975 RID: 18805
		DebugTypePopGroup,
		// Token: 0x04004976 RID: 18806
		DebugSeverityNotification,
		// Token: 0x04004977 RID: 18807
		MaxDebugGroupStackDepth,
		// Token: 0x04004978 RID: 18808
		DebugGroupStackDepth,
		// Token: 0x04004979 RID: 18809
		MaxUniformLocations,
		// Token: 0x0400497A RID: 18810
		InternalformatSupported,
		// Token: 0x0400497B RID: 18811
		InternalformatPreferred,
		// Token: 0x0400497C RID: 18812
		InternalformatRedSize,
		// Token: 0x0400497D RID: 18813
		InternalformatGreenSize,
		// Token: 0x0400497E RID: 18814
		InternalformatBlueSize,
		// Token: 0x0400497F RID: 18815
		InternalformatAlphaSize,
		// Token: 0x04004980 RID: 18816
		InternalformatDepthSize,
		// Token: 0x04004981 RID: 18817
		InternalformatStencilSize,
		// Token: 0x04004982 RID: 18818
		InternalformatSharedSize,
		// Token: 0x04004983 RID: 18819
		InternalformatRedType,
		// Token: 0x04004984 RID: 18820
		InternalformatGreenType,
		// Token: 0x04004985 RID: 18821
		InternalformatBlueType,
		// Token: 0x04004986 RID: 18822
		InternalformatAlphaType,
		// Token: 0x04004987 RID: 18823
		InternalformatDepthType,
		// Token: 0x04004988 RID: 18824
		InternalformatStencilType,
		// Token: 0x04004989 RID: 18825
		MaxWidth,
		// Token: 0x0400498A RID: 18826
		MaxHeight,
		// Token: 0x0400498B RID: 18827
		MaxDepth,
		// Token: 0x0400498C RID: 18828
		MaxLayers,
		// Token: 0x0400498D RID: 18829
		MaxCombinedDimensions,
		// Token: 0x0400498E RID: 18830
		ColorComponents,
		// Token: 0x0400498F RID: 18831
		DepthComponents,
		// Token: 0x04004990 RID: 18832
		StencilComponents,
		// Token: 0x04004991 RID: 18833
		ColorRenderable,
		// Token: 0x04004992 RID: 18834
		DepthRenderable,
		// Token: 0x04004993 RID: 18835
		StencilRenderable,
		// Token: 0x04004994 RID: 18836
		FramebufferRenderable,
		// Token: 0x04004995 RID: 18837
		FramebufferRenderableLayered,
		// Token: 0x04004996 RID: 18838
		FramebufferBlend,
		// Token: 0x04004997 RID: 18839
		ReadPixels,
		// Token: 0x04004998 RID: 18840
		ReadPixelsFormat,
		// Token: 0x04004999 RID: 18841
		ReadPixelsType,
		// Token: 0x0400499A RID: 18842
		TextureImageFormat,
		// Token: 0x0400499B RID: 18843
		TextureImageType,
		// Token: 0x0400499C RID: 18844
		GetTextureImageFormat,
		// Token: 0x0400499D RID: 18845
		GetTextureImageType,
		// Token: 0x0400499E RID: 18846
		Mipmap,
		// Token: 0x0400499F RID: 18847
		ManualGenerateMipmap,
		// Token: 0x040049A0 RID: 18848
		AutoGenerateMipmap,
		// Token: 0x040049A1 RID: 18849
		ColorEncoding,
		// Token: 0x040049A2 RID: 18850
		SrgbRead,
		// Token: 0x040049A3 RID: 18851
		SrgbWrite,
		// Token: 0x040049A4 RID: 18852
		Filter = 33434,
		// Token: 0x040049A5 RID: 18853
		VertexTexture,
		// Token: 0x040049A6 RID: 18854
		TessControlTexture,
		// Token: 0x040049A7 RID: 18855
		TessEvaluationTexture,
		// Token: 0x040049A8 RID: 18856
		GeometryTexture,
		// Token: 0x040049A9 RID: 18857
		FragmentTexture,
		// Token: 0x040049AA RID: 18858
		ComputeTexture,
		// Token: 0x040049AB RID: 18859
		TextureShadow,
		// Token: 0x040049AC RID: 18860
		TextureGather,
		// Token: 0x040049AD RID: 18861
		TextureGatherShadow,
		// Token: 0x040049AE RID: 18862
		ShaderImageLoad,
		// Token: 0x040049AF RID: 18863
		ShaderImageStore,
		// Token: 0x040049B0 RID: 18864
		ShaderImageAtomic,
		// Token: 0x040049B1 RID: 18865
		ImageTexelSize,
		// Token: 0x040049B2 RID: 18866
		ImageCompatibilityClass,
		// Token: 0x040049B3 RID: 18867
		ImagePixelFormat,
		// Token: 0x040049B4 RID: 18868
		ImagePixelType,
		// Token: 0x040049B5 RID: 18869
		SimultaneousTextureAndDepthTest = 33452,
		// Token: 0x040049B6 RID: 18870
		SimultaneousTextureAndStencilTest,
		// Token: 0x040049B7 RID: 18871
		SimultaneousTextureAndDepthWrite,
		// Token: 0x040049B8 RID: 18872
		SimultaneousTextureAndStencilWrite,
		// Token: 0x040049B9 RID: 18873
		TextureCompressedBlockWidth = 33457,
		// Token: 0x040049BA RID: 18874
		TextureCompressedBlockHeight,
		// Token: 0x040049BB RID: 18875
		TextureCompressedBlockSize,
		// Token: 0x040049BC RID: 18876
		ClearBuffer,
		// Token: 0x040049BD RID: 18877
		TextureView,
		// Token: 0x040049BE RID: 18878
		ViewCompatibilityClass,
		// Token: 0x040049BF RID: 18879
		FullSupport,
		// Token: 0x040049C0 RID: 18880
		CaveatSupport,
		// Token: 0x040049C1 RID: 18881
		ImageClass4X32,
		// Token: 0x040049C2 RID: 18882
		ImageClass2X32,
		// Token: 0x040049C3 RID: 18883
		ImageClass1X32,
		// Token: 0x040049C4 RID: 18884
		ImageClass4X16,
		// Token: 0x040049C5 RID: 18885
		ImageClass2X16,
		// Token: 0x040049C6 RID: 18886
		ImageClass1X16,
		// Token: 0x040049C7 RID: 18887
		ImageClass4X8,
		// Token: 0x040049C8 RID: 18888
		ImageClass2X8,
		// Token: 0x040049C9 RID: 18889
		ImageClass1X8,
		// Token: 0x040049CA RID: 18890
		ImageClass111110,
		// Token: 0x040049CB RID: 18891
		ImageClass1010102,
		// Token: 0x040049CC RID: 18892
		ViewClass128Bits,
		// Token: 0x040049CD RID: 18893
		ViewClass96Bits,
		// Token: 0x040049CE RID: 18894
		ViewClass64Bits,
		// Token: 0x040049CF RID: 18895
		ViewClass48Bits,
		// Token: 0x040049D0 RID: 18896
		ViewClass32Bits,
		// Token: 0x040049D1 RID: 18897
		ViewClass24Bits,
		// Token: 0x040049D2 RID: 18898
		ViewClass16Bits,
		// Token: 0x040049D3 RID: 18899
		ViewClass8Bits,
		// Token: 0x040049D4 RID: 18900
		ViewClassS3tcDxt1Rgb,
		// Token: 0x040049D5 RID: 18901
		ViewClassS3tcDxt1Rgba,
		// Token: 0x040049D6 RID: 18902
		ViewClassS3tcDxt3Rgba,
		// Token: 0x040049D7 RID: 18903
		ViewClassS3tcDxt5Rgba,
		// Token: 0x040049D8 RID: 18904
		ViewClassRgtc1Red,
		// Token: 0x040049D9 RID: 18905
		ViewClassRgtc2Rg,
		// Token: 0x040049DA RID: 18906
		ViewClassBptcUnorm,
		// Token: 0x040049DB RID: 18907
		ViewClassBptcFloat,
		// Token: 0x040049DC RID: 18908
		VertexAttribBinding,
		// Token: 0x040049DD RID: 18909
		VertexAttribRelativeOffset,
		// Token: 0x040049DE RID: 18910
		VertexBindingDivisor,
		// Token: 0x040049DF RID: 18911
		VertexBindingOffset,
		// Token: 0x040049E0 RID: 18912
		VertexBindingStride,
		// Token: 0x040049E1 RID: 18913
		MaxVertexAttribRelativeOffset,
		// Token: 0x040049E2 RID: 18914
		MaxVertexAttribBindings,
		// Token: 0x040049E3 RID: 18915
		TextureViewMinLevel,
		// Token: 0x040049E4 RID: 18916
		TextureViewNumLevels,
		// Token: 0x040049E5 RID: 18917
		TextureViewMinLayer,
		// Token: 0x040049E6 RID: 18918
		TextureViewNumLayers,
		// Token: 0x040049E7 RID: 18919
		TextureImmutableLevels,
		// Token: 0x040049E8 RID: 18920
		Buffer,
		// Token: 0x040049E9 RID: 18921
		Shader,
		// Token: 0x040049EA RID: 18922
		Program,
		// Token: 0x040049EB RID: 18923
		Query,
		// Token: 0x040049EC RID: 18924
		ProgramPipeline,
		// Token: 0x040049ED RID: 18925
		Sampler = 33510,
		// Token: 0x040049EE RID: 18926
		DisplayList,
		// Token: 0x040049EF RID: 18927
		MaxLabelLength,
		// Token: 0x040049F0 RID: 18928
		NumShadingLanguageVersions,
		// Token: 0x040049F1 RID: 18929
		VertexAttribArrayLong = 34638,
		// Token: 0x040049F2 RID: 18930
		PrimitiveRestartFixedIndex = 36201,
		// Token: 0x040049F3 RID: 18931
		AnySamplesPassedConservative,
		// Token: 0x040049F4 RID: 18932
		MaxElementIndex,
		// Token: 0x040049F5 RID: 18933
		MaxCombinedShaderOutputResources = 36665,
		// Token: 0x040049F6 RID: 18934
		VertexBindingBuffer = 36687,
		// Token: 0x040049F7 RID: 18935
		ShaderStorageBuffer = 37074,
		// Token: 0x040049F8 RID: 18936
		ShaderStorageBufferBinding,
		// Token: 0x040049F9 RID: 18937
		ShaderStorageBufferStart,
		// Token: 0x040049FA RID: 18938
		ShaderStorageBufferSize,
		// Token: 0x040049FB RID: 18939
		MaxVertexShaderStorageBlocks,
		// Token: 0x040049FC RID: 18940
		MaxGeometryShaderStorageBlocks,
		// Token: 0x040049FD RID: 18941
		MaxTessControlShaderStorageBlocks,
		// Token: 0x040049FE RID: 18942
		MaxTessEvaluationShaderStorageBlocks,
		// Token: 0x040049FF RID: 18943
		MaxFragmentShaderStorageBlocks,
		// Token: 0x04004A00 RID: 18944
		MaxComputeShaderStorageBlocks,
		// Token: 0x04004A01 RID: 18945
		MaxCombinedShaderStorageBlocks,
		// Token: 0x04004A02 RID: 18946
		MaxShaderStorageBufferBindings,
		// Token: 0x04004A03 RID: 18947
		MaxShaderStorageBlockSize,
		// Token: 0x04004A04 RID: 18948
		ShaderStorageBufferOffsetAlignment,
		// Token: 0x04004A05 RID: 18949
		DepthStencilTextureMode = 37098,
		// Token: 0x04004A06 RID: 18950
		MaxComputeWorkGroupInvocations,
		// Token: 0x04004A07 RID: 18951
		UniformBlockReferencedByComputeShader,
		// Token: 0x04004A08 RID: 18952
		AtomicCounterBufferReferencedByComputeShader,
		// Token: 0x04004A09 RID: 18953
		DispatchIndirectBuffer,
		// Token: 0x04004A0A RID: 18954
		DispatchIndirectBufferBinding,
		// Token: 0x04004A0B RID: 18955
		MaxDebugMessageLength = 37187,
		// Token: 0x04004A0C RID: 18956
		MaxDebugLoggedMessages,
		// Token: 0x04004A0D RID: 18957
		DebugLoggedMessages,
		// Token: 0x04004A0E RID: 18958
		DebugSeverityHigh,
		// Token: 0x04004A0F RID: 18959
		DebugSeverityMedium,
		// Token: 0x04004A10 RID: 18960
		DebugSeverityLow,
		// Token: 0x04004A11 RID: 18961
		TextureBufferOffset = 37277,
		// Token: 0x04004A12 RID: 18962
		TextureBufferSize,
		// Token: 0x04004A13 RID: 18963
		TextureBufferOffsetAlignment,
		// Token: 0x04004A14 RID: 18964
		ComputeShader = 37305,
		// Token: 0x04004A15 RID: 18965
		MaxComputeUniformBlocks = 37307,
		// Token: 0x04004A16 RID: 18966
		MaxComputeTextureImageUnits,
		// Token: 0x04004A17 RID: 18967
		MaxComputeImageUniforms,
		// Token: 0x04004A18 RID: 18968
		MaxComputeWorkGroupCount,
		// Token: 0x04004A19 RID: 18969
		MaxComputeWorkGroupSize,
		// Token: 0x04004A1A RID: 18970
		CompressedR11Eac = 37488,
		// Token: 0x04004A1B RID: 18971
		CompressedSignedR11Eac,
		// Token: 0x04004A1C RID: 18972
		CompressedRg11Eac,
		// Token: 0x04004A1D RID: 18973
		CompressedSignedRg11Eac,
		// Token: 0x04004A1E RID: 18974
		CompressedRgb8Etc2,
		// Token: 0x04004A1F RID: 18975
		CompressedSrgb8Etc2,
		// Token: 0x04004A20 RID: 18976
		CompressedRgb8PunchthroughAlpha1Etc2,
		// Token: 0x04004A21 RID: 18977
		CompressedSrgb8PunchthroughAlpha1Etc2,
		// Token: 0x04004A22 RID: 18978
		CompressedRgba8Etc2Eac,
		// Token: 0x04004A23 RID: 18979
		CompressedSrgb8Alpha8Etc2Eac,
		// Token: 0x04004A24 RID: 18980
		DebugOutput = 37600,
		// Token: 0x04004A25 RID: 18981
		Uniform,
		// Token: 0x04004A26 RID: 18982
		UniformBlock,
		// Token: 0x04004A27 RID: 18983
		ProgramInput,
		// Token: 0x04004A28 RID: 18984
		ProgramOutput,
		// Token: 0x04004A29 RID: 18985
		BufferVariable,
		// Token: 0x04004A2A RID: 18986
		ShaderStorageBlock,
		// Token: 0x04004A2B RID: 18987
		IsPerPatch,
		// Token: 0x04004A2C RID: 18988
		VertexSubroutine,
		// Token: 0x04004A2D RID: 18989
		TessControlSubroutine,
		// Token: 0x04004A2E RID: 18990
		TessEvaluationSubroutine,
		// Token: 0x04004A2F RID: 18991
		GeometrySubroutine,
		// Token: 0x04004A30 RID: 18992
		FragmentSubroutine,
		// Token: 0x04004A31 RID: 18993
		ComputeSubroutine,
		// Token: 0x04004A32 RID: 18994
		VertexSubroutineUniform,
		// Token: 0x04004A33 RID: 18995
		TessControlSubroutineUniform,
		// Token: 0x04004A34 RID: 18996
		TessEvaluationSubroutineUniform,
		// Token: 0x04004A35 RID: 18997
		GeometrySubroutineUniform,
		// Token: 0x04004A36 RID: 18998
		FragmentSubroutineUniform,
		// Token: 0x04004A37 RID: 18999
		ComputeSubroutineUniform,
		// Token: 0x04004A38 RID: 19000
		TransformFeedbackVarying,
		// Token: 0x04004A39 RID: 19001
		ActiveResources,
		// Token: 0x04004A3A RID: 19002
		MaxNameLength,
		// Token: 0x04004A3B RID: 19003
		MaxNumActiveVariables,
		// Token: 0x04004A3C RID: 19004
		MaxNumCompatibleSubroutines,
		// Token: 0x04004A3D RID: 19005
		NameLength,
		// Token: 0x04004A3E RID: 19006
		Type,
		// Token: 0x04004A3F RID: 19007
		ArraySize,
		// Token: 0x04004A40 RID: 19008
		Offset,
		// Token: 0x04004A41 RID: 19009
		BlockIndex,
		// Token: 0x04004A42 RID: 19010
		ArrayStride,
		// Token: 0x04004A43 RID: 19011
		MatrixStride,
		// Token: 0x04004A44 RID: 19012
		IsRowMajor,
		// Token: 0x04004A45 RID: 19013
		AtomicCounterBufferIndex,
		// Token: 0x04004A46 RID: 19014
		BufferBinding,
		// Token: 0x04004A47 RID: 19015
		BufferDataSize,
		// Token: 0x04004A48 RID: 19016
		NumActiveVariables,
		// Token: 0x04004A49 RID: 19017
		ActiveVariables,
		// Token: 0x04004A4A RID: 19018
		ReferencedByVertexShader,
		// Token: 0x04004A4B RID: 19019
		ReferencedByTessControlShader,
		// Token: 0x04004A4C RID: 19020
		ReferencedByTessEvaluationShader,
		// Token: 0x04004A4D RID: 19021
		ReferencedByGeometryShader,
		// Token: 0x04004A4E RID: 19022
		ReferencedByFragmentShader,
		// Token: 0x04004A4F RID: 19023
		ReferencedByComputeShader,
		// Token: 0x04004A50 RID: 19024
		TopLevelArraySize,
		// Token: 0x04004A51 RID: 19025
		TopLevelArrayStride,
		// Token: 0x04004A52 RID: 19026
		Location,
		// Token: 0x04004A53 RID: 19027
		LocationIndex,
		// Token: 0x04004A54 RID: 19028
		FramebufferDefaultWidth,
		// Token: 0x04004A55 RID: 19029
		FramebufferDefaultHeight,
		// Token: 0x04004A56 RID: 19030
		FramebufferDefaultLayers,
		// Token: 0x04004A57 RID: 19031
		FramebufferDefaultSamples,
		// Token: 0x04004A58 RID: 19032
		FramebufferDefaultFixedSampleLocations,
		// Token: 0x04004A59 RID: 19033
		MaxFramebufferWidth,
		// Token: 0x04004A5A RID: 19034
		MaxFramebufferHeight,
		// Token: 0x04004A5B RID: 19035
		MaxFramebufferLayers,
		// Token: 0x04004A5C RID: 19036
		MaxFramebufferSamples
	}
}
