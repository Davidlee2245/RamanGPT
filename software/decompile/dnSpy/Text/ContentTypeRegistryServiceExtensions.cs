using System;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text
{
	// Token: 0x02000036 RID: 54
	internal static class ContentTypeRegistryServiceExtensions
	{
		// Token: 0x060001A3 RID: 419 RVA: 0x0000D67A File Offset: 0x0000B87A
		public static IContentType GetContentType(this IContentTypeRegistryService contentTypeRegistryService, IContentType contentType, string contentTypeString)
		{
			if (contentType != null)
			{
				return contentType;
			}
			if (contentTypeString != null)
			{
				return contentTypeRegistryService.GetContentType(contentTypeString);
			}
			return null;
		}
	}
}
