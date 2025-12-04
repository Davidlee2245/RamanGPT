using System;
using System.ComponentModel;
using System.Windows.Markup;

namespace System.Windows.Input
{
	// Token: 0x0200019A RID: 410
	[TypeConverter(typeof(KeyConverter))]
	[ValueSerializer(typeof(KeyValueSerializer))]
	public enum Key
	{
		// Token: 0x040012CF RID: 4815
		None,
		// Token: 0x040012D0 RID: 4816
		Cancel,
		// Token: 0x040012D1 RID: 4817
		Back,
		// Token: 0x040012D2 RID: 4818
		Tab,
		// Token: 0x040012D3 RID: 4819
		LineFeed,
		// Token: 0x040012D4 RID: 4820
		Clear,
		// Token: 0x040012D5 RID: 4821
		Return,
		// Token: 0x040012D6 RID: 4822
		Enter = 6,
		// Token: 0x040012D7 RID: 4823
		Pause,
		// Token: 0x040012D8 RID: 4824
		Capital,
		// Token: 0x040012D9 RID: 4825
		CapsLock = 8,
		// Token: 0x040012DA RID: 4826
		KanaMode,
		// Token: 0x040012DB RID: 4827
		HangulMode = 9,
		// Token: 0x040012DC RID: 4828
		JunjaMode,
		// Token: 0x040012DD RID: 4829
		FinalMode,
		// Token: 0x040012DE RID: 4830
		HanjaMode,
		// Token: 0x040012DF RID: 4831
		KanjiMode = 12,
		// Token: 0x040012E0 RID: 4832
		Escape,
		// Token: 0x040012E1 RID: 4833
		ImeConvert,
		// Token: 0x040012E2 RID: 4834
		ImeNonConvert,
		// Token: 0x040012E3 RID: 4835
		ImeAccept,
		// Token: 0x040012E4 RID: 4836
		ImeModeChange,
		// Token: 0x040012E5 RID: 4837
		Space,
		// Token: 0x040012E6 RID: 4838
		Prior,
		// Token: 0x040012E7 RID: 4839
		PageUp = 19,
		// Token: 0x040012E8 RID: 4840
		Next,
		// Token: 0x040012E9 RID: 4841
		PageDown = 20,
		// Token: 0x040012EA RID: 4842
		End,
		// Token: 0x040012EB RID: 4843
		Home,
		// Token: 0x040012EC RID: 4844
		Left,
		// Token: 0x040012ED RID: 4845
		Up,
		// Token: 0x040012EE RID: 4846
		Right,
		// Token: 0x040012EF RID: 4847
		Down,
		// Token: 0x040012F0 RID: 4848
		Select,
		// Token: 0x040012F1 RID: 4849
		Print,
		// Token: 0x040012F2 RID: 4850
		Execute,
		// Token: 0x040012F3 RID: 4851
		Snapshot,
		// Token: 0x040012F4 RID: 4852
		PrintScreen = 30,
		// Token: 0x040012F5 RID: 4853
		Insert,
		// Token: 0x040012F6 RID: 4854
		Delete,
		// Token: 0x040012F7 RID: 4855
		Help,
		// Token: 0x040012F8 RID: 4856
		D0,
		// Token: 0x040012F9 RID: 4857
		D1,
		// Token: 0x040012FA RID: 4858
		D2,
		// Token: 0x040012FB RID: 4859
		D3,
		// Token: 0x040012FC RID: 4860
		D4,
		// Token: 0x040012FD RID: 4861
		D5,
		// Token: 0x040012FE RID: 4862
		D6,
		// Token: 0x040012FF RID: 4863
		D7,
		// Token: 0x04001300 RID: 4864
		D8,
		// Token: 0x04001301 RID: 4865
		D9,
		// Token: 0x04001302 RID: 4866
		A,
		// Token: 0x04001303 RID: 4867
		B,
		// Token: 0x04001304 RID: 4868
		C,
		// Token: 0x04001305 RID: 4869
		D,
		// Token: 0x04001306 RID: 4870
		E,
		// Token: 0x04001307 RID: 4871
		F,
		// Token: 0x04001308 RID: 4872
		G,
		// Token: 0x04001309 RID: 4873
		H,
		// Token: 0x0400130A RID: 4874
		I,
		// Token: 0x0400130B RID: 4875
		J,
		// Token: 0x0400130C RID: 4876
		K,
		// Token: 0x0400130D RID: 4877
		L,
		// Token: 0x0400130E RID: 4878
		M,
		// Token: 0x0400130F RID: 4879
		N,
		// Token: 0x04001310 RID: 4880
		O,
		// Token: 0x04001311 RID: 4881
		P,
		// Token: 0x04001312 RID: 4882
		Q,
		// Token: 0x04001313 RID: 4883
		R,
		// Token: 0x04001314 RID: 4884
		S,
		// Token: 0x04001315 RID: 4885
		T,
		// Token: 0x04001316 RID: 4886
		U,
		// Token: 0x04001317 RID: 4887
		V,
		// Token: 0x04001318 RID: 4888
		W,
		// Token: 0x04001319 RID: 4889
		X,
		// Token: 0x0400131A RID: 4890
		Y,
		// Token: 0x0400131B RID: 4891
		Z,
		// Token: 0x0400131C RID: 4892
		LWin,
		// Token: 0x0400131D RID: 4893
		RWin,
		// Token: 0x0400131E RID: 4894
		Apps,
		// Token: 0x0400131F RID: 4895
		Sleep,
		// Token: 0x04001320 RID: 4896
		NumPad0,
		// Token: 0x04001321 RID: 4897
		NumPad1,
		// Token: 0x04001322 RID: 4898
		NumPad2,
		// Token: 0x04001323 RID: 4899
		NumPad3,
		// Token: 0x04001324 RID: 4900
		NumPad4,
		// Token: 0x04001325 RID: 4901
		NumPad5,
		// Token: 0x04001326 RID: 4902
		NumPad6,
		// Token: 0x04001327 RID: 4903
		NumPad7,
		// Token: 0x04001328 RID: 4904
		NumPad8,
		// Token: 0x04001329 RID: 4905
		NumPad9,
		// Token: 0x0400132A RID: 4906
		Multiply,
		// Token: 0x0400132B RID: 4907
		Add,
		// Token: 0x0400132C RID: 4908
		Separator,
		// Token: 0x0400132D RID: 4909
		Subtract,
		// Token: 0x0400132E RID: 4910
		Decimal,
		// Token: 0x0400132F RID: 4911
		Divide,
		// Token: 0x04001330 RID: 4912
		F1,
		// Token: 0x04001331 RID: 4913
		F2,
		// Token: 0x04001332 RID: 4914
		F3,
		// Token: 0x04001333 RID: 4915
		F4,
		// Token: 0x04001334 RID: 4916
		F5,
		// Token: 0x04001335 RID: 4917
		F6,
		// Token: 0x04001336 RID: 4918
		F7,
		// Token: 0x04001337 RID: 4919
		F8,
		// Token: 0x04001338 RID: 4920
		F9,
		// Token: 0x04001339 RID: 4921
		F10,
		// Token: 0x0400133A RID: 4922
		F11,
		// Token: 0x0400133B RID: 4923
		F12,
		// Token: 0x0400133C RID: 4924
		F13,
		// Token: 0x0400133D RID: 4925
		F14,
		// Token: 0x0400133E RID: 4926
		F15,
		// Token: 0x0400133F RID: 4927
		F16,
		// Token: 0x04001340 RID: 4928
		F17,
		// Token: 0x04001341 RID: 4929
		F18,
		// Token: 0x04001342 RID: 4930
		F19,
		// Token: 0x04001343 RID: 4931
		F20,
		// Token: 0x04001344 RID: 4932
		F21,
		// Token: 0x04001345 RID: 4933
		F22,
		// Token: 0x04001346 RID: 4934
		F23,
		// Token: 0x04001347 RID: 4935
		F24,
		// Token: 0x04001348 RID: 4936
		NumLock,
		// Token: 0x04001349 RID: 4937
		Scroll,
		// Token: 0x0400134A RID: 4938
		LeftShift,
		// Token: 0x0400134B RID: 4939
		RightShift,
		// Token: 0x0400134C RID: 4940
		LeftCtrl,
		// Token: 0x0400134D RID: 4941
		RightCtrl,
		// Token: 0x0400134E RID: 4942
		LeftAlt,
		// Token: 0x0400134F RID: 4943
		RightAlt,
		// Token: 0x04001350 RID: 4944
		BrowserBack,
		// Token: 0x04001351 RID: 4945
		BrowserForward,
		// Token: 0x04001352 RID: 4946
		BrowserRefresh,
		// Token: 0x04001353 RID: 4947
		BrowserStop,
		// Token: 0x04001354 RID: 4948
		BrowserSearch,
		// Token: 0x04001355 RID: 4949
		BrowserFavorites,
		// Token: 0x04001356 RID: 4950
		BrowserHome,
		// Token: 0x04001357 RID: 4951
		VolumeMute,
		// Token: 0x04001358 RID: 4952
		VolumeDown,
		// Token: 0x04001359 RID: 4953
		VolumeUp,
		// Token: 0x0400135A RID: 4954
		MediaNextTrack,
		// Token: 0x0400135B RID: 4955
		MediaPreviousTrack,
		// Token: 0x0400135C RID: 4956
		MediaStop,
		// Token: 0x0400135D RID: 4957
		MediaPlayPause,
		// Token: 0x0400135E RID: 4958
		LaunchMail,
		// Token: 0x0400135F RID: 4959
		SelectMedia,
		// Token: 0x04001360 RID: 4960
		LaunchApplication1,
		// Token: 0x04001361 RID: 4961
		LaunchApplication2,
		// Token: 0x04001362 RID: 4962
		Oem1,
		// Token: 0x04001363 RID: 4963
		OemSemicolon = 140,
		// Token: 0x04001364 RID: 4964
		OemPlus,
		// Token: 0x04001365 RID: 4965
		OemComma,
		// Token: 0x04001366 RID: 4966
		OemMinus,
		// Token: 0x04001367 RID: 4967
		OemPeriod,
		// Token: 0x04001368 RID: 4968
		Oem2,
		// Token: 0x04001369 RID: 4969
		OemQuestion = 145,
		// Token: 0x0400136A RID: 4970
		Oem3,
		// Token: 0x0400136B RID: 4971
		OemTilde = 146,
		// Token: 0x0400136C RID: 4972
		AbntC1,
		// Token: 0x0400136D RID: 4973
		AbntC2,
		// Token: 0x0400136E RID: 4974
		Oem4,
		// Token: 0x0400136F RID: 4975
		OemOpenBrackets = 149,
		// Token: 0x04001370 RID: 4976
		Oem5,
		// Token: 0x04001371 RID: 4977
		OemPipe = 150,
		// Token: 0x04001372 RID: 4978
		Oem6,
		// Token: 0x04001373 RID: 4979
		OemCloseBrackets = 151,
		// Token: 0x04001374 RID: 4980
		Oem7,
		// Token: 0x04001375 RID: 4981
		OemQuotes = 152,
		// Token: 0x04001376 RID: 4982
		Oem8,
		// Token: 0x04001377 RID: 4983
		Oem102,
		// Token: 0x04001378 RID: 4984
		OemBackslash = 154,
		// Token: 0x04001379 RID: 4985
		ImeProcessed,
		// Token: 0x0400137A RID: 4986
		System,
		// Token: 0x0400137B RID: 4987
		OemAttn,
		// Token: 0x0400137C RID: 4988
		DbeAlphanumeric = 157,
		// Token: 0x0400137D RID: 4989
		OemFinish,
		// Token: 0x0400137E RID: 4990
		DbeKatakana = 158,
		// Token: 0x0400137F RID: 4991
		OemCopy,
		// Token: 0x04001380 RID: 4992
		DbeHiragana = 159,
		// Token: 0x04001381 RID: 4993
		OemAuto,
		// Token: 0x04001382 RID: 4994
		DbeSbcsChar = 160,
		// Token: 0x04001383 RID: 4995
		OemEnlw,
		// Token: 0x04001384 RID: 4996
		DbeDbcsChar = 161,
		// Token: 0x04001385 RID: 4997
		OemBackTab,
		// Token: 0x04001386 RID: 4998
		DbeRoman = 162,
		// Token: 0x04001387 RID: 4999
		Attn,
		// Token: 0x04001388 RID: 5000
		DbeNoRoman = 163,
		// Token: 0x04001389 RID: 5001
		CrSel,
		// Token: 0x0400138A RID: 5002
		DbeEnterWordRegisterMode = 164,
		// Token: 0x0400138B RID: 5003
		ExSel,
		// Token: 0x0400138C RID: 5004
		DbeEnterImeConfigureMode = 165,
		// Token: 0x0400138D RID: 5005
		EraseEof,
		// Token: 0x0400138E RID: 5006
		DbeFlushString = 166,
		// Token: 0x0400138F RID: 5007
		Play,
		// Token: 0x04001390 RID: 5008
		DbeCodeInput = 167,
		// Token: 0x04001391 RID: 5009
		Zoom,
		// Token: 0x04001392 RID: 5010
		DbeNoCodeInput = 168,
		// Token: 0x04001393 RID: 5011
		NoName,
		// Token: 0x04001394 RID: 5012
		DbeDetermineString = 169,
		// Token: 0x04001395 RID: 5013
		Pa1,
		// Token: 0x04001396 RID: 5014
		DbeEnterDialogConversionMode = 170,
		// Token: 0x04001397 RID: 5015
		OemClear,
		// Token: 0x04001398 RID: 5016
		DeadCharProcessed
	}
}
