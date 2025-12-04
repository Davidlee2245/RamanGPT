using System;
using System.Collections.Generic;
using dnlib.DotNet.Emit;
using dnlib.DotNet.MD;
using dnlib.DotNet.Pdb;
using dnlib.PE;
using dnlib.Threading;
using dnlib.W32Resources;

namespace dnlib.DotNet
{
	// Token: 0x020000F7 RID: 247
	internal readonly struct ModuleLoader
	{
		// Token: 0x06000CAC RID: 3244 RVA: 0x000201D9 File Offset: 0x0001E3D9
		private ModuleLoader(ModuleDef module, ICancellationToken cancellationToken)
		{
			this.module = module;
			this.cancellationToken = cancellationToken;
			this.seen = new Dictionary<object, bool>(16384);
			this.stack = new Stack<object>(16384);
		}

		// Token: 0x06000CAD RID: 3245 RVA: 0x0002020C File Offset: 0x0001E40C
		public static void LoadAll(ModuleDef module, ICancellationToken cancellationToken)
		{
			new ModuleLoader(module, cancellationToken).Load();
		}

		// Token: 0x06000CAE RID: 3246 RVA: 0x00020228 File Offset: 0x0001E428
		private void Add(UTF8String a)
		{
		}

		// Token: 0x06000CAF RID: 3247 RVA: 0x0002022A File Offset: 0x0001E42A
		private void Add(Guid? a)
		{
		}

		// Token: 0x06000CB0 RID: 3248 RVA: 0x0002022C File Offset: 0x0001E42C
		private void Add(ushort a)
		{
		}

		// Token: 0x06000CB1 RID: 3249 RVA: 0x0002022E File Offset: 0x0001E42E
		private void Add(AssemblyHashAlgorithm a)
		{
		}

		// Token: 0x06000CB2 RID: 3250 RVA: 0x00020230 File Offset: 0x0001E430
		private void Add(Version a)
		{
		}

		// Token: 0x06000CB3 RID: 3251 RVA: 0x00020232 File Offset: 0x0001E432
		private void Add(AssemblyAttributes a)
		{
		}

		// Token: 0x06000CB4 RID: 3252 RVA: 0x00020234 File Offset: 0x0001E434
		private void Add(PublicKeyBase a)
		{
		}

		// Token: 0x06000CB5 RID: 3253 RVA: 0x00020236 File Offset: 0x0001E436
		private void Add(RVA a)
		{
		}

		// Token: 0x06000CB6 RID: 3254 RVA: 0x00020238 File Offset: 0x0001E438
		private void Add(IManagedEntryPoint a)
		{
		}

		// Token: 0x06000CB7 RID: 3255 RVA: 0x0002023A File Offset: 0x0001E43A
		private void Add(string a)
		{
		}

		// Token: 0x06000CB8 RID: 3256 RVA: 0x0002023C File Offset: 0x0001E43C
		private void Add(WinMDStatus a)
		{
		}

		// Token: 0x06000CB9 RID: 3257 RVA: 0x0002023E File Offset: 0x0001E43E
		private void Add(TypeAttributes a)
		{
		}

		// Token: 0x06000CBA RID: 3258 RVA: 0x00020240 File Offset: 0x0001E440
		private void Add(FieldAttributes a)
		{
		}

		// Token: 0x06000CBB RID: 3259 RVA: 0x00020242 File Offset: 0x0001E442
		private void Add(uint? a)
		{
		}

		// Token: 0x06000CBC RID: 3260 RVA: 0x00020244 File Offset: 0x0001E444
		private void Add(byte[] a)
		{
		}

		// Token: 0x06000CBD RID: 3261 RVA: 0x00020246 File Offset: 0x0001E446
		private void Add(MethodImplAttributes a)
		{
		}

		// Token: 0x06000CBE RID: 3262 RVA: 0x00020248 File Offset: 0x0001E448
		private void Add(MethodAttributes a)
		{
		}

		// Token: 0x06000CBF RID: 3263 RVA: 0x0002024A File Offset: 0x0001E44A
		private void Add(MethodSemanticsAttributes a)
		{
		}

		// Token: 0x06000CC0 RID: 3264 RVA: 0x0002024C File Offset: 0x0001E44C
		private void Add(ParamAttributes a)
		{
		}

		// Token: 0x06000CC1 RID: 3265 RVA: 0x0002024E File Offset: 0x0001E44E
		private void Add(ElementType a)
		{
		}

		// Token: 0x06000CC2 RID: 3266 RVA: 0x00020250 File Offset: 0x0001E450
		private void Add(SecurityAction a)
		{
		}

		// Token: 0x06000CC3 RID: 3267 RVA: 0x00020252 File Offset: 0x0001E452
		private void Add(EventAttributes a)
		{
		}

		// Token: 0x06000CC4 RID: 3268 RVA: 0x00020254 File Offset: 0x0001E454
		private void Add(PropertyAttributes a)
		{
		}

		// Token: 0x06000CC5 RID: 3269 RVA: 0x00020256 File Offset: 0x0001E456
		private void Add(PInvokeAttributes a)
		{
		}

		// Token: 0x06000CC6 RID: 3270 RVA: 0x00020258 File Offset: 0x0001E458
		private void Add(FileAttributes a)
		{
		}

		// Token: 0x06000CC7 RID: 3271 RVA: 0x0002025A File Offset: 0x0001E45A
		private void Add(ManifestResourceAttributes a)
		{
		}

		// Token: 0x06000CC8 RID: 3272 RVA: 0x0002025C File Offset: 0x0001E45C
		private void Add(GenericParamAttributes a)
		{
		}

		// Token: 0x06000CC9 RID: 3273 RVA: 0x0002025E File Offset: 0x0001E45E
		private void Add(NativeType a)
		{
		}

		// Token: 0x06000CCA RID: 3274 RVA: 0x00020260 File Offset: 0x0001E460
		private void Load()
		{
			this.LoadAllTables();
			this.Load(this.module);
			this.Process();
		}

		// Token: 0x06000CCB RID: 3275 RVA: 0x0002027C File Offset: 0x0001E47C
		private void Process()
		{
			while (this.stack.Count != 0)
			{
				if (this.cancellationToken != null)
				{
					this.cancellationToken.ThrowIfCancellationRequested();
				}
				object o = this.stack.Pop();
				this.LoadObj(o);
			}
		}

		// Token: 0x06000CCC RID: 3276 RVA: 0x000202C0 File Offset: 0x0001E4C0
		private void LoadAllTables()
		{
			ITokenResolver tokenResolver = this.module;
			if (tokenResolver == null)
			{
				return;
			}
			for (Table table = Table.Module; table <= Table.GenericParamConstraint; table += 1)
			{
				uint num = 1U;
				for (;;)
				{
					IMDTokenProvider imdtokenProvider = tokenResolver.ResolveToken(new MDToken(table, num).Raw, default(GenericParamContext));
					if (imdtokenProvider == null)
					{
						break;
					}
					this.Add(imdtokenProvider);
					this.Process();
					num += 1U;
				}
			}
		}

		// Token: 0x06000CCD RID: 3277 RVA: 0x00020320 File Offset: 0x0001E520
		private void LoadObj(object o)
		{
			TypeSig typeSig = o as TypeSig;
			if (typeSig != null)
			{
				this.Load(typeSig);
				return;
			}
			IMDTokenProvider imdtokenProvider = o as IMDTokenProvider;
			if (imdtokenProvider != null)
			{
				this.Load(imdtokenProvider);
				return;
			}
			CustomAttribute customAttribute = o as CustomAttribute;
			if (customAttribute != null)
			{
				this.Load(customAttribute);
				return;
			}
			SecurityAttribute securityAttribute = o as SecurityAttribute;
			if (securityAttribute != null)
			{
				this.Load(securityAttribute);
				return;
			}
			CANamedArgument canamedArgument = o as CANamedArgument;
			if (canamedArgument != null)
			{
				this.Load(canamedArgument);
				return;
			}
			Parameter parameter = o as Parameter;
			if (parameter != null)
			{
				this.Load(parameter);
				return;
			}
			PdbMethod pdbMethod = o as PdbMethod;
			if (pdbMethod != null)
			{
				this.Load(pdbMethod);
				return;
			}
			ResourceDirectory resourceDirectory = o as ResourceDirectory;
			if (resourceDirectory != null)
			{
				this.Load(resourceDirectory);
				return;
			}
			ResourceData resourceData = o as ResourceData;
			if (resourceData != null)
			{
				this.Load(resourceData);
				return;
			}
		}

		// Token: 0x06000CCE RID: 3278 RVA: 0x000203E0 File Offset: 0x0001E5E0
		private void Load(TypeSig ts)
		{
			if (ts == null)
			{
				return;
			}
			this.Add(ts.Next);
			switch (ts.ElementType)
			{
			case ElementType.End:
			case ElementType.Ptr:
			case ElementType.ByRef:
			case ElementType.Array:
			case ElementType.ValueArray:
			case ElementType.R:
			case ElementType.SZArray:
			case ElementType.Internal:
			case (ElementType)34:
			case (ElementType)35:
			case (ElementType)36:
			case (ElementType)37:
			case (ElementType)38:
			case (ElementType)39:
			case (ElementType)40:
			case (ElementType)41:
			case (ElementType)42:
			case (ElementType)43:
			case (ElementType)44:
			case (ElementType)45:
			case (ElementType)46:
			case (ElementType)47:
			case (ElementType)48:
			case (ElementType)49:
			case (ElementType)50:
			case (ElementType)51:
			case (ElementType)52:
			case (ElementType)53:
			case (ElementType)54:
			case (ElementType)55:
			case (ElementType)56:
			case (ElementType)57:
			case (ElementType)58:
			case (ElementType)59:
			case (ElementType)60:
			case (ElementType)61:
			case (ElementType)62:
			case ElementType.Module:
			case (ElementType)64:
			case ElementType.Sentinel:
			case (ElementType)66:
			case (ElementType)67:
			case (ElementType)68:
			case ElementType.Pinned:
				break;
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
				this.Add(((TypeDefOrRefSig)ts).TypeDefOrRef);
				return;
			case ElementType.Var:
			case ElementType.MVar:
			{
				GenericSig genericSig = (GenericSig)ts;
				this.Add(genericSig.OwnerType);
				this.Add(genericSig.OwnerMethod);
				return;
			}
			case ElementType.GenericInst:
			{
				GenericInstSig genericInstSig = (GenericInstSig)ts;
				this.Add(genericInstSig.GenericType);
				this.Add(genericInstSig.GenericArguments);
				return;
			}
			case ElementType.FnPtr:
			{
				FnPtrSig fnPtrSig = (FnPtrSig)ts;
				this.Add(fnPtrSig.Signature);
				return;
			}
			case ElementType.CModReqd:
			case ElementType.CModOpt:
			{
				ModifierSig modifierSig = (ModifierSig)ts;
				this.Add(modifierSig.Modifier);
				break;
			}
			default:
				return;
			}
		}

		// Token: 0x06000CCF RID: 3279 RVA: 0x000205A0 File Offset: 0x0001E7A0
		private void Load(IMDTokenProvider mdt)
		{
			if (mdt == null)
			{
				return;
			}
			switch (mdt.MDToken.Table)
			{
			case Table.Module:
				this.Load((ModuleDef)mdt);
				return;
			case Table.TypeRef:
				this.Load((TypeRef)mdt);
				return;
			case Table.TypeDef:
				this.Load((TypeDef)mdt);
				return;
			case Table.FieldPtr:
			case Table.MethodPtr:
			case Table.ParamPtr:
			case Table.CustomAttribute:
			case Table.FieldMarshal:
			case Table.FieldLayout:
			case Table.EventMap:
			case Table.EventPtr:
			case Table.PropertyMap:
			case Table.PropertyPtr:
			case Table.MethodSemantics:
			case Table.MethodImpl:
			case Table.FieldRVA:
			case Table.ENCLog:
			case Table.ENCMap:
			case Table.AssemblyProcessor:
			case Table.AssemblyOS:
			case Table.AssemblyRefProcessor:
			case Table.AssemblyRefOS:
			case Table.NestedClass:
			case (Table)45:
			case (Table)46:
			case (Table)47:
			case Table.Document:
			case Table.MethodDebugInformation:
			case Table.LocalScope:
			case Table.LocalVariable:
			case Table.LocalConstant:
			case Table.ImportScope:
			case Table.StateMachineMethod:
			case Table.CustomDebugInformation:
				break;
			case Table.Field:
				this.Load((FieldDef)mdt);
				return;
			case Table.Method:
				this.Load((MethodDef)mdt);
				return;
			case Table.Param:
				this.Load((ParamDef)mdt);
				return;
			case Table.InterfaceImpl:
				this.Load((InterfaceImpl)mdt);
				return;
			case Table.MemberRef:
				this.Load((MemberRef)mdt);
				return;
			case Table.Constant:
				this.Load((Constant)mdt);
				return;
			case Table.DeclSecurity:
				this.Load((DeclSecurity)mdt);
				return;
			case Table.ClassLayout:
				this.Load((ClassLayout)mdt);
				return;
			case Table.StandAloneSig:
				this.Load((StandAloneSig)mdt);
				return;
			case Table.Event:
				this.Load((EventDef)mdt);
				return;
			case Table.Property:
				this.Load((PropertyDef)mdt);
				return;
			case Table.ModuleRef:
				this.Load((ModuleRef)mdt);
				return;
			case Table.TypeSpec:
				this.Load((TypeSpec)mdt);
				return;
			case Table.ImplMap:
				this.Load((ImplMap)mdt);
				return;
			case Table.Assembly:
				this.Load((AssemblyDef)mdt);
				return;
			case Table.AssemblyRef:
				this.Load((AssemblyRef)mdt);
				return;
			case Table.File:
				this.Load((FileDef)mdt);
				return;
			case Table.ExportedType:
				this.Load((ExportedType)mdt);
				return;
			case Table.ManifestResource:
			{
				Resource resource = mdt as Resource;
				if (resource != null)
				{
					this.Load(resource);
					return;
				}
				ManifestResource manifestResource = mdt as ManifestResource;
				if (manifestResource != null)
				{
					this.Load(manifestResource);
				}
				break;
			}
			case Table.GenericParam:
				this.Load((GenericParam)mdt);
				return;
			case Table.MethodSpec:
				this.Load((MethodSpec)mdt);
				return;
			case Table.GenericParamConstraint:
				this.Load((GenericParamConstraint)mdt);
				return;
			default:
				return;
			}
		}

		// Token: 0x06000CD0 RID: 3280 RVA: 0x00020804 File Offset: 0x0001EA04
		private void Load(ModuleDef obj)
		{
			if (obj == null || obj != this.module)
			{
				return;
			}
			this.Add(obj.Generation);
			this.Add(obj.Name);
			this.Add(obj.Mvid);
			this.Add(obj.EncId);
			this.Add(obj.EncBaseId);
			this.Add(obj.CustomAttributes);
			this.Add(obj.Assembly);
			this.Add<TypeDef>(obj.Types);
			this.Add<ExportedType>(obj.ExportedTypes);
			this.Add(obj.NativeEntryPoint);
			this.Add(obj.ManagedEntryPoint);
			this.Add<Resource>(obj.Resources);
			this.Add(obj.VTableFixups);
			this.Add(obj.Location);
			this.Add(obj.Win32Resources);
			this.Add(obj.RuntimeVersion);
			this.Add(obj.WinMDStatus);
			this.Add(obj.RuntimeVersionWinMD);
			this.Add(obj.WinMDVersion);
			this.Add(obj.PdbState);
		}

		// Token: 0x06000CD1 RID: 3281 RVA: 0x0002090E File Offset: 0x0001EB0E
		private void Load(TypeRef obj)
		{
			if (obj == null)
			{
				return;
			}
			this.Add(obj.ResolutionScope);
			this.Add(obj.Name);
			this.Add(obj.Namespace);
			this.Add(obj.CustomAttributes);
		}

		// Token: 0x06000CD2 RID: 3282 RVA: 0x00020944 File Offset: 0x0001EB44
		private void Load(TypeDef obj)
		{
			if (obj == null)
			{
				return;
			}
			this.Add(obj.Module2);
			this.Add(obj.Attributes);
			this.Add(obj.Name);
			this.Add(obj.Namespace);
			this.Add(obj.BaseType);
			this.Add<FieldDef>(obj.Fields);
			this.Add<MethodDef>(obj.Methods);
			this.Add<GenericParam>(obj.GenericParameters);
			this.Add<InterfaceImpl>(obj.Interfaces);
			this.Add<DeclSecurity>(obj.DeclSecurities);
			this.Add(obj.ClassLayout);
			this.Add(obj.DeclaringType);
			this.Add(obj.DeclaringType2);
			this.Add<TypeDef>(obj.NestedTypes);
			this.Add<EventDef>(obj.Events);
			this.Add<PropertyDef>(obj.Properties);
			this.Add(obj.CustomAttributes);
		}

		// Token: 0x06000CD3 RID: 3283 RVA: 0x00020A24 File Offset: 0x0001EC24
		private void Load(FieldDef obj)
		{
			if (obj == null)
			{
				return;
			}
			this.Add(obj.CustomAttributes);
			this.Add(obj.Attributes);
			this.Add(obj.Name);
			this.Add(obj.Signature);
			this.Add(obj.FieldOffset);
			this.Add(obj.MarshalType);
			this.Add(obj.RVA);
			this.Add(obj.InitialValue);
			this.Add(obj.ImplMap);
			this.Add(obj.Constant);
			this.Add(obj.DeclaringType);
		}

		// Token: 0x06000CD4 RID: 3284 RVA: 0x00020ABC File Offset: 0x0001ECBC
		private void Load(MethodDef obj)
		{
			if (obj == null)
			{
				return;
			}
			this.Add(obj.RVA);
			this.Add(obj.ImplAttributes);
			this.Add(obj.Attributes);
			this.Add(obj.Name);
			this.Add(obj.Signature);
			this.Add<ParamDef>(obj.ParamDefs);
			this.Add<GenericParam>(obj.GenericParameters);
			this.Add<DeclSecurity>(obj.DeclSecurities);
			this.Add(obj.ImplMap);
			this.Add(obj.MethodBody);
			this.Add(obj.CustomAttributes);
			this.Add(obj.Overrides);
			this.Add(obj.DeclaringType);
			this.Add(obj.Parameters);
			this.Add(obj.SemanticsAttributes);
		}

		// Token: 0x06000CD5 RID: 3285 RVA: 0x00020B84 File Offset: 0x0001ED84
		private void Load(ParamDef obj)
		{
			if (obj == null)
			{
				return;
			}
			this.Add(obj.DeclaringMethod);
			this.Add(obj.Attributes);
			this.Add(obj.Sequence);
			this.Add(obj.Name);
			this.Add(obj.MarshalType);
			this.Add(obj.Constant);
			this.Add(obj.CustomAttributes);
		}

		// Token: 0x06000CD6 RID: 3286 RVA: 0x00020BE9 File Offset: 0x0001EDE9
		private void Load(InterfaceImpl obj)
		{
			if (obj == null)
			{
				return;
			}
			this.Add(obj.Interface);
			this.Add(obj.CustomAttributes);
		}

		// Token: 0x06000CD7 RID: 3287 RVA: 0x00020C07 File Offset: 0x0001EE07
		private void Load(MemberRef obj)
		{
			if (obj == null)
			{
				return;
			}
			this.Add(obj.Class);
			this.Add(obj.Name);
			this.Add(obj.Signature);
			this.Add(obj.CustomAttributes);
		}

		// Token: 0x06000CD8 RID: 3288 RVA: 0x00020C3D File Offset: 0x0001EE3D
		private void Load(Constant obj)
		{
			if (obj == null)
			{
				return;
			}
			this.Add(obj.Type);
			object value = obj.Value;
		}

		// Token: 0x06000CD9 RID: 3289 RVA: 0x00020C56 File Offset: 0x0001EE56
		private void Load(DeclSecurity obj)
		{
			if (obj == null)
			{
				return;
			}
			this.Add(obj.Action);
			this.Add(obj.SecurityAttributes);
			this.Add(obj.CustomAttributes);
			obj.GetBlob();
		}

		// Token: 0x06000CDA RID: 3290 RVA: 0x00020C87 File Offset: 0x0001EE87
		private void Load(ClassLayout obj)
		{
			if (obj == null)
			{
				return;
			}
			this.Add(obj.PackingSize);
			this.Add(new uint?(obj.ClassSize));
		}

		// Token: 0x06000CDB RID: 3291 RVA: 0x00020CAA File Offset: 0x0001EEAA
		private void Load(StandAloneSig obj)
		{
			if (obj == null)
			{
				return;
			}
			this.Add(obj.Signature);
			this.Add(obj.CustomAttributes);
		}

		// Token: 0x06000CDC RID: 3292 RVA: 0x00020CC8 File Offset: 0x0001EEC8
		private void Load(EventDef obj)
		{
			if (obj == null)
			{
				return;
			}
			this.Add(obj.Attributes);
			this.Add(obj.Name);
			this.Add(obj.EventType);
			this.Add(obj.CustomAttributes);
			this.Add(obj.AddMethod);
			this.Add(obj.InvokeMethod);
			this.Add(obj.RemoveMethod);
			this.Add<MethodDef>(obj.OtherMethods);
			this.Add(obj.DeclaringType);
		}

		// Token: 0x06000CDD RID: 3293 RVA: 0x00020D48 File Offset: 0x0001EF48
		private void Load(PropertyDef obj)
		{
			if (obj == null)
			{
				return;
			}
			this.Add(obj.Attributes);
			this.Add(obj.Name);
			this.Add(obj.Type);
			this.Add(obj.Constant);
			this.Add(obj.CustomAttributes);
			this.Add<MethodDef>(obj.GetMethods);
			this.Add<MethodDef>(obj.SetMethods);
			this.Add<MethodDef>(obj.OtherMethods);
			this.Add(obj.DeclaringType);
		}

		// Token: 0x06000CDE RID: 3294 RVA: 0x00020DC5 File Offset: 0x0001EFC5
		private void Load(ModuleRef obj)
		{
			if (obj == null)
			{
				return;
			}
			this.Add(obj.Name);
			this.Add(obj.CustomAttributes);
		}

		// Token: 0x06000CDF RID: 3295 RVA: 0x00020DE3 File Offset: 0x0001EFE3
		private void Load(TypeSpec obj)
		{
			if (obj == null)
			{
				return;
			}
			this.Add(obj.TypeSig);
			this.Add(obj.ExtraData);
			this.Add(obj.CustomAttributes);
		}

		// Token: 0x06000CE0 RID: 3296 RVA: 0x00020E0D File Offset: 0x0001F00D
		private void Load(ImplMap obj)
		{
			if (obj == null)
			{
				return;
			}
			this.Add(obj.Attributes);
			this.Add(obj.Name);
			this.Add(obj.Module);
		}

		// Token: 0x06000CE1 RID: 3297 RVA: 0x00020E38 File Offset: 0x0001F038
		private void Load(AssemblyDef obj)
		{
			if (obj == null)
			{
				return;
			}
			if (obj.ManifestModule != this.module)
			{
				return;
			}
			this.Add(obj.HashAlgorithm);
			this.Add(obj.Version);
			this.Add(obj.Attributes);
			this.Add(obj.PublicKey);
			this.Add(obj.Name);
			this.Add(obj.Culture);
			this.Add<DeclSecurity>(obj.DeclSecurities);
			this.Add<ModuleDef>(obj.Modules);
			this.Add(obj.CustomAttributes);
		}

		// Token: 0x06000CE2 RID: 3298 RVA: 0x00020EC4 File Offset: 0x0001F0C4
		private void Load(AssemblyRef obj)
		{
			if (obj == null)
			{
				return;
			}
			this.Add(obj.Version);
			this.Add(obj.Attributes);
			this.Add(obj.PublicKeyOrToken);
			this.Add(obj.Name);
			this.Add(obj.Culture);
			this.Add(obj.Hash);
			this.Add(obj.CustomAttributes);
		}

		// Token: 0x06000CE3 RID: 3299 RVA: 0x00020F29 File Offset: 0x0001F129
		private void Load(FileDef obj)
		{
			if (obj == null)
			{
				return;
			}
			this.Add(obj.Flags);
			this.Add(obj.Name);
			this.Add(obj.HashValue);
			this.Add(obj.CustomAttributes);
		}

		// Token: 0x06000CE4 RID: 3300 RVA: 0x00020F60 File Offset: 0x0001F160
		private void Load(ExportedType obj)
		{
			if (obj == null)
			{
				return;
			}
			this.Add(obj.CustomAttributes);
			this.Add(obj.Attributes);
			this.Add(new uint?(obj.TypeDefId));
			this.Add(obj.TypeName);
			this.Add(obj.TypeNamespace);
			this.Add(obj.Implementation);
		}

		// Token: 0x06000CE5 RID: 3301 RVA: 0x00020FC0 File Offset: 0x0001F1C0
		private void Load(Resource obj)
		{
			if (obj == null)
			{
				return;
			}
			this.Add(obj.Offset);
			this.Add(obj.Name);
			this.Add(obj.Attributes);
			switch (obj.ResourceType)
			{
			case ResourceType.Embedded:
				break;
			case ResourceType.AssemblyLinked:
			{
				AssemblyLinkedResource assemblyLinkedResource = (AssemblyLinkedResource)obj;
				this.Add(assemblyLinkedResource.Assembly);
				return;
			}
			case ResourceType.Linked:
			{
				LinkedResource linkedResource = (LinkedResource)obj;
				this.Add(linkedResource.File);
				this.Add(linkedResource.Hash);
				break;
			}
			default:
				return;
			}
		}

		// Token: 0x06000CE6 RID: 3302 RVA: 0x00021044 File Offset: 0x0001F244
		private void Load(ManifestResource obj)
		{
			if (obj == null)
			{
				return;
			}
			this.Add(new uint?(obj.Offset));
			this.Add(obj.Flags);
			this.Add(obj.Name);
			this.Add(obj.Implementation);
			this.Add(obj.CustomAttributes);
		}

		// Token: 0x06000CE7 RID: 3303 RVA: 0x00021098 File Offset: 0x0001F298
		private void Load(GenericParam obj)
		{
			if (obj == null)
			{
				return;
			}
			this.Add(obj.Owner);
			this.Add(obj.Number);
			this.Add(obj.Flags);
			this.Add(obj.Name);
			this.Add(obj.Kind);
			this.Add<GenericParamConstraint>(obj.GenericParamConstraints);
			this.Add(obj.CustomAttributes);
		}

		// Token: 0x06000CE8 RID: 3304 RVA: 0x000210FD File Offset: 0x0001F2FD
		private void Load(MethodSpec obj)
		{
			if (obj == null)
			{
				return;
			}
			this.Add(obj.Method);
			this.Add(obj.Instantiation);
			this.Add(obj.CustomAttributes);
		}

		// Token: 0x06000CE9 RID: 3305 RVA: 0x00021127 File Offset: 0x0001F327
		private void Load(GenericParamConstraint obj)
		{
			if (obj == null)
			{
				return;
			}
			this.Add(obj.Owner);
			this.Add(obj.Constraint);
			this.Add(obj.CustomAttributes);
		}

		// Token: 0x06000CEA RID: 3306 RVA: 0x00021151 File Offset: 0x0001F351
		private void Load(CANamedArgument obj)
		{
			if (obj == null)
			{
				return;
			}
			this.Add(obj.Type);
			this.Add(obj.Name);
			this.Load(obj.Argument);
		}

		// Token: 0x06000CEB RID: 3307 RVA: 0x0002117B File Offset: 0x0001F37B
		private void Load(Parameter obj)
		{
			if (obj == null)
			{
				return;
			}
			this.Add(obj.Type);
		}

		// Token: 0x06000CEC RID: 3308 RVA: 0x0002118D File Offset: 0x0001F38D
		private void Load(SecurityAttribute obj)
		{
			if (obj == null)
			{
				return;
			}
			this.Add(obj.AttributeType);
			this.Add(obj.NamedArguments);
		}

		// Token: 0x06000CED RID: 3309 RVA: 0x000211AB File Offset: 0x0001F3AB
		private void Load(CustomAttribute obj)
		{
			if (obj == null)
			{
				return;
			}
			this.Add(obj.Constructor);
			this.Add(obj.RawData);
			this.Add(obj.ConstructorArguments);
			this.Add(obj.NamedArguments);
		}

		// Token: 0x06000CEE RID: 3310 RVA: 0x000211E1 File Offset: 0x0001F3E1
		private void Load(MethodOverride obj)
		{
			this.Add(obj.MethodBody);
			this.Add(obj.MethodDeclaration);
		}

		// Token: 0x06000CEF RID: 3311 RVA: 0x000211FC File Offset: 0x0001F3FC
		private void AddCAValue(object obj)
		{
			if (obj is CAArgument)
			{
				this.Load((CAArgument)obj);
				return;
			}
			IList<CAArgument> list = obj as IList<CAArgument>;
			if (list != null)
			{
				this.Add(list);
				return;
			}
			IMDTokenProvider imdtokenProvider = obj as IMDTokenProvider;
			if (imdtokenProvider != null)
			{
				this.Add(imdtokenProvider);
				return;
			}
		}

		// Token: 0x06000CF0 RID: 3312 RVA: 0x00021242 File Offset: 0x0001F442
		private void Load(CAArgument obj)
		{
			this.Add(obj.Type);
			this.AddCAValue(obj.Value);
		}

		// Token: 0x06000CF1 RID: 3313 RVA: 0x0002125E File Offset: 0x0001F45E
		private void Load(PdbMethod obj)
		{
		}

		// Token: 0x06000CF2 RID: 3314 RVA: 0x00021260 File Offset: 0x0001F460
		private void Load(ResourceDirectory obj)
		{
			if (obj == null)
			{
				return;
			}
			this.Add(obj.Directories);
			this.Add(obj.Data);
		}

		// Token: 0x06000CF3 RID: 3315 RVA: 0x0002127E File Offset: 0x0001F47E
		private void Load(ResourceData obj)
		{
		}

		// Token: 0x06000CF4 RID: 3316 RVA: 0x00021280 File Offset: 0x0001F480
		private void AddToStack<T>(T t) where T : class
		{
			if (t == null)
			{
				return;
			}
			if (this.seen.ContainsKey(t))
			{
				return;
			}
			this.seen[t] = true;
			this.stack.Push(t);
		}

		// Token: 0x06000CF5 RID: 3317 RVA: 0x000212CD File Offset: 0x0001F4CD
		private void Add(CustomAttribute obj)
		{
			this.AddToStack<CustomAttribute>(obj);
		}

		// Token: 0x06000CF6 RID: 3318 RVA: 0x000212D6 File Offset: 0x0001F4D6
		private void Add(SecurityAttribute obj)
		{
			this.AddToStack<SecurityAttribute>(obj);
		}

		// Token: 0x06000CF7 RID: 3319 RVA: 0x000212DF File Offset: 0x0001F4DF
		private void Add(CANamedArgument obj)
		{
			this.AddToStack<CANamedArgument>(obj);
		}

		// Token: 0x06000CF8 RID: 3320 RVA: 0x000212E8 File Offset: 0x0001F4E8
		private void Add(Parameter obj)
		{
			this.AddToStack<Parameter>(obj);
		}

		// Token: 0x06000CF9 RID: 3321 RVA: 0x000212F1 File Offset: 0x0001F4F1
		private void Add(IMDTokenProvider o)
		{
			this.AddToStack<IMDTokenProvider>(o);
		}

		// Token: 0x06000CFA RID: 3322 RVA: 0x000212FA File Offset: 0x0001F4FA
		private void Add(PdbMethod pdbMethod)
		{
		}

		// Token: 0x06000CFB RID: 3323 RVA: 0x000212FC File Offset: 0x0001F4FC
		private void Add(TypeSig ts)
		{
			this.AddToStack<TypeSig>(ts);
		}

		// Token: 0x06000CFC RID: 3324 RVA: 0x00021305 File Offset: 0x0001F505
		private void Add(ResourceDirectory rd)
		{
			this.AddToStack<ResourceDirectory>(rd);
		}

		// Token: 0x06000CFD RID: 3325 RVA: 0x0002130E File Offset: 0x0001F50E
		private void Add(ResourceData rd)
		{
			this.AddToStack<ResourceData>(rd);
		}

		// Token: 0x06000CFE RID: 3326 RVA: 0x00021318 File Offset: 0x0001F518
		private void Add<T>(IList<T> list) where T : IMDTokenProvider
		{
			if (list == null)
			{
				return;
			}
			foreach (T t in list)
			{
				this.Add(t);
			}
		}

		// Token: 0x06000CFF RID: 3327 RVA: 0x0002136C File Offset: 0x0001F56C
		private void Add(IList<TypeSig> list)
		{
			if (list == null)
			{
				return;
			}
			foreach (TypeSig ts in list)
			{
				this.Add(ts);
			}
		}

		// Token: 0x06000D00 RID: 3328 RVA: 0x000213B8 File Offset: 0x0001F5B8
		private void Add(IList<CustomAttribute> list)
		{
			if (list == null)
			{
				return;
			}
			foreach (CustomAttribute obj in list)
			{
				this.Add(obj);
			}
		}

		// Token: 0x06000D01 RID: 3329 RVA: 0x00021404 File Offset: 0x0001F604
		private void Add(IList<SecurityAttribute> list)
		{
			if (list == null)
			{
				return;
			}
			foreach (SecurityAttribute obj in list)
			{
				this.Add(obj);
			}
		}

		// Token: 0x06000D02 RID: 3330 RVA: 0x00021450 File Offset: 0x0001F650
		private void Add(IList<MethodOverride> list)
		{
			if (list == null)
			{
				return;
			}
			foreach (MethodOverride obj in list)
			{
				this.Load(obj);
			}
		}

		// Token: 0x06000D03 RID: 3331 RVA: 0x0002149C File Offset: 0x0001F69C
		private void Add(IList<CAArgument> list)
		{
			if (list == null)
			{
				return;
			}
			foreach (CAArgument obj in list)
			{
				this.Load(obj);
			}
		}

		// Token: 0x06000D04 RID: 3332 RVA: 0x000214E8 File Offset: 0x0001F6E8
		private void Add(IList<CANamedArgument> list)
		{
			if (list == null)
			{
				return;
			}
			foreach (CANamedArgument obj in list)
			{
				this.Add(obj);
			}
		}

		// Token: 0x06000D05 RID: 3333 RVA: 0x00021534 File Offset: 0x0001F734
		private void Add(ParameterList list)
		{
			if (list == null)
			{
				return;
			}
			foreach (Parameter obj in list)
			{
				this.Add(obj);
			}
		}

		// Token: 0x06000D06 RID: 3334 RVA: 0x00021588 File Offset: 0x0001F788
		private void Add(IList<Instruction> list)
		{
			if (list == null)
			{
				return;
			}
			foreach (Instruction instr in list)
			{
				this.Add(instr);
			}
		}

		// Token: 0x06000D07 RID: 3335 RVA: 0x000215D4 File Offset: 0x0001F7D4
		private void Add(IList<ExceptionHandler> list)
		{
			if (list == null)
			{
				return;
			}
			foreach (ExceptionHandler eh in list)
			{
				this.Add(eh);
			}
		}

		// Token: 0x06000D08 RID: 3336 RVA: 0x00021620 File Offset: 0x0001F820
		private void Add(IList<Local> list)
		{
			if (list == null)
			{
				return;
			}
			foreach (Local local in list)
			{
				this.Add(local);
			}
		}

		// Token: 0x06000D09 RID: 3337 RVA: 0x0002166C File Offset: 0x0001F86C
		private void Add(IList<ResourceDirectory> list)
		{
			if (list == null)
			{
				return;
			}
			foreach (ResourceDirectory rd in list)
			{
				this.Add(rd);
			}
		}

		// Token: 0x06000D0A RID: 3338 RVA: 0x000216B8 File Offset: 0x0001F8B8
		private void Add(IList<ResourceData> list)
		{
			if (list == null)
			{
				return;
			}
			foreach (ResourceData rd in list)
			{
				this.Add(rd);
			}
		}

		// Token: 0x06000D0B RID: 3339 RVA: 0x00021704 File Offset: 0x0001F904
		private void Add(VTableFixups vtf)
		{
			if (vtf == null)
			{
				return;
			}
			foreach (VTable vtable in vtf)
			{
				foreach (IMethod o in vtable)
				{
					this.Add(o);
				}
			}
		}

		// Token: 0x06000D0C RID: 3340 RVA: 0x00021780 File Offset: 0x0001F980
		private void Add(Win32Resources vtf)
		{
			if (vtf == null)
			{
				return;
			}
			this.Add(vtf.Root);
		}

		// Token: 0x06000D0D RID: 3341 RVA: 0x00021794 File Offset: 0x0001F994
		private void Add(CallingConventionSig sig)
		{
			MethodBaseSig methodBaseSig = sig as MethodBaseSig;
			if (methodBaseSig != null)
			{
				this.Add(methodBaseSig);
				return;
			}
			FieldSig fieldSig = sig as FieldSig;
			if (fieldSig != null)
			{
				this.Add(fieldSig);
				return;
			}
			LocalSig localSig = sig as LocalSig;
			if (localSig != null)
			{
				this.Add(localSig);
				return;
			}
			GenericInstMethodSig genericInstMethodSig = sig as GenericInstMethodSig;
			if (genericInstMethodSig != null)
			{
				this.Add(genericInstMethodSig);
				return;
			}
		}

		// Token: 0x06000D0E RID: 3342 RVA: 0x000217E9 File Offset: 0x0001F9E9
		private void Add(MethodBaseSig msig)
		{
			if (msig == null)
			{
				return;
			}
			this.Add(msig.ExtraData);
			this.Add(msig.RetType);
			this.Add(msig.Params);
			this.Add(msig.ParamsAfterSentinel);
		}

		// Token: 0x06000D0F RID: 3343 RVA: 0x0002181F File Offset: 0x0001FA1F
		private void Add(FieldSig fsig)
		{
			if (fsig == null)
			{
				return;
			}
			this.Add(fsig.ExtraData);
			this.Add(fsig.Type);
		}

		// Token: 0x06000D10 RID: 3344 RVA: 0x0002183D File Offset: 0x0001FA3D
		private void Add(LocalSig lsig)
		{
			if (lsig == null)
			{
				return;
			}
			this.Add(lsig.ExtraData);
			this.Add(lsig.Locals);
		}

		// Token: 0x06000D11 RID: 3345 RVA: 0x0002185B File Offset: 0x0001FA5B
		private void Add(GenericInstMethodSig gsig)
		{
			if (gsig == null)
			{
				return;
			}
			this.Add(gsig.ExtraData);
			this.Add(gsig.GenericArguments);
		}

		// Token: 0x06000D12 RID: 3346 RVA: 0x00021879 File Offset: 0x0001FA79
		private void Add(MarshalType mt)
		{
			if (mt == null)
			{
				return;
			}
			this.Add(mt.NativeType);
		}

		// Token: 0x06000D13 RID: 3347 RVA: 0x0002188C File Offset: 0x0001FA8C
		private void Add(MethodBody mb)
		{
			CilBody cilBody = mb as CilBody;
			if (cilBody != null)
			{
				this.Add(cilBody);
				return;
			}
			NativeMethodBody nativeMethodBody = mb as NativeMethodBody;
			if (nativeMethodBody != null)
			{
				this.Add(nativeMethodBody);
				return;
			}
		}

		// Token: 0x06000D14 RID: 3348 RVA: 0x000218BD File Offset: 0x0001FABD
		private void Add(NativeMethodBody body)
		{
			if (body == null)
			{
				return;
			}
			this.Add(body.RVA);
		}

		// Token: 0x06000D15 RID: 3349 RVA: 0x000218CF File Offset: 0x0001FACF
		private void Add(CilBody body)
		{
			if (body == null)
			{
				return;
			}
			this.Add(body.Instructions);
			this.Add(body.ExceptionHandlers);
			this.Add(body.Variables);
			this.Add(body.PdbMethod);
		}

		// Token: 0x06000D16 RID: 3350 RVA: 0x00021908 File Offset: 0x0001FB08
		private void Add(Instruction instr)
		{
			if (instr == null)
			{
				return;
			}
			IMDTokenProvider imdtokenProvider = instr.Operand as IMDTokenProvider;
			if (imdtokenProvider != null)
			{
				this.Add(imdtokenProvider);
				return;
			}
			Parameter parameter = instr.Operand as Parameter;
			if (parameter != null)
			{
				this.Add(parameter);
				return;
			}
			Local local = instr.Operand as Local;
			if (local != null)
			{
				this.Add(local);
				return;
			}
			CallingConventionSig callingConventionSig = instr.Operand as CallingConventionSig;
			if (callingConventionSig != null)
			{
				this.Add(callingConventionSig);
				return;
			}
		}

		// Token: 0x06000D17 RID: 3351 RVA: 0x00021975 File Offset: 0x0001FB75
		private void Add(ExceptionHandler eh)
		{
			if (eh == null)
			{
				return;
			}
			this.Add(eh.CatchType);
		}

		// Token: 0x06000D18 RID: 3352 RVA: 0x00021987 File Offset: 0x0001FB87
		private void Add(Local local)
		{
			if (local == null)
			{
				return;
			}
			this.Add(local.Type);
		}

		// Token: 0x06000D19 RID: 3353 RVA: 0x00021999 File Offset: 0x0001FB99
		private void Add(PdbState state)
		{
			if (state == null)
			{
				return;
			}
			this.Add(state.UserEntryPoint);
		}

		// Token: 0x040003CC RID: 972
		private readonly ModuleDef module;

		// Token: 0x040003CD RID: 973
		private readonly ICancellationToken cancellationToken;

		// Token: 0x040003CE RID: 974
		private readonly Dictionary<object, bool> seen;

		// Token: 0x040003CF RID: 975
		private readonly Stack<object> stack;
	}
}
