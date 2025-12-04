using System;
using System.Collections.Generic;

namespace dnlib.DotNet
{
	// Token: 0x02000134 RID: 308
	internal struct TypeHelper
	{
		// Token: 0x06001140 RID: 4416 RVA: 0x0002EDE0 File Offset: 0x0002CFE0
		internal static bool ContainsGenericParameter(StandAloneSig ss)
		{
			return ss != null && TypeHelper.ContainsGenericParameter(ss.Signature);
		}

		// Token: 0x06001141 RID: 4417 RVA: 0x0002EDF2 File Offset: 0x0002CFF2
		internal static bool ContainsGenericParameter(InterfaceImpl ii)
		{
			return ii != null && TypeHelper.ContainsGenericParameter(ii.Interface);
		}

		// Token: 0x06001142 RID: 4418 RVA: 0x0002EE04 File Offset: 0x0002D004
		internal static bool ContainsGenericParameter(GenericParamConstraint gpc)
		{
			return gpc != null && TypeHelper.ContainsGenericParameter(gpc.Constraint);
		}

		// Token: 0x06001143 RID: 4419 RVA: 0x0002EE16 File Offset: 0x0002D016
		internal static bool ContainsGenericParameter(MethodSpec ms)
		{
			return ms != null;
		}

		// Token: 0x06001144 RID: 4420 RVA: 0x0002EE20 File Offset: 0x0002D020
		internal static bool ContainsGenericParameter(MemberRef mr)
		{
			if (mr == null)
			{
				return false;
			}
			if (TypeHelper.ContainsGenericParameter(mr.Signature))
			{
				return true;
			}
			IMemberRefParent @class = mr.Class;
			ITypeDefOrRef typeDefOrRef = @class as ITypeDefOrRef;
			if (typeDefOrRef != null)
			{
				return typeDefOrRef.ContainsGenericParameter;
			}
			MethodDef methodDef = @class as MethodDef;
			return methodDef != null && TypeHelper.ContainsGenericParameter(methodDef.Signature);
		}

		// Token: 0x06001145 RID: 4421 RVA: 0x0002EE70 File Offset: 0x0002D070
		public static bool ContainsGenericParameter(CallingConventionSig callConv)
		{
			FieldSig fieldSig = callConv as FieldSig;
			if (fieldSig != null)
			{
				return TypeHelper.ContainsGenericParameter(fieldSig);
			}
			MethodBaseSig methodBaseSig = callConv as MethodBaseSig;
			if (methodBaseSig != null)
			{
				return TypeHelper.ContainsGenericParameter(methodBaseSig);
			}
			LocalSig localSig = callConv as LocalSig;
			if (localSig != null)
			{
				return TypeHelper.ContainsGenericParameter(localSig);
			}
			GenericInstMethodSig genericInstMethodSig = callConv as GenericInstMethodSig;
			return genericInstMethodSig != null && TypeHelper.ContainsGenericParameter(genericInstMethodSig);
		}

		// Token: 0x06001146 RID: 4422 RVA: 0x0002EEC4 File Offset: 0x0002D0C4
		public static bool ContainsGenericParameter(FieldSig fieldSig)
		{
			return default(TypeHelper).ContainsGenericParameterInternal(fieldSig);
		}

		// Token: 0x06001147 RID: 4423 RVA: 0x0002EEE0 File Offset: 0x0002D0E0
		public static bool ContainsGenericParameter(MethodBaseSig methodSig)
		{
			return default(TypeHelper).ContainsGenericParameterInternal(methodSig);
		}

		// Token: 0x06001148 RID: 4424 RVA: 0x0002EEFC File Offset: 0x0002D0FC
		public static bool ContainsGenericParameter(LocalSig localSig)
		{
			return default(TypeHelper).ContainsGenericParameterInternal(localSig);
		}

		// Token: 0x06001149 RID: 4425 RVA: 0x0002EF18 File Offset: 0x0002D118
		public static bool ContainsGenericParameter(GenericInstMethodSig gim)
		{
			return default(TypeHelper).ContainsGenericParameterInternal(gim);
		}

