using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.ComTypes;
using dnlib.DotNet.MD;
using dnlib.DotNet.Writer;

namespace dnlib.DotNet.Pdb.Dss
{
	// Token: 0x0200024B RID: 587
	internal sealed class MDEmitter : MetaDataImport, IMetaDataEmit
	{
		// Token: 0x06001C5B RID: 7259 RVA: 0x000570F0 File Offset: 0x000552F0
		public MDEmitter(dnlib.DotNet.Writer.Metadata metadata)
		{
			this.metadata = metadata;
			this.tokenToTypeDef = new Dictionary<uint, TypeDef>(metadata.TablesHeap.TypeDefTable.Rows);
			this.tokenToMethodDef = new Dictionary<uint, MethodDef>(metadata.TablesHeap.MethodTable.Rows);
			foreach (TypeDef typeDef in metadata.Module.GetTypes())
			{
				if (typeDef != null)
				{
					this.tokenToTypeDef.Add(new MDToken(Table.TypeDef, metadata.GetRid(typeDef)).Raw, typeDef);
					foreach (MethodDef methodDef in typeDef.Methods)
					{
						if (methodDef != null)
						{
							this.tokenToMethodDef.Add(new MDToken(Table.Method, metadata.GetRid(methodDef)).Raw, methodDef);
						}
					}
				}
			}
		}

		// Token: 0x06001C5C RID: 7260 RVA: 0x00057204 File Offset: 0x00055404
		public unsafe override void GetMethodProps(uint mb, uint* pClass, ushort* szMethod, uint cchMethod, uint* pchMethod, uint* pdwAttr, IntPtr* ppvSigBlob, uint* pcbSigBlob, uint* pulCodeRVA, uint* pdwImplFlags)
		{
			if (mb >> 24 != 6U)
			{
				throw new ArgumentException();
			}
			MethodDef methodDef = this.tokenToMethodDef[mb];
			RawMethodRow rawMethodRow = this.metadata.TablesHeap.MethodTable[mb & 16777215U];
			if (pClass != null)
			{
				*pClass = new MDToken(Table.TypeDef, this.metadata.GetRid(methodDef.DeclaringType)).Raw;
			}
			if (pdwAttr != null)
			{
				*pdwAttr = (uint)rawMethodRow.Flags;
			}
			if (ppvSigBlob != null)
			{
				*ppvSigBlob = IntPtr.Zero;
			}
			if (pcbSigBlob != null)
			{
				*pcbSigBlob = 0U;
			}
			if (pulCodeRVA != null)
			{
				*pulCodeRVA = rawMethodRow.RVA;
			}
			if (pdwImplFlags != null)
			{
				*pdwImplFlags = (uint)rawMethodRow.ImplFlags;
			}
			string text = methodDef.Name.String ?? string.Empty;
			int num = (int)Math.Min((uint)(text.Length + 1), cchMethod);
			if (szMethod != null)
			{
				int i = 0;
				while (i < num - 1)
				{
					*szMethod = (ushort)text[i];
					i++;
					szMethod++;
				}
				if (num > 0)
				{
					*szMethod = 0;
				}
			}
			if (pchMethod != null)
			{
				*pchMethod = (uint)num;
			}
		}

		// Token: 0x06001C5D RID: 7261 RVA: 0x00057300 File Offset: 0x00055500
		public unsafe override void GetTypeDefProps(uint td, ushort* szTypeDef, uint cchTypeDef, uint* pchTypeDef, uint* pdwTypeDefFlags, uint* ptkExtends)
		{
			if (td >> 24 != 2U)
			{
				throw new ArgumentException();
			}
			TypeDef typeDef = this.tokenToTypeDef[td];
			RawTypeDefRow rawTypeDefRow = this.metadata.TablesHeap.TypeDefTable[td & 16777215U];
			if (pdwTypeDefFlags != null)
			{
				*pdwTypeDefFlags = rawTypeDefRow.Flags;
			}
			if (ptkExtends != null)
			{
				*ptkExtends = rawTypeDefRow.Extends;
			}
			base.CopyTypeName(typeDef.Namespace, typeDef.Name, szTypeDef, cchTypeDef, pchTypeDef);
		}

