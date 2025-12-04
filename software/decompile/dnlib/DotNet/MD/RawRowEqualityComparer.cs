using System;
using System.Collections.Generic;

namespace dnlib.DotNet.MD
{
	// Token: 0x02000270 RID: 624
	public sealed class RawRowEqualityComparer : IEqualityComparer<RawModuleRow>, IEqualityComparer<RawTypeRefRow>, IEqualityComparer<RawTypeDefRow>, IEqualityComparer<RawFieldPtrRow>, IEqualityComparer<RawFieldRow>, IEqualityComparer<RawMethodPtrRow>, IEqualityComparer<RawMethodRow>, IEqualityComparer<RawParamPtrRow>, IEqualityComparer<RawParamRow>, IEqualityComparer<RawInterfaceImplRow>, IEqualityComparer<RawMemberRefRow>, IEqualityComparer<RawConstantRow>, IEqualityComparer<RawCustomAttributeRow>, IEqualityComparer<RawFieldMarshalRow>, IEqualityComparer<RawDeclSecurityRow>, IEqualityComparer<RawClassLayoutRow>, IEqualityComparer<RawFieldLayoutRow>, IEqualityComparer<RawStandAloneSigRow>, IEqualityComparer<RawEventMapRow>, IEqualityComparer<RawEventPtrRow>, IEqualityComparer<RawEventRow>, IEqualityComparer<RawPropertyMapRow>, IEqualityComparer<RawPropertyPtrRow>, IEqualityComparer<RawPropertyRow>, IEqualityComparer<RawMethodSemanticsRow>, IEqualityComparer<RawMethodImplRow>, IEqualityComparer<RawModuleRefRow>, IEqualityComparer<RawTypeSpecRow>, IEqualityComparer<RawImplMapRow>, IEqualityComparer<RawFieldRVARow>, IEqualityComparer<RawENCLogRow>, IEqualityComparer<RawENCMapRow>, IEqualityComparer<RawAssemblyRow>, IEqualityComparer<RawAssemblyProcessorRow>, IEqualityComparer<RawAssemblyOSRow>, IEqualityComparer<RawAssemblyRefRow>, IEqualityComparer<RawAssemblyRefProcessorRow>, IEqualityComparer<RawAssemblyRefOSRow>, IEqualityComparer<RawFileRow>, IEqualityComparer<RawExportedTypeRow>, IEqualityComparer<RawManifestResourceRow>, IEqualityComparer<RawNestedClassRow>, IEqualityComparer<RawGenericParamRow>, IEqualityComparer<RawMethodSpecRow>, IEqualityComparer<RawGenericParamConstraintRow>, IEqualityComparer<RawDocumentRow>, IEqualityComparer<RawMethodDebugInformationRow>, IEqualityComparer<RawLocalScopeRow>, IEqualityComparer<RawLocalVariableRow>, IEqualityComparer<RawLocalConstantRow>, IEqualityComparer<RawImportScopeRow>, IEqualityComparer<RawStateMachineMethodRow>, IEqualityComparer<RawCustomDebugInformationRow>
	{
		// Token: 0x06001E50 RID: 7760 RVA: 0x0005D8DE File Offset: 0x0005BADE
		private static int rol(uint val, int shift)
		{
			return (int)(val << shift | val >> 32 - shift);
		}

		// Token: 0x06001E51 RID: 7761 RVA: 0x0005D8F0 File Offset: 0x0005BAF0
		public bool Equals(RawModuleRow x, RawModuleRow y)
		{
			return x.Generation == y.Generation && x.Name == y.Name && x.Mvid == y.Mvid && x.EncId == y.EncId && x.EncBaseId == y.EncBaseId;
		}

		// Token: 0x06001E52 RID: 7762 RVA: 0x0005D945 File Offset: 0x0005BB45
		public int GetHashCode(RawModuleRow obj)
		{
			return (int)obj.Generation + RawRowEqualityComparer.rol(obj.Name, 3) + RawRowEqualityComparer.rol(obj.Mvid, 7) + RawRowEqualityComparer.rol(obj.EncId, 11) + RawRowEqualityComparer.rol(obj.EncBaseId, 15);
		}

		// Token: 0x06001E53 RID: 7763 RVA: 0x0005D983 File Offset: 0x0005BB83
		public bool Equals(RawTypeRefRow x, RawTypeRefRow y)
		{
			return x.ResolutionScope == y.ResolutionScope && x.Name == y.Name && x.Namespace == y.Namespace;
		}

		// Token: 0x06001E54 RID: 7764 RVA: 0x0005D9B1 File Offset: 0x0005BBB1
		public int GetHashCode(RawTypeRefRow obj)
		{
			return (int)(obj.ResolutionScope + (uint)RawRowEqualityComparer.rol(obj.Name, 3) + (uint)RawRowEqualityComparer.rol(obj.Namespace, 7));
		}

