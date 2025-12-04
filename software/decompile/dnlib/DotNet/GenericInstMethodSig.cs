using System;
using System.Collections.Generic;

namespace dnlib.DotNet
{
	// Token: 0x0200005F RID: 95
	public sealed class GenericInstMethodSig : CallingConventionSig
	{
		// Token: 0x1700015F RID: 351
		// (get) Token: 0x06000469 RID: 1129 RVA: 0x0000BE21 File Offset: 0x0000A021
		public IList<TypeSig> GenericArguments
		{
			get
			{
				return this.genericArgs;
			}
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x0000BE29 File Offset: 0x0000A029
		public GenericInstMethodSig()
		{
			this.callingConvention = CallingConvention.GenericInst;
			this.genericArgs = new List<TypeSig>();
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x0000BE44 File Offset: 0x0000A044
		internal GenericInstMethodSig(CallingConvention callingConvention, uint size)
		{
			this.callingConvention = callingConvention;
			this.genericArgs = new List<TypeSig>((int)size);
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x0000BE5F File Offset: 0x0000A05F
		public GenericInstMethodSig(TypeSig arg1)
		{
			this.callingConvention = CallingConvention.GenericInst;
			this.genericArgs = new List<TypeSig>
			{
				arg1
			};
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x0000BE81 File Offset: 0x0000A081
		public GenericInstMethodSig(TypeSig arg1, TypeSig arg2)
		{
			this.callingConvention = CallingConvention.GenericInst;
			this.genericArgs = new List<TypeSig>
			{
				arg1,
				arg2
			};
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x0000BEAA File Offset: 0x0000A0AA
		public GenericInstMethodSig(TypeSig arg1, TypeSig arg2, TypeSig arg3)
		{
			this.callingConvention = CallingConvention.GenericInst;
			this.genericArgs = new List<TypeSig>
			{
				arg1,
				arg2,
				arg3
			};
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x0000BEDA File Offset: 0x0000A0DA
		public GenericInstMethodSig(params TypeSig[] args)
		{
			this.callingConvention = CallingConvention.GenericInst;
			this.genericArgs = new List<TypeSig>(args);
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x0000BEF6 File Offset: 0x0000A0F6
		public GenericInstMethodSig(IList<TypeSig> args)
		{
			this.callingConvention = CallingConvention.GenericInst;
			this.genericArgs = new List<TypeSig>(args);
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x0000BF12 File Offset: 0x0000A112
		public GenericInstMethodSig Clone()
		{
			return new GenericInstMethodSig(this.genericArgs);
		}

		// Token: 0x040001B7 RID: 439
		private readonly IList<TypeSig> genericArgs;
	}
}
