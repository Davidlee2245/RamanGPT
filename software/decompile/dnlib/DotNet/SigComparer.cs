using System;
using System.Collections.Generic;
using System.Reflection;

namespace dnlib.DotNet
{
	// Token: 0x02000122 RID: 290
	public struct SigComparer
	{
		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x06000EB2 RID: 3762 RVA: 0x00024ADD File Offset: 0x00022CDD
		private bool DontCompareTypeScope
		{
			get
			{
				return (this.options & SigComparerOptions.DontCompareTypeScope) > (SigComparerOptions)0U;
			}
		}

		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x06000EB3 RID: 3763 RVA: 0x00024AEA File Offset: 0x00022CEA
		private bool CompareMethodFieldDeclaringType
		{
			get
			{
				return (this.options & SigComparerOptions.CompareMethodFieldDeclaringType) > (SigComparerOptions)0U;
			}
		}

		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x06000EB4 RID: 3764 RVA: 0x00024AF7 File Offset: 0x00022CF7
		private bool ComparePropertyDeclaringType
		{
			get
			{
				return (this.options & SigComparerOptions.ComparePropertyDeclaringType) > (SigComparerOptions)0U;
			}
		}

		// Token: 0x1700050B RID: 1291
		// (get) Token: 0x06000EB5 RID: 3765 RVA: 0x00024B04 File Offset: 0x00022D04
		private bool CompareEventDeclaringType
		{
			get
			{
				return (this.options & SigComparerOptions.CompareEventDeclaringType) > (SigComparerOptions)0U;
			}
		}

		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x06000EB6 RID: 3766 RVA: 0x00024B11 File Offset: 0x00022D11
		private bool CompareSentinelParams
		{
			get
			{
				return (this.options & SigComparerOptions.CompareSentinelParams) > (SigComparerOptions)0U;
			}
		}

		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x06000EB7 RID: 3767 RVA: 0x00024B1F File Offset: 0x00022D1F
		private bool CompareAssemblyPublicKeyToken
		{
			get
			{
				return (this.options & SigComparerOptions.CompareAssemblyPublicKeyToken) > (SigComparerOptions)0U;
			}
		}

		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x06000EB8 RID: 3768 RVA: 0x00024B2D File Offset: 0x00022D2D
		private bool CompareAssemblyVersion
		{
			get
			{
				return (this.options & SigComparerOptions.CompareAssemblyVersion) > (SigComparerOptions)0U;
			}
		}

		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x06000EB9 RID: 3769 RVA: 0x00024B3B File Offset: 0x00022D3B
		private bool CompareAssemblyLocale
		{
			get
			{
				return (this.options & SigComparerOptions.CompareAssemblyLocale) > (SigComparerOptions)0U;
			}
		}

		// Token: 0x17000510 RID: 1296
		// (get) Token: 0x06000EBA RID: 3770 RVA: 0x00024B4C File Offset: 0x00022D4C
		private bool TypeRefCanReferenceGlobalType
		{
			get
			{
				return (this.options & SigComparerOptions.TypeRefCanReferenceGlobalType) > (SigComparerOptions)0U;
			}
		}

		// Token: 0x17000511 RID: 1297
		// (get) Token: 0x06000EBB RID: 3771 RVA: 0x00024B5D File Offset: 0x00022D5D
		private bool DontCompareReturnType
		{
			get
			{
				return (this.options & SigComparerOptions.DontCompareReturnType) > (SigComparerOptions)0U;
			}
		}

		// Token: 0x17000512 RID: 1298
		// (get) Token: 0x06000EBC RID: 3772 RVA: 0x00024B6E File Offset: 0x00022D6E
		private bool SubstituteGenericParameters
		{
			get
			{
				return (this.options & (SigComparerOptions)1024U) > (SigComparerOptions)0U;
			}
		}

		// Token: 0x17000513 RID: 1299
		// (get) Token: 0x06000EBD RID: 3773 RVA: 0x00024B7F File Offset: 0x00022D7F
		private bool CaseInsensitiveTypeNamespaces
		{
			get
			{
				return (this.options & SigComparerOptions.CaseInsensitiveTypeNamespaces) > (SigComparerOptions)0U;
			}
		}

		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x06000EBE RID: 3774 RVA: 0x00024B90 File Offset: 0x00022D90
		private bool CaseInsensitiveTypeNames
		{
			get
			{
				return (this.options & SigComparerOptions.CaseInsensitiveTypeNames) > (SigComparerOptions)0U;
			}
		}

		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x06000EBF RID: 3775 RVA: 0x00024BA1 File Offset: 0x00022DA1
		private bool CaseInsensitiveMethodFieldNames
		{
			get
			{
				return (this.options & SigComparerOptions.CaseInsensitiveMethodFieldNames) > (SigComparerOptions)0U;
			}
		}

		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x06000EC0 RID: 3776 RVA: 0x00024BB2 File Offset: 0x00022DB2
		private bool CaseInsensitivePropertyNames
		{
			get
			{
				return (this.options & SigComparerOptions.CaseInsensitivePropertyNames) > (SigComparerOptions)0U;
			}
		}

		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x06000EC1 RID: 3777 RVA: 0x00024BC3 File Offset: 0x00022DC3
		private bool CaseInsensitiveEventNames
		{
			get
			{
				return (this.options & SigComparerOptions.CaseInsensitiveEventNames) > (SigComparerOptions)0U;
			}
		}

		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x06000EC2 RID: 3778 RVA: 0x00024BD4 File Offset: 0x00022DD4
		private bool PrivateScopeFieldIsComparable
		{
			get
			{
				return (this.options & SigComparerOptions.PrivateScopeFieldIsComparable) > (SigComparerOptions)0U;
			}
		}

		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x06000EC3 RID: 3779 RVA: 0x00024BE5 File Offset: 0x00022DE5
		private bool PrivateScopeMethodIsComparable
		{
			get
			{
				return (this.options & SigComparerOptions.PrivateScopeMethodIsComparable) > (SigComparerOptions)0U;
			}
		}

		// Token: 0x1700051A RID: 1306
		// (get) Token: 0x06000EC4 RID: 3780 RVA: 0x00024BF6 File Offset: 0x00022DF6
		private bool RawSignatureCompare
		{
			get
			{
				return (this.options & SigComparerOptions.RawSignatureCompare) > (SigComparerOptions)0U;
			}
		}

		// Token: 0x1700051B RID: 1307
		// (get) Token: 0x06000EC5 RID: 3781 RVA: 0x00024C07 File Offset: 0x00022E07
		private bool IgnoreModifiers
		{
			get
			{
				return (this.options & SigComparerOptions.IgnoreModifiers) > (SigComparerOptions)0U;
			}
		}

		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x06000EC6 RID: 3782 RVA: 0x00024C18 File Offset: 0x00022E18
		private bool MscorlibIsNotSpecial
		{
			get
			{
				return (this.options & SigComparerOptions.MscorlibIsNotSpecial) > (SigComparerOptions)0U;
			}
		}

		// Token: 0x1700051D RID: 1309
		// (get) Token: 0x06000EC7 RID: 3783 RVA: 0x00024C29 File Offset: 0x00022E29
		private bool DontProjectWinMDRefs
		{
			get
			{
				return (this.options & SigComparerOptions.DontProjectWinMDRefs) > (SigComparerOptions)0U;
			}
		}

		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x06000EC8 RID: 3784 RVA: 0x00024C3A File Offset: 0x00022E3A
		private bool DontCheckTypeEquivalence
		{
			get
			{
				return (this.options & SigComparerOptions.DontCheckTypeEquivalence) > (SigComparerOptions)0U;
			}
		}

		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x06000EC9 RID: 3785 RVA: 0x00024C4B File Offset: 0x00022E4B
		private bool IgnoreMultiDimensionalArrayLowerBoundsAndSizes
		{
			get
			{
				return (this.options & SigComparerOptions.IgnoreMultiDimensionalArrayLowerBoundsAndSizes) > (SigComparerOptions)0U;
			}
		}

		// Token: 0x06000ECA RID: 3786 RVA: 0x00024C5C File Offset: 0x00022E5C
		public SigComparer(SigComparerOptions options)
		{
			this = new SigComparer(options, null);
		}

		// Token: 0x06000ECB RID: 3787 RVA: 0x00024C66 File Offset: 0x00022E66
		public SigComparer(SigComparerOptions options, ModuleDef sourceModule)
		{
			this.recursionCounter = default(RecursionCounter);
			this.options = options;
			this.genericArguments = null;
			this.sourceModule = sourceModule;
		}

		// Token: 0x06000ECC RID: 3788 RVA: 0x00024C89 File Offset: 0x00022E89
		private int GetHashCode_FnPtr_SystemIntPtr()
		{
			return this.GetHashCode_TypeNamespace("System") + this.GetHashCode_TypeName("IntPtr");
		}

		// Token: 0x06000ECD RID: 3789 RVA: 0x00024CA2 File Offset: 0x00022EA2
		private bool Equals_Names(bool caseInsensitive, UTF8String a, UTF8String b)
		{
			if (caseInsensitive)
			{
				return UTF8String.ToSystemStringOrEmpty(a).Equals(UTF8String.ToSystemStringOrEmpty(b), StringComparison.OrdinalIgnoreCase);
			}
			return UTF8String.Equals(a, b);
		}

		// Token: 0x06000ECE RID: 3790 RVA: 0x00024CC1 File Offset: 0x00022EC1
		private bool Equals_Names(bool caseInsensitive, string a, string b)
		{
			if (caseInsensitive)
			{
				return (a ?? string.Empty).Equals(b ?? string.Empty, StringComparison.OrdinalIgnoreCase);
			}
			return (a ?? string.Empty) == (b ?? string.Empty);
		}

		// Token: 0x06000ECF RID: 3791 RVA: 0x00024CFA File Offset: 0x00022EFA
		private int GetHashCode_Name(bool caseInsensitive, string a)
		{
			if (caseInsensitive)
			{
				return (a ?? string.Empty).ToUpperInvariant().GetHashCode();
			}
			return (a ?? string.Empty).GetHashCode();
		}

		// Token: 0x06000ED0 RID: 3792 RVA: 0x00024D23 File Offset: 0x00022F23
		private bool Equals_TypeNamespaces(UTF8String a, UTF8String b)
		{
			return this.Equals_Names(this.CaseInsensitiveTypeNamespaces, a, b);
		}

		// Token: 0x06000ED1 RID: 3793 RVA: 0x00024D33 File Offset: 0x00022F33
		private bool Equals_TypeNamespaces(UTF8String a, string b)
		{
			return this.Equals_Names(this.CaseInsensitiveTypeNamespaces, UTF8String.ToSystemStringOrEmpty(a), b);
		}

		// Token: 0x06000ED2 RID: 3794 RVA: 0x00024D48 File Offset: 0x00022F48
		private int GetHashCode_TypeNamespace(UTF8String a)
		{
			return this.GetHashCode_Name(this.CaseInsensitiveTypeNamespaces, UTF8String.ToSystemStringOrEmpty(a));
		}

		// Token: 0x06000ED3 RID: 3795 RVA: 0x00024D5C File Offset: 0x00022F5C
		private int GetHashCode_TypeNamespace(string a)
		{
			return this.GetHashCode_Name(this.CaseInsensitiveTypeNamespaces, a);
		}

		// Token: 0x06000ED4 RID: 3796 RVA: 0x00024D6B File Offset: 0x00022F6B
		private bool Equals_TypeNames(UTF8String a, UTF8String b)
		{
			return this.Equals_Names(this.CaseInsensitiveTypeNames, a, b);
		}

		// Token: 0x06000ED5 RID: 3797 RVA: 0x00024D7B File Offset: 0x00022F7B
		private bool Equals_TypeNames(UTF8String a, string b)
		{
			return this.Equals_Names(this.CaseInsensitiveTypeNames, UTF8String.ToSystemStringOrEmpty(a), b);
		}

		// Token: 0x06000ED6 RID: 3798 RVA: 0x00024D90 File Offset: 0x00022F90
		private int GetHashCode_TypeName(UTF8String a)
		{
			return this.GetHashCode_Name(this.CaseInsensitiveTypeNames, UTF8String.ToSystemStringOrEmpty(a));
		}

		// Token: 0x06000ED7 RID: 3799 RVA: 0x00024DA4 File Offset: 0x00022FA4
		private int GetHashCode_TypeName(string a)
		{
			return this.GetHashCode_Name(this.CaseInsensitiveTypeNames, a);
		}

		// Token: 0x06000ED8 RID: 3800 RVA: 0x00024DB3 File Offset: 0x00022FB3
		private bool Equals_MethodFieldNames(UTF8String a, UTF8String b)
		{
			return this.Equals_Names(this.CaseInsensitiveMethodFieldNames, a, b);
		}

		// Token: 0x06000ED9 RID: 3801 RVA: 0x00024DC3 File Offset: 0x00022FC3
		private bool Equals_MethodFieldNames(UTF8String a, string b)
		{
			return this.Equals_Names(this.CaseInsensitiveMethodFieldNames, UTF8String.ToSystemStringOrEmpty(a), b);
		}

		// Token: 0x06000EDA RID: 3802 RVA: 0x00024DD8 File Offset: 0x00022FD8
		private int GetHashCode_MethodFieldName(UTF8String a)
		{
			return this.GetHashCode_Name(this.CaseInsensitiveMethodFieldNames, UTF8String.ToSystemStringOrEmpty(a));
		}

		// Token: 0x06000EDB RID: 3803 RVA: 0x00024DEC File Offset: 0x00022FEC
		private int GetHashCode_MethodFieldName(string a)
		{
			return this.GetHashCode_Name(this.CaseInsensitiveMethodFieldNames, a);
		}

		// Token: 0x06000EDC RID: 3804 RVA: 0x00024DFB File Offset: 0x00022FFB
		private bool Equals_PropertyNames(UTF8String a, UTF8String b)
		{
			return this.Equals_Names(this.CaseInsensitivePropertyNames, a, b);
		}

		// Token: 0x06000EDD RID: 3805 RVA: 0x00024E0B File Offset: 0x0002300B
		private bool Equals_PropertyNames(UTF8String a, string b)
		{
			return this.Equals_Names(this.CaseInsensitivePropertyNames, UTF8String.ToSystemStringOrEmpty(a), b);
		}

		// Token: 0x06000EDE RID: 3806 RVA: 0x00024E20 File Offset: 0x00023020
		private int GetHashCode_PropertyName(UTF8String a)
		{
			return this.GetHashCode_Name(this.CaseInsensitivePropertyNames, UTF8String.ToSystemStringOrEmpty(a));
		}

		// Token: 0x06000EDF RID: 3807 RVA: 0x00024E34 File Offset: 0x00023034
		private int GetHashCode_PropertyName(string a)
		{
			return this.GetHashCode_Name(this.CaseInsensitivePropertyNames, a);
		}

		// Token: 0x06000EE0 RID: 3808 RVA: 0x00024E43 File Offset: 0x00023043
		private bool Equals_EventNames(UTF8String a, UTF8String b)
		{
			return this.Equals_Names(this.CaseInsensitiveEventNames, a, b);
		}

		// Token: 0x06000EE1 RID: 3809 RVA: 0x00024E53 File Offset: 0x00023053
		private bool Equals_EventNames(UTF8String a, string b)
		{
			return this.Equals_Names(this.CaseInsensitiveEventNames, UTF8String.ToSystemStringOrEmpty(a), b);
		}

		// Token: 0x06000EE2 RID: 3810 RVA: 0x00024E68 File Offset: 0x00023068
		private int GetHashCode_EventName(UTF8String a)
		{
			return this.GetHashCode_Name(this.CaseInsensitiveEventNames, UTF8String.ToSystemStringOrEmpty(a));
		}

		// Token: 0x06000EE3 RID: 3811 RVA: 0x00024E7C File Offset: 0x0002307C
		private int GetHashCode_EventName(string a)
		{
			return this.GetHashCode_Name(this.CaseInsensitiveEventNames, a);
		}

		// Token: 0x06000EE4 RID: 3812 RVA: 0x00024E8B File Offset: 0x0002308B
		private SigComparerOptions ClearOptions(SigComparerOptions flags)
		{
			SigComparerOptions result = this.options;
			this.options &= ~flags;
			return result;
		}

		// Token: 0x06000EE5 RID: 3813 RVA: 0x00024EA2 File Offset: 0x000230A2
		private SigComparerOptions SetOptions(SigComparerOptions flags)
		{
			SigComparerOptions result = this.options;
			this.options |= flags;
			return result;
		}

		// Token: 0x06000EE6 RID: 3814 RVA: 0x00024EB8 File Offset: 0x000230B8
		private void RestoreOptions(SigComparerOptions oldFlags)
		{
			this.options = oldFlags;
		}

