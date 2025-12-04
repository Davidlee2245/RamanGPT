using System;
using System.Collections.Generic;
using System.Reflection;

namespace dnlib.DotNet
{
	// Token: 0x020000C2 RID: 194
	public struct Importer
	{
		// Token: 0x17000311 RID: 785
		// (get) Token: 0x0600087A RID: 2170 RVA: 0x00015DF5 File Offset: 0x00013FF5
		private bool TryToUseTypeDefs
		{
			get
			{
				return (this.options & ImporterOptions.TryToUseTypeDefs) > (ImporterOptions)0;
			}
		}

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x0600087B RID: 2171 RVA: 0x00015E02 File Offset: 0x00014002
		private bool TryToUseMethodDefs
		{
			get
			{
				return (this.options & ImporterOptions.TryToUseMethodDefs) > (ImporterOptions)0;
			}
		}

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x0600087C RID: 2172 RVA: 0x00015E0F File Offset: 0x0001400F
		private bool TryToUseFieldDefs
		{
			get
			{
				return (this.options & ImporterOptions.TryToUseFieldDefs) > (ImporterOptions)0;
			}
		}

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x0600087D RID: 2173 RVA: 0x00015E1C File Offset: 0x0001401C
		// (set) Token: 0x0600087E RID: 2174 RVA: 0x00015E2D File Offset: 0x0001402D
		private bool FixSignature
		{
			get
			{
				return (this.options & ImporterOptions.FixSignature) > (ImporterOptions)0;
			}
			set
			{
				if (value)
				{
					this.options |= ImporterOptions.FixSignature;
					return;
				}
				this.options &= (ImporterOptions)2147483647;
			}
		}

		// Token: 0x0600087F RID: 2175 RVA: 0x00015E58 File Offset: 0x00014058
		public Importer(ModuleDef module)
		{
			this = new Importer(module, (ImporterOptions)0, default(GenericParamContext), null);
		}

		// Token: 0x06000880 RID: 2176 RVA: 0x00015E77 File Offset: 0x00014077
		public Importer(ModuleDef module, GenericParamContext gpContext)
		{
			this = new Importer(module, (ImporterOptions)0, gpContext, null);
		}

		// Token: 0x06000881 RID: 2177 RVA: 0x00015E84 File Offset: 0x00014084
		public Importer(ModuleDef module, ImporterOptions options)
		{
			this = new Importer(module, options, default(GenericParamContext), null);
		}

		// Token: 0x06000882 RID: 2178 RVA: 0x00015EA3 File Offset: 0x000140A3
		public Importer(ModuleDef module, ImporterOptions options, GenericParamContext gpContext)
		{
			this = new Importer(module, options, gpContext, null);
		}

		// Token: 0x06000883 RID: 2179 RVA: 0x00015EAF File Offset: 0x000140AF
		public Importer(ModuleDef module, ImporterOptions options, GenericParamContext gpContext, ImportMapper mapper)
		{
			this.module = module;
			this.recursionCounter = default(RecursionCounter);
			this.options = options;
			this.gpContext = gpContext;
			this.mapper = mapper;
		}

		// Token: 0x06000884 RID: 2180 RVA: 0x00015EDA File Offset: 0x000140DA
		public ITypeDefOrRef Import(Type type)
		{
			return this.module.UpdateRowId<ITypeDefOrRef>(this.ImportAsTypeSig(type).ToTypeDefOrRef());
		}

		// Token: 0x06000885 RID: 2181 RVA: 0x00015EF3 File Offset: 0x000140F3
		public ITypeDefOrRef ImportDeclaringType(Type type)
		{
			return this.module.UpdateRowId<ITypeDefOrRef>(this.ImportAsTypeSig(type, type.IsGenericTypeDefinition).ToTypeDefOrRef());
		}

		// Token: 0x06000886 RID: 2182 RVA: 0x00015F12 File Offset: 0x00014112
		public ITypeDefOrRef Import(Type type, IList<Type> requiredModifiers, IList<Type> optionalModifiers)
		{
			return this.module.UpdateRowId<ITypeDefOrRef>(this.ImportAsTypeSig(type, requiredModifiers, optionalModifiers).ToTypeDefOrRef());
		}

		// Token: 0x06000887 RID: 2183 RVA: 0x00015F2D File Offset: 0x0001412D
		public TypeSig ImportAsTypeSig(Type type)
		{
			return this.ImportAsTypeSig(type, false);
		}

