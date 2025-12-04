using System;
using System.Collections.Generic;

namespace dnlib.DotNet
{
	// Token: 0x0200005C RID: 92
	public sealed class MethodSig : MethodBaseSig
	{
		// Token: 0x1700015D RID: 349
		// (get) Token: 0x06000428 RID: 1064 RVA: 0x0000B7F8 File Offset: 0x000099F8
		// (set) Token: 0x06000429 RID: 1065 RVA: 0x0000B800 File Offset: 0x00009A00
		public uint OriginalToken
		{
			get
			{
				return this.origToken;
			}
			set
			{
				this.origToken = value;
			}
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x0000B809 File Offset: 0x00009A09
		public static MethodSig CreateStatic(TypeSig retType)
		{
			return new MethodSig(CallingConvention.Default, 0U, retType);
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x0000B813 File Offset: 0x00009A13
		public static MethodSig CreateStatic(TypeSig retType, TypeSig argType1)
		{
			return new MethodSig(CallingConvention.Default, 0U, retType, argType1);
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x0000B81E File Offset: 0x00009A1E
		public static MethodSig CreateStatic(TypeSig retType, TypeSig argType1, TypeSig argType2)
		{
			return new MethodSig(CallingConvention.Default, 0U, retType, argType1, argType2);
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x0000B82A File Offset: 0x00009A2A
		public static MethodSig CreateStatic(TypeSig retType, TypeSig argType1, TypeSig argType2, TypeSig argType3)
		{
			return new MethodSig(CallingConvention.Default, 0U, retType, argType1, argType2, argType3);
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x0000B837 File Offset: 0x00009A37
		public static MethodSig CreateStatic(TypeSig retType, params TypeSig[] argTypes)
		{
			return new MethodSig(CallingConvention.Default, 0U, retType, argTypes);
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x0000B842 File Offset: 0x00009A42
		public static MethodSig CreateInstance(TypeSig retType)
		{
			return new MethodSig(CallingConvention.HasThis, 0U, retType);
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x0000B84D File Offset: 0x00009A4D
		public static MethodSig CreateInstance(TypeSig retType, TypeSig argType1)
		{
			return new MethodSig(CallingConvention.HasThis, 0U, retType, argType1);
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x0000B859 File Offset: 0x00009A59
		public static MethodSig CreateInstance(TypeSig retType, TypeSig argType1, TypeSig argType2)
		{
			return new MethodSig(CallingConvention.HasThis, 0U, retType, argType1, argType2);
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x0000B866 File Offset: 0x00009A66
		public static MethodSig CreateInstance(TypeSig retType, TypeSig argType1, TypeSig argType2, TypeSig argType3)
		{
			return new MethodSig(CallingConvention.HasThis, 0U, retType, argType1, argType2, argType3);
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x0000B874 File Offset: 0x00009A74
		public static MethodSig CreateInstance(TypeSig retType, params TypeSig[] argTypes)
		{
			return new MethodSig(CallingConvention.HasThis, 0U, retType, argTypes);
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x0000B880 File Offset: 0x00009A80
		public static MethodSig CreateStaticGeneric(uint genParamCount, TypeSig retType)
		{
			return new MethodSig(CallingConvention.Generic, genParamCount, retType);
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x0000B88B File Offset: 0x00009A8B
		public static MethodSig CreateStaticGeneric(uint genParamCount, TypeSig retType, TypeSig argType1)
		{
			return new MethodSig(CallingConvention.Generic, genParamCount, retType, argType1);
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x0000B897 File Offset: 0x00009A97
		public static MethodSig CreateStaticGeneric(uint genParamCount, TypeSig retType, TypeSig argType1, TypeSig argType2)
		{
			return new MethodSig(CallingConvention.Generic, genParamCount, retType, argType1, argType2);
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x0000B8A4 File Offset: 0x00009AA4
		public static MethodSig CreateStaticGeneric(uint genParamCount, TypeSig retType, TypeSig argType1, TypeSig argType2, TypeSig argType3)
		{
			return new MethodSig(CallingConvention.Generic, genParamCount, retType, argType1, argType2, argType3);
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x0000B8B3 File Offset: 0x00009AB3
		public static MethodSig CreateStaticGeneric(uint genParamCount, TypeSig retType, params TypeSig[] argTypes)
		{
			return new MethodSig(CallingConvention.Generic, genParamCount, retType, argTypes);
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x0000B8BF File Offset: 0x00009ABF
		public static MethodSig CreateInstanceGeneric(uint genParamCount, TypeSig retType)
		{
			return new MethodSig(CallingConvention.Generic | CallingConvention.HasThis, genParamCount, retType);
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x0000B8CA File Offset: 0x00009ACA
		public static MethodSig CreateInstanceGeneric(uint genParamCount, TypeSig retType, TypeSig argType1)
		{
			return new MethodSig(CallingConvention.Generic | CallingConvention.HasThis, genParamCount, retType, argType1);
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x0000B8D6 File Offset: 0x00009AD6
		public static MethodSig CreateInstanceGeneric(uint genParamCount, TypeSig retType, TypeSig argType1, TypeSig argType2)
		{
			return new MethodSig(CallingConvention.Generic | CallingConvention.HasThis, genParamCount, retType, argType1, argType2);
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x0000B8E3 File Offset: 0x00009AE3
		public static MethodSig CreateInstanceGeneric(uint genParamCount, TypeSig retType, TypeSig argType1, TypeSig argType2, TypeSig argType3)
		{
			return new MethodSig(CallingConvention.Generic | CallingConvention.HasThis, genParamCount, retType, argType1, argType2, argType3);
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x0000B8F2 File Offset: 0x00009AF2
		public static MethodSig CreateInstanceGeneric(uint genParamCount, TypeSig retType, params TypeSig[] argTypes)
		{
			return new MethodSig(CallingConvention.Generic | CallingConvention.HasThis, genParamCount, retType, argTypes);
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x0000B8FE File Offset: 0x00009AFE
		public MethodSig()
		{
			this.parameters = new List<TypeSig>();
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x0000B911 File Offset: 0x00009B11
		public MethodSig(CallingConvention callingConvention)
		{
			this.callingConvention = callingConvention;
			this.parameters = new List<TypeSig>();
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x0000B92B File Offset: 0x00009B2B
		public MethodSig(CallingConvention callingConvention, uint genParamCount)
		{
			this.callingConvention = callingConvention;
			this.genParamCount = genParamCount;
			this.parameters = new List<TypeSig>();
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x0000B94C File Offset: 0x00009B4C
		public MethodSig(CallingConvention callingConvention, uint genParamCount, TypeSig retType)
		{
			this.callingConvention = callingConvention;
			this.genParamCount = genParamCount;
			this.retType = retType;
			this.parameters = new List<TypeSig>();
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x0000B974 File Offset: 0x00009B74
		public MethodSig(CallingConvention callingConvention, uint genParamCount, TypeSig retType, TypeSig argType1)
		{
			this.callingConvention = callingConvention;
			this.genParamCount = genParamCount;
			this.retType = retType;
			this.parameters = new List<TypeSig>
			{
				argType1
			};
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x0000B9A4 File Offset: 0x00009BA4
		public MethodSig(CallingConvention callingConvention, uint genParamCount, TypeSig retType, TypeSig argType1, TypeSig argType2)
		{
			this.callingConvention = callingConvention;
			this.genParamCount = genParamCount;
			this.retType = retType;
			this.parameters = new List<TypeSig>
			{
				argType1,
				argType2
			};
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x0000B9DC File Offset: 0x00009BDC
		public MethodSig(CallingConvention callingConvention, uint genParamCount, TypeSig retType, TypeSig argType1, TypeSig argType2, TypeSig argType3)
		{
			this.callingConvention = callingConvention;
			this.genParamCount = genParamCount;
			this.retType = retType;
			this.parameters = new List<TypeSig>
			{
				argType1,
				argType2,
				argType3
			};
		}

		// Token: 0x06000445 RID: 1093 RVA: 0x0000BA1C File Offset: 0x00009C1C
		public MethodSig(CallingConvention callingConvention, uint genParamCount, TypeSig retType, params TypeSig[] argTypes)
		{
			this.callingConvention = callingConvention;
			this.genParamCount = genParamCount;
			this.retType = retType;
			this.parameters = new List<TypeSig>(argTypes);
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x0000BA46 File Offset: 0x00009C46
		public MethodSig(CallingConvention callingConvention, uint genParamCount, TypeSig retType, IList<TypeSig> argTypes)
		{
			this.callingConvention = callingConvention;
			this.genParamCount = genParamCount;
			this.retType = retType;
			this.parameters = new List<TypeSig>(argTypes);
		}

		// Token: 0x06000447 RID: 1095 RVA: 0x0000BA70 File Offset: 0x00009C70
		public MethodSig(CallingConvention callingConvention, uint genParamCount, TypeSig retType, IList<TypeSig> argTypes, IList<TypeSig> paramsAfterSentinel)
		{
			this.callingConvention = callingConvention;
			this.genParamCount = genParamCount;
			this.retType = retType;
			this.parameters = new List<TypeSig>(argTypes);
			this.paramsAfterSentinel = ((paramsAfterSentinel == null) ? null : new List<TypeSig>(paramsAfterSentinel));
		}

		// Token: 0x06000448 RID: 1096 RVA: 0x0000BAAE File Offset: 0x00009CAE
		public MethodSig Clone()
		{
			return new MethodSig(this.callingConvention, this.genParamCount, this.retType, this.parameters, this.paramsAfterSentinel);
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x0000BAD3 File Offset: 0x00009CD3
		public override string ToString()
		{
			return FullNameFactory.MethodBaseSigFullName(this, null);
		}

		// Token: 0x040001B5 RID: 437
		private uint origToken;
	}
}
