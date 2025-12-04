using System;

namespace dnlib.DotNet.Pdb
{
	// Token: 0x020001D2 RID: 466
	public sealed class PdbStateMachineTypeNameCustomDebugInfo : PdbCustomDebugInfo
	{
		// Token: 0x1700079D RID: 1949
		// (get) Token: 0x0600189F RID: 6303 RVA: 0x0004D9C2 File Offset: 0x0004BBC2
		public override PdbCustomDebugInfoKind Kind
		{
			get
			{
				return PdbCustomDebugInfoKind.StateMachineTypeName;
			}
		}

		// Token: 0x1700079E RID: 1950
		// (get) Token: 0x060018A0 RID: 6304 RVA: 0x0004D9C5 File Offset: 0x0004BBC5
		public override Guid Guid
		{
			get
			{
				return Guid.Empty;
			}
		}

		// Token: 0x1700079F RID: 1951
		// (get) Token: 0x060018A1 RID: 6305 RVA: 0x0004D9CC File Offset: 0x0004BBCC
		// (set) Token: 0x060018A2 RID: 6306 RVA: 0x0004D9D4 File Offset: 0x0004BBD4
		public TypeDef Type { get; set; }

		// Token: 0x060018A3 RID: 6307 RVA: 0x0004D9DD File Offset: 0x0004BBDD
		public PdbStateMachineTypeNameCustomDebugInfo()
		{
		}

		// Token: 0x060018A4 RID: 6308 RVA: 0x0004D9E5 File Offset: 0x0004BBE5
		public PdbStateMachineTypeNameCustomDebugInfo(TypeDef type)
		{
			this.Type = type;
		}
	}
}