		// Token: 0x06000EE7 RID: 3815 RVA: 0x00024EC1 File Offset: 0x000230C1
		private void InitializeGenericArguments()
		{
			if (this.genericArguments == null)
			{
				this.genericArguments = new GenericArguments();
			}
		}

		// Token: 0x06000EE8 RID: 3816 RVA: 0x00024ED8 File Offset: 0x000230D8
		private static GenericInstSig GetGenericInstanceType(IMemberRefParent parent)
		{
			TypeSpec typeSpec = parent as TypeSpec;
			if (typeSpec == null)
			{
				return null;
			}
			return typeSpec.TypeSig.RemoveModifiers() as GenericInstSig;
		}

		// Token: 0x06000EE9 RID: 3817 RVA: 0x00024F04 File Offset: 0x00023104
		private bool Equals(IAssembly aAsm, IAssembly bAsm, TypeRef b)
		{
			if (this.Equals(aAsm, bAsm))
			{
				return true;
			}
			TypeDef typeDef = b.Resolve(this.sourceModule);
			return typeDef != null && this.Equals(aAsm, typeDef.Module.Assembly);
		}

		// Token: 0x06000EEA RID: 3818 RVA: 0x00024F44 File Offset: 0x00023144
		private bool Equals(IAssembly aAsm, IAssembly bAsm, ExportedType b)
		{
			if (this.Equals(aAsm, bAsm))
			{
				return true;
			}
			TypeDef typeDef = b.Resolve();
			return typeDef != null && this.Equals(aAsm, typeDef.Module.Assembly);
		}

		// Token: 0x06000EEB RID: 3819 RVA: 0x00024F7C File Offset: 0x0002317C
		private bool Equals(IAssembly aAsm, TypeRef a, IAssembly bAsm, TypeRef b)
		{
			if (this.Equals(aAsm, bAsm))
			{
				return true;
			}
			TypeDef typeDef = a.Resolve(this.sourceModule);
			TypeDef typeDef2 = b.Resolve(this.sourceModule);
			return typeDef != null && typeDef2 != null && this.Equals(typeDef.Module.Assembly, typeDef2.Module.Assembly);
		}

		// Token: 0x06000EEC RID: 3820 RVA: 0x00024FD4 File Offset: 0x000231D4
		private bool Equals(IAssembly aAsm, ExportedType a, IAssembly bAsm, ExportedType b)
		{
			if (this.Equals(aAsm, bAsm))
			{
				return true;
			}
			TypeDef typeDef = a.Resolve();
			TypeDef typeDef2 = b.Resolve();
			return typeDef != null && typeDef2 != null && this.Equals(typeDef.Module.Assembly, typeDef2.Module.Assembly);
		}

		// Token: 0x06000EED RID: 3821 RVA: 0x00025020 File Offset: 0x00023220
		private bool Equals(IAssembly aAsm, TypeRef a, IAssembly bAsm, ExportedType b)
		{
			if (this.Equals(aAsm, bAsm))
			{
				return true;
			}
			TypeDef typeDef = a.Resolve(this.sourceModule);
			TypeDef typeDef2 = b.Resolve();
			return typeDef != null && typeDef2 != null && this.Equals(typeDef.Module.Assembly, typeDef2.Module.Assembly);
		}

		// Token: 0x06000EEE RID: 3822 RVA: 0x00025074 File Offset: 0x00023274
		private bool Equals(TypeDef a, IModule bMod, TypeRef b)
		{
			if (this.Equals(a.Module, bMod) && this.Equals(a.DefinitionAssembly, b.DefinitionAssembly))
			{
				return true;
			}
			TypeDef typeDef = b.Resolve(this.sourceModule);
			return typeDef != null && ((!this.DontCheckTypeEquivalence && TIAHelper.Equivalent(a, typeDef)) || (this.Equals(a.Module, typeDef.Module) && this.Equals(a.DefinitionAssembly, typeDef.DefinitionAssembly)));
		}

		// Token: 0x06000EEF RID: 3823 RVA: 0x000250F4 File Offset: 0x000232F4
		private bool Equals(TypeDef a, FileDef bFile, ExportedType b)
		{
			if (this.Equals(a.Module, bFile) && this.Equals(a.DefinitionAssembly, b.DefinitionAssembly))
			{
				return true;
			}
			TypeDef typeDef = b.Resolve();
			return typeDef != null && this.Equals(a.Module, typeDef.Module) && this.Equals(a.DefinitionAssembly, typeDef.DefinitionAssembly);
		}

		// Token: 0x06000EF0 RID: 3824 RVA: 0x00025158 File Offset: 0x00023358
		private bool TypeDefScopeEquals(TypeDef a, TypeDef b)
		{
			return a != null && b != null && ((!this.DontCheckTypeEquivalence && TIAHelper.Equivalent(a, b)) || this.Equals(a.Module, b.Module));
		}

		// Token: 0x06000EF1 RID: 3825 RVA: 0x00025188 File Offset: 0x00023388
		private bool Equals(TypeRef a, IModule ma, TypeRef b, IModule mb)
		{
			if (this.Equals(ma, mb) && this.Equals(a.DefinitionAssembly, b.DefinitionAssembly))
			{
				return true;
			}
			TypeDef typeDef = a.Resolve(this.sourceModule);
			TypeDef typeDef2 = b.Resolve(this.sourceModule);
			return typeDef != null && typeDef2 != null && this.Equals(typeDef.Module, typeDef2.Module) && this.Equals(typeDef.DefinitionAssembly, typeDef2.DefinitionAssembly);
		}

		// Token: 0x06000EF2 RID: 3826 RVA: 0x00025200 File Offset: 0x00023400
		private bool Equals(TypeRef a, IModule ma, ExportedType b, FileDef fb)
		{
			if (this.Equals(ma, fb) && this.Equals(a.DefinitionAssembly, b.DefinitionAssembly))
			{
				return true;
			}
			TypeDef typeDef = a.Resolve(this.sourceModule);
			TypeDef typeDef2 = b.Resolve();
			return typeDef != null && typeDef2 != null && this.Equals(typeDef.Module, typeDef2.Module) && this.Equals(typeDef.DefinitionAssembly, typeDef2.DefinitionAssembly);
		}

		// Token: 0x06000EF3 RID: 3827 RVA: 0x00025270 File Offset: 0x00023470
		private bool Equals(Assembly aAsm, IAssembly bAsm, TypeRef b)
		{
			if (this.Equals(bAsm, aAsm))
			{
				return true;
			}
			TypeDef typeDef = b.Resolve(this.sourceModule);
			return typeDef != null && this.Equals(typeDef.Module.Assembly, aAsm);
		}

		// Token: 0x06000EF4 RID: 3828 RVA: 0x000252B0 File Offset: 0x000234B0
		private bool Equals(Assembly aAsm, IAssembly bAsm, ExportedType b)
		{
			if (this.Equals(bAsm, aAsm))
			{
				return true;
			}
			TypeDef typeDef = b.Resolve();
			return typeDef != null && this.Equals(typeDef.Module.Assembly, aAsm);
		}

		// Token: 0x06000EF5 RID: 3829 RVA: 0x000252E8 File Offset: 0x000234E8
		private bool Equals(Type a, IModule bMod, TypeRef b)
		{
			if (this.Equals(bMod, a.Module) && this.Equals(b.DefinitionAssembly, a.Assembly))
			{
				return true;
			}
			TypeDef typeDef = b.Resolve(this.sourceModule);
			return typeDef != null && this.Equals(typeDef.Module, a.Module) && this.Equals(typeDef.DefinitionAssembly, a.Assembly);
		}

		// Token: 0x06000EF6 RID: 3830 RVA: 0x00025354 File Offset: 0x00023554
		private bool Equals(Type a, FileDef bFile, ExportedType b)
		{
			if (this.Equals(bFile, a.Module) && this.Equals(b.DefinitionAssembly, a.Assembly))
			{
				return true;
			}
			TypeDef typeDef = b.Resolve();
			return typeDef != null && this.Equals(typeDef.Module, a.Module) && this.Equals(typeDef.DefinitionAssembly, a.Assembly);
		}

