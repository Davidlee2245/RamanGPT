using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;

namespace dnSpy.Search
{
	// Token: 0x02000216 RID: 534
	[ExportMenuItem(Header = "res:GoToReferenceCommand", InputGestureText = "res:GoToReferenceKey", Group = "0,249A0912-68BE-4468-931A-055726958EA4", Order = 0.0)]
	internal sealed class OpenReferenceCtxMenuCommand : OpenReferenceCtxMenuCommandBase
	{
		// Token: 0x060011AA RID: 4522 RVA: 0x0004E19C File Offset: 0x0004C39C
		[ImportingConstructor]
		private OpenReferenceCtxMenuCommand(Lazy<ISearchService> searchService) : base(searchService, false)
		{
		}
	}
}
