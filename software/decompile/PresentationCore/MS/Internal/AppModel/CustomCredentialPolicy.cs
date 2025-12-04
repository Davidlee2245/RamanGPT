using System;
using System.Net;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using MS.Internal.PresentationCore;
using MS.Win32;

namespace MS.Internal.AppModel
{
	// Token: 0x0200010E RID: 270
	[FriendAccessAllowed]
	internal class CustomCredentialPolicy : ICredentialPolicy
	{
		// Token: 0x06000DA6 RID: 3494 RVA: 0x000A5024 File Offset: 0x000A3624
		internal static void EnsureCustomCredentialPolicy()
		{
			if (!CustomCredentialPolicy._initialized)
			{
				object lockObj = CustomCredentialPolicy._lockObj;
				lock (lockObj)
				{
					if (!CustomCredentialPolicy._initialized)
					{
						if (AuthenticationManager.CredentialPolicy == null)
						{
							AuthenticationManager.CredentialPolicy = new CustomCredentialPolicy();
						}
						CustomCredentialPolicy._initialized = true;
					}
				}
			}
		}

		// Token: 0x06000DA7 RID: 3495 RVA: 0x000A5084 File Offset: 0x000A3684
		public bool ShouldSendCredential(Uri challengeUri, WebRequest request, NetworkCredential credential, IAuthenticationModule authenticationModule)
		{
			int num = CustomCredentialPolicy.MapUrlToZone(challengeUri);
			if (num > 2)
			{
				if (num - 3 > 1)
				{
				}
				return !this.IsDefaultCredentials(credential);
			}
			return true;
		}

		// Token: 0x06000DA8 RID: 3496 RVA: 0x000A50B0 File Offset: 0x000A36B0
		private bool IsDefaultCredentials(NetworkCredential credential)
		{
			return credential == CredentialCache.DefaultCredentials;
		}

		// Token: 0x06000DA9 RID: 3497 RVA: 0x000A50BC File Offset: 0x000A36BC
		internal static int MapUrlToZone(Uri uri)
		{
			CustomCredentialPolicy.EnsureSecurityManager();
			int result;
			CustomCredentialPolicy._securityManager.MapUrlToZone(BindUriHelper.UriToString(uri), out result, 0);
			return result;
		}

		// Token: 0x06000DAA RID: 3498 RVA: 0x000A50E4 File Offset: 0x000A36E4
		private static void EnsureSecurityManager()
		{
			if (CustomCredentialPolicy._securityManager == null)
			{
				object lockObj = CustomCredentialPolicy._lockObj;
				lock (lockObj)
				{
					if (CustomCredentialPolicy._securityManager == null)
					{
						CustomCredentialPolicy._securityManager = (UnsafeNativeMethods.IInternetSecurityManager)new CustomCredentialPolicy.InternetSecurityManager();
					}
				}
			}
		}

		// Token: 0x040007E5 RID: 2021
		private static UnsafeNativeMethods.IInternetSecurityManager _securityManager;

		// Token: 0x040007E6 RID: 2022
		private static object _lockObj = new object();

		// Token: 0x040007E7 RID: 2023
		private static bool _initialized = false;

		// Token: 0x0200030F RID: 783
		[ComVisible(false)]
		[Guid("7b8a2d94-0ac9-11d1-896c-00c04Fb6bfc4")]
		[ComImport]
		private class InternetSecurityManager
		{
			// Token: 0x060020DE RID: 8414
			[MethodImpl(MethodImplOptions.InternalCall)]
			public extern InternetSecurityManager();
		}
	}
}
