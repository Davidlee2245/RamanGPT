using System;
using System.Collections.Generic;
using System.Threading;
using dnlib.DotNet.MD;
using dnlib.DotNet.Pdb;

namespace dnlib.DotNet
{
	// Token: 0x020000EC RID: 236
	public abstract class MethodSpec : IHasCustomAttribute, ICodedToken, IMDTokenProvider, IHasCustomDebugInformation, IMethod, ITokenOperand, IFullName, IGenericParameterProvider, IIsTypeOrMethod, IMemberRef, IOwnerModule, IContainsGenericParameter
	{
		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x06000AE5 RID: 2789 RVA: 0x0001BF05 File Offset: 0x0001A105
		public MDToken MDToken
		{
			get
			{
				return new MDToken(Table.MethodSpec, this.rid);
			}
		}

		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x06000AE6 RID: 2790 RVA: 0x0001BF14 File Offset: 0x0001A114
		// (set) Token: 0x06000AE7 RID: 2791 RVA: 0x0001BF1C File Offset: 0x0001A11C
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

		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x06000AE8 RID: 2792 RVA: 0x0001BF25 File Offset: 0x0001A125
		public int HasCustomAttributeTag
		{
			get
			{
				return 21;
			}
		}

		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x06000AE9 RID: 2793 RVA: 0x0001BF29 File Offset: 0x0001A129
		// (set) Token: 0x06000AEA RID: 2794 RVA: 0x0001BF31 File Offset: 0x0001A131
		public IMethodDefOrRef Method
		{
			get
			{
				return this.method;
			}
			set
			{
				this.method = value;
			}
		}

		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x06000AEB RID: 2795 RVA: 0x0001BF3A File Offset: 0x0001A13A
		// (set) Token: 0x06000AEC RID: 2796 RVA: 0x0001BF42 File Offset: 0x0001A142
		public CallingConventionSig Instantiation
		{
			get
			{
				return this.instantiation;
			}
			set
			{
				this.instantiation = value;
			}
		}

		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x06000AED RID: 2797 RVA: 0x0001BF4B File Offset: 0x0001A14B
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

		// Token: 0x06000AEE RID: 2798 RVA: 0x0001BF61 File Offset: 0x0001A161
		protected virtual void InitializeCustomAttributes()
		{
			Interlocked.CompareExchange<CustomAttributeCollection>(ref this.customAttributes, new CustomAttributeCollection(), null);
		}

		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x06000AEF RID: 2799 RVA: 0x0001BF75 File Offset: 0x0001A175
		public bool HasCustomAttributes
		{
			get
			{
				return this.CustomAttributes.Count > 0;
			}
		}

		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x06000AF0 RID: 2800 RVA: 0x0001BF85 File Offset: 0x0001A185
		public int HasCustomDebugInformationTag
		{
			get
			{
				return 21;
			}
		}

		// Token: 0x17000404 RID: 1028
		// (get) Token: 0x06000AF1 RID: 2801 RVA: 0x0001BF89 File Offset: 0x0001A189
		public bool HasCustomDebugInfos
		{
			get
			{
				return this.CustomDebugInfos.Count > 0;
			}
		}

		// Token: 0x17000405 RID: 1029
		// (get) Token: 0x06000AF2 RID: 2802 RVA: 0x0001BF99 File Offset: 0x0001A199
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

		// Token: 0x06000AF3 RID: 2803 RVA: 0x0001BFAF File Offset: 0x0001A1AF
		protected virtual void InitializeCustomDebugInfos()
		{
			Interlocked.CompareExchange<IList<PdbCustomDebugInfo>>(ref this.customDebugInfos, new List<PdbCustomDebugInfo>(), null);
		}