		// Token: 0x06001E55 RID: 7765 RVA: 0x0005D9D4 File Offset: 0x0005BBD4
		public bool Equals(RawTypeDefRow x, RawTypeDefRow y)
		{
			return x.Flags == y.Flags && x.Name == y.Name && x.Namespace == y.Namespace && x.Extends == y.Extends && x.FieldList == y.FieldList && x.MethodList == y.MethodList;
		}

		// Token: 0x06001E56 RID: 7766 RVA: 0x0005DA38 File Offset: 0x0005BC38
		public int GetHashCode(RawTypeDefRow obj)
		{
			return (int)(obj.Flags + (uint)RawRowEqualityComparer.rol(obj.Name, 3) + (uint)RawRowEqualityComparer.rol(obj.Namespace, 7) + (uint)RawRowEqualityComparer.rol(obj.Extends, 11) + (uint)RawRowEqualityComparer.rol(obj.FieldList, 15) + (uint)RawRowEqualityComparer.rol(obj.MethodList, 19));
		}

		// Token: 0x06001E57 RID: 7767 RVA: 0x0005DA8F File Offset: 0x0005BC8F
		public bool Equals(RawFieldPtrRow x, RawFieldPtrRow y)
		{
			return x.Field == y.Field;
		}

		// Token: 0x06001E58 RID: 7768 RVA: 0x0005DA9F File Offset: 0x0005BC9F
		public int GetHashCode(RawFieldPtrRow obj)
		{
			return (int)obj.Field;
		}

		// Token: 0x06001E59 RID: 7769 RVA: 0x0005DAA7 File Offset: 0x0005BCA7
		public bool Equals(RawFieldRow x, RawFieldRow y)
		{
			return x.Flags == y.Flags && x.Name == y.Name && x.Signature == y.Signature;
		}

		// Token: 0x06001E5A RID: 7770 RVA: 0x0005DAD5 File Offset: 0x0005BCD5
		public int GetHashCode(RawFieldRow obj)
		{
			return (int)obj.Flags + RawRowEqualityComparer.rol(obj.Name, 3) + RawRowEqualityComparer.rol(obj.Signature, 7);
		}

		// Token: 0x06001E5B RID: 7771 RVA: 0x0005DAF7 File Offset: 0x0005BCF7
		public bool Equals(RawMethodPtrRow x, RawMethodPtrRow y)
		{
			return x.Method == y.Method;
		}

		// Token: 0x06001E5C RID: 7772 RVA: 0x0005DB07 File Offset: 0x0005BD07
		public int GetHashCode(RawMethodPtrRow obj)
		{
			return (int)obj.Method;
		}

		// Token: 0x06001E5D RID: 7773 RVA: 0x0005DB10 File Offset: 0x0005BD10
		public bool Equals(RawMethodRow x, RawMethodRow y)
		{
			return x.RVA == y.RVA && x.ImplFlags == y.ImplFlags && x.Flags == y.Flags && x.Name == y.Name && x.Signature == y.Signature && x.ParamList == y.ParamList;
		}

		// Token: 0x06001E5E RID: 7774 RVA: 0x0005DB74 File Offset: 0x0005BD74
		public int GetHashCode(RawMethodRow obj)
		{
			return (int)(obj.RVA + (uint)RawRowEqualityComparer.rol((uint)obj.ImplFlags, 3) + (uint)RawRowEqualityComparer.rol((uint)obj.Flags, 7) + (uint)RawRowEqualityComparer.rol(obj.Name, 11) + (uint)RawRowEqualityComparer.rol(obj.Signature, 15) + (uint)RawRowEqualityComparer.rol(obj.ParamList, 19));
		}

		// Token: 0x06001E5F RID: 7775 RVA: 0x0005DBCB File Offset: 0x0005BDCB
		public bool Equals(RawParamPtrRow x, RawParamPtrRow y)
		{
			return x.Param == y.Param;
		}

		// Token: 0x06001E60 RID: 7776 RVA: 0x0005DBDB File Offset: 0x0005BDDB
		public int GetHashCode(RawParamPtrRow obj)
		{
			return (int)obj.Param;
		}

		// Token: 0x06001E61 RID: 7777 RVA: 0x0005DBE3 File Offset: 0x0005BDE3
		public bool Equals(RawParamRow x, RawParamRow y)
		{
			return x.Flags == y.Flags && x.Sequence == y.Sequence && x.Name == y.Name;
		}

		// Token: 0x06001E62 RID: 7778 RVA: 0x0005DC11 File Offset: 0x0005BE11
		public int GetHashCode(RawParamRow obj)
		{
			return (int)obj.Flags + RawRowEqualityComparer.rol((uint)obj.Sequence, 3) + RawRowEqualityComparer.rol(obj.Name, 7);
		}

		// Token: 0x06001E63 RID: 7779 RVA: 0x0005DC33 File Offset: 0x0005BE33
		public bool Equals(RawInterfaceImplRow x, RawInterfaceImplRow y)
		{
			return x.Class == y.Class && x.Interface == y.Interface;
		}

		// Token: 0x06001E64 RID: 7780 RVA: 0x0005DC53 File Offset: 0x0005BE53
		public int GetHashCode(RawInterfaceImplRow obj)
		{
			return (int)(obj.Class + (uint)RawRowEqualityComparer.rol(obj.Interface, 3));
		}

