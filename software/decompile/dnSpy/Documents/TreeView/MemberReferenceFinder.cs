using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using dnlib.DotNet;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x02000543 RID: 1347
	internal struct MemberReferenceFinder
	{
		// Token: 0x06002B2D RID: 11053 RVA: 0x000B1DCC File Offset: 0x000AFFCC
		public MemberReferenceFinder(ModuleDefMD module)
		{
			this.module = module;
		}

		// Token: 0x06002B2E RID: 11054 RVA: 0x000B1DD8 File Offset: 0x000AFFD8
		public Dictionary<ITypeDefOrRef, TypeRefInfo> Find()
		{
			Dictionary<ITypeDefOrRef, TypeRefInfo> typeDict = new Dictionary<ITypeDefOrRef, TypeRefInfo>(new TypeEqualityComparer(SigComparerOptions.CompareAssemblyPublicKeyToken | SigComparerOptions.CompareAssemblyVersion | SigComparerOptions.CompareAssemblyLocale | SigComparerOptions.IgnoreModifiers | SigComparerOptions.DontProjectWinMDRefs | SigComparerOptions.DontCheckTypeEquivalence));
			uint rid = 1U;
			for (;;)
			{
				TypeRef tr = this.module.ResolveTypeRef(rid);
				if (tr == null)
				{
					break;
				}
				this.Add(typeDict, tr);
				rid += 1U;
			}
			uint rid2 = 1U;
			for (;;)
			{
				TypeSpec ts = this.module.ResolveTypeSpec(rid2);
				if (ts == null)
				{
					break;
				}
				this.Add(typeDict, ts);
				rid2 += 1U;
			}
			uint rid3 = 1U;
			for (;;)
			{
				MemberRef mr = this.module.ResolveMemberRef(rid3);
				if (mr == null)
				{
					break;
				}
				MemberReferenceFinder.AddMemberRef(typeDict, mr);
				rid3 += 1U;
			}
			uint rid4 = 1U;
			for (;;)
			{
				MethodSpec ms = this.module.ResolveMethodSpec(rid4);
				if (ms == null)
				{
					break;
				}
				MemberReferenceFinder.AddMethodRef(typeDict, ms);
				rid4 += 1U;
			}
			return typeDict;
		}

		// Token: 0x06002B2F RID: 11055 RVA: 0x000B1E88 File Offset: 0x000B0088
		private void Add(Dictionary<ITypeDefOrRef, TypeRefInfo> typeDict, ITypeDefOrRef type)
		{
			ITypeDefOrRef tdr = MemberReferenceFinder.GetTypeDefOrRef(type);
			if (this.IsOurType(tdr))
			{
				return;
			}
			TypeSpec ts = type as TypeSpec;
			ITypeDefOrRef otherType;
			if (ts != null && (!MemberReferenceFinder.TryGetTypeDefOrRef(ts, out otherType) || this.IsOurType(otherType)))
			{
				return;
			}
			if (tdr != type && type is TypeSpec)
			{
				TypeRefInfo typeInfo;
				if (!typeDict.TryGetValue(tdr, out typeInfo))
				{
					return;
				}
				typeDict = typeInfo.TypeDict;
			}
			if (!typeDict.ContainsKey(type))
			{
				typeDict.Add(type, new TypeRefInfo());
			}
		}

		// Token: 0x06002B30 RID: 11056 RVA: 0x000B1EFC File Offset: 0x000B00FC
		private bool IsOurType(ITypeDefOrRef tdr)
		{
			if (tdr is TypeDef)
			{
				return true;
			}
			TypeRef tr = tdr as TypeRef;
			if (tr != null)
			{
				if (tr.Scope == this.module)
				{
					return true;
				}
				AssemblyRef asmRef = tr.Scope as AssemblyRef;
				if (asmRef != null)
				{
					return AssemblyNameComparer.CompareAll.Equals(asmRef, this.module.Assembly);
				}
				ModuleRef modRef = tr.Scope as ModuleRef;
				if (modRef != null)
				{
					return StringComparer.OrdinalIgnoreCase.Equals(modRef.Name, this.module.Name);
				}
			}
			return false;
		}

		// Token: 0x06002B31 RID: 11057 RVA: 0x000B1F8C File Offset: 0x000B018C
		private static bool TryGetTypeDefOrRef(TypeSpec ts, [NotNullWhen(true)] out ITypeDefOrRef type)
		{
			type = null;
			TypeSig sig = ts.TypeSig;
			while (sig is NonLeafSig)
			{
				sig = sig.Next;
			}
			GenericInstSig gis = sig as GenericInstSig;
			if (gis != null)
			{
				ClassOrValueTypeSig genericType = gis.GenericType;
				type = ((genericType != null) ? genericType.TypeDefOrRef : null);
			}
			else
			{
				TypeDefOrRefSig tdrs = sig as TypeDefOrRefSig;
				if (tdrs != null)
				{
					type = tdrs.TypeDefOrRef;
				}
			}
			return type != null;
		}

		// Token: 0x06002B32 RID: 11058 RVA: 0x000B1FEC File Offset: 0x000B01EC
		private static ITypeDefOrRef GetTypeDefOrRef(ITypeDefOrRef typeRef)
		{
			TypeSpec ts = typeRef as TypeSpec;
			if (ts != null)
			{
				GenericInstSig gis = ts.TypeSig.RemovePinnedAndModifiers() as GenericInstSig;
				if (gis != null)
				{
					ClassOrValueTypeSig genericType = gis.GenericType;
					return ((genericType != null) ? genericType.TypeDefOrRef : null) ?? typeRef;
				}
			}
			return typeRef;
		}

		// Token: 0x06002B33 RID: 11059 RVA: 0x000B2030 File Offset: 0x000B0230
		private static bool TryGetTypeRefInfo(Dictionary<ITypeDefOrRef, TypeRefInfo> typeDict, ITypeDefOrRef declType, [NotNullWhen(true)] out TypeRefInfo typeInfo)
		{
			typeInfo = null;
			if (declType == null)
			{
				return false;
			}
			declType = MemberReferenceFinder.GetTypeDefOrRef(declType);
			return typeDict.TryGetValue(declType, out typeInfo);
		}

		// Token: 0x06002B34 RID: 11060 RVA: 0x000B204C File Offset: 0x000B024C
		private static void AddMemberRef(Dictionary<ITypeDefOrRef, TypeRefInfo> typeDict, MemberRef mr)
		{
			if (mr.IsMethodRef)
			{
				MemberReferenceFinder.AddMethodRef(typeDict, mr);
				return;
			}
			if (mr.IsFieldRef)
			{
				TypeRefInfo typeInfo;
				if (!MemberReferenceFinder.TryGetTypeRefInfo(typeDict, mr.DeclaringType, out typeInfo))
				{
					return;
				}
				typeInfo.FieldDict[mr] = mr;
			}
		}

		// Token: 0x06002B35 RID: 11061 RVA: 0x000B2090 File Offset: 0x000B0290
		private static void AddMethodRef(Dictionary<ITypeDefOrRef, TypeRefInfo> typeDict, IMethod method)
		{
			TypeRefInfo typeInfo;
			if (!MemberReferenceFinder.TryGetTypeRefInfo(typeDict, method.DeclaringType, out typeInfo))
			{
				return;
			}
			string methodName = method.Name;
			Dictionary<IMethod, HashSet<IMethod>> dict;
			if (methodName.StartsWith("get_") || methodName.StartsWith("set_"))
			{
				dict = typeInfo.PropertyDict;
			}
			else if (methodName.StartsWith("add_") || methodName.StartsWith("remove_") || methodName.StartsWith("raise_"))
			{
				dict = typeInfo.EventDict;
			}
			else
			{
				dict = typeInfo.MethodDict;
			}
			HashSet<IMethod> hash;
			if (!dict.TryGetValue(method, out hash))
			{
				dict.Add(method, hash = new HashSet<IMethod>());
			}
			hash.Add(method);
		}

		// Token: 0x040010BE RID: 4286
		private readonly ModuleDefMD module;
	}
}
