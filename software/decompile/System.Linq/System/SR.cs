using System;
using System.Resources;
using FxResources.System.Linq;

namespace System
{
	// Token: 0x02000007 RID: 7
	internal static class SR
	{
		// Token: 0x06000006 RID: 6 RVA: 0x00009401 File Offset: 0x00008401
		private static bool UsingResourceKeys()
		{
			return System.SR.s_usingResourceKeys;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00009408 File Offset: 0x00008408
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

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000008 RID: 8 RVA: 0x00009458 File Offset: 0x00008458
		internal static ResourceManager ResourceManager
		{
			get
			{
				ResourceManager result;
				if ((result = System.SR.s_resourceManager) == null)
				{
					result = (System.SR.s_resourceManager = new ResourceManager(typeof(FxResources.System.Linq.SR)));
				}
				return result;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000009 RID: 9 RVA: 0x00009478 File Offset: 0x00008478
		internal static string EmptyEnumerable
		{
			get
			{
				return System.SR.GetResourceString("EmptyEnumerable", null);
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600000A RID: 10 RVA: 0x00009485 File Offset: 0x00008485
		internal static string MoreThanOneElement
		{
			get
			{
				return System.SR.GetResourceString("MoreThanOneElement", null);
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000B RID: 11 RVA: 0x00009492 File Offset: 0x00008492
		internal static string MoreThanOneMatch
		{
			get
			{
				return System.SR.GetResourceString("MoreThanOneMatch", null);
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000C RID: 12 RVA: 0x0000949F File Offset: 0x0000849F
		internal static string NoElements
		{
			get
			{
				return System.SR.GetResourceString("NoElements", null);
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000D RID: 13 RVA: 0x000094AC File Offset: 0x000084AC
		internal static string NoMatch
		{
			get
			{
				return System.SR.GetResourceString("NoMatch", null);
			}
		}

		// Token: 0x0600000E RID: 14 RVA: 0x000094BC File Offset: 0x000084BC
		// Note: this type is marked as 'beforefieldinit'.
		static SR()
		{
			bool flag;
			System.SR.s_usingResourceKeys = (AppContext.TryGetSwitch("System.Resources.UseSystemResourceKeys", out flag) && flag);
		}

		// Token: 0x04000004 RID: 4
		private static readonly bool s_usingResourceKeys;

		// Token: 0x04000005 RID: 5
		private static ResourceManager s_resourceManager;
	}
}