		// Token: 0x06001E65 RID: 7781 RVA: 0x0005DC68 File Offset: 0x0005BE68
		public bool Equals(RawMemberRefRow x, RawMemberRefRow y)
		{
			return x.Class == y.Class && x.Name == y.Name && x.Signature == y.Signature;
		}

		// Token: 0x06001E66 RID: 7782 RVA: 0x0005DC96 File Offset: 0x0005BE96
		public int GetHashCode(RawMemberRefRow obj)
		{
			return (int)(obj.Class + (uint)RawRowEqualityComparer.rol(obj.Name, 3) + (uint)RawRowEqualityComparer.rol(obj.Signature, 7));
		}

		// Token: 0x06001E67 RID: 7783 RVA: 0x0005DCB8 File Offset: 0x0005BEB8
		public bool Equals(RawConstantRow x, RawConstantRow y)
		{
			return x.Type == y.Type && x.Padding == y.Padding && x.Parent == y.Parent && x.Value == y.Value;
		}

		// Token: 0x06001E68 RID: 7784 RVA: 0x0005DCF4 File Offset: 0x0005BEF4
		public int GetHashCode(RawConstantRow obj)
		{
			return (int)obj.Type + RawRowEqualityComparer.rol((uint)obj.Padding, 3) + RawRowEqualityComparer.rol(obj.Parent, 7) + RawRowEqualityComparer.rol(obj.Value, 11);
		}

		// Token: 0x06001E69 RID: 7785 RVA: 0x0005DD24 File Offset: 0x0005BF24
		public bool Equals(RawCustomAttributeRow x, RawCustomAttributeRow y)
		{
			return x.Parent == y.Parent && x.Type == y.Type && x.Value == y.Value;
		}

		// Token: 0x06001E6A RID: 7786 RVA: 0x0005DD52 File Offset: 0x0005BF52
		public int GetHashCode(RawCustomAttributeRow obj)
		{
			return (int)(obj.Parent + (uint)RawRowEqualityComparer.rol(obj.Type, 3) + (uint)RawRowEqualityComparer.rol(obj.Value, 7));
		}

		// Token: 0x06001E6B RID: 7787 RVA: 0x0005DD74 File Offset: 0x0005BF74
		public bool Equals(RawFieldMarshalRow x, RawFieldMarshalRow y)
		{
			return x.Parent == y.Parent && x.NativeType == y.NativeType;
		}

		// Token: 0x06001E6C RID: 7788 RVA: 0x0005DD94 File Offset: 0x0005BF94
		public int GetHashCode(RawFieldMarshalRow obj)
		{
			return (int)(obj.Parent + (uint)RawRowEqualityComparer.rol(obj.NativeType, 3));
		}

		// Token: 0x06001E6D RID: 7789 RVA: 0x0005DDA9 File Offset: 0x0005BFA9
		public bool Equals(RawDeclSecurityRow x, RawDeclSecurityRow y)
		{
			return x.Action == y.Action && x.Parent == y.Parent && x.PermissionSet == y.PermissionSet;
		}

		// Token: 0x06001E6E RID: 7790 RVA: 0x0005DDD7 File Offset: 0x0005BFD7
		public int GetHashCode(RawDeclSecurityRow obj)
		{
			return (int)obj.Action + RawRowEqualityComparer.rol(obj.Parent, 3) + RawRowEqualityComparer.rol(obj.PermissionSet, 7);
		}

		// Token: 0x06001E6F RID: 7791 RVA: 0x0005DDF9 File Offset: 0x0005BFF9
		public bool Equals(RawClassLayoutRow x, RawClassLayoutRow y)
		{
			return x.PackingSize == y.PackingSize && x.ClassSize == y.ClassSize && x.Parent == y.Parent;
		}

		// Token: 0x06001E70 RID: 7792 RVA: 0x0005DE27 File Offset: 0x0005C027
		public int GetHashCode(RawClassLayoutRow obj)
		{
			return (int)obj.PackingSize + RawRowEqualityComparer.rol(obj.ClassSize, 3) + RawRowEqualityComparer.rol(obj.Parent, 7);
		}

		// Token: 0x06001E71 RID: 7793 RVA: 0x0005DE49 File Offset: 0x0005C049
		public bool Equals(RawFieldLayoutRow x, RawFieldLayoutRow y)
		{
			return x.OffSet == y.OffSet && x.Field == y.Field;
		}

		// Token: 0x06001E72 RID: 7794 RVA: 0x0005DE69 File Offset: 0x0005C069
		public int GetHashCode(RawFieldLayoutRow obj)
		{
			return (int)(obj.OffSet + (uint)RawRowEqualityComparer.rol(obj.Field, 3));
		}

		// Token: 0x06001E73 RID: 7795 RVA: 0x0005DE7E File Offset: 0x0005C07E
		public bool Equals(RawStandAloneSigRow x, RawStandAloneSigRow y)
		{
			return x.Signature == y.Signature;
		}

