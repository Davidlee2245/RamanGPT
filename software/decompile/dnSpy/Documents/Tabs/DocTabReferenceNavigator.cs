using System;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Documents;
using dnSpy.Contracts.Documents.Tabs;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x02000583 RID: 1411
	[ExportReferenceNavigator(Order = double.PositiveInfinity)]
	internal sealed class DocTabReferenceNavigator : ReferenceNavigator
	{
		// Token: 0x06002C98 RID: 11416 RVA: 0x000B5DE9 File Offset: 0x000B3FE9
		[ImportingConstructor]
		private DocTabReferenceNavigator(IDocumentTabService documentTabService)
		{
			this.documentTabService = documentTabService;
		}

		// Token: 0x06002C99 RID: 11417 RVA: 0x000B5DF8 File Offset: 0x000B3FF8
		public override bool GoTo(object reference, ReadOnlyCollection<object> options)
		{
			bool newTab = options.Any((object a) => StringComparer.Ordinal.Equals("NewTab", a));
			this.documentTabService.FollowReference(reference, newTab, true, null);
			return true;
		}

		// Token: 0x04001125 RID: 4389
		private readonly IDocumentTabService documentTabService;
	}
}