		// Token: 0x0600114A RID: 4426 RVA: 0x0002EF34 File Offset: 0x0002D134
		public static bool ContainsGenericParameter(IType type)
		{
			TypeDef typeDef = type as TypeDef;
			if (typeDef != null)
			{
				return TypeHelper.ContainsGenericParameter(typeDef);
			}
			TypeRef typeRef = type as TypeRef;
			if (typeRef != null)
			{
				return TypeHelper.ContainsGenericParameter(typeRef);
			}
			TypeSpec typeSpec = type as TypeSpec;
			if (typeSpec != null)
			{
				return TypeHelper.ContainsGenericParameter(typeSpec);
			}
			TypeSig typeSig = type as TypeSig;
			if (typeSig != null)
			{
				return TypeHelper.ContainsGenericParameter(typeSig);
			}
			ExportedType exportedType = type as ExportedType;
			return exportedType != null && TypeHelper.ContainsGenericParameter(exportedType);
		}

		// Token: 0x0600114B RID: 4427 RVA: 0x0002EF9C File Offset: 0x0002D19C
		public static bool ContainsGenericParameter(TypeDef type)
		{
			return default(TypeHelper).ContainsGenericParameterInternal(type);
		}

		// Token: 0x0600114C RID: 4428 RVA: 0x0002EFB8 File Offset: 0x0002D1B8
		public static bool ContainsGenericParameter(TypeRef type)
		{
			return default(TypeHelper).ContainsGenericParameterInternal(type);
		}

		// Token: 0x0600114D RID: 4429 RVA: 0x0002EFD4 File Offset: 0x0002D1D4
		public static bool ContainsGenericParameter(TypeSpec type)
		{
			return default(TypeHelper).ContainsGenericParameterInternal(type);
		}

		// Token: 0x0600114E RID: 4430 RVA: 0x0002EFF0 File Offset: 0x0002D1F0
		public static bool ContainsGenericParameter(TypeSig type)
		{
			return default(TypeHelper).ContainsGenericParameterInternal(type);
		}

		// Token: 0x0600114F RID: 4431 RVA: 0x0002F00C File Offset: 0x0002D20C
		public static bool ContainsGenericParameter(ExportedType type)
		{
			return default(TypeHelper).ContainsGenericParameterInternal(type);
		}

		// Token: 0x06001150 RID: 4432 RVA: 0x0002F028 File Offset: 0x0002D228
		private bool ContainsGenericParameterInternal(TypeDef type)
		{
			return false;
		}

		// Token: 0x06001151 RID: 4433 RVA: 0x0002F02B File Offset: 0x0002D22B
		private bool ContainsGenericParameterInternal(TypeRef type)
		{
			return false;
		}