		// Token: 0x06001E74 RID: 7796 RVA: 0x0005DE8E File Offset: 0x0005C08E
		public int GetHashCode(RawStandAloneSigRow obj)
		{
			return (int)obj.Signature;
		}

		// Token: 0x06001E75 RID: 7797 RVA: 0x0005DE96 File Offset: 0x0005C096
		public bool Equals(RawEventMapRow x, RawEventMapRow y)
		{
			return x.Parent == y.Parent && x.EventList == y.EventList;
		}

		// Token: 0x06001E76 RID: 7798 RVA: 0x0005DEB6 File Offset: 0x0005C0B6
		public int GetHashCode(RawEventMapRow obj)
		{
			return (int)(obj.Parent + (uint)RawRowEqualityComparer.rol(obj.EventList, 3));
		}

		// Token: 0x06001E77 RID: 7799 RVA: 0x0005DECB File Offset: 0x0005C0CB
		public bool Equals(RawEventPtrRow x, RawEventPtrRow y)
		{
			return x.Event == y.Event;
		}

		// Token: 0x06001E78 RID: 7800 RVA: 0x0005DEDB File Offset: 0x0005C0DB
		public int GetHashCode(RawEventPtrRow obj)
		{
			return (int)obj.Event;
		}

		// Token: 0x06001E79 RID: 7801 RVA: 0x0005DEE3 File Offset: 0x0005C0E3
		public bool Equals(RawEventRow x, RawEventRow y)
		{
			return x.EventFlags == y.EventFlags && x.Name == y.Name && x.EventType == y.EventType;
		}

		// Token: 0x06001E7A RID: 7802 RVA: 0x0005DF11 File Offset: 0x0005C111
		public int GetHashCode(RawEventRow obj)
		{
			return (int)obj.EventFlags + RawRowEqualityComparer.rol(obj.Name, 3) + RawRowEqualityComparer.rol(obj.EventType, 7);
		}

		// Token: 0x06001E7B RID: 7803 RVA: 0x0005DF33 File Offset: 0x0005C133
		public bool Equals(RawPropertyMapRow x, RawPropertyMapRow y)
		{
			return x.Parent == y.Parent && x.PropertyList == y.PropertyList;
		}

		// Token: 0x06001E7C RID: 7804 RVA: 0x0005DF53 File Offset: 0x0005C153
		public int GetHashCode(RawPropertyMapRow obj)
		{
			return (int)(obj.Parent + (uint)RawRowEqualityComparer.rol(obj.PropertyList, 3));
		}

		// Token: 0x06001E7D RID: 7805 RVA: 0x0005DF68 File Offset: 0x0005C168
		public bool Equals(RawPropertyPtrRow x, RawPropertyPtrRow y)
		{
			return x.Property == y.Property;
		}

		// Token: 0x06001E7E RID: 7806 RVA: 0x0005DF78 File Offset: 0x0005C178
		public int GetHashCode(RawPropertyPtrRow obj)
		{
			return (int)obj.Property;
		}

		// Token: 0x06001E7F RID: 7807 RVA: 0x0005DF80 File Offset: 0x0005C180
		public bool Equals(RawPropertyRow x, RawPropertyRow y)
		{
			return x.PropFlags == y.PropFlags && x.Name == y.Name && x.Type == y.Type;
		}

		// Token: 0x06001E80 RID: 7808 RVA: 0x0005DFAE File Offset: 0x0005C1AE
		public int GetHashCode(RawPropertyRow obj)
		{
			return (int)obj.PropFlags + RawRowEqualityComparer.rol(obj.Name, 3) + RawRowEqualityComparer.rol(obj.Type, 7);
		}

		// Token: 0x06001E81 RID: 7809 RVA: 0x0005DFD0 File Offset: 0x0005C1D0
		public bool Equals(RawMethodSemanticsRow x, RawMethodSemanticsRow y)
		{
			return x.Semantic == y.Semantic && x.Method == y.Method && x.Association == y.Association;
		}

		// Token: 0x06001E82 RID: 7810 RVA: 0x0005DFFE File Offset: 0x0005C1FE
		public int GetHashCode(RawMethodSemanticsRow obj)
		{
			return (int)obj.Semantic + RawRowEqualityComparer.rol(obj.Method, 3) + RawRowEqualityComparer.rol(obj.Association, 7);
		}

		// Token: 0x06001E83 RID: 7811 RVA: 0x0005E020 File Offset: 0x0005C220
		public bool Equals(RawMethodImplRow x, RawMethodImplRow y)
		{
			return x.Class == y.Class && x.MethodBody == y.MethodBody && x.MethodDeclaration == y.MethodDeclaration;
		}

		// Token: 0x06001E84 RID: 7812 RVA: 0x0005E04E File Offset: 0x0005C24E
		public int GetHashCode(RawMethodImplRow obj)
		{
			return (int)(obj.Class + (uint)RawRowEqualityComparer.rol(obj.MethodBody, 3) + (uint)RawRowEqualityComparer.rol(obj.MethodDeclaration, 7));
		}

