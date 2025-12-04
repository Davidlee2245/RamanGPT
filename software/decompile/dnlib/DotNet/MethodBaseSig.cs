using System;
using System.Collections.Generic;

namespace dnlib.DotNet
{
	// Token: 0x0200005B RID: 91
	public abstract class MethodBaseSig : CallingConventionSig
	{
		// Token: 0x17000158 RID: 344
		// (get) Token: 0x0600041E RID: 1054 RVA: 0x0000B7A4 File Offset: 0x000099A4
		// (set) Token: 0x0600041F RID: 1055 RVA: 0x0000B7AC File Offset: 0x000099AC
		public CallingConvention CallingConvention
		{
			get
			{
				return this.callingConvention;
			}
			set
			{
				this.callingConvention = value;
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x06000420 RID: 1056 RVA: 0x0000B7B5 File Offset: 0x000099B5
		// (set) Token: 0x06000421 RID: 1057 RVA: 0x0000B7BD File Offset: 0x000099BD
		public TypeSig RetType
		{
			get
			{
				return this.retType;
			}
			set
			{
				this.retType = value;
			}
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x06000422 RID: 1058 RVA: 0x0000B7C6 File Offset: 0x000099C6
		public IList<TypeSig> Params
		{
			get
			{
				return this.parameters;
			}
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x06000423 RID: 1059 RVA: 0x0000B7CE File Offset: 0x000099CE
		// (set) Token: 0x06000424 RID: 1060 RVA: 0x0000B7D6 File Offset: 0x000099D6
		public uint GenParamCount
		{
			get
			{
				return this.genParamCount;
			}
			set
			{
				this.genParamCount = value;
			}
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x06000425 RID: 1061 RVA: 0x0000B7DF File Offset: 0x000099DF
		// (set) Token: 0x06000426 RID: 1062 RVA: 0x0000B7E7 File Offset: 0x000099E7
		public IList<TypeSig> ParamsAfterSentinel
		{
			get
			{
				return this.paramsAfterSentinel;
			}
			set
			{
				this.paramsAfterSentinel = value;
			}
		}

		// Token: 0x040001B1 RID: 433
		protected TypeSig retType;

		// Token: 0x040001B2 RID: 434
		protected IList<TypeSig> parameters;

		// Token: 0x040001B3 RID: 435
		protected uint genParamCount;

		// Token: 0x040001B4 RID: 436
		protected IList<TypeSig> paramsAfterSentinel;
	}
}
