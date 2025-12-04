using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x020005F6 RID: 1526
	[Export(typeof(IBracePairServiceProvider))]
	internal sealed class BracePairServiceProvider : IBracePairServiceProvider
	{
		// Token: 0x06002F07 RID: 12039 RVA: 0x000BE559 File Offset: 0x000BC759
		[ImportingConstructor]
		private BracePairServiceProvider()
		{
		}

		// Token: 0x06002F08 RID: 12040 RVA: 0x000BE564 File Offset: 0x000BC764
		public IBracePairService GetBracePairService(ITextView textView)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			return textView.Properties.GetOrCreateSingletonProperty<BracePairService>(typeof(BracePairService), () => new BracePairService(textView));
		}
	}
}
