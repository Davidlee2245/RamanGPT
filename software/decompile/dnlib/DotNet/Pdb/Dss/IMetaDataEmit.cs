using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace dnlib.DotNet.Pdb.Dss
{
	// Token: 0x0200023E RID: 574
	[ComVisible(true)]
	[Guid("BA3FEE4C-ECB9-4E41-83B7-183FA41CD859")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	internal interface IMetaDataEmit
	{
		// Token: 0x06001BD1 RID: 7121
		void SetModuleProps([MarshalAs(UnmanagedType.LPWStr)] [In] string szName);

		// Token: 0x06001BD2 RID: 7122
		void Save([MarshalAs(UnmanagedType.LPWStr)] [In] string szFile, [In] uint dwSaveFlags);

		// Token: 0x06001BD3 RID: 7123
		void SaveToStream([In] IStream pIStream, [In] uint dwSaveFlags);

		// Token: 0x06001BD4 RID: 7124
		void GetSaveSize([In] int fSave, out uint pdwSaveSize);

		// Token: 0x06001BD5 RID: 7125
		void DefineTypeDef([MarshalAs(UnmanagedType.LPWStr)] [In] string szTypeDef, [In] uint dwTypeDefFlags, [In] uint tkExtends, [In] uint[] rtkImplements, out uint ptd);

		// Token: 0x06001BD6 RID: 7126
		void DefineNestedType([MarshalAs(UnmanagedType.LPWStr)] [In] string szTypeDef, [In] uint dwTypeDefFlags, [In] uint tkExtends, [In] uint[] rtkImplements, [In] uint tdEncloser, out uint ptd);

		// Token: 0x06001BD7 RID: 7127
		void SetHandler([MarshalAs(UnmanagedType.IUnknown)] [In] object pUnk);

		// Token: 0x06001BD8 RID: 7128
		void DefineMethod(uint td, [MarshalAs(UnmanagedType.LPWStr)] string szName, uint dwMethodFlags, [In] IntPtr pvSigBlob, [In] uint cbSigBlob, uint ulCodeRVA, uint dwImplFlags, out uint pmd);

		// Token: 0x06001BD9 RID: 7129
		void DefineMethodImpl([In] uint td, [In] uint tkBody, [In] uint tkDecl);

		// Token: 0x06001BDA RID: 7130
		void DefineTypeRefByName([In] uint tkResolutionScope, [MarshalAs(UnmanagedType.LPWStr)] [In] string szName, out uint ptr);

		// Token: 0x06001BDB RID: 7131
		void DefineImportType([In] IntPtr pAssemImport, [In] IntPtr pbHashValue, [In] uint cbHashValue, [In] IMetaDataImport pImport, [In] uint tdImport, [In] IntPtr pAssemEmit, out uint ptr);

		// Token: 0x06001BDC RID: 7132
		void DefineMemberRef([In] uint tkImport, [MarshalAs(UnmanagedType.LPWStr)] [In] string szName, [In] IntPtr pvSigBlob, [In] uint cbSigBlob, out uint pmr);

		// Token: 0x06001BDD RID: 7133
		void DefineImportMember([In] IntPtr pAssemImport, [In] IntPtr pbHashValue, [In] uint cbHashValue, [In] IMetaDataImport pImport, [In] uint mbMember, [In] IntPtr pAssemEmit, [In] uint tkParent, out uint pmr);

		// Token: 0x06001BDE RID: 7134
		void DefineEvent([In] uint td, [MarshalAs(UnmanagedType.LPWStr)] [In] string szEvent, [In] uint dwEventFlags, [In] uint tkEventType, [In] uint mdAddOn, [In] uint mdRemoveOn, [In] uint mdFire, [In] uint[] rmdOtherMethods, out uint pmdEvent);

		// Token: 0x06001BDF RID: 7135
		void SetClassLayout([In] uint td, [In] uint dwPackSize, [In] IntPtr rFieldOffsets, [In] uint ulClassSize);

		// Token: 0x06001BE0 RID: 7136
		void DeleteClassLayout([In] uint td);

		// Token: 0x06001BE1 RID: 7137
		void SetFieldMarshal([In] uint tk, [In] IntPtr pvNativeType, [In] uint cbNativeType);

		// Token: 0x06001BE2 RID: 7138
		void DeleteFieldMarshal([In] uint tk);

		// Token: 0x06001BE3 RID: 7139
		void DefinePermissionSet([In] uint tk, [In] uint dwAction, [In] IntPtr pvPermission, [In] uint cbPermission, out uint ppm);

		// Token: 0x06001BE4 RID: 7140
		void SetRVA([In] uint md, [In] uint ulRVA);

		// Token: 0x06001BE5 RID: 7141
		void GetTokenFromSig([In] IntPtr pvSig, [In] uint cbSig, out uint pmsig);

		// Token: 0x06001BE6 RID: 7142
		void DefineModuleRef([MarshalAs(UnmanagedType.LPWStr)] [In] string szName, out uint pmur);

		// Token: 0x06001BE7 RID: 7143
		void SetParent([In] uint mr, [In] uint tk);

		// Token: 0x06001BE8 RID: 7144
		void GetTokenFromTypeSpec([In] IntPtr pvSig, [In] uint cbSig, out uint ptypespec);

		// Token: 0x06001BE9 RID: 7145
		void SaveToMemory(out IntPtr pbData, [In] uint cbData);

		// Token: 0x06001BEA RID: 7146
		void DefineUserString([MarshalAs(UnmanagedType.LPWStr)] [In] string szString, [In] uint cchString, out uint pstk);

		// Token: 0x06001BEB RID: 7147
		void DeleteToken([In] uint tkObj);

		// Token: 0x06001BEC RID: 7148
		void SetMethodProps([In] uint md, [In] uint dwMethodFlags, [In] uint ulCodeRVA, [In] uint dwImplFlags);

		// Token: 0x06001BED RID: 7149
		void SetTypeDefProps([In] uint td, [In] uint dwTypeDefFlags, [In] uint tkExtends, [In] uint[] rtkImplements);

		// Token: 0x06001BEE RID: 7150
		void SetEventProps([In] uint ev, [In] uint dwEventFlags, [In] uint tkEventType, [In] uint mdAddOn, [In] uint mdRemoveOn, [In] uint mdFire, [In] uint[] rmdOtherMethods);

		// Token: 0x06001BEF RID: 7151
		void SetPermissionSetProps([In] uint tk, [In] uint dwAction, [In] IntPtr pvPermission, [In] uint cbPermission, out uint ppm);

		// Token: 0x06001BF0 RID: 7152
		void DefinePinvokeMap([In] uint tk, [In] uint dwMappingFlags, [MarshalAs(UnmanagedType.LPWStr)] [In] string szImportName, [In] uint mrImportDLL);

		// Token: 0x06001BF1 RID: 7153
		void SetPinvokeMap([In] uint tk, [In] uint dwMappingFlags, [MarshalAs(UnmanagedType.LPWStr)] [In] string szImportName, [In] uint mrImportDLL);

		// Token: 0x06001BF2 RID: 7154
		void DeletePinvokeMap([In] uint tk);

		// Token: 0x06001BF3 RID: 7155
		void DefineCustomAttribute([In] uint tkOwner, [In] uint tkCtor, [In] IntPtr pCustomAttribute, [In] uint cbCustomAttribute, out uint pcv);

		// Token: 0x06001BF4 RID: 7156
		void SetCustomAttributeValue([In] uint pcv, [In] IntPtr pCustomAttribute, [In] uint cbCustomAttribute);

		// Token: 0x06001BF5 RID: 7157
		void DefineField(uint td, [MarshalAs(UnmanagedType.LPWStr)] string szName, uint dwFieldFlags, [In] IntPtr pvSigBlob, [In] uint cbSigBlob, [In] uint dwCPlusTypeFlag, [In] IntPtr pValue, [In] uint cchValue, out uint pmd);

		// Token: 0x06001BF6 RID: 7158
		void DefineProperty([In] uint td, [MarshalAs(UnmanagedType.LPWStr)] [In] string szProperty, [In] uint dwPropFlags, [In] IntPtr pvSig, [In] uint cbSig, [In] uint dwCPlusTypeFlag, [In] IntPtr pValue, [In] uint cchValue, [In] uint mdSetter, [In] uint mdGetter, [In] uint[] rmdOtherMethods, out uint pmdProp);

		// Token: 0x06001BF7 RID: 7159
		void DefineParam([In] uint md, [In] uint ulParamSeq, [MarshalAs(UnmanagedType.LPWStr)] [In] string szName, [In] uint dwParamFlags, [In] uint dwCPlusTypeFlag, [In] IntPtr pValue, [In] uint cchValue, out uint ppd);

		// Token: 0x06001BF8 RID: 7160
		void SetFieldProps([In] uint fd, [In] uint dwFieldFlags, [In] uint dwCPlusTypeFlag, [In] IntPtr pValue, [In] uint cchValue);

		// Token: 0x06001BF9 RID: 7161
		void SetPropertyProps([In] uint pr, [In] uint dwPropFlags, [In] uint dwCPlusTypeFlag, [In] IntPtr pValue, [In] uint cchValue, [In] uint mdSetter, [In] uint mdGetter, [In] uint[] rmdOtherMethods);

		// Token: 0x06001BFA RID: 7162
		void SetParamProps([In] uint pd, [MarshalAs(UnmanagedType.LPWStr)] [In] string szName, [In] uint dwParamFlags, [In] uint dwCPlusTypeFlag, [Out] IntPtr pValue, [In] uint cchValue);

		// Token: 0x06001BFB RID: 7163
		void DefineSecurityAttributeSet([In] uint tkObj, [In] IntPtr rSecAttrs, [In] uint cSecAttrs, out uint pulErrorAttr);

		// Token: 0x06001BFC RID: 7164
		void ApplyEditAndContinue([MarshalAs(UnmanagedType.IUnknown)] [In] object pImport);

		// Token: 0x06001BFD RID: 7165
		void TranslateSigWithScope([In] IntPtr pAssemImport, [In] IntPtr pbHashValue, [In] uint cbHashValue, [In] IMetaDataImport import, [In] IntPtr pbSigBlob, [In] uint cbSigBlob, [In] IntPtr pAssemEmit, [In] IMetaDataEmit emit, [Out] IntPtr pvTranslatedSig, uint cbTranslatedSigMax, out uint pcbTranslatedSig);

		// Token: 0x06001BFE RID: 7166
		void SetMethodImplFlags([In] uint md, uint dwImplFlags);

		// Token: 0x06001BFF RID: 7167
		void SetFieldRVA([In] uint fd, [In] uint ulRVA);

		// Token: 0x06001C00 RID: 7168
		void Merge([In] IMetaDataImport pImport, [In] IntPtr pHostMapToken, [MarshalAs(UnmanagedType.IUnknown)] [In] object pHandler);

		// Token: 0x06001C01 RID: 7169
		void MergeEnd();
	}
}
