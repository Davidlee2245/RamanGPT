using System;
using System.Globalization;
using System.IO.Packaging;
using System.Reflection;
using System.Text;
using System.Windows.Markup;
using System.Windows.Media;
using MS.Internal;
using MS.Internal.AppModel;
using MS.Internal.IO.Packaging;
using MS.Internal.PresentationCore;

namespace System.Windows.Navigation
{
	// Token: 0x0200010C RID: 268
	public static class BaseUriHelper
	{
		// Token: 0x06000D8B RID: 3467 RVA: 0x000A4718 File Offset: 0x000A2D18
		static BaseUriHelper()
		{
			BaseUriHelper._baseUri = new SecurityCriticalDataForSet<Uri>(BaseUriHelper._packAppBaseUri);
			PreloadedPackages.AddPackage(PackUriHelper.GetPackageUri(BaseUriHelper.SiteOfOriginBaseUri), new SiteOfOriginContainer(), true);
		}

		// Token: 0x06000D8C RID: 3468 RVA: 0x000A479C File Offset: 0x000A2D9C
		public static Uri GetBaseUri(DependencyObject element)
		{
			Uri uri = BaseUriHelper.GetBaseUriCore(element);
			if (uri == null)
			{
				uri = BaseUriHelper.BaseUri;
			}
			else if (!uri.IsAbsoluteUri)
			{
				uri = new Uri(BaseUriHelper.BaseUri, uri);
			}
			return uri;
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x06000D8D RID: 3469 RVA: 0x000A47D6 File Offset: 0x000A2DD6
		internal static Uri SiteOfOriginBaseUri
		{
			[FriendAccessAllowed]
			get
			{
				return BaseUriHelper._siteOfOriginBaseUri;
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x06000D8E RID: 3470 RVA: 0x000A47DD File Offset: 0x000A2DDD
		internal static Uri PackAppBaseUri
		{
			[FriendAccessAllowed]
			get
			{
				return BaseUriHelper._packAppBaseUri;
			}
		}

		// Token: 0x06000D8F RID: 3471 RVA: 0x000A47E4 File Offset: 0x000A2DE4
		internal static bool IsPackApplicationUri(Uri uri)
		{
			return uri.IsAbsoluteUri && SecurityHelper.AreStringTypesEqual(uri.Scheme, PackUriHelper.UriSchemePack) && SecurityHelper.AreStringTypesEqual(PackUriHelper.GetPackageUri(uri).GetComponents(UriComponents.AbsoluteUri, UriFormat.UriEscaped), "application:///");
		}

		// Token: 0x06000D90 RID: 3472 RVA: 0x000A481C File Offset: 0x000A2E1C
		[FriendAccessAllowed]
		internal static void GetAssemblyAndPartNameFromPackAppUri(Uri uri, out Assembly assembly, out string partName)
		{
			string text;
			string assemblyVersion;
			string assemblyKey;
			BaseUriHelper.GetAssemblyNameAndPart(new Uri(uri.AbsolutePath, UriKind.Relative), out partName, out text, out assemblyVersion, out assemblyKey);
			if (string.IsNullOrEmpty(text))
			{
				assembly = BaseUriHelper.ResourceAssembly;
				return;
			}
			assembly = BaseUriHelper.GetLoadedAssembly(text, assemblyVersion, assemblyKey);
		}

		// Token: 0x06000D91 RID: 3473 RVA: 0x000A485C File Offset: 0x000A2E5C
		[FriendAccessAllowed]
		internal static Assembly GetLoadedAssembly(string assemblyName, string assemblyVersion, string assemblyKey)
		{
			AssemblyName assemblyName2 = new AssemblyName(assemblyName);
			assemblyName2.CultureInfo = new CultureInfo(string.Empty);
			if (!string.IsNullOrEmpty(assemblyVersion))
			{
				assemblyName2.Version = new Version(assemblyVersion);
			}
			byte[] array = BaseUriHelper.ParseAssemblyKey(assemblyKey);
			if (array != null)
			{
				assemblyName2.SetPublicKeyToken(array);
			}
			Assembly assembly = SafeSecurityHelper.GetLoadedAssembly(assemblyName2);
			if (assembly == null)
			{
				assembly = Assembly.Load(assemblyName2);
			}
			return assembly;
		}

		// Token: 0x06000D92 RID: 3474 RVA: 0x000A48C0 File Offset: 0x000A2EC0
		[FriendAccessAllowed]
		internal static void GetAssemblyNameAndPart(Uri uri, out string partName, out string assemblyName, out string assemblyVersion, out string assemblyKey)
		{
			Invariant.Assert(uri != null && !uri.IsAbsoluteUri, "This method accepts relative uri only.");
			string text = uri.ToString();
			int num = 0;
			if (text[0] == '/')
			{
				num = 1;
			}
			partName = text.Substring(num);
			assemblyName = string.Empty;
			assemblyVersion = string.Empty;
			assemblyKey = string.Empty;
			int num2 = text.IndexOf('/', num);
			string text2 = string.Empty;
			bool flag = false;
			if (num2 > 0)
			{
				text2 = text.Substring(num, num2 - num);
				if (text2.EndsWith(";component", StringComparison.OrdinalIgnoreCase))
				{
					partName = text.Substring(num2 + 1);
					flag = true;
				}
			}
			if (flag)
			{
				string[] array = text2.Split(new char[]
				{
					';'
				});
				int num3 = array.Length;
				if (num3 > 4 || num3 < 2)
				{
					throw new UriFormatException(SR.Get("WrongFirstSegment"));
				}
				assemblyName = Uri.UnescapeDataString(array[0]);
				for (int i = 1; i < num3 - 1; i++)
				{
					if (array[i].StartsWith("v", StringComparison.OrdinalIgnoreCase))
					{
						if (!string.IsNullOrEmpty(assemblyVersion))
						{
							throw new UriFormatException(SR.Get("WrongFirstSegment"));
						}
						assemblyVersion = array[i].Substring(1);
					}
					else
					{
						if (!string.IsNullOrEmpty(assemblyKey))
						{
							throw new UriFormatException(SR.Get("WrongFirstSegment"));
						}
						assemblyKey = array[i];
					}
				}
			}
		}

		// Token: 0x06000D93 RID: 3475 RVA: 0x000A4A18 File Offset: 0x000A3018
		[FriendAccessAllowed]
		internal static bool IsComponentEntryAssembly(string component)
		{
			if (component.EndsWith(";component", StringComparison.OrdinalIgnoreCase))
			{
				string[] array = component.Split(new char[]
				{
					';'
				});
				int num = array.Length;
				if (num >= 2 && num <= 4)
				{
					string strB = Uri.UnescapeDataString(array[0]);
					Assembly resourceAssembly = BaseUriHelper.ResourceAssembly;
					return resourceAssembly != null && string.Compare(SafeSecurityHelper.GetAssemblyPartialName(resourceAssembly), strB, StringComparison.OrdinalIgnoreCase) == 0;
				}
			}
			return false;
		}

		// Token: 0x06000D94 RID: 3476 RVA: 0x000A4A7D File Offset: 0x000A307D
		[FriendAccessAllowed]
		internal static Uri GetResolvedUri(Uri baseUri, Uri orgUri)
		{
			return new Uri(baseUri, orgUri);
		}

		// Token: 0x06000D95 RID: 3477 RVA: 0x000A4A88 File Offset: 0x000A3088
		[FriendAccessAllowed]
		internal static Uri MakeRelativeToSiteOfOriginIfPossible(Uri sUri)
		{
			if (Uri.Compare(sUri, BaseUriHelper.SiteOfOriginBaseUri, UriComponents.Scheme, UriFormat.UriEscaped, StringComparison.OrdinalIgnoreCase) == 0 && string.Compare(PackUriHelper.GetPackageUri(sUri).GetComponents(UriComponents.AbsoluteUri, UriFormat.UriEscaped), "siteoforigin:///", StringComparison.OrdinalIgnoreCase) == 0)
			{
				return new Uri(sUri.GetComponents(UriComponents.SchemeAndServer, UriFormat.UriEscaped)).MakeRelativeUri(sUri);
			}
			return sUri;
		}

		// Token: 0x06000D96 RID: 3478 RVA: 0x000A4AD8 File Offset: 0x000A30D8
		[FriendAccessAllowed]
		internal static Uri ConvertPackUriToAbsoluteExternallyVisibleUri(Uri packUri)
		{
			Invariant.Assert(packUri.IsAbsoluteUri && SecurityHelper.AreStringTypesEqual(packUri.Scheme, BaseUriHelper.PackAppBaseUri.Scheme));
			Uri uri = BaseUriHelper.MakeRelativeToSiteOfOriginIfPossible(packUri);
			if (!uri.IsAbsoluteUri)
			{
				return new Uri(SiteOfOriginContainer.SiteOfOrigin, uri);
			}
			throw new InvalidOperationException(SR.Get("CannotNavigateToApplicationResourcesInWebBrowser", new object[]
			{
				packUri
			}));
		}

		// Token: 0x06000D97 RID: 3479 RVA: 0x000A4B40 File Offset: 0x000A3140
		[FriendAccessAllowed]
		internal static Uri FixFileUri(Uri uri)
		{
			if (uri != null && uri.IsAbsoluteUri && SecurityHelper.AreStringTypesEqual(uri.Scheme, Uri.UriSchemeFile) && string.Compare(uri.OriginalString, 0, Uri.UriSchemeFile, 0, Uri.UriSchemeFile.Length, StringComparison.OrdinalIgnoreCase) != 0)
			{
				return new Uri(uri.AbsoluteUri);
			}
			return uri;
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06000D98 RID: 3480 RVA: 0x000A4B9C File Offset: 0x000A319C
		// (set) Token: 0x06000D99 RID: 3481 RVA: 0x000A4BA8 File Offset: 0x000A31A8
		internal static Uri BaseUri
		{
			[FriendAccessAllowed]
			get
			{
				return BaseUriHelper._baseUri.Value;
			}
			[FriendAccessAllowed]
			set
			{
				BaseUriHelper._baseUri.Value = value;
			}
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06000D9A RID: 3482 RVA: 0x000A4BB5 File Offset: 0x000A31B5
		// (set) Token: 0x06000D9B RID: 3483 RVA: 0x000A4BD3 File Offset: 0x000A31D3
		internal static Assembly ResourceAssembly
		{
			get
			{
				if (BaseUriHelper._resourceAssembly == null)
				{
					BaseUriHelper._resourceAssembly = Assembly.GetEntryAssembly();
				}
				return BaseUriHelper._resourceAssembly;
			}
			[FriendAccessAllowed]
			set
			{
				BaseUriHelper._resourceAssembly = value;
			}
		}

		// Token: 0x06000D9C RID: 3484 RVA: 0x000A4BDC File Offset: 0x000A31DC
		internal static Uri AppendAssemblyVersion(Uri uri, Assembly assemblyInfo)
		{
			Uri uri2 = null;
			Uri uri3 = null;
			AssemblyName assemblyName = new AssemblyName(assemblyInfo.FullName);
			Version version = assemblyName.Version;
			string value = (version != null) ? version.ToString() : null;
			if (uri != null && !string.IsNullOrEmpty(value))
			{
				if (uri.IsAbsoluteUri)
				{
					if (BaseUriHelper.IsPackApplicationUri(uri))
					{
						uri2 = new Uri(uri.AbsolutePath, UriKind.Relative);
						uri3 = new Uri(uri.GetLeftPart(UriPartial.Authority), UriKind.Absolute);
					}
				}
				else
				{
					uri2 = uri;
				}
				if (uri2 != null)
				{
					string value2;
					string text;
					string value3;
					string text2;
					BaseUriHelper.GetAssemblyNameAndPart(uri2, out value2, out text, out value3, out text2);
					bool flag = !string.IsNullOrEmpty(text2);
					if (!string.IsNullOrEmpty(text) && string.IsNullOrEmpty(value3) && text.Equals(assemblyName.Name, StringComparison.Ordinal) && (!flag || BaseUriHelper.AssemblyMatchesKeyString(assemblyName, text2)))
					{
						StringBuilder stringBuilder = new StringBuilder();
						stringBuilder.Append('/');
						stringBuilder.Append(text);
						stringBuilder.Append(';');
						stringBuilder.Append("v");
						stringBuilder.Append(value);
						if (flag)
						{
							stringBuilder.Append(';');
							stringBuilder.Append(text2);
						}
						stringBuilder.Append(";component");
						stringBuilder.Append('/');
						stringBuilder.Append(value2);
						string text3 = stringBuilder.ToString();
						if (uri3 != null)
						{
							return new Uri(uri3, text3);
						}
						return new Uri(text3, UriKind.Relative);
					}
				}
			}
			return null;
		}

		// Token: 0x06000D9D RID: 3485 RVA: 0x000A4D50 File Offset: 0x000A3350
		internal static Uri GetBaseUriCore(DependencyObject element)
		{
			Uri uri = null;
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			DependencyObject dependencyObject = element;
			while (dependencyObject != null)
			{
				uri = (dependencyObject.GetValue(BaseUriHelper.BaseUriProperty) as Uri);
				if (uri != null)
				{
					break;
				}
				IUriContext uriContext = dependencyObject as IUriContext;
				if (uriContext != null)
				{
					uri = uriContext.BaseUri;
					if (uri != null)
					{
						break;
					}
				}
				UIElement uielement = dependencyObject as UIElement;
				if (uielement != null)
				{
					dependencyObject = uielement.GetUIParent(true);
				}
				else
				{
					ContentElement contentElement = dependencyObject as ContentElement;
					if (contentElement != null)
					{
						dependencyObject = contentElement.Parent;
					}
					else
					{
						Visual visual = dependencyObject as Visual;
						if (visual == null)
						{
							break;
						}
						dependencyObject = VisualTreeHelper.GetParent(visual);
					}
				}
			}
			return uri;
		}

		// Token: 0x06000D9E RID: 3486 RVA: 0x000A4DE8 File Offset: 0x000A33E8
		private static bool AssemblyMatchesKeyString(AssemblyName asmName, string assemblyKey)
		{
			byte[] curKeyToken = BaseUriHelper.ParseAssemblyKey(assemblyKey);
			return SafeSecurityHelper.IsSameKeyToken(asmName.GetPublicKeyToken(), curKeyToken);
		}

		// Token: 0x06000D9F RID: 3487 RVA: 0x000A4E08 File Offset: 0x000A3408
		private static byte[] ParseAssemblyKey(string assemblyKey)
		{
			if (!string.IsNullOrEmpty(assemblyKey))
			{
				int num = assemblyKey.Length / 2;
				byte[] array = new byte[num];
				for (int i = 0; i < num; i++)
				{
					string s = assemblyKey.Substring(i * 2, 2);
					array[i] = byte.Parse(s, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
				}
				return array;
			}
			return null;
		}

		// Token: 0x040007D9 RID: 2009
		private const string SOOBASE = "SiteOfOrigin://";

		// Token: 0x040007DA RID: 2010
		private static readonly Uri _siteOfOriginBaseUri = PackUriHelper.Create(new Uri("SiteOfOrigin://"));

		// Token: 0x040007DB RID: 2011
		private const string APPBASE = "application://";

		// Token: 0x040007DC RID: 2012
		private static readonly Uri _packAppBaseUri = PackUriHelper.Create(new Uri("application://"));

		// Token: 0x040007DD RID: 2013
		private static SecurityCriticalDataForSet<Uri> _baseUri;

		// Token: 0x040007DE RID: 2014
		private const string _packageApplicationBaseUriEscaped = "application:///";

		// Token: 0x040007DF RID: 2015
		private const string _packageSiteOfOriginBaseUriEscaped = "siteoforigin:///";

		// Token: 0x040007E0 RID: 2016
		public static readonly DependencyProperty BaseUriProperty = DependencyProperty.RegisterAttached("BaseUri", typeof(Uri), typeof(BaseUriHelper), new PropertyMetadata(null));

		// Token: 0x040007E1 RID: 2017
		private const string COMPONENT = ";component";

		// Token: 0x040007E2 RID: 2018
		private const string VERSION = "v";

		// Token: 0x040007E3 RID: 2019
		private const char COMPONENT_DELIMITER = ';';

		// Token: 0x040007E4 RID: 2020
		private static Assembly _resourceAssembly;
	}
}
