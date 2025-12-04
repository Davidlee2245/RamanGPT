using System;
using System.Runtime.InteropServices;

namespace dnlib.DotNet.Pdb.Dss
{
	// Token: 0x0200023D RID: 573
	[ComVisible(true)]
	[Guid("7DAC8207-D3AE-4C75-9B67-92801A497D44")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	internal interface IMetaDataImport
	{
		// Token: 0x06001B93 RID: 7059
		void CloseEnum(IntPtr hEnum);

		// Token: 0x06001B94 RID: 7060
		void CountEnum(IntPtr hEnum, ref uint pulCount);

		// Token: 0x06001B95 RID: 7061
		void ResetEnum(IntPtr hEnum, uint ulPos);

		// Token: 0x06001B96 RID: 7062
		void EnumTypeDefs(IntPtr phEnum, uint[] rTypeDefs, uint cMax, out uint pcTypeDefs);

		// Token: 0x06001B97 RID: 7063
		void EnumInterfaceImpls(ref IntPtr phEnum, uint td, uint[] rImpls, uint cMax, ref uint pcImpls);

		// Token: 0x06001B98 RID: 7064
		void EnumTypeRefs(ref IntPtr phEnum, uint[] rTypeRefs, uint cMax, ref uint pcTypeRefs);

		// Token: 0x06001B99 RID: 7065
		void FindTypeDefByName([MarshalAs(UnmanagedType.LPWStr)] [In] string szTypeDef, [In] uint tkEnclosingClass, out uint ptd);

		// Token: 0x06001B9A RID: 7066
		void GetScopeProps([Out] IntPtr szName, [In] uint cchName, out uint pchName, out Guid pmvid);

		// Token: 0x06001B9B RID: 7067
		void GetModuleFromScope(out uint pmd);

		// Token: 0x06001B9C RID: 7068
		unsafe void GetTypeDefProps([In] uint td, [In] ushort* szTypeDef, [In] uint cchTypeDef, [Out] uint* pchTypeDef, [Out] uint* pdwTypeDefFlags, [Out] uint* ptkExtends);

		// Token: 0x06001B9D RID: 7069
		void GetInterfaceImplProps([In] uint iiImpl, out uint pClass, out uint ptkIface);

		// Token: 0x06001B9E RID: 7070
		unsafe void GetTypeRefProps([In] uint tr, [Out] uint* ptkResolutionScope, [Out] ushort* szName, [In] uint cchName, [Out] uint* pchName);

		// Token: 0x06001B9F RID: 7071
		void ResolveTypeRef(uint tr, ref Guid riid, [MarshalAs(UnmanagedType.IUnknown)] out object ppIScope, out uint ptd);

		// Token: 0x06001BA0 RID: 7072
		void EnumMembers([In] [Out] ref IntPtr phEnum, [In] uint cl, [Out] uint[] rMembers, [In] uint cMax, out uint pcTokens);

		// Token: 0x06001BA1 RID: 7073
		void EnumMembersWithName([In] [Out] ref IntPtr phEnum, [In] uint cl, [MarshalAs(UnmanagedType.LPWStr)] [In] string szName, [Out] uint[] rMembers, [In] uint cMax, out uint pcTokens);

		// Token: 0x06001BA2 RID: 7074
		void EnumMethods([In] [Out] ref IntPtr phEnum, [In] uint cl, [Out] uint[] rMethods, [In] uint cMax, out uint pcTokens);

		// Token: 0x06001BA3 RID: 7075
		void EnumMethodsWithName([In] [Out] ref IntPtr phEnum, [In] uint cl, [MarshalAs(UnmanagedType.LPWStr)] [In] string szName, uint[] rMethods, [In] uint cMax, out uint pcTokens);

		// Token: 0x06001BA4 RID: 7076
		void EnumFields([In] [Out] ref IntPtr phEnum, [In] uint cl, [Out] uint[] rFields, [In] uint cMax, out uint pcTokens);

		// Token: 0x06001BA5 RID: 7077
		void EnumFieldsWithName([In] [Out] ref IntPtr phEnum, [In] uint cl, [MarshalAs(UnmanagedType.LPWStr)] [In] string szName, [Out] uint[] rFields, [In] uint cMax, out uint pcTokens);

		// Token: 0x06001BA6 RID: 7078
		void EnumParams([In] [Out] ref IntPtr phEnum, [In] uint mb, [Out] uint[] rParams, [In] uint cMax, out uint pcTokens);

		// Token: 0x06001BA7 RID: 7079
		void EnumMemberRefs([In] [Out] ref IntPtr phEnum, [In] uint tkParent, [Out] uint[] rMemberRefs, [In] uint cMax, out uint pcTokens);

		// Token: 0x06001BA8 RID: 7080
		void EnumMethodImpls([In] [Out] ref IntPtr phEnum, [In] uint td, [Out] uint[] rMethodBody, [Out] uint[] rMethodDecl, [In] uint cMax, out uint pcTokens);

		// Token: 0x06001BA9 RID: 7081
		void EnumPermissionSets([In] [Out] ref IntPtr phEnum, [In] uint tk, [In] uint dwActions, [Out] uint[] rPermission, [In] uint cMax, out uint pcTokens);

		// Token: 0x06001BAA RID: 7082
		void FindMember([In] uint td, [MarshalAs(UnmanagedType.LPWStr)] [In] string szName, [In] IntPtr pvSigBlob, [In] uint cbSigBlob, out uint pmb);

		// Token: 0x06001BAB RID: 7083
		void FindMethod([In] uint td, [MarshalAs(UnmanagedType.LPWStr)] [In] string szName, [In] IntPtr pvSigBlob, [In] uint cbSigBlob, out uint pmb);

		// Token: 0x06001BAC RID: 7084
		void FindField([In] uint td, [MarshalAs(UnmanagedType.LPWStr)] [In] string szName, [In] IntPtr pvSigBlob, [In] uint cbSigBlob, out uint pmb);

		// Token: 0x06001BAD RID: 7085
		void FindMemberRef([In] uint td, [MarshalAs(UnmanagedType.LPWStr)] [In] string szName, [In] IntPtr pvSigBlob, [In] uint cbSigBlob, out uint pmr);

		// Token: 0x06001BAE RID: 7086
		unsafe void GetMethodProps(uint mb, uint* pClass, [In] ushort* szMethod, uint cchMethod, uint* pchMethod, uint* pdwAttr, [Out] IntPtr* ppvSigBlob, [Out] uint* pcbSigBlob, [Out] uint* pulCodeRVA, [Out] uint* pdwImplFlags);

		// Token: 0x06001BAF RID: 7087
		void GetMemberRefProps([In] uint mr, out uint ptk, [Out] IntPtr szMember, [In] uint cchMember, out uint pchMember, out IntPtr ppvSigBlob, out uint pbSig);

		// Token: 0x06001BB0 RID: 7088
		void EnumProperties([In] [Out] ref IntPtr phEnum, [In] uint td, [Out] uint[] rProperties, [In] uint cMax, out uint pcProperties);

		// Token: 0x06001BB1 RID: 7089
		void EnumEvents([In] [Out] ref IntPtr phEnum, [In] uint td, [Out] uint[] rEvents, [In] uint cMax, out uint pcEvents);

		// Token: 0x06001BB2 RID: 7090
		void GetEventProps([In] uint ev, out uint pClass, [MarshalAs(UnmanagedType.LPWStr)] [Out] string szEvent, [In] uint cchEvent, out uint pchEvent, out uint pdwEventFlags, out uint ptkEventType, out uint pmdAddOn, out uint pmdRemoveOn, out uint pmdFire, [In] [Out] uint[] rmdOtherMethod, [In] uint cMax, out uint pcOtherMethod);

		// Token: 0x06001BB3 RID: 7091
		void EnumMethodSemantics([In] [Out] ref IntPtr phEnum, [In] uint mb, [In] [Out] uint[] rEventProp, [In] uint cMax, out uint pcEventProp);

		// Token: 0x06001BB4 RID: 7092
		void GetMethodSemantics([In] uint mb, [In] uint tkEventProp, out uint pdwSemanticsFlags);

		// Token: 0x06001BB5 RID: 7093
		void GetClassLayout([In] uint td, out uint pdwPackSize, out IntPtr rFieldOffset, [In] uint cMax, out uint pcFieldOffset, out uint pulClassSize);

		// Token: 0x06001BB6 RID: 7094
		void GetFieldMarshal([In] uint tk, out IntPtr ppvNativeType, out uint pcbNativeType);

		// Token: 0x06001BB7 RID: 7095
		void GetRVA(uint tk, out uint pulCodeRVA, out uint pdwImplFlags);

		// Token: 0x06001BB8 RID: 7096
		void GetPermissionSetProps([In] uint pm, out uint pdwAction, out IntPtr ppvPermission, out uint pcbPermission);

		// Token: 0x06001BB9 RID: 7097
		unsafe void GetSigFromToken([In] uint mdSig, [Out] byte** ppvSig, [Out] uint* pcbSig);

		// Token: 0x06001BBA RID: 7098
		void GetModuleRefProps([In] uint mur, [Out] IntPtr szName, [In] uint cchName, out uint pchName);

		// Token: 0x06001BBB RID: 7099
		void EnumModuleRefs([In] [Out] ref IntPtr phEnum, [Out] uint[] rModuleRefs, [In] uint cmax, out uint pcModuleRefs);

		// Token: 0x06001BBC RID: 7100
		void GetTypeSpecFromToken([In] uint typespec, out IntPtr ppvSig, out uint pcbSig);

		// Token: 0x06001BBD RID: 7101
		void GetNameFromToken([In] uint tk, out IntPtr pszUtf8NamePtr);

		// Token: 0x06001BBE RID: 7102
		void EnumUnresolvedMethods([In] [Out] ref IntPtr phEnum, [Out] uint[] rMethods, [In] uint cMax, out uint pcTokens);

		// Token: 0x06001BBF RID: 7103
		void GetUserString([In] uint stk, [Out] IntPtr szString, [In] uint cchString, out uint pchString);

		// Token: 0x06001BC0 RID: 7104
		void GetPinvokeMap([In] uint tk, out uint pdwMappingFlags, [Out] IntPtr szImportName, [In] uint cchImportName, out uint pchImportName, out uint pmrImportDLL);

		// Token: 0x06001BC1 RID: 7105
		void EnumSignatures([In] [Out] ref IntPtr phEnum, [Out] uint[] rSignatures, [In] uint cmax, out uint pcSignatures);

		// Token: 0x06001BC2 RID: 7106
		void EnumTypeSpecs([In] [Out] ref IntPtr phEnum, [Out] uint[] rTypeSpecs, [In] uint cmax, out uint pcTypeSpecs);

		// Token: 0x06001BC3 RID: 7107
		void EnumUserStrings([In] [Out] ref IntPtr phEnum, [Out] uint[] rStrings, [In] uint cmax, out uint pcStrings);

		// Token: 0x06001BC4 RID: 7108
		void GetParamForMethodIndex([In] uint md, [In] uint ulParamSeq, out uint ppd);

		// Token: 0x06001BC5 RID: 7109
		void EnumCustomAttributes([In] [Out] IntPtr phEnum, [In] uint tk, [In] uint tkType, [Out] uint[] rCustomAttributes, [In] uint cMax, out uint pcCustomAttributes);

		// Token: 0x06001BC6 RID: 7110
		void GetCustomAttributeProps([In] uint cv, out uint ptkObj, out uint ptkType, out IntPtr ppBlob, out uint pcbSize);

		// Token: 0x06001BC7 RID: 7111
		void FindTypeRef([In] uint tkResolutionScope, [MarshalAs(UnmanagedType.LPWStr)] [In] string szName, out uint ptr);

		// Token: 0x06001BC8 RID: 7112
		void GetMemberProps(uint mb, out uint pClass, IntPtr szMember, uint cchMember, out uint pchMember, out uint pdwAttr, out IntPtr ppvSigBlob, out uint pcbSigBlob, out uint pulCodeRVA, out uint pdwImplFlags, out uint pdwCPlusTypeFlag, out IntPtr ppValue, out uint pcchValue);

		// Token: 0x06001BC9 RID: 7113
		void GetFieldProps(uint mb, out uint pClass, IntPtr szField, uint cchField, out uint pchField, out uint pdwAttr, out IntPtr ppvSigBlob, out uint pcbSigBlob, out uint pdwCPlusTypeFlag, out IntPtr ppValue, out uint pcchValue);

		// Token: 0x06001BCA RID: 7114
		void GetPropertyProps([In] uint prop, out uint pClass, [Out] IntPtr szProperty, [In] uint cchProperty, out uint pchProperty, out uint pdwPropFlags, out IntPtr ppvSig, out uint pbSig, out uint pdwCPlusTypeFlag, out IntPtr ppDefaultValue, out uint pcchDefaultValue, out uint pmdSetter, out uint pmdGetter, [In] [Out] uint[] rmdOtherMethod, [In] uint cMax, out uint pcOtherMethod);

		// Token: 0x06001BCB RID: 7115
		void GetParamProps([In] uint tk, out uint pmd, out uint pulSequence, [Out] IntPtr szName, [Out] uint cchName, out uint pchName, out uint pdwAttr, out uint pdwCPlusTypeFlag, out IntPtr ppValue, out uint pcchValue);

		// Token: 0x06001BCC RID: 7116
		void GetCustomAttributeByName([In] uint tkObj, [MarshalAs(UnmanagedType.LPWStr)] [In] string szName, out IntPtr ppData, out uint pcbData);

		// Token: 0x06001BCD RID: 7117
		bool IsValidToken([In] uint tk);

		// Token: 0x06001BCE RID: 7118
		unsafe void GetNestedClassProps([In] uint tdNestedClass, [Out] uint* ptdEnclosingClass);

		// Token: 0x06001BCF RID: 7119
		void GetNativeCallConvFromSig([In] IntPtr pvSig, [In] uint cbSig, out uint pCallConv);

		// Token: 0x06001BD0 RID: 7120
		void IsGlobal([In] uint pd, out int pbGlobal);
	}
}