		// Token: 0x17000406 RID: 1030
		// (get) Token: 0x06000AF4 RID: 2804 RVA: 0x0001BFC3 File Offset: 0x0001A1C3
		// (set) Token: 0x06000AF5 RID: 2805 RVA: 0x0001BFD8 File Offset: 0x0001A1D8
		MethodSig IMethod.MethodSig
		{
			get
			{
				IMethodDefOrRef methodDefOrRef = this.method;
				if (methodDefOrRef == null)
				{
					return null;
				}
				return methodDefOrRef.MethodSig;
			}
			set
			{
				IMethodDefOrRef methodDefOrRef = this.method;
				if (methodDefOrRef != null)
				{
					methodDefOrRef.MethodSig = value;
				}
			}
		}

		// Token: 0x17000407 RID: 1031
		// (get) Token: 0x06000AF6 RID: 2806 RVA: 0x0001BFF8 File Offset: 0x0001A1F8
		// (set) Token: 0x06000AF7 RID: 2807 RVA: 0x0001C01C File Offset: 0x0001A21C
		public UTF8String Name
		{
			get
			{
				IMethodDefOrRef methodDefOrRef = this.method;
				if (methodDefOrRef != null)
				{
					return methodDefOrRef.Name;
				}
				return UTF8String.Empty;
			}
			set
			{
				IMethodDefOrRef methodDefOrRef = this.method;
				if (methodDefOrRef != null)
				{
					methodDefOrRef.Name = value;
				}
			}
		}

		// Token: 0x17000408 RID: 1032
		// (get) Token: 0x06000AF8 RID: 2808 RVA: 0x0001C03A File Offset: 0x0001A23A
		public ITypeDefOrRef DeclaringType
		{
			get
			{
				IMethodDefOrRef methodDefOrRef = this.method;
				if (methodDefOrRef == null)
				{
					return null;
				}
				return methodDefOrRef.DeclaringType;
			}
		}

		// Token: 0x17000409 RID: 1033
		// (get) Token: 0x06000AF9 RID: 2809 RVA: 0x0001C04D File Offset: 0x0001A24D
		// (set) Token: 0x06000AFA RID: 2810 RVA: 0x0001C05A File Offset: 0x0001A25A
		public GenericInstMethodSig GenericInstMethodSig
		{
			get
			{
				return this.instantiation as GenericInstMethodSig;
			}
			set
			{
				this.instantiation = value;
			}
		}

		// Token: 0x1700040A RID: 1034
		// (get) Token: 0x06000AFB RID: 2811 RVA: 0x0001C063 File Offset: 0x0001A263
		int IGenericParameterProvider.NumberOfGenericParameters
		{
			get
			{
				GenericInstMethodSig genericInstMethodSig = this.GenericInstMethodSig;
				if (genericInstMethodSig == null)
				{
					return 0;
				}
				return genericInstMethodSig.GenericArguments.Count;
			}
		}

		// Token: 0x1700040B RID: 1035
		// (get) Token: 0x06000AFC RID: 2812 RVA: 0x0001C07B File Offset: 0x0001A27B
		public ModuleDef Module
		{
			get
			{
				IMethodDefOrRef methodDefOrRef = this.method;
				if (methodDefOrRef == null)
				{
					return null;
				}
				return methodDefOrRef.Module;
			}
		}

		// Token: 0x1700040C RID: 1036
		// (get) Token: 0x06000AFD RID: 2813 RVA: 0x0001C090 File Offset: 0x0001A290
		public string FullName
		{
			get
			{
				GenericInstMethodSig genericInstMethodSig = this.GenericInstMethodSig;
				IList<TypeSig> methodGenArgs = (genericInstMethodSig != null) ? genericInstMethodSig.GenericArguments : null;
				IMethodDefOrRef methodDefOrRef = this.method;
				MethodDef methodDef = methodDefOrRef as MethodDef;
				if (methodDef != null)
				{
					TypeDef declaringType = methodDef.DeclaringType;
					return FullNameFactory.MethodFullName((declaringType != null) ? declaringType.FullName : null, methodDef.Name, methodDef.MethodSig, null, methodGenArgs, null, null);
				}
				MemberRef memberRef = methodDefOrRef as MemberRef;
				if (memberRef != null)
				{
					MethodSig methodSig = memberRef.MethodSig;
					if (methodSig != null)
					{
						TypeSpec typeSpec = memberRef.Class as TypeSpec;
						GenericInstSig genericInstSig = ((typeSpec != null) ? typeSpec.TypeSig : null) as GenericInstSig;
						IList<TypeSig> typeGenArgs = (genericInstSig != null) ? genericInstSig.GenericArguments : null;
						return FullNameFactory.MethodFullName(memberRef.GetDeclaringTypeFullName(), memberRef.Name, methodSig, typeGenArgs, methodGenArgs, null, null);
					}
				}
				return string.Empty;
			}
		}

