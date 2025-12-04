using System;
using System.Text;
using System.Windows.Navigation;
using MS.Internal.AppModel;

namespace MS.Internal.PresentationCore
{
	// Token: 0x020000A9 RID: 169
	internal static class BindUriHelper
	{
		// Token: 0x060001CE RID: 462 RVA: 0x000879C2 File Offset: 0x00085FC2
		internal static string UriToString(Uri uri)
		{
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			return new StringBuilder(uri.GetComponents(uri.IsAbsoluteUri ? UriComponents.AbsoluteUri : UriComponents.SerializationInfoString, UriFormat.SafeUnescaped), 2083).ToString();
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060001CF RID: 463 RVA: 0x000879FF File Offset: 0x00085FFF
		// (set) Token: 0x060001D0 RID: 464 RVA: 0x00087A06 File Offset: 0x00086006
		internal static Uri BaseUri
		{
			get
			{
				return BaseUriHelper.BaseUri;
			}
			set
			{
				BaseUriHelper.BaseUri = BaseUriHelper.FixFileUri(value);
			}
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x00087A13 File Offset: 0x00086013
		internal static bool DoSchemeAndHostMatch(Uri first, Uri second)
		{
			return SecurityHelper.AreStringTypesEqual(first.Scheme, second.Scheme) && first.Host.Equals(second.Host);
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x00087A3C File Offset: 0x0008603C
		internal static Uri GetResolvedUri(Uri baseUri, Uri orgUri)
		{
			Uri result;
			if (orgUri == null)
			{
				result = null;
			}
			else if (!orgUri.IsAbsoluteUri)
			{
				result = new Uri((baseUri == null) ? BindUriHelper.BaseUri : baseUri, orgUri);
			}
			else
			{
				result = BaseUriHelper.FixFileUri(orgUri);
			}
			return result;
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x00087A80 File Offset: 0x00086080
		internal static string GetReferer(Uri destinationUri)
		{
			string result = null;
			Uri browserSource = SiteOfOriginContainer.BrowserSource;
			if (browserSource != null)
			{
				int num = CustomCredentialPolicy.MapUrlToZone(browserSource);
				int num2 = CustomCredentialPolicy.MapUrlToZone(destinationUri);
				if (num == num2 && SecurityHelper.AreStringTypesEqual(browserSource.Scheme, destinationUri.Scheme))
				{
					result = browserSource.GetComponents(UriComponents.AbsoluteUri, UriFormat.UriEscaped);
				}
			}
			return result;
		}

		// Token: 0x0400042A RID: 1066
		private const int MAX_PATH_LENGTH = 2048;

		// Token: 0x0400042B RID: 1067
		private const int MAX_SCHEME_LENGTH = 32;

		// Token: 0x0400042C RID: 1068
		public const int MAX_URL_LENGTH = 2083;
	}
}