		// Token: 0x06000888 RID: 2184 RVA: 0x00015F38 File Offset: 0x00014138
		private TypeSig ImportAsTypeSig(Type type, bool treatAsGenericInst)
		{
			if (type == null)
			{
				return null;
			}
			switch (treatAsGenericInst ? ElementType.GenericInst : type.GetElementType2())
			{
			case ElementType.Void:
				return this.module.CorLibTypes.Void;
			case ElementType.Boolean:
				return this.module.CorLibTypes.Boolean;
			case ElementType.Char:
				return this.module.CorLibTypes.Char;
			case ElementType.I1:
				return this.module.CorLibTypes.SByte;
			case ElementType.U1:
				return this.module.CorLibTypes.Byte;
			case ElementType.I2:
				return this.module.CorLibTypes.Int16;
			case ElementType.U2:
				return this.module.CorLibTypes.UInt16;
			case ElementType.I4:
				return this.module.CorLibTypes.Int32;
			case ElementType.U4:
				return this.module.CorLibTypes.UInt32;
			case ElementType.I8:
				return this.module.CorLibTypes.Int64;
			case ElementType.U8:
				return this.module.CorLibTypes.UInt64;
			case ElementType.R4:
				return this.module.CorLibTypes.Single;
			case ElementType.R8:
				return this.module.CorLibTypes.Double;
			case ElementType.String:
				return this.module.CorLibTypes.String;
			case ElementType.Ptr:
				return new PtrSig(this.ImportAsTypeSig(type.GetElementType(), treatAsGenericInst));
			case ElementType.ByRef:
				return new ByRefSig(this.ImportAsTypeSig(type.GetElementType(), treatAsGenericInst));
			case ElementType.ValueType:
				return new ValueTypeSig(this.CreateTypeRef(type));
			case ElementType.Class:
				return new ClassSig(this.CreateTypeRef(type));
			case ElementType.Var:
				return new GenericVar((uint)type.GenericParameterPosition, this.gpContext.Type);
			case ElementType.Array:
			{
				int[] lowerBounds = new int[type.GetArrayRank()];
				uint[] sizes = Array2.Empty<uint>();
				this.FixSignature = true;
				return new ArraySig(this.ImportAsTypeSig(type.GetElementType(), treatAsGenericInst), (uint)type.GetArrayRank(), sizes, lowerBounds);
			}
			case ElementType.GenericInst:
			{
				Type[] genericArguments = type.GetGenericArguments();
				GenericInstSig genericInstSig = new GenericInstSig(this.ImportAsTypeSig(type.GetGenericTypeDefinition()) as ClassOrValueTypeSig, (uint)genericArguments.Length);
				foreach (Type type2 in genericArguments)
				{
					genericInstSig.GenericArguments.Add(this.ImportAsTypeSig(type2));
				}
				return genericInstSig;
			}
			case ElementType.TypedByRef:
				return this.module.CorLibTypes.TypedReference;
			case ElementType.I:
				this.FixSignature = true;
				return this.module.CorLibTypes.IntPtr;
			case ElementType.U:
				return this.module.CorLibTypes.UIntPtr;
			case ElementType.Object:
				return this.module.CorLibTypes.Object;
			case ElementType.SZArray:
				return new SZArraySig(this.ImportAsTypeSig(type.GetElementType(), treatAsGenericInst));
			case ElementType.MVar:
				return new GenericMVar((uint)type.GenericParameterPosition, this.gpContext.Method);
			}
			return null;
		}

		// Token: 0x06000889 RID: 2185 RVA: 0x000162C0 File Offset: 0x000144C0
		private ITypeDefOrRef TryResolve(TypeRef tr)
		{
			if (!this.TryToUseTypeDefs || tr == null)
			{
				return tr;
			}
			if (!this.IsThisModule(tr))
			{
				return tr;
			}
			TypeDef typeDef = tr.Resolve();
			if (typeDef == null || typeDef.Module != this.module)
			{
				return tr;
			}
			return typeDef;
		}

		// Token: 0x0600088A RID: 2186 RVA: 0x00016300 File Offset: 0x00014500
		private IMethodDefOrRef TryResolveMethod(IMethodDefOrRef mdr)
		{
			if (!this.TryToUseMethodDefs || mdr == null)
			{
				return mdr;
			}
			MemberRef memberRef = mdr as MemberRef;
			if (memberRef == null)
			{
				return mdr;
			}
			if (!memberRef.IsMethodRef)
			{
				return memberRef;
			}
			TypeDef declaringType = this.GetDeclaringType(memberRef);
			if (declaringType == null)
			{
				return memberRef;
			}
			if (declaringType.Module != this.module)
			{
				return memberRef;
			}
			IMethodDefOrRef methodDefOrRef = declaringType.ResolveMethod(memberRef);
			return methodDefOrRef ?? memberRef;
		}

		// Token: 0x0600088B RID: 2187 RVA: 0x0001635C File Offset: 0x0001455C
		private IField TryResolveField(MemberRef mr)
		{
			if (!this.TryToUseFieldDefs || mr == null)
			{
				return mr;
			}
			if (!mr.IsFieldRef)
			{
				return mr;
			}
			TypeDef declaringType = this.GetDeclaringType(mr);
			if (declaringType == null)
			{
				return mr;
			}
			if (declaringType.Module != this.module)
			{
				return mr;
			}
			IField field = declaringType.ResolveField(mr);
			return field ?? mr;
		}

		// Token: 0x0600088C RID: 2188 RVA: 0x000163AC File Offset: 0x000145AC
		private TypeDef GetDeclaringType(MemberRef mr)
		{
			if (mr == null)
			{
				return null;
			}
			TypeDef typeDef = mr.Class as TypeDef;
			if (typeDef != null)
			{
				return typeDef;
			}
			typeDef = (this.TryResolve(mr.Class as TypeRef) as TypeDef);
			if (typeDef != null)
			{
				return typeDef;
			}
			ModuleRef modRef = mr.Class as ModuleRef;
			if (this.IsThisModule(modRef))
			{
				return this.module.GlobalType;
			}
			return null;
		}

		// Token: 0x0600088D RID: 2189 RVA: 0x00016410 File Offset: 0x00014610
		private bool IsThisModule(TypeRef tr)
		{
			if (tr == null)
			{
				return false;
			}
			TypeRef typeRef = tr.ScopeType.GetNonNestedTypeRefScope() as TypeRef;
			if (typeRef == null)
			{
				return false;
			}
			if (this.module == typeRef.ResolutionScope)
			{
				return true;
			}
			ModuleRef moduleRef = typeRef.ResolutionScope as ModuleRef;
			if (moduleRef != null)
			{
				return this.IsThisModule(moduleRef);
			}
			AssemblyRef b = typeRef.ResolutionScope as AssemblyRef;
			return Importer.Equals(this.module.Assembly, b);
		}

		// Token: 0x0600088E RID: 2190 RVA: 0x0001647C File Offset: 0x0001467C
		private bool IsThisModule(ModuleRef modRef)
		{
			return modRef != null && this.module.Name == modRef.Name && Importer.Equals(this.module.Assembly, modRef.DefinitionAssembly);
		}

		// Token: 0x0600088F RID: 2191 RVA: 0x000164B4 File Offset: 0x000146B4
		private static bool Equals(IAssembly a, IAssembly b)
		{
			return a == b || (a != null && b != null && (Utils.Equals(a.Version, b.Version) && PublicKeyBase.TokenEquals(a.PublicKeyOrToken, b.PublicKeyOrToken) && UTF8String.Equals(a.Name, b.Name)) && UTF8String.CaseInsensitiveEquals(a.Culture, b.Culture));
		}

