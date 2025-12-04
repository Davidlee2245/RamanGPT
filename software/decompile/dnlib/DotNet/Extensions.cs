using System;
using System.Collections.Generic;
using System.Reflection;

namespace dnlib.DotNet
{
	// Token: 0x02000050 RID: 80
	public static class Extensions
	{
		// Token: 0x060002C9 RID: 713 RVA: 0x00007EDC File Offset: 0x000060DC
		internal static string GetName(this AssemblyHashAlgorithm hashAlg)
		{
			switch (hashAlg)
			{
			case AssemblyHashAlgorithm.MD2:
				return null;
			case AssemblyHashAlgorithm.MD4:
				return null;
			case AssemblyHashAlgorithm.MD5:
				return "MD5";
			case AssemblyHashAlgorithm.SHA1:
				return "SHA1";
			case AssemblyHashAlgorithm.MAC:
				return null;
			case AssemblyHashAlgorithm.SSL3_SHAMD5:
				return null;
			case AssemblyHashAlgorithm.HMAC:
				return null;
			case AssemblyHashAlgorithm.TLS1PRF:
				return null;
			case AssemblyHashAlgorithm.HASH_REPLACE_OWF:
				return null;
			case AssemblyHashAlgorithm.SHA_256:
				return "SHA256";
			case AssemblyHashAlgorithm.SHA_384:
				return "SHA384";
			case AssemblyHashAlgorithm.SHA_512:
				return "SHA512";
			}
			return null;
		}

		// Token: 0x060002CA RID: 714 RVA: 0x00007F76 File Offset: 0x00006176
		public static TypeSig GetFieldType(this FieldSig sig)
		{
			if (sig == null)
			{
				return null;
			}
			return sig.Type;
		}

		// Token: 0x060002CB RID: 715 RVA: 0x00007F83 File Offset: 0x00006183
		public static TypeSig GetRetType(this MethodBaseSig sig)
		{
			if (sig == null)
			{
				return null;
			}
			return sig.RetType;
		}

		// Token: 0x060002CC RID: 716 RVA: 0x00007F90 File Offset: 0x00006190
		public static IList<TypeSig> GetParams(this MethodBaseSig sig)
		{
			return ((sig != null) ? sig.Params : null) ?? new List<TypeSig>();
		}

		// Token: 0x060002CD RID: 717 RVA: 0x00007FA7 File Offset: 0x000061A7
		public static int GetParamCount(this MethodBaseSig sig)
		{
			if (sig == null)
			{
				return 0;
			}
			return sig.Params.Count;
		}

		// Token: 0x060002CE RID: 718 RVA: 0x00007FB9 File Offset: 0x000061B9
		public static uint GetGenParamCount(this MethodBaseSig sig)
		{
			if (sig == null)
			{
				return 0U;
			}
			return sig.GenParamCount;
		}

