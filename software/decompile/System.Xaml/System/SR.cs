using System;
using System.Resources;
using System.Runtime.CompilerServices;

namespace System
{
	// Token: 0x02000003 RID: 3
	internal static class SR
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00019AAC File Offset: 0x000188AC
		public static string Get(string name)
		{
			return SR.GetResourceString(name, null);
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00019AB5 File Offset: 0x000188B5
		public static string Get(string name, params object[] args)
		{
			return SR.Format(SR.GetResourceString(name, null), args);
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000003 RID: 3 RVA: 0x00019AC4 File Offset: 0x000188C4
		private static ResourceManager ResourceManager
		{
			get
			{
				return SRID.ResourceManager;
			}
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00019ACB File Offset: 0x000188CB
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static bool UsingResourceKeys()
		{
			return false;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00019AD0 File Offset: 0x000188D0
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

		// Token: 0x06000006 RID: 6 RVA: 0x00019B10 File Offset: 0x00018910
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

		// Token: 0x06000007 RID: 7 RVA: 0x00019B37 File Offset: 0x00018937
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

		// Token: 0x06000008 RID: 8 RVA: 0x00019B60 File Offset: 0x00018960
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

		// Token: 0x06000009 RID: 9 RVA: 0x00019B8E File Offset: 0x0001898E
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
	}
}
