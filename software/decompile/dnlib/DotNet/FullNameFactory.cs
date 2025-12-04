using System;
using System.Collections.Generic;
using System.Text;

namespace dnlib.DotNet
{
	// Token: 0x0200008A RID: 138
	public struct FullNameFactory
	{
		// Token: 0x060006BB RID: 1723 RVA: 0x000124EA File Offset: 0x000106EA
		public static bool MustUseAssemblyName(ModuleDef module, IType type)
		{
			return FullNameFactory.MustUseAssemblyName(module, type, true);
		}

		// Token: 0x060006BC RID: 1724 RVA: 0x000124F4 File Offset: 0x000106F4
		public static bool MustUseAssemblyName(ModuleDef module, IType type, bool allowCorlib)
		{
			TypeDef typeDef = type as TypeDef;
			if (typeDef != null)
			{
				return typeDef.Module != module;
			}
			TypeRef typeRef = type as TypeRef;
			return typeRef == null || (typeRef.ResolutionScope != AssemblyRef.CurrentAssembly && (!allowCorlib || !typeRef.DefinitionAssembly.IsCorLib() || module.Find(typeRef) != null));
		}

		// Token: 0x060006BD RID: 1725 RVA: 0x00012554 File Offset: 0x00010754
		public static string FullName(IType type, bool isReflection, IFullNameFactoryHelper helper, StringBuilder sb)
		{
			return FullNameFactory.FullNameSB(type, isReflection, helper, sb).ToString();
		}

		// Token: 0x060006BE RID: 1726 RVA: 0x00012564 File Offset: 0x00010764
		public static StringBuilder FullNameSB(IType type, bool isReflection, IFullNameFactoryHelper helper, StringBuilder sb)
		{
			TypeDef typeDef = type as TypeDef;
			if (typeDef != null)
			{
				return FullNameFactory.FullNameSB(typeDef, isReflection, helper, sb);
			}
			TypeRef typeRef = type as TypeRef;
			if (typeRef != null)
			{
				return FullNameFactory.FullNameSB(typeRef, isReflection, helper, sb);
			}
			TypeSpec typeSpec = type as TypeSpec;
			if (typeSpec != null)
			{
				return FullNameFactory.FullNameSB(typeSpec, isReflection, helper, sb);
			}
			TypeSig typeSig = type as TypeSig;
			if (typeSig != null)
			{
				return FullNameFactory.FullNameSB(typeSig, isReflection, helper, null, null, sb);
			}
			ExportedType exportedType = type as ExportedType;
			if (exportedType != null)
			{
				return FullNameFactory.FullNameSB(exportedType, isReflection, helper, sb);
			}
			return sb ?? new StringBuilder();
		}

		// Token: 0x060006BF RID: 1727 RVA: 0x000125E4 File Offset: 0x000107E4
		public static string Name(IType type, bool isReflection, StringBuilder sb)
		{
			return FullNameFactory.NameSB(type, isReflection, sb).ToString();
		}

		// Token: 0x060006C0 RID: 1728 RVA: 0x000125F4 File Offset: 0x000107F4
		public static StringBuilder NameSB(IType type, bool isReflection, StringBuilder sb)
		{
			TypeDef typeDef = type as TypeDef;
			if (typeDef != null)
			{
				return FullNameFactory.NameSB(typeDef, isReflection, sb);
			}
			TypeRef typeRef = type as TypeRef;
			if (typeRef != null)
			{
				return FullNameFactory.NameSB(typeRef, isReflection, sb);
			}
			TypeSpec typeSpec = type as TypeSpec;
			if (typeSpec != null)
			{
				return FullNameFactory.NameSB(typeSpec, isReflection, sb);
			}
			TypeSig typeSig = type as TypeSig;
			if (typeSig != null)
			{
				return FullNameFactory.NameSB(typeSig, false, sb);
			}
			ExportedType exportedType = type as ExportedType;
			if (exportedType != null)
			{
				return FullNameFactory.NameSB(exportedType, isReflection, sb);
			}
			return sb ?? new StringBuilder();
		}

		// Token: 0x060006C1 RID: 1729 RVA: 0x0001266D File Offset: 0x0001086D
		public static string Namespace(IType type, bool isReflection, StringBuilder sb)
		{
			return FullNameFactory.NamespaceSB(type, isReflection, sb).ToString();
		}

		// Token: 0x060006C2 RID: 1730 RVA: 0x0001267C File Offset: 0x0001087C
		public static StringBuilder NamespaceSB(IType type, bool isReflection, StringBuilder sb)
		{
			TypeDef typeDef = type as TypeDef;
			if (typeDef != null)
			{
				return FullNameFactory.NamespaceSB(typeDef, isReflection, sb);
			}
			TypeRef typeRef = type as TypeRef;
			if (typeRef != null)
			{
				return FullNameFactory.NamespaceSB(typeRef, isReflection, sb);
			}
			TypeSpec typeSpec = type as TypeSpec;
			if (typeSpec != null)
			{
				return FullNameFactory.NamespaceSB(typeSpec, isReflection, sb);
			}
			TypeSig typeSig = type as TypeSig;
			if (typeSig != null)
			{
				return FullNameFactory.NamespaceSB(typeSig, false, sb);
			}
			ExportedType exportedType = type as ExportedType;
			if (exportedType != null)
			{
				return FullNameFactory.NamespaceSB(exportedType, isReflection, sb);
			}
			return sb ?? new StringBuilder();
		}

		// Token: 0x060006C3 RID: 1731 RVA: 0x000126F5 File Offset: 0x000108F5
		public static string AssemblyQualifiedName(IType type, IFullNameFactoryHelper helper = null, StringBuilder sb = null)
		{
			return FullNameFactory.AssemblyQualifiedNameSB(type, helper, sb).ToString();
		}

		// Token: 0x060006C4 RID: 1732 RVA: 0x00012704 File Offset: 0x00010904
		public static StringBuilder AssemblyQualifiedNameSB(IType type, IFullNameFactoryHelper helper, StringBuilder sb)
		{
			TypeDef typeDef = type as TypeDef;
			if (typeDef != null)
			{
				return FullNameFactory.AssemblyQualifiedNameSB(typeDef, helper, sb);
			}
			TypeRef typeRef = type as TypeRef;
			if (typeRef != null)
			{
				return FullNameFactory.AssemblyQualifiedNameSB(typeRef, helper, sb);
			}
			TypeSpec typeSpec = type as TypeSpec;
			if (typeSpec != null)
			{
				return FullNameFactory.AssemblyQualifiedNameSB(typeSpec, helper, sb);
			}
			TypeSig typeSig = type as TypeSig;
			if (typeSig != null)
			{
				return FullNameFactory.AssemblyQualifiedNameSB(typeSig, helper, sb);
			}
			ExportedType exportedType = type as ExportedType;
			if (exportedType != null)
			{
				return FullNameFactory.AssemblyQualifiedNameSB(exportedType, helper, sb);
			}
			return sb ?? new StringBuilder();
		}

		// Token: 0x060006C5 RID: 1733 RVA: 0x0001277D File Offset: 0x0001097D
		public static string PropertyFullName(string declaringType, UTF8String name, CallingConventionSig propertySig, IList<TypeSig> typeGenArgs = null, StringBuilder sb = null)
		{
			return FullNameFactory.PropertyFullNameSB(declaringType, name, propertySig, typeGenArgs, sb).ToString();
		}

		// Token: 0x060006C6 RID: 1734 RVA: 0x00012790 File Offset: 0x00010990
		public static StringBuilder PropertyFullNameSB(string declaringType, UTF8String name, CallingConventionSig propertySig, IList<TypeSig> typeGenArgs, StringBuilder sb)
		{
			FullNameFactory fullNameFactory = new FullNameFactory(false, null, sb);
			if (typeGenArgs != null)
			{
				fullNameFactory.genericArguments = new GenericArguments();
				fullNameFactory.genericArguments.PushTypeArgs(typeGenArgs);
			}
			fullNameFactory.CreatePropertyFullName(declaringType, name, propertySig);
			return fullNameFactory.sb ?? new StringBuilder();
		}

		// Token: 0x060006C7 RID: 1735 RVA: 0x000127DC File Offset: 0x000109DC
		public static string EventFullName(string declaringType, UTF8String name, ITypeDefOrRef typeDefOrRef, IList<TypeSig> typeGenArgs = null, StringBuilder sb = null)
		{
			return FullNameFactory.EventFullNameSB(declaringType, name, typeDefOrRef, typeGenArgs, sb).ToString();
		}

		// Token: 0x060006C8 RID: 1736 RVA: 0x000127F0 File Offset: 0x000109F0
		public static StringBuilder EventFullNameSB(string declaringType, UTF8String name, ITypeDefOrRef typeDefOrRef, IList<TypeSig> typeGenArgs, StringBuilder sb)
		{
			FullNameFactory fullNameFactory = new FullNameFactory(false, null, sb);
			if (typeGenArgs != null)
			{
				fullNameFactory.genericArguments = new GenericArguments();
				fullNameFactory.genericArguments.PushTypeArgs(typeGenArgs);
			}
			fullNameFactory.CreateEventFullName(declaringType, name, typeDefOrRef);
			return fullNameFactory.sb ?? new StringBuilder();
		}

		// Token: 0x060006C9 RID: 1737 RVA: 0x0001283C File Offset: 0x00010A3C
		public static string FieldFullName(string declaringType, string name, FieldSig fieldSig, IList<TypeSig> typeGenArgs = null, StringBuilder sb = null)
		{
			return FullNameFactory.FieldFullNameSB(declaringType, name, fieldSig, typeGenArgs, sb).ToString();
		}

