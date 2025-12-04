using System;

namespace dnlib.DotNet
{
	// Token: 0x02000102 RID: 258
	public sealed class Parameter : IVariable
	{
		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x06000D96 RID: 3478 RVA: 0x000228D0 File Offset: 0x00020AD0
		public int Index
		{
			get
			{
				return this.paramIndex;
			}
		}

		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x06000D97 RID: 3479 RVA: 0x000228D8 File Offset: 0x00020AD8
		public int MethodSigIndex
		{
			get
			{
				return this.methodSigIndex;
			}
		}

		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x06000D98 RID: 3480 RVA: 0x000228E0 File Offset: 0x00020AE0
		public bool IsNormalMethodParameter
		{
			get
			{
				return this.methodSigIndex >= 0;
			}
		}

		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x06000D99 RID: 3481 RVA: 0x000228EE File Offset: 0x00020AEE
		public bool IsHiddenThisParameter
		{
			get
			{
				return this.methodSigIndex == -2;
			}
		}

		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x06000D9A RID: 3482 RVA: 0x000228FA File Offset: 0x00020AFA
		public bool IsReturnTypeParameter
		{
			get
			{
				return this.methodSigIndex == -1;
			}
		}

		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x06000D9B RID: 3483 RVA: 0x00022905 File Offset: 0x00020B05
		// (set) Token: 0x06000D9C RID: 3484 RVA: 0x0002290D File Offset: 0x00020B0D
		public TypeSig Type
		{
			get
			{
				return this.typeSig;
			}
			set
			{
				this.typeSig = value;
				if (this.parameterList != null)
				{
					this.parameterList.TypeUpdated(this);
				}
			}
		}

		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x06000D9D RID: 3485 RVA: 0x0002292A File Offset: 0x00020B2A
		public MethodDef Method
		{
			get
			{
				ParameterList parameterList = this.parameterList;
				if (parameterList == null)
				{
					return null;
				}
				return parameterList.Method;
			}
		}

		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x06000D9E RID: 3486 RVA: 0x0002293D File Offset: 0x00020B3D
		public ParamDef ParamDef
		{
			get
			{
				ParameterList parameterList = this.parameterList;
				if (parameterList == null)
				{
					return null;
				}
				return parameterList.FindParamDef(this);
			}
		}

		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x06000D9F RID: 3487 RVA: 0x00022951 File Offset: 0x00020B51
		public bool HasParamDef
		{
			get
			{
				return this.ParamDef != null;
			}
		}

		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x06000DA0 RID: 3488 RVA: 0x00022960 File Offset: 0x00020B60
		// (set) Token: 0x06000DA1 RID: 3489 RVA: 0x00022988 File Offset: 0x00020B88
		public string Name
		{
			get
			{
				ParamDef paramDef = this.ParamDef;
				if (paramDef != null)
				{
					return UTF8String.ToSystemStringOrEmpty(paramDef.Name);
				}
				return string.Empty;
			}
			set
			{
				ParamDef paramDef = this.ParamDef;
				if (paramDef != null)
				{
					paramDef.Name = value;
				}
			}
		}

		// Token: 0x06000DA2 RID: 3490 RVA: 0x000229AB File Offset: 0x00020BAB
		public Parameter(int paramIndex)
		{
			this.paramIndex = paramIndex;
			this.methodSigIndex = paramIndex;
		}

		// Token: 0x06000DA3 RID: 3491 RVA: 0x000229C1 File Offset: 0x00020BC1
		public Parameter(int paramIndex, TypeSig type)
		{
			this.paramIndex = paramIndex;
			this.methodSigIndex = paramIndex;
			this.typeSig = type;
		}

		// Token: 0x06000DA4 RID: 3492 RVA: 0x000229DE File Offset: 0x00020BDE
		public Parameter(int paramIndex, int methodSigIndex)
		{
			this.paramIndex = paramIndex;
			this.methodSigIndex = methodSigIndex;
		}

		// Token: 0x06000DA5 RID: 3493 RVA: 0x000229F4 File Offset: 0x00020BF4
		public Parameter(int paramIndex, int methodSigIndex, TypeSig type)
		{
			this.paramIndex = paramIndex;
			this.methodSigIndex = methodSigIndex;
			this.typeSig = type;
		}

		// Token: 0x06000DA6 RID: 3494 RVA: 0x00022A11 File Offset: 0x00020C11
		internal Parameter(ParameterList parameterList, int paramIndex, int methodSigIndex)
		{
			this.parameterList = parameterList;
			this.paramIndex = paramIndex;
			this.methodSigIndex = methodSigIndex;
		}

		// Token: 0x06000DA7 RID: 3495 RVA: 0x00022A2E File Offset: 0x00020C2E
		public void CreateParamDef()
		{
			if (this.parameterList != null)
			{
				this.parameterList.CreateParamDef(this);
			}
		}

		// Token: 0x06000DA8 RID: 3496 RVA: 0x00022A44 File Offset: 0x00020C44
		public override string ToString()
		{
			string name = this.Name;
			if (!string.IsNullOrEmpty(name))
			{
				return name;
			}
			if (this.IsReturnTypeParameter)
			{
				return "RET_PARAM";
			}
			return string.Format("A_{0}", this.paramIndex);
		}

		// Token: 0x04000428 RID: 1064
		private readonly ParameterList parameterList;

		// Token: 0x04000429 RID: 1065
		private TypeSig typeSig;

		// Token: 0x0400042A RID: 1066
		private readonly int paramIndex;

		// Token: 0x0400042B RID: 1067
		private readonly int methodSigIndex;

		// Token: 0x0400042C RID: 1068
		public const int HIDDEN_THIS_METHOD_SIG_INDEX = -2;

		// Token: 0x0400042D RID: 1069
		public const int RETURN_TYPE_METHOD_SIG_INDEX = -1;
	}
}