		// Token: 0x06001C5E RID: 7262 RVA: 0x00057380 File Offset: 0x00055580
		public unsafe override void GetNestedClassProps(uint tdNestedClass, uint* ptdEnclosingClass)
		{
			if (tdNestedClass >> 24 != 2U)
			{
				throw new ArgumentException();
			}
			TypeDef declaringType = this.tokenToTypeDef[tdNestedClass].DeclaringType;
			if (ptdEnclosingClass != null)
			{
				if (declaringType == null)
				{
					*ptdEnclosingClass = 0U;
					return;
				}
				*ptdEnclosingClass = new MDToken(Table.TypeDef, this.metadata.GetRid(declaringType)).Raw;
			}
		}

		// Token: 0x06001C5F RID: 7263 RVA: 0x000573D2 File Offset: 0x000555D2
		void IMetaDataEmit.GetTokenFromSig(IntPtr pvSig, uint cbSig, out uint pmsig)
		{
			pmsig = 285212672U;
		}

		// Token: 0x06001C60 RID: 7264 RVA: 0x000573DB File Offset: 0x000555DB
		void IMetaDataEmit.SetModuleProps(string szName)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C61 RID: 7265 RVA: 0x000573E2 File Offset: 0x000555E2
		void IMetaDataEmit.Save(string szFile, uint dwSaveFlags)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C62 RID: 7266 RVA: 0x000573E9 File Offset: 0x000555E9
		void IMetaDataEmit.SaveToStream(IStream pIStream, uint dwSaveFlags)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C63 RID: 7267 RVA: 0x000573F0 File Offset: 0x000555F0
		void IMetaDataEmit.GetSaveSize(int fSave, out uint pdwSaveSize)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C64 RID: 7268 RVA: 0x000573F7 File Offset: 0x000555F7
		void IMetaDataEmit.DefineTypeDef(string szTypeDef, uint dwTypeDefFlags, uint tkExtends, uint[] rtkImplements, out uint ptd)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C65 RID: 7269 RVA: 0x000573FE File Offset: 0x000555FE
		void IMetaDataEmit.DefineNestedType(string szTypeDef, uint dwTypeDefFlags, uint tkExtends, uint[] rtkImplements, uint tdEncloser, out uint ptd)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C66 RID: 7270 RVA: 0x00057405 File Offset: 0x00055605
		void IMetaDataEmit.SetHandler(object pUnk)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C67 RID: 7271 RVA: 0x0005740C File Offset: 0x0005560C
		void IMetaDataEmit.DefineMethod(uint td, string szName, uint dwMethodFlags, IntPtr pvSigBlob, uint cbSigBlob, uint ulCodeRVA, uint dwImplFlags, out uint pmd)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C68 RID: 7272 RVA: 0x00057413 File Offset: 0x00055613
		void IMetaDataEmit.DefineMethodImpl(uint td, uint tkBody, uint tkDecl)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C69 RID: 7273 RVA: 0x0005741A File Offset: 0x0005561A
		void IMetaDataEmit.DefineTypeRefByName(uint tkResolutionScope, string szName, out uint ptr)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C6A RID: 7274 RVA: 0x00057421 File Offset: 0x00055621
		void IMetaDataEmit.DefineImportType(IntPtr pAssemImport, IntPtr pbHashValue, uint cbHashValue, IMetaDataImport pImport, uint tdImport, IntPtr pAssemEmit, out uint ptr)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C6B RID: 7275 RVA: 0x00057428 File Offset: 0x00055628
		void IMetaDataEmit.DefineMemberRef(uint tkImport, string szName, IntPtr pvSigBlob, uint cbSigBlob, out uint pmr)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C6C RID: 7276 RVA: 0x0005742F File Offset: 0x0005562F
		void IMetaDataEmit.DefineImportMember(IntPtr pAssemImport, IntPtr pbHashValue, uint cbHashValue, IMetaDataImport pImport, uint mbMember, IntPtr pAssemEmit, uint tkParent, out uint pmr)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C6D RID: 7277 RVA: 0x00057436 File Offset: 0x00055636
		void IMetaDataEmit.DefineEvent(uint td, string szEvent, uint dwEventFlags, uint tkEventType, uint mdAddOn, uint mdRemoveOn, uint mdFire, uint[] rmdOtherMethods, out uint pmdEvent)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C6E RID: 7278 RVA: 0x0005743D File Offset: 0x0005563D
		void IMetaDataEmit.SetClassLayout(uint td, uint dwPackSize, IntPtr rFieldOffsets, uint ulClassSize)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C6F RID: 7279 RVA: 0x00057444 File Offset: 0x00055644
		void IMetaDataEmit.DeleteClassLayout(uint td)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C70 RID: 7280 RVA: 0x0005744B File Offset: 0x0005564B
		void IMetaDataEmit.SetFieldMarshal(uint tk, IntPtr pvNativeType, uint cbNativeType)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C71 RID: 7281 RVA: 0x00057452 File Offset: 0x00055652
		void IMetaDataEmit.DeleteFieldMarshal(uint tk)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C72 RID: 7282 RVA: 0x00057459 File Offset: 0x00055659
		void IMetaDataEmit.DefinePermissionSet(uint tk, uint dwAction, IntPtr pvPermission, uint cbPermission, out uint ppm)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C73 RID: 7283 RVA: 0x00057460 File Offset: 0x00055660
		void IMetaDataEmit.SetRVA(uint md, uint ulRVA)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C74 RID: 7284 RVA: 0x00057467 File Offset: 0x00055667
		void IMetaDataEmit.DefineModuleRef(string szName, out uint pmur)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C75 RID: 7285 RVA: 0x0005746E File Offset: 0x0005566E
		void IMetaDataEmit.SetParent(uint mr, uint tk)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C76 RID: 7286 RVA: 0x00057475 File Offset: 0x00055675
		void IMetaDataEmit.GetTokenFromTypeSpec(IntPtr pvSig, uint cbSig, out uint ptypespec)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C77 RID: 7287 RVA: 0x0005747C File Offset: 0x0005567C
		void IMetaDataEmit.SaveToMemory(out IntPtr pbData, uint cbData)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C78 RID: 7288 RVA: 0x00057483 File Offset: 0x00055683
		void IMetaDataEmit.DefineUserString(string szString, uint cchString, out uint pstk)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C79 RID: 7289 RVA: 0x0005748A File Offset: 0x0005568A
		void IMetaDataEmit.DeleteToken(uint tkObj)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C7A RID: 7290 RVA: 0x00057491 File Offset: 0x00055691
		void IMetaDataEmit.SetMethodProps(uint md, uint dwMethodFlags, uint ulCodeRVA, uint dwImplFlags)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C7B RID: 7291 RVA: 0x00057498 File Offset: 0x00055698
		void IMetaDataEmit.SetTypeDefProps(uint td, uint dwTypeDefFlags, uint tkExtends, uint[] rtkImplements)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C7C RID: 7292 RVA: 0x0005749F File Offset: 0x0005569F
		void IMetaDataEmit.SetEventProps(uint ev, uint dwEventFlags, uint tkEventType, uint mdAddOn, uint mdRemoveOn, uint mdFire, uint[] rmdOtherMethods)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C7D RID: 7293 RVA: 0x000574A6 File Offset: 0x000556A6
		void IMetaDataEmit.SetPermissionSetProps(uint tk, uint dwAction, IntPtr pvPermission, uint cbPermission, out uint ppm)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C7E RID: 7294 RVA: 0x000574AD File Offset: 0x000556AD
		void IMetaDataEmit.DefinePinvokeMap(uint tk, uint dwMappingFlags, string szImportName, uint mrImportDLL)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C7F RID: 7295 RVA: 0x000574B4 File Offset: 0x000556B4
		void IMetaDataEmit.SetPinvokeMap(uint tk, uint dwMappingFlags, string szImportName, uint mrImportDLL)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C80 RID: 7296 RVA: 0x000574BB File Offset: 0x000556BB
		void IMetaDataEmit.DeletePinvokeMap(uint tk)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C81 RID: 7297 RVA: 0x000574C2 File Offset: 0x000556C2
		void IMetaDataEmit.DefineCustomAttribute(uint tkOwner, uint tkCtor, IntPtr pCustomAttribute, uint cbCustomAttribute, out uint pcv)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C82 RID: 7298 RVA: 0x000574C9 File Offset: 0x000556C9
		void IMetaDataEmit.SetCustomAttributeValue(uint pcv, IntPtr pCustomAttribute, uint cbCustomAttribute)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C83 RID: 7299 RVA: 0x000574D0 File Offset: 0x000556D0
		void IMetaDataEmit.DefineField(uint td, string szName, uint dwFieldFlags, IntPtr pvSigBlob, uint cbSigBlob, uint dwCPlusTypeFlag, IntPtr pValue, uint cchValue, out uint pmd)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C84 RID: 7300 RVA: 0x000574D7 File Offset: 0x000556D7
		void IMetaDataEmit.DefineProperty(uint td, string szProperty, uint dwPropFlags, IntPtr pvSig, uint cbSig, uint dwCPlusTypeFlag, IntPtr pValue, uint cchValue, uint mdSetter, uint mdGetter, uint[] rmdOtherMethods, out uint pmdProp)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C85 RID: 7301 RVA: 0x000574DE File Offset: 0x000556DE
		void IMetaDataEmit.DefineParam(uint md, uint ulParamSeq, string szName, uint dwParamFlags, uint dwCPlusTypeFlag, IntPtr pValue, uint cchValue, out uint ppd)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C86 RID: 7302 RVA: 0x000574E5 File Offset: 0x000556E5
		void IMetaDataEmit.SetFieldProps(uint fd, uint dwFieldFlags, uint dwCPlusTypeFlag, IntPtr pValue, uint cchValue)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C87 RID: 7303 RVA: 0x000574EC File Offset: 0x000556EC
		void IMetaDataEmit.SetPropertyProps(uint pr, uint dwPropFlags, uint dwCPlusTypeFlag, IntPtr pValue, uint cchValue, uint mdSetter, uint mdGetter, uint[] rmdOtherMethods)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C88 RID: 7304 RVA: 0x000574F3 File Offset: 0x000556F3
		void IMetaDataEmit.SetParamProps(uint pd, string szName, uint dwParamFlags, uint dwCPlusTypeFlag, IntPtr pValue, uint cchValue)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C89 RID: 7305 RVA: 0x000574FA File Offset: 0x000556FA
		void IMetaDataEmit.DefineSecurityAttributeSet(uint tkObj, IntPtr rSecAttrs, uint cSecAttrs, out uint pulErrorAttr)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C8A RID: 7306 RVA: 0x00057501 File Offset: 0x00055701
		void IMetaDataEmit.ApplyEditAndContinue(object pImport)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C8B RID: 7307 RVA: 0x00057508 File Offset: 0x00055708
		void IMetaDataEmit.TranslateSigWithScope(IntPtr pAssemImport, IntPtr pbHashValue, uint cbHashValue, IMetaDataImport import, IntPtr pbSigBlob, uint cbSigBlob, IntPtr pAssemEmit, IMetaDataEmit emit, IntPtr pvTranslatedSig, uint cbTranslatedSigMax, out uint pcbTranslatedSig)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C8C RID: 7308 RVA: 0x0005750F File Offset: 0x0005570F
		void IMetaDataEmit.SetMethodImplFlags(uint md, uint dwImplFlags)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C8D RID: 7309 RVA: 0x00057516 File Offset: 0x00055716
		void IMetaDataEmit.SetFieldRVA(uint fd, uint ulRVA)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C8E RID: 7310 RVA: 0x0005751D File Offset: 0x0005571D
		void IMetaDataEmit.Merge(IMetaDataImport pImport, IntPtr pHostMapToken, object pHandler)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001C8F RID: 7311 RVA: 0x00057524 File Offset: 0x00055724
		void IMetaDataEmit.MergeEnd()
		{
			throw new NotImplementedException();
		}

		// Token: 0x04000AEA RID: 2794
		private readonly dnlib.DotNet.Writer.Metadata metadata;

		// Token: 0x04000AEB RID: 2795
		private readonly Dictionary<uint, TypeDef> tokenToTypeDef;

		// Token: 0x04000AEC RID: 2796
		private readonly Dictionary<uint, MethodDef> tokenToMethodDef;
	}
}
