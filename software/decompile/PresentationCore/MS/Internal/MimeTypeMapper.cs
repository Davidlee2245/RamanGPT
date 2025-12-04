using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using MS.Internal.PresentationCore;
using MS.Win32.Compile;

namespace MS.Internal
{
	// Token: 0x020000BD RID: 189
	[FriendAccessAllowed]
	internal static class MimeTypeMapper
	{
		// Token: 0x060003D7 RID: 983 RVA: 0x0008ECF4 File Offset: 0x0008D2F4
		internal static ContentType GetMimeTypeFromUri(Uri uriSource)
		{
			ContentType contentType = ContentType.Empty;
			if (uriSource != null)
			{
				Uri uri = uriSource;
				if (!uri.IsAbsoluteUri)
				{
					uri = new Uri("http://foo/bar/");
					uri = new Uri(uri, uriSource);
				}
				string fileExtension = MimeTypeMapper.GetFileExtension(uri);
				object syncRoot = ((ICollection)MimeTypeMapper._fileExtensionToMimeType).SyncRoot;
				lock (syncRoot)
				{
					if (MimeTypeMapper._fileExtensionToMimeType.Count == 0)
					{
						MimeTypeMapper._fileExtensionToMimeType.Add("xaml", MimeTypeMapper.XamlMime);
						MimeTypeMapper._fileExtensionToMimeType.Add("baml", MimeTypeMapper.BamlMime);
						MimeTypeMapper._fileExtensionToMimeType.Add("jpg", MimeTypeMapper.JpgMime);
						MimeTypeMapper._fileExtensionToMimeType.Add("xbap", MimeTypeMapper.XbapMime);
					}
					if (!MimeTypeMapper._fileExtensionToMimeType.TryGetValue(fileExtension, out contentType))
					{
						contentType = MimeTypeMapper.GetMimeTypeFromUrlMon(uriSource);
						if (contentType != ContentType.Empty)
						{
							MimeTypeMapper._fileExtensionToMimeType.Add(fileExtension, contentType);
						}
					}
				}
			}
			return contentType;
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x0008EDF4 File Offset: 0x0008D3F4
		private static ContentType GetMimeTypeFromUrlMon(Uri uriSource)
		{
			ContentType result = ContentType.Empty;
			string text;
			if (uriSource != null && UnsafeNativeMethods.FindMimeFromData(null, BindUriHelper.UriToString(uriSource), IntPtr.Zero, 0, null, 0, out text, 0) == 0 && text != null)
			{
				result = new ContentType(text);
			}
			return result;
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x0008EE34 File Offset: 0x0008D434
		private static string GetDocument(Uri uri)
		{
			string result;
			if (uri.IsFile)
			{
				result = uri.LocalPath;
			}
			else
			{
				result = uri.GetLeftPart(UriPartial.Path);
			}
			return result;
		}

		// Token: 0x060003DA RID: 986 RVA: 0x0008EE5C File Offset: 0x0008D45C
		internal static string GetFileExtension(Uri uri)
		{
			string extension = Path.GetExtension(MimeTypeMapper.GetDocument(uri));
			string result = string.Empty;
			if (!string.IsNullOrEmpty(extension))
			{
				result = extension.Substring(1).ToLower(CultureInfo.InvariantCulture);
			}
			return result;
		}

		// Token: 0x060003DB RID: 987 RVA: 0x0008EE96 File Offset: 0x0008D496
		internal static bool IsHTMLMime(ContentType contentType)
		{
			return MimeTypeMapper.HtmlMime.AreTypeAndSubTypeEqual(contentType) || MimeTypeMapper.HtmMime.AreTypeAndSubTypeEqual(contentType);
		}

		// Token: 0x04000495 RID: 1173
		private static readonly Dictionary<string, ContentType> _fileExtensionToMimeType = new Dictionary<string, ContentType>(4);

		// Token: 0x04000496 RID: 1174
		internal static readonly ContentType OctetMime = new ContentType("application/octet-stream");

		// Token: 0x04000497 RID: 1175
		internal static readonly ContentType TextPlainMime = new ContentType("text/plain");

		// Token: 0x04000498 RID: 1176
		internal const string XamlExtension = "xaml";

		// Token: 0x04000499 RID: 1177
		internal const string BamlExtension = "baml";

		// Token: 0x0400049A RID: 1178
		internal const string XbapExtension = "xbap";

		// Token: 0x0400049B RID: 1179
		internal const string JpgExtension = "jpg";

		// Token: 0x0400049C RID: 1180
		internal static readonly ContentType XamlMime = new ContentType("application/xaml+xml");

		// Token: 0x0400049D RID: 1181
		internal static readonly ContentType BamlMime = new ContentType("application/baml+xml");

		// Token: 0x0400049E RID: 1182
		internal static readonly ContentType JpgMime = new ContentType("image/jpg");

		// Token: 0x0400049F RID: 1183
		internal static readonly ContentType IconMime = new ContentType("image/x-icon");

		// Token: 0x040004A0 RID: 1184
		internal static readonly ContentType FixedDocumentSequenceMime = new ContentType("application/vnd.ms-package.xps-fixeddocumentsequence+xml");

		// Token: 0x040004A1 RID: 1185
		internal static readonly ContentType FixedDocumentMime = new ContentType("application/vnd.ms-package.xps-fixeddocument+xml");

		// Token: 0x040004A2 RID: 1186
		internal static readonly ContentType FixedPageMime = new ContentType("application/vnd.ms-package.xps-fixedpage+xml");

		// Token: 0x040004A3 RID: 1187
		internal static readonly ContentType ResourceDictionaryMime = new ContentType("application/vnd.ms-package.xps-resourcedictionary+xml");

		// Token: 0x040004A4 RID: 1188
		internal static readonly ContentType HtmlMime = new ContentType("text/html");

		// Token: 0x040004A5 RID: 1189
		internal static readonly ContentType HtmMime = new ContentType("text/htm");

		// Token: 0x040004A6 RID: 1190
		internal static readonly ContentType XbapMime = new ContentType("application/x-ms-xbap");
	}
}