		// Token: 0x06001E85 RID: 7813 RVA: 0x0005E070 File Offset: 0x0005C270
		public bool Equals(RawModuleRefRow x, RawModuleRefRow y)
		{
			return x.Name == y.Name;
		}

		// Token: 0x06001E86 RID: 7814 RVA: 0x0005E080 File Offset: 0x0005C280
		public int GetHashCode(RawModuleRefRow obj)
		{
			return (int)obj.Name;
		}

		// Token: 0x06001E87 RID: 7815 RVA: 0x0005E088 File Offset: 0x0005C288
		public bool Equals(RawTypeSpecRow x, RawTypeSpecRow y)
		{
			return x.Signature == y.Signature;
		}

		// Token: 0x06001E88 RID: 7816 RVA: 0x0005E098 File Offset: 0x0005C298
		public int GetHashCode(RawTypeSpecRow obj)
		{
			return (int)obj.Signature;
		}

		// Token: 0x06001E89 RID: 7817 RVA: 0x0005E0A0 File Offset: 0x0005C2A0
		public bool Equals(RawImplMapRow x, RawImplMapRow y)
		{
			return x.MappingFlags == y.MappingFlags && x.MemberForwarded == y.MemberForwarded && x.ImportName == y.ImportName && x.ImportScope == y.ImportScope;
		}

		// Token: 0x06001E8A RID: 7818 RVA: 0x0005E0DC File Offset: 0x0005C2DC
		public int GetHashCode(RawImplMapRow obj)
		{
			return (int)obj.MappingFlags + RawRowEqualityComparer.rol(obj.MemberForwarded, 3) + RawRowEqualityComparer.rol(obj.ImportName, 7) + RawRowEqualityComparer.rol(obj.ImportScope, 11);
		}

		// Token: 0x06001E8B RID: 7819 RVA: 0x0005E10C File Offset: 0x0005C30C
		public bool Equals(RawFieldRVARow x, RawFieldRVARow y)
		{
			return x.RVA == y.RVA && x.Field == y.Field;
		}

		// Token: 0x06001E8C RID: 7820 RVA: 0x0005E12C File Offset: 0x0005C32C
		public int GetHashCode(RawFieldRVARow obj)
		{
			return (int)(obj.RVA + (uint)RawRowEqualityComparer.rol(obj.Field, 3));
		}

		// Token: 0x06001E8D RID: 7821 RVA: 0x0005E141 File Offset: 0x0005C341
		public bool Equals(RawENCLogRow x, RawENCLogRow y)
		{
			return x.Token == y.Token && x.FuncCode == y.FuncCode;
		}

		// Token: 0x06001E8E RID: 7822 RVA: 0x0005E161 File Offset: 0x0005C361
		public int GetHashCode(RawENCLogRow obj)
		{
			return (int)(obj.Token + (uint)RawRowEqualityComparer.rol(obj.FuncCode, 3));
		}

		// Token: 0x06001E8F RID: 7823 RVA: 0x0005E176 File Offset: 0x0005C376
		public bool Equals(RawENCMapRow x, RawENCMapRow y)
		{
			return x.Token == y.Token;
		}

		// Token: 0x06001E90 RID: 7824 RVA: 0x0005E186 File Offset: 0x0005C386
		public int GetHashCode(RawENCMapRow obj)
		{
			return (int)obj.Token;
		}

		// Token: 0x06001E91 RID: 7825 RVA: 0x0005E190 File Offset: 0x0005C390
		public bool Equals(RawAssemblyRow x, RawAssemblyRow y)
		{
			return x.HashAlgId == y.HashAlgId && x.MajorVersion == y.MajorVersion && x.MinorVersion == y.MinorVersion && x.BuildNumber == y.BuildNumber && x.RevisionNumber == y.RevisionNumber && x.Flags == y.Flags && x.PublicKey == y.PublicKey && x.Name == y.Name && x.Locale == y.Locale;
		}

		// Token: 0x06001E92 RID: 7826 RVA: 0x0005E220 File Offset: 0x0005C420
		public int GetHashCode(RawAssemblyRow obj)
		{
			return (int)(obj.HashAlgId + (uint)RawRowEqualityComparer.rol((uint)obj.MajorVersion, 3) + (uint)RawRowEqualityComparer.rol((uint)obj.MinorVersion, 7) + (uint)RawRowEqualityComparer.rol((uint)obj.BuildNumber, 11) + (uint)RawRowEqualityComparer.rol((uint)obj.RevisionNumber, 15) + (uint)RawRowEqualityComparer.rol(obj.Flags, 19) + (uint)RawRowEqualityComparer.rol(obj.PublicKey, 23) + (uint)RawRowEqualityComparer.rol(obj.Name, 27) + (uint)RawRowEqualityComparer.rol(obj.Locale, 31));
		}

		// Token: 0x06001E93 RID: 7827 RVA: 0x0005E2A1 File Offset: 0x0005C4A1
		public bool Equals(RawAssemblyProcessorRow x, RawAssemblyProcessorRow y)
		{
			return x.Processor == y.Processor;
		}

