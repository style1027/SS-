using System;

namespace OpenTK.Graphics.OpenGL
{
	// Token: 0x020003FF RID: 1023
	public enum PixelInternalFormat
	{
		// Token: 0x04003DA6 RID: 15782
		DepthComponent = 6402,
		// Token: 0x04003DA7 RID: 15783
		Alpha = 6406,
		// Token: 0x04003DA8 RID: 15784
		Rgb,
		// Token: 0x04003DA9 RID: 15785
		Rgba,
		// Token: 0x04003DAA RID: 15786
		Luminance,
		// Token: 0x04003DAB RID: 15787
		LuminanceAlpha,
		// Token: 0x04003DAC RID: 15788
		R3G3B2 = 10768,
		// Token: 0x04003DAD RID: 15789
		Alpha4 = 32827,
		// Token: 0x04003DAE RID: 15790
		Alpha8,
		// Token: 0x04003DAF RID: 15791
		Alpha12,
		// Token: 0x04003DB0 RID: 15792
		Alpha16,
		// Token: 0x04003DB1 RID: 15793
		Luminance4,
		// Token: 0x04003DB2 RID: 15794
		Luminance8,
		// Token: 0x04003DB3 RID: 15795
		Luminance12,
		// Token: 0x04003DB4 RID: 15796
		Luminance16,
		// Token: 0x04003DB5 RID: 15797
		Luminance4Alpha4,
		// Token: 0x04003DB6 RID: 15798
		Luminance6Alpha2,
		// Token: 0x04003DB7 RID: 15799
		Luminance8Alpha8,
		// Token: 0x04003DB8 RID: 15800
		Luminance12Alpha4,
		// Token: 0x04003DB9 RID: 15801
		Luminance12Alpha12,
		// Token: 0x04003DBA RID: 15802
		Luminance16Alpha16,
		// Token: 0x04003DBB RID: 15803
		Intensity,
		// Token: 0x04003DBC RID: 15804
		Intensity4,
		// Token: 0x04003DBD RID: 15805
		Intensity8,
		// Token: 0x04003DBE RID: 15806
		Intensity12,
		// Token: 0x04003DBF RID: 15807
		Intensity16,
		// Token: 0x04003DC0 RID: 15808
		Rgb2Ext,
		// Token: 0x04003DC1 RID: 15809
		Rgb4,
		// Token: 0x04003DC2 RID: 15810
		Rgb5,
		// Token: 0x04003DC3 RID: 15811
		Rgb8,
		// Token: 0x04003DC4 RID: 15812
		Rgb10,
		// Token: 0x04003DC5 RID: 15813
		Rgb12,
		// Token: 0x04003DC6 RID: 15814
		Rgb16,
		// Token: 0x04003DC7 RID: 15815
		Rgba2,
		// Token: 0x04003DC8 RID: 15816
		Rgba4,
		// Token: 0x04003DC9 RID: 15817
		Rgb5A1,
		// Token: 0x04003DCA RID: 15818
		Rgba8,
		// Token: 0x04003DCB RID: 15819
		Rgb10A2,
		// Token: 0x04003DCC RID: 15820
		Rgba12,
		// Token: 0x04003DCD RID: 15821
		Rgba16,
		// Token: 0x04003DCE RID: 15822
		DualAlpha4Sgis = 33040,
		// Token: 0x04003DCF RID: 15823
		DualAlpha8Sgis,
		// Token: 0x04003DD0 RID: 15824
		DualAlpha12Sgis,
		// Token: 0x04003DD1 RID: 15825
		DualAlpha16Sgis,
		// Token: 0x04003DD2 RID: 15826
		DualLuminance4Sgis,
		// Token: 0x04003DD3 RID: 15827
		DualLuminance8Sgis,
		// Token: 0x04003DD4 RID: 15828
		DualLuminance12Sgis,
		// Token: 0x04003DD5 RID: 15829
		DualLuminance16Sgis,
		// Token: 0x04003DD6 RID: 15830
		DualIntensity4Sgis,
		// Token: 0x04003DD7 RID: 15831
		DualIntensity8Sgis,
		// Token: 0x04003DD8 RID: 15832
		DualIntensity12Sgis,
		// Token: 0x04003DD9 RID: 15833
		DualIntensity16Sgis,
		// Token: 0x04003DDA RID: 15834
		DualLuminanceAlpha4Sgis,
		// Token: 0x04003DDB RID: 15835
		DualLuminanceAlpha8Sgis,
		// Token: 0x04003DDC RID: 15836
		QuadAlpha4Sgis,
		// Token: 0x04003DDD RID: 15837
		QuadAlpha8Sgis,
		// Token: 0x04003DDE RID: 15838
		QuadLuminance4Sgis,
		// Token: 0x04003DDF RID: 15839
		QuadLuminance8Sgis,
		// Token: 0x04003DE0 RID: 15840
		QuadIntensity4Sgis,
		// Token: 0x04003DE1 RID: 15841
		QuadIntensity8Sgis,
		// Token: 0x04003DE2 RID: 15842
		DepthComponent16 = 33189,
		// Token: 0x04003DE3 RID: 15843
		DepthComponent16Sgix = 33189,
		// Token: 0x04003DE4 RID: 15844
		DepthComponent24,
		// Token: 0x04003DE5 RID: 15845
		DepthComponent24Sgix = 33190,
		// Token: 0x04003DE6 RID: 15846
		DepthComponent32,
		// Token: 0x04003DE7 RID: 15847
		DepthComponent32Sgix = 33191,
		// Token: 0x04003DE8 RID: 15848
		CompressedRed = 33317,
		// Token: 0x04003DE9 RID: 15849
		CompressedRg,
		// Token: 0x04003DEA RID: 15850
		R8 = 33321,
		// Token: 0x04003DEB RID: 15851
		R16,
		// Token: 0x04003DEC RID: 15852
		Rg8,
		// Token: 0x04003DED RID: 15853
		Rg16,
		// Token: 0x04003DEE RID: 15854
		R16f,
		// Token: 0x04003DEF RID: 15855
		R32f,
		// Token: 0x04003DF0 RID: 15856
		Rg16f,
		// Token: 0x04003DF1 RID: 15857
		Rg32f,
		// Token: 0x04003DF2 RID: 15858
		R8i,
		// Token: 0x04003DF3 RID: 15859
		R8ui,
		// Token: 0x04003DF4 RID: 15860
		R16i,
		// Token: 0x04003DF5 RID: 15861
		R16ui,
		// Token: 0x04003DF6 RID: 15862
		R32i,
		// Token: 0x04003DF7 RID: 15863
		R32ui,
		// Token: 0x04003DF8 RID: 15864
		Rg8i,
		// Token: 0x04003DF9 RID: 15865
		Rg8ui,
		// Token: 0x04003DFA RID: 15866
		Rg16i,
		// Token: 0x04003DFB RID: 15867
		Rg16ui,
		// Token: 0x04003DFC RID: 15868
		Rg32i,
		// Token: 0x04003DFD RID: 15869
		Rg32ui,
		// Token: 0x04003DFE RID: 15870
		CompressedRgbS3tcDxt1Ext = 33776,
		// Token: 0x04003DFF RID: 15871
		CompressedRgbaS3tcDxt1Ext,
		// Token: 0x04003E00 RID: 15872
		CompressedRgbaS3tcDxt3Ext,
		// Token: 0x04003E01 RID: 15873
		CompressedRgbaS3tcDxt5Ext,
		// Token: 0x04003E02 RID: 15874
		RgbIccSgix = 33888,
		// Token: 0x04003E03 RID: 15875
		RgbaIccSgix,
		// Token: 0x04003E04 RID: 15876
		AlphaIccSgix,
		// Token: 0x04003E05 RID: 15877
		LuminanceIccSgix,
		// Token: 0x04003E06 RID: 15878
		IntensityIccSgix,
		// Token: 0x04003E07 RID: 15879
		LuminanceAlphaIccSgix,
		// Token: 0x04003E08 RID: 15880
		R5G6B5IccSgix,
		// Token: 0x04003E09 RID: 15881
		R5G6B5A8IccSgix,
		// Token: 0x04003E0A RID: 15882
		Alpha16IccSgix,
		// Token: 0x04003E0B RID: 15883
		Luminance16IccSgix,
		// Token: 0x04003E0C RID: 15884
		Intensity16IccSgix,
		// Token: 0x04003E0D RID: 15885
		Luminance16Alpha8IccSgix,
		// Token: 0x04003E0E RID: 15886
		CompressedAlpha = 34025,
		// Token: 0x04003E0F RID: 15887
		CompressedLuminance,
		// Token: 0x04003E10 RID: 15888
		CompressedLuminanceAlpha,
		// Token: 0x04003E11 RID: 15889
		CompressedIntensity,
		// Token: 0x04003E12 RID: 15890
		CompressedRgb,
		// Token: 0x04003E13 RID: 15891
		CompressedRgba,
		// Token: 0x04003E14 RID: 15892
		DepthStencil = 34041,
		// Token: 0x04003E15 RID: 15893
		Rgba32f = 34836,
		// Token: 0x04003E16 RID: 15894
		Rgb32f,
		// Token: 0x04003E17 RID: 15895
		Rgba16f = 34842,
		// Token: 0x04003E18 RID: 15896
		Rgb16f,
		// Token: 0x04003E19 RID: 15897
		Depth24Stencil8 = 35056,
		// Token: 0x04003E1A RID: 15898
		R11fG11fB10f = 35898,
		// Token: 0x04003E1B RID: 15899
		Rgb9E5 = 35901,
		// Token: 0x04003E1C RID: 15900
		Srgb = 35904,
		// Token: 0x04003E1D RID: 15901
		Srgb8,
		// Token: 0x04003E1E RID: 15902
		SrgbAlpha,
		// Token: 0x04003E1F RID: 15903
		Srgb8Alpha8,
		// Token: 0x04003E20 RID: 15904
		SluminanceAlpha,
		// Token: 0x04003E21 RID: 15905
		Sluminance8Alpha8,
		// Token: 0x04003E22 RID: 15906
		Sluminance,
		// Token: 0x04003E23 RID: 15907
		Sluminance8,
		// Token: 0x04003E24 RID: 15908
		CompressedSrgb,
		// Token: 0x04003E25 RID: 15909
		CompressedSrgbAlpha,
		// Token: 0x04003E26 RID: 15910
		CompressedSluminance,
		// Token: 0x04003E27 RID: 15911
		CompressedSluminanceAlpha,
		// Token: 0x04003E28 RID: 15912
		CompressedSrgbS3tcDxt1Ext,
		// Token: 0x04003E29 RID: 15913
		CompressedSrgbAlphaS3tcDxt1Ext,
		// Token: 0x04003E2A RID: 15914
		CompressedSrgbAlphaS3tcDxt3Ext,
		// Token: 0x04003E2B RID: 15915
		CompressedSrgbAlphaS3tcDxt5Ext,
		// Token: 0x04003E2C RID: 15916
		DepthComponent32f = 36012,
		// Token: 0x04003E2D RID: 15917
		Depth32fStencil8,
		// Token: 0x04003E2E RID: 15918
		Rgba32ui = 36208,
		// Token: 0x04003E2F RID: 15919
		Rgb32ui,
		// Token: 0x04003E30 RID: 15920
		Rgba16ui = 36214,
		// Token: 0x04003E31 RID: 15921
		Rgb16ui,
		// Token: 0x04003E32 RID: 15922
		Rgba8ui = 36220,
		// Token: 0x04003E33 RID: 15923
		Rgb8ui,
		// Token: 0x04003E34 RID: 15924
		Rgba32i = 36226,
		// Token: 0x04003E35 RID: 15925
		Rgb32i,
		// Token: 0x04003E36 RID: 15926
		Rgba16i = 36232,
		// Token: 0x04003E37 RID: 15927
		Rgb16i,
		// Token: 0x04003E38 RID: 15928
		Rgba8i = 36238,
		// Token: 0x04003E39 RID: 15929
		Rgb8i,
		// Token: 0x04003E3A RID: 15930
		Float32UnsignedInt248Rev = 36269,
		// Token: 0x04003E3B RID: 15931
		CompressedRedRgtc1 = 36283,
		// Token: 0x04003E3C RID: 15932
		CompressedSignedRedRgtc1,
		// Token: 0x04003E3D RID: 15933
		CompressedRgRgtc2,
		// Token: 0x04003E3E RID: 15934
		CompressedSignedRgRgtc2,
		// Token: 0x04003E3F RID: 15935
		CompressedRgbaBptcUnorm = 36492,
		// Token: 0x04003E40 RID: 15936
		CompressedRgbBptcSignedFloat = 36494,
		// Token: 0x04003E41 RID: 15937
		CompressedRgbBptcUnsignedFloat,
		// Token: 0x04003E42 RID: 15938
		R8Snorm = 36756,
		// Token: 0x04003E43 RID: 15939
		Rg8Snorm,
		// Token: 0x04003E44 RID: 15940
		Rgb8Snorm,
		// Token: 0x04003E45 RID: 15941
		Rgba8Snorm,
		// Token: 0x04003E46 RID: 15942
		R16Snorm,
		// Token: 0x04003E47 RID: 15943
		Rg16Snorm,
		// Token: 0x04003E48 RID: 15944
		Rgb16Snorm,
		// Token: 0x04003E49 RID: 15945
		Rgba16Snorm,
		// Token: 0x04003E4A RID: 15946
		Rgb10A2ui = 36975,
		// Token: 0x04003E4B RID: 15947
		One = 1,
		// Token: 0x04003E4C RID: 15948
		Two,
		// Token: 0x04003E4D RID: 15949
		Three,
		// Token: 0x04003E4E RID: 15950
		Four
	}
}