		// Token: 0x060002CF RID: 719 RVA: 0x00007FC6 File Offset: 0x000061C6
		public static IList<TypeSig> GetParamsAfterSentinel(this MethodBaseSig sig)
		{
			if (sig == null)
			{
				return null;
			}
			return sig.ParamsAfterSentinel;
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x00007FD3 File Offset: 0x000061D3
		public static IList<TypeSig> GetLocals(this LocalSig sig)
		{
			return ((sig != null) ? sig.Locals : null) ?? new List<TypeSig>();
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x00007FEA File Offset: 0x000061EA
		public static IList<TypeSig> GetGenericArguments(this GenericInstMethodSig sig)
		{
			return ((sig != null) ? sig.GenericArguments : null) ?? new List<TypeSig>();
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x00008001 File Offset: 0x00006201
		public static bool GetIsDefault(this CallingConventionSig sig)
		{
			return sig != null && sig.IsDefault;
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x0000800E File Offset: 0x0000620E
		public static bool IsPrimitive(this ElementType etype)
		{
			return etype - ElementType.Boolean <= 11 || etype - ElementType.I <= 2;
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x00008024 File Offset: 0x00006224
		public static int GetPrimitiveSize(this ElementType etype, int ptrSize = -1)
		{
			switch (etype)
			{
			case ElementType.Boolean:
			case ElementType.I1:
			case ElementType.U1:
				return 1;
			case ElementType.Char:
			case ElementType.I2:
			case ElementType.U2:
				return 2;
			case ElementType.I4:
			case ElementType.U4:
			case ElementType.R4:
				return 4;
			case ElementType.I8:
			case ElementType.U8:
			case ElementType.R8:
				return 8;
			case ElementType.Ptr:
			case ElementType.I:
			case ElementType.U:
			case ElementType.FnPtr:
				return ptrSize;
			}
			return -1;
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x000080B0 File Offset: 0x000062B0
		public static bool IsValueType(this ElementType etype)
		{
			switch (etype)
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
			case ElementType.ValueType:
			case ElementType.TypedByRef:
			case ElementType.ValueArray:
			case ElementType.I:
			case ElementType.U:
			case ElementType.R:
				return true;
			case ElementType.GenericInst:
				return false;
			}
			return false;
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x000081E2 File Offset: 0x000063E2
		public static AssemblyDef Resolve(this IAssemblyResolver self, AssemblyName assembly, ModuleDef sourceModule)
		{
			if (assembly == null)
			{
				return null;
			}
			return self.Resolve(new AssemblyNameInfo(assembly), sourceModule);
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x000081F6 File Offset: 0x000063F6
		public static AssemblyDef Resolve(this IAssemblyResolver self, string asmFullName, ModuleDef sourceModule)
		{
			if (asmFullName == null)
			{
				return null;
			}
			return self.Resolve(new AssemblyNameInfo(asmFullName), sourceModule);
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x0000820C File Offset: 0x0000640C
		public static AssemblyDef ResolveThrow(this IAssemblyResolver self, IAssembly assembly, ModuleDef sourceModule)
		{
			if (assembly == null)
			{
				return null;
			}
			AssemblyDef assemblyDef = self.Resolve(assembly, sourceModule);
			if (assemblyDef != null)
			{
				return assemblyDef;
			}
			throw new AssemblyResolveException(string.Format("Could not resolve assembly: {0}", assembly));
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x0000823C File Offset: 0x0000643C
		public static AssemblyDef ResolveThrow(this IAssemblyResolver self, AssemblyName assembly, ModuleDef sourceModule)
		{
			if (assembly == null)
			{
				return null;
			}
			AssemblyDef assemblyDef = self.Resolve(new AssemblyNameInfo(assembly), sourceModule);
			if (assemblyDef != null)
			{
				return assemblyDef;
			}
			throw new AssemblyResolveException(string.Format("Could not resolve assembly: {0}", assembly));
		}

		// Token: 0x060002DA RID: 730 RVA: 0x00008274 File Offset: 0x00006474
		public static AssemblyDef ResolveThrow(this IAssemblyResolver self, string asmFullName, ModuleDef sourceModule)
		{
			if (asmFullName == null)
			{
				return null;
			}
			AssemblyDef assemblyDef = self.Resolve(new AssemblyNameInfo(asmFullName), sourceModule);
			if (assemblyDef != null)
			{
				return assemblyDef;
			}
			throw new AssemblyResolveException("Could not resolve assembly: " + asmFullName);
		}

		// Token: 0x060002DB RID: 731 RVA: 0x000082AC File Offset: 0x000064AC
		public static bool IsCorLib(this IAssembly asm)
		{
			AssemblyDef assemblyDef = asm as AssemblyDef;
			if (assemblyDef != null)
			{
				ModuleDef manifestModule = assemblyDef.ManifestModule;
				if (manifestModule != null)
				{
					bool? isCoreLibraryModule = manifestModule.IsCoreLibraryModule;
					if (isCoreLibraryModule != null)
					{
						return isCoreLibraryModule.Value;
					}
				}
			}
			string text;
			return asm != null && UTF8String.IsNullOrEmpty(asm.Culture) && ((text = UTF8String.ToSystemStringOrEmpty(asm.Name)).Equals("mscorlib", StringComparison.OrdinalIgnoreCase) || text.Equals("System.Runtime", StringComparison.OrdinalIgnoreCase) || text.Equals("System.Private.CoreLib", StringComparison.OrdinalIgnoreCase) || text.Equals("netstandard", StringComparison.OrdinalIgnoreCase) || text.Equals("corefx", StringComparison.OrdinalIgnoreCase));
		}

		// Token: 0x060002DC RID: 732 RVA: 0x00008349 File Offset: 0x00006549
		public static AssemblyRef ToAssemblyRef(this IAssembly asm)
		{
			if (asm == null)
			{
				return null;
			}
			return new AssemblyRefUser(asm.Name, asm.Version, asm.PublicKeyOrToken, asm.Culture)
			{
				Attributes = asm.Attributes
			};
		}

		// Token: 0x060002DD RID: 733 RVA: 0x0000837C File Offset: 0x0000657C
		public static TypeSig ToTypeSig(this ITypeDefOrRef type, bool checkValueType = true)
		{
			if (type == null)
			{
				return null;
			}
			ModuleDef module = type.Module;
			if (module != null)
			{
				CorLibTypeSig corLibTypeSig = module.CorLibTypes.GetCorLibTypeSig(type);
				if (corLibTypeSig != null)
				{
					return corLibTypeSig;
				}
			}
			TypeDef typeDef = type as TypeDef;
			if (typeDef != null)
			{
				return Extensions.CreateClassOrValueType(type, checkValueType && typeDef.IsValueType);
			}
			TypeRef typeRef = type as TypeRef;
			if (typeRef != null)
			{
				if (checkValueType)
				{
					typeDef = typeRef.Resolve();
				}
				return Extensions.CreateClassOrValueType(type, typeDef != null && typeDef.IsValueType);
			}
			TypeSpec typeSpec = type as TypeSpec;
			if (typeSpec != null)
			{
				return typeSpec.TypeSig;
			}
			return null;
		}

		// Token: 0x060002DE RID: 734 RVA: 0x00008403 File Offset: 0x00006603
		private static TypeSig CreateClassOrValueType(ITypeDefOrRef type, bool isValueType)
		{
			if (isValueType)
			{
				return new ValueTypeSig(type);
			}
			return new ClassSig(type);
		}

		// Token: 0x060002DF RID: 735 RVA: 0x00008418 File Offset: 0x00006618
		public static TypeDefOrRefSig TryGetTypeDefOrRefSig(this ITypeDefOrRef type)
		{
			TypeSpec typeSpec = type as TypeSpec;
			if (typeSpec != null)
			{
				return typeSpec.TypeSig.RemovePinnedAndModifiers() as TypeDefOrRefSig;
			}
			return null;
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x00008444 File Offset: 0x00006644
		public static ClassOrValueTypeSig TryGetClassOrValueTypeSig(this ITypeDefOrRef type)
		{
			TypeSpec typeSpec = type as TypeSpec;
			if (typeSpec != null)
			{
				return typeSpec.TypeSig.RemovePinnedAndModifiers() as ClassOrValueTypeSig;
			}
			return null;
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x00008470 File Offset: 0x00006670
		public static ValueTypeSig TryGetValueTypeSig(this ITypeDefOrRef type)
		{
			TypeSpec typeSpec = type as TypeSpec;
			if (typeSpec != null)
			{
				return typeSpec.TypeSig.RemovePinnedAndModifiers() as ValueTypeSig;
			}
			return null;
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x0000849C File Offset: 0x0000669C
		public static ClassSig TryGetClassSig(this ITypeDefOrRef type)
		{
			TypeSpec typeSpec = type as TypeSpec;
			if (typeSpec != null)
			{
				return typeSpec.TypeSig.RemovePinnedAndModifiers() as ClassSig;
			}
			return null;
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x000084C8 File Offset: 0x000066C8
		public static GenericSig TryGetGenericSig(this ITypeDefOrRef type)
		{
			TypeSpec typeSpec = type as TypeSpec;
			if (typeSpec != null)
			{
				return typeSpec.TypeSig.RemovePinnedAndModifiers() as GenericSig;
			}
			return null;
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x000084F4 File Offset: 0x000066F4
		public static GenericVar TryGetGenericVar(this ITypeDefOrRef type)
		{
			TypeSpec typeSpec = type as TypeSpec;
			if (typeSpec != null)
			{
				return typeSpec.TypeSig.RemovePinnedAndModifiers() as GenericVar;
			}
			return null;
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x00008520 File Offset: 0x00006720
		public static GenericMVar TryGetGenericMVar(this ITypeDefOrRef type)
		{
			TypeSpec typeSpec = type as TypeSpec;
			if (typeSpec != null)
			{
				return typeSpec.TypeSig.RemovePinnedAndModifiers() as GenericMVar;
			}
			return null;
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x0000854C File Offset: 0x0000674C
		public static GenericInstSig TryGetGenericInstSig(this ITypeDefOrRef type)
		{
			TypeSpec typeSpec = type as TypeSpec;
			if (typeSpec != null)
			{
				return typeSpec.TypeSig.RemovePinnedAndModifiers() as GenericInstSig;
			}
			return null;
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x00008578 File Offset: 0x00006778
		public static PtrSig TryGetPtrSig(this ITypeDefOrRef type)
		{
			TypeSpec typeSpec = type as TypeSpec;
			if (typeSpec != null)
			{
				return typeSpec.TypeSig.RemovePinnedAndModifiers() as PtrSig;
			}
			return null;
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x000085A4 File Offset: 0x000067A4
		public static ByRefSig TryGetByRefSig(this ITypeDefOrRef type)
		{
			TypeSpec typeSpec = type as TypeSpec;
			if (typeSpec != null)
			{
				return typeSpec.TypeSig.RemovePinnedAndModifiers() as ByRefSig;
			}
			return null;
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x000085D0 File Offset: 0x000067D0
		public static ArraySig TryGetArraySig(this ITypeDefOrRef type)
		{
			TypeSpec typeSpec = type as TypeSpec;
			if (typeSpec != null)
			{
				return typeSpec.TypeSig.RemovePinnedAndModifiers() as ArraySig;
			}
			return null;
		}

		// Token: 0x060002EA RID: 746 RVA: 0x000085FC File Offset: 0x000067FC
		public static SZArraySig TryGetSZArraySig(this ITypeDefOrRef type)
		{
			TypeSpec typeSpec = type as TypeSpec;
			if (typeSpec != null)
			{
				return typeSpec.TypeSig.RemovePinnedAndModifiers() as SZArraySig;
			}
			return null;
		}

		// Token: 0x060002EB RID: 747 RVA: 0x00008625 File Offset: 0x00006825
		public static ITypeDefOrRef GetBaseTypeThrow(this ITypeDefOrRef tdr)
		{
			return tdr.GetBaseType(true);
		}

		// Token: 0x060002EC RID: 748 RVA: 0x00008630 File Offset: 0x00006830
		public static ITypeDefOrRef GetBaseType(this ITypeDefOrRef tdr, bool throwOnResolveFailure = false)
		{
			TypeDef typeDef = tdr as TypeDef;
			if (typeDef != null)
			{
				return typeDef.BaseType;
			}
			TypeRef typeRef = tdr as TypeRef;
			if (typeRef != null)
			{
				typeDef = (throwOnResolveFailure ? typeRef.ResolveThrow() : typeRef.Resolve());
				if (typeDef == null)
				{
					return null;
				}
				return typeDef.BaseType;
			}
			else
			{
				TypeSpec typeSpec = tdr as TypeSpec;
				if (typeSpec == null)
				{
					return null;
				}
				GenericInstSig genericInstSig = typeSpec.TypeSig.ToGenericInstSig();
				if (genericInstSig != null)
				{
					ClassOrValueTypeSig genericType = genericInstSig.GenericType;
					tdr = ((genericType != null) ? genericType.TypeDefOrRef : null);
				}
				else
				{
					TypeDefOrRefSig typeDefOrRefSig = typeSpec.TypeSig.ToTypeDefOrRefSig();
					tdr = ((typeDefOrRefSig != null) ? typeDefOrRefSig.TypeDefOrRef : null);
				}
				typeDef = (tdr as TypeDef);
				if (typeDef != null)
				{
					return typeDef.BaseType;
				}
				typeRef = (tdr as TypeRef);
				if (typeRef == null)
				{
					return null;
				}
				typeDef = (throwOnResolveFailure ? typeRef.ResolveThrow() : typeRef.Resolve());
				if (typeDef == null)
				{
					return null;
				}
				return typeDef.BaseType;
			}
		}

		// Token: 0x060002ED RID: 749 RVA: 0x000086FC File Offset: 0x000068FC
		public static TypeDef ResolveTypeDef(this ITypeDefOrRef tdr)
		{
			TypeDef typeDef = tdr as TypeDef;
			if (typeDef != null)
			{
				return typeDef;
			}
			TypeRef typeRef = tdr as TypeRef;
			if (typeRef != null)
			{
				return typeRef.Resolve();
			}
			if (tdr == null)
			{
				return null;
			}
			tdr = tdr.ScopeType;
			typeDef = (tdr as TypeDef);
			if (typeDef != null)
			{
				return typeDef;
			}
			typeRef = (tdr as TypeRef);
			if (typeRef != null)
			{
				return typeRef.Resolve();
			}
			return null;
		}

		// Token: 0x060002EE RID: 750 RVA: 0x00008754 File Offset: 0x00006954
		public static TypeDef ResolveTypeDefThrow(this ITypeDefOrRef tdr)
		{
			TypeDef typeDef = tdr as TypeDef;
			if (typeDef != null)
			{
				return typeDef;
			}
			TypeRef typeRef = tdr as TypeRef;
			if (typeRef != null)
			{
				return typeRef.ResolveThrow();
			}
			if (tdr == null)
			{
				throw new TypeResolveException("Can't resolve a null pointer");
			}
			tdr = tdr.ScopeType;
			typeDef = (tdr as TypeDef);
			if (typeDef != null)
			{
				return typeDef;
			}
			typeRef = (tdr as TypeRef);
			if (typeRef != null)
			{
				return typeRef.ResolveThrow();
			}
			throw new TypeResolveException(string.Format("Could not resolve type: {0} ({1})", tdr, (tdr != null) ? tdr.DefinitionAssembly : null));
		}

		// Token: 0x060002EF RID: 751 RVA: 0x000087D0 File Offset: 0x000069D0
		public static FieldDef ResolveFieldDef(this IField field)
		{
			FieldDef fieldDef = field as FieldDef;
			if (fieldDef != null)
			{
				return fieldDef;
			}
			MemberRef memberRef = field as MemberRef;
			if (memberRef != null)
			{
				return memberRef.ResolveField();
			}
			return null;
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x000087FC File Offset: 0x000069FC
		public static FieldDef ResolveFieldDefThrow(this IField field)
		{
			FieldDef fieldDef = field as FieldDef;
			if (fieldDef != null)
			{
				return fieldDef;
			}
			MemberRef memberRef = field as MemberRef;
			if (memberRef != null)
			{
				return memberRef.ResolveFieldThrow();
			}
			throw new MemberRefResolveException(string.Format("Could not resolve field: {0}", field));
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x00008838 File Offset: 0x00006A38
		public static MethodDef ResolveMethodDef(this IMethod method)
		{
			MethodDef methodDef = method as MethodDef;
			if (methodDef != null)
			{
				return methodDef;
			}
			MemberRef memberRef = method as MemberRef;
			if (memberRef != null)
			{
				return memberRef.ResolveMethod();
			}
			MethodSpec methodSpec = method as MethodSpec;
			if (methodSpec != null)
			{
				methodDef = (methodSpec.Method as MethodDef);
				if (methodDef != null)
				{
					return methodDef;
				}
				memberRef = (methodSpec.Method as MemberRef);
				if (memberRef != null)
				{
					return memberRef.ResolveMethod();
				}
			}
			return null;
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x00008894 File Offset: 0x00006A94
		public static MethodDef ResolveMethodDefThrow(this IMethod method)
		{
			MethodDef methodDef = method as MethodDef;
			if (methodDef != null)
			{
				return methodDef;
			}
			MemberRef memberRef = method as MemberRef;
			if (memberRef != null)
			{
				return memberRef.ResolveMethodThrow();
			}
			MethodSpec methodSpec = method as MethodSpec;
			if (methodSpec != null)
			{
				methodDef = (methodSpec.Method as MethodDef);
				if (methodDef != null)
				{
					return methodDef;
				}
				memberRef = (methodSpec.Method as MemberRef);
				if (memberRef != null)
				{
					return memberRef.ResolveMethodThrow();
				}
			}
			throw new MemberRefResolveException(string.Format("Could not resolve method: {0}", method));
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x00008900 File Offset: 0x00006B00
		internal static IAssembly GetDefinitionAssembly(this MemberRef mr)
		{
			if (mr == null)
			{
				return null;
			}
			IMemberRefParent @class = mr.Class;
			ITypeDefOrRef typeDefOrRef = @class as ITypeDefOrRef;
			if (typeDefOrRef != null)
			{
				return typeDefOrRef.DefinitionAssembly;
			}
			if (@class is ModuleRef)
			{
				ModuleDef module = mr.Module;
				if (module == null)
				{
					return null;
				}
				return module.Assembly;
			}
			else
			{
				MethodDef methodDef = @class as MethodDef;
				if (methodDef == null)
				{
					return null;
				}
				TypeDef declaringType = methodDef.DeclaringType;
				if (declaringType == null)
				{
					return null;
				}
				return declaringType.DefinitionAssembly;
			}
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x00008961 File Offset: 0x00006B61
		public static IList<TypeSig> GetParams(this IMethod method)
		{
			if (method == null)
			{
				return null;
			}
			return method.MethodSig.GetParams();
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x00008973 File Offset: 0x00006B73
		public static int GetParamCount(this IMethod method)
		{
			if (method == null)
			{
				return 0;
			}
			return method.MethodSig.GetParamCount();
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x00008985 File Offset: 0x00006B85
		public static bool HasParams(this IMethod method)
		{
			return method.GetParamCount() > 0;
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x00008990 File Offset: 0x00006B90
		public static TypeSig GetParam(this IMethod method, int index)
		{
			if (method == null)
			{
				return null;
			}
			MethodSig methodSig = method.MethodSig;
			if (methodSig == null)
			{
				return null;
			}
			return methodSig.Params[index];
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x000089B0 File Offset: 0x00006BB0
		public static ITypeDefOrRef ToTypeDefOrRef(this TypeSig sig)
		{
			if (sig == null)
			{
				return null;
			}
			TypeDefOrRefSig typeDefOrRefSig = sig as TypeDefOrRefSig;
			if (typeDefOrRefSig != null)
			{
				return typeDefOrRefSig.TypeDefOrRef;
			}
			ModuleDef module = sig.Module;
			if (module == null)
			{
				return new TypeSpecUser(sig);
			}
			return module.UpdateRowId<TypeSpecUser>(new TypeSpecUser(sig));
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x000089F0 File Offset: 0x00006BF0
		internal static bool IsPrimitive(this IType tdr)
		{
			if (tdr == null)
			{
				return false;
			}
			if (!tdr.DefinitionAssembly.IsCorLib())
			{
				return false;
			}
			string fullName = tdr.FullName;
			if (fullName != null)
			{
				uint num = <PrivateImplementationDetails>.ComputeStringHash(fullName);
				if (num <= 1764058053U)
				{
					if (num <= 875577056U)
					{
						if (num != 347085918U)
						{
							if (num != 848225627U)
							{
								if (num != 875577056U)
								{
									return false;
								}
								if (!(fullName == "System.UInt64"))
								{
									return false;
								}
							}
							else if (!(fullName == "System.Double"))
							{
								return false;
							}
						}
						else if (!(fullName == "System.Boolean"))
						{
							return false;
						}
					}
					else if (num <= 1599499907U)
					{
						if (num != 942540437U)
						{
							if (num != 1599499907U)
							{
								return false;
							}
							if (!(fullName == "System.IntPtr"))
							{
								return false;
							}
						}
						else if (!(fullName == "System.UInt16"))
						{
							return false;
						}
					}
					else if (num != 1697786220U)
					{
						if (num != 1764058053U)
						{
							return false;
						}
						if (!(fullName == "System.Int64"))
						{
							return false;
						}
					}
					else if (!(fullName == "System.Int16"))
					{
						return false;
					}
				}
				else if (num <= 2747029693U)
				{
					if (num != 2185383742U)
					{
						if (num != 2249825754U)
						{
							if (num != 2747029693U)
							{
								return false;
							}
							if (!(fullName == "System.SByte"))
							{
								return false;
							}
						}
						else if (!(fullName == "System.Char"))
						{
							return false;
						}
					}
					else if (!(fullName == "System.Single"))
					{
						return false;
					}
				}
				else if (num <= 3291009739U)
				{
					if (num != 3079944380U)
					{
						if (num != 3291009739U)
						{
							return false;
						}
						if (!(fullName == "System.UInt32"))
						{
							return false;
						}
					}
					else if (!(fullName == "System.Byte"))
					{
						return false;
					}
				}
				else if (num != 3482805428U)
				{
					if (num != 4180476474U)
					{
						return false;
					}
					if (!(fullName == "System.Int32"))
					{
						return false;
					}
				}
				else if (!(fullName == "System.UIntPtr"))
				{
					return false;
				}
				return true;
			}
			return false;
		}

		// Token: 0x060002FA RID: 762 RVA: 0x00008BEC File Offset: 0x00006DEC
		public static CorLibTypeSig GetCorLibTypeSig(this ICorLibTypes self, ITypeDefOrRef type)
		{
			TypeDef typeDef = type as TypeDef;
			CorLibTypeSig corLibTypeSig;
			if (typeDef != null && typeDef.DeclaringType == null && (corLibTypeSig = self.GetCorLibTypeSig(typeDef.Namespace, typeDef.Name, typeDef.DefinitionAssembly)) != null)
			{
				return corLibTypeSig;
			}
			TypeRef typeRef = type as TypeRef;
			if (typeRef != null && !(typeRef.ResolutionScope is TypeRef) && (corLibTypeSig = self.GetCorLibTypeSig(typeRef.Namespace, typeRef.Name, typeRef.DefinitionAssembly)) != null)
			{
				return corLibTypeSig;
			}
			return null;
		}

		// Token: 0x060002FB RID: 763 RVA: 0x00008C5F File Offset: 0x00006E5F
		public static CorLibTypeSig GetCorLibTypeSig(this ICorLibTypes self, UTF8String @namespace, UTF8String name, IAssembly defAsm)
		{
			return self.GetCorLibTypeSig(UTF8String.ToSystemStringOrEmpty(@namespace), UTF8String.ToSystemStringOrEmpty(name), defAsm);
		}

		// Token: 0x060002FC RID: 764 RVA: 0x00008C74 File Offset: 0x00006E74
		public static CorLibTypeSig GetCorLibTypeSig(this ICorLibTypes self, string @namespace, string name, IAssembly defAsm)
		{
			if (@namespace != "System")
			{
				return null;
			}
			if (defAsm == null || !defAsm.IsCorLib())
			{
				return null;
			}
			if (name != null)
			{
				uint num = <PrivateImplementationDetails>.ComputeStringHash(name);
				if (num <= 2187444805U)
				{
					if (num <= 765439473U)
					{
						if (num <= 679076413U)
						{
							if (num != 423635464U)
							{
								if (num == 679076413U)
								{
									if (name == "Char")
									{
										return self.Char;
									}
								}
							}
							else if (name == "SByte")
							{
								return self.SByte;
							}
						}
						else if (num != 697196164U)
						{
							if (num == 765439473U)
							{
								if (name == "Int16")
								{
									return self.Int16;
								}
							}
						}
						else if (name == "Int64")
						{
							return self.Int64;
						}
					}
					else if (num <= 1324880019U)
					{
						if (num != 1323747186U)
						{
							if (num == 1324880019U)
							{
								if (name == "UInt64")
								{
									return self.UInt64;
								}
							}
						}
						else if (name == "UInt16")
						{
							return self.UInt16;
						}
					}
					else if (num != 1489158872U)
					{
						if (num != 1615808600U)
						{
							if (num == 2187444805U)
							{
								if (name == "UIntPtr")
								{
									return self.UIntPtr;
								}
							}
						}
						else if (name == "String")
						{
							return self.String;
						}
					}
					else if (name == "IntPtr")
					{
						return self.IntPtr;
					}
				}
				else if (num <= 3370340735U)
				{
					if (num <= 2711245919U)
					{
						if (num != 2386971688U)
						{
							if (num == 2711245919U)
							{
								if (name == "Int32")
								{
									return self.Int32;
								}
							}
						}
						else if (name == "Double")
						{
							return self.Double;
						}
					}
					else if (num != 3145356080U)
					{
						if (num == 3370340735U)
						{
							if (name == "Void")
							{
								return self.Void;
							}
						}
					}
					else if (name == "TypedReference")
					{
						return self.TypedReference;
					}
				}
				else if (num <= 3538687084U)
				{
					if (num != 3409549631U)
					{
						if (num == 3538687084U)
						{
							if (name == "UInt32")
							{
								return self.UInt32;
							}
						}
					}
					else if (name == "Byte")
					{
						return self.Byte;
					}
				}
				else if (num != 3851314394U)
				{
					if (num != 3969205087U)
					{
						if (num == 4051133705U)
						{
							if (name == "Single")
							{
								return self.Single;
							}
						}
					}
					else if (name == "Boolean")
					{
						return self.Boolean;
					}
				}
				else if (name == "Object")
				{
					return self.Object;
				}
			}
			return null;
		}

		// Token: 0x060002FD RID: 765 RVA: 0x00008FF8 File Offset: 0x000071F8
		public static void Error(this ILogger logger, object sender, string message)
		{
			logger.Log(sender, LoggerEvent.Error, "{0}", new object[]
			{
				message
			});
		}

		// Token: 0x060002FE RID: 766 RVA: 0x00009011 File Offset: 0x00007211
		public static void Error(this ILogger logger, object sender, string message, object arg1)
		{
			logger.Log(sender, LoggerEvent.Error, message, new object[]
			{
				arg1
			});
		}

		// Token: 0x060002FF RID: 767 RVA: 0x00009026 File Offset: 0x00007226
		public static void Error(this ILogger logger, object sender, string message, object arg1, object arg2)
		{
			logger.Log(sender, LoggerEvent.Error, message, new object[]
			{
				arg1,
				arg2
			});
		}

		// Token: 0x06000300 RID: 768 RVA: 0x00009040 File Offset: 0x00007240
		public static void Error(this ILogger logger, object sender, string message, object arg1, object arg2, object arg3)
		{
			logger.Log(sender, LoggerEvent.Error, message, new object[]
			{
				arg1,
				arg2,
				arg3
			});
		}

		// Token: 0x06000301 RID: 769 RVA: 0x0000905F File Offset: 0x0000725F
		public static void Error(this ILogger logger, object sender, string message, object arg1, object arg2, object arg3, object arg4)
		{
			logger.Log(sender, LoggerEvent.Error, message, new object[]
			{
				arg1,
				arg2,
				arg3,
				arg4
			});
		}

		// Token: 0x06000302 RID: 770 RVA: 0x00009083 File Offset: 0x00007283
		public static void Error(this ILogger logger, object sender, string message, params object[] args)
		{
			logger.Log(sender, LoggerEvent.Error, message, args);
		}

		// Token: 0x06000303 RID: 771 RVA: 0x0000908F File Offset: 0x0000728F
		public static void Warning(this ILogger logger, object sender, string message)
		{
			logger.Log(sender, LoggerEvent.Warning, "{0}", new object[]
			{
				message
			});
		}

		// Token: 0x06000304 RID: 772 RVA: 0x000090A8 File Offset: 0x000072A8
		public static void Warning(this ILogger logger, object sender, string message, object arg1)
		{
			logger.Log(sender, LoggerEvent.Warning, message, new object[]
			{
				arg1
			});
		}

		// Token: 0x06000305 RID: 773 RVA: 0x000090BD File Offset: 0x000072BD
		public static void Warning(this ILogger logger, object sender, string message, object arg1, object arg2)
		{
			logger.Log(sender, LoggerEvent.Warning, message, new object[]
			{
				arg1,
				arg2
			});
		}

		// Token: 0x06000306 RID: 774 RVA: 0x000090D7 File Offset: 0x000072D7
		public static void Warning(this ILogger logger, object sender, string message, object arg1, object arg2, object arg3)
		{
			logger.Log(sender, LoggerEvent.Warning, message, new object[]
			{
				arg1,
				arg2,
				arg3
			});
		}

		// Token: 0x06000307 RID: 775 RVA: 0x000090F6 File Offset: 0x000072F6
		public static void Warning(this ILogger logger, object sender, string message, object arg1, object arg2, object arg3, object arg4)
		{
			logger.Log(sender, LoggerEvent.Warning, message, new object[]
			{
				arg1,
				arg2,
				arg3,
				arg4
			});
		}

		// Token: 0x06000308 RID: 776 RVA: 0x0000911A File Offset: 0x0000731A
		public static void Warning(this ILogger logger, object sender, string message, params object[] args)
		{
			logger.Log(sender, LoggerEvent.Warning, message, args);
		}

		// Token: 0x06000309 RID: 777 RVA: 0x00009126 File Offset: 0x00007326
		public static void Info(this ILogger logger, object sender, string message)
		{
			logger.Log(sender, LoggerEvent.Info, "{0}", new object[]
			{
				message
			});
		}

		// Token: 0x0600030A RID: 778 RVA: 0x0000913F File Offset: 0x0000733F
		public static void Info(this ILogger logger, object sender, string message, object arg1)
		{
			logger.Log(sender, LoggerEvent.Info, message, new object[]
			{
				arg1
			});
		}

		// Token: 0x0600030B RID: 779 RVA: 0x00009154 File Offset: 0x00007354
		public static void Info(this ILogger logger, object sender, string message, object arg1, object arg2)
		{
			logger.Log(sender, LoggerEvent.Info, message, new object[]
			{
				arg1,
				arg2
			});
		}

		// Token: 0x0600030C RID: 780 RVA: 0x0000916E File Offset: 0x0000736E
		public static void Info(this ILogger logger, object sender, string message, object arg1, object arg2, object arg3)
		{
			logger.Log(sender, LoggerEvent.Info, message, new object[]
			{
				arg1,
				arg2,
				arg3
			});
		}

		// Token: 0x0600030D RID: 781 RVA: 0x0000918D File Offset: 0x0000738D
		public static void Info(this ILogger logger, object sender, string message, object arg1, object arg2, object arg3, object arg4)
		{
			logger.Log(sender, LoggerEvent.Info, message, new object[]
			{
				arg1,
				arg2,
				arg3,
				arg4
			});
		}

		// Token: 0x0600030E RID: 782 RVA: 0x000091B1 File Offset: 0x000073B1
		public static void Info(this ILogger logger, object sender, string message, params object[] args)
		{
			logger.Log(sender, LoggerEvent.Info, message, args);
		}

		// Token: 0x0600030F RID: 783 RVA: 0x000091BD File Offset: 0x000073BD
		public static void Verbose(this ILogger logger, object sender, string message)
		{
			logger.Log(sender, LoggerEvent.Verbose, "{0}", new object[]
			{
				message
			});
		}

		// Token: 0x06000310 RID: 784 RVA: 0x000091D6 File Offset: 0x000073D6
		public static void Verbose(this ILogger logger, object sender, string message, object arg1)
		{
			logger.Log(sender, LoggerEvent.Verbose, message, new object[]
			{
				arg1
			});
		}

		// Token: 0x06000311 RID: 785 RVA: 0x000091EB File Offset: 0x000073EB
		public static void Verbose(this ILogger logger, object sender, string message, object arg1, object arg2)
		{
			logger.Log(sender, LoggerEvent.Verbose, message, new object[]
			{
				arg1,
				arg2
			});
		}

		// Token: 0x06000312 RID: 786 RVA: 0x00009205 File Offset: 0x00007405
		public static void Verbose(this ILogger logger, object sender, string message, object arg1, object arg2, object arg3)
		{
			logger.Log(sender, LoggerEvent.Verbose, message, new object[]
			{
				arg1,
				arg2,
				arg3
			});
		}

		// Token: 0x06000313 RID: 787 RVA: 0x00009224 File Offset: 0x00007424
		public static void Verbose(this ILogger logger, object sender, string message, object arg1, object arg2, object arg3, object arg4)
		{
			logger.Log(sender, LoggerEvent.Verbose, message, new object[]
			{
				arg1,
				arg2,
				arg3,
				arg4
			});
		}

		// Token: 0x06000314 RID: 788 RVA: 0x00009248 File Offset: 0x00007448
		public static void Verbose(this ILogger logger, object sender, string message, params object[] args)
		{
			logger.Log(sender, LoggerEvent.Verbose, message, args);
		}

		// Token: 0x06000315 RID: 789 RVA: 0x00009254 File Offset: 0x00007454
		public static void VeryVerbose(this ILogger logger, object sender, string message)
		{
			logger.Log(sender, LoggerEvent.VeryVerbose, "{0}", new object[]
			{
				message
			});
		}

		// Token: 0x06000316 RID: 790 RVA: 0x0000926D File Offset: 0x0000746D
		public static void VeryVerbose(this ILogger logger, object sender, string message, object arg1)
		{
			logger.Log(sender, LoggerEvent.VeryVerbose, message, new object[]
			{
				arg1
			});
		}

		// Token: 0x06000317 RID: 791 RVA: 0x00009282 File Offset: 0x00007482
		public static void VeryVerbose(this ILogger logger, object sender, string message, object arg1, object arg2)
		{
			logger.Log(sender, LoggerEvent.VeryVerbose, message, new object[]
			{
				arg1,
				arg2
			});
		}

		// Token: 0x06000318 RID: 792 RVA: 0x0000929C File Offset: 0x0000749C
		public static void VeryVerbose(this ILogger logger, object sender, string message, object arg1, object arg2, object arg3)
		{
			logger.Log(sender, LoggerEvent.VeryVerbose, message, new object[]
			{
				arg1,
				arg2,
				arg3
			});
		}

		// Token: 0x06000319 RID: 793 RVA: 0x000092BB File Offset: 0x000074BB
		public static void VeryVerbose(this ILogger logger, object sender, string message, object arg1, object arg2, object arg3, object arg4)
		{
			logger.Log(sender, LoggerEvent.VeryVerbose, message, new object[]
			{
				arg1,
				arg2,
				arg3,
				arg4
			});
		}

		// Token: 0x0600031A RID: 794 RVA: 0x000092DF File Offset: 0x000074DF
		public static void VeryVerbose(this ILogger logger, object sender, string message, params object[] args)
		{
			logger.Log(sender, LoggerEvent.VeryVerbose, message, args);
		}

		// Token: 0x0600031B RID: 795 RVA: 0x000092EB File Offset: 0x000074EB
		public static TypeDef Resolve(this ITypeResolver self, TypeRef typeRef)
		{
			return self.Resolve(typeRef, null);
		}

		// Token: 0x0600031C RID: 796 RVA: 0x000092F5 File Offset: 0x000074F5
		public static TypeDef ResolveThrow(this ITypeResolver self, TypeRef typeRef)
		{
			return self.ResolveThrow(typeRef, null);
		}

		// Token: 0x0600031D RID: 797 RVA: 0x00009300 File Offset: 0x00007500
		public static TypeDef ResolveThrow(this ITypeResolver self, TypeRef typeRef, ModuleDef sourceModule)
		{
			TypeDef typeDef = self.Resolve(typeRef, sourceModule);
			if (typeDef != null)
			{
				return typeDef;
			}
			throw new TypeResolveException(string.Format("Could not resolve type: {0} ({1})", typeRef, (typeRef != null) ? typeRef.DefinitionAssembly : null));
		}

		// Token: 0x0600031E RID: 798 RVA: 0x00009338 File Offset: 0x00007538
		public static IMemberForwarded ResolveThrow(this IMemberRefResolver self, MemberRef memberRef)
		{
			IMemberForwarded memberForwarded = self.Resolve(memberRef);
			if (memberForwarded != null)
			{
				return memberForwarded;
			}
			throw new MemberRefResolveException(string.Format("Could not resolve method/field: {0} ({1})", memberRef, (memberRef != null) ? memberRef.GetDefinitionAssembly() : null));
		}

		// Token: 0x0600031F RID: 799 RVA: 0x0000936E File Offset: 0x0000756E
		public static FieldDef ResolveField(this IMemberRefResolver self, MemberRef memberRef)
		{
			return self.Resolve(memberRef) as FieldDef;
		}

		// Token: 0x06000320 RID: 800 RVA: 0x0000937C File Offset: 0x0000757C
		public static FieldDef ResolveFieldThrow(this IMemberRefResolver self, MemberRef memberRef)
		{
			FieldDef fieldDef = self.Resolve(memberRef) as FieldDef;
			if (fieldDef != null)
			{
				return fieldDef;
			}
			throw new MemberRefResolveException(string.Format("Could not resolve field: {0} ({1})", memberRef, (memberRef != null) ? memberRef.GetDefinitionAssembly() : null));
		}

		// Token: 0x06000321 RID: 801 RVA: 0x000093B7 File Offset: 0x000075B7
		public static MethodDef ResolveMethod(this IMemberRefResolver self, MemberRef memberRef)
		{
			return self.Resolve(memberRef) as MethodDef;
		}

		// Token: 0x06000322 RID: 802 RVA: 0x000093C8 File Offset: 0x000075C8
		public static MethodDef ResolveMethodThrow(this IMemberRefResolver self, MemberRef memberRef)
		{
			MethodDef methodDef = self.Resolve(memberRef) as MethodDef;
			if (methodDef != null)
			{
				return methodDef;
			}
			throw new MemberRefResolveException(string.Format("Could not resolve method: {0} ({1})", memberRef, (memberRef != null) ? memberRef.GetDefinitionAssembly() : null));
		}

		// Token: 0x06000323 RID: 803 RVA: 0x00009404 File Offset: 0x00007604
		public static IMDTokenProvider ResolveToken(this ITokenResolver self, uint token)
		{
			return self.ResolveToken(token, default(GenericParamContext));
		}

		// Token: 0x06000324 RID: 804 RVA: 0x00009424 File Offset: 0x00007624
		public static ITypeDefOrRef GetNonNestedTypeRefScope(this IType type)
		{
			if (type == null)
			{
				return null;
			}
			ITypeDefOrRef scopeType = type.ScopeType;
			TypeRef typeRef = scopeType as TypeRef;
			if (typeRef == null)
			{
				return scopeType;
			}
			for (int i = 0; i < 100; i++)
			{
				TypeRef typeRef2 = typeRef.ResolutionScope as TypeRef;
				if (typeRef2 == null)
				{
					return typeRef;
				}
				typeRef = typeRef2;
			}
			return typeRef;
		}

		// Token: 0x06000325 RID: 805 RVA: 0x0000946C File Offset: 0x0000766C
		public static TypeDef FindThrow(this ITypeDefFinder self, TypeRef typeRef)
		{
			TypeDef typeDef = self.Find(typeRef);
			if (typeDef != null)
			{
				return typeDef;
			}
			throw new TypeResolveException(string.Format("Could not find type: {0}", typeRef));
		}

		// Token: 0x06000326 RID: 806 RVA: 0x00009498 File Offset: 0x00007698
		public static TypeDef FindThrow(this ITypeDefFinder self, string fullName, bool isReflectionName)
		{
			TypeDef typeDef = self.Find(fullName, isReflectionName);
			if (typeDef != null)
			{
				return typeDef;
			}
			throw new TypeResolveException("Could not find type: " + fullName);
		}

		// Token: 0x06000327 RID: 807 RVA: 0x000094C3 File Offset: 0x000076C3
		public static TypeDef FindNormal(this ITypeDefFinder self, string fullName)
		{
			return self.Find(fullName, false);
		}

		// Token: 0x06000328 RID: 808 RVA: 0x000094D0 File Offset: 0x000076D0
		public static TypeDef FindNormalThrow(this ITypeDefFinder self, string fullName)
		{
			TypeDef typeDef = self.Find(fullName, false);
			if (typeDef != null)
			{
				return typeDef;
			}
			throw new TypeResolveException("Could not find type: " + fullName);
		}

		// Token: 0x06000329 RID: 809 RVA: 0x000094FB File Offset: 0x000076FB
		public static TypeDef FindReflection(this ITypeDefFinder self, string fullName)
		{
			return self.Find(fullName, true);
		}

		// Token: 0x0600032A RID: 810 RVA: 0x00009508 File Offset: 0x00007708
		public static TypeDef FindReflectionThrow(this ITypeDefFinder self, string fullName)
		{
			TypeDef typeDef = self.Find(fullName, true);
			if (typeDef != null)
			{
				return typeDef;
			}
			throw new TypeResolveException("Could not find type: " + fullName);
		}

		// Token: 0x0600032B RID: 811 RVA: 0x00009533 File Offset: 0x00007733
		public static bool TypeExists(this ITypeDefFinder self, TypeRef typeRef)
		{
			return self.Find(typeRef) != null;
		}

		// Token: 0x0600032C RID: 812 RVA: 0x00009542 File Offset: 0x00007742
		public static bool TypeExists(this ITypeDefFinder self, string fullName, bool isReflectionName)
		{
			return self.Find(fullName, isReflectionName) != null;
		}

		// Token: 0x0600032D RID: 813 RVA: 0x00009552 File Offset: 0x00007752
		public static bool TypeExistsNormal(this ITypeDefFinder self, string fullName)
		{
			return self.Find(fullName, false) != null;
		}

		// Token: 0x0600032E RID: 814 RVA: 0x00009562 File Offset: 0x00007762
		public static bool TypeExistsReflection(this ITypeDefFinder self, string fullName)
		{
			return self.Find(fullName, true) != null;
		}

		// Token: 0x0600032F RID: 815 RVA: 0x00009572 File Offset: 0x00007772
		public static TypeSig RemoveModifiers(this TypeSig a)
		{
			if (a == null)
			{
				return null;
			}
			while (a is ModifierSig)
			{
				a = a.Next;
			}
			return a;
		}

		// Token: 0x06000330 RID: 816 RVA: 0x0000958C File Offset: 0x0000778C
		public static TypeSig RemovePinned(this TypeSig a)
		{
			PinnedSig pinnedSig = a as PinnedSig;
			if (pinnedSig == null)
			{
				return a;
			}
			return pinnedSig.Next;
		}

		// Token: 0x06000331 RID: 817 RVA: 0x000095AB File Offset: 0x000077AB
		public static TypeSig RemovePinnedAndModifiers(this TypeSig a)
		{
			a = a.RemoveModifiers();
			a = a.RemovePinned();
			a = a.RemoveModifiers();
			return a;
		}

		// Token: 0x06000332 RID: 818 RVA: 0x000095C6 File Offset: 0x000077C6
		public static TypeDefOrRefSig ToTypeDefOrRefSig(this TypeSig type)
		{
			return type.RemovePinnedAndModifiers() as TypeDefOrRefSig;
		}

		// Token: 0x06000333 RID: 819 RVA: 0x000095D3 File Offset: 0x000077D3
		public static ClassOrValueTypeSig ToClassOrValueTypeSig(this TypeSig type)
		{
			return type.RemovePinnedAndModifiers() as ClassOrValueTypeSig;
		}

		// Token: 0x06000334 RID: 820 RVA: 0x000095E0 File Offset: 0x000077E0
		public static ValueTypeSig ToValueTypeSig(this TypeSig type)
		{
			return type.RemovePinnedAndModifiers() as ValueTypeSig;
		}

		// Token: 0x06000335 RID: 821 RVA: 0x000095ED File Offset: 0x000077ED
		public static ClassSig ToClassSig(this TypeSig type)
		{
			return type.RemovePinnedAndModifiers() as ClassSig;
		}

		// Token: 0x06000336 RID: 822 RVA: 0x000095FA File Offset: 0x000077FA
		public static GenericSig ToGenericSig(this TypeSig type)
		{
			return type.RemovePinnedAndModifiers() as GenericSig;
		}

		// Token: 0x06000337 RID: 823 RVA: 0x00009607 File Offset: 0x00007807
		public static GenericVar ToGenericVar(this TypeSig type)
		{
			return type.RemovePinnedAndModifiers() as GenericVar;
		}

		// Token: 0x06000338 RID: 824 RVA: 0x00009614 File Offset: 0x00007814
		public static GenericMVar ToGenericMVar(this TypeSig type)
		{
			return type.RemovePinnedAndModifiers() as GenericMVar;
		}

		// Token: 0x06000339 RID: 825 RVA: 0x00009621 File Offset: 0x00007821
		public static GenericInstSig ToGenericInstSig(this TypeSig type)
		{
			return type.RemovePinnedAndModifiers() as GenericInstSig;
		}

		// Token: 0x0600033A RID: 826 RVA: 0x0000962E File Offset: 0x0000782E
		public static PtrSig ToPtrSig(this TypeSig type)
		{
			return type.RemovePinnedAndModifiers() as PtrSig;
		}

		// Token: 0x0600033B RID: 827 RVA: 0x0000963B File Offset: 0x0000783B
		public static ByRefSig ToByRefSig(this TypeSig type)
		{
			return type.RemovePinnedAndModifiers() as ByRefSig;
		}

		// Token: 0x0600033C RID: 828 RVA: 0x00009648 File Offset: 0x00007848
		public static ArraySig ToArraySig(this TypeSig type)
		{
			return type.RemovePinnedAndModifiers() as ArraySig;
		}

		// Token: 0x0600033D RID: 829 RVA: 0x00009655 File Offset: 0x00007855
		public static SZArraySig ToSZArraySig(this TypeSig type)
		{
			return type.RemovePinnedAndModifiers() as SZArraySig;
		}

		// Token: 0x0600033E RID: 830 RVA: 0x00009662 File Offset: 0x00007862
		public static TypeSig GetNext(this TypeSig self)
		{
			if (self == null)
			{
				return null;
			}
			return self.Next;
		}

		// Token: 0x0600033F RID: 831 RVA: 0x0000966F File Offset: 0x0000786F
		public static bool GetIsValueType(this TypeSig self)
		{
			return self != null && self.IsValueType;
		}

		// Token: 0x06000340 RID: 832 RVA: 0x0000967C File Offset: 0x0000787C
		public static bool GetIsPrimitive(this TypeSig self)
		{
			return self != null && self.IsPrimitive;
		}

		// Token: 0x06000341 RID: 833 RVA: 0x00009689 File Offset: 0x00007889
		public static ElementType GetElementType(this TypeSig a)
		{
			if (a != null)
			{
				return a.ElementType;
			}
			return ElementType.End;
		}

		// Token: 0x06000342 RID: 834 RVA: 0x00009696 File Offset: 0x00007896
		public static string GetFullName(this TypeSig a)
		{
			if (a != null)
			{
				return a.FullName;
			}
			return string.Empty;
		}

		// Token: 0x06000343 RID: 835 RVA: 0x000096A7 File Offset: 0x000078A7
		public static string GetName(this TypeSig a)
		{
			if (a != null)
			{
				return a.TypeName;
			}
			return string.Empty;
		}

		// Token: 0x06000344 RID: 836 RVA: 0x000096B8 File Offset: 0x000078B8
		public static string GetNamespace(this TypeSig a)
		{
			if (a != null)
			{
				return a.Namespace;
			}
			return string.Empty;
		}

		// Token: 0x06000345 RID: 837 RVA: 0x000096C9 File Offset: 0x000078C9
		public static ITypeDefOrRef TryGetTypeDefOrRef(this TypeSig a)
		{
			TypeDefOrRefSig typeDefOrRefSig = a.RemovePinnedAndModifiers() as TypeDefOrRefSig;
			if (typeDefOrRefSig == null)
			{
				return null;
			}
			return typeDefOrRefSig.TypeDefOrRef;
		}

		// Token: 0x06000346 RID: 838 RVA: 0x000096E1 File Offset: 0x000078E1
		public static TypeRef TryGetTypeRef(this TypeSig a)
		{
			TypeDefOrRefSig typeDefOrRefSig = a.RemovePinnedAndModifiers() as TypeDefOrRefSig;
			if (typeDefOrRefSig == null)
			{
				return null;
			}
			return typeDefOrRefSig.TypeRef;
		}

		// Token: 0x06000347 RID: 839 RVA: 0x000096F9 File Offset: 0x000078F9
		public static TypeDef TryGetTypeDef(this TypeSig a)
		{
			TypeDefOrRefSig typeDefOrRefSig = a.RemovePinnedAndModifiers() as TypeDefOrRefSig;
			if (typeDefOrRefSig == null)
			{
				return null;
			}
			return typeDefOrRefSig.TypeDef;
		}

		// Token: 0x06000348 RID: 840 RVA: 0x00009711 File Offset: 0x00007911
		public static TypeSpec TryGetTypeSpec(this TypeSig a)
		{
			TypeDefOrRefSig typeDefOrRefSig = a.RemovePinnedAndModifiers() as TypeDefOrRefSig;
			if (typeDefOrRefSig == null)
			{
				return null;
			}
			return typeDefOrRefSig.TypeSpec;
		}
	}
}
