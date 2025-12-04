using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000047 RID: 71
	internal abstract class ValueQuery : Query
	{
		// Token: 0x060001D5 RID: 469 RVA: 0x00071410 File Offset: 0x00070010
		public ValueQuery()
		{
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x00075299 File Offset: 0x00073E99
		protected ValueQuery(ValueQuery other) : base(other)
		{
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x00070D8A File Offset: 0x0006F98A
		public sealed override void Reset()
		{
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060001D8 RID: 472 RVA: 0x000752A2 File Offset: 0x00073EA2
		public sealed override XPathNavigator Current
		{
			get
			{
				throw XPathException.Create(SR.Xp_NodeSetExpected);
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060001D9 RID: 473 RVA: 0x000752A2 File Offset: 0x00073EA2
		public sealed override int CurrentPosition
		{
			get
			{
				throw XPathException.Create(SR.Xp_NodeSetExpected);
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060001DA RID: 474 RVA: 0x000752A2 File Offset: 0x00073EA2
		public sealed override int Count
		{
			get
			{
				throw XPathException.Create(SR.Xp_NodeSetExpected);
			}
		}

		// Token: 0x060001DB RID: 475 RVA: 0x000752A2 File Offset: 0x00073EA2
		public sealed override XPathNavigator Advance()
		{
			throw XPathException.Create(SR.Xp_NodeSetExpected);
		}
	}
}
