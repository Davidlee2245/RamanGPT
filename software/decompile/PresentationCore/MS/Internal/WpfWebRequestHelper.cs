using System;
using System.IO;
using System.IO.Packaging;
using System.Net;
using System.Net.Cache;
using System.Windows.Navigation;
using MS.Internal.AppModel;
using MS.Internal.PresentationCore;
using MS.Win32;

namespace MS.Internal
{
	// Token: 0x0200010A RID: 266
	internal static class WpfWebRequestHelper
	{
		// Token: 0x06000D7A RID: 3450 RVA: 0x000A42DC File Offset: 0x000A28DC
		[FriendAccessAllowed]
		internal static WebRequest CreateRequest(Uri uri)
		{
			if (string.Compare(uri.Scheme, PackUriHelper.UriSchemePack, StringComparison.Ordinal) == 0)
			{
				return PackWebRequestFactory.CreateWebRequest(uri);
			}
			if (uri.IsFile)
			{
				uri = new Uri(uri.GetLeftPart(UriPartial.Path));
			}
			WebRequest webRequest = WebRequest.Create(uri);
			if (webRequest == null)
			{
				throw new WebException(BaseUriHelper.PackAppBaseUri.MakeRelativeUri(uri).ToString(), WebExceptionStatus.RequestCanceled);
			}
			HttpWebRequest httpWebRequest = webRequest as HttpWebRequest;
			if (httpWebRequest != null)
			{
				if (string.IsNullOrEmpty(httpWebRequest.UserAgent))
				{
					httpWebRequest.UserAgent = WpfWebRequestHelper.DefaultUserAgent;
				}
				CookieHandler.HandleWebRequest(httpWebRequest);
				if (string.IsNullOrEmpty(httpWebRequest.Referer))
				{
					httpWebRequest.Referer = BindUriHelper.GetReferer(uri);
				}
				CustomCredentialPolicy.EnsureCustomCredentialPolicy();
				httpWebRequest.UseDefaultCredentials = true;
			}
			return webRequest;
		}

