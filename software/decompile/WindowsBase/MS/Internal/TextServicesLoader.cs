using System;
using System.Threading;
using Microsoft.Win32;
using MS.Internal.WindowsBase;
using MS.Win32;

namespace MS.Internal
{
	// Token: 0x02000060 RID: 96
	[FriendAccessAllowed]
	internal class TextServicesLoader
	{
		// Token: 0x06000448 RID: 1096 RVA: 0x00022FCE File Offset: 0x000215CE
		private TextServicesLoader()
		{
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x00032448 File Offset: 0x00030A48
		internal static UnsafeNativeMethods.ITfThreadMgr Load()
		{
			Invariant.Assert(Thread.CurrentThread.GetApartmentState() == ApartmentState.STA, "Load called on MTA thread!");
			UnsafeNativeMethods.ITfThreadMgr result;
			if (TextServicesLoader.ServicesInstalled && UnsafeNativeMethods.TF_CreateThreadMgr(out result) == 0)
			{
				return result;
			}
			return null;
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x0600044A RID: 1098 RVA: 0x00032480 File Offset: 0x00030A80
		internal static bool ServicesInstalled
		{
			get
			{
				object obj = TextServicesLoader.s_servicesInstalledLock;
				lock (obj)
				{
					if (TextServicesLoader.s_servicesInstalled == TextServicesLoader.InstallState.Unknown)
					{
						TextServicesLoader.s_servicesInstalled = (TextServicesLoader.TIPsWantToRun() ? TextServicesLoader.InstallState.Installed : TextServicesLoader.InstallState.NotInstalled);
					}
				}
				return TextServicesLoader.s_servicesInstalled == TextServicesLoader.InstallState.Installed;
			}
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x000324D8 File Offset: 0x00030AD8
		private static bool TIPsWantToRun()
		{
			RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\CTF", false);
			if (registryKey != null)
			{
				object value = registryKey.GetValue("Disable Thread Input Manager");
				if (value is int && (int)value != 0)
				{
					return false;
				}
			}
			return TextServicesLoader.IterateSubKeys(Registry.LocalMachine, "SOFTWARE\\Microsoft\\CTF\\TIP", new TextServicesLoader.IterateHandler(TextServicesLoader.SingleTIPWantsToRun), true) == TextServicesLoader.EnableState.Enabled;
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x00032538 File Offset: 0x00030B38
		private static TextServicesLoader.EnableState SingleTIPWantsToRun(RegistryKey keyLocalMachine, string subKeyName, bool localMachine)
		{
			if (subKeyName.Length != 38)
			{
				return TextServicesLoader.EnableState.Disabled;
			}
			TextServicesLoader.EnableState enableState = TextServicesLoader.IterateSubKeys(Registry.CurrentUser, "SOFTWARE\\Microsoft\\CTF\\TIP\\" + subKeyName + "\\LanguageProfile", new TextServicesLoader.IterateHandler(TextServicesLoader.IsLangidEnabled), false);
			if (enableState == TextServicesLoader.EnableState.None || enableState == TextServicesLoader.EnableState.Error)
			{
				enableState = TextServicesLoader.IterateSubKeys(keyLocalMachine, subKeyName + "\\LanguageProfile", new TextServicesLoader.IterateHandler(TextServicesLoader.IsLangidEnabled), true);
				if (enableState == TextServicesLoader.EnableState.None)
				{
					enableState = TextServicesLoader.EnableState.Enabled;
				}
			}
			return enableState;
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x000325A6 File Offset: 0x00030BA6
		private static TextServicesLoader.EnableState IsLangidEnabled(RegistryKey key, string subKeyName, bool localMachine)
		{
			if (subKeyName.Length != 10)
			{
				return TextServicesLoader.EnableState.Error;
			}
			return TextServicesLoader.IterateSubKeys(key, subKeyName, new TextServicesLoader.IterateHandler(TextServicesLoader.IsAssemblyEnabled), localMachine);
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x000325C8 File Offset: 0x00030BC8
		private static TextServicesLoader.EnableState IsAssemblyEnabled(RegistryKey key, string subKeyName, bool localMachine)
		{
			if (subKeyName.Length != 38)
			{
				return TextServicesLoader.EnableState.Error;
			}
			RegistryKey registryKey = key.OpenSubKey(subKeyName);
			if (registryKey == null)
			{
				return TextServicesLoader.EnableState.Error;
			}
			object value = registryKey.GetValue("Enable");
			if (!(value is int))
			{
				return TextServicesLoader.EnableState.None;
			}
			if ((int)value != 0)
			{
				return TextServicesLoader.EnableState.Enabled;
			}
			return TextServicesLoader.EnableState.Disabled;
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x00032610 File Offset: 0x00030C10
		private static TextServicesLoader.EnableState IterateSubKeys(RegistryKey keyBase, string subKey, TextServicesLoader.IterateHandler handler, bool localMachine)
		{
			RegistryKey registryKey = keyBase.OpenSubKey(subKey, false);
			if (registryKey == null)
			{
				return TextServicesLoader.EnableState.Error;
			}
			string[] subKeyNames = registryKey.GetSubKeyNames();
			TextServicesLoader.EnableState enableState = TextServicesLoader.EnableState.Error;
			foreach (string subKeyName in subKeyNames)
			{
				switch (handler(registryKey, subKeyName, localMachine))
				{
				case TextServicesLoader.EnableState.None:
					if (localMachine)
					{
						return TextServicesLoader.EnableState.None;
					}
					if (enableState == TextServicesLoader.EnableState.Error)
					{
						enableState = TextServicesLoader.EnableState.None;
					}
					break;
				case TextServicesLoader.EnableState.Enabled:
					return TextServicesLoader.EnableState.Enabled;
				case TextServicesLoader.EnableState.Disabled:
					enableState = TextServicesLoader.EnableState.Disabled;
					break;
				}
			}
			return enableState;
		}

		// Token: 0x040008B9 RID: 2233
		private const int CLSIDLength = 38;

		// Token: 0x040008BA RID: 2234
		private const int LANGIDLength = 10;

		// Token: 0x040008BB RID: 2235
		private static TextServicesLoader.InstallState s_servicesInstalled = TextServicesLoader.InstallState.Unknown;

		// Token: 0x040008BC RID: 2236
		private static object s_servicesInstalledLock = new object();

		// Token: 0x020002DB RID: 731
		private enum EnableState
		{
			// Token: 0x04001970 RID: 6512
			Error,
			// Token: 0x04001971 RID: 6513
			None,
			// Token: 0x04001972 RID: 6514
			Enabled,
			// Token: 0x04001973 RID: 6515
			Disabled
		}

		// Token: 0x020002DC RID: 732
		// (Invoke) Token: 0x0600155E RID: 5470
		private delegate TextServicesLoader.EnableState IterateHandler(RegistryKey key, string subKeyName, bool localMachine);

		// Token: 0x020002DD RID: 733
		private enum InstallState
		{
			// Token: 0x04001975 RID: 6517
			Unknown,
			// Token: 0x04001976 RID: 6518
			Installed,
			// Token: 0x04001977 RID: 6519
			NotInstalled
		}
	}
}
