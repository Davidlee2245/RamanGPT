using System;

namespace dnlib.DotNet
{
	// Token: 0x02000121 RID: 289
	[Flags]
	public enum SigComparerOptions : uint
	{
		// Token: 0x040004B6 RID: 1206
		DontCompareTypeScope = 1U,
		// Token: 0x040004B7 RID: 1207
		CompareMethodFieldDeclaringType = 2U,
		// Token: 0x040004B8 RID: 1208
		ComparePropertyDeclaringType = 4U,
		// Token: 0x040004B9 RID: 1209
		CompareEventDeclaringType = 8U,
		// Token: 0x040004BA RID: 1210
		CompareDeclaringTypes = 14U,
		// Token: 0x040004BB RID: 1211
		CompareSentinelParams = 16U,
		// Token: 0x040004BC RID: 1212
		CompareAssemblyPublicKeyToken = 32U,
		// Token: 0x040004BD RID: 1213
		CompareAssemblyVersion = 64U,
		// Token: 0x040004BE RID: 1214
		CompareAssemblyLocale = 128U,
		// Token: 0x040004BF RID: 1215
		TypeRefCanReferenceGlobalType = 256U,
		// Token: 0x040004C0 RID: 1216
		DontCompareReturnType = 512U,
		// Token: 0x040004C1 RID: 1217
		CaseInsensitiveTypeNamespaces = 2048U,
		// Token: 0x040004C2 RID: 1218
		CaseInsensitiveTypeNames = 4096U,
		// Token: 0x040004C3 RID: 1219
		CaseInsensitiveTypes = 6144U,
		// Token: 0x040004C4 RID: 1220
		CaseInsensitiveMethodFieldNames = 8192U,
		// Token: 0x040004C5 RID: 1221
		CaseInsensitivePropertyNames = 16384U,
		// Token: 0x040004C6 RID: 1222
		CaseInsensitiveEventNames = 32768U,
		// Token: 0x040004C7 RID: 1223
		CaseInsensitiveAll = 63488U,
		// Token: 0x040004C8 RID: 1224
		PrivateScopeFieldIsComparable = 65536U,
		// Token: 0x040004C9 RID: 1225
		PrivateScopeMethodIsComparable = 131072U,
		// Token: 0x040004CA RID: 1226
		PrivateScopeIsComparable = 196608U,
		// Token: 0x040004CB RID: 1227
		RawSignatureCompare = 262144U,
		// Token: 0x040004CC RID: 1228
		IgnoreModifiers = 524288U,
		// Token: 0x040004CD RID: 1229
		MscorlibIsNotSpecial = 1048576U,
		// Token: 0x040004CE RID: 1230
		DontProjectWinMDRefs = 2097152U,
		// Token: 0x040004CF RID: 1231
		DontCheckTypeEquivalence = 4194304U,
		// Token: 0x040004D0 RID: 1232
		IgnoreMultiDimensionalArrayLowerBoundsAndSizes = 8388608U
	}
}
