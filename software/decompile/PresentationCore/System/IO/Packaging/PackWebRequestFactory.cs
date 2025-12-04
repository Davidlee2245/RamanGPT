using System;
using System.Net;
using MS.Internal;
using MS.Internal.IO.Packaging;
using MS.Internal.PresentationCore;

namespace System.IO.Packaging
{
	// Token: 0x0200010B RID: 267
	public sealed class PackWebRequestFactory : IWebRequestCreate
	{
		// Token: 0x06000D88 RID: 3464 RVA: 0x000A4630 File Offset: 0x000A2C30
		WebRequest IWebRequestCreate.Create(Uri uri)
		{
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			if (!uri.IsAbsoluteUri)
			{
				throw new ArgumentException(SR.Get("UriMustBeAbsolute"), "uri");
			}
			if (string.Compare(uri.Scheme, PackUriHelper.UriSchemePack, StringComparison.Ordinal) != 0)
			{
				throw new ArgumentException(SR.Get("UriSchemeMismatch", new object[]
				{
					PackUriHelper.UriSchemePack
				}), "uri");
			}
			Uri packageUri = PackUriHelper.GetPackageUri(uri);
			Uri partUri = PackUriHelper.GetPartUri(uri);
			if (partUri != null)
			{
				bool cachedPackageIsThreadSafe;
				Package package = PreloadedPackages.GetPackage(packageUri, out cachedPackageIsThreadSafe);
				bool respectCachePolicy = false;
				if (package == null)
				{
					cachedPackageIsThreadSafe = false;
					respectCachePolicy = true;
					package = PackageStore.GetPackage(packageUri);
				}
				if (package != null)
				{
					return new PackWebRequest(uri, packageUri, partUri, package, respectCachePolicy, cachedPackageIsThreadSafe);
				}
			}
			return new PackWebRequest(uri, packageUri, partUri);
		}

		// Token: 0x06000D89 RID: 3465 RVA: 0x000A46EE File Offset: 0x000A2CEE
		[FriendAccessAllowed]
		internal static WebRequest CreateWebRequest(Uri uri)
		{
			if (string.Compare(uri.Scheme, PackUriHelper.UriSchemePack, StringComparison.Ordinal) == 0)
			{
				return ((IWebRequestCreate)PackWebRequestFactory._factorySingleton).Create(uri);
			}
			return WpfWebRequestHelper.CreateRequest(uri);
		}

		// Token: 0x040007D8 RID: 2008
		private static PackWebRequestFactory _factorySingleton = new PackWebRequestFactory();
	}
}