		// Token: 0x06000890 RID: 2192 RVA: 0x0001651B File Offset: 0x0001471B
		private ITypeDefOrRef CreateTypeRef(Type type)
		{
			ImportMapper importMapper = this.mapper;
			return this.TryResolve(((importMapper != null) ? importMapper.Map(type) : null) ?? this.CreateTypeRef2(type));
		}

		// Token: 0x06000891 RID: 2193 RVA: 0x00016544 File Offset: 0x00014744
		private TypeRef CreateTypeRef2(Type type)
		{
			if (!type.IsNested)
			{
				return this.module.UpdateRowId<TypeRefUser>(new TypeRefUser(this.module, type.Namespace ?? string.Empty, type.Name ?? string.Empty, this.CreateScopeReference(type)));
			}
			string text;
			string text2;
			type.GetTypeNamespaceAndName_TypeDefOrRef(out text, out text2);
			return this.module.UpdateRowId<TypeRefUser>(new TypeRefUser(this.module, text ?? string.Empty, text2 ?? string.Empty, this.CreateTypeRef2(type.DeclaringType)));
		}

		// Token: 0x06000892 RID: 2194 RVA: 0x000165EC File Offset: 0x000147EC
		private IResolutionScope CreateScopeReference(Type type)
		{
			if (type == null)
			{
				return null;
			}
			AssemblyName name = type.Assembly.GetName();
			AssemblyDef assembly = this.module.Assembly;
			if (assembly == null || !UTF8String.ToSystemStringOrEmpty(assembly.Name).Equals(name.Name, StringComparison.OrdinalIgnoreCase))
			{
				byte[] array = name.GetPublicKeyToken();
				if (array == null || array.Length == 0)
				{
					array = null;
				}
				return this.module.UpdateRowId<AssemblyRefUser>(new AssemblyRefUser(name.Name, name.Version, PublicKeyBase.CreatePublicKeyToken(array), name.CultureInfo.Name));
			}
			if (UTF8String.ToSystemStringOrEmpty(this.module.Name).Equals(type.Module.ScopeName, StringComparison.OrdinalIgnoreCase))
			{
				return this.module;
			}
			return this.module.UpdateRowId<ModuleRefUser>(new ModuleRefUser(this.module, type.Module.ScopeName));
		}

		// Token: 0x06000893 RID: 2195 RVA: 0x000166CA File Offset: 0x000148CA
		public TypeSig ImportAsTypeSig(Type type, IList<Type> requiredModifiers, IList<Type> optionalModifiers)
		{
			return this.ImportAsTypeSig(type, requiredModifiers, optionalModifiers, false);
		}

		// Token: 0x06000894 RID: 2196 RVA: 0x000166D8 File Offset: 0x000148D8
		private TypeSig ImportAsTypeSig(Type type, IList<Type> requiredModifiers, IList<Type> optionalModifiers, bool treatAsGenericInst)
		{
			if (type == null)
			{
				return null;
			}
			if (Importer.IsEmpty<Type>(requiredModifiers) && Importer.IsEmpty<Type>(optionalModifiers))
			{
				return this.ImportAsTypeSig(type, treatAsGenericInst);
			}
			this.FixSignature = true;
			TypeSig typeSig = this.ImportAsTypeSig(type, treatAsGenericInst);
			if (requiredModifiers != null)
			{
				foreach (Type type2 in requiredModifiers)
				{
					typeSig = new CModReqdSig(this.Import(type2), typeSig);
				}
			}
			if (optionalModifiers != null)
			{
				foreach (Type type3 in optionalModifiers)
				{
					typeSig = new CModOptSig(this.Import(type3), typeSig);
				}
			}
			return typeSig;
		}

		// Token: 0x06000895 RID: 2197 RVA: 0x0001679C File Offset: 0x0001499C
		private static bool IsEmpty<T>(IList<T> list)
		{
			return list == null || list.Count == 0;
		}

		// Token: 0x06000896 RID: 2198 RVA: 0x000167AC File Offset: 0x000149AC
		public IMethod Import(MethodBase methodBase)
		{
			return this.Import(methodBase, false);
		}

		// Token: 0x06000897 RID: 2199 RVA: 0x000167B6 File Offset: 0x000149B6
		public IMethod Import(MethodBase methodBase, bool forceFixSignature)
		{
			this.FixSignature = false;
			return this.ImportInternal(methodBase, forceFixSignature);
		}

		// Token: 0x06000898 RID: 2200 RVA: 0x000167C7 File Offset: 0x000149C7
		private IMethod ImportInternal(MethodBase methodBase)
		{
			return this.ImportInternal(methodBase, false);
		}