		// Token: 0x06001152 RID: 4434 RVA: 0x0002F02E File Offset: 0x0002D22E
		private bool ContainsGenericParameterInternal(TypeSpec type)
		{
			if (type == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			bool result = this.ContainsGenericParameterInternal(type.TypeSig);
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06001153 RID: 4435 RVA: 0x0002F05B File Offset: 0x0002D25B
		private bool ContainsGenericParameterInternal(ITypeDefOrRef tdr)
		{
			return tdr != null && this.ContainsGenericParameterInternal(tdr as TypeSpec);
		}

		// Token: 0x06001154 RID: 4436 RVA: 0x0002F070 File Offset: 0x0002D270
		private bool ContainsGenericParameterInternal(TypeSig type)
		{
			if (type == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			bool result;
			switch (type.ElementType)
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
				result = this.ContainsGenericParameterInternal((type as TypeDefOrRefSig).TypeDefOrRef);
				goto IL_1D1;
			case ElementType.Ptr:
			case ElementType.ByRef:
			case ElementType.Array:
			case ElementType.ValueArray:
			case ElementType.SZArray:
			case ElementType.Module:
			case ElementType.Pinned:
				result = this.ContainsGenericParameterInternal((type as NonLeafSig).Next);
				goto IL_1D1;
			case ElementType.Var:
			case ElementType.MVar:
				result = true;
				goto IL_1D1;
			case ElementType.GenericInst:
			{
				GenericInstSig genericInstSig = (GenericInstSig)type;
				result = (this.ContainsGenericParameterInternal(genericInstSig.GenericType) || this.ContainsGenericParameter(genericInstSig.GenericArguments));
				goto IL_1D1;
			}
			case ElementType.FnPtr:
				result = this.ContainsGenericParameterInternal((type as FnPtrSig).Signature);
				goto IL_1D1;
			case ElementType.CModReqd:
			case ElementType.CModOpt:
				result = (this.ContainsGenericParameterInternal((type as ModifierSig).Modifier) || this.ContainsGenericParameterInternal((type as NonLeafSig).Next));
				goto IL_1D1;
			}
			result = false;
			IL_1D1:
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06001155 RID: 4437 RVA: 0x0002F25A File Offset: 0x0002D45A
		private bool ContainsGenericParameterInternal(ExportedType type)
		{
			return false;
		}

		// Token: 0x06001156 RID: 4438 RVA: 0x0002F260 File Offset: 0x0002D460
		private bool ContainsGenericParameterInternal(CallingConventionSig callConv)
		{
			FieldSig fieldSig = callConv as FieldSig;
			if (fieldSig != null)
			{
				return this.ContainsGenericParameterInternal(fieldSig);
			}
			MethodBaseSig methodBaseSig = callConv as MethodBaseSig;
			if (methodBaseSig != null)
			{
				return this.ContainsGenericParameterInternal(methodBaseSig);
			}
			LocalSig localSig = callConv as LocalSig;
			if (localSig != null)
			{
				return this.ContainsGenericParameterInternal(localSig);
			}
			GenericInstMethodSig genericInstMethodSig = callConv as GenericInstMethodSig;
			return genericInstMethodSig != null && this.ContainsGenericParameterInternal(genericInstMethodSig);
		}

		// Token: 0x06001157 RID: 4439 RVA: 0x0002F2B6 File Offset: 0x0002D4B6
		private bool ContainsGenericParameterInternal(FieldSig fs)
		{
			if (fs == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			bool result = this.ContainsGenericParameterInternal(fs.Type);
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06001158 RID: 4440 RVA: 0x0002F2E4 File Offset: 0x0002D4E4
		private bool ContainsGenericParameterInternal(MethodBaseSig mbs)
		{
			if (mbs == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			bool result = this.ContainsGenericParameterInternal(mbs.RetType) || this.ContainsGenericParameter(mbs.Params) || this.ContainsGenericParameter(mbs.ParamsAfterSentinel);
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x06001159 RID: 4441 RVA: 0x0002F33B File Offset: 0x0002D53B
		private bool ContainsGenericParameterInternal(LocalSig ls)
		{
			if (ls == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			bool result = this.ContainsGenericParameter(ls.Locals);
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x0600115A RID: 4442 RVA: 0x0002F368 File Offset: 0x0002D568
		private bool ContainsGenericParameterInternal(GenericInstMethodSig gim)
		{
			if (gim == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			bool result = this.ContainsGenericParameter(gim.GenericArguments);
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x0600115B RID: 4443 RVA: 0x0002F398 File Offset: 0x0002D598
		private bool ContainsGenericParameter(IList<TypeSig> types)
		{
			if (types == null)
			{
				return false;
			}
			if (!this.recursionCounter.Increment())
			{
				return false;
			}
			bool result = false;
			int count = types.Count;
			for (int i = 0; i < count; i++)
			{
				if (TypeHelper.ContainsGenericParameter(types[i]))
				{
					result = true;
					break;
				}
			}
			this.recursionCounter.Decrement();
			return result;
		}

		// Token: 0x04000550 RID: 1360
		private RecursionCounter recursionCounter;
	}
}