		// Token: 0x06001E94 RID: 7828 RVA: 0x0005E2B1 File Offset: 0x0005C4B1
		public int GetHashCode(RawAssemblyProcessorRow obj)
		{
			return (int)obj.Processor;
		}

		// Token: 0x06001E95 RID: 7829 RVA: 0x0005E2B9 File Offset: 0x0005C4B9
		public bool Equals(RawAssemblyOSRow x, RawAssemblyOSRow y)
		{
			return x.OSPlatformId == y.OSPlatformId && x.OSMajorVersion == y.OSMajorVersion && x.OSMinorVersion == y.OSMinorVersion;
		}

		// Token: 0x06001E96 RID: 7830 RVA: 0x0005E2E7 File Offset: 0x0005C4E7
		public int GetHashCode(RawAssemblyOSRow obj)
		{
			return (int)(obj.OSPlatformId + (uint)RawRowEqualityComparer.rol(obj.OSMajorVersion, 3) + (uint)RawRowEqualityComparer.rol(obj.OSMinorVersion, 7));
		}

		// Token: 0x06001E97 RID: 7831 RVA: 0x0005E30C File Offset: 0x0005C50C
		public bool Equals(RawAssemblyRefRow x, RawAssemblyRefRow y)
		{
			return x.MajorVersion == y.MajorVersion && x.MinorVersion == y.MinorVersion && x.BuildNumber == y.BuildNumber && x.RevisionNumber == y.RevisionNumber && x.Flags == y.Flags && x.PublicKeyOrToken == y.PublicKeyOrToken && x.Name == y.Name && x.Locale == y.Locale && x.HashValue == y.HashValue;
		}

		// Token: 0x06001E98 RID: 7832 RVA: 0x0005E39C File Offset: 0x0005C59C
		public int GetHashCode(RawAssemblyRefRow obj)
		{
			return (int)obj.MajorVersion + RawRowEqualityComparer.rol((uint)obj.MinorVersion, 3) + RawRowEqualityComparer.rol((uint)obj.BuildNumber, 7) + RawRowEqualityComparer.rol((uint)obj.RevisionNumber, 11) + RawRowEqualityComparer.rol(obj.Flags, 15) + RawRowEqualityComparer.rol(obj.PublicKeyOrToken, 19) + RawRowEqualityComparer.rol(obj.Name, 23) + RawRowEqualityComparer.rol(obj.Locale, 27) + RawRowEqualityComparer.rol(obj.HashValue, 31);
		}

		// Token: 0x06001E99 RID: 7833 RVA: 0x0005E41D File Offset: 0x0005C61D
		public bool Equals(RawAssemblyRefProcessorRow x, RawAssemblyRefProcessorRow y)
		{
			return x.Processor == y.Processor && x.AssemblyRef == y.AssemblyRef;
		}

		// Token: 0x06001E9A RID: 7834 RVA: 0x0005E43D File Offset: 0x0005C63D
		public int GetHashCode(RawAssemblyRefProcessorRow obj)
		{
			return (int)(obj.Processor + (uint)RawRowEqualityComparer.rol(obj.AssemblyRef, 3));
		}

		// Token: 0x06001E9B RID: 7835 RVA: 0x0005E452 File Offset: 0x0005C652
		public bool Equals(RawAssemblyRefOSRow x, RawAssemblyRefOSRow y)
		{
			return x.OSPlatformId == y.OSPlatformId && x.OSMajorVersion == y.OSMajorVersion && x.OSMinorVersion == y.OSMinorVersion && x.AssemblyRef == y.AssemblyRef;
		}

		// Token: 0x06001E9C RID: 7836 RVA: 0x0005E48E File Offset: 0x0005C68E
		public int GetHashCode(RawAssemblyRefOSRow obj)
		{
			return (int)(obj.OSPlatformId + (uint)RawRowEqualityComparer.rol(obj.OSMajorVersion, 3) + (uint)RawRowEqualityComparer.rol(obj.OSMinorVersion, 7) + (uint)RawRowEqualityComparer.rol(obj.AssemblyRef, 11));
		}

		// Token: 0x06001E9D RID: 7837 RVA: 0x0005E4BE File Offset: 0x0005C6BE
		public bool Equals(RawFileRow x, RawFileRow y)
		{
			return x.Flags == y.Flags && x.Name == y.Name && x.HashValue == y.HashValue;
		}

		// Token: 0x06001E9E RID: 7838 RVA: 0x0005E4EC File Offset: 0x0005C6EC
		public int GetHashCode(RawFileRow obj)
		{
			return (int)(obj.Flags + (uint)RawRowEqualityComparer.rol(obj.Name, 3) + (uint)RawRowEqualityComparer.rol(obj.HashValue, 7));
		}

		// Token: 0x06001E9F RID: 7839 RVA: 0x0005E510 File Offset: 0x0005C710
		public bool Equals(RawExportedTypeRow x, RawExportedTypeRow y)
		{
			return x.Flags == y.Flags && x.TypeDefId == y.TypeDefId && x.TypeName == y.TypeName && x.TypeNamespace == y.TypeNamespace && x.Implementation == y.Implementation;
		}

