using System;

namespace dnlib.DotNet
{
	// Token: 0x02000094 RID: 148
	public readonly struct GenericParamContext
	{
		// Token: 0x17000291 RID: 657
		// (get) Token: 0x060007BD RID: 1981 RVA: 0x000158F3 File Offset: 0x00013AF3
		public bool IsEmpty
		{
			get
			{
				return this.Type == null && this.Method == null;
			}
		}

		// Token: 0x060007BE RID: 1982 RVA: 0x00015908 File Offset: 0x00013B08
		public static GenericParamContext Create(MethodDef method)
		{
			if (method == null)
			{
				return default(GenericParamContext);
			}
			return new GenericParamContext(method.DeclaringType, method);
		}

		// Token: 0x060007BF RID: 1983 RVA: 0x0001592E File Offset: 0x00013B2E
		public static GenericParamContext Create(TypeDef type)
		{
			return new GenericParamContext(type);
		}

		// Token: 0x060007C0 RID: 1984 RVA: 0x00015936 File Offset: 0x00013B36
		public GenericParamContext(TypeDef type)
		{
			this.Type = type;
			this.Method = null;
		}

		// Token: 0x060007C1 RID: 1985 RVA: 0x00015946 File Offset: 0x00013B46
		public GenericParamContext(MethodDef method)
		{
			this.Type = null;
			this.Method = method;
		}

		// Token: 0x060007C2 RID: 1986 RVA: 0x00015956 File Offset: 0x00013B56
		public GenericParamContext(TypeDef type, MethodDef method)
		{
			this.Type = type;
			this.Method = method;
		}

		// Token: 0x040002A3 RID: 675
		public readonly TypeDef Type;

		// Token: 0x040002A4 RID: 676
		public readonly MethodDef Method;
	}
}
