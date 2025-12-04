using System;
using System.Globalization;

namespace MS.Internal
{
	// Token: 0x0200002C RID: 44
	internal static class ResourceIDHelper
	{
		// Token: 0x060002D7 RID: 727 RVA: 0x0002DEAC File Offset: 0x0002C4AC
		internal static string GetResourceIDFromRelativePath(string relPath)
		{
			Uri baseUri = new Uri("http://foo/");
			Uri sourceUri = new Uri(baseUri, relPath.Replace("#", "%23"));
			return ResourceIDHelper.GetResourceIDFromUri(baseUri, sourceUri);
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x0002DEE0 File Offset: 0x0002C4E0
		private static string GetResourceIDFromUri(Uri baseUri, Uri sourceUri)
		{
			string result = string.Empty;
			if (!baseUri.IsAbsoluteUri || !sourceUri.IsAbsoluteUri)
			{
				return result;
			}
			if (baseUri.Scheme == sourceUri.Scheme && baseUri.Host == sourceUri.Host)
			{
				string text = baseUri.GetComponents(UriComponents.Path, UriFormat.UriEscaped);
				string text2 = sourceUri.GetComponents(UriComponents.Path, UriFormat.UriEscaped);
				text = text.ToLower(CultureInfo.InvariantCulture);
				text2 = text2.ToLower(CultureInfo.InvariantCulture);
				if (text2.StartsWith(text, StringComparison.OrdinalIgnoreCase))
				{
					result = text2.Substring(text.Length);
				}
			}
			return result;
		}
	}
}