		// Token: 0x06001EA0 RID: 7840 RVA: 0x0005E565 File Offset: 0x0005C765
		public int GetHashCode(RawExportedTypeRow obj)
		{
			return (int)(obj.Flags + (uint)RawRowEqualityComparer.rol(obj.TypeDefId, 3) + (uint)RawRowEqualityComparer.rol(obj.TypeName, 7) + (uint)RawRowEqualityComparer.rol(obj.TypeNamespace, 11) + (uint)RawRowEqualityComparer.rol(obj.Implementation, 15));
		}

		// Token: 0x06001EA1 RID: 7841 RVA: 0x0005E5A3 File Offset: 0x0005C7A3
		public bool Equals(RawManifestResourceRow x, RawManifestResourceRow y)
		{
			return x.Offset == y.Offset && x.Flags == y.Flags && x.Name == y.Name && x.Implementation == y.Implementation;
		}

		// Token: 0x06001EA2 RID: 7842 RVA: 0x0005E5DF File Offset: 0x0005C7DF
		public int GetHashCode(RawManifestResourceRow obj)
		{
			return (int)(obj.Offset + (uint)RawRowEqualityComparer.rol(obj.Flags, 3) + (uint)RawRowEqualityComparer.rol(obj.Name, 7) + (uint)RawRowEqualityComparer.rol(obj.Implementation, 11));
		}

		// Token: 0x06001EA3 RID: 7843 RVA: 0x0005E60F File Offset: 0x0005C80F
		public bool Equals(RawNestedClassRow x, RawNestedClassRow y)
		{
			return x.NestedClass == y.NestedClass && x.EnclosingClass == y.EnclosingClass;
		}

		// Token: 0x06001EA4 RID: 7844 RVA: 0x0005E62F File Offset: 0x0005C82F
		public int GetHashCode(RawNestedClassRow obj)
		{
			return (int)(obj.NestedClass + (uint)RawRowEqualityComparer.rol(obj.EnclosingClass, 3));
		}

		// Token: 0x06001EA5 RID: 7845 RVA: 0x0005E644 File Offset: 0x0005C844
		public bool Equals(RawGenericParamRow x, RawGenericParamRow y)
		{
			return x.Number == y.Number && x.Flags == y.Flags && x.Owner == y.Owner && x.Name == y.Name && x.Kind == y.Kind;
		}

		// Token: 0x06001EA6 RID: 7846 RVA: 0x0005E699 File Offset: 0x0005C899
		public int GetHashCode(RawGenericParamRow obj)
		{
			return (int)obj.Number + RawRowEqualityComparer.rol((uint)obj.Flags, 3) + RawRowEqualityComparer.rol(obj.Owner, 7) + RawRowEqualityComparer.rol(obj.Name, 11) + RawRowEqualityComparer.rol(obj.Kind, 15);
		}

		// Token: 0x06001EA7 RID: 7847 RVA: 0x0005E6D7 File Offset: 0x0005C8D7
		public bool Equals(RawMethodSpecRow x, RawMethodSpecRow y)
		{
			return x.Method == y.Method && x.Instantiation == y.Instantiation;
		}

		// Token: 0x06001EA8 RID: 7848 RVA: 0x0005E6F7 File Offset: 0x0005C8F7
		public int GetHashCode(RawMethodSpecRow obj)
		{
			return (int)(obj.Method + (uint)RawRowEqualityComparer.rol(obj.Instantiation, 3));
		}

		// Token: 0x06001EA9 RID: 7849 RVA: 0x0005E70C File Offset: 0x0005C90C
		public bool Equals(RawGenericParamConstraintRow x, RawGenericParamConstraintRow y)
		{
			return x.Owner == y.Owner && x.Constraint == y.Constraint;
		}

		// Token: 0x06001EAA RID: 7850 RVA: 0x0005E72C File Offset: 0x0005C92C
		public int GetHashCode(RawGenericParamConstraintRow obj)
		{
			return (int)(obj.Owner + (uint)RawRowEqualityComparer.rol(obj.Constraint, 3));
		}

		// Token: 0x06001EAB RID: 7851 RVA: 0x0005E741 File Offset: 0x0005C941
		public bool Equals(RawDocumentRow x, RawDocumentRow y)
		{
			return x.Name == y.Name && x.HashAlgorithm == y.HashAlgorithm && x.Hash == y.Hash && x.Language == y.Language;
		}

		// Token: 0x06001EAC RID: 7852 RVA: 0x0005E77D File Offset: 0x0005C97D
		public int GetHashCode(RawDocumentRow obj)
		{
			return (int)(obj.Name + (uint)RawRowEqualityComparer.rol(obj.HashAlgorithm, 3) + (uint)RawRowEqualityComparer.rol(obj.Hash, 7) + (uint)RawRowEqualityComparer.rol(obj.Language, 11));
		}

