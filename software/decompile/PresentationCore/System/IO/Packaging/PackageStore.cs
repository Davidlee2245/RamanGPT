using System;
using System.Collections.Specialized;
using System.Windows.Navigation;
using MS.Internal.PresentationCore;

namespace System.IO.Packaging
{
	// Token: 0x02000398 RID: 920
	public static class PackageStore
	{
		// Token: 0x06002614 RID: 9748 RVA: 0x00109E5C File Offset: 0x0010845C
		public static Package GetPackage(Uri uri)
		{
			PackageStore.ValidatePackageUri(uri);
			object globalLock = PackageStore._globalLock;
			Package result;
			lock (globalLock)
			{
				Package package = null;
				if (PackageStore._packages != null && PackageStore._packages.Contains(uri))
				{
					package = (Package)PackageStore._packages[uri];
				}
				result = package;
			}
			return result;
		}

		// Token: 0x06002615 RID: 9749 RVA: 0x00109EC8 File Offset: 0x001084C8
		public static void AddPackage(Uri uri, Package package)
		{
			PackageStore.ValidatePackageUri(uri);
			Uri firstPackUri = PackUriHelper.Create(uri);
			if (PackUriHelper.ComparePackUri(firstPackUri, BaseUriHelper.PackAppBaseUri) == 0 || PackUriHelper.ComparePackUri(firstPackUri, BaseUriHelper.SiteOfOriginBaseUri) == 0)
			{
				throw new ArgumentException(SR.Get("NotAllowedPackageUri"), "uri");
			}
			if (package == null)
			{
				throw new ArgumentNullException("package");
			}
			object globalLock = PackageStore._globalLock;
			lock (globalLock)
			{
				if (PackageStore._packages == null)
				{
					PackageStore._packages = new HybridDictionary(2);
				}
				if (PackageStore._packages.Contains(uri))
				{
					throw new InvalidOperationException(SR.Get("PackageAlreadyExists"));
				}
				PackageStore._packages.Add(uri, package);
			}
		}

		// Token: 0x06002616 RID: 9750 RVA: 0x00109F88 File Offset: 0x00108588
		public static void RemovePackage(Uri uri)
		{
			PackageStore.ValidatePackageUri(uri);
			object globalLock = PackageStore._globalLock;
			lock (globalLock)
			{
				if (PackageStore._packages != null)
				{
					PackageStore._packages.Remove(uri);
				}
			}
		}

		// Token: 0x06002617 RID: 9751 RVA: 0x000ECF14 File Offset: 0x000EB514
		private static void ValidatePackageUri(Uri uri)
		{
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			if (!uri.IsAbsoluteUri)
			{
				throw new ArgumentException(SR.Get("UriMustBeAbsolute"), "uri");
			}
		}

		// Token: 0x04001BD0 RID: 7120
		private static HybridDictionary _packages;

		// Token: 0x04001BD1 RID: 7121
		private static object _globalLock = new object();
	}
}
