using System;
using System.ComponentModel;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using MS.Internal.PresentationCore;
using MS.Win32;

namespace MS.Internal.AppModel
{
	// Token: 0x0200010D RID: 269
	internal static class CookieHandler
	{
		// Token: 0x06000DA0 RID: 3488 RVA: 0x000A4E5C File Offset: 0x000A345C
		internal static void HandleWebRequest(WebRequest request)
		{
			HttpWebRequest httpWebRequest = request as HttpWebRequest;
			if (httpWebRequest != null)
			{
				try
				{
					string cookie = CookieHandler.GetCookie(httpWebRequest.RequestUri, false);
					if (!string.IsNullOrEmpty(cookie))
					{
						if (httpWebRequest.CookieContainer == null)
						{
							httpWebRequest.CookieContainer = new CookieContainer();
						}
						httpWebRequest.CookieContainer.SetCookies(httpWebRequest.RequestUri, cookie.Replace(';', ','));
					}
				}
				catch (Exception ex)
				{
					if (CriticalExceptions.IsCriticalException(ex))
					{
						throw;
					}
				}
			}
		}

		// Token: 0x06000DA1 RID: 3489 RVA: 0x000A4ED4 File Offset: 0x000A34D4
		internal static void HandleWebResponse(WebResponse response)
		{
			HttpWebResponse httpWebResponse = response as HttpWebResponse;
			if (httpWebResponse != null)
			{
				WebHeaderCollection headers = httpWebResponse.Headers;
				for (int i = headers.Count - 1; i >= 0; i--)
				{
					if (string.Compare(headers.Keys[i], "Set-Cookie", StringComparison.OrdinalIgnoreCase) == 0)
					{
						string p3pHeader = httpWebResponse.Headers["P3P"];
						foreach (string cookieData in headers.GetValues(i))
						{
							try
							{
								CookieHandler.SetCookieUnsafe(httpWebResponse.ResponseUri, cookieData, p3pHeader);
							}
							catch (Exception ex)
							{
								if (CriticalExceptions.IsCriticalException(ex))
								{
									throw;
								}
							}
						}
						return;
					}
				}
			}
		}

		// Token: 0x06000DA2 RID: 3490 RVA: 0x000A4F84 File Offset: 0x000A3584
		[FriendAccessAllowed]
		internal static string GetCookie(Uri uri, bool throwIfNoCookie)
		{
			uint num = 0U;
			string url = BindUriHelper.UriToString(uri);
			if (UnsafeNativeMethods.InternetGetCookieEx(url, null, null, ref num, 0U, IntPtr.Zero))
			{
				num += 1U;
				StringBuilder stringBuilder = new StringBuilder((int)num);
				if (UnsafeNativeMethods.InternetGetCookieEx(url, null, stringBuilder, ref num, 0U, IntPtr.Zero))
				{
					return stringBuilder.ToString();
				}
			}
			if (!throwIfNoCookie && Marshal.GetLastWin32Error() == 259)
			{
				return null;
			}
			throw new Win32Exception();
		}

		// Token: 0x06000DA3 RID: 3491 RVA: 0x000A4FE6 File Offset: 0x000A35E6
		[FriendAccessAllowed]
		internal static bool SetCookie(Uri uri, string cookieData)
		{
			return CookieHandler.SetCookieUnsafe(uri, cookieData, null);
		}

		// Token: 0x06000DA4 RID: 3492 RVA: 0x000A4FF0 File Offset: 0x000A35F0
		private static bool SetCookieUnsafe(Uri uri, string cookieData, string p3pHeader)
		{
			uint num = UnsafeNativeMethods.InternetSetCookieEx(BindUriHelper.UriToString(uri), null, cookieData, 64U, p3pHeader);
			if (num == 0U)
			{
				throw new Win32Exception();
			}
			return num != 5U;
		}
	}
}