		// Token: 0x060006CA RID: 1738 RVA: 0x00012850 File Offset: 0x00010A50
		public static StringBuilder FieldFullNameSB(string declaringType, string name, FieldSig fieldSig, IList<TypeSig> typeGenArgs, StringBuilder sb)
		{
			FullNameFactory fullNameFactory = new FullNameFactory(false, null, sb);
			if (typeGenArgs != null)
			{
				fullNameFactory.genericArguments = new GenericArguments();
				fullNameFactory.genericArguments.PushTypeArgs(typeGenArgs);
			}
			fullNameFactory.CreateFieldFullName(declaringType, name, fieldSig);
			return fullNameFactory.sb ?? new StringBuilder();
		}

		// Token: 0x060006CB RID: 1739 RVA: 0x0001289C File Offset: 0x00010A9C
		public static string MethodFullName(string declaringType, string name, MethodSig methodSig, IList<TypeSig> typeGenArgs = null, IList<TypeSig> methodGenArgs = null, MethodDef gppMethod = null, StringBuilder sb = null)
		{
			return FullNameFactory.MethodFullNameSB(declaringType, name, methodSig, typeGenArgs, methodGenArgs, gppMethod, sb).ToString();
		}

		// Token: 0x060006CC RID: 1740 RVA: 0x000128B4 File Offset: 0x00010AB4
		public static StringBuilder MethodFullNameSB(string declaringType, string name, MethodSig methodSig, IList<TypeSig> typeGenArgs, IList<TypeSig> methodGenArgs, MethodDef gppMethod, StringBuilder sb)
		{
			FullNameFactory fullNameFactory = new FullNameFactory(false, null, sb);
			if (typeGenArgs != null || methodGenArgs != null)
			{
				fullNameFactory.genericArguments = new GenericArguments();
			}
			if (typeGenArgs != null)
			{
				fullNameFactory.genericArguments.PushTypeArgs(typeGenArgs);
			}
			if (methodGenArgs != null)
			{
				fullNameFactory.genericArguments.PushMethodArgs(methodGenArgs);
			}
			fullNameFactory.CreateMethodFullName(declaringType, name, methodSig, gppMethod);
			return fullNameFactory.sb ?? new StringBuilder();
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x0001291A File Offset: 0x00010B1A
		public static string MethodBaseSigFullName(MethodBaseSig sig, StringBuilder sb = null)
		{
			return FullNameFactory.MethodBaseSigFullNameSB(sig, sb).ToString();
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x00012928 File Offset: 0x00010B28
		public static StringBuilder MethodBaseSigFullNameSB(MethodBaseSig sig, StringBuilder sb)
		{
			FullNameFactory fullNameFactory = new FullNameFactory(false, null, sb);
			fullNameFactory.CreateMethodFullName(null, null, sig, null);
			return fullNameFactory.sb ?? new StringBuilder();
		}

		// Token: 0x060006CF RID: 1743 RVA: 0x00012959 File Offset: 0x00010B59
		public static string MethodBaseSigFullName(string declType, string name, MethodBaseSig sig, MethodDef gppMethod, StringBuilder sb = null)
		{
			return FullNameFactory.MethodBaseSigFullNameSB(declType, name, sig, gppMethod, sb).ToString();
		}

		// Token: 0x060006D0 RID: 1744 RVA: 0x0001296C File Offset: 0x00010B6C
		public static StringBuilder MethodBaseSigFullNameSB(string declType, string name, MethodBaseSig sig, MethodDef gppMethod, StringBuilder sb)
		{
			FullNameFactory fullNameFactory = new FullNameFactory(false, null, sb);
			fullNameFactory.CreateMethodFullName(declType, name, sig, gppMethod);
			return fullNameFactory.sb ?? new StringBuilder();
		}

		// Token: 0x060006D1 RID: 1745 RVA: 0x0001299E File Offset: 0x00010B9E
		public static string Namespace(TypeRef typeRef, bool isReflection, StringBuilder sb = null)
		{
			return FullNameFactory.NamespaceSB(typeRef, isReflection, sb).ToString();
		}

		// Token: 0x060006D2 RID: 1746 RVA: 0x000129B0 File Offset: 0x00010BB0
		public static StringBuilder NamespaceSB(TypeRef typeRef, bool isReflection, StringBuilder sb)
		{
			FullNameFactory fullNameFactory = new FullNameFactory(isReflection, null, sb);
			fullNameFactory.CreateNamespace(typeRef);
			return fullNameFactory.sb ?? new StringBuilder();
		}

		// Token: 0x060006D3 RID: 1747 RVA: 0x000129DE File Offset: 0x00010BDE
		public static string Name(TypeRef typeRef, bool isReflection, StringBuilder sb = null)
		{
			return FullNameFactory.NameSB(typeRef, isReflection, sb).ToString();
		}

		// Token: 0x060006D4 RID: 1748 RVA: 0x000129F0 File Offset: 0x00010BF0
		public static StringBuilder NameSB(TypeRef typeRef, bool isReflection, StringBuilder sb)
		{
			FullNameFactory fullNameFactory = new FullNameFactory(isReflection, null, sb);
			fullNameFactory.CreateName(typeRef);
			return fullNameFactory.sb ?? new StringBuilder();
		}

		// Token: 0x060006D5 RID: 1749 RVA: 0x00012A1E File Offset: 0x00010C1E
		public static string FullName(TypeRef typeRef, bool isReflection, IFullNameFactoryHelper helper = null, StringBuilder sb = null)
		{
			return FullNameFactory.FullNameSB(typeRef, isReflection, helper, sb).ToString();
		}

		// Token: 0x060006D6 RID: 1750 RVA: 0x00012A30 File Offset: 0x00010C30
		public static StringBuilder FullNameSB(TypeRef typeRef, bool isReflection, IFullNameFactoryHelper helper, StringBuilder sb)
		{
			FullNameFactory fullNameFactory = new FullNameFactory(isReflection, helper, sb);
			fullNameFactory.CreateFullName(typeRef);
			return fullNameFactory.sb ?? new StringBuilder();
		}

		// Token: 0x060006D7 RID: 1751 RVA: 0x00012A5E File Offset: 0x00010C5E
		public static string AssemblyQualifiedName(TypeRef typeRef, IFullNameFactoryHelper helper = null, StringBuilder sb = null)
		{
			return FullNameFactory.AssemblyQualifiedNameSB(typeRef, helper, sb).ToString();
		}

		// Token: 0x060006D8 RID: 1752 RVA: 0x00012A70 File Offset: 0x00010C70
		public static StringBuilder AssemblyQualifiedNameSB(TypeRef typeRef, IFullNameFactoryHelper helper, StringBuilder sb)
		{
			FullNameFactory fullNameFactory = new FullNameFactory(true, helper, sb);
			fullNameFactory.CreateAssemblyQualifiedName(typeRef);
			return fullNameFactory.sb ?? new StringBuilder();
		}

		// Token: 0x060006D9 RID: 1753 RVA: 0x00012AA0 File Offset: 0x00010CA0
		public static IAssembly DefinitionAssembly(TypeRef typeRef)
		{
			return default(FullNameFactory).GetDefinitionAssembly(typeRef);
		}

		// Token: 0x060006DA RID: 1754 RVA: 0x00012ABC File Offset: 0x00010CBC
		public static IScope Scope(TypeRef typeRef)
		{
			return default(FullNameFactory).GetScope(typeRef);
		}

		// Token: 0x060006DB RID: 1755 RVA: 0x00012AD8 File Offset: 0x00010CD8
		public static ModuleDef OwnerModule(TypeRef typeRef)
		{
			return default(FullNameFactory).GetOwnerModule(typeRef);
		}

		// Token: 0x060006DC RID: 1756 RVA: 0x00012AF4 File Offset: 0x00010CF4
		public static string Namespace(TypeDef typeDef, bool isReflection, StringBuilder sb = null)
		{
			return FullNameFactory.NamespaceSB(typeDef, isReflection, sb).ToString();
		}

		// Token: 0x060006DD RID: 1757 RVA: 0x00012B04 File Offset: 0x00010D04
		public static StringBuilder NamespaceSB(TypeDef typeDef, bool isReflection, StringBuilder sb)
		{
			FullNameFactory fullNameFactory = new FullNameFactory(isReflection, null, sb);
			fullNameFactory.CreateNamespace(typeDef);
			return fullNameFactory.sb ?? new StringBuilder();
		}

		// Token: 0x060006DE RID: 1758 RVA: 0x00012B32 File Offset: 0x00010D32
		public static string Name(TypeDef typeDef, bool isReflection, StringBuilder sb = null)
		{
			return FullNameFactory.NameSB(typeDef, isReflection, sb).ToString();
		}

		// Token: 0x060006DF RID: 1759 RVA: 0x00012B44 File Offset: 0x00010D44
		public static StringBuilder NameSB(TypeDef typeDef, bool isReflection, StringBuilder sb)
		{
			FullNameFactory fullNameFactory = new FullNameFactory(isReflection, null, sb);
			fullNameFactory.CreateName(typeDef);
			return fullNameFactory.sb ?? new StringBuilder();
		}

		// Token: 0x060006E0 RID: 1760 RVA: 0x00012B72 File Offset: 0x00010D72
		public static string FullName(TypeDef typeDef, bool isReflection, IFullNameFactoryHelper helper = null, StringBuilder sb = null)
		{
			return FullNameFactory.FullNameSB(typeDef, isReflection, helper, sb).ToString();
		}

		// Token: 0x060006E1 RID: 1761 RVA: 0x00012B84 File Offset: 0x00010D84
		public static StringBuilder FullNameSB(TypeDef typeDef, bool isReflection, IFullNameFactoryHelper helper, StringBuilder sb)
		{
			FullNameFactory fullNameFactory = new FullNameFactory(isReflection, helper, sb);
			fullNameFactory.CreateFullName(typeDef);
			return fullNameFactory.sb ?? new StringBuilder();
		}

		// Token: 0x060006E2 RID: 1762 RVA: 0x00012BB2 File Offset: 0x00010DB2
		public static string AssemblyQualifiedName(TypeDef typeDef, IFullNameFactoryHelper helper = null, StringBuilder sb = null)
		{
			return FullNameFactory.AssemblyQualifiedNameSB(typeDef, helper, sb).ToString();
		}

		// Token: 0x060006E3 RID: 1763 RVA: 0x00012BC4 File Offset: 0x00010DC4
		public static StringBuilder AssemblyQualifiedNameSB(TypeDef typeDef, IFullNameFactoryHelper helper, StringBuilder sb)
		{
			FullNameFactory fullNameFactory = new FullNameFactory(true, helper, sb);
			fullNameFactory.CreateAssemblyQualifiedName(typeDef);
			return fullNameFactory.sb ?? new StringBuilder();
		}

		// Token: 0x060006E4 RID: 1764 RVA: 0x00012BF4 File Offset: 0x00010DF4
		public static IAssembly DefinitionAssembly(TypeDef typeDef)
		{
			return default(FullNameFactory).GetDefinitionAssembly(typeDef);
		}

		// Token: 0x060006E5 RID: 1765 RVA: 0x00012C10 File Offset: 0x00010E10
		public static ModuleDef OwnerModule(TypeDef typeDef)
		{
			return default(FullNameFactory).GetOwnerModule(typeDef);
		}

		// Token: 0x060006E6 RID: 1766 RVA: 0x00012C2C File Offset: 0x00010E2C
		public static string Namespace(TypeSpec typeSpec, bool isReflection, StringBuilder sb = null)
		{
			return FullNameFactory.NamespaceSB(typeSpec, isReflection, sb).ToString();
		}

		// Token: 0x060006E7 RID: 1767 RVA: 0x00012C3C File Offset: 0x00010E3C
		public static StringBuilder NamespaceSB(TypeSpec typeSpec, bool isReflection, StringBuilder sb)
		{
			FullNameFactory fullNameFactory = new FullNameFactory(isReflection, null, sb);
			fullNameFactory.CreateNamespace(typeSpec);
			return fullNameFactory.sb ?? new StringBuilder();
		}

		// Token: 0x060006E8 RID: 1768 RVA: 0x00012C6A File Offset: 0x00010E6A
		public static string Name(TypeSpec typeSpec, bool isReflection, StringBuilder sb = null)
		{
			return FullNameFactory.NameSB(typeSpec, isReflection, sb).ToString();
		}

		// Token: 0x060006E9 RID: 1769 RVA: 0x00012C7C File Offset: 0x00010E7C
		public static StringBuilder NameSB(TypeSpec typeSpec, bool isReflection, StringBuilder sb)
		{
			FullNameFactory fullNameFactory = new FullNameFactory(isReflection, null, sb);
			fullNameFactory.CreateName(typeSpec);
			return fullNameFactory.sb ?? new StringBuilder();
		}

		// Token: 0x060006EA RID: 1770 RVA: 0x00012CAA File Offset: 0x00010EAA
		public static string FullName(TypeSpec typeSpec, bool isReflection, IFullNameFactoryHelper helper = null, StringBuilder sb = null)
		{
			return FullNameFactory.FullNameSB(typeSpec, isReflection, helper, sb).ToString();
		}

		// Token: 0x060006EB RID: 1771 RVA: 0x00012CBC File Offset: 0x00010EBC
		public static StringBuilder FullNameSB(TypeSpec typeSpec, bool isReflection, IFullNameFactoryHelper helper, StringBuilder sb)
		{
			FullNameFactory fullNameFactory = new FullNameFactory(isReflection, helper, sb);
			fullNameFactory.CreateFullName(typeSpec);
			return fullNameFactory.sb ?? new StringBuilder();
		}

		// Token: 0x060006EC RID: 1772 RVA: 0x00012CEA File Offset: 0x00010EEA
		public static string AssemblyQualifiedName(TypeSpec typeSpec, IFullNameFactoryHelper helper = null, StringBuilder sb = null)
		{
			return FullNameFactory.AssemblyQualifiedNameSB(typeSpec, helper, sb).ToString();
		}

		// Token: 0x060006ED RID: 1773 RVA: 0x00012CFC File Offset: 0x00010EFC
		public static StringBuilder AssemblyQualifiedNameSB(TypeSpec typeSpec, IFullNameFactoryHelper helper, StringBuilder sb)
		{
			FullNameFactory fullNameFactory = new FullNameFactory(true, helper, sb);
			fullNameFactory.CreateAssemblyQualifiedName(typeSpec);
			return fullNameFactory.sb ?? new StringBuilder();
		}

		// Token: 0x060006EE RID: 1774 RVA: 0x00012D2C File Offset: 0x00010F2C
		public static IAssembly DefinitionAssembly(TypeSpec typeSpec)
		{
			return default(FullNameFactory).GetDefinitionAssembly(typeSpec);
		}

		// Token: 0x060006EF RID: 1775 RVA: 0x00012D48 File Offset: 0x00010F48
		public static ITypeDefOrRef ScopeType(TypeSpec typeSpec)
		{
			return default(FullNameFactory).GetScopeType(typeSpec);
		}

		// Token: 0x060006F0 RID: 1776 RVA: 0x00012D64 File Offset: 0x00010F64
		public static IScope Scope(TypeSpec typeSpec)
		{
			return default(FullNameFactory).GetScope(typeSpec);
		}

		// Token: 0x060006F1 RID: 1777 RVA: 0x00012D80 File Offset: 0x00010F80
		public static ModuleDef OwnerModule(TypeSpec typeSpec)
		{
			return default(FullNameFactory).GetOwnerModule(typeSpec);
		}

		// Token: 0x060006F2 RID: 1778 RVA: 0x00012D9C File Offset: 0x00010F9C
		public static string Namespace(TypeSig typeSig, bool isReflection, StringBuilder sb = null)
		{
			return FullNameFactory.NamespaceSB(typeSig, isReflection, sb).ToString();
		}

		// Token: 0x060006F3 RID: 1779 RVA: 0x00012DAC File Offset: 0x00010FAC
		public static StringBuilder NamespaceSB(TypeSig typeSig, bool isReflection, StringBuilder sb)
		{
			FullNameFactory fullNameFactory = new FullNameFactory(isReflection, null, sb);
			fullNameFactory.CreateNamespace(typeSig);
			return fullNameFactory.sb ?? new StringBuilder();
		}

		// Token: 0x060006F4 RID: 1780 RVA: 0x00012DDA File Offset: 0x00010FDA
		public static string Name(TypeSig typeSig, bool isReflection, StringBuilder sb = null)
		{
			return FullNameFactory.NameSB(typeSig, isReflection, sb).ToString();
		}

		// Token: 0x060006F5 RID: 1781 RVA: 0x00012DEC File Offset: 0x00010FEC
		public static StringBuilder NameSB(TypeSig typeSig, bool isReflection, StringBuilder sb)
		{
			FullNameFactory fullNameFactory = new FullNameFactory(isReflection, null, sb);
			fullNameFactory.CreateName(typeSig);
			return fullNameFactory.sb ?? new StringBuilder();
		}

		// Token: 0x060006F6 RID: 1782 RVA: 0x00012E1A File Offset: 0x0001101A
		public static string FullName(TypeSig typeSig, bool isReflection, IFullNameFactoryHelper helper = null, IList<TypeSig> typeGenArgs = null, IList<TypeSig> methodGenArgs = null, StringBuilder sb = null)
		{
			return FullNameFactory.FullNameSB(typeSig, isReflection, helper, typeGenArgs, methodGenArgs, sb).ToString();
		}

		// Token: 0x060006F7 RID: 1783 RVA: 0x00012E30 File Offset: 0x00011030
		public static StringBuilder FullNameSB(TypeSig typeSig, bool isReflection, IFullNameFactoryHelper helper, IList<TypeSig> typeGenArgs, IList<TypeSig> methodGenArgs, StringBuilder sb)
		{
			FullNameFactory fullNameFactory = new FullNameFactory(isReflection, helper, sb);
			if (typeGenArgs != null || methodGenArgs != null)
			{
				fullNameFactory.genericArguments = new GenericArguments();
			}
			if (typeGenArgs != null)
			{
				fullNameFactory.genericArguments.PushTypeArgs(typeGenArgs);
			}
			if (methodGenArgs != null)
			{
				fullNameFactory.genericArguments.PushMethodArgs(methodGenArgs);
			}
			fullNameFactory.CreateFullName(typeSig);
			return fullNameFactory.sb ?? new StringBuilder();
		}

		// Token: 0x060006F8 RID: 1784 RVA: 0x00012E92 File Offset: 0x00011092
		public static string AssemblyQualifiedName(TypeSig typeSig, IFullNameFactoryHelper helper = null, StringBuilder sb = null)
		{
			return FullNameFactory.AssemblyQualifiedNameSB(typeSig, helper, sb).ToString();
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x00012EA4 File Offset: 0x000110A4
		public static StringBuilder AssemblyQualifiedNameSB(TypeSig typeSig, IFullNameFactoryHelper helper, StringBuilder sb)
		{
			FullNameFactory fullNameFactory = new FullNameFactory(true, helper, sb);
			fullNameFactory.CreateAssemblyQualifiedName(typeSig);
			return fullNameFactory.sb ?? new StringBuilder();
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x00012ED4 File Offset: 0x000110D4
		public static IAssembly DefinitionAssembly(TypeSig typeSig)
		{
			return default(FullNameFactory).GetDefinitionAssembly(typeSig);
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x00012EF0 File Offset: 0x000110F0
		public static IScope Scope(TypeSig typeSig)
		{
			return default(FullNameFactory).GetScope(typeSig);
		}

		// Token: 0x060006FC RID: 1788 RVA: 0x00012F0C File Offset: 0x0001110C
		public static ITypeDefOrRef ScopeType(TypeSig typeSig)
		{
			return default(FullNameFactory).GetScopeType(typeSig);
		}

		// Token: 0x060006FD RID: 1789 RVA: 0x00012F28 File Offset: 0x00011128
		public static ModuleDef OwnerModule(TypeSig typeSig)
		{
			return default(FullNameFactory).GetOwnerModule(typeSig);
		}

		// Token: 0x060006FE RID: 1790 RVA: 0x00012F44 File Offset: 0x00011144
		public static string Namespace(ExportedType exportedType, bool isReflection, StringBuilder sb = null)
		{
			return FullNameFactory.NamespaceSB(exportedType, isReflection, sb).ToString();
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x00012F54 File Offset: 0x00011154
		public static StringBuilder NamespaceSB(ExportedType exportedType, bool isReflection, StringBuilder sb)
		{
			FullNameFactory fullNameFactory = new FullNameFactory(isReflection, null, sb);
			fullNameFactory.CreateNamespace(exportedType);
			return fullNameFactory.sb ?? new StringBuilder();
		}

		// Token: 0x06000700 RID: 1792 RVA: 0x00012F82 File Offset: 0x00011182
		public static string Name(ExportedType exportedType, bool isReflection, StringBuilder sb = null)
		{
			return FullNameFactory.NameSB(exportedType, isReflection, sb).ToString();
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x00012F94 File Offset: 0x00011194
		public static StringBuilder NameSB(ExportedType exportedType, bool isReflection, StringBuilder sb)
		{
			FullNameFactory fullNameFactory = new FullNameFactory(isReflection, null, sb);
			fullNameFactory.CreateName(exportedType);
			return fullNameFactory.sb ?? new StringBuilder();
		}

		// Token: 0x06000702 RID: 1794 RVA: 0x00012FC2 File Offset: 0x000111C2
		public static string FullName(ExportedType exportedType, bool isReflection, IFullNameFactoryHelper helper = null, StringBuilder sb = null)
		{
			return FullNameFactory.FullNameSB(exportedType, isReflection, helper, sb).ToString();
		}

		// Token: 0x06000703 RID: 1795 RVA: 0x00012FD4 File Offset: 0x000111D4
		public static StringBuilder FullNameSB(ExportedType exportedType, bool isReflection, IFullNameFactoryHelper helper, StringBuilder sb)
		{
			FullNameFactory fullNameFactory = new FullNameFactory(isReflection, helper, sb);
			fullNameFactory.CreateFullName(exportedType);
			return fullNameFactory.sb ?? new StringBuilder();
		}

		// Token: 0x06000704 RID: 1796 RVA: 0x00013002 File Offset: 0x00011202
		public static string AssemblyQualifiedName(ExportedType exportedType, IFullNameFactoryHelper helper = null, StringBuilder sb = null)
		{
			return FullNameFactory.AssemblyQualifiedNameSB(exportedType, helper, sb).ToString();
		}

		// Token: 0x06000705 RID: 1797 RVA: 0x00013014 File Offset: 0x00011214
		public static StringBuilder AssemblyQualifiedNameSB(ExportedType exportedType, IFullNameFactoryHelper helper, StringBuilder sb)
		{
			FullNameFactory fullNameFactory = new FullNameFactory(true, helper, sb);
			fullNameFactory.CreateAssemblyQualifiedName(exportedType);
			return fullNameFactory.sb ?? new StringBuilder();
		}

		// Token: 0x06000706 RID: 1798 RVA: 0x00013044 File Offset: 0x00011244
		public static IAssembly DefinitionAssembly(ExportedType exportedType)
		{
			return default(FullNameFactory).GetDefinitionAssembly(exportedType);
		}

		// Token: 0x06000707 RID: 1799 RVA: 0x00013060 File Offset: 0x00011260
		public static ITypeDefOrRef ScopeType(ExportedType exportedType)
		{
			return default(FullNameFactory).GetScopeType(exportedType);
		}

		// Token: 0x06000708 RID: 1800 RVA: 0x0001307C File Offset: 0x0001127C
		public static IScope Scope(ExportedType exportedType)
		{
			return default(FullNameFactory).GetScope(exportedType);
		}

		// Token: 0x06000709 RID: 1801 RVA: 0x00013098 File Offset: 0x00011298
		public static ModuleDef OwnerModule(ExportedType exportedType)
		{
			return default(FullNameFactory).GetOwnerModule(exportedType);
		}

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x0600070A RID: 1802 RVA: 0x000130B4 File Offset: 0x000112B4
		private string Result
		{
			get
			{
				StringBuilder stringBuilder = this.sb;
				if (stringBuilder == null)
				{
					return null;
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x0600070B RID: 1803 RVA: 0x000130C7 File Offset: 0x000112C7
		private FullNameFactory(bool isReflection, IFullNameFactoryHelper helper, StringBuilder sb)
		{
			this.sb = (sb ?? new StringBuilder());
			this.isReflection = isReflection;
			this.helper = helper;
			this.genericArguments = null;
			this.recursionCounter = default(RecursionCounter);
		}

		// Token: 0x0600070C RID: 1804 RVA: 0x000130FA File Offset: 0x000112FA
		private bool MustUseAssemblyName(IType type)
		{
			return this.helper == null || this.helper.MustUseAssemblyName(this.GetDefinitionType(type));
		}

		// Token: 0x0600070D RID: 1805 RVA: 0x00013118 File Offset: 0x00011318
		private IType GetDefinitionType(IType type)
		{
			if (!this.recursionCounter.Increment())
			{
				return type;
			}
			TypeSpec typeSpec = type as TypeSpec;
			if (typeSpec != null)
			{
				type = typeSpec.TypeSig;
			}
			TypeSig typeSig = type as TypeSig;
			if (typeSig != null)
			{
				TypeDefOrRefSig typeDefOrRefSig = typeSig as TypeDefOrRefSig;
				GenericInstSig genericInstSig;
				if (typeDefOrRefSig != null)
				{
					type = this.GetDefinitionType(typeDefOrRefSig.TypeDefOrRef);
				}
				else if ((genericInstSig = (typeSig as GenericInstSig)) != null)
				{
					type = this.GetDefinitionType(genericInstSig.GenericType);
				}
				else
				{
					type = this.GetDefinitionType(typeSig.Next);
				}
			}
			this.recursionCounter.Decrement();
			return type;
		}

		// Token: 0x0600070E RID: 1806 RVA: 0x000131A0 File Offset: 0x000113A0
		private void CreateFullName(ITypeDefOrRef typeDefOrRef)
		{
			if (typeDefOrRef is TypeRef)
			{
				this.CreateFullName((TypeRef)typeDefOrRef);
				return;
			}
			if (typeDefOrRef is TypeDef)
			{
				this.CreateFullName((TypeDef)typeDefOrRef);
				return;
			}
			if (typeDefOrRef is TypeSpec)
			{
				this.CreateFullName((TypeSpec)typeDefOrRef);
				return;
			}
			this.sb.Append("<<<NULL>>>");
		}

		// Token: 0x0600070F RID: 1807 RVA: 0x00013200 File Offset: 0x00011400
		private void CreateNamespace(ITypeDefOrRef typeDefOrRef)
		{
			if (typeDefOrRef is TypeRef)
			{
				this.CreateNamespace((TypeRef)typeDefOrRef);
				return;
			}
			if (typeDefOrRef is TypeDef)
			{
				this.CreateNamespace((TypeDef)typeDefOrRef);
				return;
			}
			if (typeDefOrRef is TypeSpec)
			{
				this.CreateNamespace((TypeSpec)typeDefOrRef);
				return;
			}
			this.sb.Append("<<<NULL>>>");
		}

		// Token: 0x06000710 RID: 1808 RVA: 0x00013260 File Offset: 0x00011460
		private void CreateName(ITypeDefOrRef typeDefOrRef)
		{
			if (typeDefOrRef is TypeRef)
			{
				this.CreateName((TypeRef)typeDefOrRef);
				return;
			}
			if (typeDefOrRef is TypeDef)
			{
				this.CreateName((TypeDef)typeDefOrRef);
				return;
			}
			if (typeDefOrRef is TypeSpec)
			{
				this.CreateName((TypeSpec)typeDefOrRef);
				return;
			}
			this.sb.Append("<<<NULL>>>");
		}

		// Token: 0x06000711 RID: 1809 RVA: 0x000132C0 File Offset: 0x000114C0
		private void CreateAssemblyQualifiedName(ITypeDefOrRef typeDefOrRef)
		{
			if (typeDefOrRef is TypeRef)
			{
				this.CreateAssemblyQualifiedName((TypeRef)typeDefOrRef);
				return;
			}
			if (typeDefOrRef is TypeDef)
			{
				this.CreateAssemblyQualifiedName((TypeDef)typeDefOrRef);
				return;
			}
			if (typeDefOrRef is TypeSpec)
			{
				this.CreateAssemblyQualifiedName((TypeSpec)typeDefOrRef);
				return;
			}
			this.sb.Append("<<<NULL>>>");
		}

		// Token: 0x06000712 RID: 1810 RVA: 0x00013320 File Offset: 0x00011520
		private void CreateAssemblyQualifiedName(TypeRef typeRef)
		{
			if (typeRef == null)
			{
				this.sb.Append("<<<NULL>>>");
				return;
			}
			if (!this.recursionCounter.Increment())
			{
				this.sb.Append("<<<INFRECURSION>>>");
				return;
			}
			this.CreateFullName(typeRef);
			if (this.MustUseAssemblyName(typeRef))
			{
				this.AddAssemblyName(this.GetDefinitionAssembly(typeRef));
			}
			this.recursionCounter.Decrement();
		}

		// Token: 0x06000713 RID: 1811 RVA: 0x0001338C File Offset: 0x0001158C
		private void CreateFullName(TypeRef typeRef)
		{
			if (typeRef == null)
			{
				this.sb.Append("<<<NULL>>>");
				return;
			}
			if (!this.recursionCounter.Increment())
			{
				this.sb.Append("<<<INFRECURSION>>>");
				return;
			}
			TypeRef typeRef2 = typeRef.ResolutionScope as TypeRef;
			if (typeRef2 != null)
			{
				this.CreateFullName(typeRef2);
				this.AddNestedTypeSeparator();
			}
			if (this.AddNamespace(typeRef.Namespace))
			{
				this.sb.Append('.');
			}
			this.AddName(typeRef.Name);
			this.recursionCounter.Decrement();
		}

		// Token: 0x06000714 RID: 1812 RVA: 0x0001341D File Offset: 0x0001161D
		private void CreateNamespace(TypeRef typeRef)
		{
			if (typeRef == null)
			{
				this.sb.Append("<<<NULL>>>");
				return;
			}
			this.AddNamespace(typeRef.Namespace);
		}

		// Token: 0x06000715 RID: 1813 RVA: 0x00013441 File Offset: 0x00011641
		private void CreateName(TypeRef typeRef)
		{
			if (typeRef == null)
			{
				this.sb.Append("<<<NULL>>>");
				return;
			}
			this.AddName(typeRef.Name);
		}

		// Token: 0x06000716 RID: 1814 RVA: 0x00013468 File Offset: 0x00011668
		private void CreateAssemblyQualifiedName(TypeDef typeDef)
		{
			if (typeDef == null)
			{
				this.sb.Append("<<<NULL>>>");
				return;
			}
			if (!this.recursionCounter.Increment())
			{
				this.sb.Append("<<<INFRECURSION>>>");
				return;
			}
			this.CreateFullName(typeDef);
			if (this.MustUseAssemblyName(typeDef))
			{
				this.AddAssemblyName(this.GetDefinitionAssembly(typeDef));
			}
			this.recursionCounter.Decrement();
		}

		// Token: 0x06000717 RID: 1815 RVA: 0x000134D4 File Offset: 0x000116D4
		private void CreateFullName(TypeDef typeDef)
		{
			if (typeDef == null)
			{
				this.sb.Append("<<<NULL>>>");
				return;
			}
			if (!this.recursionCounter.Increment())
			{
				this.sb.Append("<<<INFRECURSION>>>");
				return;
			}
			TypeDef declaringType = typeDef.DeclaringType;
			if (declaringType != null)
			{
				this.CreateFullName(declaringType);
				this.AddNestedTypeSeparator();
			}
			if (this.AddNamespace(typeDef.Namespace))
			{
				this.sb.Append('.');
			}
			this.AddName(typeDef.Name);
			this.recursionCounter.Decrement();
		}

		// Token: 0x06000718 RID: 1816 RVA: 0x00013560 File Offset: 0x00011760
		private void CreateNamespace(TypeDef typeDef)
		{
			if (typeDef == null)
			{
				this.sb.Append("<<<NULL>>>");
				return;
			}
			this.AddNamespace(typeDef.Namespace);
		}

		// Token: 0x06000719 RID: 1817 RVA: 0x00013584 File Offset: 0x00011784
		private void CreateName(TypeDef typeDef)
		{
			if (typeDef == null)
			{
				this.sb.Append("<<<NULL>>>");
				return;
			}
			this.AddName(typeDef.Name);
		}

		// Token: 0x0600071A RID: 1818 RVA: 0x000135A8 File Offset: 0x000117A8
		private void CreateAssemblyQualifiedName(TypeSpec typeSpec)
		{
			if (typeSpec == null)
			{
				this.sb.Append("<<<NULL>>>");
				return;
			}
			this.CreateAssemblyQualifiedName(typeSpec.TypeSig);
		}

		// Token: 0x0600071B RID: 1819 RVA: 0x000135CB File Offset: 0x000117CB
		private void CreateFullName(TypeSpec typeSpec)
		{
			if (typeSpec == null)
			{
				this.sb.Append("<<<NULL>>>");
				return;
			}
			this.CreateFullName(typeSpec.TypeSig);
		}

		// Token: 0x0600071C RID: 1820 RVA: 0x000135EE File Offset: 0x000117EE
		private void CreateNamespace(TypeSpec typeSpec)
		{
			if (typeSpec == null)
			{
				this.sb.Append("<<<NULL>>>");
				return;
			}
			this.CreateNamespace(typeSpec.TypeSig);
		}

		// Token: 0x0600071D RID: 1821 RVA: 0x00013611 File Offset: 0x00011811
		private void CreateName(TypeSpec typeSpec)
		{
			if (typeSpec == null)
			{
				this.sb.Append("<<<NULL>>>");
				return;
			}
			this.CreateName(typeSpec.TypeSig);
		}

		// Token: 0x0600071E RID: 1822 RVA: 0x00013634 File Offset: 0x00011834
		private void CreateAssemblyQualifiedName(TypeSig typeSig)
		{
			if (typeSig == null)
			{
				this.sb.Append("<<<NULL>>>");
				return;
			}
			if (!this.recursionCounter.Increment())
			{
				this.sb.Append("<<<INFRECURSION>>>");
				return;
			}
			this.CreateFullName(typeSig);
			if (this.MustUseAssemblyName(typeSig))
			{
				this.AddAssemblyName(this.GetDefinitionAssembly(typeSig));
			}
			this.recursionCounter.Decrement();
		}

		// Token: 0x0600071F RID: 1823 RVA: 0x0001369D File Offset: 0x0001189D
		private void CreateFullName(TypeSig typeSig)
		{
			this.CreateTypeSigName(typeSig, 3);
		}

		// Token: 0x06000720 RID: 1824 RVA: 0x000136A7 File Offset: 0x000118A7
		private void CreateNamespace(TypeSig typeSig)
		{
			this.CreateTypeSigName(typeSig, 1);
		}

		// Token: 0x06000721 RID: 1825 RVA: 0x000136B1 File Offset: 0x000118B1
		private void CreateName(TypeSig typeSig)
		{
			this.CreateTypeSigName(typeSig, 2);
		}

		// Token: 0x06000722 RID: 1826 RVA: 0x000136BB File Offset: 0x000118BB
		private TypeSig ReplaceGenericArg(TypeSig typeSig)
		{
			if (this.genericArguments == null)
			{
				return typeSig;
			}
			TypeSig typeSig2 = this.genericArguments.Resolve(typeSig);
			if (typeSig2 != typeSig)
			{
				this.genericArguments = null;
			}
			return typeSig2;
		}

		// Token: 0x06000723 RID: 1827 RVA: 0x000136E0 File Offset: 0x000118E0
		private void CreateTypeSigName(TypeSig typeSig, int flags)
		{
			if (typeSig == null)
			{
				this.sb.Append("<<<NULL>>>");
				return;
			}
			if (!this.recursionCounter.Increment())
			{
				this.sb.Append("<<<INFRECURSION>>>");
				return;
			}
			GenericArguments genericArguments = this.genericArguments;
			typeSig = this.ReplaceGenericArg(typeSig);
			bool flag = (flags & 1) != 0;
			bool flag2 = (flags & 2) != 0;
			switch (typeSig.ElementType)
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
				if (flag && flag2)
				{
					this.CreateFullName(((TypeDefOrRefSig)typeSig).TypeDefOrRef);
				}
				else if (flag)
				{
					this.CreateNamespace(((TypeDefOrRefSig)typeSig).TypeDefOrRef);
				}
				else if (flag2)
				{
					this.CreateName(((TypeDefOrRefSig)typeSig).TypeDefOrRef);
				}
				break;
			case ElementType.Ptr:
				this.CreateTypeSigName(typeSig.Next, flags);
				if (flag2)
				{
					this.sb.Append('*');
				}
				break;
			case ElementType.ByRef:
				this.CreateTypeSigName(typeSig.Next, flags);
				if (flag2)
				{
					this.sb.Append('&');
				}
				break;
			case ElementType.Var:
			case ElementType.MVar:
				if (flag2)
				{
					GenericSig genericSig = (GenericSig)typeSig;
					GenericParam genericParam = genericSig.GenericParam;
					if (genericParam == null || !this.AddName(genericParam.Name))
					{
						this.sb.Append(genericSig.IsMethodVar ? "!!" : "!");
						this.sb.Append(genericSig.Number);
					}
				}
				break;
			case ElementType.Array:
				this.CreateTypeSigName(typeSig.Next, flags);
				if (flag2)
				{
					ArraySig arraySig = (ArraySig)typeSig;
					this.sb.Append('[');
					uint num = arraySig.Rank;
					if (num > 100U)
					{
						num = 100U;
					}
					if (num == 0U)
					{
						this.sb.Append("<RANK0>");
					}
					else if (num == 1U)
					{
						this.sb.Append('*');
					}
					else
					{
						for (int i = 0; i < (int)num; i++)
						{
							if (i != 0)
							{
								this.sb.Append(',');
							}
							if (!this.isReflection)
							{
								int num2 = (i < arraySig.LowerBounds.Count) ? arraySig.LowerBounds[i] : int.MinValue;
								uint num3 = (i < arraySig.Sizes.Count) ? arraySig.Sizes[i] : uint.MaxValue;
								if (num2 != -2147483648)
								{
									this.sb.Append(num2);
									this.sb.Append("..");
									if (num3 != 4294967295U)
									{
										this.sb.Append(num2 + (int)num3 - 1);
									}
									else
									{
										this.sb.Append('.');
									}
								}
							}
						}
					}
					this.sb.Append(']');
				}
				break;
			case ElementType.GenericInst:
			{
				GenericInstSig genericInstSig = (GenericInstSig)typeSig;
				IList<TypeSig> list = genericInstSig.GenericArguments;
				this.CreateTypeSigName(genericInstSig.GenericType, flags);
				if (flag && flag2)
				{
					if (this.isReflection)
					{
						this.sb.Append('[');
						int num4 = -1;
						int count = list.Count;
						for (int j = 0; j < count; j++)
						{
							TypeSig typeSig2 = list[j];
							num4++;
							if (num4 != 0)
							{
								this.sb.Append(',');
							}
							bool flag3 = this.MustUseAssemblyName(typeSig2);
							if (flag3)
							{
								this.sb.Append('[');
							}
							this.CreateFullName(typeSig2);
							if (flag3)
							{
								this.sb.Append(", ");
								IAssembly definitionAssembly = this.GetDefinitionAssembly(typeSig2);
								if (definitionAssembly == null)
								{
									this.sb.Append("<<<NULL>>>");
								}
								else
								{
									this.sb.Append(FullNameFactory.EscapeAssemblyName(FullNameFactory.GetAssemblyName(definitionAssembly)));
								}
								this.sb.Append(']');
							}
						}
						this.sb.Append(']');
					}
					else
					{
						this.sb.Append('<');
						int num5 = -1;
						int count2 = list.Count;
						for (int k = 0; k < count2; k++)
						{
							TypeSig typeSig3 = list[k];
							num5++;
							if (num5 != 0)
							{
								this.sb.Append(',');
							}
							this.CreateFullName(typeSig3);
						}
						this.sb.Append('>');
					}
				}
				break;
			}
			case ElementType.ValueArray:
				this.CreateTypeSigName(typeSig.Next, flags);
				if (flag2)
				{
					ValueArraySig valueArraySig = (ValueArraySig)typeSig;
					this.sb.Append(" ValueArray(");
					this.sb.Append(valueArraySig.Size);
					this.sb.Append(')');
				}
				break;
			case ElementType.FnPtr:
				if (flag2)
				{
					if (this.isReflection)
					{
						this.sb.Append("(fnptr)");
					}
					else
					{
						this.CreateMethodFullName(null, null, ((FnPtrSig)typeSig).MethodSig, null);
					}
				}
				break;
			case ElementType.SZArray:
				this.CreateTypeSigName(typeSig.Next, flags);
				if (flag2)
				{
					this.sb.Append("[]");
				}
				break;
			case ElementType.CModReqd:
				this.CreateTypeSigName(typeSig.Next, flags);
				if (!this.isReflection && flag2)
				{
					this.sb.Append(" modreq(");
					if (flag)
					{
						this.CreateFullName(((ModifierSig)typeSig).Modifier);
					}
					else
					{
						this.CreateName(((ModifierSig)typeSig).Modifier);
					}
					this.sb.Append(")");
				}
				break;
			case ElementType.CModOpt:
				this.CreateTypeSigName(typeSig.Next, flags);
				if (!this.isReflection && flag2)
				{
					this.sb.Append(" modopt(");
					if (flag)
					{
						this.CreateFullName(((ModifierSig)typeSig).Modifier);
					}
					else
					{
						this.CreateName(((ModifierSig)typeSig).Modifier);
					}
					this.sb.Append(")");
				}
				break;
			case ElementType.Module:
				this.CreateTypeSigName(typeSig.Next, flags);
				if (flag2)
				{
					ModuleSig moduleSig = (ModuleSig)typeSig;
					this.sb.Append(" Module(");
					this.sb.Append(moduleSig.Index);
					this.sb.Append(')');
				}
				break;
			case ElementType.Pinned:
				this.CreateTypeSigName(typeSig.Next, flags);
				break;
			}
			this.genericArguments = genericArguments;
			this.recursionCounter.Decrement();
		}

		// Token: 0x06000724 RID: 1828 RVA: 0x00013E2C File Offset: 0x0001202C
		private void CreateAssemblyQualifiedName(ExportedType exportedType)
		{
			if (exportedType == null)
			{
				this.sb.Append("<<<NULL>>>");
				return;
			}
			if (!this.recursionCounter.Increment())
			{
				this.sb.Append("<<<INFRECURSION>>>");
				return;
			}
			this.CreateFullName(exportedType);
			if (this.MustUseAssemblyName(exportedType))
			{
				this.AddAssemblyName(this.GetDefinitionAssembly(exportedType));
			}
			this.recursionCounter.Decrement();
		}

		// Token: 0x06000725 RID: 1829 RVA: 0x00013E98 File Offset: 0x00012098
		private void CreateFullName(ExportedType exportedType)
		{
			if (exportedType == null)
			{
				this.sb.Append("<<<NULL>>>");
				return;
			}
			if (!this.recursionCounter.Increment())
			{
				this.sb.Append("<<<INFRECURSION>>>");
				return;
			}
			ExportedType exportedType2 = exportedType.Implementation as ExportedType;
			if (exportedType2 != null)
			{
				this.CreateFullName(exportedType2);
				this.AddNestedTypeSeparator();
			}
			if (this.AddNamespace(exportedType.TypeNamespace))
			{
				this.sb.Append('.');
			}
			this.AddName(exportedType.TypeName);
			this.recursionCounter.Decrement();
		}

		// Token: 0x06000726 RID: 1830 RVA: 0x00013F29 File Offset: 0x00012129
		private void CreateNamespace(ExportedType exportedType)
		{
			if (exportedType == null)
			{
				this.sb.Append("<<<NULL>>>");
				return;
			}
			this.AddNamespace(exportedType.TypeNamespace);
		}

		// Token: 0x06000727 RID: 1831 RVA: 0x00013F4D File Offset: 0x0001214D
		private void CreateName(ExportedType exportedType)
		{
			if (exportedType == null)
			{
				this.sb.Append("<<<NULL>>>");
				return;
			}
			this.AddName(exportedType.TypeName);
		}

		// Token: 0x06000728 RID: 1832 RVA: 0x00013F74 File Offset: 0x00012174
		private static string GetAssemblyName(IAssembly assembly)
		{
			PublicKeyBase publicKeyBase = assembly.PublicKeyOrToken;
			if (publicKeyBase is PublicKey)
			{
				publicKeyBase = ((PublicKey)publicKeyBase).Token;
			}
			return Utils.GetAssemblyNameString(FullNameFactory.EscapeAssemblyName(assembly.Name), assembly.Version, assembly.Culture, publicKeyBase, assembly.Attributes);
		}

		// Token: 0x06000729 RID: 1833 RVA: 0x00013FC4 File Offset: 0x000121C4
		private static string EscapeAssemblyName(UTF8String asmSimpleName)
		{
			return FullNameFactory.EscapeAssemblyName(UTF8String.ToSystemString(asmSimpleName));
		}

		// Token: 0x0600072A RID: 1834 RVA: 0x00013FD4 File Offset: 0x000121D4
		private static string EscapeAssemblyName(string asmSimpleName)
		{
			if (asmSimpleName.IndexOf(']') < 0)
			{
				return asmSimpleName;
			}
			StringBuilder stringBuilder = new StringBuilder(asmSimpleName.Length);
			foreach (char c in asmSimpleName)
			{
				if (c == ']')
				{
					stringBuilder.Append('\\');
				}
				stringBuilder.Append(c);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600072B RID: 1835 RVA: 0x00014031 File Offset: 0x00012231
		private void AddNestedTypeSeparator()
		{
			if (this.isReflection)
			{
				this.sb.Append('+');
				return;
			}
			this.sb.Append('/');
		}

		// Token: 0x0600072C RID: 1836 RVA: 0x00014058 File Offset: 0x00012258
		private bool AddNamespace(UTF8String @namespace)
		{
			if (UTF8String.IsNullOrEmpty(@namespace))
			{
				return false;
			}
			this.AddIdentifier(@namespace.String);
			return true;
		}

		// Token: 0x0600072D RID: 1837 RVA: 0x00014071 File Offset: 0x00012271
		private bool AddName(UTF8String name)
		{
			if (UTF8String.IsNullOrEmpty(name))
			{
				return false;
			}
			this.AddIdentifier(name.String);
			return true;
		}

		// Token: 0x0600072E RID: 1838 RVA: 0x0001408C File Offset: 0x0001228C
		private void AddAssemblyName(IAssembly assembly)
		{
			this.sb.Append(", ");
			if (assembly == null)
			{
				this.sb.Append("<<<NULL>>>");
				return;
			}
			PublicKeyBase publicKeyBase = assembly.PublicKeyOrToken;
			if (publicKeyBase is PublicKey)
			{
				publicKeyBase = ((PublicKey)publicKeyBase).Token;
			}
			this.sb.Append(Utils.GetAssemblyNameString(assembly.Name, assembly.Version, assembly.Culture, publicKeyBase, assembly.Attributes));
		}

		// Token: 0x0600072F RID: 1839 RVA: 0x00014104 File Offset: 0x00012304
		private void AddIdentifier(string id)
		{
			if (this.isReflection)
			{
				int i = 0;
				while (i < id.Length)
				{
					char value = id[i];
					switch (value)
					{
					case '&':
					case '*':
					case '+':
					case ',':
						goto IL_52;
					case '\'':
					case '(':
					case ')':
						break;
					default:
						switch (value)
						{
						case '[':
						case '\\':
						case ']':
							goto IL_52;
						}
						break;
					}
					IL_60:
					this.sb.Append(value);
					i++;
					continue;
					IL_52:
					this.sb.Append('\\');
					goto IL_60;
				}
				return;
			}
			this.sb.Append(id);
		}

		// Token: 0x06000730 RID: 1840 RVA: 0x0001419C File Offset: 0x0001239C
		private IAssembly GetDefinitionAssembly(ITypeDefOrRef typeDefOrRef)
		{
			TypeRef typeRef = typeDefOrRef as TypeRef;
			if (typeRef != null)
			{
				return this.GetDefinitionAssembly(typeRef);
			}
			TypeDef typeDef = typeDefOrRef as TypeDef;
			if (typeDef != null)
			{
				return this.GetDefinitionAssembly(typeDef);
			}
			TypeSpec typeSpec = typeDefOrRef as TypeSpec;
			if (typeSpec != null)
			{
				return this.GetDefinitionAssembly(typeSpec);
			}
			return null;
		}

		// Token: 0x06000731 RID: 1841 RVA: 0x000141E0 File Offset: 0x000123E0
		private IScope GetScope(ITypeDefOrRef typeDefOrRef)
		{
			TypeRef typeRef = typeDefOrRef as TypeRef;
			if (typeRef != null)
			{
				return this.GetScope(typeRef);
			}
			TypeDef typeDef = typeDefOrRef as TypeDef;
			if (typeDef != null)
			{
				return typeDef.Scope;
			}
			TypeSpec typeSpec = typeDefOrRef as TypeSpec;
			if (typeSpec != null)
			{
				return this.GetScope(typeSpec);
			}
			return null;
		}

		// Token: 0x06000732 RID: 1842 RVA: 0x00014224 File Offset: 0x00012424
		private ITypeDefOrRef GetScopeType(ITypeDefOrRef typeDefOrRef)
		{
			TypeRef typeRef = typeDefOrRef as TypeRef;
			if (typeRef != null)
			{
				return typeRef;
			}
			TypeDef typeDef = typeDefOrRef as TypeDef;
			if (typeDef != null)
			{
				return typeDef;
			}
			TypeSpec typeSpec = typeDefOrRef as TypeSpec;
			if (typeSpec != null)
			{
				return this.GetScopeType(typeSpec);
			}
			return null;
		}

		// Token: 0x06000733 RID: 1843 RVA: 0x0001425C File Offset: 0x0001245C
		private ModuleDef GetOwnerModule(ITypeDefOrRef typeDefOrRef)
		{
			TypeRef typeRef = typeDefOrRef as TypeRef;
			if (typeRef != null)
			{
				return this.GetOwnerModule(typeRef);
			}
			TypeDef typeDef = typeDefOrRef as TypeDef;
			if (typeDef != null)
			{
				return this.GetOwnerModule(typeDef);
			}
			TypeSpec typeSpec = typeDefOrRef as TypeSpec;
			if (typeSpec != null)
			{
				return this.GetOwnerModule(typeSpec);
			}
			return null;
		}

		// Token: 0x06000734 RID: 1844 RVA: 0x000142A0 File Offset: 0x000124A0
		private IAssembly GetDefinitionAssembly(TypeRef typeRef)
		{
			if (typeRef == null)
			{
				return null;
			}
			if (!this.recursionCounter.Increment())
			{
				return null;
			}
			IResolutionScope resolutionScope = typeRef.ResolutionScope;
			IAssembly result;
			if (resolutionScope == null)
			{
				result = null;
			}
			else if (resolutionScope is TypeRef)
			{
				result = this.GetDefinitionAssembly((TypeRef)resolutionScope);
			}
			else if (resolutionScope is AssemblyRef)
			{
				result = (AssemblyRef)resolutionScope;
			}
			else if (resolutionScope is ModuleRef)
			{
				ModuleDef ownerModule = this.GetOwnerModule(typeRef);
				result = ((ownerModule != null) ? ownerModule.Assembly : null);
			}
			else if (resolutionScope is ModuleDef)
			{
				result = ((ModuleDef)resolutionScope).Assembly;
			}
			else
			{
				result = null;
			}
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000735 RID: 1845 RVA: 0x0001433C File Offset: 0x0001253C
		private IScope GetScope(TypeRef typeRef)
		{
			if (typeRef == null)
			{
				return null;
			}
			if (!this.recursionCounter.Increment())
			{
				return null;
			}
			IResolutionScope resolutionScope = typeRef.ResolutionScope;
			IScope result;
			TypeRef typeRef2;
			AssemblyRef assemblyRef;
			ModuleRef moduleRef;
			ModuleDef moduleDef;
			if (resolutionScope == null)
			{
				result = null;
			}
			else if ((typeRef2 = (resolutionScope as TypeRef)) != null)
			{
				result = this.GetScope(typeRef2);
			}
			else if ((assemblyRef = (resolutionScope as AssemblyRef)) != null)
			{
				result = assemblyRef;
			}
			else if ((moduleRef = (resolutionScope as ModuleRef)) != null)
			{
				result = moduleRef;
			}
			else if ((moduleDef = (resolutionScope as ModuleDef)) != null)
			{
				result = moduleDef;
			}
			else
			{
				result = null;
			}
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000736 RID: 1846 RVA: 0x000143BF File Offset: 0x000125BF
		private ModuleDef GetOwnerModule(TypeRef typeRef)
		{
			if (typeRef == null)
			{
				return null;
			}
			return typeRef.Module;
		}

		// Token: 0x06000737 RID: 1847 RVA: 0x000143CC File Offset: 0x000125CC
		private IAssembly GetDefinitionAssembly(TypeDef typeDef)
		{
			ModuleDef ownerModule = this.GetOwnerModule(typeDef);
			if (ownerModule == null)
			{
				return null;
			}
			return ownerModule.Assembly;
		}

		// Token: 0x06000738 RID: 1848 RVA: 0x000143E0 File Offset: 0x000125E0
		private ModuleDef GetOwnerModule(TypeDef typeDef)
		{
			if (typeDef == null)
			{
				return null;
			}
			ModuleDef result = null;
			for (int i = this.recursionCounter.Counter; i < 100; i++)
			{
				TypeDef declaringType = typeDef.DeclaringType;
				if (declaringType == null)
				{
					result = typeDef.Module2;
					break;
				}
				typeDef = declaringType;
			}
			return result;
		}

		// Token: 0x06000739 RID: 1849 RVA: 0x00014422 File Offset: 0x00012622
		private IAssembly GetDefinitionAssembly(TypeSpec typeSpec)
		{
			if (typeSpec == null)
			{
				return null;
			}
			return this.GetDefinitionAssembly(typeSpec.TypeSig);
		}

		// Token: 0x0600073A RID: 1850 RVA: 0x00014435 File Offset: 0x00012635
		private IScope GetScope(TypeSpec typeSpec)
		{
			if (typeSpec == null)
			{
				return null;
			}
			return this.GetScope(typeSpec.TypeSig);
		}

		// Token: 0x0600073B RID: 1851 RVA: 0x00014448 File Offset: 0x00012648
		private ITypeDefOrRef GetScopeType(TypeSpec typeSpec)
		{
			if (typeSpec == null)
			{
				return null;
			}
			return this.GetScopeType(typeSpec.TypeSig);
		}

		// Token: 0x0600073C RID: 1852 RVA: 0x0001445B File Offset: 0x0001265B
		private ModuleDef GetOwnerModule(TypeSpec typeSpec)
		{
			if (typeSpec == null)
			{
				return null;
			}
			return this.GetOwnerModule(typeSpec.TypeSig);
		}

		// Token: 0x0600073D RID: 1853 RVA: 0x00014470 File Offset: 0x00012670
		private IAssembly GetDefinitionAssembly(TypeSig typeSig)
		{
			if (typeSig == null)
			{
				return null;
			}
			if (!this.recursionCounter.Increment())
			{
				return null;
			}
			GenericArguments genericArguments = this.genericArguments;
			typeSig = this.ReplaceGenericArg(typeSig);
			IAssembly result;
			switch (typeSig.ElementType)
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
				result = this.GetDefinitionAssembly(((TypeDefOrRefSig)typeSig).TypeDefOrRef);
				goto IL_191;
			case ElementType.Ptr:
			case ElementType.ByRef:
			case ElementType.Array:
			case ElementType.ValueArray:
			case ElementType.SZArray:
			case ElementType.CModReqd:
			case ElementType.CModOpt:
			case ElementType.Module:
			case ElementType.Pinned:
				result = this.GetDefinitionAssembly(typeSig.Next);
				goto IL_191;
			case ElementType.GenericInst:
			{
				ClassOrValueTypeSig genericType = ((GenericInstSig)typeSig).GenericType;
				result = this.GetDefinitionAssembly((genericType != null) ? genericType.TypeDefOrRef : null);
				goto IL_191;
			}
			}
			result = null;
			IL_191:
			this.genericArguments = genericArguments;
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x0600073E RID: 1854 RVA: 0x00014624 File Offset: 0x00012824
		private ITypeDefOrRef GetScopeType(TypeSig typeSig)
		{
			if (typeSig == null)
			{
				return null;
			}
			if (!this.recursionCounter.Increment())
			{
				return null;
			}
			GenericArguments genericArguments = this.genericArguments;
			typeSig = this.ReplaceGenericArg(typeSig);
			ITypeDefOrRef result;
			switch (typeSig.ElementType)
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
				result = this.GetScopeType(((TypeDefOrRefSig)typeSig).TypeDefOrRef);
				goto IL_190;
			case ElementType.Ptr:
			case ElementType.ByRef:
			case ElementType.Array:
			case ElementType.ValueArray:
			case ElementType.SZArray:
			case ElementType.CModReqd:
			case ElementType.CModOpt:
			case ElementType.Module:
			case ElementType.Pinned:
				result = this.GetScopeType(typeSig.Next);
				goto IL_190;
			case ElementType.GenericInst:
			{
				ClassOrValueTypeSig genericType = ((GenericInstSig)typeSig).GenericType;
				result = this.GetScopeType((genericType != null) ? genericType.TypeDefOrRef : null);
				goto IL_190;
			}
			}
			result = null;
			IL_190:
			this.genericArguments = genericArguments;
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x0600073F RID: 1855 RVA: 0x000147D4 File Offset: 0x000129D4
		private IScope GetScope(TypeSig typeSig)
		{
			if (typeSig == null)
			{
				return null;
			}
			if (!this.recursionCounter.Increment())
			{
				return null;
			}
			GenericArguments genericArguments = this.genericArguments;
			typeSig = this.ReplaceGenericArg(typeSig);
			IScope result;
			switch (typeSig.ElementType)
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
				result = this.GetScope(((TypeDefOrRefSig)typeSig).TypeDefOrRef);
				goto IL_190;
			case ElementType.Ptr:
			case ElementType.ByRef:
			case ElementType.Array:
			case ElementType.ValueArray:
			case ElementType.SZArray:
			case ElementType.CModReqd:
			case ElementType.CModOpt:
			case ElementType.Module:
			case ElementType.Pinned:
				result = this.GetScope(typeSig.Next);
				goto IL_190;
			case ElementType.GenericInst:
			{
				ClassOrValueTypeSig genericType = ((GenericInstSig)typeSig).GenericType;
				result = this.GetScope((genericType != null) ? genericType.TypeDefOrRef : null);
				goto IL_190;
			}
			}
			result = null;
			IL_190:
			this.genericArguments = genericArguments;
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000740 RID: 1856 RVA: 0x00014984 File Offset: 0x00012B84
		private ModuleDef GetOwnerModule(TypeSig typeSig)
		{
			if (typeSig == null)
			{
				return null;
			}
			if (!this.recursionCounter.Increment())
			{
				return null;
			}
			GenericArguments genericArguments = this.genericArguments;
			typeSig = this.ReplaceGenericArg(typeSig);
			ModuleDef result;
			switch (typeSig.ElementType)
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
				result = this.GetOwnerModule(((TypeDefOrRefSig)typeSig).TypeDefOrRef);
				goto IL_190;
			case ElementType.Ptr:
			case ElementType.ByRef:
			case ElementType.Array:
			case ElementType.ValueArray:
			case ElementType.SZArray:
			case ElementType.CModReqd:
			case ElementType.CModOpt:
			case ElementType.Module:
			case ElementType.Pinned:
				result = this.GetOwnerModule(typeSig.Next);
				goto IL_190;
			case ElementType.GenericInst:
			{
				ClassOrValueTypeSig genericType = ((GenericInstSig)typeSig).GenericType;
				result = this.GetOwnerModule((genericType != null) ? genericType.TypeDefOrRef : null);
				goto IL_190;
			}
			}
			result = null;
			IL_190:
			this.genericArguments = genericArguments;
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000741 RID: 1857 RVA: 0x00014B34 File Offset: 0x00012D34
		private IAssembly GetDefinitionAssembly(ExportedType exportedType)
		{
			if (exportedType == null)
			{
				return null;
			}
			if (!this.recursionCounter.Increment())
			{
				return null;
			}
			IImplementation implementation = exportedType.Implementation;
			ExportedType exportedType2 = implementation as ExportedType;
			IAssembly result;
			AssemblyRef assemblyRef;
			if (exportedType2 != null)
			{
				result = this.GetDefinitionAssembly(exportedType2);
			}
			else if ((assemblyRef = (implementation as AssemblyRef)) != null)
			{
				result = assemblyRef;
			}
			else if (implementation is FileDef)
			{
				ModuleDef ownerModule = this.GetOwnerModule(exportedType);
				result = ((ownerModule != null) ? ownerModule.Assembly : null);
			}
			else
			{
				result = null;
			}
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000742 RID: 1858 RVA: 0x00014BAA File Offset: 0x00012DAA
		private ITypeDefOrRef GetScopeType(ExportedType exportedType)
		{
			return null;
		}

		// Token: 0x06000743 RID: 1859 RVA: 0x00014BB0 File Offset: 0x00012DB0
		private IScope GetScope(ExportedType exportedType)
		{
			if (exportedType == null)
			{
				return null;
			}
			if (!this.recursionCounter.Increment())
			{
				return null;
			}
			IImplementation implementation = exportedType.Implementation;
			ExportedType exportedType2 = implementation as ExportedType;
			IScope result;
			AssemblyRef assemblyRef;
			FileDef fileDef;
			if (exportedType2 != null)
			{
				result = this.GetScope(exportedType2);
			}
			else if ((assemblyRef = (implementation as AssemblyRef)) != null)
			{
				result = assemblyRef;
			}
			else if ((fileDef = (implementation as FileDef)) != null)
			{
				ModuleDef ownerModule = this.GetOwnerModule(exportedType);
				ModuleRefUser moduleRefUser = new ModuleRefUser(ownerModule, fileDef.Name);
				if (ownerModule != null)
				{
					ownerModule.UpdateRowId<ModuleRefUser>(moduleRefUser);
				}
				result = moduleRefUser;
			}
			else
			{
				result = null;
			}
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06000744 RID: 1860 RVA: 0x00014C40 File Offset: 0x00012E40
		private ModuleDef GetOwnerModule(ExportedType exportedType)
		{
			if (exportedType == null)
			{
				return null;
			}
			return exportedType.Module;
		}

		// Token: 0x06000745 RID: 1861 RVA: 0x00014C50 File Offset: 0x00012E50
		private void CreateFieldFullName(string declaringType, string name, FieldSig fieldSig)
		{
			this.CreateFullName((fieldSig != null) ? fieldSig.Type : null);
			this.sb.Append(' ');
			if (declaringType != null)
			{
				this.sb.Append(declaringType);
				this.sb.Append("::");
			}
			if (name != null)
			{
				this.sb.Append(name);
			}
		}

		// Token: 0x06000746 RID: 1862 RVA: 0x00014CB0 File Offset: 0x00012EB0
		private void CreateMethodFullName(string declaringType, string name, MethodBaseSig methodSig, MethodDef gppMethod)
		{
			if (methodSig == null)
			{
				this.sb.Append("<<<NULL>>>");
				return;
			}
			this.CreateFullName(methodSig.RetType);
			this.sb.Append(' ');
			if (declaringType != null)
			{
				this.sb.Append(declaringType);
				this.sb.Append("::");
			}
			if (name != null)
			{
				this.sb.Append(name);
			}
			if (methodSig.Generic)
			{
				this.sb.Append('<');
				uint num = methodSig.GenParamCount;
				if (num > 200U)
				{
					num = 200U;
				}
				for (uint num2 = 0U; num2 < num; num2 += 1U)
				{
					if (num2 != 0U)
					{
						this.sb.Append(',');
					}
					this.CreateFullName(new GenericMVar(num2, gppMethod));
				}
				this.sb.Append('>');
			}
			this.sb.Append('(');
			int num3 = this.PrintMethodArgList(methodSig.Params, false, false);
			this.PrintMethodArgList(methodSig.ParamsAfterSentinel, num3 > 0, true);
			this.sb.Append(')');
		}

		// Token: 0x06000747 RID: 1863 RVA: 0x00014DC0 File Offset: 0x00012FC0
		private int PrintMethodArgList(IList<TypeSig> args, bool hasPrintedArgs, bool isAfterSentinel)
		{
			if (args == null)
			{
				return 0;
			}
			if (isAfterSentinel)
			{
				if (hasPrintedArgs)
				{
					this.sb.Append(',');
				}
				this.sb.Append("...");
				hasPrintedArgs = true;
			}
			int num = 0;
			int count = args.Count;
			for (int i = 0; i < count; i++)
			{
				TypeSig typeSig = args[i];
				num++;
				if (hasPrintedArgs)
				{
					this.sb.Append(',');
				}
				this.CreateFullName(typeSig);
				hasPrintedArgs = true;
			}
			return num;
		}

		// Token: 0x06000748 RID: 1864 RVA: 0x00014E37 File Offset: 0x00013037
		private void CreatePropertyFullName(string declaringType, UTF8String name, CallingConventionSig propertySig)
		{
			this.CreateMethodFullName(declaringType, UTF8String.ToSystemString(name), propertySig as MethodBaseSig, null);
		}

		// Token: 0x06000749 RID: 1865 RVA: 0x00014E50 File Offset: 0x00013050
		private void CreateEventFullName(string declaringType, UTF8String name, ITypeDefOrRef typeDefOrRef)
		{
			this.CreateFullName(typeDefOrRef);
			this.sb.Append(' ');
			if (declaringType != null)
			{
				this.sb.Append(declaringType);
				this.sb.Append("::");
			}
			if (!UTF8String.IsNull(name))
			{
				this.sb.Append(UTF8String.ToSystemString(name));
			}
		}

		// Token: 0x0600074A RID: 1866 RVA: 0x00014EAD File Offset: 0x000130AD
		public override string ToString()
		{
			return this.Result;
		}

		// Token: 0x04000277 RID: 631
		private const uint MaxArrayRank = 100U;

		// Token: 0x04000278 RID: 632
		private const uint MaxMethodGenParamCount = 200U;

		// Token: 0x04000279 RID: 633
		private const string RECURSION_ERROR_RESULT_STRING = "<<<INFRECURSION>>>";

		// Token: 0x0400027A RID: 634
		private const string NULLVALUE = "<<<NULL>>>";

		// Token: 0x0400027B RID: 635
		private readonly StringBuilder sb;

		// Token: 0x0400027C RID: 636
		private readonly bool isReflection;

		// Token: 0x0400027D RID: 637
		private readonly IFullNameFactoryHelper helper;

		// Token: 0x0400027E RID: 638
		private GenericArguments genericArguments;

		// Token: 0x0400027F RID: 639
		private RecursionCounter recursionCounter;

		// Token: 0x04000280 RID: 640
		private const int TYPESIG_NAMESPACE = 1;

		// Token: 0x04000281 RID: 641
		private const int TYPESIG_NAME = 2;
	}
}
