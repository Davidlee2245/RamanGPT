using System;
using Microsoft.VisualStudio.Text.Formatting;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Formatting
{
	// Token: 0x020000AA RID: 170
	internal interface ITextParagraphPropertiesFactoryServiceSelector
	{
		// Token: 0x06000652 RID: 1618
		ITextParagraphPropertiesFactoryService Select(IContentType contentType);
	}
}