		// Token: 0x06000899 RID: 2201 RVA: 0x000167D4 File Offset: 0x000149D4
		private IMethod ImportInternal(MethodBase methodBase, bool forceFixSignature)
		{
			if (methodBase == null)
			{
				return null;
			}
			if (methodBase.IsGenericButNotGenericMethodDefinition())
			{
				MethodBase methodBase2 = methodBase.Module.ResolveMethod(methodBase.MetadataToken);
				IMethodDefOrRef methodDefOrRef;
				if (methodBase.DeclaringType.GetElementType2() == ElementType.GenericInst)
				{
					methodDefOrRef = this.module.UpdateRowId<MemberRefUser>(new MemberRefUser(this.module, methodBase.Name, this.CreateMethodSig(methodBase2), this.ImportDeclaringType(methodBase.DeclaringType)));
				}
				else
				{
					methodDefOrRef = (this.ImportInternal(methodBase2) as IMethodDefOrRef);
				}
				methodDefOrRef = this.TryResolveMethod(methodDefOrRef);
				GenericInstMethodSig sig = this.CreateGenericInstMethodSig(methodBase);
				IMethod result = this.module.UpdateRowId<MethodSpecUser>(new MethodSpecUser(methodDefOrRef, sig));
				if (this.FixSignature)
				{
				}
				return result;
			}
			IMemberRefParent memberRefParent;
			if (methodBase.DeclaringType == null)
			{
				memberRefParent = this.GetModuleParent(methodBase.Module);
			}
			else
			{
				memberRefParent = this.ImportDeclaringType(methodBase.DeclaringType);
			}
			if (memberRefParent == null)
			{
				return null;
			}
			MethodBase mb;
			try
			{
				mb = methodBase.Module.ResolveMethod(methodBase.MetadataToken);
			}
			catch (ArgumentException)
			{
				mb = methodBase;
			}
			MethodSig sig2 = this.CreateMethodSig(mb);
			IMethodDefOrRef methodDefOrRef2 = this.module.UpdateRowId<MemberRefUser>(new MemberRefUser(this.module, methodBase.Name, sig2, memberRefParent));
			methodDefOrRef2 = this.TryResolveMethod(methodDefOrRef2);
			if (this.FixSignature)
			{
			}
			return methodDefOrRef2;
		}

		// Token: 0x0600089A RID: 2202 RVA: 0x00016920 File Offset: 0x00014B20
		private MethodSig CreateMethodSig(MethodBase mb)
		{
			MethodSig methodSig = new MethodSig(this.GetCallingConvention(mb));
			MethodInfo methodInfo = mb as MethodInfo;
			if (methodInfo != null)
			{
				methodSig.RetType = this.ImportAsTypeSig(methodInfo.ReturnParameter, mb.DeclaringType);
			}
			else
			{
				methodSig.RetType = this.module.CorLibTypes.Void;
			}
			foreach (ParameterInfo p in mb.GetParameters())
			{
				methodSig.Params.Add(this.ImportAsTypeSig(p, mb.DeclaringType));
			}
			if (mb.IsGenericMethodDefinition)
			{
				methodSig.GenParamCount = (uint)mb.GetGenericArguments().Length;
			}
			return methodSig;
		}

		// Token: 0x0600089B RID: 2203 RVA: 0x000169BE File Offset: 0x00014BBE
		private TypeSig ImportAsTypeSig(ParameterInfo p, Type declaringType)
		{
			return this.ImportAsTypeSig(p.ParameterType, p.GetRequiredCustomModifiers(), p.GetOptionalCustomModifiers(), declaringType.MustTreatTypeAsGenericInstType(p.ParameterType));
		}

		// Token: 0x0600089C RID: 2204 RVA: 0x000169E4 File Offset: 0x00014BE4
		private CallingConvention GetCallingConvention(MethodBase mb)
		{
			CallingConvention callingConvention = CallingConvention.Default;
			CallingConventions callingConvention2 = mb.CallingConvention;
			if (mb.IsGenericMethodDefinition)
			{
				callingConvention |= CallingConvention.Generic;
			}
			if ((callingConvention2 & CallingConventions.HasThis) != (CallingConventions)0)
			{
				callingConvention |= CallingConvention.HasThis;
			}
			if ((callingConvention2 & CallingConventions.ExplicitThis) != (CallingConventions)0)
			{
				callingConvention |= CallingConvention.ExplicitThis;
			}
			switch (callingConvention2 & CallingConventions.Any)
			{
			case CallingConventions.Standard:
				return callingConvention | CallingConvention.Default;
			case CallingConventions.VarArgs:
				return callingConvention | CallingConvention.VarArg;
			}
			this.FixSignature = true;
			return callingConvention | CallingConvention.Default;
		}

		// Token: 0x0600089D RID: 2205 RVA: 0x00016A50 File Offset: 0x00014C50
		private GenericInstMethodSig CreateGenericInstMethodSig(MethodBase mb)
		{
			Type[] genericArguments = mb.GetGenericArguments();
			GenericInstMethodSig genericInstMethodSig = new GenericInstMethodSig(CallingConvention.GenericInst, (uint)genericArguments.Length);
			foreach (Type type in genericArguments)
			{
				genericInstMethodSig.GenericArguments.Add(this.ImportAsTypeSig(type));
			}
			return genericInstMethodSig;
		}

		// Token: 0x0600089E RID: 2206 RVA: 0x00016A98 File Offset: 0x00014C98
		private IMemberRefParent GetModuleParent(Module module2)
		{
			AssemblyDef assembly = this.module.Assembly;
			if (assembly != null && !UTF8String.ToSystemStringOrEmpty(assembly.Name).Equals(module2.Assembly.GetName().Name, StringComparison.OrdinalIgnoreCase))
			{
				return null;
			}
			return this.module.UpdateRowId<ModuleRefUser>(new ModuleRefUser(this.module, this.module.Name));
		}

		// Token: 0x0600089F RID: 2207 RVA: 0x00016AFD File Offset: 0x00014CFD
		public IField Import(FieldInfo fieldInfo)
		{
			return this.Import(fieldInfo, false);
		}

