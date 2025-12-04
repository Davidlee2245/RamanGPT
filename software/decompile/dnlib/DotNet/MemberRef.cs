using System;
using System.Collections.Generic;
using System.Threading;
using dnlib.DotNet.MD;
using dnlib.DotNet.Pdb;

namespace dnlib.DotNet
{
	// Token: 0x020000DF RID: 223
	public abstract class MemberRef : IHasCustomAttribute, ICodedToken, IMDTokenProvider, IMethodDefOrRef, ICustomAttributeType, IMethod, ITokenOperand, IFullName, IGenericParameterProvider, IIsTypeOrMethod, IMemberRef, IOwnerModule, IField, IContainsGenericParameter, IHasCustomDebugInformation
	{
		// Token: 0x17000361 RID: 865
		// (get) Token: 0x060009B3 RID: 2483 RVA: 0x0001A08A File Offset: 0x0001828A
		public MDToken MDToken
		{
			get
			{
				return new MDToken(Table.MemberRef, this.rid);
			}
		}

		// Token: 0x17000362 RID: 866
		// (get) Token: 0x060009B4 RID: 2484 RVA: 0x0001A099 File Offset: 0x00018299
		// (set) Token: 0x060009B5 RID: 2485 RVA: 0x0001A0A1 File Offset: 0x000182A1
		public uint Rid
		{
			get
			{
				return this.rid;
			}
			set
			{
				this.rid = value;
			}
		}

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x060009B6 RID: 2486 RVA: 0x0001A0AA File Offset: 0x000182AA
		public int HasCustomAttributeTag
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x060009B7 RID: 2487 RVA: 0x0001A0AD File Offset: 0x000182AD
		public int MethodDefOrRefTag
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x060009B8 RID: 2488 RVA: 0x0001A0B0 File Offset: 0x000182B0
		public int CustomAttributeTypeTag
		{
			get
			{
				return 3;
			}
		}

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x060009B9 RID: 2489 RVA: 0x0001A0B3 File Offset: 0x000182B3
		// (set) Token: 0x060009BA RID: 2490 RVA: 0x0001A0BB File Offset: 0x000182BB
		public IMemberRefParent Class
		{
			get
			{
				return this.@class;
			}
			set
			{
				this.@class = value;
			}
		}

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x060009BB RID: 2491 RVA: 0x0001A0C4 File Offset: 0x000182C4
		// (set) Token: 0x060009BC RID: 2492 RVA: 0x0001A0CC File Offset: 0x000182CC
		public UTF8String Name
		{
			get
			{
				return this.name;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x060009BD RID: 2493 RVA: 0x0001A0D5 File Offset: 0x000182D5
		// (set) Token: 0x060009BE RID: 2494 RVA: 0x0001A0DD File Offset: 0x000182DD
		public CallingConventionSig Signature
		{
			get
			{
				return this.signature;
			}
			set
			{
				this.signature = value;
			}
		}

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x060009BF RID: 2495 RVA: 0x0001A0E6 File Offset: 0x000182E6
		public CustomAttributeCollection CustomAttributes
		{
			get
			{
				if (this.customAttributes == null)
				{
					this.InitializeCustomAttributes();
				}
				return this.customAttributes;
			}
		}

		// Token: 0x060009C0 RID: 2496 RVA: 0x0001A0FC File Offset: 0x000182FC
		protected virtual void InitializeCustomAttributes()
		{
			Interlocked.CompareExchange<CustomAttributeCollection>(ref this.customAttributes, new CustomAttributeCollection(), null);
		}

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x060009C1 RID: 2497 RVA: 0x0001A110 File Offset: 0x00018310
		public bool HasCustomAttributes
		{
			get
			{
				return this.CustomAttributes.Count > 0;
			}
		}

		// Token: 0x1700036B RID: 875
		// (get) Token: 0x060009C2 RID: 2498 RVA: 0x0001A120 File Offset: 0x00018320
		public int HasCustomDebugInformationTag
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x060009C3 RID: 2499 RVA: 0x0001A123 File Offset: 0x00018323
		public bool HasCustomDebugInfos
		{
			get
			{
				return this.CustomDebugInfos.Count > 0;
			}
		}

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x060009C4 RID: 2500 RVA: 0x0001A133 File Offset: 0x00018333
		public IList<PdbCustomDebugInfo> CustomDebugInfos
		{
			get
			{
				if (this.customDebugInfos == null)
				{
					this.InitializeCustomDebugInfos();
				}
				return this.customDebugInfos;
			}
		}

		// Token: 0x060009C5 RID: 2501 RVA: 0x0001A149 File Offset: 0x00018349
		protected virtual void InitializeCustomDebugInfos()
		{
			Interlocked.CompareExchange<IList<PdbCustomDebugInfo>>(ref this.customDebugInfos, new List<PdbCustomDebugInfo>(), null);
		}

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x060009C6 RID: 2502 RVA: 0x0001A160 File Offset: 0x00018360
		public ITypeDefOrRef DeclaringType
		{
			get
			{
				IMemberRefParent memberRefParent = this.@class;
				ITypeDefOrRef typeDefOrRef = memberRefParent as ITypeDefOrRef;
				if (typeDefOrRef != null)
				{
					return typeDefOrRef;
				}
				MethodDef methodDef = memberRefParent as MethodDef;
				if (methodDef != null)
				{
					return methodDef.DeclaringType;
				}
				ModuleRef moduleRef = memberRefParent as ModuleRef;
				if (moduleRef == null)
				{
					return null;
				}
				TypeRefUser globalTypeRef = this.GetGlobalTypeRef(moduleRef);
				if (this.module != null)
				{
					return this.module.UpdateRowId<TypeRefUser>(globalTypeRef);
				}
				return globalTypeRef;
			}
		}

		// Token: 0x060009C7 RID: 2503 RVA: 0x0001A1C0 File Offset: 0x000183C0
		private TypeRefUser GetGlobalTypeRef(ModuleRef mr)
		{
			if (this.module == null)
			{
				return this.CreateDefaultGlobalTypeRef(mr);
			}
			TypeDef globalType = this.module.GlobalType;
			if (globalType != null && default(SigComparer).Equals(this.module, mr))
			{
				return new TypeRefUser(this.module, globalType.Namespace, globalType.Name, mr);
			}
			AssemblyDef assembly = this.module.Assembly;
			if (assembly == null)
			{
				return this.CreateDefaultGlobalTypeRef(mr);
			}
			ModuleDef moduleDef = assembly.FindModule(mr.Name);
			if (moduleDef == null)
			{
				return this.CreateDefaultGlobalTypeRef(mr);
			}
			globalType = moduleDef.GlobalType;
			if (globalType == null)
			{
				return this.CreateDefaultGlobalTypeRef(mr);
			}
			return new TypeRefUser(this.module, globalType.Namespace, globalType.Name, mr);
		}

		// Token: 0x060009C8 RID: 2504 RVA: 0x0001A278 File Offset: 0x00018478
		private TypeRefUser CreateDefaultGlobalTypeRef(ModuleRef mr)
		{
			TypeRefUser typeRefUser = new TypeRefUser(this.module, string.Empty, "<Module>", mr);
			if (this.module != null)
			{
				this.module.UpdateRowId<TypeRefUser>(typeRefUser);
			}
			return typeRefUser;
		}

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x060009C9 RID: 2505 RVA: 0x0001A2BC File Offset: 0x000184BC
		bool IIsTypeOrMethod.IsType
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000370 RID: 880
		// (get) Token: 0x060009CA RID: 2506 RVA: 0x0001A2BF File Offset: 0x000184BF
		bool IIsTypeOrMethod.IsMethod
		{
			get
			{
				return this.IsMethodRef;
			}
		}

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x060009CB RID: 2507 RVA: 0x0001A2C7 File Offset: 0x000184C7
		bool IMemberRef.IsField
		{
			get
			{
				return this.IsFieldRef;
			}
		}

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x060009CC RID: 2508 RVA: 0x0001A2CF File Offset: 0x000184CF
		bool IMemberRef.IsTypeSpec
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x060009CD RID: 2509 RVA: 0x0001A2D2 File Offset: 0x000184D2
		bool IMemberRef.IsTypeRef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x060009CE RID: 2510 RVA: 0x0001A2D5 File Offset: 0x000184D5
		bool IMemberRef.IsTypeDef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x060009CF RID: 2511 RVA: 0x0001A2D8 File Offset: 0x000184D8
		bool IMemberRef.IsMethodSpec
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x060009D0 RID: 2512 RVA: 0x0001A2DB File Offset: 0x000184DB
		bool IMemberRef.IsMethodDef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x060009D1 RID: 2513 RVA: 0x0001A2DE File Offset: 0x000184DE
		bool IMemberRef.IsMemberRef
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x060009D2 RID: 2514 RVA: 0x0001A2E1 File Offset: 0x000184E1
		bool IMemberRef.IsFieldDef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000379 RID: 889
		// (get) Token: 0x060009D3 RID: 2515 RVA: 0x0001A2E4 File Offset: 0x000184E4
		bool IMemberRef.IsPropertyDef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x060009D4 RID: 2516 RVA: 0x0001A2E7 File Offset: 0x000184E7
		bool IMemberRef.IsEventDef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x060009D5 RID: 2517 RVA: 0x0001A2EA File Offset: 0x000184EA
		bool IMemberRef.IsGenericParam
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x060009D6 RID: 2518 RVA: 0x0001A2ED File Offset: 0x000184ED
		public bool IsMethodRef
		{
			get
			{
				return this.MethodSig != null;
			}
		}

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x060009D7 RID: 2519 RVA: 0x0001A2FB File Offset: 0x000184FB
		public bool IsFieldRef
		{
			get
			{
				return this.FieldSig != null;
			}
		}

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x060009D8 RID: 2520 RVA: 0x0001A309 File Offset: 0x00018509
		// (set) Token: 0x060009D9 RID: 2521 RVA: 0x0001A316 File Offset: 0x00018516
		public MethodSig MethodSig
		{
			get
			{
				return this.signature as MethodSig;
			}
			set
			{
				this.signature = value;
			}
		}

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x060009DA RID: 2522 RVA: 0x0001A31F File Offset: 0x0001851F
		// (set) Token: 0x060009DB RID: 2523 RVA: 0x0001A32C File Offset: 0x0001852C
		public FieldSig FieldSig
		{
			get
			{
				return this.signature as FieldSig;
			}
			set
			{
				this.signature = value;
			}
		}

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x060009DC RID: 2524 RVA: 0x0001A335 File Offset: 0x00018535
		public ModuleDef Module
		{
			get
			{
				return this.module;
			}
		}

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x060009DD RID: 2525 RVA: 0x0001A340 File Offset: 0x00018540
		public bool HasThis
		{
			get
			{
				MethodSig methodSig = this.MethodSig;
				return methodSig != null && methodSig.HasThis;
			}
		}

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x060009DE RID: 2526 RVA: 0x0001A360 File Offset: 0x00018560
		public bool ExplicitThis
		{
			get
			{
				MethodSig methodSig = this.MethodSig;
				return methodSig != null && methodSig.ExplicitThis;
			}
		}

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x060009DF RID: 2527 RVA: 0x0001A380 File Offset: 0x00018580
		public CallingConvention CallingConvention
		{
			get
			{
				MethodSig methodSig = this.MethodSig;
				if (methodSig != null)
				{
					return methodSig.CallingConvention & CallingConvention.Mask;
				}
				return CallingConvention.Default;
			}
		}

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x060009E0 RID: 2528 RVA: 0x0001A3A2 File Offset: 0x000185A2
		// (set) Token: 0x060009E1 RID: 2529 RVA: 0x0001A3B8 File Offset: 0x000185B8
		public TypeSig ReturnType
		{
			get
			{
				MethodSig methodSig = this.MethodSig;
				if (methodSig == null)
				{
					return null;
				}
				return methodSig.RetType;
			}
			set
			{
				MethodSig methodSig = this.MethodSig;
				if (methodSig != null)
				{
					methodSig.RetType = value;
				}
			}
		}

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x060009E2 RID: 2530 RVA: 0x0001A3D6 File Offset: 0x000185D6
		int IGenericParameterProvider.NumberOfGenericParameters
		{
			get
			{
				MethodSig methodSig = this.MethodSig;
				if (methodSig == null)
				{
					return 0;
				}
				return (int)methodSig.GenParamCount;
			}
		}

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x060009E3 RID: 2531 RVA: 0x0001A3EC File Offset: 0x000185EC
		public string FullName
		{
			get
			{
				IMemberRefParent memberRefParent = this.@class;
				IList<TypeSig> typeGenArgs = null;
				if (memberRefParent is TypeSpec)
				{
					GenericInstSig genericInstSig = ((TypeSpec)memberRefParent).TypeSig as GenericInstSig;
					if (genericInstSig != null)
					{
						typeGenArgs = genericInstSig.GenericArguments;
					}
				}
				MethodSig methodSig = this.MethodSig;
				if (methodSig != null)
				{
					return FullNameFactory.MethodFullName(this.GetDeclaringTypeFullName(memberRefParent), this.name, methodSig, typeGenArgs, null, null, null);
				}
				FieldSig fieldSig = this.FieldSig;
				if (fieldSig != null)
				{
					return FullNameFactory.FieldFullName(this.GetDeclaringTypeFullName(memberRefParent), this.name, fieldSig, typeGenArgs, null);
				}
				return string.Empty;
			}
		}

		// Token: 0x060009E4 RID: 2532 RVA: 0x0001A479 File Offset: 0x00018679
		public string GetDeclaringTypeFullName()
		{
			return this.GetDeclaringTypeFullName(this.@class);
		}

		// Token: 0x060009E5 RID: 2533 RVA: 0x0001A488 File Offset: 0x00018688
		private string GetDeclaringTypeFullName(IMemberRefParent parent)
		{
			if (parent == null)
			{
				return null;
			}
			if (parent is ITypeDefOrRef)
			{
				return ((ITypeDefOrRef)parent).FullName;
			}
			if (parent is ModuleRef)
			{
				return "[module:" + ((ModuleRef)parent).ToString() + "]<Module>";
			}
			if (!(parent is MethodDef))
			{
				return null;
			}
			TypeDef declaringType = ((MethodDef)parent).DeclaringType;
			if (declaringType == null)
			{
				return null;
			}
			return declaringType.FullName;
		}

		// Token: 0x060009E6 RID: 2534 RVA: 0x0001A4F1 File Offset: 0x000186F1
		public IMemberForwarded Resolve()
		{
			if (this.module == null)
			{
				return null;
			}
			return this.module.Context.Resolver.Resolve(this);
		}

		// Token: 0x060009E7 RID: 2535 RVA: 0x0001A514 File Offset: 0x00018714
		public IMemberForwarded ResolveThrow()
		{
			IMemberForwarded memberForwarded = this.Resolve();
			if (memberForwarded != null)
			{
				return memberForwarded;
			}
			throw new MemberRefResolveException(string.Format("Could not resolve method/field: {0} ({1})", this, this.GetDefinitionAssembly()));
		}

		// Token: 0x060009E8 RID: 2536 RVA: 0x0001A543 File Offset: 0x00018743
		public FieldDef ResolveField()
		{
			return this.Resolve() as FieldDef;
		}

		// Token: 0x060009E9 RID: 2537 RVA: 0x0001A550 File Offset: 0x00018750
		public FieldDef ResolveFieldThrow()
		{
			FieldDef fieldDef = this.ResolveField();
			if (fieldDef != null)
			{
				return fieldDef;
			}
			throw new MemberRefResolveException(string.Format("Could not resolve field: {0} ({1})", this, this.GetDefinitionAssembly()));
		}

		// Token: 0x060009EA RID: 2538 RVA: 0x0001A57F File Offset: 0x0001877F
		public MethodDef ResolveMethod()
		{
			return this.Resolve() as MethodDef;
		}

		// Token: 0x060009EB RID: 2539 RVA: 0x0001A58C File Offset: 0x0001878C
		public MethodDef ResolveMethodThrow()
		{
			MethodDef methodDef = this.ResolveMethod();
			if (methodDef != null)
			{
				return methodDef;
			}
			throw new MemberRefResolveException(string.Format("Could not resolve method: {0} ({1})", this, this.GetDefinitionAssembly()));
		}

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x060009EC RID: 2540 RVA: 0x0001A5BB File Offset: 0x000187BB
		bool IContainsGenericParameter.ContainsGenericParameter
		{
			get
			{
				return TypeHelper.ContainsGenericParameter(this);
			}
		}

		// Token: 0x060009ED RID: 2541 RVA: 0x0001A5C4 File Offset: 0x000187C4
		protected static GenericParamContext GetSignatureGenericParamContext(GenericParamContext gpContext, IMemberRefParent @class)
		{
			TypeDef type = null;
			MethodDef method = gpContext.Method;
			TypeSpec typeSpec = @class as TypeSpec;
			if (typeSpec != null)
			{
				GenericInstSig genericInstSig = typeSpec.TypeSig as GenericInstSig;
				if (genericInstSig != null)
				{
					type = genericInstSig.GenericType.ToTypeDefOrRef().ResolveTypeDef();
				}
			}
			return new GenericParamContext(type, method);
		}

		// Token: 0x060009EE RID: 2542 RVA: 0x0001A60B File Offset: 0x0001880B
		public override string ToString()
		{
			return this.FullName;
		}

		// Token: 0x040002FF RID: 767
		protected uint rid;

		// Token: 0x04000300 RID: 768
		protected ModuleDef module;

		// Token: 0x04000301 RID: 769
		protected IMemberRefParent @class;

		// Token: 0x04000302 RID: 770
		protected UTF8String name;

		// Token: 0x04000303 RID: 771
		protected CallingConventionSig signature;

		// Token: 0x04000304 RID: 772
		protected CustomAttributeCollection customAttributes;

		// Token: 0x04000305 RID: 773
		protected IList<PdbCustomDebugInfo> customDebugInfos;
	}
}
