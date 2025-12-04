using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Hex.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Documents.Tabs.Hex
{
	// Token: 0x020005E5 RID: 1509
	[Export(typeof(HexReferenceHandler))]
	[Name("DefaultApplicationHandler")]
	internal sealed class HexReferenceHandlerImpl : HexReferenceHandler
	{
		// Token: 0x06002ECE RID: 11982 RVA: 0x000BD4B7 File Offset: 0x000BB6B7
		[ImportingConstructor]
		private HexReferenceHandlerImpl(IDocumentTabService documentTabService)
		{
			this.documentTabService = documentTabService;
		}

		// Token: 0x06002ECF RID: 11983 RVA: 0x000BD4C8 File Offset: 0x000BB6C8
		public override bool Handle(HexView hexView, object reference, IList<string> tags)
		{
			bool newTab = tags != null && tags.Contains(PredefinedHexReferenceHandlerTags.NewTab);
			this.documentTabService.FollowReference(reference, newTab, true, null);
			return true;
		}

		// Token: 0x040011EB RID: 4587
		private readonly IDocumentTabService documentTabService;
	}
}