		// Token: 0x060008A0 RID: 2208 RVA: 0x00016B08 File Offset: 0x00014D08
		public IField Import(FieldInfo fieldInfo, bool forceFixSignature)
		{
			this.FixSignature = false;
			if (fieldInfo == null)
			{
				return null;
			}
			IMemberRefParent memberRefParent;
			if (fieldInfo.DeclaringType == null)
			{
				memberRefParent = this.GetModuleParent(fieldInfo.Module);
			}
			else
			{
				memberRefParent = this.ImportDeclaringType(fieldInfo.DeclaringType);
			}
			if (memberRefParent == null)
			{
				return null;
			}
			FieldInfo fieldInfo2;
			try
			{
				fieldInfo2 = fieldInfo.Module.ResolveField(fieldInfo.MetadataToken);
			}
			catch (ArgumentException)
			{
				fieldInfo2 = fieldInfo;
			}
			MemberRef mr;
			if (fieldInfo2.FieldType.ContainsGenericParameters)
			{
				Type declaringType = fieldInfo2.DeclaringType;
				AssemblyDef assemblyDef = this.module.Context.AssemblyResolver.Resolve(declaringType.Module.Assembly.GetName(), this.module);
				if (assemblyDef == null || assemblyDef.FullName != declaringType.Assembly.FullName)
				{
					throw new Exception("Couldn't resolve the correct assembly");
				}
				ModuleDefMD moduleDefMD = assemblyDef.FindModule(declaringType.Module.ScopeName) as ModuleDefMD;
				if (moduleDefMD == null)
				{
					throw new Exception("Couldn't resolve the correct module");
				}
				FieldDef fieldDef = moduleDefMD.ResolveField((uint)(fieldInfo2.MetadataToken & 16777215));
				if (fieldDef == null)
				{
					throw new Exception("Couldn't resolve the correct field");
				}
				FieldSig sig = new FieldSig(this.Import(fieldDef.FieldSig.GetFieldType()));
				mr = this.module.UpdateRowId<MemberRefUser>(new MemberRefUser(this.module, fieldInfo.Name, sig, memberRefParent));
			}
			else
			{
				FieldSig sig2 = new FieldSig(this.ImportAsTypeSig(fieldInfo.FieldType, fieldInfo.GetRequiredCustomModifiers(), fieldInfo.GetOptionalCustomModifiers()));
				mr = this.module.UpdateRowId<MemberRefUser>(new MemberRefUser(this.module, fieldInfo.Name, sig2, memberRefParent));
			}
			IField result = this.TryResolveField(mr);
			if (this.FixSignature)
			{
			}
			return result;
		}

