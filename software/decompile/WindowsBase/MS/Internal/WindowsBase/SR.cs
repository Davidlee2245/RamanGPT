using System;
using System.Resources;
using System.Runtime.CompilerServices;

namespace MS.Internal.WindowsBase
{
	// Token: 0x020000F3 RID: 243
	internal static class SR
	{
		// Token: 0x17000116 RID: 278
		// (get) Token: 0x060007F1 RID: 2033 RVA: 0x000412C6 File Offset: 0x0003F8C6
		private static ResourceManager ResourceManager
		{
			get
			{
				return SRID.ResourceManager;
			}
		}

		// Token: 0x060007F2 RID: 2034 RVA: 0x000312DA File Offset: 0x0002F8DA
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static bool UsingResourceKeys()
		{
			return false;
		}

		// Token: 0x060007F3 RID: 2035 RVA: 0x000412D0 File Offset: 0x0003F8D0
		internal static string GetResourceString(string resourceKey, string defaultString)
		{
			string text = null;
			try
			{
				text = SR.ResourceManager.GetString(resourceKey);
			}
			catch (MissingManifestResourceException)
			{
			}
			if (defaultString != null && resourceKey.Equals(text, StringComparison.Ordinal))
			{
				return defaultString;
			}
			return text;
		}

		// Token: 0x060007F4 RID: 2036 RVA: 0x00041310 File Offset: 0x0003F910
		internal static string Format(string resourceFormat, params object[] args)
		{
			if (args == null)
			{
				return resourceFormat;
			}
			if (SR.UsingResourceKeys())
			{
				return resourceFormat + string.Join(", ", args);
			}
			return string.Format(resourceFormat, args);
		}

		// Token: 0x060007F5 RID: 2037 RVA: 0x00041337 File Offset: 0x0003F937
		internal static string Format(string resourceFormat, object p1)
		{
			if (SR.UsingResourceKeys())
			{
				return string.Join(", ", new object[]
				{
					resourceFormat,
					p1
				});
			}
			return string.Format(resourceFormat, p1);
		}

		// Token: 0x060007F6 RID: 2038 RVA: 0x00041360 File Offset: 0x0003F960
		internal static string Format(string resourceFormat, object p1, object p2)
		{
			if (SR.UsingResourceKeys())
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

		// Token: 0x060007F7 RID: 2039 RVA: 0x0004138E File Offset: 0x0003F98E
		internal static string Format(string resourceFormat, object p1, object p2, object p3)
		{
			if (SR.UsingResourceKeys())
			{
				return string.Join(", ", new object[]
				{
					resourceFormat,
					p1,
					p2,
					p3
				});
			}
			return string.Format(resourceFormat, p1, p2, p3);
		}

		// Token: 0x060007F8 RID: 2040 RVA: 0x000413C1 File Offset: 0x0003F9C1
		public static string Get(string name)
		{
			return SR.GetResourceString(name, null);
		}

		// Token: 0x060007F9 RID: 2041 RVA: 0x000413CA File Offset: 0x0003F9CA
		public static string Get(string name, params object[] args)
		{
			return SR.Format(SR.GetResourceString(name, null), args);
		}
	}
}
