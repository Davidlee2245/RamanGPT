using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text
{
	// Token: 0x02000034 RID: 52
	internal static class ContentTypeExtensions
	{
		// Token: 0x06000197 RID: 407 RVA: 0x0000D1F4 File Offset: 0x0000B3F4
		public static bool IsOfAnyType(this IContentType contentType, IEnumerable<string> contentTypes)
		{
			foreach (string ct in contentTypes)
			{
				if (contentType.IsOfType(ct))
				{
					return true;
				}
			}
			return false;
		}
	}
}