		// Token: 0x06000D7B RID: 3451 RVA: 0x000A4388 File Offset: 0x000A2988
		[FriendAccessAllowed]
		internal static void ConfigCachePolicy(WebRequest request, bool isRefresh)
		{
			if (request is HttpWebRequest && (request.CachePolicy == null || request.CachePolicy.Level != RequestCacheLevel.Default))
			{
				if (isRefresh)
				{
					if (WpfWebRequestHelper._httpRequestCachePolicyRefresh == null)
					{
						WpfWebRequestHelper._httpRequestCachePolicyRefresh = new HttpRequestCachePolicy(HttpRequestCacheLevel.Refresh);
					}
					request.CachePolicy = WpfWebRequestHelper._httpRequestCachePolicyRefresh;
					return;
				}
				if (WpfWebRequestHelper._httpRequestCachePolicy == null)
				{
					WpfWebRequestHelper._httpRequestCachePolicy = new HttpRequestCachePolicy();
				}
				request.CachePolicy = WpfWebRequestHelper._httpRequestCachePolicy;
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x06000D7C RID: 3452 RVA: 0x000A43EF File Offset: 0x000A29EF
		// (set) Token: 0x06000D7D RID: 3453 RVA: 0x000A4407 File Offset: 0x000A2A07
		internal static string DefaultUserAgent
		{
			get
			{
				if (WpfWebRequestHelper._defaultUserAgent == null)
				{
					WpfWebRequestHelper._defaultUserAgent = UnsafeNativeMethods.ObtainUserAgentString();
				}
				return WpfWebRequestHelper._defaultUserAgent;
			}
			set
			{
				WpfWebRequestHelper._defaultUserAgent = value;
			}
		}

		// Token: 0x06000D7E RID: 3454 RVA: 0x000A440F File Offset: 0x000A2A0F
		[FriendAccessAllowed]
		internal static void HandleWebResponse(WebResponse response)
		{
			CookieHandler.HandleWebResponse(response);
		}

		// Token: 0x06000D7F RID: 3455 RVA: 0x000A4417 File Offset: 0x000A2A17
		[FriendAccessAllowed]
		internal static Stream CreateRequestAndGetResponseStream(Uri uri)
		{
			return WpfWebRequestHelper.GetResponseStream(WpfWebRequestHelper.CreateRequest(uri));
		}

		// Token: 0x06000D80 RID: 3456 RVA: 0x000A4424 File Offset: 0x000A2A24
		[FriendAccessAllowed]
		internal static Stream CreateRequestAndGetResponseStream(Uri uri, out ContentType contentType)
		{
			return WpfWebRequestHelper.GetResponseStream(WpfWebRequestHelper.CreateRequest(uri), out contentType);
		}

		// Token: 0x06000D81 RID: 3457 RVA: 0x000A4432 File Offset: 0x000A2A32
		[FriendAccessAllowed]
		internal static WebResponse CreateRequestAndGetResponse(Uri uri)
		{
			return WpfWebRequestHelper.GetResponse(WpfWebRequestHelper.CreateRequest(uri));
		}

		// Token: 0x06000D82 RID: 3458 RVA: 0x000A4440 File Offset: 0x000A2A40
		[FriendAccessAllowed]
		internal static WebResponse GetResponse(WebRequest request)
		{
			WebResponse response = request.GetResponse();
			if (response is HttpWebResponse && !(request is HttpWebRequest))
			{
				throw new ArgumentException();
			}
			if (response == null)
			{
				Uri uri = BaseUriHelper.PackAppBaseUri.MakeRelativeUri(request.RequestUri);
				throw new IOException(SR.Get("GetResponseFailed", new object[]
				{
					uri.ToString()
				}));
			}
			WpfWebRequestHelper.HandleWebResponse(response);
			return response;
		}

		// Token: 0x06000D83 RID: 3459 RVA: 0x000A44A4 File Offset: 0x000A2AA4
		[FriendAccessAllowed]
		internal static WebResponse EndGetResponse(WebRequest request, IAsyncResult ar)
		{
			WebResponse webResponse = request.EndGetResponse(ar);
			if (webResponse is HttpWebResponse && !(request is HttpWebRequest))
			{
				throw new ArgumentException();
			}
			if (webResponse == null)
			{
				Uri uri = BaseUriHelper.PackAppBaseUri.MakeRelativeUri(request.RequestUri);
				throw new IOException(SR.Get("GetResponseFailed", new object[]
				{
					uri.ToString()
				}));
			}
			WpfWebRequestHelper.HandleWebResponse(webResponse);
			return webResponse;
		}

		// Token: 0x06000D84 RID: 3460 RVA: 0x000A4509 File Offset: 0x000A2B09
		[FriendAccessAllowed]
		internal static Stream GetResponseStream(WebRequest request)
		{
			return WpfWebRequestHelper.GetResponse(request).GetResponseStream();
		}

		// Token: 0x06000D85 RID: 3461 RVA: 0x000A4518 File Offset: 0x000A2B18
		[FriendAccessAllowed]
		internal static Stream GetResponseStream(WebRequest request, out ContentType contentType)
		{
			WebResponse response = WpfWebRequestHelper.GetResponse(request);
			contentType = WpfWebRequestHelper.GetContentType(response);
			return response.GetResponseStream();
		}

		// Token: 0x06000D86 RID: 3462 RVA: 0x000A453C File Offset: 0x000A2B3C
		[FriendAccessAllowed]
		internal static ContentType GetContentType(WebResponse response)
		{
			ContentType contentType = ContentType.Empty;
			if (!(response is FileWebResponse))
			{
				try
				{
					contentType = new ContentType(response.ContentType);
					if (MimeTypeMapper.OctetMime.AreTypeAndSubTypeEqual(contentType, true) || MimeTypeMapper.TextPlainMime.AreTypeAndSubTypeEqual(contentType, true))
					{
						string fileExtension = MimeTypeMapper.GetFileExtension(response.ResponseUri);
						if (string.Compare(fileExtension, "xaml", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(fileExtension, "xbap", StringComparison.OrdinalIgnoreCase) == 0)
						{
							contentType = ContentType.Empty;
						}
					}
				}
				catch (NotImplementedException)
				{
				}
				catch (NotSupportedException)
				{
				}
			}
			if (contentType.TypeComponent == ContentType.Empty.TypeComponent && contentType.OriginalString == ContentType.Empty.OriginalString && contentType.SubTypeComponent == ContentType.Empty.SubTypeComponent)
			{
				contentType = MimeTypeMapper.GetMimeTypeFromUri(response.ResponseUri);
			}
			return contentType;
		}

		// Token: 0x040007D5 RID: 2005
		private static HttpRequestCachePolicy _httpRequestCachePolicy;

		// Token: 0x040007D6 RID: 2006
		private static HttpRequestCachePolicy _httpRequestCachePolicyRefresh;

		// Token: 0x040007D7 RID: 2007
		private static string _defaultUserAgent;
	}
}
