using System;
using System.Collections.Generic;
using dnlib.DotNet.Emit;

namespace dnlib.DotNet
{
	// Token: 0x020000DD RID: 221
	public class MemberFinder
	{
		// Token: 0x06000973 RID: 2419 RVA: 0x00018B34 File Offset: 0x00016D34
		public MemberFinder FindAll(ModuleDef module)
		{
			this.validModule = module;
			this.objectStack = new Stack<object>(4096);
			this.Add(module);
			this.ProcessAll();
			this.objectStack = null;
			return this;
		}

		// Token: 0x06000974 RID: 2420 RVA: 0x00018B62 File Offset: 0x00016D62
		private void Push(object mr)
		{
			if (mr == null)
			{
				return;
			}
			this.objectStack.Push(mr);
		}

		// Token: 0x06000975 RID: 2421 RVA: 0x00018B74 File Offset: 0x00016D74
		private void ProcessAll()
		{
			while (this.objectStack.Count > 0)
			{
				object obj = this.objectStack.Pop();
				switch (this.GetObjectType(obj))
				{
				case MemberFinder.ObjectType.Unknown:
					break;
				case MemberFinder.ObjectType.EventDef:
					this.Add((EventDef)obj);
					break;
				case MemberFinder.ObjectType.FieldDef:
					this.Add((FieldDef)obj);
					break;
				case MemberFinder.ObjectType.GenericParam:
					this.Add((GenericParam)obj);
					break;
				case MemberFinder.ObjectType.MemberRef:
					this.Add((MemberRef)obj);
					break;
				case MemberFinder.ObjectType.MethodDef:
					this.Add((MethodDef)obj);
					break;
				case MemberFinder.ObjectType.MethodSpec:
					this.Add((MethodSpec)obj);
					break;
				case MemberFinder.ObjectType.PropertyDef:
					this.Add((PropertyDef)obj);
					break;
				case MemberFinder.ObjectType.TypeDef:
					this.Add((TypeDef)obj);
					break;
				case MemberFinder.ObjectType.TypeRef:
					this.Add((TypeRef)obj);
					break;
				case MemberFinder.ObjectType.TypeSig:
					this.Add((TypeSig)obj);
					break;
				case MemberFinder.ObjectType.TypeSpec:
					this.Add((TypeSpec)obj);
					break;
				case MemberFinder.ObjectType.ExportedType:
					this.Add((ExportedType)obj);
					break;
				default:
					throw new InvalidOperationException(string.Format("Unknown type: {0}", obj.GetType()));
				}
			}
		}

		// Token: 0x06000976 RID: 2422 RVA: 0x00018CB4 File Offset: 0x00016EB4
		private MemberFinder.ObjectType GetObjectType(object o)
		{
			if (o == null)
			{
				return MemberFinder.ObjectType.Unknown;
			}
			Type type = o.GetType();
			MemberFinder.ObjectType objectType;
			if (this.toObjectType.TryGetValue(type, out objectType))
			{
				return objectType;
			}
			objectType = MemberFinder.GetObjectType2(o);
			this.toObjectType[type] = objectType;
			return objectType;
		}

		// Token: 0x06000977 RID: 2423 RVA: 0x00018CF4 File Offset: 0x00016EF4
		private static MemberFinder.ObjectType GetObjectType2(object o)
		{
			if (o is EventDef)
			{
				return MemberFinder.ObjectType.EventDef;
			}
			if (o is FieldDef)
			{
				return MemberFinder.ObjectType.FieldDef;
			}
			if (o is GenericParam)
			{
				return MemberFinder.ObjectType.GenericParam;
			}
			if (o is MemberRef)
			{
				return MemberFinder.ObjectType.MemberRef;
			}
			if (o is MethodDef)
			{
				return MemberFinder.ObjectType.MethodDef;
			}
			if (o is MethodSpec)
			{
				return MemberFinder.ObjectType.MethodSpec;
			}
			if (o is PropertyDef)
			{
				return MemberFinder.ObjectType.PropertyDef;
			}
			if (o is TypeDef)
			{
				return MemberFinder.ObjectType.TypeDef;
			}
			if (o is TypeRef)
			{
				return MemberFinder.ObjectType.TypeRef;
			}
			if (o is TypeSig)
			{
				return MemberFinder.ObjectType.TypeSig;
			}
			if (o is TypeSpec)
			{
				return MemberFinder.ObjectType.TypeSpec;
			}
			if (o is ExportedType)
			{
				return MemberFinder.ObjectType.ExportedType;
			}
			return MemberFinder.ObjectType.Unknown;
		}

