using System;
using System.Resources;
using FxResources.System.Private.Uri;

namespace System
{
	// Token: 0x0200002D RID: 45
	internal static class SR
	{
		// Token: 0x06000118 RID: 280 RVA: 0x0000EBA2 File Offset: 0x0000DDA2
		private static bool UsingResourceKeys()
		{
			return System.SR.s_usingResourceKeys;
		}

		// Token: 0x06000119 RID: 281 RVA: 0x0000EBAC File Offset: 0x0000DDAC
		internal static string GetResourceString(string resourceKey, string defaultString = null)
		{
			if (System.SR.UsingResourceKeys())
			{
				return defaultString ?? resourceKey;
			}
			string text = null;
			try
			{
				text = System.SR.ResourceManager.GetString(resourceKey);
			}
			catch (MissingManifestResourceException)
			{
			}
			if (defaultString != null && resourceKey.Equals(text))
			{
				return defaultString;
			}
			return text;
		}

		// Token: 0x0600011A RID: 282 RVA: 0x0000EBFC File Offset: 0x0000DDFC
		internal static string Format(string resourceFormat, object p1)
		{
			if (System.SR.UsingResourceKeys())
			{
				return string.Join(", ", new object[]
				{
					resourceFormat,
					p1
				});
			}
			return string.Format(resourceFormat, p1);
		}