		// Token: 0x06001EAD RID: 7853 RVA: 0x0005E7AD File Offset: 0x0005C9AD
		public bool Equals(RawMethodDebugInformationRow x, RawMethodDebugInformationRow y)
		{
			return x.Document == y.Document && x.SequencePoints == y.SequencePoints;
		}

		// Token: 0x06001EAE RID: 7854 RVA: 0x0005E7CD File Offset: 0x0005C9CD
		public int GetHashCode(RawMethodDebugInformationRow obj)
		{
			return (int)(obj.Document + (uint)RawRowEqualityComparer.rol(obj.SequencePoints, 3));
		}

		// Token: 0x06001EAF RID: 7855 RVA: 0x0005E7E4 File Offset: 0x0005C9E4
		public bool Equals(RawLocalScopeRow x, RawLocalScopeRow y)
		{
			return x.Method == y.Method && x.ImportScope == y.ImportScope && x.VariableList == y.VariableList && x.ConstantList == y.ConstantList && x.StartOffset == y.StartOffset && x.Length == y.Length;
		}

		// Token: 0x06001EB0 RID: 7856 RVA: 0x0005E848 File Offset: 0x0005CA48
		public int GetHashCode(RawLocalScopeRow obj)
		{
			return (int)(obj.Method + (uint)RawRowEqualityComparer.rol(obj.ImportScope, 3) + (uint)RawRowEqualityComparer.rol(obj.VariableList, 7) + (uint)RawRowEqualityComparer.rol(obj.ConstantList, 11) + (uint)RawRowEqualityComparer.rol(obj.StartOffset, 15) + (uint)RawRowEqualityComparer.rol(obj.Length, 19));
		}

		// Token: 0x06001EB1 RID: 7857 RVA: 0x0005E89F File Offset: 0x0005CA9F
		public bool Equals(RawLocalVariableRow x, RawLocalVariableRow y)
		{
			return x.Attributes == y.Attributes && x.Index == y.Index && x.Name == y.Name;
		}

		// Token: 0x06001EB2 RID: 7858 RVA: 0x0005E8CD File Offset: 0x0005CACD
		public int GetHashCode(RawLocalVariableRow obj)
		{
			return (int)obj.Attributes + RawRowEqualityComparer.rol((uint)obj.Index, 3) + RawRowEqualityComparer.rol(obj.Name, 7);
		}

		// Token: 0x06001EB3 RID: 7859 RVA: 0x0005E8EF File Offset: 0x0005CAEF
		public bool Equals(RawLocalConstantRow x, RawLocalConstantRow y)
		{
			return x.Name == y.Name && x.Signature == y.Signature;
		}

		// Token: 0x06001EB4 RID: 7860 RVA: 0x0005E90F File Offset: 0x0005CB0F
		public int GetHashCode(RawLocalConstantRow obj)
		{
			return (int)(obj.Name + (uint)RawRowEqualityComparer.rol(obj.Signature, 3));
		}

		// Token: 0x06001EB5 RID: 7861 RVA: 0x0005E924 File Offset: 0x0005CB24
		public bool Equals(RawImportScopeRow x, RawImportScopeRow y)
		{
			return x.Parent == y.Parent && x.Imports == y.Imports;
		}

		// Token: 0x06001EB6 RID: 7862 RVA: 0x0005E944 File Offset: 0x0005CB44
		public int GetHashCode(RawImportScopeRow obj)
		{
			return (int)(obj.Parent + (uint)RawRowEqualityComparer.rol(obj.Imports, 3));
		}

		// Token: 0x06001EB7 RID: 7863 RVA: 0x0005E959 File Offset: 0x0005CB59
		public bool Equals(RawStateMachineMethodRow x, RawStateMachineMethodRow y)
		{
			return x.MoveNextMethod == y.MoveNextMethod && x.KickoffMethod == y.KickoffMethod;
		}

		// Token: 0x06001EB8 RID: 7864 RVA: 0x0005E979 File Offset: 0x0005CB79
		public int GetHashCode(RawStateMachineMethodRow obj)
		{
			return (int)(obj.MoveNextMethod + (uint)RawRowEqualityComparer.rol(obj.KickoffMethod, 3));
		}

		// Token: 0x06001EB9 RID: 7865 RVA: 0x0005E98E File Offset: 0x0005CB8E
		public bool Equals(RawCustomDebugInformationRow x, RawCustomDebugInformationRow y)
		{
			return x.Parent == y.Parent && x.Kind == y.Kind && x.Value == y.Value;
		}

		// Token: 0x06001EBA RID: 7866 RVA: 0x0005E9BC File Offset: 0x0005CBBC
		public int GetHashCode(RawCustomDebugInformationRow obj)
		{
			return (int)(obj.Parent + (uint)RawRowEqualityComparer.rol(obj.Kind, 3) + (uint)RawRowEqualityComparer.rol(obj.Value, 7));
		}

		// Token: 0x04000BEE RID: 3054
		public static readonly RawRowEqualityComparer Instance = new RawRowEqualityComparer();
	}
}
