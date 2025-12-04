using System;
using System.Collections.Generic;
using dnlib.DotNet.Emit;

namespace dnlib.DotNet.Pdb
{
	// Token: 0x020001D8 RID: 472
	public sealed class PdbTupleElementNames
	{
		// Token: 0x170007B1 RID: 1969
		// (get) Token: 0x060018C0 RID: 6336 RVA: 0x0004DB58 File Offset: 0x0004BD58
		// (set) Token: 0x060018C1 RID: 6337 RVA: 0x0004DB82 File Offset: 0x0004BD82
		public string Name
		{
			get
			{
				string text = this.name;
				if (text != null)
				{
					return text;
				}
				Local local = this.local;
				if (local == null)
				{
					return null;
				}
				return local.Name;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x170007B2 RID: 1970
		// (get) Token: 0x060018C2 RID: 6338 RVA: 0x0004DB8B File Offset: 0x0004BD8B
		// (set) Token: 0x060018C3 RID: 6339 RVA: 0x0004DB93 File Offset: 0x0004BD93
		public Local Local
		{
			get
			{
				return this.local;
			}
			set
			{
				this.local = value;
			}
		}

		// Token: 0x170007B3 RID: 1971
		// (get) Token: 0x060018C4 RID: 6340 RVA: 0x0004DB9C File Offset: 0x0004BD9C
		public bool IsConstant
		{
			get
			{
				return this.local == null;
			}
		}

		// Token: 0x170007B4 RID: 1972
		// (get) Token: 0x060018C5 RID: 6341 RVA: 0x0004DBA7 File Offset: 0x0004BDA7
		public bool IsVariable
		{
			get
			{
				return this.local != null;
			}
		}

		// Token: 0x170007B5 RID: 1973
		// (get) Token: 0x060018C6 RID: 6342 RVA: 0x0004DBB5 File Offset: 0x0004BDB5
		// (set) Token: 0x060018C7 RID: 6343 RVA: 0x0004DBBD File Offset: 0x0004BDBD
		public Instruction ScopeStart
		{
			get
			{
				return this.scopeStart;
			}
			set
			{
				this.scopeStart = value;
			}
		}

		// Token: 0x170007B6 RID: 1974
		// (get) Token: 0x060018C8 RID: 6344 RVA: 0x0004DBC6 File Offset: 0x0004BDC6
		// (set) Token: 0x060018C9 RID: 6345 RVA: 0x0004DBCE File Offset: 0x0004BDCE
		public Instruction ScopeEnd
		{
			get
			{
				return this.scopeEnd;
			}
			set
			{
				this.scopeEnd = value;
			}
		}

		// Token: 0x170007B7 RID: 1975
		// (get) Token: 0x060018CA RID: 6346 RVA: 0x0004DBD7 File Offset: 0x0004BDD7
		public IList<string> TupleElementNames
		{
			get
			{
				return this.tupleElementNames;
			}
		}

		// Token: 0x060018CB RID: 6347 RVA: 0x0004DBDF File Offset: 0x0004BDDF
		public PdbTupleElementNames()
		{
			this.tupleElementNames = new List<string>();
		}

		// Token: 0x060018CC RID: 6348 RVA: 0x0004DBF2 File Offset: 0x0004BDF2
		public PdbTupleElementNames(int capacity)
		{
			this.tupleElementNames = new List<string>(capacity);
		}

		// Token: 0x040008E1 RID: 2273
		private readonly IList<string> tupleElementNames;

		// Token: 0x040008E2 RID: 2274
		private string name;

		// Token: 0x040008E3 RID: 2275
		private Local local;

		// Token: 0x040008E4 RID: 2276
		private Instruction scopeStart;

		// Token: 0x040008E5 RID: 2277
		private Instruction scopeEnd;
	}
}
