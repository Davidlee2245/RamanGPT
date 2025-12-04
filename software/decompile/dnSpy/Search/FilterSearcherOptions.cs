using System;
using System.Threading;
using System.Windows.Threading;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.Search;

namespace dnSpy.Search
{
	// Token: 0x02000223 RID: 547
	internal sealed class FilterSearcherOptions
	{
		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x060011FE RID: 4606 RVA: 0x00050963 File Offset: 0x0004EB63
		// (set) Token: 0x060011FF RID: 4607 RVA: 0x0005096B File Offset: 0x0004EB6B
		public Dispatcher Dispatcher { get; set; }

		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x06001200 RID: 4608 RVA: 0x00050974 File Offset: 0x0004EB74
		// (set) Token: 0x06001201 RID: 4609 RVA: 0x0005097C File Offset: 0x0004EB7C
		public IDocumentTreeView DocumentTreeView { get; set; }

		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x06001202 RID: 4610 RVA: 0x00050985 File Offset: 0x0004EB85
		// (set) Token: 0x06001203 RID: 4611 RVA: 0x0005098D File Offset: 0x0004EB8D
		public IDotNetImageService DotNetImageService { get; set; }

		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x06001204 RID: 4612 RVA: 0x00050996 File Offset: 0x0004EB96
		// (set) Token: 0x06001205 RID: 4613 RVA: 0x0005099E File Offset: 0x0004EB9E
		public IDocumentTreeNodeFilter Filter { get; set; }

		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x06001206 RID: 4614 RVA: 0x000509A7 File Offset: 0x0004EBA7
		// (set) Token: 0x06001207 RID: 4615 RVA: 0x000509AF File Offset: 0x0004EBAF
		public ISearchComparer SearchComparer { get; set; }

		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x06001208 RID: 4616 RVA: 0x000509B8 File Offset: 0x0004EBB8
		// (set) Token: 0x06001209 RID: 4617 RVA: 0x000509C0 File Offset: 0x0004EBC0
		public Action<SearchResult> OnMatch { get; set; }

		// Token: 0x17000433 RID: 1075
		// (get) Token: 0x0600120A RID: 4618 RVA: 0x000509C9 File Offset: 0x0004EBC9
		// (set) Token: 0x0600120B RID: 4619 RVA: 0x000509D1 File Offset: 0x0004EBD1
		public SearchResultContext Context { get; set; }

		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x0600120C RID: 4620 RVA: 0x000509DA File Offset: 0x0004EBDA
		// (set) Token: 0x0600120D RID: 4621 RVA: 0x000509E2 File Offset: 0x0004EBE2
		public CancellationToken CancellationToken { get; set; }

		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x0600120E RID: 4622 RVA: 0x000509EB File Offset: 0x0004EBEB
		// (set) Token: 0x0600120F RID: 4623 RVA: 0x000509F3 File Offset: 0x0004EBF3
		public bool SearchDecompiledData { get; set; }
	}
}
