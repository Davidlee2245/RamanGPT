using System;

namespace dnlib.DotNet
{
	// Token: 0x020000FB RID: 251
	public enum NativeType : uint
	{
		// Token: 0x040003D8 RID: 984
		End,
		// Token: 0x040003D9 RID: 985
		Void,
		// Token: 0x040003DA RID: 986
		Boolean,
		// Token: 0x040003DB RID: 987
		I1,
		// Token: 0x040003DC RID: 988
		U1,
		// Token: 0x040003DD RID: 989
		I2,
		// Token: 0x040003DE RID: 990
		U2,
		// Token: 0x040003DF RID: 991
		I4,
		// Token: 0x040003E0 RID: 992
		U4,
		// Token: 0x040003E1 RID: 993
		I8,
		// Token: 0x040003E2 RID: 994
		U8,
		// Token: 0x040003E3 RID: 995
		R4,
		// Token: 0x040003E4 RID: 996
		R8,
		// Token: 0x040003E5 RID: 997
		SysChar,
		// Token: 0x040003E6 RID: 998
		Variant,
		// Token: 0x040003E7 RID: 999
		Currency,
		// Token: 0x040003E8 RID: 1000
		Ptr,
		// Token: 0x040003E9 RID: 1001
		Decimal,
		// Token: 0x040003EA RID: 1002
		Date,
		// Token: 0x040003EB RID: 1003
		BStr,
		// Token: 0x040003EC RID: 1004
		LPStr,
		// Token: 0x040003ED RID: 1005
		LPWStr,
		// Token: 0x040003EE RID: 1006
		LPTStr,
		// Token: 0x040003EF RID: 1007
		FixedSysString,
		// Token: 0x040003F0 RID: 1008
		ObjectRef,
		// Token: 0x040003F1 RID: 1009
		IUnknown,
		// Token: 0x040003F2 RID: 1010
		IDispatch,
		// Token: 0x040003F3 RID: 1011
		Struct,
		// Token: 0x040003F4 RID: 1012
		IntF,
		// Token: 0x040003F5 RID: 1013
		SafeArray,
		// Token: 0x040003F6 RID: 1014
		FixedArray,
		// Token: 0x040003F7 RID: 1015
		Int,
		// Token: 0x040003F8 RID: 1016
		UInt,
		// Token: 0x040003F9 RID: 1017
		NestedStruct,
		// Token: 0x040003FA RID: 1018
		ByValStr,
		// Token: 0x040003FB RID: 1019
		ANSIBStr,
		// Token: 0x040003FC RID: 1020
		TBStr,
		// Token: 0x040003FD RID: 1021
		VariantBool,
		// Token: 0x040003FE RID: 1022
		Func,
		// Token: 0x040003FF RID: 1023
		ASAny = 40U,
		// Token: 0x04000400 RID: 1024
		Array = 42U,
		// Token: 0x04000401 RID: 1025
		LPStruct,
		// Token: 0x04000402 RID: 1026
		CustomMarshaler,
		// Token: 0x04000403 RID: 1027
		Error,
		// Token: 0x04000404 RID: 1028
		IInspectable,
		// Token: 0x04000405 RID: 1029
		HString,
		// Token: 0x04000406 RID: 1030
		LPUTF8Str,
		// Token: 0x04000407 RID: 1031
		Max = 80U,
		// Token: 0x04000408 RID: 1032
		NotInitialized = 4294967294U,
		// Token: 0x04000409 RID: 1033
		RawBlob
	}
}
