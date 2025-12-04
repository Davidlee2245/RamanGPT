using System;
using System.Collections.Generic;

namespace dnlib.DotNet
{
	// Token: 0x0200005E RID: 94
	public sealed class LocalSig : CallingConventionSig
	{
		// Token: 0x1700015E RID: 350
		// (get) Token: 0x0600045F RID: 1119 RVA: 0x0000BD13 File Offset: 0x00009F13
		public IList<TypeSig> Locals
		{
			get
			{
				return this.locals;
			}
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x0000BD1B File Offset: 0x00009F1B
		public LocalSig()
		{
			this.callingConvention = CallingConvention.LocalSig;
			this.locals = new List<TypeSig>();
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x0000BD35 File Offset: 0x00009F35
		internal LocalSig(CallingConvention callingConvention, uint count)
		{
			this.callingConvention = callingConvention;
			this.locals = new List<TypeSig>((int)count);
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x0000BD50 File Offset: 0x00009F50
		public LocalSig(TypeSig local1)
		{
			this.callingConvention = CallingConvention.LocalSig;
			this.locals = new List<TypeSig>
			{
				local1
			};
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x0000BD71 File Offset: 0x00009F71
		public LocalSig(TypeSig local1, TypeSig local2)
		{
			this.callingConvention = CallingConvention.LocalSig;
			this.locals = new List<TypeSig>
			{
				local1,
				local2
			};
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x0000BD99 File Offset: 0x00009F99
		public LocalSig(TypeSig local1, TypeSig local2, TypeSig local3)
		{
			this.callingConvention = CallingConvention.LocalSig;
			this.locals = new List<TypeSig>
			{
				local1,
				local2,
				local3
			};
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x0000BDC8 File Offset: 0x00009FC8
		public LocalSig(params TypeSig[] locals)
		{
			this.callingConvention = CallingConvention.LocalSig;
			this.locals = new List<TypeSig>(locals);
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x0000BDE3 File Offset: 0x00009FE3
		public LocalSig(IList<TypeSig> locals)
		{
			this.callingConvention = CallingConvention.LocalSig;
			this.locals = new List<TypeSig>(locals);
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x0000BDFE File Offset: 0x00009FFE
		internal LocalSig(IList<TypeSig> locals, bool dummy)
		{
			this.callingConvention = CallingConvention.LocalSig;
			this.locals = locals;
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x0000BE14 File Offset: 0x0000A014
		public LocalSig Clone()
		{
			return new LocalSig(this.locals);
		}

		// Token: 0x040001B6 RID: 438
		private readonly IList<TypeSig> locals;
	}
}
