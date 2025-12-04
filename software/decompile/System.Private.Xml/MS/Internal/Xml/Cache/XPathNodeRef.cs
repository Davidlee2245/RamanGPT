using System;

namespace MS.Internal.Xml.Cache
{
	// Token: 0x02000064 RID: 100
	internal struct XPathNodeRef
	{
		// Token: 0x06000310 RID: 784 RVA: 0x00079AD3 File Offset: 0x000786D3
		public XPathNodeRef(XPathNode[] page, int idx)
		{
			this._page = page;
			this._idx = idx;
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000311 RID: 785 RVA: 0x00079AE3 File Offset: 0x000786E3
		public XPathNode[] Page
		{
			get
			{
				return this._page;
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000312 RID: 786 RVA: 0x00079AEB File Offset: 0x000786EB
		public int Index
		{
			get
			{
				return this._idx;
			}
		}

		// Token: 0x06000313 RID: 787 RVA: 0x00079AF3 File Offset: 0x000786F3
		public override int GetHashCode()
		{
			return XPathNodeHelper.GetLocation(this._page, this._idx);
		}

		// Token: 0x0400015D RID: 349
		private readonly XPathNode[] _page;

		// Token: 0x0400015E RID: 350
		private readonly int _idx;
	}
}
