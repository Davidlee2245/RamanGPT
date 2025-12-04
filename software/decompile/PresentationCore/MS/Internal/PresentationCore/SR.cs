using System;
using System.Resources;
using System.Runtime.CompilerServices;

namespace MS.Internal.PresentationCore
{
	// Token: 0x02000082 RID: 130
	internal static class SR
	{
		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000140 RID: 320 RVA: 0x000864ED File Offset: 0x00084AED
		private static ResourceManager ResourceManager
		{
			get
			{
				return SRID.ResourceManager;
			}
		}

		// Token: 0x06000141 RID: 321 RVA: 0x000864F4 File Offset: 0x00084AF4
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static bool UsingResourceKeys()
		{
			return false;
		}

		// Token: 0x06000142 RID: 322 RVA: 0x000864F8 File Offset: 0x00084AF8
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

		// Token: 0x06000143 RID: 323 RVA: 0x00086538 File Offset: 0x00084B38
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

		// Token: 0x06000144 RID: 324 RVA: 0x0008655F File Offset: 0x00084B5F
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

		// Token: 0x06000145 RID: 325 RVA: 0x00086588 File Offset: 0x00084B88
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

		// Token: 0x06000146 RID: 326 RVA: 0x000865B6 File Offset: 0x00084BB6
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

		// Token: 0x06000147 RID: 327 RVA: 0x000865E9 File Offset: 0x00084BE9
		public static string Get(string name)
		{
			return SR.GetResourceString(name, null);
		}

		// Token: 0x06000148 RID: 328 RVA: 0x000865F2 File Offset: 0x00084BF2
		public static string Get(string name, params object[] args)
		{
			return SR.Format(SR.GetResourceString(name, null), args);
		}
	}
}
