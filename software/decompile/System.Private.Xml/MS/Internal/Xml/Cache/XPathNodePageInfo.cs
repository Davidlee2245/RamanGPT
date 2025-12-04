using System;

namespace MS.Internal.Xml.Cache
{
	// Token: 0x02000066 RID: 102
	internal sealed class XPathNodePageInfo
	{
		// Token: 0x06000327 RID: 807 RVA: 0x0007A23F File Offset: 0x00078E3F
		public XPathNodePageInfo(XPathNode[] pagePrev, int pageNum)
		{
			this._pagePrev = pagePrev;
			this._pageNum = pageNum;
			this._nodeCount = 1;
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000328 RID: 808 RVA: 0x0007A25C File Offset: 0x00078E5C
		public int PageNumber
		{
			get
			{
				return this._pageNum;
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000329 RID: 809 RVA: 0x0007A264 File Offset: 0x00078E64
		// (set) Token: 0x0600032A RID: 810 RVA: 0x0007A26C File Offset: 0x00078E6C
		public int NodeCount
		{
			get
			{
				return this._nodeCount;
			}
			set
			{
				this._nodeCount = value;
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x0600032B RID: 811 RVA: 0x0007A275 File Offset: 0x00078E75
		public XPathNode[] PreviousPage
		{
			get
			{
				return this._pagePrev;
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x0600032C RID: 812 RVA: 0x0007A27D File Offset: 0x00078E7D
		// (set) Token: 0x0600032D RID: 813 RVA: 0x0007A285 File Offset: 0x00078E85
		public XPathNode[] NextPage
		{
			get
			{
				return this._pageNext;
			}
			set
			{
				this._pageNext = value;
			}
		}

		// Token: 0x0400015F RID: 351
		private readonly int _pageNum;

		// Token: 0x04000160 RID: 352
		private int _nodeCount;

		// Token: 0x04000161 RID: 353
		private readonly XPathNode[] _pagePrev;

		// Token: 0x04000162 RID: 354
		private XPathNode[] _pageNext;
	}
}
