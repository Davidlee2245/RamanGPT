using System;
using Microsoft.VisualStudio.Text.Tagging;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x020005EF RID: 1519
	internal sealed class BracePairTag : IBracePairTag, ITextMarkerTag, ITag
	{
		// Token: 0x06002EEF RID: 12015 RVA: 0x000BDF33 File Offset: 0x000BC133
		private BracePairTag()
		{
		}

		// Token: 0x17000CD4 RID: 3284
		// (get) Token: 0x06002EF0 RID: 12016 RVA: 0x000BDF3B File Offset: 0x000BC13B
		public string Type
		{
			get
			{
				return "brace matching";
			}
		}

		// Token: 0x040011F7 RID: 4599
		public static readonly BracePairTag Instance = new BracePairTag();
	}
}
