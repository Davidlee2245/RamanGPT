using System;
using System.Collections.Specialized;
using System.Configuration;
using MS.Internal.PresentationCore;

namespace System.Windows
{
	// Token: 0x02000427 RID: 1063
	public static class CoreCompatibilityPreferences
	{
		// Token: 0x06002DCC RID: 11724 RVA: 0x0012593C File Offset: 0x00123F3C
		static CoreCompatibilityPreferences()
		{
			NameValueCollection nameValueCollection = null;
			try
			{
				nameValueCollection = ConfigurationManager.AppSettings;
			}
			catch (ConfigurationErrorsException)
			{
			}
			if (nameValueCollection != null)
			{
				CoreCompatibilityPreferences.SetIncludeAllInkInBoundingBoxFromAppSettings(nameValueCollection);
				CoreCompatibilityPreferences.SetEnableMultiMonitorDisplayClippingFromAppSettings(nameValueCollection);
			}
		}

		// Token: 0x170008AC RID: 2220
		// (get) Token: 0x06002DCD RID: 11725 RVA: 0x00087B3A File Offset: 0x0008613A
		internal static bool TargetsAtLeast_Desktop_V4_5
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170008AD RID: 2221
		// (get) Token: 0x06002DCE RID: 11726 RVA: 0x00125998 File Offset: 0x00123F98
		// (set) Token: 0x06002DCF RID: 11727 RVA: 0x001259A0 File Offset: 0x00123FA0
		public static bool IsAltKeyRequiredInAccessKeyDefaultScope
		{
			get
			{
				return CoreCompatibilityPreferences._isAltKeyRequiredInAccessKeyDefaultScope;
			}
			set
			{
				object lockObject = CoreCompatibilityPreferences._lockObject;
				lock (lockObject)
				{
					if (CoreCompatibilityPreferences._isSealed)
					{
						throw new InvalidOperationException(SR.Get("CompatibilityPreferencesSealed", new object[]
						{
							"IsAltKeyRequiredInAccessKeyDefaultScope",
							"CoreCompatibilityPreferences"
						}));
					}
					CoreCompatibilityPreferences._isAltKeyRequiredInAccessKeyDefaultScope = value;
				}
			}
		}

		// Token: 0x06002DD0 RID: 11728 RVA: 0x00125A0C File Offset: 0x0012400C
		internal static bool GetIsAltKeyRequiredInAccessKeyDefaultScope()
		{
			CoreCompatibilityPreferences.Seal();
			return CoreCompatibilityPreferences.IsAltKeyRequiredInAccessKeyDefaultScope;
		}

		// Token: 0x170008AE RID: 2222
		// (get) Token: 0x06002DD1 RID: 11729 RVA: 0x00125A18 File Offset: 0x00124018
		// (set) Token: 0x06002DD2 RID: 11730 RVA: 0x00125A20 File Offset: 0x00124020
		internal static bool IncludeAllInkInBoundingBox
		{
			get
			{
				return CoreCompatibilityPreferences._includeAllInkInBoundingBox;
			}
			set
			{
				object lockObject = CoreCompatibilityPreferences._lockObject;
				lock (lockObject)
				{
					if (CoreCompatibilityPreferences._isSealed)
					{
						throw new InvalidOperationException(SR.Get("CompatibilityPreferencesSealed", new object[]
						{
							"IncludeAllInkInBoundingBox",
							"CoreCompatibilityPreferences"
						}));
					}
					CoreCompatibilityPreferences._includeAllInkInBoundingBox = value;
				}
			}
		}

		// Token: 0x06002DD3 RID: 11731 RVA: 0x00125A8C File Offset: 0x0012408C
		internal static bool GetIncludeAllInkInBoundingBox()
		{
			CoreCompatibilityPreferences.Seal();
			return CoreCompatibilityPreferences.IncludeAllInkInBoundingBox;
		}

		// Token: 0x06002DD4 RID: 11732 RVA: 0x00125A98 File Offset: 0x00124098
		private static void SetIncludeAllInkInBoundingBoxFromAppSettings(NameValueCollection appSettings)
		{
			bool includeAllInkInBoundingBox;
			if (bool.TryParse(appSettings["IncludeAllInkInBoundingBox"], out includeAllInkInBoundingBox))
			{
				CoreCompatibilityPreferences.IncludeAllInkInBoundingBox = includeAllInkInBoundingBox;
			}
		}

		// Token: 0x170008AF RID: 2223
		// (get) Token: 0x06002DD5 RID: 11733 RVA: 0x00125ABF File Offset: 0x001240BF
		// (set) Token: 0x06002DD6 RID: 11734 RVA: 0x00125AC8 File Offset: 0x001240C8
		public static bool? EnableMultiMonitorDisplayClipping
		{
			get
			{
				return CoreCompatibilityPreferences.GetEnableMultiMonitorDisplayClipping();
			}
			set
			{
				object lockObject = CoreCompatibilityPreferences._lockObject;
				lock (lockObject)
				{
					if (CoreCompatibilityPreferences._isSealed)
					{
						throw new InvalidOperationException(SR.Get("CompatibilityPreferencesSealed", new object[]
						{
							"DisableMultimonDisplayClipping",
							"CoreCompatibilityPreferences"
						}));
					}
					CoreCompatibilityPreferences._enableMultiMonitorDisplayClipping = value;
				}
			}
		}

		// Token: 0x06002DD7 RID: 11735 RVA: 0x00125B34 File Offset: 0x00124134
		internal static bool? GetEnableMultiMonitorDisplayClipping()
		{
			CoreCompatibilityPreferences.Seal();
			return CoreCompatibilityPreferences._enableMultiMonitorDisplayClipping;
		}

		// Token: 0x06002DD8 RID: 11736 RVA: 0x00125B40 File Offset: 0x00124140
		private static void SetEnableMultiMonitorDisplayClippingFromAppSettings(NameValueCollection appSettings)
		{
			bool value;
			if (bool.TryParse(appSettings["EnableMultiMonitorDisplayClipping"], out value))
			{
				CoreCompatibilityPreferences.EnableMultiMonitorDisplayClipping = new bool?(value);
			}
		}

		// Token: 0x06002DD9 RID: 11737 RVA: 0x00125B6C File Offset: 0x0012416C
		private static void Seal()
		{
			if (!CoreCompatibilityPreferences._isSealed)
			{
				object lockObject = CoreCompatibilityPreferences._lockObject;
				lock (lockObject)
				{
					CoreCompatibilityPreferences._isSealed = true;
				}
			}
		}

		// Token: 0x04001E87 RID: 7815
		private static bool _isAltKeyRequiredInAccessKeyDefaultScope = false;

		// Token: 0x04001E88 RID: 7816
		private static bool _includeAllInkInBoundingBox = true;

		// Token: 0x04001E89 RID: 7817
		private static bool? _enableMultiMonitorDisplayClipping = null;

		// Token: 0x04001E8A RID: 7818
		private static bool _isSealed;

		// Token: 0x04001E8B RID: 7819
		private static object _lockObject = new object();
	}
}
