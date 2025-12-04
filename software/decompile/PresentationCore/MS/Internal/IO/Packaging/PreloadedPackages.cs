using System;
using System.Collections.Specialized;
using System.IO.Packaging;
using MS.Internal.PresentationCore;

namespace MS.Internal.IO.Packaging
{
	// Token: 0x02000320 RID: 800
	[FriendAccessAllowed]
	internal static class PreloadedPackages
	{
		// Token: 0x06002169 RID: 8553 RVA: 0x000ECD84 File Offset: 0x000EB384
		internal static Package GetPackage(Uri uri)
		{
			bool flag;
			return PreloadedPackages.GetPackage(uri, out flag);
		}

		// Token: 0x0600216A RID: 8554 RVA: 0x000ECD9C File Offset: 0x000EB39C
		internal static Package GetPackage(Uri uri, out bool threadSafe)
		{
			PreloadedPackages.ValidateUriKey(uri);
			object globalLock = PreloadedPackages._globalLock;
			Package result;
			lock (globalLock)
			{
				Package package = null;
				threadSafe = false;
				if (PreloadedPackages._packagePairs != null)
				{
					PreloadedPackages.PackageThreadSafePair packageThreadSafePair = PreloadedPackages._packagePairs[uri] as PreloadedPackages.PackageThreadSafePair;
					if (packageThreadSafePair != null)
					{
						package = packageThreadSafePair.Package;
						threadSafe = packageThreadSafePair.ThreadSafe;
					}
				}
				result = package;
			}
			return result;
		}

		// Token: 0x0600216B RID: 8555 RVA: 0x000ECE10 File Offset: 0x000EB410
		internal static void AddPackage(Uri uri, Package package)
		{
			PreloadedPackages.AddPackage(uri, package, false);
		}

		// Token: 0x0600216C RID: 8556 RVA: 0x000ECE1C File Offset: 0x000EB41C
		internal static void AddPackage(Uri uri, Package package, bool threadSafe)
		{
			PreloadedPackages.ValidateUriKey(uri);
			object globalLock = PreloadedPackages._globalLock;
			lock (globalLock)
			{
				if (PreloadedPackages._packagePairs == null)
				{
					PreloadedPackages._packagePairs = new HybridDictionary(3);
				}
				PreloadedPackages._packagePairs.Add(uri, new PreloadedPackages.PackageThreadSafePair(package, threadSafe));
			}
		}

		// Token: 0x0600216D RID: 8557 RVA: 0x000ECE80 File Offset: 0x000EB480
		internal static void RemovePackage(Uri uri)
		{
			PreloadedPackages.ValidateUriKey(uri);
			object globalLock = PreloadedPackages._globalLock;
			lock (globalLock)
			{
				if (PreloadedPackages._packagePairs != null)
				{
					PreloadedPackages._packagePairs.Remove(uri);
				}
			}
		}

		// Token: 0x0600216E RID: 8558 RVA: 0x000ECED4 File Offset: 0x000EB4D4
		internal static void Clear()
		{
			object globalLock = PreloadedPackages._globalLock;
			lock (globalLock)
			{
				PreloadedPackages._packagePairs = null;
			}
		}

		// Token: 0x0600216F RID: 8559 RVA: 0x000ECF14 File Offset: 0x000EB514
		private static void ValidateUriKey(Uri uri)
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

		// Token: 0x040015D7 RID: 5591
		private static HybridDictionary _packagePairs;

		// Token: 0x040015D8 RID: 5592
		private static object _globalLock = new object();

		// Token: 0x02000321 RID: 801
		private class PackageThreadSafePair
		{
			// Token: 0x06002170 RID: 8560 RVA: 0x000ECF47 File Offset: 0x000EB547
			internal PackageThreadSafePair(Package package, bool threadSafe)
			{
				Invariant.Assert(package != null);
				this._package = package;
				this._threadSafe = threadSafe;
			}

			// Token: 0x1700068E RID: 1678
			// (get) Token: 0x06002171 RID: 8561 RVA: 0x000ECF66 File Offset: 0x000EB566
			internal Package Package
			{
				get
				{
					return this._package;
				}
			}

			// Token: 0x1700068F RID: 1679
			// (get) Token: 0x06002172 RID: 8562 RVA: 0x000ECF6E File Offset: 0x000EB56E
			internal bool ThreadSafe
			{
				get
				{
					return this._threadSafe;
				}
			}

			// Token: 0x040015D9 RID: 5593
			private readonly Package _package;

			// Token: 0x040015DA RID: 5594
			private readonly bool _threadSafe;
		}
	}
}