		// Token: 0x1700040D RID: 1037
		// (get) Token: 0x06000AFE RID: 2814 RVA: 0x0001C151 File Offset: 0x0001A351
		bool IIsTypeOrMethod.IsType
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700040E RID: 1038
		// (get) Token: 0x06000AFF RID: 2815 RVA: 0x0001C154 File Offset: 0x0001A354
		bool IIsTypeOrMethod.IsMethod
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700040F RID: 1039
		// (get) Token: 0x06000B00 RID: 2816 RVA: 0x0001C157 File Offset: 0x0001A357
		bool IMemberRef.IsField
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000410 RID: 1040
		// (get) Token: 0x06000B01 RID: 2817 RVA: 0x0001C15A File Offset: 0x0001A35A
		bool IMemberRef.IsTypeSpec
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x06000B02 RID: 2818 RVA: 0x0001C15D File Offset: 0x0001A35D
		bool IMemberRef.IsTypeRef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x06000B03 RID: 2819 RVA: 0x0001C160 File Offset: 0x0001A360
		bool IMemberRef.IsTypeDef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x06000B04 RID: 2820 RVA: 0x0001C163 File Offset: 0x0001A363
		bool IMemberRef.IsMethodSpec
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x06000B05 RID: 2821 RVA: 0x0001C166 File Offset: 0x0001A366
		bool IMemberRef.IsMethodDef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000415 RID: 1045
		// (get) Token: 0x06000B06 RID: 2822 RVA: 0x0001C169 File Offset: 0x0001A369
		bool IMemberRef.IsMemberRef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x06000B07 RID: 2823 RVA: 0x0001C16C File Offset: 0x0001A36C
		bool IMemberRef.IsFieldDef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x06000B08 RID: 2824 RVA: 0x0001C16F File Offset: 0x0001A36F
		bool IMemberRef.IsPropertyDef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000418 RID: 1048
		// (get) Token: 0x06000B09 RID: 2825 RVA: 0x0001C172 File Offset: 0x0001A372
		bool IMemberRef.IsEventDef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000419 RID: 1049
		// (get) Token: 0x06000B0A RID: 2826 RVA: 0x0001C175 File Offset: 0x0001A375
		bool IMemberRef.IsGenericParam
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700041A RID: 1050
		// (get) Token: 0x06000B0B RID: 2827 RVA: 0x0001C178 File Offset: 0x0001A378
		bool IContainsGenericParameter.ContainsGenericParameter
		{
			get
			{
				return TypeHelper.ContainsGenericParameter(this);
			}
		}

		// Token: 0x06000B0C RID: 2828 RVA: 0x0001C180 File Offset: 0x0001A380
		public override string ToString()
		{
			return this.FullName;
		}

		// Token: 0x04000364 RID: 868
		protected uint rid;

		// Token: 0x04000365 RID: 869
		protected IMethodDefOrRef method;

		// Token: 0x04000366 RID: 870
		protected CallingConventionSig instantiation;

		// Token: 0x04000367 RID: 871
		protected CustomAttributeCollection customAttributes;

		// Token: 0x04000368 RID: 872
		protected IList<PdbCustomDebugInfo> customDebugInfos;
	}
}
