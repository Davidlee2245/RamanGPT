using System;
using MS.Internal.Xml.XPath;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x0200049F RID: 1183
	internal sealed class TheQuery
	{
		// Token: 0x17000D29 RID: 3369
		// (get) Token: 0x06003042 RID: 12354 RVA: 0x001676FF File Offset: 0x001662FF
		internal CompiledXpathExpr CompiledQuery
		{
			get
			{
				return this._CompiledQuery;
			}
		}

		// Token: 0x06003043 RID: 12355 RVA: 0x00167707 File Offset: 0x00166307
		internal TheQuery(CompiledXpathExpr compiledQuery, InputScopeManager manager)
		{
			this._CompiledQuery = compiledQuery;
			this._ScopeManager = manager.Clone();
		}

		// Token: 0x04001AC6 RID: 6854
		internal InputScopeManager _ScopeManager;

		// Token: 0x04001AC7 RID: 6855
		private readonly CompiledXpathExpr _CompiledQuery;
	}
}
