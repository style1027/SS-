using System;

namespace OpenTK.Input
{
	// Token: 0x02000514 RID: 1300
	public enum Key
	{
		// Token: 0x04004D09 RID: 19721
		Unknown,
		// Token: 0x04004D0A RID: 19722
		ShiftLeft,
		// Token: 0x04004D0B RID: 19723
		LShift = 1,
		// Token: 0x04004D0C RID: 19724
		ShiftRight,
		// Token: 0x04004D0D RID: 19725
		RShift = 2,
		// Token: 0x04004D0E RID: 19726
		ControlLeft,
		// Token: 0x04004D0F RID: 19727
		LControl = 3,
		// Token: 0x04004D10 RID: 19728
		ControlRight,
		// Token: 0x04004D11 RID: 19729
		RControl = 4,
		// Token: 0x04004D12 RID: 19730
		AltLeft,
		// Token: 0x04004D13 RID: 19731
		LAlt = 5,
		// Token: 0x04004D14 RID: 19732
		AltRight,
		// Token: 0x04004D15 RID: 19733
		RAlt = 6,
		// Token: 0x04004D16 RID: 19734
		WinLeft,
		// Token: 0x04004D17 RID: 19735
		LWin = 7,
		// Token: 0x04004D18 RID: 19736
		WinRight,
		// Token: 0x04004D19 RID: 19737
		RWin = 8,
		// Token: 0x04004D1A RID: 19738
		Menu,
		// Token: 0x04004D1B RID: 19739
		F1,
		// Token: 0x04004D1C RID: 19740
		F2,
		// Token: 0x04004D1D RID: 19741
		F3,
		// Token: 0x04004D1E RID: 19742
		F4,
		// Token: 0x04004D1F RID: 19743
		F5,
		// Token: 0x04004D20 RID: 19744
		F6,
		// Token: 0x04004D21 RID: 19745
		F7,
		// Token: 0x04004D22 RID: 19746
		F8,
		// Token: 0x04004D23 RID: 19747
		F9,
		// Token: 0x04004D24 RID: 19748
		F10,
		// Token: 0x04004D25 RID: 19749
		F11,
		// Token: 0x04004D26 RID: 19750
		F12,
		// Token: 0x04004D27 RID: 19751
		F13,
		// Token: 0x04004D28 RID: 19752
		F14,
		// Token: 0x04004D29 RID: 19753
		F15,
		// Token: 0x04004D2A RID: 19754
		F16,
		// Token: 0x04004D2B RID: 19755
		F17,
		// Token: 0x04004D2C RID: 19756
		F18,
		// Token: 0x04004D2D RID: 19757
		F19,
		// Token: 0x04004D2E RID: 19758
		F20,
		// Token: 0x04004D2F RID: 19759
		F21,
		// Token: 0x04004D30 RID: 19760
		F22,
		// Token: 0x04004D31 RID: 19761
		F23,
		// Token: 0x04004D32 RID: 19762
		F24,
		// Token: 0x04004D33 RID: 19763
		F25,
		// Token: 0x04004D34 RID: 19764
		F26,
		// Token: 0x04004D35 RID: 19765
		F27,
		// Token: 0x04004D36 RID: 19766
		F28,
		// Token: 0x04004D37 RID: 19767
		F29,
		// Token: 0x04004D38 RID: 19768
		F30,
		// Token: 0x04004D39 RID: 19769
		F31,
		// Token: 0x04004D3A RID: 19770
		F32,
		// Token: 0x04004D3B RID: 19771
		F33,
		// Token: 0x04004D3C RID: 19772
		F34,
		// Token: 0x04004D3D RID: 19773
		F35,
		// Token: 0x04004D3E RID: 19774
		Up,
		// Token: 0x04004D3F RID: 19775
		Down,
		// Token: 0x04004D40 RID: 19776
		Left,
		// Token: 0x04004D41 RID: 19777
		Right,
		// Token: 0x04004D42 RID: 19778
		Enter,
		// Token: 0x04004D43 RID: 19779
		Escape,
		// Token: 0x04004D44 RID: 19780
		Space,
		// Token: 0x04004D45 RID: 19781
		Tab,
		// Token: 0x04004D46 RID: 19782
		BackSpace,
		// Token: 0x04004D47 RID: 19783
		Back = 53,
		// Token: 0x04004D48 RID: 19784
		Insert,
		// Token: 0x04004D49 RID: 19785
		Delete,
		// Token: 0x04004D4A RID: 19786
		PageUp,
		// Token: 0x04004D4B RID: 19787
		PageDown,
		// Token: 0x04004D4C RID: 19788
		Home,
		// Token: 0x04004D4D RID: 19789
		End,
		// Token: 0x04004D4E RID: 19790
		CapsLock,
		// Token: 0x04004D4F RID: 19791
		ScrollLock,
		// Token: 0x04004D50 RID: 19792
		PrintScreen,
		// Token: 0x04004D51 RID: 19793
		Pause,
		// Token: 0x04004D52 RID: 19794
		NumLock,
		// Token: 0x04004D53 RID: 19795
		Clear,
		// Token: 0x04004D54 RID: 19796
		Sleep,
		// Token: 0x04004D55 RID: 19797
		Keypad0,
		// Token: 0x04004D56 RID: 19798
		Keypad1,
		// Token: 0x04004D57 RID: 19799
		Keypad2,
		// Token: 0x04004D58 RID: 19800
		Keypad3,
		// Token: 0x04004D59 RID: 19801
		Keypad4,
		// Token: 0x04004D5A RID: 19802
		Keypad5,
		// Token: 0x04004D5B RID: 19803
		Keypad6,
		// Token: 0x04004D5C RID: 19804
		Keypad7,
		// Token: 0x04004D5D RID: 19805
		Keypad8,
		// Token: 0x04004D5E RID: 19806
		Keypad9,
		// Token: 0x04004D5F RID: 19807
		KeypadDivide,
		// Token: 0x04004D60 RID: 19808
		KeypadMultiply,
		// Token: 0x04004D61 RID: 19809
		KeypadSubtract,
		// Token: 0x04004D62 RID: 19810
		KeypadMinus = 79,
		// Token: 0x04004D63 RID: 19811
		KeypadAdd,
		// Token: 0x04004D64 RID: 19812
		KeypadPlus = 80,
		// Token: 0x04004D65 RID: 19813
		KeypadDecimal,
		// Token: 0x04004D66 RID: 19814
		KeypadPeriod = 81,
		// Token: 0x04004D67 RID: 19815
		KeypadEnter,
		// Token: 0x04004D68 RID: 19816
		A,
		// Token: 0x04004D69 RID: 19817
		B,
		// Token: 0x04004D6A RID: 19818
		C,
		// Token: 0x04004D6B RID: 19819
		D,
		// Token: 0x04004D6C RID: 19820
		E,
		// Token: 0x04004D6D RID: 19821
		F,
		// Token: 0x04004D6E RID: 19822
		G,
		// Token: 0x04004D6F RID: 19823
		H,
		// Token: 0x04004D70 RID: 19824
		I,
		// Token: 0x04004D71 RID: 19825
		J,
		// Token: 0x04004D72 RID: 19826
		K,
		// Token: 0x04004D73 RID: 19827
		L,
		// Token: 0x04004D74 RID: 19828
		M,
		// Token: 0x04004D75 RID: 19829
		N,
		// Token: 0x04004D76 RID: 19830
		O,
		// Token: 0x04004D77 RID: 19831
		P,
		// Token: 0x04004D78 RID: 19832
		Q,
		// Token: 0x04004D79 RID: 19833
		R,
		// Token: 0x04004D7A RID: 19834
		S,
		// Token: 0x04004D7B RID: 19835
		T,
		// Token: 0x04004D7C RID: 19836
		U,
		// Token: 0x04004D7D RID: 19837
		V,
		// Token: 0x04004D7E RID: 19838
		W,
		// Token: 0x04004D7F RID: 19839
		X,
		// Token: 0x04004D80 RID: 19840
		Y,
		// Token: 0x04004D81 RID: 19841
		Z,
		// Token: 0x04004D82 RID: 19842
		Number0,
		// Token: 0x04004D83 RID: 19843
		Number1,
		// Token: 0x04004D84 RID: 19844
		Number2,
		// Token: 0x04004D85 RID: 19845
		Number3,
		// Token: 0x04004D86 RID: 19846
		Number4,
		// Token: 0x04004D87 RID: 19847
		Number5,
		// Token: 0x04004D88 RID: 19848
		Number6,
		// Token: 0x04004D89 RID: 19849
		Number7,
		// Token: 0x04004D8A RID: 19850
		Number8,
		// Token: 0x04004D8B RID: 19851
		Number9,
		// Token: 0x04004D8C RID: 19852
		Tilde,
		// Token: 0x04004D8D RID: 19853
		Grave = 119,
		// Token: 0x04004D8E RID: 19854
		Minus,
		// Token: 0x04004D8F RID: 19855
		Plus,
		// Token: 0x04004D90 RID: 19856
		BracketLeft,
		// Token: 0x04004D91 RID: 19857
		LBracket = 122,
		// Token: 0x04004D92 RID: 19858
		BracketRight,
		// Token: 0x04004D93 RID: 19859
		RBracket = 123,
		// Token: 0x04004D94 RID: 19860
		Semicolon,
		// Token: 0x04004D95 RID: 19861
		Quote,
		// Token: 0x04004D96 RID: 19862
		Comma,
		// Token: 0x04004D97 RID: 19863
		Period,
		// Token: 0x04004D98 RID: 19864
		Slash,
		// Token: 0x04004D99 RID: 19865
		BackSlash,
		// Token: 0x04004D9A RID: 19866
		NonUSBackSlash,
		// Token: 0x04004D9B RID: 19867
		LastKey
	}
}
