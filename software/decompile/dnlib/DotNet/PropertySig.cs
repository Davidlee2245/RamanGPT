using System;
using System.Collections.Generic;

namespace dnlib.DotNet
{
	// Token: 0x0200005D RID: 93
	public sealed class PropertySig : MethodBaseSig
	{
		// Token: 0x0600044A RID: 1098 RVA: 0x0000BADC File Offset: 0x00009CDC
		public static PropertySig CreateStatic(TypeSig retType)
		{
			return new PropertySig(false, retType);
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x0000BAE5 File Offset: 0x00009CE5
		public static PropertySig CreateStatic(TypeSig retType, TypeSig argType1)
		{
			return new PropertySig(false, retType, argType1);
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x0000BAEF File Offset: 0x00009CEF
		public static PropertySig CreateStatic(TypeSig retType, TypeSig argType1, TypeSig argType2)
		{
			return new PropertySig(false, retType, argType1, argType2);
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x0000BAFA File Offset: 0x00009CFA
		public static PropertySig CreateStatic(TypeSig retType, TypeSig argType1, TypeSig argType2, TypeSig argType3)
		{
			return new PropertySig(false, retType, argType1, argType2, argType3);
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x0000BB06 File Offset: 0x00009D06
		public static PropertySig CreateStatic(TypeSig retType, params TypeSig[] argTypes)
		{
			return new PropertySig(false, retType, argTypes);
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x0000BB10 File Offset: 0x00009D10
		public static PropertySig CreateInstance(TypeSig retType)
		{
			return new PropertySig(true, retType);
		}

		// Token: 0x06000450 RID: 1104 RVA: 0x0000BB19 File Offset: 0x00009D19
		public static PropertySig CreateInstance(TypeSig retType, TypeSig argType1)
		{
			return new PropertySig(true, retType, argType1);
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x0000BB23 File Offset: 0x00009D23
		public static PropertySig CreateInstance(TypeSig retType, TypeSig argType1, TypeSig argType2)
		{
			return new PropertySig(true, retType, argType1, argType2);
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x0000BB2E File Offset: 0x00009D2E
		public static PropertySig CreateInstance(TypeSig retType, TypeSig argType1, TypeSig argType2, TypeSig argType3)
		{
			return new PropertySig(true, retType, argType1, argType2, argType3);
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x0000BB3A File Offset: 0x00009D3A
		public static PropertySig CreateInstance(TypeSig retType, params TypeSig[] argTypes)
		{
			return new PropertySig(true, retType, argTypes);
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x0000BB44 File Offset: 0x00009D44
		public PropertySig()
		{
			this.callingConvention = CallingConvention.Property;
			this.parameters = new List<TypeSig>();
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x0000BB5E File Offset: 0x00009D5E
		internal PropertySig(CallingConvention callingConvention)
		{
			this.callingConvention = callingConvention;
			this.parameters = new List<TypeSig>();
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x0000BB78 File Offset: 0x00009D78
		public PropertySig(bool hasThis)
		{
			this.callingConvention = (CallingConvention.Property | (hasThis ? CallingConvention.HasThis : CallingConvention.Default));
			this.parameters = new List<TypeSig>();
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x0000BB9B File Offset: 0x00009D9B
		public PropertySig(bool hasThis, TypeSig retType)
		{
			this.callingConvention = (CallingConvention.Property | (hasThis ? CallingConvention.HasThis : CallingConvention.Default));
			this.retType = retType;
			this.parameters = new List<TypeSig>();
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x0000BBC5 File Offset: 0x00009DC5
		public PropertySig(bool hasThis, TypeSig retType, TypeSig argType1)
		{
			this.callingConvention = (CallingConvention.Property | (hasThis ? CallingConvention.HasThis : CallingConvention.Default));
			this.retType = retType;
			this.parameters = new List<TypeSig>
			{
				argType1
			};
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x0000BBF6 File Offset: 0x00009DF6
		public PropertySig(bool hasThis, TypeSig retType, TypeSig argType1, TypeSig argType2)
		{
			this.callingConvention = (CallingConvention.Property | (hasThis ? CallingConvention.HasThis : CallingConvention.Default));
			this.retType = retType;
			this.parameters = new List<TypeSig>
			{
				argType1,
				argType2
			};
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x0000BC30 File Offset: 0x00009E30
		public PropertySig(bool hasThis, TypeSig retType, TypeSig argType1, TypeSig argType2, TypeSig argType3)
		{
			this.callingConvention = (CallingConvention.Property | (hasThis ? CallingConvention.HasThis : CallingConvention.Default));
			this.retType = retType;
			this.parameters = new List<TypeSig>
			{
				argType1,
				argType2,
				argType3
			};
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x0000BC7C File Offset: 0x00009E7C
		public PropertySig(bool hasThis, TypeSig retType, params TypeSig[] argTypes)
		{
			this.callingConvention = (CallingConvention.Property | (hasThis ? CallingConvention.HasThis : CallingConvention.Default));
			this.retType = retType;
			this.parameters = new List<TypeSig>(argTypes);
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x0000BCA7 File Offset: 0x00009EA7
		internal PropertySig(CallingConvention callingConvention, uint genParamCount, TypeSig retType, IList<TypeSig> argTypes, IList<TypeSig> paramsAfterSentinel)
		{
			this.callingConvention = callingConvention;
			this.genParamCount = genParamCount;
			this.retType = retType;
			this.parameters = new List<TypeSig>(argTypes);
			this.paramsAfterSentinel = ((paramsAfterSentinel == null) ? null : new List<TypeSig>(paramsAfterSentinel));
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x0000BCE5 File Offset: 0x00009EE5
		public PropertySig Clone()
		{
			return new PropertySig(this.callingConvention, this.genParamCount, this.retType, this.parameters, this.paramsAfterSentinel);
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x0000BD0A File Offset: 0x00009F0A
		public override string ToString()
		{
			return FullNameFactory.MethodBaseSigFullName(this, null);
		}
	}
}
