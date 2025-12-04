using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;

namespace dnSpy.Search
{
	// Token: 0x02000217 RID: 535
	[ExportMenuItem(Header = "res:OpenInNewTabCommand", InputGestureText = "res:OpenInNewTabKey4", Group = "0,249A0912-68BE-4468-931A-055726958EA4", Order = 10.0)]
	internal sealed class OpenReferenceNewTabCtxMenuCommand : OpenReferenceCtxMenuCommandBase
	{
		// Token: 0x060011AB RID: 4523 RVA: 0x0004E1A6 File Offset: 0x0004C3A6
		[ImportingConstructor]
		private OpenReferenceNewTabCtxMenuCommand(Lazy<ISearchService> searchService) : base(searchService, true)
		{
		}
	}
}
