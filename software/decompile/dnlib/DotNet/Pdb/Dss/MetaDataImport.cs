using System;
using System.Runtime.InteropServices;

namespace dnlib.DotNet.Pdb.Dss
{
	// Token: 0x0200024C RID: 588
	internal abstract class MetaDataImport : IMetaDataImport
	{
		// Token: 0x06001C90 RID: 7312 RVA: 0x0005752B File Offset: 0x0005572B
		public unsafe virtual void GetTypeDefProps([In] uint td, [In] ushort* szTypeDef, [In] uint cchTypeDef, [Out] uint* pchTypeDef, [Out] uint* pdwTypeDefFlags, [Out] uint* ptkExtends)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C91 RID: 7313 RVA: 0x00057532 File Offset: 0x00055732
		public unsafe virtual void GetMethodProps(uint mb, uint* pClass, [In] ushort* szMethod, uint cchMethod, uint* pchMethod, uint* pdwAttr, [Out] IntPtr* ppvSigBlob, [Out] uint* pcbSigBlob, [Out] uint* pulCodeRVA, [Out] uint* pdwImplFlags)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C92 RID: 7314 RVA: 0x00057539 File Offset: 0x00055739
		public unsafe virtual void GetNestedClassProps([In] uint tdNestedClass, [Out] uint* ptdEnclosingClass)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C93 RID: 7315 RVA: 0x00057540 File Offset: 0x00055740
		public unsafe virtual void GetSigFromToken(uint mdSig, byte** ppvSig, uint* pcbSig)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C94 RID: 7316 RVA: 0x00057547 File Offset: 0x00055747
		public unsafe virtual void GetTypeRefProps(uint tr, uint* ptkResolutionScope, ushort* szName, uint cchName, uint* pchName)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C95 RID: 7317 RVA: 0x00057550 File Offset: 0x00055750
		protected unsafe void CopyTypeName(string typeNamespace, string typeName, ushort* destBuffer, uint destBufferLen, uint* requiredLength)
		{
			if (typeName == null)
			{
				typeName = string.Empty;
			}
			if (typeNamespace == null)
			{
				typeNamespace = string.Empty;
			}
			if (destBuffer != null && destBufferLen > 0U)
			{
				uint num = destBufferLen - 1U;
				uint num2 = 0U;
				if (typeNamespace.Length > 0)
				{
					int num3 = 0;
					while (num3 < typeNamespace.Length && num2 < num)
					{
						*(destBuffer++) = (ushort)typeNamespace[num3];
						num3++;
						num2 += 1U;
					}
					if (num2 < num)
					{
						*(destBuffer++) = 46;
						num2 += 1U;
					}
				}
				int num4 = 0;
				while (num4 < typeName.Length && num2 < num)
				{
					*(destBuffer++) = (ushort)typeName[num4];
					num4++;
					num2 += 1U;
				}
				*destBuffer = 0;
			}
			if (requiredLength != null)
			{
				int num5 = (typeNamespace.Length == 0) ? typeName.Length : (typeNamespace.Length + 1 + typeName.Length);
				int num6 = Math.Min(num5, (int)Math.Min(2147483647U, (destBufferLen == 0U) ? 0U : (destBufferLen - 1U)));
				if (destBuffer != null)
				{
					*requiredLength = (uint)num6;
					return;
				}
				*requiredLength = (uint)num5;
			}
		}