		// Token: 0x06000978 RID: 2424 RVA: 0x00018D80 File Offset: 0x00016F80
		private void Add(ModuleDef mod)
		{
			this.Push(mod.ManagedEntryPoint);
			this.Add(mod.CustomAttributes);
			this.Add(mod.Types);
			this.Add(mod.ExportedTypes);
			if (mod.IsManifestModule)
			{
				this.Add(mod.Assembly);
			}
			this.Add(mod.VTableFixups);
		}

		// Token: 0x06000979 RID: 2425 RVA: 0x00018DE0 File Offset: 0x00016FE0
		private void Add(VTableFixups fixups)
		{
			if (fixups == null)
			{
				return;
			}
			foreach (VTable vtable in fixups)
			{
				foreach (IMethod mr in vtable)
				{
					this.Push(mr);
				}
			}
		}

		// Token: 0x0600097A RID: 2426 RVA: 0x00018E5C File Offset: 0x0001705C
		private void Add(AssemblyDef asm)
		{
			if (asm == null)
			{
				return;
			}
			this.Add(asm.DeclSecurities);
			this.Add(asm.CustomAttributes);
		}

		// Token: 0x0600097B RID: 2427 RVA: 0x00018E7C File Offset: 0x0001707C
		private void Add(CallingConventionSig sig)
		{
			if (sig == null)
			{
				return;
			}
			FieldSig fieldSig = sig as FieldSig;
			if (fieldSig != null)
			{
				this.Add(fieldSig);
				return;
			}
			MethodBaseSig methodBaseSig = sig as MethodBaseSig;
			if (methodBaseSig != null)
			{
				this.Add(methodBaseSig);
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

		// Token: 0x0600097C RID: 2428 RVA: 0x00018ED5 File Offset: 0x000170D5
		private void Add(FieldSig sig)
		{
			if (sig == null)
			{
				return;
			}
			this.Add(sig.Type);
		}

		// Token: 0x0600097D RID: 2429 RVA: 0x00018EE7 File Offset: 0x000170E7
		private void Add(MethodBaseSig sig)
		{
			if (sig == null)
			{
				return;
			}
			this.Add(sig.RetType);
			this.Add(sig.Params);
			this.Add(sig.ParamsAfterSentinel);
		}

		// Token: 0x0600097E RID: 2430 RVA: 0x00018F11 File Offset: 0x00017111
		private void Add(LocalSig sig)
		{
			if (sig == null)
			{
				return;
			}
			this.Add(sig.Locals);
		}

		// Token: 0x0600097F RID: 2431 RVA: 0x00018F23 File Offset: 0x00017123
		private void Add(GenericInstMethodSig sig)
		{
			if (sig == null)
			{
				return;
			}
			this.Add(sig.GenericArguments);
		}

		// Token: 0x06000980 RID: 2432 RVA: 0x00018F38 File Offset: 0x00017138
		private void Add(IEnumerable<CustomAttribute> cas)
		{
			if (cas == null)
			{
				return;
			}
			foreach (CustomAttribute ca in cas)
			{
				this.Add(ca);
			}
		}

		// Token: 0x06000981 RID: 2433 RVA: 0x00018F84 File Offset: 0x00017184
		private void Add(CustomAttribute ca)
		{
			if (ca == null || this.CustomAttributes.ContainsKey(ca))
			{
				return;
			}
			this.CustomAttributes[ca] = true;
			this.Push(ca.Constructor);
			this.Add(ca.ConstructorArguments);
			this.Add(ca.NamedArguments);
		}

		// Token: 0x06000982 RID: 2434 RVA: 0x00018FD4 File Offset: 0x000171D4
		private void Add(IEnumerable<CAArgument> args)
		{
			if (args == null)
			{
				return;
			}
			foreach (CAArgument arg in args)
			{
				this.Add(arg);
			}
		}

		// Token: 0x06000983 RID: 2435 RVA: 0x00019020 File Offset: 0x00017220
		private void Add(CAArgument arg)
		{
			this.Add(arg.Type);
		}

		// Token: 0x06000984 RID: 2436 RVA: 0x00019030 File Offset: 0x00017230
		private void Add(IEnumerable<CANamedArgument> args)
		{
			if (args == null)
			{
				return;
			}
			foreach (CANamedArgument arg in args)
			{
				this.Add(arg);
			}
		}

		// Token: 0x06000985 RID: 2437 RVA: 0x0001907C File Offset: 0x0001727C
		private void Add(CANamedArgument arg)
		{
			if (arg == null)
			{
				return;
			}
			this.Add(arg.Type);
			this.Add(arg.Argument);
		}

		// Token: 0x06000986 RID: 2438 RVA: 0x0001909C File Offset: 0x0001729C
		private void Add(IEnumerable<DeclSecurity> decls)
		{
			if (decls == null)
			{
				return;
			}
			foreach (DeclSecurity decl in decls)
			{
				this.Add(decl);
			}
		}

		// Token: 0x06000987 RID: 2439 RVA: 0x000190E8 File Offset: 0x000172E8
		private void Add(DeclSecurity decl)
		{
			if (decl == null)
			{
				return;
			}
			this.Add(decl.SecurityAttributes);
			this.Add(decl.CustomAttributes);
		}

		// Token: 0x06000988 RID: 2440 RVA: 0x00019108 File Offset: 0x00017308
		private void Add(IEnumerable<SecurityAttribute> secAttrs)
		{
			if (secAttrs == null)
			{
				return;
			}
			foreach (SecurityAttribute secAttr in secAttrs)
			{
				this.Add(secAttr);
			}
		}

		// Token: 0x06000989 RID: 2441 RVA: 0x00019154 File Offset: 0x00017354
		private void Add(SecurityAttribute secAttr)
		{
			if (secAttr == null)
			{
				return;
			}
			this.Add(secAttr.AttributeType);
			this.Add(secAttr.NamedArguments);
		}

		// Token: 0x0600098A RID: 2442 RVA: 0x00019174 File Offset: 0x00017374
		private void Add(ITypeDefOrRef tdr)
		{
			TypeDef typeDef = tdr as TypeDef;
			if (typeDef != null)
			{
				this.Add(typeDef);
				return;
			}
			TypeRef typeRef = tdr as TypeRef;
			if (typeRef != null)
			{
				this.Add(typeRef);
				return;
			}
			TypeSpec typeSpec = tdr as TypeSpec;
			if (typeSpec != null)
			{
				this.Add(typeSpec);
				return;
			}
		}

		// Token: 0x0600098B RID: 2443 RVA: 0x000191B8 File Offset: 0x000173B8
		private void Add(IEnumerable<EventDef> eds)
		{
			if (eds == null)
			{
				return;
			}
			foreach (EventDef ed in eds)
			{
				this.Add(ed);
			}
		}

		// Token: 0x0600098C RID: 2444 RVA: 0x00019204 File Offset: 0x00017404
		private void Add(EventDef ed)
		{
			if (ed == null || this.EventDefs.ContainsKey(ed))
			{
				return;
			}
			if (ed.DeclaringType != null && ed.DeclaringType.Module != this.validModule)
			{
				return;
			}
			this.EventDefs[ed] = true;
			this.Push(ed.EventType);
			this.Add(ed.CustomAttributes);
			this.Add(ed.AddMethod);
			this.Add(ed.InvokeMethod);
			this.Add(ed.RemoveMethod);
			this.Add(ed.OtherMethods);
			this.Add(ed.DeclaringType);
		}

		// Token: 0x0600098D RID: 2445 RVA: 0x000192A0 File Offset: 0x000174A0
		private void Add(IEnumerable<FieldDef> fds)
		{
			if (fds == null)
			{
				return;
			}
			foreach (FieldDef fd in fds)
			{
				this.Add(fd);
			}
		}

		// Token: 0x0600098E RID: 2446 RVA: 0x000192EC File Offset: 0x000174EC
		private void Add(FieldDef fd)
		{
			if (fd == null || this.FieldDefs.ContainsKey(fd))
			{
				return;
			}
			if (fd.DeclaringType != null && fd.DeclaringType.Module != this.validModule)
			{
				return;
			}
			this.FieldDefs[fd] = true;
			this.Add(fd.CustomAttributes);
			this.Add(fd.Signature);
			this.Add(fd.DeclaringType);
			this.Add(fd.MarshalType);
		}

		// Token: 0x0600098F RID: 2447 RVA: 0x00019364 File Offset: 0x00017564
		private void Add(IEnumerable<GenericParam> gps)
		{
			if (gps == null)
			{
				return;
			}
			foreach (GenericParam gp in gps)
			{
				this.Add(gp);
			}
		}

		// Token: 0x06000990 RID: 2448 RVA: 0x000193B0 File Offset: 0x000175B0
		private void Add(GenericParam gp)
		{
			if (gp == null || this.GenericParams.ContainsKey(gp))
			{
				return;
			}
			this.GenericParams[gp] = true;
			this.Push(gp.Owner);
			this.Push(gp.Kind);
			this.Add(gp.GenericParamConstraints);
			this.Add(gp.CustomAttributes);
		}

		// Token: 0x06000991 RID: 2449 RVA: 0x0001940C File Offset: 0x0001760C
		private void Add(IEnumerable<GenericParamConstraint> gpcs)
		{
			if (gpcs == null)
			{
				return;
			}
			foreach (GenericParamConstraint gpc in gpcs)
			{
				this.Add(gpc);
			}
		}

		// Token: 0x06000992 RID: 2450 RVA: 0x00019458 File Offset: 0x00017658
		private void Add(GenericParamConstraint gpc)
		{
			if (gpc == null)
			{
				return;
			}
			this.Add(gpc.Owner);
			this.Push(gpc.Constraint);
			this.Add(gpc.CustomAttributes);
		}

		// Token: 0x06000993 RID: 2451 RVA: 0x00019484 File Offset: 0x00017684
		private void Add(MemberRef mr)
		{
			if (mr == null || this.MemberRefs.ContainsKey(mr))
			{
				return;
			}
			if (mr.Module != this.validModule)
			{
				return;
			}
			this.MemberRefs[mr] = true;
			this.Push(mr.Class);
			this.Add(mr.Signature);
			this.Add(mr.CustomAttributes);
		}

		// Token: 0x06000994 RID: 2452 RVA: 0x000194E4 File Offset: 0x000176E4
		private void Add(IEnumerable<MethodDef> methods)
		{
			if (methods == null)
			{
				return;
			}
			foreach (MethodDef md in methods)
			{
				this.Add(md);
			}
		}

		// Token: 0x06000995 RID: 2453 RVA: 0x00019530 File Offset: 0x00017730
		private void Add(MethodDef md)
		{
			if (md == null || this.MethodDefs.ContainsKey(md))
			{
				return;
			}
			if (md.DeclaringType != null && md.DeclaringType.Module != this.validModule)
			{
				return;
			}
			this.MethodDefs[md] = true;
			this.Add(md.Signature);
			this.Add(md.ParamDefs);
			this.Add(md.GenericParameters);
			this.Add(md.DeclSecurities);
			this.Add(md.MethodBody);
			this.Add(md.CustomAttributes);
			this.Add(md.Overrides);
			this.Add(md.DeclaringType);
		}

		// Token: 0x06000996 RID: 2454 RVA: 0x000195D8 File Offset: 0x000177D8
		private void Add(MethodBody mb)
		{
			CilBody cilBody = mb as CilBody;
			if (cilBody != null)
			{
				this.Add(cilBody);
			}
		}

		// Token: 0x06000997 RID: 2455 RVA: 0x000195F6 File Offset: 0x000177F6
		private void Add(CilBody cb)
		{
			if (cb == null)
			{
				return;
			}
			this.Add(cb.Instructions);
			this.Add(cb.ExceptionHandlers);
			this.Add(cb.Variables);
		}

		// Token: 0x06000998 RID: 2456 RVA: 0x00019620 File Offset: 0x00017820
		private void Add(IEnumerable<Instruction> instrs)
		{
			if (instrs == null)
			{
				return;
			}
			foreach (Instruction instruction in instrs)
			{
				if (instruction != null)
				{
					OperandType operandType = instruction.OpCode.OperandType;
					if (operandType <= OperandType.InlineMethod)
					{
						if (operandType != OperandType.InlineField && operandType != OperandType.InlineMethod)
						{
							continue;
						}
					}
					else
					{
						switch (operandType)
						{
						case OperandType.InlineSig:
							this.Add(instruction.Operand as CallingConventionSig);
							continue;
						case OperandType.InlineString:
						case OperandType.InlineSwitch:
							continue;
						case OperandType.InlineTok:
						case OperandType.InlineType:
							goto IL_65;
						case OperandType.InlineVar:
							break;
						default:
							if (operandType != OperandType.ShortInlineVar)
							{
								continue;
							}
							break;
						}
						Local local = instruction.Operand as Local;
						if (local != null)
						{
							this.Add(local);
							continue;
						}
						Parameter parameter = instruction.Operand as Parameter;
						if (parameter != null)
						{
							this.Add(parameter);
							continue;
						}
						continue;
					}
					IL_65:
					this.Push(instruction.Operand);
				}
			}
		}

		// Token: 0x06000999 RID: 2457 RVA: 0x00019708 File Offset: 0x00017908
		private void Add(IEnumerable<ExceptionHandler> ehs)
		{
			if (ehs == null)
			{
				return;
			}
			foreach (ExceptionHandler exceptionHandler in ehs)
			{
				this.Push(exceptionHandler.CatchType);
			}
		}

		// Token: 0x0600099A RID: 2458 RVA: 0x0001975C File Offset: 0x0001795C
		private void Add(IEnumerable<Local> locals)
		{
			if (locals == null)
			{
				return;
			}
			foreach (Local local in locals)
			{
				this.Add(local);
			}
		}

		// Token: 0x0600099B RID: 2459 RVA: 0x000197A8 File Offset: 0x000179A8
		private void Add(Local local)
		{
			if (local == null)
			{
				return;
			}
			this.Add(local.Type);
		}

		// Token: 0x0600099C RID: 2460 RVA: 0x000197BC File Offset: 0x000179BC
		private void Add(IEnumerable<Parameter> ps)
		{
			if (ps == null)
			{
				return;
			}
			foreach (Parameter param in ps)
			{
				this.Add(param);
			}
		}

		// Token: 0x0600099D RID: 2461 RVA: 0x00019808 File Offset: 0x00017A08
		private void Add(Parameter param)
		{
			if (param == null)
			{
				return;
			}
			this.Add(param.Type);
			this.Add(param.Method);
		}

		// Token: 0x0600099E RID: 2462 RVA: 0x00019828 File Offset: 0x00017A28
		private void Add(IEnumerable<ParamDef> pds)
		{
			if (pds == null)
			{
				return;
			}
			foreach (ParamDef pd in pds)
			{
				this.Add(pd);
			}
		}

		// Token: 0x0600099F RID: 2463 RVA: 0x00019874 File Offset: 0x00017A74
		private void Add(ParamDef pd)
		{
			if (pd == null)
			{
				return;
			}
			this.Add(pd.DeclaringMethod);
			this.Add(pd.CustomAttributes);
			this.Add(pd.MarshalType);
		}

		// Token: 0x060009A0 RID: 2464 RVA: 0x000198A0 File Offset: 0x00017AA0
		private void Add(MarshalType mt)
		{
			if (mt == null)
			{
				return;
			}
			NativeType nativeType = mt.NativeType;
			if (nativeType == NativeType.SafeArray)
			{
				this.Add(((SafeArrayMarshalType)mt).UserDefinedSubType);
				return;
			}
			if (nativeType != NativeType.CustomMarshaler)
			{
				return;
			}
			this.Add(((CustomMarshalType)mt).CustomMarshaler);
		}

		// Token: 0x060009A1 RID: 2465 RVA: 0x000198E8 File Offset: 0x00017AE8
		private void Add(IEnumerable<MethodOverride> mos)
		{
			if (mos == null)
			{
				return;
			}
			foreach (MethodOverride mo in mos)
			{
				this.Add(mo);
			}
		}

		// Token: 0x060009A2 RID: 2466 RVA: 0x00019934 File Offset: 0x00017B34
		private void Add(MethodOverride mo)
		{
			this.Push(mo.MethodBody);
			this.Push(mo.MethodDeclaration);
		}

		// Token: 0x060009A3 RID: 2467 RVA: 0x00019950 File Offset: 0x00017B50
		private void Add(MethodSpec ms)
		{
			if (ms == null || this.MethodSpecs.ContainsKey(ms))
			{
				return;
			}
			if (ms.Method != null && ms.Method.DeclaringType != null && ms.Method.DeclaringType.Module != this.validModule)
			{
				return;
			}
			this.MethodSpecs[ms] = true;
			this.Push(ms.Method);
			this.Add(ms.Instantiation);
			this.Add(ms.CustomAttributes);
		}

		// Token: 0x060009A4 RID: 2468 RVA: 0x000199D0 File Offset: 0x00017BD0
		private void Add(IEnumerable<PropertyDef> pds)
		{
			if (pds == null)
			{
				return;
			}
			foreach (PropertyDef pd in pds)
			{
				this.Add(pd);
			}
		}

		// Token: 0x060009A5 RID: 2469 RVA: 0x00019A1C File Offset: 0x00017C1C
		private void Add(PropertyDef pd)
		{
			if (pd == null || this.PropertyDefs.ContainsKey(pd))
			{
				return;
			}
			if (pd.DeclaringType != null && pd.DeclaringType.Module != this.validModule)
			{
				return;
			}
			this.PropertyDefs[pd] = true;
			this.Add(pd.Type);
			this.Add(pd.CustomAttributes);
			this.Add(pd.GetMethods);
			this.Add(pd.SetMethods);
			this.Add(pd.OtherMethods);
			this.Add(pd.DeclaringType);
		}

		// Token: 0x060009A6 RID: 2470 RVA: 0x00019AAC File Offset: 0x00017CAC
		private void Add(IEnumerable<TypeDef> tds)
		{
			if (tds == null)
			{
				return;
			}
			foreach (TypeDef td in tds)
			{
				this.Add(td);
			}
		}

		// Token: 0x060009A7 RID: 2471 RVA: 0x00019AF8 File Offset: 0x00017CF8
		private void Add(TypeDef td)
		{
			if (td == null || this.TypeDefs.ContainsKey(td))
			{
				return;
			}
			if (td.Module != this.validModule)
			{
				return;
			}
			this.TypeDefs[td] = true;
			this.Push(td.BaseType);
			this.Add(td.Fields);
			this.Add(td.Methods);
			this.Add(td.GenericParameters);
			this.Add(td.Interfaces);
			this.Add(td.DeclSecurities);
			this.Add(td.DeclaringType);
			this.Add(td.Events);
			this.Add(td.Properties);
			this.Add(td.NestedTypes);
			this.Add(td.CustomAttributes);
		}

		// Token: 0x060009A8 RID: 2472 RVA: 0x00019BB8 File Offset: 0x00017DB8
		private void Add(IEnumerable<InterfaceImpl> iis)
		{
			if (iis == null)
			{
				return;
			}
			foreach (InterfaceImpl ii in iis)
			{
				this.Add(ii);
			}
		}

		// Token: 0x060009A9 RID: 2473 RVA: 0x00019C04 File Offset: 0x00017E04
		private void Add(InterfaceImpl ii)
		{
			if (ii == null)
			{
				return;
			}
			this.Push(ii.Interface);
			this.Add(ii.CustomAttributes);
		}

		// Token: 0x060009AA RID: 2474 RVA: 0x00019C24 File Offset: 0x00017E24
		private void Add(TypeRef tr)
		{
			if (tr == null || this.TypeRefs.ContainsKey(tr))
			{
				return;
			}
			if (tr.Module != this.validModule)
			{
				return;
			}
			this.TypeRefs[tr] = true;
			this.Push(tr.ResolutionScope);
			this.Add(tr.CustomAttributes);
		}

		// Token: 0x060009AB RID: 2475 RVA: 0x00019C78 File Offset: 0x00017E78
		private void Add(IEnumerable<TypeSig> tss)
		{
			if (tss == null)
			{
				return;
			}
			foreach (TypeSig ts in tss)
			{
				this.Add(ts);
			}
		}

		// Token: 0x060009AC RID: 2476 RVA: 0x00019CC4 File Offset: 0x00017EC4
		private void Add(TypeSig ts)
		{
			if (ts == null || this.TypeSigs.ContainsKey(ts))
			{
				return;
			}
			if (ts.Module != this.validModule)
			{
				return;
			}
			this.TypeSigs[ts] = true;
			while (ts != null)
			{
				switch (ts.ElementType)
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
				{
					TypeDefOrRefSig typeDefOrRefSig = (TypeDefOrRefSig)ts;
					this.Push(typeDefOrRefSig.TypeDefOrRef);
					break;
				}
				case ElementType.GenericInst:
				{
					GenericInstSig genericInstSig = (GenericInstSig)ts;
					this.Add(genericInstSig.GenericType);
					this.Add(genericInstSig.GenericArguments);
					break;
				}
				case ElementType.FnPtr:
				{
					FnPtrSig fnPtrSig = (FnPtrSig)ts;
					this.Add(fnPtrSig.Signature);
					break;
				}
				case ElementType.CModReqd:
				case ElementType.CModOpt:
				{
					ModifierSig modifierSig = (ModifierSig)ts;
					this.Push(modifierSig.Modifier);
					break;
				}
				}
				ts = ts.Next;
			}
		}

		// Token: 0x060009AD RID: 2477 RVA: 0x00019E9C File Offset: 0x0001809C
		private void Add(TypeSpec ts)
		{
			if (ts == null || this.TypeSpecs.ContainsKey(ts))
			{
				return;
			}
			if (ts.Module != this.validModule)
			{
				return;
			}
			this.TypeSpecs[ts] = true;
			this.Add(ts.TypeSig);
			this.Add(ts.CustomAttributes);
		}

		// Token: 0x060009AE RID: 2478 RVA: 0x00019EF0 File Offset: 0x000180F0
		private void Add(IEnumerable<ExportedType> ets)
		{
			if (ets == null)
			{
				return;
			}
			foreach (ExportedType et in ets)
			{
				this.Add(et);
			}
		}

		// Token: 0x060009AF RID: 2479 RVA: 0x00019F3C File Offset: 0x0001813C
		private void Add(ExportedType et)
		{
			if (et == null || this.ExportedTypes.ContainsKey(et))
			{
				return;
			}
			if (et.Module != this.validModule)
			{
				return;
			}
			this.ExportedTypes[et] = true;
			this.Add(et.CustomAttributes);
			this.Push(et.Implementation);
		}

		// Token: 0x040002EF RID: 751
		public readonly Dictionary<CustomAttribute, bool> CustomAttributes = new Dictionary<CustomAttribute, bool>();

		// Token: 0x040002F0 RID: 752
		public readonly Dictionary<EventDef, bool> EventDefs = new Dictionary<EventDef, bool>();

		// Token: 0x040002F1 RID: 753
		public readonly Dictionary<FieldDef, bool> FieldDefs = new Dictionary<FieldDef, bool>();

		// Token: 0x040002F2 RID: 754
		public readonly Dictionary<GenericParam, bool> GenericParams = new Dictionary<GenericParam, bool>();

		// Token: 0x040002F3 RID: 755
		public readonly Dictionary<MemberRef, bool> MemberRefs = new Dictionary<MemberRef, bool>();

		// Token: 0x040002F4 RID: 756
		public readonly Dictionary<MethodDef, bool> MethodDefs = new Dictionary<MethodDef, bool>();

		// Token: 0x040002F5 RID: 757
		public readonly Dictionary<MethodSpec, bool> MethodSpecs = new Dictionary<MethodSpec, bool>();

		// Token: 0x040002F6 RID: 758
		public readonly Dictionary<PropertyDef, bool> PropertyDefs = new Dictionary<PropertyDef, bool>();

		// Token: 0x040002F7 RID: 759
		public readonly Dictionary<TypeDef, bool> TypeDefs = new Dictionary<TypeDef, bool>();

		// Token: 0x040002F8 RID: 760
		public readonly Dictionary<TypeRef, bool> TypeRefs = new Dictionary<TypeRef, bool>();

		// Token: 0x040002F9 RID: 761
		public readonly Dictionary<TypeSig, bool> TypeSigs = new Dictionary<TypeSig, bool>();

		// Token: 0x040002FA RID: 762
		public readonly Dictionary<TypeSpec, bool> TypeSpecs = new Dictionary<TypeSpec, bool>();

		// Token: 0x040002FB RID: 763
		public readonly Dictionary<ExportedType, bool> ExportedTypes = new Dictionary<ExportedType, bool>();

		// Token: 0x040002FC RID: 764
		private Stack<object> objectStack;

		// Token: 0x040002FD RID: 765
		private ModuleDef validModule;

		// Token: 0x040002FE RID: 766
		private readonly Dictionary<Type, MemberFinder.ObjectType> toObjectType = new Dictionary<Type, MemberFinder.ObjectType>();

		// Token: 0x020002F5 RID: 757
		private enum ObjectType
		{
			// Token: 0x0400107B RID: 4219
			Unknown,
			// Token: 0x0400107C RID: 4220
			EventDef,
			// Token: 0x0400107D RID: 4221
			FieldDef,
			// Token: 0x0400107E RID: 4222
			GenericParam,
			// Token: 0x0400107F RID: 4223
			MemberRef,
			// Token: 0x04001080 RID: 4224
			MethodDef,
			// Token: 0x04001081 RID: 4225
			MethodSpec,
			// Token: 0x04001082 RID: 4226
			PropertyDef,
			// Token: 0x04001083 RID: 4227
			TypeDef,
			// Token: 0x04001084 RID: 4228
			TypeRef,
			// Token: 0x04001085 RID: 4229
			TypeSig,
			// Token: 0x04001086 RID: 4230
			TypeSpec,
			// Token: 0x04001087 RID: 4231
			ExportedType
		}
	}
}