		// Token: 0x06000EF7 RID: 3831 RVA: 0x000253B8 File Offset: 0x000235B8
		public bool Equals(IMemberRef a, IMemberRef b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			IType a2;
			IType b2;
			bool result;
			IField field;
			IField field2;
			IMethod a3;
			IMethod b3;
			PropertyDef a4;
			PropertyDef b4;
			if ((a2 = (a as IType)) != null && (b2 = (b as IType)) != null)
			{
				result = this.Equals(a2, b2);
			}
			else if ((field = (a as IField)) != null && (field2 = (b as IField)) != null && field.IsField && field2.IsField)
			{
				result = this.Equals(field, field2);
			}
			else if ((a3 = (a as IMethod)) != null && (b3 = (b as IMethod)) != null)
			{
				result = this.Equals(a3, b3);
			}
			else if ((a4 = (a as PropertyDef)) != null && (b4 = (b as PropertyDef)) != null)
			{
				result = this.Equals(a4, b4);
			}
			else
			{
				EventDef a5;
				EventDef b5;
				result = ((a5 = (a as EventDef)) != null && (b5 = (b as EventDef)) != null && this.Equals(a5, b5));
			}
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000EF8 RID: 3832 RVA: 0x000254B0 File Offset: 0x000236B0
		public int GetHashCode(IMemberRef a)
		{
			if (a == null)
			{
				return 0;
			}
			if (!this.recursionCounter.Increment())
			{
				return 0;
			}
			IType a2;
			int result;
			IField a3;
			IMethod a4;
			PropertyDef a5;
			EventDef a6;
			if ((a2 = (a as IType)) != null)
			{
				result = this.GetHashCode(a2);
			}
			else if ((a3 = (a as IField)) != null)
			{
				result = this.GetHashCode(a3);
			}
			else if ((a4 = (a as IMethod)) != null)
			{
				result = this.GetHashCode(a4);
			}
			else if ((a5 = (a as PropertyDef)) != null)
			{
				result = this.GetHashCode(a5);
			}
			else if ((a6 = (a as EventDef)) != null)
			{
				result = this.GetHashCode(a6);
			}
			else
			{
				result = 0;
			}
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000EF9 RID: 3833 RVA: 0x00025547 File Offset: 0x00023747
		public bool Equals(ITypeDefOrRef a, ITypeDefOrRef b)
		{
			return this.Equals(a, b);
		}

		// Token: 0x06000EFA RID: 3834 RVA: 0x00025551 File Offset: 0x00023751
		public int GetHashCode(ITypeDefOrRef a)
		{
			return this.GetHashCode(a);
		}

		// Token: 0x06000EFB RID: 3835 RVA: 0x0002555C File Offset: 0x0002375C
		public bool Equals(IType a, IType b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			TypeDef typeDef;
			TypeDef typeDef2;
			bool result;
			TypeRef typeRef;
			TypeRef typeRef2;
			TypeSpec typeSpec;
			TypeSpec typeSpec2;
			TypeSig typeSig;
			TypeSig typeSig2;
			ExportedType exportedType;
			ExportedType exportedType2;
			if ((typeDef = (a as TypeDef)) != null & (typeDef2 = (b as TypeDef)) != null)
			{
				result = this.Equals(typeDef, typeDef2);
			}
			else if ((typeRef = (a as TypeRef)) != null & (typeRef2 = (b as TypeRef)) != null)
			{
				result = this.Equals(typeRef, typeRef2);
			}
			else if ((typeSpec = (a as TypeSpec)) != null & (typeSpec2 = (b as TypeSpec)) != null)
			{
				result = this.Equals(typeSpec, typeSpec2);
			}
			else if ((typeSig = (a as TypeSig)) != null & (typeSig2 = (b as TypeSig)) != null)
			{
				result = this.Equals(typeSig, typeSig2);
			}
			else if ((exportedType = (a as ExportedType)) != null & (exportedType2 = (b as ExportedType)) != null)
			{
				result = this.Equals(exportedType, exportedType2);
			}
			else if (typeDef != null && typeRef2 != null)
			{
				result = this.Equals(typeDef, typeRef2);
			}
			else if (typeRef != null && typeDef2 != null)
			{
				result = this.Equals(typeDef2, typeRef);
			}
			else if (typeDef != null && typeSpec2 != null)
			{
				result = this.Equals(typeDef, typeSpec2);
			}
			else if (typeSpec != null && typeDef2 != null)
			{
				result = this.Equals(typeDef2, typeSpec);
			}
			else if (typeDef != null && typeSig2 != null)
			{
				result = this.Equals(typeDef, typeSig2);
			}
			else if (typeSig != null && typeDef2 != null)
			{
				result = this.Equals(typeDef2, typeSig);
			}
			else if (typeDef != null && exportedType2 != null)
			{
				result = this.Equals(typeDef, exportedType2);
			}
			else if (exportedType != null && typeDef2 != null)
			{
				result = this.Equals(typeDef2, exportedType);
			}
			else if (typeRef != null && typeSpec2 != null)
			{
				result = this.Equals(typeRef, typeSpec2);
			}
			else if (typeSpec != null && typeRef2 != null)
			{
				result = this.Equals(typeRef2, typeSpec);
			}
			else if (typeRef != null && typeSig2 != null)
			{
				result = this.Equals(typeRef, typeSig2);
			}
			else if (typeSig != null && typeRef2 != null)
			{
				result = this.Equals(typeRef2, typeSig);
			}
			else if (typeRef != null && exportedType2 != null)
			{
				result = this.Equals(typeRef, exportedType2);
			}
			else if (exportedType != null && typeRef2 != null)
			{
				result = this.Equals(typeRef2, exportedType);
			}
			else if (typeSpec != null && typeSig2 != null)
			{
				result = this.Equals(typeSpec, typeSig2);
			}
			else if (typeSig != null && typeSpec2 != null)
			{
				result = this.Equals(typeSpec2, typeSig);
			}
			else if (typeSpec != null && exportedType2 != null)
			{
				result = this.Equals(typeSpec, exportedType2);
			}
			else if (exportedType != null && typeSpec2 != null)
			{
				result = this.Equals(typeSpec2, exportedType);
			}
			else if (typeSig != null && exportedType2 != null)
			{
				result = this.Equals(typeSig, exportedType2);
			}
			else
			{
				result = (exportedType != null && typeSig2 != null && this.Equals(typeSig2, exportedType));
			}
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000EFC RID: 3836 RVA: 0x0002583C File Offset: 0x00023A3C
		public int GetHashCode(IType a)
		{
			if (a == null)
			{
				return 0;
			}
			if (!this.recursionCounter.Increment())
			{
				return 0;
			}
			TypeDef a2;
			int result;
			TypeRef a3;
			TypeSpec a4;
			TypeSig a5;
			ExportedType a6;
			if ((a2 = (a as TypeDef)) != null)
			{
				result = this.GetHashCode(a2);
			}
			else if ((a3 = (a as TypeRef)) != null)
			{
				result = this.GetHashCode(a3);
			}
			else if ((a4 = (a as TypeSpec)) != null)
			{
				result = this.GetHashCode(a4);
			}
			else if ((a5 = (a as TypeSig)) != null)
			{
				result = this.GetHashCode(a5);
			}
			else if ((a6 = (a as ExportedType)) != null)
			{
				result = this.GetHashCode(a6);
			}
			else
			{
				result = 0;
			}
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000EFD RID: 3837 RVA: 0x000258D3 File Offset: 0x00023AD3
		public bool Equals(TypeRef a, TypeDef b)
		{
			return this.Equals(b, a);
		}

		// Token: 0x06000EFE RID: 3838 RVA: 0x000258E0 File Offset: 0x00023AE0
		public bool Equals(TypeDef a, TypeRef b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			bool flag;
			if (!this.DontProjectWinMDRefs)
			{
				TypeRef typeRef = WinMDHelpers.ToCLR(a.Module ?? this.sourceModule, a);
				b = (WinMDHelpers.ToCLR(b.Module ?? this.sourceModule, b) ?? b);
				if (typeRef != null)
				{
					flag = this.Equals(typeRef, b);
					goto IL_14E;
				}
			}
			IResolutionScope resolutionScope = b.ResolutionScope;
			TypeRef b2;
			IModule bMod;
			AssemblyRef bAsm;
			if (!this.Equals_TypeNames(a.Name, b.Name) || !this.Equals_TypeNamespaces(a.Namespace, b.Namespace))
			{
				flag = false;
			}
			else if ((b2 = (resolutionScope as TypeRef)) != null)
			{
				flag = this.Equals(a.DeclaringType, b2);
			}
			else if (a.DeclaringType != null)
			{
				flag = false;
			}
			else if (this.DontCompareTypeScope)
			{
				flag = true;
			}
			else if ((bMod = (resolutionScope as IModule)) != null)
			{
				flag = this.Equals(a, bMod, b);
			}
			else if ((bAsm = (resolutionScope as AssemblyRef)) != null)
			{
				ModuleDef module = a.Module;
				flag = (module != null && this.Equals(module.Assembly, bAsm, b));
				if (!flag && !this.DontCheckTypeEquivalence)
				{
					TypeDef b3 = b.Resolve();
					flag = this.TypeDefScopeEquals(a, b3);
				}
			}
			else
			{
				flag = false;
			}
			if (flag && !this.TypeRefCanReferenceGlobalType && a.IsGlobalModuleType)
			{
				flag = false;
			}
			IL_14E:
			this.recursionCounter.Decrement();
			return flag;
		}

		// Token: 0x06000EFF RID: 3839 RVA: 0x00025A47 File Offset: 0x00023C47
		public bool Equals(ExportedType a, TypeDef b)
		{
			return this.Equals(b, a);
		}

		// Token: 0x06000F00 RID: 3840 RVA: 0x00025A54 File Offset: 0x00023C54
		public bool Equals(TypeDef a, ExportedType b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			bool flag;
			if (!this.DontProjectWinMDRefs)
			{
				TypeRef typeRef = WinMDHelpers.ToCLR(a.Module ?? this.sourceModule, a);
				b = (WinMDHelpers.ToCLR(b.Module ?? this.sourceModule, b) ?? b);
				if (typeRef != null)
				{
					flag = this.Equals(typeRef, b);
					goto IL_14E;
				}
			}
			IImplementation implementation = b.Implementation;
			ExportedType b2;
			if (!this.Equals_TypeNames(a.Name, b.TypeName) || !this.Equals_TypeNamespaces(a.Namespace, b.TypeNamespace))
			{
				flag = false;
			}
			else if ((b2 = (implementation as ExportedType)) != null)
			{
				flag = this.Equals(a.DeclaringType, b2);
			}
			else if (a.DeclaringType != null)
			{
				flag = false;
			}
			else if (this.DontCompareTypeScope)
			{
				flag = true;
			}
			else
			{
				FileDef bFile;
				AssemblyRef bAsm;
				if ((bFile = (implementation as FileDef)) != null)
				{
					flag = this.Equals(a, bFile, b);
				}
				else if ((bAsm = (implementation as AssemblyRef)) != null)
				{
					ModuleDef module = a.Module;
					flag = (module != null && this.Equals(module.Assembly, bAsm, b));
				}
				else
				{
					flag = false;
				}
				if (!flag && !this.DontCheckTypeEquivalence)
				{
					TypeDef b3 = b.Resolve();
					flag = this.TypeDefScopeEquals(a, b3);
				}
			}
			if (flag && !this.TypeRefCanReferenceGlobalType && a.IsGlobalModuleType)
			{
				flag = false;
			}
			IL_14E:
			this.recursionCounter.Decrement();
			return flag;
		}

		// Token: 0x06000F01 RID: 3841 RVA: 0x00025BBB File Offset: 0x00023DBB
		public bool Equals(TypeSpec a, TypeDef b)
		{
			return this.Equals(b, a);
		}

		// Token: 0x06000F02 RID: 3842 RVA: 0x00025BC5 File Offset: 0x00023DC5
		public bool Equals(TypeDef a, TypeSpec b)
		{
			return a == b || (a != null && b != null && this.Equals(a, b.TypeSig));
		}

		// Token: 0x06000F03 RID: 3843 RVA: 0x00025BE2 File Offset: 0x00023DE2
		public bool Equals(TypeSig a, TypeDef b)
		{
			return this.Equals(b, a);
		}

		// Token: 0x06000F04 RID: 3844 RVA: 0x00025BEC File Offset: 0x00023DEC
		public bool Equals(TypeDef a, TypeSig b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			TypeDefOrRefSig typeDefOrRefSig = b as TypeDefOrRefSig;
			bool result;
			if (typeDefOrRefSig != null)
			{
				result = this.Equals(a, typeDefOrRefSig.TypeDefOrRef);
			}
			else
			{
				result = ((b is ModifierSig || b is PinnedSig) && this.Equals(a, b.Next));
			}
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F05 RID: 3845 RVA: 0x00025C5E File Offset: 0x00023E5E
		public bool Equals(TypeSpec a, TypeRef b)
		{
			return this.Equals(b, a);
		}

		// Token: 0x06000F06 RID: 3846 RVA: 0x00025C68 File Offset: 0x00023E68
		public bool Equals(TypeRef a, TypeSpec b)
		{
			return a == b || (a != null && b != null && this.Equals(a, b.TypeSig));
		}

		// Token: 0x06000F07 RID: 3847 RVA: 0x00025C85 File Offset: 0x00023E85
		public bool Equals(ExportedType a, TypeRef b)
		{
			return this.Equals(b, a);
		}

		// Token: 0x06000F08 RID: 3848 RVA: 0x00025C90 File Offset: 0x00023E90
		public bool Equals(TypeRef a, ExportedType b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			if (!this.DontProjectWinMDRefs)
			{
				a = (WinMDHelpers.ToCLR(a.Module ?? this.sourceModule, a) ?? a);
				b = (WinMDHelpers.ToCLR(b.Module ?? this.sourceModule, b) ?? b);
			}
			bool result = this.Equals_TypeNames(a.Name, b.TypeName) && this.Equals_TypeNamespaces(a.Namespace, b.TypeNamespace) && this.EqualsScope(a, b);
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F09 RID: 3849 RVA: 0x00025D3A File Offset: 0x00023F3A
		public bool Equals(TypeSig a, TypeRef b)
		{
			return this.Equals(b, a);
		}

		// Token: 0x06000F0A RID: 3850 RVA: 0x00025D44 File Offset: 0x00023F44
		public bool Equals(TypeRef a, TypeSig b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			TypeDefOrRefSig typeDefOrRefSig = b as TypeDefOrRefSig;
			bool result;
			if (typeDefOrRefSig != null)
			{
				result = this.Equals(a, typeDefOrRefSig.TypeDefOrRef);
			}
			else
			{
				result = ((b is ModifierSig || b is PinnedSig) && this.Equals(a, b.Next));
			}
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F0B RID: 3851 RVA: 0x00025DB6 File Offset: 0x00023FB6
		public bool Equals(TypeSig a, TypeSpec b)
		{
			return this.Equals(b, a);
		}

		// Token: 0x06000F0C RID: 3852 RVA: 0x00025DC0 File Offset: 0x00023FC0
		public bool Equals(TypeSpec a, TypeSig b)
		{
			return a == b || (a != null && b != null && this.Equals(a.TypeSig, b));
		}

		// Token: 0x06000F0D RID: 3853 RVA: 0x00025DDD File Offset: 0x00023FDD
		public bool Equals(ExportedType a, TypeSpec b)
		{
			return this.Equals(b, a);
		}

		// Token: 0x06000F0E RID: 3854 RVA: 0x00025DE7 File Offset: 0x00023FE7
		public bool Equals(TypeSpec a, ExportedType b)
		{
			return a == b || (a != null && b != null && this.Equals(a.TypeSig, b));
		}

		// Token: 0x06000F0F RID: 3855 RVA: 0x00025E04 File Offset: 0x00024004
		public bool Equals(ExportedType a, TypeSig b)
		{
			return this.Equals(b, a);
		}

		// Token: 0x06000F10 RID: 3856 RVA: 0x00025E10 File Offset: 0x00024010
		public bool Equals(TypeSig a, ExportedType b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			TypeDefOrRefSig typeDefOrRefSig = a as TypeDefOrRefSig;
			bool result;
			if (typeDefOrRefSig != null)
			{
				result = this.Equals(typeDefOrRefSig.TypeDefOrRef, b);
			}
			else
			{
				result = ((a is ModifierSig || a is PinnedSig) && this.Equals(a.Next, b));
			}
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F11 RID: 3857 RVA: 0x00025E82 File Offset: 0x00024082
		private int GetHashCodeGlobalType()
		{
			return 1654396648;
		}

		// Token: 0x06000F12 RID: 3858 RVA: 0x00025E8C File Offset: 0x0002408C
		public bool Equals(TypeRef a, TypeRef b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			if (!this.DontProjectWinMDRefs)
			{
				a = (WinMDHelpers.ToCLR(a.Module ?? this.sourceModule, a) ?? a);
				b = (WinMDHelpers.ToCLR(b.Module ?? this.sourceModule, b) ?? b);
			}
			bool result = this.Equals_TypeNames(a.Name, b.Name) && this.Equals_TypeNamespaces(a.Namespace, b.Namespace) && this.EqualsResolutionScope(a, b);
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F13 RID: 3859 RVA: 0x00025F38 File Offset: 0x00024138
		public int GetHashCode(TypeRef a)
		{
			if (a != null)
			{
				if (!this.DontProjectWinMDRefs)
				{
					a = (WinMDHelpers.ToCLR(a.Module ?? this.sourceModule, a) ?? a);
				}
				int num = this.GetHashCode_TypeName(a.Name);
				if (a.ResolutionScope is TypeRef)
				{
					num += -1049070942;
				}
				else
				{
					num += this.GetHashCode_TypeNamespace(a.Namespace);
				}
				return num;
			}
			if (!this.TypeRefCanReferenceGlobalType)
			{
				return 0;
			}
			return this.GetHashCodeGlobalType();
		}

		// Token: 0x06000F14 RID: 3860 RVA: 0x00025FB4 File Offset: 0x000241B4
		public bool Equals(ExportedType a, ExportedType b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			if (!this.DontProjectWinMDRefs)
			{
				a = (WinMDHelpers.ToCLR(a.Module ?? this.sourceModule, a) ?? a);
				b = (WinMDHelpers.ToCLR(b.Module ?? this.sourceModule, b) ?? b);
			}
			bool result = this.Equals_TypeNames(a.TypeName, b.TypeName) && this.Equals_TypeNamespaces(a.TypeNamespace, b.TypeNamespace) && this.EqualsImplementation(a, b);
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F15 RID: 3861 RVA: 0x00026060 File Offset: 0x00024260
		public int GetHashCode(ExportedType a)
		{
			if (a != null)
			{
				if (!this.DontProjectWinMDRefs)
				{
					a = (WinMDHelpers.ToCLR(a.Module ?? this.sourceModule, a) ?? a);
				}
				int num = this.GetHashCode_TypeName(a.TypeName);
				if (a.Implementation is ExportedType)
				{
					num += -1049070942;
				}
				else
				{
					num += this.GetHashCode_TypeNamespace(a.TypeNamespace);
				}
				return num;
			}
			if (!this.TypeRefCanReferenceGlobalType)
			{
				return 0;
			}
			return this.GetHashCodeGlobalType();
		}

		// Token: 0x06000F16 RID: 3862 RVA: 0x000260DC File Offset: 0x000242DC
		public bool Equals(TypeDef a, TypeDef b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			bool result;
			if (!this.DontProjectWinMDRefs)
			{
				TypeRef typeRef = WinMDHelpers.ToCLR(a.Module ?? this.sourceModule, a);
				TypeRef typeRef2 = WinMDHelpers.ToCLR(b.Module ?? this.sourceModule, b);
				if (typeRef != null || typeRef2 != null)
				{
					IType type = typeRef;
					IType a2 = type ?? a;
					type = typeRef2;
					result = this.Equals(a2, type ?? b);
					goto IL_C5;
				}
			}
			result = (this.Equals_TypeNames(a.Name, b.Name) && this.Equals_TypeNamespaces(a.Namespace, b.Namespace) && this.Equals(a.DeclaringType, b.DeclaringType) && (this.DontCompareTypeScope || this.TypeDefScopeEquals(a, b)));
			IL_C5:
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F17 RID: 3863 RVA: 0x000261BC File Offset: 0x000243BC
		public int GetHashCode(TypeDef a)
		{
			if (a == null || a.IsGlobalModuleType)
			{
				return this.GetHashCodeGlobalType();
			}
			if (!this.DontProjectWinMDRefs)
			{
				TypeRef typeRef = WinMDHelpers.ToCLR(a.Module ?? this.sourceModule, a);
				if (typeRef != null)
				{
					return this.GetHashCode(typeRef);
				}
			}
			int num = this.GetHashCode_TypeName(a.Name);
			if (a.DeclaringType != null)
			{
				num += -1049070942;
			}
			else
			{
				num += this.GetHashCode_TypeNamespace(a.Namespace);
			}
			return num;
		}

		// Token: 0x06000F18 RID: 3864 RVA: 0x00026234 File Offset: 0x00024434
		public bool Equals(TypeSpec a, TypeSpec b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			bool result = this.Equals(a.TypeSig, b.TypeSig);
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F19 RID: 3865 RVA: 0x00026270 File Offset: 0x00024470
		public int GetHashCode(TypeSpec a)
		{
			if (a == null)
			{
				return 0;
			}
			return this.GetHashCode(a.TypeSig);
		}

		// Token: 0x06000F1A RID: 3866 RVA: 0x00026284 File Offset: 0x00024484
		private bool EqualsResolutionScope(TypeRef a, TypeRef b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			IResolutionScope resolutionScope = a.ResolutionScope;
			IResolutionScope resolutionScope2 = b.ResolutionScope;
			if (resolutionScope == resolutionScope2)
			{
				return true;
			}
			if (resolutionScope == null || resolutionScope2 == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			bool flag = true;
			TypeRef a2;
			TypeRef b2;
			bool flag2;
			IModule ma;
			IModule mb;
			AssemblyRef assemblyRef;
			AssemblyRef assemblyRef2;
			ModuleDef moduleDef;
			if ((a2 = (resolutionScope as TypeRef)) != null | (b2 = (resolutionScope2 as TypeRef)) != null)
			{
				flag2 = this.Equals(a2, b2);
				flag = false;
			}
			else if (this.DontCompareTypeScope)
			{
				flag2 = true;
			}
			else if ((ma = (resolutionScope as IModule)) != null & (mb = (resolutionScope2 as IModule)) != null)
			{
				flag2 = this.Equals(a, ma, b, mb);
			}
			else if ((assemblyRef = (resolutionScope as AssemblyRef)) != null & (assemblyRef2 = (resolutionScope2 as AssemblyRef)) != null)
			{
				flag2 = this.Equals(assemblyRef, a, assemblyRef2, b);
			}
			else if (assemblyRef != null && resolutionScope2 is ModuleRef)
			{
				ModuleDef module = b.Module;
				flag2 = (module != null && this.Equals(module.Assembly, b, assemblyRef, a));
			}
			else if (assemblyRef2 != null && resolutionScope is ModuleRef)
			{
				ModuleDef module2 = a.Module;
				flag2 = (module2 != null && this.Equals(module2.Assembly, a, assemblyRef2, b));
			}
			else if (assemblyRef != null && (moduleDef = (resolutionScope2 as ModuleDef)) != null)
			{
				flag2 = this.Equals(moduleDef.Assembly, assemblyRef, a);
			}
			else if (assemblyRef2 != null && (moduleDef = (resolutionScope as ModuleDef)) != null)
			{
				flag2 = this.Equals(moduleDef.Assembly, assemblyRef2, b);
			}
			else
			{
				flag2 = false;
				flag = false;
			}
			if (!flag2 && flag && !this.DontCheckTypeEquivalence)
			{
				TypeDef typeDef = a.Resolve();
				TypeDef typeDef2 = b.Resolve();
				if (typeDef != null && typeDef2 != null)
				{
					flag2 = this.TypeDefScopeEquals(typeDef, typeDef2);
				}
			}
			this.recursionCounter.Decrement();
			return flag2;
		}

		// Token: 0x06000F1B RID: 3867 RVA: 0x0002645C File Offset: 0x0002465C
		private bool EqualsImplementation(ExportedType a, ExportedType b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			IImplementation implementation = a.Implementation;
			IImplementation implementation2 = b.Implementation;
			if (implementation == implementation2)
			{
				return true;
			}
			if (implementation == null || implementation2 == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			bool flag = true;
			ExportedType a2;
			ExportedType b2;
			bool flag2;
			FileDef fileDef;
			FileDef fileDef2;
			AssemblyRef assemblyRef;
			AssemblyRef assemblyRef2;
			if ((a2 = (implementation as ExportedType)) != null | (b2 = (implementation2 as ExportedType)) != null)
			{
				flag2 = this.Equals(a2, b2);
				flag = false;
			}
			else if (this.DontCompareTypeScope)
			{
				flag2 = true;
			}
			else if ((fileDef = (implementation as FileDef)) != null & (fileDef2 = (implementation2 as FileDef)) != null)
			{
				flag2 = this.Equals(fileDef, fileDef2);
			}
			else if ((assemblyRef = (implementation as AssemblyRef)) != null & (assemblyRef2 = (implementation2 as AssemblyRef)) != null)
			{
				flag2 = this.Equals(assemblyRef, a, assemblyRef2, b);
			}
			else if (fileDef != null && assemblyRef2 != null)
			{
				flag2 = this.Equals(a.DefinitionAssembly, assemblyRef2, b);
			}
			else if (fileDef2 != null && assemblyRef != null)
			{
				flag2 = this.Equals(b.DefinitionAssembly, assemblyRef, a);
			}
			else
			{
				flag2 = false;
				flag = false;
			}
			if (!flag2 && flag && !this.DontCheckTypeEquivalence)
			{
				TypeDef typeDef = a.Resolve();
				TypeDef typeDef2 = b.Resolve();
				if (typeDef != null && typeDef2 != null)
				{
					flag2 = this.TypeDefScopeEquals(typeDef, typeDef2);
				}
			}
			this.recursionCounter.Decrement();
			return flag2;
		}

		// Token: 0x06000F1C RID: 3868 RVA: 0x000265C0 File Offset: 0x000247C0
		private bool EqualsScope(TypeRef a, ExportedType b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			IResolutionScope resolutionScope = a.ResolutionScope;
			IImplementation implementation = b.Implementation;
			if (resolutionScope == implementation)
			{
				return true;
			}
			if (resolutionScope == null || implementation == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			bool flag = true;
			TypeRef a2;
			ExportedType b2;
			bool flag2;
			IModule module;
			FileDef fileDef;
			AssemblyRef assemblyRef;
			AssemblyRef assemblyRef2;
			if ((a2 = (resolutionScope as TypeRef)) != null | (b2 = (implementation as ExportedType)) != null)
			{
				flag2 = this.Equals(a2, b2);
				flag = false;
			}
			else if (this.DontCompareTypeScope)
			{
				flag2 = true;
			}
			else if ((module = (resolutionScope as IModule)) != null & (fileDef = (implementation as FileDef)) != null)
			{
				flag2 = this.Equals(a, module, b, fileDef);
			}
			else if ((assemblyRef = (resolutionScope as AssemblyRef)) != null & (assemblyRef2 = (implementation as AssemblyRef)) != null)
			{
				flag2 = this.Equals(assemblyRef, a, assemblyRef2, b);
			}
			else if (module != null && assemblyRef2 != null)
			{
				flag2 = this.Equals(a.DefinitionAssembly, assemblyRef2, b);
			}
			else if (fileDef != null && assemblyRef != null)
			{
				flag2 = this.Equals(b.DefinitionAssembly, assemblyRef, a);
			}
			else
			{
				flag = false;
				flag2 = false;
			}
			if (!flag2 && flag && !this.DontCheckTypeEquivalence)
			{
				TypeDef typeDef = a.Resolve();
				TypeDef typeDef2 = b.Resolve();
				if (typeDef != null && typeDef2 != null)
				{
					flag2 = this.TypeDefScopeEquals(typeDef, typeDef2);
				}
			}
			this.recursionCounter.Decrement();
			return flag2;
		}

		// Token: 0x06000F1D RID: 3869 RVA: 0x00026723 File Offset: 0x00024923
		private bool Equals(FileDef a, FileDef b)
		{
			return a == b || (a != null && b != null && UTF8String.CaseInsensitiveEquals(a.Name, b.Name));
		}

		// Token: 0x06000F1E RID: 3870 RVA: 0x00026744 File Offset: 0x00024944
		private bool Equals(IModule a, FileDef b)
		{
			return a == b || (a != null && b != null && UTF8String.CaseInsensitiveEquals(a.Name, b.Name));
		}

		// Token: 0x06000F1F RID: 3871 RVA: 0x00026765 File Offset: 0x00024965
		internal bool Equals(IModule a, IModule b)
		{
			return a == b || (a != null && b != null && ((!this.MscorlibIsNotSpecial && SigComparer.IsCorLib(a) && SigComparer.IsCorLib(b)) || UTF8String.CaseInsensitiveEquals(a.Name, b.Name)));
		}

		// Token: 0x06000F20 RID: 3872 RVA: 0x000267A0 File Offset: 0x000249A0
		private static bool IsCorLib(ModuleDef a)
		{
			return a != null && a.IsManifestModule && a.Assembly.IsCorLib();
		}

		// Token: 0x06000F21 RID: 3873 RVA: 0x000267BC File Offset: 0x000249BC
		private static bool IsCorLib(IModule a)
		{
			ModuleDef moduleDef = a as ModuleDef;
			return moduleDef != null && moduleDef.IsManifestModule && moduleDef.Assembly.IsCorLib();
		}

		// Token: 0x06000F22 RID: 3874 RVA: 0x000267E8 File Offset: 0x000249E8
		private static bool IsCorLib(Module a)
		{
			return a != null && a.Assembly.ManifestModule == a && a.Assembly == typeof(void).Assembly;
		}

		// Token: 0x06000F23 RID: 3875 RVA: 0x0002681C File Offset: 0x00024A1C
		private static bool IsCorLib(IAssembly a)
		{
			return a.IsCorLib();
		}

		// Token: 0x06000F24 RID: 3876 RVA: 0x00026824 File Offset: 0x00024A24
		private static bool IsCorLib(Assembly a)
		{
			return a == typeof(void).Assembly;
		}

		// Token: 0x06000F25 RID: 3877 RVA: 0x0002683C File Offset: 0x00024A3C
		private bool Equals(ModuleDef a, ModuleDef b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (!this.MscorlibIsNotSpecial && SigComparer.IsCorLib(a) && SigComparer.IsCorLib(b))
			{
				return true;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			bool result = this.Equals(a, b) && this.Equals(a.Assembly, b.Assembly);
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F26 RID: 3878 RVA: 0x000268AC File Offset: 0x00024AAC
		private bool Equals(IAssembly a, IAssembly b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (!this.MscorlibIsNotSpecial && SigComparer.IsCorLib(a) && SigComparer.IsCorLib(b))
			{
				return true;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			bool result = UTF8String.CaseInsensitiveEquals(a.Name, b.Name) && (!this.CompareAssemblyPublicKeyToken || PublicKeyBase.TokenEquals(a.PublicKeyOrToken, b.PublicKeyOrToken)) && (!this.CompareAssemblyVersion || Utils.Equals(a.Version, b.Version)) && (!this.CompareAssemblyLocale || Utils.LocaleEquals(a.Culture, b.Culture));
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F27 RID: 3879 RVA: 0x00026964 File Offset: 0x00024B64
		public bool Equals(TypeSig a, TypeSig b)
		{
			if (this.IgnoreModifiers)
			{
				a = a.RemoveModifiers();
				b = b.RemoveModifiers();
			}
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			if (!this.DontProjectWinMDRefs)
			{
				a = (WinMDHelpers.ToCLR(a.Module ?? this.sourceModule, a) ?? a);
				b = (WinMDHelpers.ToCLR(b.Module ?? this.sourceModule, b) ?? b);
			}
			bool result;
			if (a.ElementType != b.ElementType)
			{
				result = false;
			}
			else
			{
				switch (a.ElementType)
				{
				case ElementType.Void:
				case ElementType.Boolean:
				case ElementType.Char:
				case ElementType.I1:
				case ElementType.U1:
				case ElementType.I2:
				case ElementType.U2:
				case ElementType.I4:
				case ElementType.U4:
				case ElementType.I8:
				case ElementType.U8:
				case ElementType.R4:
				case ElementType.R8:
				case ElementType.String:
				case ElementType.TypedByRef:
				case ElementType.I:
				case ElementType.U:
				case ElementType.Object:
				case ElementType.Sentinel:
					result = true;
					goto IL_435;
				case ElementType.Ptr:
				case ElementType.ByRef:
				case ElementType.SZArray:
				case ElementType.Pinned:
					result = this.Equals(a.Next, b.Next);
					goto IL_435;
				case ElementType.ValueType:
				case ElementType.Class:
					if (this.RawSignatureCompare)
					{
						result = SigComparer.TokenEquals((a as ClassOrValueTypeSig).TypeDefOrRef, (b as ClassOrValueTypeSig).TypeDefOrRef);
						goto IL_435;
					}
					result = this.Equals((a as ClassOrValueTypeSig).TypeDefOrRef, (b as ClassOrValueTypeSig).TypeDefOrRef);
					goto IL_435;
				case ElementType.Var:
				case ElementType.MVar:
					result = ((a as GenericSig).Number == (b as GenericSig).Number);
					goto IL_435;
				case ElementType.Array:
				{
					ArraySig arraySig = a as ArraySig;
					ArraySig arraySig2 = b as ArraySig;
					result = (arraySig.Rank == arraySig2.Rank && (this.IgnoreMultiDimensionalArrayLowerBoundsAndSizes || (this.Equals(arraySig.Sizes, arraySig2.Sizes) && this.Equals(arraySig.LowerBounds, arraySig2.LowerBounds))) && this.Equals(a.Next, b.Next));
					goto IL_435;
				}
				case ElementType.GenericInst:
				{
					GenericInstSig genericInstSig = (GenericInstSig)a;
					GenericInstSig genericInstSig2 = (GenericInstSig)b;
					if (this.RawSignatureCompare)
					{
						ClassOrValueTypeSig genericType = genericInstSig.GenericType;
						ClassOrValueTypeSig genericType2 = genericInstSig2.GenericType;
						result = (SigComparer.TokenEquals((genericType != null) ? genericType.TypeDefOrRef : null, (genericType2 != null) ? genericType2.TypeDefOrRef : null) && this.Equals(genericInstSig.GenericArguments, genericInstSig2.GenericArguments));
						goto IL_435;
					}
					result = (this.Equals(genericInstSig.GenericType, genericInstSig2.GenericType) && this.Equals(genericInstSig.GenericArguments, genericInstSig2.GenericArguments));
					goto IL_435;
				}
				case ElementType.ValueArray:
					result = ((a as ValueArraySig).Size == (b as ValueArraySig).Size && this.Equals(a.Next, b.Next));
					goto IL_435;
				case ElementType.FnPtr:
					result = this.Equals((a as FnPtrSig).Signature, (b as FnPtrSig).Signature);
					goto IL_435;
				case ElementType.CModReqd:
				case ElementType.CModOpt:
					if (this.RawSignatureCompare)
					{
						result = (SigComparer.TokenEquals((a as ModifierSig).Modifier, (b as ModifierSig).Modifier) && this.Equals(a.Next, b.Next));
						goto IL_435;
					}
					result = (this.Equals((a as ModifierSig).Modifier, (b as ModifierSig).Modifier) && this.Equals(a.Next, b.Next));
					goto IL_435;
				case ElementType.Module:
					result = ((a as ModuleSig).Index == (b as ModuleSig).Index && this.Equals(a.Next, b.Next));
					goto IL_435;
				}
				result = false;
			}
			IL_435:
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F28 RID: 3880 RVA: 0x00026DB2 File Offset: 0x00024FB2
		private static bool TokenEquals(ITypeDefOrRef a, ITypeDefOrRef b)
		{
			return a == b || (a != null && b != null && a.MDToken == b.MDToken);
		}

		// Token: 0x06000F29 RID: 3881 RVA: 0x00026DD4 File Offset: 0x00024FD4
		public int GetHashCode(TypeSig a)
		{
			if (a == null)
			{
				return 0;
			}
			if (!this.recursionCounter.Increment())
			{
				return 0;
			}
			if (this.genericArguments != null)
			{
				a = this.genericArguments.Resolve(a);
			}
			int num;
			switch (a.ElementType)
			{
			case ElementType.Void:
			case ElementType.Boolean:
			case ElementType.Char:
			case ElementType.I1:
			case ElementType.U1:
			case ElementType.I2:
			case ElementType.U2:
			case ElementType.I4:
			case ElementType.U4:
			case ElementType.I8:
			case ElementType.U8:
			case ElementType.R4:
			case ElementType.R8:
			case ElementType.String:
			case ElementType.ValueType:
			case ElementType.Class:
			case ElementType.TypedByRef:
			case ElementType.I:
			case ElementType.U:
			case ElementType.Object:
				num = this.GetHashCode((a as TypeDefOrRefSig).TypeDefOrRef);
				goto IL_2DA;
			case ElementType.Ptr:
				num = 1976400808 + this.GetHashCode(a.Next);
				goto IL_2DA;
			case ElementType.ByRef:
				num = -634749586 + this.GetHashCode(a.Next);
				goto IL_2DA;
			case ElementType.Var:
				num = (int)(1288450097U + (a as GenericVar).Number);
				goto IL_2DA;
			case ElementType.Array:
			{
				ArraySig arraySig = (ArraySig)a;
				num = (int)(4198635765U + arraySig.Rank + (uint)this.GetHashCode(arraySig.Next));
				goto IL_2DA;
			}
			case ElementType.GenericInst:
			{
				GenericInstSig genericInstSig = (GenericInstSig)a;
				num = -2050514639;
				if (this.SubstituteGenericParameters)
				{
					this.InitializeGenericArguments();
					this.genericArguments.PushTypeArgs(genericInstSig.GenericArguments);
					num += this.GetHashCode(genericInstSig.GenericType);
					this.genericArguments.PopTypeArgs();
				}
				else
				{
					num += this.GetHashCode(genericInstSig.GenericType);
				}
				num += this.GetHashCode(genericInstSig.GenericArguments);
				goto IL_2DA;
			}
			case ElementType.ValueArray:
				num = (int)(3619996763U + (a as ValueArraySig).Size + (uint)this.GetHashCode(a.Next));
				goto IL_2DA;
			case ElementType.FnPtr:
				num = this.GetHashCode_FnPtr_SystemIntPtr();
				goto IL_2DA;
			case ElementType.SZArray:
				num = 871833535 + this.GetHashCode(a.Next);
				goto IL_2DA;
			case ElementType.MVar:
				num = (int)(3304368801U + (a as GenericMVar).Number);
				goto IL_2DA;
			case ElementType.CModReqd:
			case ElementType.CModOpt:
			case ElementType.Pinned:
				num = this.GetHashCode(a.Next);
				goto IL_2DA;
			case ElementType.Module:
				num = (int)(3995222445U + (a as ModuleSig).Index + (uint)this.GetHashCode(a.Next));
				goto IL_2DA;
			case ElementType.Sentinel:
				num = 68439620;
				goto IL_2DA;
			}
			num = 0;
			IL_2DA:
			this.recursionCounter.Decrement();
			return num;
		}

		// Token: 0x06000F2A RID: 3882 RVA: 0x000270C8 File Offset: 0x000252C8
		public bool Equals(IList<TypeSig> a, IList<TypeSig> b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			bool result;
			if (a.Count != b.Count)
			{
				result = false;
			}
			else
			{
				int num = 0;
				while (num < a.Count && this.Equals(a[num], b[num]))
				{
					num++;
				}
				result = (num == a.Count);
			}
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F2B RID: 3883 RVA: 0x00027144 File Offset: 0x00025344
		public int GetHashCode(IList<TypeSig> a)
		{
			if (a == null)
			{
				return 0;
			}
			if (!this.recursionCounter.Increment())
			{
				return 0;
			}
			uint num = 0U;
			for (int i = 0; i < a.Count; i++)
			{
				num += (uint)this.GetHashCode(a[i]);
				num = (num << 13 | num >> 19);
			}
			this.recursionCounter.Decrement();
			return (int)num;
		}

		// Token: 0x06000F2C RID: 3884 RVA: 0x000271A0 File Offset: 0x000253A0
		private bool Equals(IList<uint> a, IList<uint> b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (a.Count != b.Count)
			{
				return false;
			}
			for (int i = 0; i < a.Count; i++)
			{
				if (a[i] != b[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000F2D RID: 3885 RVA: 0x000271F0 File Offset: 0x000253F0
		private bool Equals(IList<int> a, IList<int> b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (a.Count != b.Count)
			{
				return false;
			}
			for (int i = 0; i < a.Count; i++)
			{
				if (a[i] != b[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000F2E RID: 3886 RVA: 0x00027240 File Offset: 0x00025440
		public bool Equals(CallingConventionSig a, CallingConventionSig b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			bool result;
			if (a.GetCallingConvention() != b.GetCallingConvention())
			{
				result = false;
			}
			else
			{
				switch (a.GetCallingConvention() & CallingConvention.Mask)
				{
				case CallingConvention.Default:
				case CallingConvention.C:
				case CallingConvention.StdCall:
				case CallingConvention.ThisCall:
				case CallingConvention.FastCall:
				case CallingConvention.VarArg:
				case CallingConvention.Property:
				case CallingConvention.NativeVarArg:
				{
					MethodBaseSig methodBaseSig = a as MethodBaseSig;
					MethodBaseSig methodBaseSig2 = b as MethodBaseSig;
					result = (methodBaseSig != null && methodBaseSig2 != null && this.Equals(methodBaseSig, methodBaseSig2));
					goto IL_112;
				}
				case CallingConvention.Field:
				{
					FieldSig fieldSig = a as FieldSig;
					FieldSig fieldSig2 = b as FieldSig;
					result = (fieldSig != null && fieldSig2 != null && this.Equals(fieldSig, fieldSig2));
					goto IL_112;
				}
				case CallingConvention.LocalSig:
				{
					LocalSig localSig = a as LocalSig;
					LocalSig localSig2 = b as LocalSig;
					result = (localSig != null && localSig2 != null && this.Equals(localSig, localSig2));
					goto IL_112;
				}
				case CallingConvention.GenericInst:
				{
					GenericInstMethodSig genericInstMethodSig = a as GenericInstMethodSig;
					GenericInstMethodSig genericInstMethodSig2 = b as GenericInstMethodSig;
					result = (genericInstMethodSig != null && genericInstMethodSig2 != null && this.Equals(genericInstMethodSig, genericInstMethodSig2));
					goto IL_112;
				}
				}
				result = false;
			}
			IL_112:
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F2F RID: 3887 RVA: 0x0002736C File Offset: 0x0002556C
		public int GetHashCode(CallingConventionSig a)
		{
			if (a == null)
			{
				return 0;
			}
			if (!this.recursionCounter.Increment())
			{
				return 0;
			}
			int result;
			switch (a.GetCallingConvention() & CallingConvention.Mask)
			{
			case CallingConvention.Default:
			case CallingConvention.C:
			case CallingConvention.StdCall:
			case CallingConvention.ThisCall:
			case CallingConvention.FastCall:
			case CallingConvention.VarArg:
			case CallingConvention.Property:
			case CallingConvention.NativeVarArg:
			{
				MethodBaseSig methodBaseSig = a as MethodBaseSig;
				result = ((methodBaseSig == null) ? 0 : this.GetHashCode(methodBaseSig));
				goto IL_BF;
			}
			case CallingConvention.Field:
			{
				FieldSig fieldSig = a as FieldSig;
				result = ((fieldSig == null) ? 0 : this.GetHashCode(fieldSig));
				goto IL_BF;
			}
			case CallingConvention.LocalSig:
			{
				LocalSig localSig = a as LocalSig;
				result = ((localSig == null) ? 0 : this.GetHashCode(localSig));
				goto IL_BF;
			}
			case CallingConvention.GenericInst:
			{
				GenericInstMethodSig genericInstMethodSig = a as GenericInstMethodSig;
				result = ((genericInstMethodSig == null) ? 0 : this.GetHashCode(genericInstMethodSig));
				goto IL_BF;
			}
			}
			result = this.GetHashCode_CallingConvention(a);
			IL_BF:
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F30 RID: 3888 RVA: 0x00027444 File Offset: 0x00025644
		public bool Equals(MethodBaseSig a, MethodBaseSig b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			bool result = a.GetCallingConvention() == b.GetCallingConvention() && (this.DontCompareReturnType || this.Equals(a.RetType, b.RetType)) && this.Equals(a.Params, b.Params) && (!a.Generic || a.GenParamCount == b.GenParamCount) && (!this.CompareSentinelParams || this.Equals(a.ParamsAfterSentinel, b.ParamsAfterSentinel));
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F31 RID: 3889 RVA: 0x000274F0 File Offset: 0x000256F0
		public int GetHashCode(MethodBaseSig a)
		{
			if (a == null)
			{
				return 0;
			}
			if (!this.recursionCounter.Increment())
			{
				return 0;
			}
			int num = this.GetHashCode_CallingConvention(a) + this.GetHashCode(a.Params);
			if (!this.DontCompareReturnType)
			{
				num += this.GetHashCode(a.RetType);
			}
			if (a.Generic)
			{
				num += SigComparer.GetHashCode_ElementType_MVar((int)a.GenParamCount);
			}
			if (this.CompareSentinelParams)
			{
				num += this.GetHashCode(a.ParamsAfterSentinel);
			}
			this.recursionCounter.Decrement();
			return num;
		}

		// Token: 0x06000F32 RID: 3890 RVA: 0x00027576 File Offset: 0x00025776
		private int GetHashCode_CallingConvention(CallingConventionSig a)
		{
			return this.GetHashCode(a.GetCallingConvention());
		}

		// Token: 0x06000F33 RID: 3891 RVA: 0x00027584 File Offset: 0x00025784
		private int GetHashCode(CallingConvention a)
		{
			switch (a & CallingConvention.Mask)
			{
			case CallingConvention.Default:
			case CallingConvention.C:
			case CallingConvention.StdCall:
			case CallingConvention.ThisCall:
			case CallingConvention.FastCall:
			case CallingConvention.VarArg:
			case CallingConvention.Field:
			case CallingConvention.Property:
			case CallingConvention.Unmanaged:
			case CallingConvention.GenericInst:
			case CallingConvention.NativeVarArg:
				return (int)(a & (CallingConvention.Generic | CallingConvention.HasThis | CallingConvention.ExplicitThis));
			}
			return (int)a;
		}

		// Token: 0x06000F34 RID: 3892 RVA: 0x000275D4 File Offset: 0x000257D4
		public bool Equals(FieldSig a, FieldSig b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			bool result = a.GetCallingConvention() == b.GetCallingConvention() && this.Equals(a.Type, b.Type);
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F35 RID: 3893 RVA: 0x0002762C File Offset: 0x0002582C
		public int GetHashCode(FieldSig a)
		{
			if (a == null)
			{
				return 0;
			}
			if (!this.recursionCounter.Increment())
			{
				return 0;
			}
			int result = this.GetHashCode_CallingConvention(a) + this.GetHashCode(a.Type);
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F36 RID: 3894 RVA: 0x00027664 File Offset: 0x00025864
		public bool Equals(LocalSig a, LocalSig b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			bool result = a.GetCallingConvention() == b.GetCallingConvention() && this.Equals(a.Locals, b.Locals);
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F37 RID: 3895 RVA: 0x000276BC File Offset: 0x000258BC
		public int GetHashCode(LocalSig a)
		{
			if (a == null)
			{
				return 0;
			}
			if (!this.recursionCounter.Increment())
			{
				return 0;
			}
			int result = this.GetHashCode_CallingConvention(a) + this.GetHashCode(a.Locals);
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F38 RID: 3896 RVA: 0x000276F4 File Offset: 0x000258F4
		public bool Equals(GenericInstMethodSig a, GenericInstMethodSig b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			bool result = a.GetCallingConvention() == b.GetCallingConvention() && this.Equals(a.GenericArguments, b.GenericArguments);
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F39 RID: 3897 RVA: 0x0002774C File Offset: 0x0002594C
		public int GetHashCode(GenericInstMethodSig a)
		{
			if (a == null)
			{
				return 0;
			}
			if (!this.recursionCounter.Increment())
			{
				return 0;
			}
			int result = this.GetHashCode_CallingConvention(a) + this.GetHashCode(a.GenericArguments);
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F3A RID: 3898 RVA: 0x00027784 File Offset: 0x00025984
		public bool Equals(IMethod a, IMethod b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			MethodDef methodDef;
			MethodDef methodDef2;
			bool result;
			MemberRef memberRef;
			MemberRef memberRef2;
			MethodSpec a2;
			MethodSpec b2;
			if ((methodDef = (a as MethodDef)) != null & (methodDef2 = (b as MethodDef)) != null)
			{
				result = this.Equals(methodDef, methodDef2);
			}
			else if ((memberRef = (a as MemberRef)) != null & (memberRef2 = (b as MemberRef)) != null)
			{
				result = this.Equals(memberRef, memberRef2);
			}
			else if ((a2 = (a as MethodSpec)) != null && (b2 = (b as MethodSpec)) != null)
			{
				result = this.Equals(a2, b2);
			}
			else if (methodDef != null && memberRef2 != null)
			{
				result = this.Equals(methodDef, memberRef2);
			}
			else
			{
				result = (memberRef != null && methodDef2 != null && this.Equals(methodDef2, memberRef));
			}
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F3B RID: 3899 RVA: 0x0002785C File Offset: 0x00025A5C
		public int GetHashCode(IMethod a)
		{
			if (a == null)
			{
				return 0;
			}
			if (!this.recursionCounter.Increment())
			{
				return 0;
			}
			MethodDef a2;
			int result;
			MemberRef a3;
			MethodSpec a4;
			if ((a2 = (a as MethodDef)) != null)
			{
				result = this.GetHashCode(a2);
			}
			else if ((a3 = (a as MemberRef)) != null)
			{
				result = this.GetHashCode(a3);
			}
			else if ((a4 = (a as MethodSpec)) != null)
			{
				result = this.GetHashCode(a4);
			}
			else
			{
				result = 0;
			}
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F3C RID: 3900 RVA: 0x000278C7 File Offset: 0x00025AC7
		public bool Equals(MemberRef a, MethodDef b)
		{
			return this.Equals(b, a);
		}

		// Token: 0x06000F3D RID: 3901 RVA: 0x000278D4 File Offset: 0x00025AD4
		public bool Equals(MethodDef a, MemberRef b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			bool result;
			if (!this.DontProjectWinMDRefs)
			{
				MemberRef memberRef = WinMDHelpers.ToCLR(a.Module ?? this.sourceModule, a);
				b = (WinMDHelpers.ToCLR(b.Module ?? this.sourceModule, b) ?? b);
				if (memberRef != null)
				{
					result = this.Equals(memberRef, b);
					goto IL_C0;
				}
			}
			result = ((this.PrivateScopeMethodIsComparable || !a.IsPrivateScope) && this.Equals_MethodFieldNames(a.Name, b.Name) && this.Equals(a.Signature, b.Signature) && (!this.CompareMethodFieldDeclaringType || this.Equals(a.DeclaringType, b.Class)));
			IL_C0:
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F3E RID: 3902 RVA: 0x000279B0 File Offset: 0x00025BB0
		public bool Equals(MethodDef a, MethodDef b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			bool result;
			if (!this.DontProjectWinMDRefs)
			{
				MemberRef memberRef = WinMDHelpers.ToCLR(a.Module ?? this.sourceModule, a);
				MemberRef memberRef2 = WinMDHelpers.ToCLR(b.Module ?? this.sourceModule, b);
				if (memberRef != null || memberRef2 != null)
				{
					IMethod method = memberRef;
					IMethod a2 = method ?? a;
					method = memberRef2;
					result = this.Equals(a2, method ?? b);
					goto IL_BB;
				}
			}
			result = (this.Equals_MethodFieldNames(a.Name, b.Name) && this.Equals(a.Signature, b.Signature) && (!this.CompareMethodFieldDeclaringType || this.Equals(a.DeclaringType, b.DeclaringType)));
			IL_BB:
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F3F RID: 3903 RVA: 0x00027A84 File Offset: 0x00025C84
		public int GetHashCode(MethodDef a)
		{
			if (a == null)
			{
				return 0;
			}
			if (!this.DontProjectWinMDRefs)
			{
				MemberRef memberRef = WinMDHelpers.ToCLR(a.Module ?? this.sourceModule, a);
				if (memberRef != null)
				{
					return this.GetHashCode(memberRef);
				}
			}
			if (!this.recursionCounter.Increment())
			{
				return 0;
			}
			int num = this.GetHashCode_MethodFieldName(a.Name) + this.GetHashCode(a.Signature);
			if (this.CompareMethodFieldDeclaringType)
			{
				num += this.GetHashCode(a.DeclaringType);
			}
			this.recursionCounter.Decrement();
			return num;
		}

		// Token: 0x06000F40 RID: 3904 RVA: 0x00027B0C File Offset: 0x00025D0C
		public bool Equals(MemberRef a, MemberRef b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			if (!this.DontProjectWinMDRefs)
			{
				a = (WinMDHelpers.ToCLR(a.Module ?? this.sourceModule, a) ?? a);
				b = (WinMDHelpers.ToCLR(b.Module ?? this.sourceModule, b) ?? b);
			}
			bool result = this.Equals_MethodFieldNames(a.Name, b.Name) && this.Equals(a.Signature, b.Signature) && (!this.CompareMethodFieldDeclaringType || this.Equals(a.Class, b.Class));
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F41 RID: 3905 RVA: 0x00027BCC File Offset: 0x00025DCC
		public int GetHashCode(MemberRef a)
		{
			if (a == null)
			{
				return 0;
			}
			if (!this.recursionCounter.Increment())
			{
				return 0;
			}
			if (!this.DontProjectWinMDRefs)
			{
				a = (WinMDHelpers.ToCLR(a.Module ?? this.sourceModule, a) ?? a);
			}
			int num = this.GetHashCode_MethodFieldName(a.Name);
			GenericInstSig genericInstanceType;
			if (this.SubstituteGenericParameters && (genericInstanceType = SigComparer.GetGenericInstanceType(a.Class)) != null)
			{
				this.InitializeGenericArguments();
				this.genericArguments.PushTypeArgs(genericInstanceType.GenericArguments);
				num += this.GetHashCode(a.Signature);
				this.genericArguments.PopTypeArgs();
			}
			else
			{
				num += this.GetHashCode(a.Signature);
			}
			if (this.CompareMethodFieldDeclaringType)
			{
				num += this.GetHashCode(a.Class);
			}
			this.recursionCounter.Decrement();
			return num;
		}

		// Token: 0x06000F42 RID: 3906 RVA: 0x00027C9C File Offset: 0x00025E9C
		public bool Equals(MethodSpec a, MethodSpec b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			bool result = this.Equals(a.Method, b.Method) && this.Equals(a.Instantiation, b.Instantiation);
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F43 RID: 3907 RVA: 0x00027CFC File Offset: 0x00025EFC
		public int GetHashCode(MethodSpec a)
		{
			if (a == null)
			{
				return 0;
			}
			if (!this.recursionCounter.Increment())
			{
				return 0;
			}
			SigComparerOptions oldFlags = this.SetOptions((SigComparerOptions)1024U);
			GenericInstMethodSig genericInstMethodSig = a.GenericInstMethodSig;
			if (genericInstMethodSig != null)
			{
				this.InitializeGenericArguments();
				this.genericArguments.PushMethodArgs(genericInstMethodSig.GenericArguments);
			}
			int hashCode = this.GetHashCode(a.Method);
			if (genericInstMethodSig != null)
			{
				this.genericArguments.PopMethodArgs();
			}
			this.RestoreOptions(oldFlags);
			this.recursionCounter.Decrement();
			return hashCode;
		}

		// Token: 0x06000F44 RID: 3908 RVA: 0x00027D78 File Offset: 0x00025F78
		private bool Equals(IMemberRefParent a, IMemberRefParent b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			ITypeDefOrRef a2;
			ITypeDefOrRef b2;
			bool result;
			ModuleRef moduleRef;
			ModuleRef moduleRef2;
			MethodDef a3;
			MethodDef b3;
			TypeDef a4;
			if ((a2 = (a as ITypeDefOrRef)) != null && (b2 = (b as ITypeDefOrRef)) != null)
			{
				result = this.Equals(a2, b2);
			}
			else if ((moduleRef = (a as ModuleRef)) != null & (moduleRef2 = (b as ModuleRef)) != null)
			{
				ModuleDef module = moduleRef.Module;
				ModuleDef module2 = moduleRef2.Module;
				result = (this.Equals(moduleRef, moduleRef2) && this.Equals((module != null) ? module.Assembly : null, (module2 != null) ? module2.Assembly : null));
			}
			else if ((a3 = (a as MethodDef)) != null && (b3 = (b as MethodDef)) != null)
			{
				result = this.Equals(a3, b3);
			}
			else if (moduleRef2 != null && (a4 = (a as TypeDef)) != null)
			{
				result = this.EqualsGlobal(a4, moduleRef2);
			}
			else
			{
				result = (moduleRef != null && (a4 = (b as TypeDef)) != null && this.EqualsGlobal(a4, moduleRef));
			}
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F45 RID: 3909 RVA: 0x00027E90 File Offset: 0x00026090
		private int GetHashCode(IMemberRefParent a)
		{
			if (a == null)
			{
				return 0;
			}
			if (!this.recursionCounter.Increment())
			{
				return 0;
			}
			ITypeDefOrRef a2;
			int result;
			MethodDef methodDef;
			if ((a2 = (a as ITypeDefOrRef)) != null)
			{
				result = this.GetHashCode(a2);
			}
			else if (a is ModuleRef)
			{
				result = this.GetHashCodeGlobalType();
			}
			else if ((methodDef = (a as MethodDef)) != null)
			{
				result = this.GetHashCode(methodDef.DeclaringType);
			}
			else
			{
				result = 0;
			}
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F46 RID: 3910 RVA: 0x00027F00 File Offset: 0x00026100
		public bool Equals(IField a, IField b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			FieldDef fieldDef;
			FieldDef fieldDef2;
			bool result;
			MemberRef memberRef;
			MemberRef memberRef2;
			if ((fieldDef = (a as FieldDef)) != null & (fieldDef2 = (b as FieldDef)) != null)
			{
				result = this.Equals(fieldDef, fieldDef2);
			}
			else if ((memberRef = (a as MemberRef)) != null & (memberRef2 = (b as MemberRef)) != null)
			{
				result = this.Equals(memberRef, memberRef2);
			}
			else if (fieldDef != null && memberRef2 != null)
			{
				result = this.Equals(fieldDef, memberRef2);
			}
			else
			{
				result = (fieldDef2 != null && memberRef != null && this.Equals(fieldDef2, memberRef));
			}
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F47 RID: 3911 RVA: 0x00027FB4 File Offset: 0x000261B4
		public int GetHashCode(IField a)
		{
			if (a == null)
			{
				return 0;
			}
			if (!this.recursionCounter.Increment())
			{
				return 0;
			}
			FieldDef a2;
			int result;
			MemberRef a3;
			if ((a2 = (a as FieldDef)) != null)
			{
				result = this.GetHashCode(a2);
			}
			else if ((a3 = (a as MemberRef)) != null)
			{
				result = this.GetHashCode(a3);
			}
			else
			{
				result = 0;
			}
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F48 RID: 3912 RVA: 0x0002800B File Offset: 0x0002620B
		public bool Equals(MemberRef a, FieldDef b)
		{
			return this.Equals(b, a);
		}

		// Token: 0x06000F49 RID: 3913 RVA: 0x00028018 File Offset: 0x00026218
		public bool Equals(FieldDef a, MemberRef b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			bool result = (this.PrivateScopeFieldIsComparable || !a.IsPrivateScope) && this.Equals_MethodFieldNames(a.Name, b.Name) && this.Equals(a.Signature, b.Signature) && (!this.CompareMethodFieldDeclaringType || this.Equals(a.DeclaringType, b.Class));
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F4A RID: 3914 RVA: 0x000280A8 File Offset: 0x000262A8
		public bool Equals(FieldDef a, FieldDef b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			bool result = this.Equals_MethodFieldNames(a.Name, b.Name) && this.Equals(a.Signature, b.Signature) && (!this.CompareMethodFieldDeclaringType || this.Equals(a.DeclaringType, b.DeclaringType));
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F4B RID: 3915 RVA: 0x00028128 File Offset: 0x00026328
		public int GetHashCode(FieldDef a)
		{
			if (a == null)
			{
				return 0;
			}
			if (!this.recursionCounter.Increment())
			{
				return 0;
			}
			int num = this.GetHashCode_MethodFieldName(a.Name) + this.GetHashCode(a.Signature);
			if (this.CompareMethodFieldDeclaringType)
			{
				num += this.GetHashCode(a.DeclaringType);
			}
			this.recursionCounter.Decrement();
			return num;
		}

		// Token: 0x06000F4C RID: 3916 RVA: 0x00028188 File Offset: 0x00026388
		public bool Equals(PropertyDef a, PropertyDef b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			bool result = this.Equals_PropertyNames(a.Name, b.Name) && this.Equals(a.Type, b.Type) && (!this.ComparePropertyDeclaringType || this.Equals(a.DeclaringType, b.DeclaringType));
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F4D RID: 3917 RVA: 0x00028208 File Offset: 0x00026408
		public int GetHashCode(PropertyDef a)
		{
			if (a == null)
			{
				return 0;
			}
			if (!this.recursionCounter.Increment())
			{
				return 0;
			}
			PropertySig propertySig = a.PropertySig;
			int num = this.GetHashCode_PropertyName(a.Name) + this.GetHashCode((propertySig != null) ? propertySig.RetType : null);
			if (this.ComparePropertyDeclaringType)
			{
				num += this.GetHashCode(a.DeclaringType);
			}
			this.recursionCounter.Decrement();
			return num;
		}

		// Token: 0x06000F4E RID: 3918 RVA: 0x00028274 File Offset: 0x00026474
		public bool Equals(EventDef a, EventDef b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			bool result = this.Equals_EventNames(a.Name, b.Name) && this.Equals(a.EventType, b.EventType) && (!this.CompareEventDeclaringType || this.Equals(a.DeclaringType, b.DeclaringType));
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F4F RID: 3919 RVA: 0x000282F4 File Offset: 0x000264F4
		public int GetHashCode(EventDef a)
		{
			if (a == null)
			{
				return 0;
			}
			if (!this.recursionCounter.Increment())
			{
				return 0;
			}
			int num = this.GetHashCode_EventName(a.Name) + this.GetHashCode(a.EventType);
			if (this.CompareEventDeclaringType)
			{
				num += this.GetHashCode(a.DeclaringType);
			}
			this.recursionCounter.Decrement();
			return num;
		}

		// Token: 0x06000F50 RID: 3920 RVA: 0x00028354 File Offset: 0x00026554
		private bool EqualsGlobal(TypeDef a, ModuleRef b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			bool result = a.IsGlobalModuleType && this.Equals(a.Module, b) && this.Equals(a.DefinitionAssembly, SigComparer.GetAssembly(b.Module));
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F51 RID: 3921 RVA: 0x000283BA File Offset: 0x000265BA
		private static AssemblyDef GetAssembly(ModuleDef module)
		{
			if (module == null)
			{
				return null;
			}
			return module.Assembly;
		}

		// Token: 0x06000F52 RID: 3922 RVA: 0x000283C7 File Offset: 0x000265C7
		public bool Equals(Type a, IType b)
		{
			return this.Equals(b, a);
		}

		// Token: 0x06000F53 RID: 3923 RVA: 0x000283D4 File Offset: 0x000265D4
		public bool Equals(IType a, Type b)
		{
			if (a == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			TypeDef a2;
			bool result;
			TypeRef a3;
			TypeSpec a4;
			TypeSig a5;
			if ((a2 = (a as TypeDef)) != null)
			{
				result = this.Equals(a2, b);
			}
			else if ((a3 = (a as TypeRef)) != null)
			{
				result = this.Equals(a3, b);
			}
			else if ((a4 = (a as TypeSpec)) != null)
			{
				result = this.Equals(a4, b);
			}
			else if ((a5 = (a as TypeSig)) != null)
			{
				result = this.Equals(a5, b);
			}
			else
			{
				ExportedType a6;
				result = ((a6 = (a as ExportedType)) != null && this.Equals(a6, b));
			}
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F54 RID: 3924 RVA: 0x00028470 File Offset: 0x00026670
		public bool Equals(Type a, TypeDef b)
		{
			return this.Equals(b, a);
		}

		// Token: 0x06000F55 RID: 3925 RVA: 0x0002847C File Offset: 0x0002667C
		public bool Equals(TypeDef a, Type b)
		{
			if (a == null)
			{
				return false;
			}
			if (b == null)
			{
				return a.IsGlobalModuleType;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			bool result;
			if (!this.DontProjectWinMDRefs)
			{
				TypeRef typeRef = WinMDHelpers.ToCLR(a.Module ?? this.sourceModule, a);
				if (typeRef != null)
				{
					result = this.Equals(typeRef, b);
					goto IL_AB;
				}
			}
			result = (!b.HasElementType && this.Equals_TypeNames(a.Name, b.Name) && this.Equals_TypeNamespaces(a.Namespace, b) && this.EnclosingTypeEquals(a.DeclaringType, b.DeclaringType) && (this.DontCompareTypeScope || this.Equals(a.Module, b.Module)));
			IL_AB:
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F56 RID: 3926 RVA: 0x00028540 File Offset: 0x00026740
		private bool EnclosingTypeEquals(TypeDef a, Type b)
		{
			return a == b || (a != null && b != null && this.Equals(a, b));
		}

		// Token: 0x06000F57 RID: 3927 RVA: 0x00028558 File Offset: 0x00026758
		public bool Equals(Type a, TypeRef b)
		{
			return this.Equals(b, a);
		}

		// Token: 0x06000F58 RID: 3928 RVA: 0x00028564 File Offset: 0x00026764
		public bool Equals(TypeRef a, Type b)
		{
			if (a == null)
			{
				return false;
			}
			if (b == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			if (!this.DontProjectWinMDRefs)
			{
				a = (WinMDHelpers.ToCLR(a.Module ?? this.sourceModule, a) ?? a);
			}
			IResolutionScope resolutionScope = a.ResolutionScope;
			bool result;
			TypeRef a2;
			IModule bMod;
			if (!b.IsTypeDef())
			{
				result = false;
			}
			else if (!this.Equals_TypeNames(a.Name, b.Name) || !this.Equals_TypeNamespaces(a.Namespace, b))
			{
				result = false;
			}
			else if ((a2 = (resolutionScope as TypeRef)) != null)
			{
				result = this.Equals(a2, b.DeclaringType);
			}
			else if (b.IsNested)
			{
				result = false;
			}
			else if (this.DontCompareTypeScope)
			{
				result = true;
			}
			else if ((bMod = (resolutionScope as IModule)) != null)
			{
				result = this.Equals(b, bMod, a);
			}
			else
			{
				AssemblyRef bAsm;
				result = ((bAsm = (resolutionScope as AssemblyRef)) != null && this.Equals(b.Assembly, bAsm, a));
			}
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F59 RID: 3929 RVA: 0x00028661 File Offset: 0x00026861
		private bool Equals_TypeNamespaces(UTF8String a, Type b)
		{
			return b.IsNested || this.Equals_TypeNamespaces(a, b.Namespace);
		}

		// Token: 0x06000F5A RID: 3930 RVA: 0x0002867A File Offset: 0x0002687A
		public bool Equals(Type a, TypeSpec b)
		{
			return this.Equals(b, a);
		}

		// Token: 0x06000F5B RID: 3931 RVA: 0x00028684 File Offset: 0x00026884
		public bool Equals(TypeSpec a, Type b)
		{
			return a != null && b != null && this.Equals(a.TypeSig, b);
		}

		// Token: 0x06000F5C RID: 3932 RVA: 0x0002869D File Offset: 0x0002689D
		public bool Equals(Type a, TypeSig b)
		{
			return this.Equals(b, a);
		}

		// Token: 0x06000F5D RID: 3933 RVA: 0x000286A7 File Offset: 0x000268A7
		public bool Equals(TypeSig a, Type b)
		{
			return this.Equals(a, b, false);
		}

		// Token: 0x06000F5E RID: 3934 RVA: 0x000286B4 File Offset: 0x000268B4
		private bool Equals(ITypeDefOrRef a, Type b, bool treatAsGenericInst)
		{
			TypeSpec typeSpec = a as TypeSpec;
			if (typeSpec != null)
			{
				return this.Equals(typeSpec.TypeSig, b, treatAsGenericInst);
			}
			return this.Equals(a, b);
		}

		// Token: 0x06000F5F RID: 3935 RVA: 0x000286E4 File Offset: 0x000268E4
		private static bool IsFnPtrElementType(Type a)
		{
			if (a == null || !a.HasElementType)
			{
				return false;
			}
			Type elementType = a.GetElementType();
			return elementType != null && !elementType.HasElementType && !(elementType != typeof(IntPtr)) && a.FullName.StartsWith("(fnptr)");
		}

		// Token: 0x06000F60 RID: 3936 RVA: 0x0002873C File Offset: 0x0002693C
		private bool Equals(TypeSig a, Type b, bool treatAsGenericInst)
		{
			if (a == null)
			{
				return false;
			}
			if (b == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			if (this.genericArguments != null)
			{
				a = this.genericArguments.Resolve(a);
			}
			bool flag;
			switch (a.ElementType)
			{
			case ElementType.Void:
			case ElementType.Boolean:
			case ElementType.Char:
			case ElementType.I1:
			case ElementType.U1:
			case ElementType.I2:
			case ElementType.U2:
			case ElementType.I4:
			case ElementType.U4:
			case ElementType.I8:
			case ElementType.U8:
			case ElementType.R4:
			case ElementType.R8:
			case ElementType.String:
			case ElementType.TypedByRef:
			case ElementType.I:
			case ElementType.U:
			case ElementType.Object:
				flag = this.Equals(((TypeDefOrRefSig)a).TypeDefOrRef, b, treatAsGenericInst);
				goto IL_421;
			case ElementType.Ptr:
				if (!b.IsPointer)
				{
					flag = false;
					goto IL_421;
				}
				if (SigComparer.IsFnPtrElementType(b))
				{
					a = a.Next.RemoveModifiers();
					flag = (a != null && a.ElementType == ElementType.FnPtr);
					goto IL_421;
				}
				flag = this.Equals(a.Next, b.GetElementType());
				goto IL_421;
			case ElementType.ByRef:
				if (!b.IsByRef)
				{
					flag = false;
					goto IL_421;
				}
				if (SigComparer.IsFnPtrElementType(b))
				{
					a = a.Next.RemoveModifiers();
					flag = (a != null && a.ElementType == ElementType.FnPtr);
					goto IL_421;
				}
				flag = this.Equals(a.Next, b.GetElementType());
				goto IL_421;
			case ElementType.ValueType:
			case ElementType.Class:
				flag = this.Equals((a as ClassOrValueTypeSig).TypeDefOrRef, b, treatAsGenericInst);
				goto IL_421;
			case ElementType.Var:
				flag = (b.IsGenericParameter && (long)b.GenericParameterPosition == (long)((ulong)(a as GenericSig).Number) && b.DeclaringMethod == null);
				goto IL_421;
			case ElementType.Array:
				flag = (b.IsArray && !b.IsSZArray() && (ulong)(a as ArraySig).Rank == (ulong)((long)b.GetArrayRank()) && (SigComparer.IsFnPtrElementType(b) ? ((a = a.Next.RemoveModifiers()) != null && a.ElementType == ElementType.FnPtr) : this.Equals(a.Next, b.GetElementType())));
				goto IL_421;
			case ElementType.GenericInst:
			{
				if ((!b.IsGenericType || b.IsGenericTypeDefinition) && !treatAsGenericInst)
				{
					flag = false;
					goto IL_421;
				}
				GenericInstSig genericInstSig = (GenericInstSig)a;
				if (this.SubstituteGenericParameters)
				{
					this.InitializeGenericArguments();
					this.genericArguments.PushTypeArgs(genericInstSig.GenericArguments);
					flag = this.Equals(genericInstSig.GenericType, b.GetGenericTypeDefinition());
					this.genericArguments.PopTypeArgs();
				}
				else
				{
					flag = this.Equals(genericInstSig.GenericType, b.GetGenericTypeDefinition());
				}
				flag = (flag && this.Equals(genericInstSig.GenericArguments, b.GetGenericArguments()));
				goto IL_421;
			}
			case ElementType.FnPtr:
				flag = (b == typeof(IntPtr));
				goto IL_421;
			case ElementType.SZArray:
				if (!b.IsArray || !b.IsSZArray())
				{
					flag = false;
					goto IL_421;
				}
				if (SigComparer.IsFnPtrElementType(b))
				{
					a = a.Next.RemoveModifiers();
					flag = (a != null && a.ElementType == ElementType.FnPtr);
					goto IL_421;
				}
				flag = this.Equals(a.Next, b.GetElementType());
				goto IL_421;
			case ElementType.MVar:
				flag = (b.IsGenericParameter && (long)b.GenericParameterPosition == (long)((ulong)(a as GenericSig).Number) && b.DeclaringMethod != null);
				goto IL_421;
			case ElementType.CModReqd:
			case ElementType.CModOpt:
				flag = this.Equals(a.Next, b, treatAsGenericInst);
				goto IL_421;
			case ElementType.Pinned:
				flag = this.Equals(a.Next, b, treatAsGenericInst);
				goto IL_421;
			}
			flag = false;
			IL_421:
			this.recursionCounter.Decrement();
			return flag;
		}

		// Token: 0x06000F61 RID: 3937 RVA: 0x00028B76 File Offset: 0x00026D76
		public bool Equals(Type a, ExportedType b)
		{
			return this.Equals(b, a);
		}

		// Token: 0x06000F62 RID: 3938 RVA: 0x00028B80 File Offset: 0x00026D80
		public bool Equals(ExportedType a, Type b)
		{
			if (a == null)
			{
				return false;
			}
			if (b == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			if (!this.DontProjectWinMDRefs)
			{
				a = (WinMDHelpers.ToCLR(a.Module ?? this.sourceModule, a) ?? a);
			}
			IImplementation implementation = a.Implementation;
			bool result;
			ExportedType a2;
			FileDef bFile;
			if (!b.IsTypeDef())
			{
				result = false;
			}
			else if (!this.Equals_TypeNames(a.TypeName, b.Name) || !this.Equals_TypeNamespaces(a.TypeNamespace, b))
			{
				result = false;
			}
			else if ((a2 = (implementation as ExportedType)) != null)
			{
				result = this.Equals(a2, b.DeclaringType);
			}
			else if (b.IsNested)
			{
				result = false;
			}
			else if (this.DontCompareTypeScope)
			{
				result = true;
			}
			else if ((bFile = (implementation as FileDef)) != null)
			{
				result = this.Equals(b, bFile, a);
			}
			else
			{
				AssemblyRef bAsm;
				result = ((bAsm = (implementation as AssemblyRef)) != null && this.Equals(b.Assembly, bAsm, a));
			}
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F63 RID: 3939 RVA: 0x00028C7D File Offset: 0x00026E7D
		public int GetHashCode(Type a)
		{
			return this.GetHashCode(a, false);
		}

		// Token: 0x06000F64 RID: 3940 RVA: 0x00028C88 File Offset: 0x00026E88
		public int GetHashCode(Type a, bool treatAsGenericInst)
		{
			if (a == null)
			{
				return this.GetHashCode_TypeDef(a);
			}
			if (!this.recursionCounter.Increment())
			{
				return 0;
			}
			int result;
			switch (treatAsGenericInst ? ElementType.GenericInst : a.GetElementType2())
			{
			case ElementType.Void:
			case ElementType.Boolean:
			case ElementType.Char:
			case ElementType.I1:
			case ElementType.U1:
			case ElementType.I2:
			case ElementType.U2:
			case ElementType.I4:
			case ElementType.U4:
			case ElementType.I8:
			case ElementType.U8:
			case ElementType.R4:
			case ElementType.R8:
			case ElementType.String:
			case ElementType.ValueType:
			case ElementType.Class:
			case ElementType.TypedByRef:
			case ElementType.I:
			case ElementType.U:
			case ElementType.Object:
				result = this.GetHashCode_TypeDef(a);
				goto IL_261;
			case ElementType.Ptr:
				result = 1976400808 + (SigComparer.IsFnPtrElementType(a) ? this.GetHashCode_FnPtr_SystemIntPtr() : this.GetHashCode(a.GetElementType()));
				goto IL_261;
			case ElementType.ByRef:
				result = -634749586 + (SigComparer.IsFnPtrElementType(a) ? this.GetHashCode_FnPtr_SystemIntPtr() : this.GetHashCode(a.GetElementType()));
				goto IL_261;
			case ElementType.Var:
				result = 1288450097 + a.GenericParameterPosition;
				goto IL_261;
			case ElementType.Array:
				result = -96331531 + a.GetArrayRank() + (SigComparer.IsFnPtrElementType(a) ? this.GetHashCode_FnPtr_SystemIntPtr() : this.GetHashCode(a.GetElementType()));
				goto IL_261;
			case ElementType.GenericInst:
				result = -2050514639 + this.GetHashCode(a.GetGenericTypeDefinition()) + this.GetHashCode(a.GetGenericArguments());
				goto IL_261;
			case ElementType.FnPtr:
				result = this.GetHashCode_FnPtr_SystemIntPtr();
				goto IL_261;
			case ElementType.SZArray:
				result = 871833535 + (SigComparer.IsFnPtrElementType(a) ? this.GetHashCode_FnPtr_SystemIntPtr() : this.GetHashCode(a.GetElementType()));
				goto IL_261;
			case ElementType.MVar:
				result = -990598495 + a.GenericParameterPosition;
				goto IL_261;
			case ElementType.CModReqd:
			case ElementType.CModOpt:
			case ElementType.Pinned:
				result = this.GetHashCode(a.GetElementType());
				goto IL_261;
			case ElementType.Sentinel:
				result = 68439620;
				goto IL_261;
			}
			result = 0;
			IL_261:
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F65 RID: 3941 RVA: 0x00028F04 File Offset: 0x00027104
		private int GetHashCode(IList<Type> a)
		{
			if (a == null)
			{
				return 0;
			}
			if (!this.recursionCounter.Increment())
			{
				return 0;
			}
			uint num = 0U;
			for (int i = 0; i < a.Count; i++)
			{
				num += (uint)this.GetHashCode(a[i]);
				num = (num << 13 | num >> 19);
			}
			this.recursionCounter.Decrement();
			return (int)num;
		}

		// Token: 0x06000F66 RID: 3942 RVA: 0x00028F5E File Offset: 0x0002715E
		private static int GetHashCode_ElementType_MVar(int numGenericParams)
		{
			return SigComparer.GetHashCode(numGenericParams, -990598495);
		}

		// Token: 0x06000F67 RID: 3943 RVA: 0x00028F6C File Offset: 0x0002716C
		private static int GetHashCode(int numGenericParams, int etypeHashCode)
		{
			uint num = 0U;
			for (int i = 0; i < numGenericParams; i++)
			{
				num += (uint)(etypeHashCode + i);
				num = (num << 13 | num >> 19);
			}
			return (int)num;
		}

		// Token: 0x06000F68 RID: 3944 RVA: 0x00028F98 File Offset: 0x00027198
		public int GetHashCode_TypeDef(Type a)
		{
			if (a == null)
			{
				return this.GetHashCodeGlobalType();
			}
			int num = this.GetHashCode_TypeName(a.Name);
			if (a.IsNested)
			{
				num += -1049070942;
			}
			else
			{
				num += this.GetHashCode_TypeNamespace(a.Namespace);
			}
			return num;
		}

		// Token: 0x06000F69 RID: 3945 RVA: 0x00028FE0 File Offset: 0x000271E0
		private bool Equals(IList<TypeSig> a, IList<Type> b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			bool result;
			if (a.Count != b.Count)
			{
				result = false;
			}
			else
			{
				int num = 0;
				while (num < a.Count && this.Equals(a[num], b[num]))
				{
					num++;
				}
				result = (num == a.Count);
			}
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F6A RID: 3946 RVA: 0x0002905C File Offset: 0x0002725C
		private bool Equals(ModuleDef a, Module b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (!this.MscorlibIsNotSpecial && SigComparer.IsCorLib(a) && SigComparer.IsCorLib(b))
			{
				return true;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			bool result = this.Equals(a, b) && this.Equals(a.Assembly, b.Assembly);
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F6B RID: 3947 RVA: 0x000290CA File Offset: 0x000272CA
		private bool Equals(FileDef a, Module b)
		{
			return a == b || (a != null && b != null && UTF8String.ToSystemStringOrEmpty(a.Name).Equals(b.Name, StringComparison.OrdinalIgnoreCase));
		}

		// Token: 0x06000F6C RID: 3948 RVA: 0x000290F4 File Offset: 0x000272F4
		private bool Equals(IModule a, Module b)
		{
			return a == b || (a != null && b != null && ((!this.MscorlibIsNotSpecial && SigComparer.IsCorLib(a) && SigComparer.IsCorLib(b)) || UTF8String.ToSystemStringOrEmpty(a.Name).Equals(b.ScopeName, StringComparison.OrdinalIgnoreCase)));
		}

		// Token: 0x06000F6D RID: 3949 RVA: 0x00029140 File Offset: 0x00027340
		private bool Equals(IAssembly a, Assembly b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (!this.MscorlibIsNotSpecial && SigComparer.IsCorLib(a) && SigComparer.IsCorLib(b))
			{
				return true;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			AssemblyName name = b.GetName();
			bool result = UTF8String.ToSystemStringOrEmpty(a.Name).Equals(name.Name, StringComparison.OrdinalIgnoreCase) && (!this.CompareAssemblyPublicKeyToken || PublicKeyBase.TokenEquals(a.PublicKeyOrToken, new PublicKeyToken(name.GetPublicKeyToken()))) && (!this.CompareAssemblyVersion || Utils.Equals(a.Version, name.Version)) && (!this.CompareAssemblyLocale || Utils.LocaleEquals(a.Culture, name.CultureInfo.Name));
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F6E RID: 3950 RVA: 0x00029210 File Offset: 0x00027410
		private bool DeclaringTypeEquals(IMethod a, MethodBase b)
		{
			if (!this.CompareMethodFieldDeclaringType)
			{
				return true;
			}
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			MethodDef a2;
			bool result;
			MemberRef a3;
			if ((a2 = (a as MethodDef)) != null)
			{
				result = this.DeclaringTypeEquals(a2, b);
			}
			else if ((a3 = (a as MemberRef)) != null)
			{
				result = this.DeclaringTypeEquals(a3, b);
			}
			else
			{
				MethodSpec a4;
				result = ((a4 = (a as MethodSpec)) != null && this.DeclaringTypeEquals(a4, b));
			}
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F6F RID: 3951 RVA: 0x00029291 File Offset: 0x00027491
		private bool DeclaringTypeEquals(MethodDef a, MethodBase b)
		{
			return !this.CompareMethodFieldDeclaringType || a == b || (a != null && b != null && this.Equals(a.DeclaringType, b.DeclaringType));
		}

		// Token: 0x06000F70 RID: 3952 RVA: 0x000292BD File Offset: 0x000274BD
		private bool DeclaringTypeEquals(MemberRef a, MethodBase b)
		{
			return !this.CompareMethodFieldDeclaringType || a == b || (a != null && b != null && this.Equals(a.Class, b.DeclaringType, b.Module));
		}

		// Token: 0x06000F71 RID: 3953 RVA: 0x000292EF File Offset: 0x000274EF
		private bool DeclaringTypeEquals(MethodSpec a, MethodBase b)
		{
			return !this.CompareMethodFieldDeclaringType || a == b || (a != null && b != null && this.DeclaringTypeEquals(a.Method, b));
		}

		// Token: 0x06000F72 RID: 3954 RVA: 0x00029316 File Offset: 0x00027516
		public bool Equals(MethodBase a, IMethod b)
		{
			return this.Equals(b, a);
		}

		// Token: 0x06000F73 RID: 3955 RVA: 0x00029320 File Offset: 0x00027520
		public bool Equals(IMethod a, MethodBase b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			MethodDef a2;
			bool result;
			MemberRef a3;
			if ((a2 = (a as MethodDef)) != null)
			{
				result = this.Equals(a2, b);
			}
			else if ((a3 = (a as MemberRef)) != null)
			{
				result = this.Equals(a3, b);
			}
			else
			{
				MethodSpec a4;
				result = ((a4 = (a as MethodSpec)) != null && this.Equals(a4, b));
			}
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F74 RID: 3956 RVA: 0x00029397 File Offset: 0x00027597
		public bool Equals(MethodBase a, MethodDef b)
		{
			return this.Equals(b, a);
		}

		// Token: 0x06000F75 RID: 3957 RVA: 0x000293A4 File Offset: 0x000275A4
		public bool Equals(MethodDef a, MethodBase b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			bool result;
			if (!this.DontProjectWinMDRefs)
			{
				MemberRef memberRef = WinMDHelpers.ToCLR(a.Module ?? this.sourceModule, a);
				if (memberRef != null)
				{
					result = this.Equals(memberRef, b);
					goto IL_C3;
				}
			}
			MethodSig methodSig = a.MethodSig;
			result = (this.Equals_MethodFieldNames(a.Name, b.Name) && methodSig != null && ((methodSig.Generic && b.IsGenericMethodDefinition && b.IsGenericMethod) || (!methodSig.Generic && !b.IsGenericMethodDefinition && !b.IsGenericMethod)) && this.Equals(methodSig, b) && (!this.CompareMethodFieldDeclaringType || this.Equals(a.DeclaringType, b.DeclaringType)));
			IL_C3:
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F76 RID: 3958 RVA: 0x00029480 File Offset: 0x00027680
		public bool Equals(MethodBase a, MethodSig b)
		{
			return this.Equals(b, a);
		}

		// Token: 0x06000F77 RID: 3959 RVA: 0x0002948C File Offset: 0x0002768C
		public bool Equals(MethodSig a, MethodBase b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			bool result = SigComparer.Equals(a.GetCallingConvention(), b) && (this.DontCompareReturnType || this.ReturnTypeEquals(a.RetType, b)) && this.Equals(a.Params, b.GetParameters(), b.DeclaringType) && (!a.Generic || (ulong)a.GenParamCount == (ulong)((long)b.GetGenericArguments().Length));
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F78 RID: 3960 RVA: 0x00029520 File Offset: 0x00027720
		public bool Equals(MethodBase a, MemberRef b)
		{
			return this.Equals(b, a);
		}

		// Token: 0x06000F79 RID: 3961 RVA: 0x0002952C File Offset: 0x0002772C
		public bool Equals(MemberRef a, MethodBase b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			if (!this.DontProjectWinMDRefs)
			{
				a = (WinMDHelpers.ToCLR(a.Module ?? this.sourceModule, a) ?? a);
			}
			bool flag;
			if (b.IsGenericMethod && !b.IsGenericMethodDefinition)
			{
				flag = (a.IsMethodRef && a.MethodSig.Generic);
				SigComparerOptions oldFlags = this.ClearOptions(SigComparerOptions.CompareMethodFieldDeclaringType);
				flag = (flag && this.Equals(a, b.Module.ResolveMethod(b.MetadataToken)));
				this.RestoreOptions(oldFlags);
				flag = (flag && this.DeclaringTypeEquals(a, b));
				flag = (flag && SigComparer.GenericMethodArgsEquals((int)a.MethodSig.GenParamCount, b.GetGenericArguments()));
			}
			else
			{
				MethodSig methodSig = a.MethodSig;
				flag = (this.Equals_MethodFieldNames(a.Name, b.Name) && methodSig != null && ((methodSig.Generic && b.IsGenericMethodDefinition && b.IsGenericMethod) || (!methodSig.Generic && !b.IsGenericMethodDefinition && !b.IsGenericMethod)));
				GenericInstSig genericInstanceType;
				if (this.SubstituteGenericParameters && (genericInstanceType = SigComparer.GetGenericInstanceType(a.Class)) != null)
				{
					this.InitializeGenericArguments();
					this.genericArguments.PushTypeArgs(genericInstanceType.GenericArguments);
					flag = (flag && this.Equals(methodSig, b));
					this.genericArguments.PopTypeArgs();
				}
				else
				{
					flag = (flag && this.Equals(methodSig, b));
				}
				flag = (flag && (!this.CompareMethodFieldDeclaringType || this.Equals(a.Class, b.DeclaringType, b.Module)));
			}
			this.recursionCounter.Decrement();
			return flag;
		}

		// Token: 0x06000F7A RID: 3962 RVA: 0x000296EC File Offset: 0x000278EC
		private static bool GenericMethodArgsEquals(int numMethodArgs, IList<Type> methodGenArgs)
		{
			if (numMethodArgs != methodGenArgs.Count)
			{
				return false;
			}
			for (int i = 0; i < numMethodArgs; i++)
			{
				if (methodGenArgs[i].GetElementType2() != ElementType.MVar)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000F7B RID: 3963 RVA: 0x00029724 File Offset: 0x00027924
		private bool Equals(IMemberRefParent a, Type b, Module bModule)
		{
			if (a == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			ITypeDefOrRef a2;
			bool result;
			ModuleRef moduleRef;
			MethodDef methodDef;
			if ((a2 = (a as ITypeDefOrRef)) != null)
			{
				result = this.Equals(a2, b);
			}
			else if ((moduleRef = (a as ModuleRef)) != null)
			{
				ModuleDef module = moduleRef.Module;
				result = (b == null && this.Equals(moduleRef, bModule) && this.Equals((module != null) ? module.Assembly : null, bModule.Assembly));
			}
			else if ((methodDef = (a as MethodDef)) != null)
			{
				result = this.Equals(methodDef.DeclaringType, b);
			}
			else
			{
				TypeDef typeDef;
				result = (b == null && (typeDef = (a as TypeDef)) != null && typeDef.IsGlobalModuleType);
			}
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F7C RID: 3964 RVA: 0x000297D9 File Offset: 0x000279D9
		public bool Equals(MethodBase a, MethodSpec b)
		{
			return this.Equals(b, a);
		}

		// Token: 0x06000F7D RID: 3965 RVA: 0x000297E4 File Offset: 0x000279E4
		public bool Equals(MethodSpec a, MethodBase b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			bool flag = b.IsGenericMethod && !b.IsGenericMethodDefinition;
			SigComparerOptions oldFlags = this.ClearOptions(SigComparerOptions.CompareMethodFieldDeclaringType);
			bool flag2 = flag && this.Equals(a.Method, b.Module.ResolveMethod(b.MetadataToken));
			this.RestoreOptions(oldFlags);
			bool flag3 = flag2 && this.DeclaringTypeEquals(a.Method, b);
			GenericInstMethodSig genericInstMethodSig = a.GenericInstMethodSig;
			bool result = flag3 && genericInstMethodSig != null && this.Equals(genericInstMethodSig.GenericArguments, b.GetGenericArguments());
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F7E RID: 3966 RVA: 0x00029894 File Offset: 0x00027A94
		public int GetHashCode(MethodBase a)
		{
			if (a == null)
			{
				return 0;
			}
			if (!this.recursionCounter.Increment())
			{
				return 0;
			}
			int num = this.GetHashCode_MethodFieldName(a.Name) + this.GetHashCode_MethodSig(a);
			if (this.CompareMethodFieldDeclaringType)
			{
				num += this.GetHashCode(a.DeclaringType);
			}
			this.recursionCounter.Decrement();
			return num;
		}

		// Token: 0x06000F7F RID: 3967 RVA: 0x000298F0 File Offset: 0x00027AF0
		private int GetHashCode_MethodSig(MethodBase a)
		{
			if (a == null)
			{
				return 0;
			}
			if (!this.recursionCounter.Increment())
			{
				return 0;
			}
			int num = SigComparer.GetHashCode_CallingConvention(a.CallingConvention, a.IsGenericMethod) + this.GetHashCode(a.GetParameters(), a.DeclaringType);
			if (!this.DontCompareReturnType)
			{
				num += this.GetHashCode_ReturnType(a);
			}
			if (a.IsGenericMethod)
			{
				num += SigComparer.GetHashCode_ElementType_MVar(a.GetGenericArguments().Length);
			}
			this.recursionCounter.Decrement();
			return num;
		}

		// Token: 0x06000F80 RID: 3968 RVA: 0x0002996C File Offset: 0x00027B6C
		private int GetHashCode(IList<ParameterInfo> a, Type declaringType)
		{
			if (a == null)
			{
				return 0;
			}
			if (!this.recursionCounter.Increment())
			{
				return 0;
			}
			uint num = 0U;
			for (int i = 0; i < a.Count; i++)
			{
				num += (uint)this.GetHashCode(a[i], declaringType);
				num = (num << 13 | num >> 19);
			}
			this.recursionCounter.Decrement();
			return (int)num;
		}

		// Token: 0x06000F81 RID: 3969 RVA: 0x000299C8 File Offset: 0x00027BC8
		private int GetHashCode_ReturnType(MethodBase a)
		{
			MethodInfo methodInfo = a as MethodInfo;
			if (methodInfo != null)
			{
				return this.GetHashCode(methodInfo.ReturnParameter, a.DeclaringType);
			}
			return this.GetHashCode(typeof(void));
		}

		// Token: 0x06000F82 RID: 3970 RVA: 0x00029A02 File Offset: 0x00027C02
		private int GetHashCode(ParameterInfo a, Type declaringType)
		{
			return this.GetHashCode(a.ParameterType, declaringType.MustTreatTypeAsGenericInstType(a.ParameterType));
		}

		// Token: 0x06000F83 RID: 3971 RVA: 0x00029A1C File Offset: 0x00027C1C
		private int GetHashCode(Type a, Type declaringType)
		{
			return this.GetHashCode(a, declaringType.MustTreatTypeAsGenericInstType(a));
		}

		// Token: 0x06000F84 RID: 3972 RVA: 0x00029A2C File Offset: 0x00027C2C
		private static bool Equals(CallingConvention a, MethodBase b)
		{
			CallingConventions callingConvention = b.CallingConvention;
			if ((a & CallingConvention.Generic) > CallingConvention.Default != b.IsGenericMethod)
			{
				return false;
			}
			if ((a & CallingConvention.HasThis) > CallingConvention.Default != (callingConvention & CallingConventions.HasThis) > (CallingConventions)0)
			{
				return false;
			}
			if ((a & CallingConvention.ExplicitThis) > CallingConvention.Default != (callingConvention & CallingConventions.ExplicitThis) > (CallingConventions)0)
			{
				return false;
			}
			CallingConvention callingConvention2 = a & CallingConvention.Mask;
			switch (callingConvention & CallingConventions.Any)
			{
			case CallingConventions.Standard:
				if (callingConvention2 == CallingConvention.VarArg || callingConvention2 == CallingConvention.NativeVarArg)
				{
					return false;
				}
				break;
			case CallingConventions.VarArgs:
				if (callingConvention2 != CallingConvention.VarArg && callingConvention2 != CallingConvention.NativeVarArg)
				{
					return false;
				}
				break;
			}
			return true;
		}

		// Token: 0x06000F85 RID: 3973 RVA: 0x00029AAC File Offset: 0x00027CAC
		private static int GetHashCode_CallingConvention(CallingConventions a, bool isGeneric)
		{
			CallingConvention callingConvention = CallingConvention.Default;
			if (isGeneric)
			{
				callingConvention |= CallingConvention.Generic;
			}
			if ((a & CallingConventions.HasThis) != (CallingConventions)0)
			{
				callingConvention |= CallingConvention.HasThis;
			}
			if ((a & CallingConventions.ExplicitThis) != (CallingConventions)0)
			{
				callingConvention |= CallingConvention.ExplicitThis;
			}
			return (int)callingConvention;
		}

		// Token: 0x06000F86 RID: 3974 RVA: 0x00029ADC File Offset: 0x00027CDC
		private bool ReturnTypeEquals(TypeSig a, MethodBase b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			MethodInfo methodInfo = b as MethodInfo;
			bool result;
			if (methodInfo != null)
			{
				result = this.Equals(a, methodInfo.ReturnParameter, b.DeclaringType);
			}
			else
			{
				result = (b is ConstructorInfo && SigComparer.IsSystemVoid(a));
			}
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F87 RID: 3975 RVA: 0x00029B45 File Offset: 0x00027D45
		private static bool IsSystemVoid(TypeSig a)
		{
			return a.RemovePinnedAndModifiers().GetElementType() == ElementType.Void;
		}

		// Token: 0x06000F88 RID: 3976 RVA: 0x00029B58 File Offset: 0x00027D58
		private bool Equals(IList<TypeSig> a, IList<ParameterInfo> b, Type declaringType)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			bool result;
			if (a.Count != b.Count)
			{
				result = false;
			}
			else
			{
				int num = 0;
				while (num < a.Count && this.Equals(a[num], b[num], declaringType))
				{
					num++;
				}
				result = (num == a.Count);
			}
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F89 RID: 3977 RVA: 0x00029BD4 File Offset: 0x00027DD4
		private bool Equals(TypeSig a, ParameterInfo b, Type declaringType)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			TypeSig a2;
			bool result = this.ModifiersEquals(a, b.GetRequiredCustomModifiers(), b.GetOptionalCustomModifiers(), out a2) && this.Equals(a2, b.ParameterType, declaringType.MustTreatTypeAsGenericInstType(b.ParameterType));
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F8A RID: 3978 RVA: 0x00029C3C File Offset: 0x00027E3C
		private bool ModifiersEquals(TypeSig a, IList<Type> reqMods2, IList<Type> optMods2, out TypeSig aAfterModifiers)
		{
			aAfterModifiers = a;
			if (!(a is ModifierSig))
			{
				return reqMods2.Count == 0 && optMods2.Count == 0;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			List<ITypeDefOrRef> list = new List<ITypeDefOrRef>(reqMods2.Count);
			List<ITypeDefOrRef> list2 = new List<ITypeDefOrRef>(optMods2.Count);
			for (;;)
			{
				ModifierSig modifierSig = aAfterModifiers as ModifierSig;
				if (modifierSig == null)
				{
					break;
				}
				if (modifierSig is CModOptSig)
				{
					list2.Add(modifierSig.Modifier);
				}
				else
				{
					list.Add(modifierSig.Modifier);
				}
				aAfterModifiers = aAfterModifiers.Next;
			}
			list2.Reverse();
			list.Reverse();
			bool result = list.Count == reqMods2.Count && list2.Count == optMods2.Count && this.ModifiersEquals(list, reqMods2) && this.ModifiersEquals(list2, optMods2);
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F8B RID: 3979 RVA: 0x00029D14 File Offset: 0x00027F14
		private bool ModifiersEquals(IList<ITypeDefOrRef> a, IList<Type> b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			bool result;
			if (a.Count != b.Count)
			{
				result = false;
			}
			else
			{
				int num = 0;
				while (num < b.Count && this.Equals(a[num], b[num]))
				{
					num++;
				}
				result = (num == b.Count);
			}
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F8C RID: 3980 RVA: 0x00029D8D File Offset: 0x00027F8D
		public bool Equals(FieldInfo a, IField b)
		{
			return this.Equals(b, a);
		}

		// Token: 0x06000F8D RID: 3981 RVA: 0x00029D98 File Offset: 0x00027F98
		public bool Equals(IField a, FieldInfo b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			FieldDef a2;
			bool result;
			if ((a2 = (a as FieldDef)) != null)
			{
				result = this.Equals(a2, b);
			}
			else
			{
				MemberRef a3;
				result = ((a3 = (a as MemberRef)) != null && this.Equals(a3, b));
			}
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F8E RID: 3982 RVA: 0x00029DFA File Offset: 0x00027FFA
		public bool Equals(FieldInfo a, FieldDef b)
		{
			return this.Equals(b, a);
		}

		// Token: 0x06000F8F RID: 3983 RVA: 0x00029E04 File Offset: 0x00028004
		public bool Equals(FieldDef a, FieldInfo b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			bool result = this.Equals_MethodFieldNames(a.Name, b.Name) && this.Equals(a.FieldSig, b) && (!this.CompareMethodFieldDeclaringType || this.Equals(a.DeclaringType, b.DeclaringType));
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F90 RID: 3984 RVA: 0x00029E7C File Offset: 0x0002807C
		private bool Equals(FieldSig a, FieldInfo b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			TypeSig a2;
			bool result = this.ModifiersEquals(a.Type, b.GetRequiredCustomModifiers(), b.GetOptionalCustomModifiers(), out a2) && this.Equals(a2, b.FieldType, b.DeclaringType.MustTreatTypeAsGenericInstType(b.FieldType));
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F91 RID: 3985 RVA: 0x00029EEE File Offset: 0x000280EE
		public bool Equals(FieldInfo a, MemberRef b)
		{
			return this.Equals(b, a);
		}

		// Token: 0x06000F92 RID: 3986 RVA: 0x00029EF8 File Offset: 0x000280F8
		public bool Equals(MemberRef a, FieldInfo b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			bool flag = this.Equals_MethodFieldNames(a.Name, b.Name);
			GenericInstSig genericInstanceType;
			if (this.SubstituteGenericParameters && (genericInstanceType = SigComparer.GetGenericInstanceType(a.Class)) != null)
			{
				this.InitializeGenericArguments();
				this.genericArguments.PushTypeArgs(genericInstanceType.GenericArguments);
				flag = (flag && this.Equals(a.FieldSig, b));
				this.genericArguments.PopTypeArgs();
			}
			else
			{
				flag = (flag && this.Equals(a.FieldSig, b));
			}
			flag = (flag && (!this.CompareMethodFieldDeclaringType || this.Equals(a.Class, b.DeclaringType, b.Module)));
			this.recursionCounter.Decrement();
			return flag;
		}

		// Token: 0x06000F93 RID: 3987 RVA: 0x00029FD0 File Offset: 0x000281D0
		public int GetHashCode(FieldInfo a)
		{
			if (a == null)
			{
				return 0;
			}
			if (!this.recursionCounter.Increment())
			{
				return 0;
			}
			int num = this.GetHashCode_MethodFieldName(a.Name) + this.GetHashCode_FieldSig(a);
			if (this.CompareMethodFieldDeclaringType)
			{
				num += this.GetHashCode(a.DeclaringType);
			}
			this.recursionCounter.Decrement();
			return num;
		}

		// Token: 0x06000F94 RID: 3988 RVA: 0x0002A029 File Offset: 0x00028229
		private int GetHashCode_FieldSig(FieldInfo a)
		{
			if (a == null)
			{
				return 0;
			}
			if (!this.recursionCounter.Increment())
			{
				return 0;
			}
			int result = SigComparer.GetHashCode_CallingConvention((CallingConventions)0, false) + this.GetHashCode(a.FieldType, a.DeclaringType);
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F95 RID: 3989 RVA: 0x0002A064 File Offset: 0x00028264
		public bool Equals(PropertyDef a, PropertyInfo b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			bool result = this.Equals_PropertyNames(a.Name, b.Name) && this.Equals(a.PropertySig, b) && (!this.ComparePropertyDeclaringType || this.Equals(a.DeclaringType, b.DeclaringType));
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F96 RID: 3990 RVA: 0x0002A0DC File Offset: 0x000282DC
		private bool Equals(PropertySig a, PropertyInfo b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			TypeSig a2;
			bool result = this.ModifiersEquals(a.RetType, b.GetRequiredCustomModifiers(), b.GetOptionalCustomModifiers(), out a2) && this.Equals(a2, b.PropertyType, b.DeclaringType.MustTreatTypeAsGenericInstType(b.PropertyType));
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F97 RID: 3991 RVA: 0x0002A150 File Offset: 0x00028350
		public int GetHashCode(PropertyInfo a)
		{
			if (a == null)
			{
				return 0;
			}
			if (!this.recursionCounter.Increment())
			{
				return 0;
			}
			int num = this.GetHashCode_PropertyName(a.Name) + this.GetHashCode(a.PropertyType, a.DeclaringType);
			if (this.ComparePropertyDeclaringType)
			{
				num += this.GetHashCode(a.DeclaringType);
			}
			this.recursionCounter.Decrement();
			return num;
		}

		// Token: 0x06000F98 RID: 3992 RVA: 0x0002A1B4 File Offset: 0x000283B4
		public bool Equals(EventDef a, EventInfo b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			bool result = this.Equals_EventNames(a.Name, b.Name) && this.Equals(a.EventType, b.EventHandlerType, b.DeclaringType.MustTreatTypeAsGenericInstType(b.EventHandlerType)) && (!this.CompareEventDeclaringType || this.Equals(a.DeclaringType, b.DeclaringType));
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000F99 RID: 3993 RVA: 0x0002A244 File Offset: 0x00028444
		public int GetHashCode(EventInfo a)
		{
			if (a == null)
			{
				return 0;
			}
			if (!this.recursionCounter.Increment())
			{
				return 0;
			}
			int num = this.GetHashCode_EventName(a.Name) + this.GetHashCode(a.EventHandlerType, a.DeclaringType);
			if (this.CompareEventDeclaringType)
			{
				num += this.GetHashCode(a.DeclaringType);
			}
			this.recursionCounter.Decrement();
			return num;
		}

		// Token: 0x06000F9A RID: 3994 RVA: 0x0002A2A8 File Offset: 0x000284A8
		public override string ToString()
		{
			return string.Format("{0} - {1}", this.recursionCounter, this.options);
		}

		// Token: 0x040004D1 RID: 1233
		private const SigComparerOptions SigComparerOptions_SubstituteGenericParameters = (SigComparerOptions)1024U;

		// Token: 0x040004D2 RID: 1234
		private const int HASHCODE_MAGIC_GLOBAL_TYPE = 1654396648;

		// Token: 0x040004D3 RID: 1235
		private const int HASHCODE_MAGIC_NESTED_TYPE = -1049070942;

		// Token: 0x040004D4 RID: 1236
		private const int HASHCODE_MAGIC_ET_MODULE = -299744851;

		// Token: 0x040004D5 RID: 1237
		private const int HASHCODE_MAGIC_ET_VALUEARRAY = -674970533;

		// Token: 0x040004D6 RID: 1238
		private const int HASHCODE_MAGIC_ET_GENERICINST = -2050514639;

		// Token: 0x040004D7 RID: 1239
		private const int HASHCODE_MAGIC_ET_VAR = 1288450097;

		// Token: 0x040004D8 RID: 1240
		private const int HASHCODE_MAGIC_ET_MVAR = -990598495;

		// Token: 0x040004D9 RID: 1241
		private const int HASHCODE_MAGIC_ET_ARRAY = -96331531;

		// Token: 0x040004DA RID: 1242
		private const int HASHCODE_MAGIC_ET_SZARRAY = 871833535;

		// Token: 0x040004DB RID: 1243
		private const int HASHCODE_MAGIC_ET_BYREF = -634749586;

		// Token: 0x040004DC RID: 1244
		private const int HASHCODE_MAGIC_ET_PTR = 1976400808;

		// Token: 0x040004DD RID: 1245
		private const int HASHCODE_MAGIC_ET_SENTINEL = 68439620;

		// Token: 0x040004DE RID: 1246
		private RecursionCounter recursionCounter;

		// Token: 0x040004DF RID: 1247
		private SigComparerOptions options;

		// Token: 0x040004E0 RID: 1248
		private GenericArguments genericArguments;

		// Token: 0x040004E1 RID: 1249
		private readonly ModuleDef sourceModule;
	}
}