		// Token: 0x060008A1 RID: 2209 RVA: 0x00016CC4 File Offset: 0x00014EC4
		public IType Import(IType type)
		{
			if (type == null)
			{
				return null;
			}
			if (!this.recursionCounter.Increment())
			{
				return null;
			}
			TypeDef type2;
			IType result;
			TypeRef type3;
			TypeSpec type4;
			TypeSig type5;
			if ((type2 = (type as TypeDef)) != null)
			{
				result = this.Import(type2);
			}
			else if ((type3 = (type as TypeRef)) != null)
			{
				result = this.Import(type3);
			}
			else if ((type4 = (type as TypeSpec)) != null)
			{
				result = this.Import(type4);
			}
			else if ((type5 = (type as TypeSig)) != null)
			{
				result = this.Import(type5);
			}
			else
			{
				result = null;
			}
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x060008A2 RID: 2210 RVA: 0x00016D48 File Offset: 0x00014F48
		public ITypeDefOrRef Import(TypeDef type)
		{
			if (type == null)
			{
				return null;
			}
			if (this.TryToUseTypeDefs && type.Module == this.module)
			{
				return type;
			}
			ImportMapper importMapper = this.mapper;
			ITypeDefOrRef typeDefOrRef = (importMapper != null) ? importMapper.Map(type) : null;
			if (typeDefOrRef != null)
			{
				return typeDefOrRef;
			}
			return this.Import2(type);
		}

		// Token: 0x060008A3 RID: 2211 RVA: 0x00016D94 File Offset: 0x00014F94
		private TypeRef Import2(TypeDef type)
		{
			if (type == null)
			{
				return null;
			}
			if (!this.recursionCounter.Increment())
			{
				return null;
			}
			TypeDef declaringType = type.DeclaringType;
			TypeRef result;
			if (declaringType != null)
			{
				result = this.module.UpdateRowId<TypeRefUser>(new TypeRefUser(this.module, type.Namespace, type.Name, this.Import2(declaringType)));
			}
			else
			{
				result = this.module.UpdateRowId<TypeRefUser>(new TypeRefUser(this.module, type.Namespace, type.Name, this.CreateScopeReference(type.DefinitionAssembly, type.Module)));
			}
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x060008A4 RID: 2212 RVA: 0x00016E2C File Offset: 0x0001502C
		private IResolutionScope CreateScopeReference(IAssembly defAsm, ModuleDef defMod)
		{
			if (defAsm == null)
			{
				return null;
			}
			AssemblyDef assembly = this.module.Assembly;
			if (defMod == null || defAsm == null || assembly == null || !UTF8String.CaseInsensitiveEquals(assembly.Name, defAsm.Name))
			{
				PublicKeyToken publicKeyToken = PublicKeyBase.ToPublicKeyToken(defAsm.PublicKeyOrToken);
				if (PublicKeyBase.IsNullOrEmpty2(publicKeyToken))
				{
					publicKeyToken = null;
				}
				return this.module.UpdateRowId<AssemblyRefUser>(new AssemblyRefUser(defAsm.Name, defAsm.Version, publicKeyToken, defAsm.Culture)
				{
					Attributes = (defAsm.Attributes & ~AssemblyAttributes.PublicKey)
				});
			}
			if (UTF8String.CaseInsensitiveEquals(this.module.Name, defMod.Name))
			{
				return this.module;
			}
			return this.module.UpdateRowId<ModuleRefUser>(new ModuleRefUser(this.module, defMod.Name));
		}

		// Token: 0x060008A5 RID: 2213 RVA: 0x00016EEC File Offset: 0x000150EC
		public ITypeDefOrRef Import(TypeRef type)
		{
			ImportMapper importMapper = this.mapper;
			ITypeDefOrRef typeDefOrRef = (importMapper != null) ? importMapper.Map(type) : null;
			if (typeDefOrRef != null)
			{
				return typeDefOrRef;
			}
			return this.TryResolve(this.Import2(type));
		}

		// Token: 0x060008A6 RID: 2214 RVA: 0x00016F20 File Offset: 0x00015120
		private TypeRef Import2(TypeRef type)
		{
			if (type == null)
			{
				return null;
			}
			if (!this.recursionCounter.Increment())
			{
				return null;
			}
			TypeRef declaringType = type.DeclaringType;
			TypeRef result;
			if (declaringType != null)
			{
				result = this.module.UpdateRowId<TypeRefUser>(new TypeRefUser(this.module, type.Namespace, type.Name, this.Import2(declaringType)));
			}
			else
			{
				result = this.module.UpdateRowId<TypeRefUser>(new TypeRefUser(this.module, type.Namespace, type.Name, this.CreateScopeReference(type.DefinitionAssembly, type.Module)));
			}
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x060008A7 RID: 2215 RVA: 0x00016FB8 File Offset: 0x000151B8
		public TypeSpec Import(TypeSpec type)
		{
			if (type == null)
			{
				return null;
			}
			return this.module.UpdateRowId<TypeSpecUser>(new TypeSpecUser(this.Import(type.TypeSig)));
		}

		// Token: 0x060008A8 RID: 2216 RVA: 0x00016FDC File Offset: 0x000151DC
		public TypeSig Import(TypeSig type)
		{
			if (type == null)
			{
				return null;
			}
			if (!this.recursionCounter.Increment())
			{
				return null;
			}
			TypeSig result;
			switch (type.ElementType)
			{
			case ElementType.Void:
				result = this.module.CorLibTypes.Void;
				goto IL_508;
			case ElementType.Boolean:
				result = this.module.CorLibTypes.Boolean;
				goto IL_508;
			case ElementType.Char:
				result = this.module.CorLibTypes.Char;
				goto IL_508;
			case ElementType.I1:
				result = this.module.CorLibTypes.SByte;
				goto IL_508;
			case ElementType.U1:
				result = this.module.CorLibTypes.Byte;
				goto IL_508;
			case ElementType.I2:
				result = this.module.CorLibTypes.Int16;
				goto IL_508;
			case ElementType.U2:
				result = this.module.CorLibTypes.UInt16;
				goto IL_508;
			case ElementType.I4:
				result = this.module.CorLibTypes.Int32;
				goto IL_508;
			case ElementType.U4:
				result = this.module.CorLibTypes.UInt32;
				goto IL_508;
			case ElementType.I8:
				result = this.module.CorLibTypes.Int64;
				goto IL_508;
			case ElementType.U8:
				result = this.module.CorLibTypes.UInt64;
				goto IL_508;
			case ElementType.R4:
				result = this.module.CorLibTypes.Single;
				goto IL_508;
			case ElementType.R8:
				result = this.module.CorLibTypes.Double;
				goto IL_508;
			case ElementType.String:
				result = this.module.CorLibTypes.String;
				goto IL_508;
			case ElementType.Ptr:
				result = new PtrSig(this.Import(type.Next));
				goto IL_508;
			case ElementType.ByRef:
				result = new ByRefSig(this.Import(type.Next));
				goto IL_508;
			case ElementType.ValueType:
				result = this.CreateClassOrValueType((type as ClassOrValueTypeSig).TypeDefOrRef, true);
				goto IL_508;
			case ElementType.Class:
				result = this.CreateClassOrValueType((type as ClassOrValueTypeSig).TypeDefOrRef, false);
				goto IL_508;
			case ElementType.Var:
				result = new GenericVar((type as GenericVar).Number, this.gpContext.Type);
				goto IL_508;
			case ElementType.Array:
			{
				ArraySig arraySig = (ArraySig)type;
				List<uint> sizes = new List<uint>(arraySig.Sizes);
				List<int> lowerBounds = new List<int>(arraySig.LowerBounds);
				result = new ArraySig(this.Import(type.Next), arraySig.Rank, sizes, lowerBounds);
				goto IL_508;
			}
			case ElementType.GenericInst:
			{
				GenericInstSig genericInstSig = (GenericInstSig)type;
				List<TypeSig> list = new List<TypeSig>(genericInstSig.GenericArguments.Count);
				foreach (TypeSig type2 in genericInstSig.GenericArguments)
				{
					list.Add(this.Import(type2));
				}
				result = new GenericInstSig(this.Import(genericInstSig.GenericType) as ClassOrValueTypeSig, list);
				goto IL_508;
			}
			case ElementType.TypedByRef:
				result = this.module.CorLibTypes.TypedReference;
				goto IL_508;
			case ElementType.ValueArray:
				result = new ValueArraySig(this.Import(type.Next), (type as ValueArraySig).Size);
				goto IL_508;
			case ElementType.I:
				result = this.module.CorLibTypes.IntPtr;
				goto IL_508;
			case ElementType.U:
				result = this.module.CorLibTypes.UIntPtr;
				goto IL_508;
			case ElementType.FnPtr:
				result = new FnPtrSig(this.Import((type as FnPtrSig).Signature));
				goto IL_508;
			case ElementType.Object:
				result = this.module.CorLibTypes.Object;
				goto IL_508;
			case ElementType.SZArray:
				result = new SZArraySig(this.Import(type.Next));
				goto IL_508;
			case ElementType.MVar:
				result = new GenericMVar((type as GenericMVar).Number, this.gpContext.Method);
				goto IL_508;
			case ElementType.CModReqd:
				result = new CModReqdSig(this.Import((type as ModifierSig).Modifier), this.Import(type.Next));
				goto IL_508;
			case ElementType.CModOpt:
				result = new CModOptSig(this.Import((type as ModifierSig).Modifier), this.Import(type.Next));
				goto IL_508;
			case ElementType.Module:
				result = new ModuleSig((type as ModuleSig).Index, this.Import(type.Next));
				goto IL_508;
			case ElementType.Sentinel:
				result = new SentinelSig();
				goto IL_508;
			case ElementType.Pinned:
				result = new PinnedSig(this.Import(type.Next));
				goto IL_508;
			}
			result = null;
			IL_508:
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x060008A9 RID: 2217 RVA: 0x00017510 File Offset: 0x00015710
		public ITypeDefOrRef Import(ITypeDefOrRef type)
		{
			return (ITypeDefOrRef)this.Import(type);
		}

		// Token: 0x060008AA RID: 2218 RVA: 0x00017520 File Offset: 0x00015720
		private TypeSig CreateClassOrValueType(ITypeDefOrRef type, bool isValueType)
		{
			CorLibTypeSig corLibTypeSig = this.module.CorLibTypes.GetCorLibTypeSig(type);
			if (corLibTypeSig != null)
			{
				return corLibTypeSig;
			}
			if (isValueType)
			{
				return new ValueTypeSig(this.Import(type));
			}
			return new ClassSig(this.Import(type));
		}

		// Token: 0x060008AB RID: 2219 RVA: 0x00017560 File Offset: 0x00015760
		public CallingConventionSig Import(CallingConventionSig sig)
		{
			if (sig == null)
			{
				return null;
			}
			if (!this.recursionCounter.Increment())
			{
				return null;
			}
			Type type = sig.GetType();
			CallingConventionSig result;
			if (type == typeof(MethodSig))
			{
				result = this.Import((MethodSig)sig);
			}
			else if (type == typeof(FieldSig))
			{
				result = this.Import((FieldSig)sig);
			}
			else if (type == typeof(GenericInstMethodSig))
			{
				result = this.Import((GenericInstMethodSig)sig);
			}
			else if (type == typeof(PropertySig))
			{
				result = this.Import((PropertySig)sig);
			}
			else if (type == typeof(LocalSig))
			{
				result = this.Import((LocalSig)sig);
			}
			else
			{
				result = null;
			}
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x060008AC RID: 2220 RVA: 0x0001763E File Offset: 0x0001583E
		public FieldSig Import(FieldSig sig)
		{
			if (sig == null)
			{
				return null;
			}
			if (!this.recursionCounter.Increment())
			{
				return null;
			}
			FieldSig result = new FieldSig(sig.GetCallingConvention(), this.Import(sig.Type));
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x060008AD RID: 2221 RVA: 0x00017676 File Offset: 0x00015876
		public MethodSig Import(MethodSig sig)
		{
			if (sig == null)
			{
				return null;
			}
			if (!this.recursionCounter.Increment())
			{
				return null;
			}
			MethodSig result = this.Import<MethodSig>(new MethodSig(sig.GetCallingConvention()), sig);
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x060008AE RID: 2222 RVA: 0x000176AC File Offset: 0x000158AC
		private T Import<T>(T sig, T old) where T : MethodBaseSig
		{
			sig.RetType = this.Import(old.RetType);
			foreach (TypeSig type in old.Params)
			{
				sig.Params.Add(this.Import(type));
			}
			sig.GenParamCount = old.GenParamCount;
			IList<TypeSig> paramsAfterSentinel = sig.ParamsAfterSentinel;
			if (paramsAfterSentinel != null)
			{
				foreach (TypeSig type2 in old.ParamsAfterSentinel)
				{
					paramsAfterSentinel.Add(this.Import(type2));
				}
			}
			return sig;
		}

		// Token: 0x060008AF RID: 2223 RVA: 0x00017798 File Offset: 0x00015998
		public PropertySig Import(PropertySig sig)
		{
			if (sig == null)
			{
				return null;
			}
			if (!this.recursionCounter.Increment())
			{
				return null;
			}
			PropertySig result = this.Import<PropertySig>(new PropertySig(sig.GetCallingConvention()), sig);
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x060008B0 RID: 2224 RVA: 0x000177CC File Offset: 0x000159CC
		public LocalSig Import(LocalSig sig)
		{
			if (sig == null)
			{
				return null;
			}
			if (!this.recursionCounter.Increment())
			{
				return null;
			}
			LocalSig localSig = new LocalSig(sig.GetCallingConvention(), (uint)sig.Locals.Count);
			foreach (TypeSig type in sig.Locals)
			{
				localSig.Locals.Add(this.Import(type));
			}
			this.recursionCounter.Decrement();
			return localSig;
		}

		// Token: 0x060008B1 RID: 2225 RVA: 0x0001785C File Offset: 0x00015A5C
		public GenericInstMethodSig Import(GenericInstMethodSig sig)
		{
			if (sig == null)
			{
				return null;
			}
			if (!this.recursionCounter.Increment())
			{
				return null;
			}
			GenericInstMethodSig genericInstMethodSig = new GenericInstMethodSig(sig.GetCallingConvention(), (uint)sig.GenericArguments.Count);
			foreach (TypeSig type in sig.GenericArguments)
			{
				genericInstMethodSig.GenericArguments.Add(this.Import(type));
			}
			this.recursionCounter.Decrement();
			return genericInstMethodSig;
		}

		// Token: 0x060008B2 RID: 2226 RVA: 0x000178EC File Offset: 0x00015AEC
		public IField Import(IField field)
		{
			if (field == null)
			{
				return null;
			}
			if (!this.recursionCounter.Increment())
			{
				return null;
			}
			FieldDef field2;
			IField result;
			MemberRef memberRef;
			if ((field2 = (field as FieldDef)) != null)
			{
				result = this.Import(field2);
			}
			else if ((memberRef = (field as MemberRef)) != null)
			{
				result = this.Import(memberRef);
			}
			else
			{
				result = null;
			}
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x060008B3 RID: 2227 RVA: 0x00017944 File Offset: 0x00015B44
		public IMethod Import(IMethod method)
		{
			if (method == null)
			{
				return null;
			}
			if (!this.recursionCounter.Increment())
			{
				return null;
			}
			MethodDef method2;
			IMethod result;
			MethodSpec method3;
			MemberRef memberRef;
			if ((method2 = (method as MethodDef)) != null)
			{
				result = this.Import(method2);
			}
			else if ((method3 = (method as MethodSpec)) != null)
			{
				result = this.Import(method3);
			}
			else if ((memberRef = (method as MemberRef)) != null)
			{
				result = this.Import(memberRef);
			}
			else
			{
				result = null;
			}
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x060008B4 RID: 2228 RVA: 0x000179B0 File Offset: 0x00015BB0
		public IField Import(FieldDef field)
		{
			if (field == null)
			{
				return null;
			}
			if (this.TryToUseFieldDefs && field.Module == this.module)
			{
				return field;
			}
			if (!this.recursionCounter.Increment())
			{
				return null;
			}
			ImportMapper importMapper = this.mapper;
			IField field2 = (importMapper != null) ? importMapper.Map(field) : null;
			if (field2 != null)
			{
				this.recursionCounter.Decrement();
				return field2;
			}
			MemberRefUser memberRefUser = this.module.UpdateRowId<MemberRefUser>(new MemberRefUser(this.module, field.Name));
			memberRefUser.Signature = this.Import(field.Signature);
			memberRefUser.Class = this.ImportParent(field.DeclaringType);
			this.recursionCounter.Decrement();
			return memberRefUser;
		}

		// Token: 0x060008B5 RID: 2229 RVA: 0x00017A58 File Offset: 0x00015C58
		private IMemberRefParent ImportParent(TypeDef type)
		{
			if (type == null)
			{
				return null;
			}
			if (type.IsGlobalModuleType)
			{
				ModuleDef moduleDef = this.module;
				ModuleDef moduleDef2 = this.module;
				ModuleDef moduleDef3 = type.Module;
				return moduleDef.UpdateRowId<ModuleRefUser>(new ModuleRefUser(moduleDef2, (moduleDef3 != null) ? moduleDef3.Name : null));
			}
			return this.Import(type);
		}

		// Token: 0x060008B6 RID: 2230 RVA: 0x00017A98 File Offset: 0x00015C98
		public IMethod Import(MethodDef method)
		{
			if (method == null)
			{
				return null;
			}
			if (this.TryToUseMethodDefs && method.Module == this.module)
			{
				return method;
			}
			if (!this.recursionCounter.Increment())
			{
				return null;
			}
			ImportMapper importMapper = this.mapper;
			IMethod method2 = (importMapper != null) ? importMapper.Map(method) : null;
			if (method2 != null)
			{
				this.recursionCounter.Decrement();
				return method2;
			}
			MemberRefUser memberRefUser = this.module.UpdateRowId<MemberRefUser>(new MemberRefUser(this.module, method.Name));
			memberRefUser.Signature = this.Import(method.Signature);
			memberRefUser.Class = this.ImportParent(method.DeclaringType);
			this.recursionCounter.Decrement();
			return memberRefUser;
		}

		// Token: 0x060008B7 RID: 2231 RVA: 0x00017B40 File Offset: 0x00015D40
		public MethodSpec Import(MethodSpec method)
		{
			if (method == null)
			{
				return null;
			}
			if (!this.recursionCounter.Increment())
			{
				return null;
			}
			MethodSpecUser methodSpecUser = this.module.UpdateRowId<MethodSpecUser>(new MethodSpecUser((IMethodDefOrRef)this.Import(method.Method)));
			methodSpecUser.Instantiation = this.Import(method.Instantiation);
			this.recursionCounter.Decrement();
			return methodSpecUser;
		}

		// Token: 0x060008B8 RID: 2232 RVA: 0x00017BA0 File Offset: 0x00015DA0
		public MemberRef Import(MemberRef memberRef)
		{
			if (memberRef == null)
			{
				return null;
			}
			if (!this.recursionCounter.Increment())
			{
				return null;
			}
			ImportMapper importMapper = this.mapper;
			MemberRef memberRef2 = (importMapper != null) ? importMapper.Map(memberRef) : null;
			if (memberRef2 != null)
			{
				this.recursionCounter.Decrement();
				return memberRef2;
			}
			MemberRef memberRef3 = this.module.UpdateRowId<MemberRefUser>(new MemberRefUser(this.module, memberRef.Name));
			memberRef3.Signature = this.Import(memberRef.Signature);
			memberRef3.Class = this.Import(memberRef.Class);
			if (memberRef3.Class == null)
			{
				memberRef3 = null;
			}
			this.recursionCounter.Decrement();
			return memberRef3;
		}

		// Token: 0x060008B9 RID: 2233 RVA: 0x00017C3C File Offset: 0x00015E3C
		private IMemberRefParent Import(IMemberRefParent parent)
		{
			ITypeDefOrRef typeDefOrRef = parent as ITypeDefOrRef;
			if (typeDefOrRef != null)
			{
				TypeDef typeDef = typeDefOrRef as TypeDef;
				if (typeDef != null && typeDef.IsGlobalModuleType)
				{
					ModuleDef moduleDef = this.module;
					ModuleDef moduleDef2 = this.module;
					ModuleDef moduleDef3 = typeDef.Module;
					return moduleDef.UpdateRowId<ModuleRefUser>(new ModuleRefUser(moduleDef2, (moduleDef3 != null) ? moduleDef3.Name : null));
				}
				return this.Import(typeDefOrRef);
			}
			else
			{
				ModuleRef moduleRef = parent as ModuleRef;
				if (moduleRef != null)
				{
					return this.module.UpdateRowId<ModuleRefUser>(new ModuleRefUser(this.module, moduleRef.Name));
				}
				MethodDef methodDef = parent as MethodDef;
				if (methodDef == null)
				{
					return null;
				}
				TypeDef declaringType = methodDef.DeclaringType;
				if (declaringType != null && declaringType.Module == this.module)
				{
					return methodDef;
				}
				return null;
			}
		}

		// Token: 0x040002BE RID: 702
		private readonly ModuleDef module;

		// Token: 0x040002BF RID: 703
		internal readonly GenericParamContext gpContext;

		// Token: 0x040002C0 RID: 704
		private readonly ImportMapper mapper;

		// Token: 0x040002C1 RID: 705
		private RecursionCounter recursionCounter;

		// Token: 0x040002C2 RID: 706
		private ImporterOptions options;
	}
}