		// Token: 0x0600011B RID: 283 RVA: 0x0000EC25 File Offset: 0x0000DE25
		internal static string Format(string resourceFormat, object p1, object p2)
		{
			if (System.SR.UsingResourceKeys())
			{
				return string.Join(", ", new object[]
				{
					resourceFormat,
					p1,
					p2
				});
			}
			return string.Format(resourceFormat, p1, p2);
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600011C RID: 284 RVA: 0x0000EC53 File Offset: 0x0000DE53
		internal static ResourceManager ResourceManager
		{
			get
			{
				ResourceManager result;
				if ((result = System.SR.s_resourceManager) == null)
				{
					result = (System.SR.s_resourceManager = new ResourceManager(typeof(FxResources.System.Private.Uri.SR)));
				}
				return result;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x0600011D RID: 285 RVA: 0x0000EC73 File Offset: 0x0000DE73
		internal static string net_uri_BadAuthority
		{
			get
			{
				return System.SR.GetResourceString("net_uri_BadAuthority", null);
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x0600011E RID: 286 RVA: 0x0000EC80 File Offset: 0x0000DE80
		internal static string net_uri_BadAuthorityTerminator
		{
			get
			{
				return System.SR.GetResourceString("net_uri_BadAuthorityTerminator", null);
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x0600011F RID: 287 RVA: 0x0000EC8D File Offset: 0x0000DE8D
		internal static string net_uri_BadFormat
		{
			get
			{
				return System.SR.GetResourceString("net_uri_BadFormat", null);
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000120 RID: 288 RVA: 0x0000EC9A File Offset: 0x0000DE9A
		internal static string net_uri_NeedFreshParser
		{
			get
			{
				return System.SR.GetResourceString("net_uri_NeedFreshParser", null);
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000121 RID: 289 RVA: 0x0000ECA7 File Offset: 0x0000DEA7
		internal static string net_uri_AlreadyRegistered
		{
			get
			{
				return System.SR.GetResourceString("net_uri_AlreadyRegistered", null);
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000122 RID: 290 RVA: 0x0000ECB4 File Offset: 0x0000DEB4
		internal static string net_uri_BadHostName
		{
			get
			{
				return System.SR.GetResourceString("net_uri_BadHostName", null);
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000123 RID: 291 RVA: 0x0000ECC1 File Offset: 0x0000DEC1
		internal static string net_uri_BadPort
		{
			get
			{
				return System.SR.GetResourceString("net_uri_BadPort", null);
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000124 RID: 292 RVA: 0x0000ECCE File Offset: 0x0000DECE
		internal static string net_uri_BadScheme
		{
			get
			{
				return System.SR.GetResourceString("net_uri_BadScheme", null);
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000125 RID: 293 RVA: 0x0000ECDB File Offset: 0x0000DEDB
		internal static string net_uri_BadString
		{
			get
			{
				return System.SR.GetResourceString("net_uri_BadString", null);
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000126 RID: 294 RVA: 0x0000ECE8 File Offset: 0x0000DEE8
		internal static string net_uri_BadUserPassword
		{
			get
			{
				return System.SR.GetResourceString("net_uri_BadUserPassword", null);
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000127 RID: 295 RVA: 0x0000ECF5 File Offset: 0x0000DEF5
		internal static string net_uri_CannotCreateRelative
		{
			get
			{
				return System.SR.GetResourceString("net_uri_CannotCreateRelative", null);
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000128 RID: 296 RVA: 0x0000ED02 File Offset: 0x0000DF02
		internal static string net_uri_SchemeLimit
		{
			get
			{
				return System.SR.GetResourceString("net_uri_SchemeLimit", null);
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000129 RID: 297 RVA: 0x0000ED0F File Offset: 0x0000DF0F
		internal static string net_uri_EmptyUri
		{
			get
			{
				return System.SR.GetResourceString("net_uri_EmptyUri", null);
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600012A RID: 298 RVA: 0x0000ED1C File Offset: 0x0000DF1C
		internal static string net_uri_InvalidUriKind
		{
			get
			{
				return System.SR.GetResourceString("net_uri_InvalidUriKind", null);
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600012B RID: 299 RVA: 0x0000ED29 File Offset: 0x0000DF29
		internal static string net_uri_MustRootedPath
		{
			get
			{
				return System.SR.GetResourceString("net_uri_MustRootedPath", null);
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600012C RID: 300 RVA: 0x0000ED36 File Offset: 0x0000DF36
		internal static string net_uri_NotAbsolute
		{
			get
			{
				return System.SR.GetResourceString("net_uri_NotAbsolute", null);
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600012D RID: 301 RVA: 0x0000ED43 File Offset: 0x0000DF43
		internal static string net_uri_PortOutOfRange
		{
			get
			{
				return System.SR.GetResourceString("net_uri_PortOutOfRange", null);
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x0600012E RID: 302 RVA: 0x0000ED50 File Offset: 0x0000DF50
		internal static string net_uri_SizeLimit
		{
			get
			{
				return System.SR.GetResourceString("net_uri_SizeLimit", null);
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x0600012F RID: 303 RVA: 0x0000ED5D File Offset: 0x0000DF5D
		internal static string net_uri_UserDrivenParsing
		{
			get
			{
				return System.SR.GetResourceString("net_uri_UserDrivenParsing", null);
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000130 RID: 304 RVA: 0x0000ED6A File Offset: 0x0000DF6A
		internal static string net_uri_NotJustSerialization
		{
			get
			{
				return System.SR.GetResourceString("net_uri_NotJustSerialization", null);
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000131 RID: 305 RVA: 0x0000ED77 File Offset: 0x0000DF77
		internal static string net_uri_BadUnicodeHostForIdn
		{
			get
			{
				return System.SR.GetResourceString("net_uri_BadUnicodeHostForIdn", null);
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000132 RID: 306 RVA: 0x0000ED84 File Offset: 0x0000DF84
		internal static string Argument_ExtraNotValid
		{
			get
			{
				return System.SR.GetResourceString("Argument_ExtraNotValid", null);
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000133 RID: 307 RVA: 0x0000ED91 File Offset: 0x0000DF91
		internal static string Argument_InvalidUriSubcomponent
		{
			get
			{
				return System.SR.GetResourceString("Argument_InvalidUriSubcomponent", null);
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000134 RID: 308 RVA: 0x0000ED9E File Offset: 0x0000DF9E
		internal static string InvalidNullArgument
		{
			get
			{
				return System.SR.GetResourceString("InvalidNullArgument", null);
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000135 RID: 309 RVA: 0x0000EDAB File Offset: 0x0000DFAB
		internal static string net_uri_InitializeCalledAlreadyOrTooLate
		{
			get
			{
				return System.SR.GetResourceString("net_uri_InitializeCalledAlreadyOrTooLate", null);
			}
		}

		// Token: 0x06000136 RID: 310 RVA: 0x0000EDB8 File Offset: 0x0000DFB8
		// Note: this type is marked as 'beforefieldinit'.
		static SR()
		{
			bool flag;
			System.SR.s_usingResourceKeys = (AppContext.TryGetSwitch("System.Resources.UseSystemResourceKeys", out flag) && flag);
		}

		// Token: 0x04000102 RID: 258
		private static readonly bool s_usingResourceKeys;

		// Token: 0x04000103 RID: 259
		private static ResourceManager s_resourceManager;
	}
}
