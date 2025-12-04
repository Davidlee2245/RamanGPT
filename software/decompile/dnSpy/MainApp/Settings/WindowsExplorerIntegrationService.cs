using System;
using System.ComponentModel.Composition;
using System.IO;
using System.Reflection;
using System.Security;
using dnSpy.Contracts.App;
using dnSpy.Properties;
using Microsoft.Win32;

namespace dnSpy.MainApp.Settings
{
	// Token: 0x020002CD RID: 717
	[Export(typeof(IWindowsExplorerIntegrationService))]
	internal sealed class WindowsExplorerIntegrationService : IWindowsExplorerIntegrationService
	{
		// Token: 0x06001887 RID: 6279 RVA: 0x000611AE File Offset: 0x0005F3AE
		[ImportingConstructor]
		private WindowsExplorerIntegrationService(IMessageBoxService messageBoxService)
		{
			this.messageBoxService = messageBoxService;
		}

		// Token: 0x170007CB RID: 1995
		// (get) Token: 0x06001888 RID: 6280 RVA: 0x000611C0 File Offset: 0x0005F3C0
		// (set) Token: 0x06001889 RID: 6281 RVA: 0x000612C0 File Offset: 0x0005F4C0
		public bool? WindowsExplorerIntegration
		{
			get
			{
				int count = 0;
				try
				{
					foreach (string ext in WindowsExplorerIntegrationService.openExtensions)
					{
						string name;
						using (RegistryKey key = Registry.CurrentUser.OpenSubKey("Software\\Classes\\." + ext))
						{
							name = ((key == null) ? null : (key.GetValue(string.Empty) as string));
						}
						if (!string.IsNullOrEmpty(name))
						{
							using (RegistryKey key2 = Registry.CurrentUser.OpenSubKey("Software\\Classes\\" + name + "\\shell\\" + WindowsExplorerIntegrationService.EXPLORER_MENU_TEXT))
							{
								if (key2 != null)
								{
									count++;
								}
							}
						}
					}
				}
				catch
				{
				}
				if (count == WindowsExplorerIntegrationService.openExtensions.Length)
				{
					return new bool?(true);
				}
				if (count != 0)
				{
					return null;
				}
				return new bool?(false);
			}
			set
			{
				if (value == null)
				{
					return;
				}
				bool enabled = value.Value;
				string path = Assembly.GetEntryAssembly().Location;
				path = Path.ChangeExtension(path, "exe");
				if (!File.Exists(path))
				{
					string baseDir = Path.GetDirectoryName(Path.GetDirectoryName(path));
					if (baseDir != null)
					{
						path = Path.Combine(baseDir, Path.GetFileName(path));
					}
				}
				if (!File.Exists(path))
				{
					this.messageBoxService.Show("Cannot locate dnSpy!", MsgBoxButton.OK, null);
					return;
				}
				path = "\"" + path + "\" -- \"%1\"";
				try
				{
					string[] array = WindowsExplorerIntegrationService.openExtensions;
					int i = 0;
					while (i < array.Length)
					{
						string ext = array[i];
						string name;
						using (RegistryKey key = Registry.CurrentUser.OpenSubKey("Software\\Classes\\." + ext))
						{
							name = (((key != null) ? key.GetValue(string.Empty) : null) as string);
						}
						if (!string.IsNullOrEmpty(name))
						{
							goto IL_128;
						}
						if (enabled)
						{
							using (RegistryKey key2 = Registry.CurrentUser.CreateSubKey("Software\\Classes\\." + ext))
							{
								key2.SetValue(string.Empty, name = string.Format(ext + "file", Array.Empty<object>()));
							}
							goto IL_128;
						}
						IL_196:
						i++;
						continue;
						IL_128:
						using (RegistryKey key3 = Registry.CurrentUser.CreateSubKey("Software\\Classes\\" + name + "\\shell"))
						{
							if (enabled)
							{
								using (RegistryKey cmdKey = key3.CreateSubKey(WindowsExplorerIntegrationService.EXPLORER_MENU_TEXT + "\\command"))
								{
									cmdKey.SetValue("", path);
									goto IL_188;
								}
							}
							key3.DeleteSubKeyTree(WindowsExplorerIntegrationService.EXPLORER_MENU_TEXT, false);
							IL_188:;
						}
						goto IL_196;
					}
				}
				catch (UnauthorizedAccessException)
				{
					this.messageBoxService.Show("Cannot obtain access to registry!", MsgBoxButton.OK, null);
				}
				catch (SecurityException)
				{
					this.messageBoxService.Show("Cannot obtain access to registry!", MsgBoxButton.OK, null);
				}
				catch (Exception ex)
				{
					this.messageBoxService.Show("Cannot add context menu item!" + Environment.NewLine + ex.ToString(), MsgBoxButton.OK, null);
				}
			}
		}

		// Token: 0x0400094B RID: 2379
		private static readonly string EXPLORER_MENU_TEXT = dnSpy_Resources.ExplorerOpenWithDnSpy;

		// Token: 0x0400094C RID: 2380
		private static readonly string[] openExtensions = new string[]
		{
			"exe",
			"dll",
			"netmodule",
			"winmd"
		};

		// Token: 0x0400094D RID: 2381
		private readonly IMessageBoxService messageBoxService;
	}
}