		// Token: 0x06001C96 RID: 7318 RVA: 0x0005763C File Offset: 0x0005583C
		void IMetaDataImport.CloseEnum(IntPtr hEnum)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C97 RID: 7319 RVA: 0x00057643 File Offset: 0x00055843
		void IMetaDataImport.CountEnum(IntPtr hEnum, ref uint pulCount)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C98 RID: 7320 RVA: 0x0005764A File Offset: 0x0005584A
		void IMetaDataImport.ResetEnum(IntPtr hEnum, uint ulPos)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C99 RID: 7321 RVA: 0x00057651 File Offset: 0x00055851
		void IMetaDataImport.EnumTypeDefs(IntPtr phEnum, uint[] rTypeDefs, uint cMax, out uint pcTypeDefs)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C9A RID: 7322 RVA: 0x00057658 File Offset: 0x00055858
		void IMetaDataImport.EnumInterfaceImpls(ref IntPtr phEnum, uint td, uint[] rImpls, uint cMax, ref uint pcImpls)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C9B RID: 7323 RVA: 0x0005765F File Offset: 0x0005585F
		void IMetaDataImport.EnumTypeRefs(ref IntPtr phEnum, uint[] rTypeRefs, uint cMax, ref uint pcTypeRefs)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C9C RID: 7324 RVA: 0x00057666 File Offset: 0x00055866
		void IMetaDataImport.FindTypeDefByName(string szTypeDef, uint tkEnclosingClass, out uint ptd)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C9D RID: 7325 RVA: 0x0005766D File Offset: 0x0005586D
		void IMetaDataImport.GetScopeProps(IntPtr szName, uint cchName, out uint pchName, out Guid pmvid)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C9E RID: 7326 RVA: 0x00057674 File Offset: 0x00055874
		void IMetaDataImport.GetModuleFromScope(out uint pmd)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C9F RID: 7327 RVA: 0x0005767B File Offset: 0x0005587B
		void IMetaDataImport.GetInterfaceImplProps(uint iiImpl, out uint pClass, out uint ptkIface)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001CA0 RID: 7328 RVA: 0x00057682 File Offset: 0x00055882
		void IMetaDataImport.ResolveTypeRef(uint tr, ref Guid riid, out object ppIScope, out uint ptd)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001CA1 RID: 7329 RVA: 0x00057689 File Offset: 0x00055889
		void IMetaDataImport.EnumMembers(ref IntPtr phEnum, uint cl, uint[] rMembers, uint cMax, out uint pcTokens)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001CA2 RID: 7330 RVA: 0x00057690 File Offset: 0x00055890
		void IMetaDataImport.EnumMembersWithName(ref IntPtr phEnum, uint cl, string szName, uint[] rMembers, uint cMax, out uint pcTokens)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001CA3 RID: 7331 RVA: 0x00057697 File Offset: 0x00055897
		void IMetaDataImport.EnumMethods(ref IntPtr phEnum, uint cl, uint[] rMethods, uint cMax, out uint pcTokens)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001CA4 RID: 7332 RVA: 0x0005769E File Offset: 0x0005589E
		void IMetaDataImport.EnumMethodsWithName(ref IntPtr phEnum, uint cl, string szName, uint[] rMethods, uint cMax, out uint pcTokens)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001CA5 RID: 7333 RVA: 0x000576A5 File Offset: 0x000558A5
		void IMetaDataImport.EnumFields(ref IntPtr phEnum, uint cl, uint[] rFields, uint cMax, out uint pcTokens)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001CA6 RID: 7334 RVA: 0x000576AC File Offset: 0x000558AC
		void IMetaDataImport.EnumFieldsWithName(ref IntPtr phEnum, uint cl, string szName, uint[] rFields, uint cMax, out uint pcTokens)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001CA7 RID: 7335 RVA: 0x000576B3 File Offset: 0x000558B3
		void IMetaDataImport.EnumParams(ref IntPtr phEnum, uint mb, uint[] rParams, uint cMax, out uint pcTokens)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001CA8 RID: 7336 RVA: 0x000576BA File Offset: 0x000558BA
		void IMetaDataImport.EnumMemberRefs(ref IntPtr phEnum, uint tkParent, uint[] rMemberRefs, uint cMax, out uint pcTokens)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001CA9 RID: 7337 RVA: 0x000576C1 File Offset: 0x000558C1
		void IMetaDataImport.EnumMethodImpls(ref IntPtr phEnum, uint td, uint[] rMethodBody, uint[] rMethodDecl, uint cMax, out uint pcTokens)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001CAA RID: 7338 RVA: 0x000576C8 File Offset: 0x000558C8
		void IMetaDataImport.EnumPermissionSets(ref IntPtr phEnum, uint tk, uint dwActions, uint[] rPermission, uint cMax, out uint pcTokens)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001CAB RID: 7339 RVA: 0x000576CF File Offset: 0x000558CF
		void IMetaDataImport.FindMember(uint td, string szName, IntPtr pvSigBlob, uint cbSigBlob, out uint pmb)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001CAC RID: 7340 RVA: 0x000576D6 File Offset: 0x000558D6
		void IMetaDataImport.FindMethod(uint td, string szName, IntPtr pvSigBlob, uint cbSigBlob, out uint pmb)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001CAD RID: 7341 RVA: 0x000576DD File Offset: 0x000558DD
		void IMetaDataImport.FindField(uint td, string szName, IntPtr pvSigBlob, uint cbSigBlob, out uint pmb)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001CAE RID: 7342 RVA: 0x000576E4 File Offset: 0x000558E4
		void IMetaDataImport.FindMemberRef(uint td, string szName, IntPtr pvSigBlob, uint cbSigBlob, out uint pmr)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001CAF RID: 7343 RVA: 0x000576EB File Offset: 0x000558EB
		void IMetaDataImport.GetMemberRefProps(uint mr, out uint ptk, IntPtr szMember, uint cchMember, out uint pchMember, out IntPtr ppvSigBlob, out uint pbSig)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001CB0 RID: 7344 RVA: 0x000576F2 File Offset: 0x000558F2
		void IMetaDataImport.EnumProperties(ref IntPtr phEnum, uint td, uint[] rProperties, uint cMax, out uint pcProperties)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001CB1 RID: 7345 RVA: 0x000576F9 File Offset: 0x000558F9
		void IMetaDataImport.EnumEvents(ref IntPtr phEnum, uint td, uint[] rEvents, uint cMax, out uint pcEvents)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001CB2 RID: 7346 RVA: 0x00057700 File Offset: 0x00055900
		void IMetaDataImport.GetEventProps(uint ev, out uint pClass, string szEvent, uint cchEvent, out uint pchEvent, out uint pdwEventFlags, out uint ptkEventType, out uint pmdAddOn, out uint pmdRemoveOn, out uint pmdFire, uint[] rmdOtherMethod, uint cMax, out uint pcOtherMethod)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001CB3 RID: 7347 RVA: 0x00057707 File Offset: 0x00055907
		void IMetaDataImport.EnumMethodSemantics(ref IntPtr phEnum, uint mb, uint[] rEventProp, uint cMax, out uint pcEventProp)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001CB4 RID: 7348 RVA: 0x0005770E File Offset: 0x0005590E
		void IMetaDataImport.GetMethodSemantics(uint mb, uint tkEventProp, out uint pdwSemanticsFlags)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001CB5 RID: 7349 RVA: 0x00057715 File Offset: 0x00055915
		void IMetaDataImport.GetClassLayout(uint td, out uint pdwPackSize, out IntPtr rFieldOffset, uint cMax, out uint pcFieldOffset, out uint pulClassSize)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001CB6 RID: 7350 RVA: 0x0005771C File Offset: 0x0005591C
		void IMetaDataImport.GetFieldMarshal(uint tk, out IntPtr ppvNativeType, out uint pcbNativeType)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001CB7 RID: 7351 RVA: 0x00057723 File Offset: 0x00055923
		void IMetaDataImport.GetRVA(uint tk, out uint pulCodeRVA, out uint pdwImplFlags)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001CB8 RID: 7352 RVA: 0x0005772A File Offset: 0x0005592A
		void IMetaDataImport.GetPermissionSetProps(uint pm, out uint pdwAction, out IntPtr ppvPermission, out uint pcbPermission)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001CB9 RID: 7353 RVA: 0x00057731 File Offset: 0x00055931
		void IMetaDataImport.GetModuleRefProps(uint mur, IntPtr szName, uint cchName, out uint pchName)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001CBA RID: 7354 RVA: 0x00057738 File Offset: 0x00055938
		void IMetaDataImport.EnumModuleRefs(ref IntPtr phEnum, uint[] rModuleRefs, uint cmax, out uint pcModuleRefs)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001CBB RID: 7355 RVA: 0x0005773F File Offset: 0x0005593F
		void IMetaDataImport.GetTypeSpecFromToken(uint typespec, out IntPtr ppvSig, out uint pcbSig)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001CBC RID: 7356 RVA: 0x00057746 File Offset: 0x00055946
		void IMetaDataImport.GetNameFromToken(uint tk, out IntPtr pszUtf8NamePtr)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001CBD RID: 7357 RVA: 0x0005774D File Offset: 0x0005594D
		void IMetaDataImport.EnumUnresolvedMethods(ref IntPtr phEnum, uint[] rMethods, uint cMax, out uint pcTokens)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001CBE RID: 7358 RVA: 0x00057754 File Offset: 0x00055954
		void IMetaDataImport.GetUserString(uint stk, IntPtr szString, uint cchString, out uint pchString)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001CBF RID: 7359 RVA: 0x0005775B File Offset: 0x0005595B
		void IMetaDataImport.GetPinvokeMap(uint tk, out uint pdwMappingFlags, IntPtr szImportName, uint cchImportName, out uint pchImportName, out uint pmrImportDLL)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001CC0 RID: 7360 RVA: 0x00057762 File Offset: 0x00055962
		void IMetaDataImport.EnumSignatures(ref IntPtr phEnum, uint[] rSignatures, uint cmax, out uint pcSignatures)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001CC1 RID: 7361 RVA: 0x00057769 File Offset: 0x00055969
		void IMetaDataImport.EnumTypeSpecs(ref IntPtr phEnum, uint[] rTypeSpecs, uint cmax, out uint pcTypeSpecs)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001CC2 RID: 7362 RVA: 0x00057770 File Offset: 0x00055970
		void IMetaDataImport.EnumUserStrings(ref IntPtr phEnum, uint[] rStrings, uint cmax, out uint pcStrings)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001CC3 RID: 7363 RVA: 0x00057777 File Offset: 0x00055977
		void IMetaDataImport.GetParamForMethodIndex(uint md, uint ulParamSeq, out uint ppd)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001CC4 RID: 7364 RVA: 0x0005777E File Offset: 0x0005597E
		void IMetaDataImport.EnumCustomAttributes(IntPtr phEnum, uint tk, uint tkType, uint[] rCustomAttributes, uint cMax, out uint pcCustomAttributes)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001CC5 RID: 7365 RVA: 0x00057785 File Offset: 0x00055985
		void IMetaDataImport.GetCustomAttributeProps(uint cv, out uint ptkObj, out uint ptkType, out IntPtr ppBlob, out uint pcbSize)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001CC6 RID: 7366 RVA: 0x0005778C File Offset: 0x0005598C
		void IMetaDataImport.FindTypeRef(uint tkResolutionScope, string szName, out uint ptr)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001CC7 RID: 7367 RVA: 0x00057793 File Offset: 0x00055993
		void IMetaDataImport.GetMemberProps(uint mb, out uint pClass, IntPtr szMember, uint cchMember, out uint pchMember, out uint pdwAttr, out IntPtr ppvSigBlob, out uint pcbSigBlob, out uint pulCodeRVA, out uint pdwImplFlags, out uint pdwCPlusTypeFlag, out IntPtr ppValue, out uint pcchValue)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001CC8 RID: 7368 RVA: 0x0005779A File Offset: 0x0005599A
		void IMetaDataImport.GetFieldProps(uint mb, out uint pClass, IntPtr szField, uint cchField, out uint pchField, out uint pdwAttr, out IntPtr ppvSigBlob, out uint pcbSigBlob, out uint pdwCPlusTypeFlag, out IntPtr ppValue, out uint pcchValue)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001CC9 RID: 7369 RVA: 0x000577A1 File Offset: 0x000559A1
		void IMetaDataImport.GetPropertyProps(uint prop, out uint pClass, IntPtr szProperty, uint cchProperty, out uint pchProperty, out uint pdwPropFlags, out IntPtr ppvSig, out uint pbSig, out uint pdwCPlusTypeFlag, out IntPtr ppDefaultValue, out uint pcchDefaultValue, out uint pmdSetter, out uint pmdGetter, uint[] rmdOtherMethod, uint cMax, out uint pcOtherMethod)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001CCA RID: 7370 RVA: 0x000577A8 File Offset: 0x000559A8
		void IMetaDataImport.GetParamProps(uint tk, out uint pmd, out uint pulSequence, IntPtr szName, uint cchName, out uint pchName, out uint pdwAttr, out uint pdwCPlusTypeFlag, out IntPtr ppValue, out uint pcchValue)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001CCB RID: 7371 RVA: 0x000577AF File Offset: 0x000559AF
		void IMetaDataImport.GetCustomAttributeByName(uint tkObj, string szName, out IntPtr ppData, out uint pcbData)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001CCC RID: 7372 RVA: 0x000577B6 File Offset: 0x000559B6
		bool IMetaDataImport.IsValidToken(uint tk)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001CCD RID: 7373 RVA: 0x000577BD File Offset: 0x000559BD
		void IMetaDataImport.GetNativeCallConvFromSig(IntPtr pvSig, uint cbSig, out uint pCallConv)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001CCE RID: 7374 RVA: 0x000577C4 File Offset: 0x000559C4
		void IMetaDataImport.IsGlobal(uint pd, out int pbGlobal)
		{
			throw new NotImplementedException();
		}
	}
}
