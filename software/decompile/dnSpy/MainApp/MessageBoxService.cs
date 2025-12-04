using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Settings;
using dnSpy.Properties;

namespace dnSpy.MainApp
{
	// Token: 0x020002B3 RID: 691
	[Export]
	[Export(typeof(IMessageBoxService))]
	internal sealed class MessageBoxService : IMessageBoxService
	{
		// Token: 0x1700079B RID: 1947
		// (get) Token: 0x060017E4 RID: 6116 RVA: 0x0005F662 File Offset: 0x0005D862
		public bool CanEnableAllWarnings
		{
			get
			{
				return this.ignoredMessages.Count > 0;
			}
		}

		// Token: 0x060017E5 RID: 6117 RVA: 0x0005F672 File Offset: 0x0005D872
		[ImportingConstructor]
		private MessageBoxService(IAppWindow appWindow, ISettingsService settingsService)
		{
			this.appWindow = appWindow;
			this.settingsService = settingsService;
			this.ignoredMessages = new HashSet<Guid>();
			this.ReadSettings();
		}

		// Token: 0x060017E6 RID: 6118 RVA: 0x0005F69C File Offset: 0x0005D89C
		private void ReadSettings()
		{
			ISettingsSection[] array = this.settingsService.GetOrCreateSection(MessageBoxService.SETTINGS_GUID).SectionsWithName("Ignored");
			for (int i = 0; i < array.Length; i++)
			{
				Guid guid;
				if (Guid.TryParse(array[i].Attribute<string>("id"), out guid))
				{
					this.ignoredMessages.Add(guid);
				}
			}
		}

		// Token: 0x060017E7 RID: 6119 RVA: 0x0005F6F5 File Offset: 0x0005D8F5
		public void EnableAllWarnings()
		{
			this.ignoredMessages.Clear();
			this.SaveSettings();
		}

		// Token: 0x060017E8 RID: 6120 RVA: 0x0005F708 File Offset: 0x0005D908
		private void SaveSettings()
		{
			ISettingsSection sect = this.settingsService.RecreateSection(MessageBoxService.SETTINGS_GUID);
			foreach (Guid id in this.ignoredMessages)
			{
				sect.CreateSection("Ignored").Attribute<Guid>("id", id);
			}
		}

		// Token: 0x060017E9 RID: 6121 RVA: 0x0005F77C File Offset: 0x0005D97C
		public MsgBoxButton? ShowIgnorableMessage(Guid guid, string message, MsgBoxButton buttons, Window ownerWindow)
		{
			if (this.ignoredMessages.Contains(guid))
			{
				return null;
			}
			MsgBoxDlg win;
			MsgBoxVM vm;
			this.Create(message, buttons, true, ownerWindow, out win, out vm);
			win.ShowDialog();
			if (win.ClickedButton != MsgBoxButton.None && vm.DontShowAgain)
			{
				this.ignoredMessages.Add(guid);
				this.SaveSettings();
			}
			return new MsgBoxButton?(win.ClickedButton);
		}

		// Token: 0x060017EA RID: 6122 RVA: 0x0005F7E8 File Offset: 0x0005D9E8
		public MsgBoxButton Show(string message, MsgBoxButton buttons, Window ownerWindow)
		{
			MsgBoxDlg win;
			MsgBoxVM vm;
			this.Create(message, buttons, false, ownerWindow, out win, out vm);
			win.ShowDialog();
			return win.ClickedButton;
		}

		// Token: 0x060017EB RID: 6123 RVA: 0x0005F810 File Offset: 0x0005DA10
		public void Show(Exception exception, string msg, Window ownerWindow)
		{
			string msgToShow;
			if (exception != null)
			{
				msgToShow = (msg ?? dnSpy_Resources.ExceptionMessage) + "\n\n" + exception.ToString();
				if (msgToShow.Length > 2048)
				{
					msgToShow = msgToShow.Substring(0, 2048) + "[...]";
				}
			}
			else
			{
				msgToShow = (msg ?? dnSpy_Resources.UnknownError);
			}
			this.Show(msgToShow, MsgBoxButton.OK, ownerWindow);
		}

		// Token: 0x060017EC RID: 6124 RVA: 0x0005F878 File Offset: 0x0005DA78
		private void Create(string message, MsgBoxButton buttons, bool hasDontShowAgain, Window ownerWindow, out MsgBoxDlg win, out MsgBoxVM vm)
		{
			win = new MsgBoxDlg();
			MsgBoxDlg winTmp = win;
			vm = new MsgBoxVM(message, delegate(MsgBoxButton button)
			{
				winTmp.Close(button);
			});
			vm.HasDontShowAgain = hasDontShowAgain;
			vm.HasOKButton = ((buttons & MsgBoxButton.OK) > MsgBoxButton.None);
			vm.HasYesButton = ((buttons & MsgBoxButton.Yes) > MsgBoxButton.None);
			vm.HasNoButton = ((buttons & MsgBoxButton.No) > MsgBoxButton.None);
			vm.HasCancelButton = ((buttons & MsgBoxButton.Cancel) > MsgBoxButton.None);
			win.DataContext = vm;
			win.Owner = (ownerWindow ?? this.appWindow.MainWindow);
			MsgBoxVM vmTmp = vm;
			win.CommandBindings.Add(new CommandBinding(ApplicationCommands.Copy, delegate(object s, ExecutedRoutedEventArgs e)
			{
				MessageBoxService.CopyText(vmTmp);
			}));
		}

		// Token: 0x060017ED RID: 6125 RVA: 0x0005F944 File Offset: 0x0005DB44
		private static void CopyText(MsgBoxVM vm)
		{
			try
			{
				Clipboard.SetText(vm.Message);
			}
			catch (ExternalException)
			{
			}
		}

		// Token: 0x060017EE RID: 6126 RVA: 0x0005F974 File Offset: 0x0005DB74
		public T Ask<T>(string labelMessage, string defaultText, string title, Func<string, T> converter, Func<string, string> verifier, Window ownerWindow)
		{
			AskDlg win = new AskDlg();
			if (converter == null)
			{
				converter = this.CreateDefaultConverter<T>();
			}
			if (verifier == null)
			{
				verifier = this.CreateDefaultVerifier<T>();
			}
			AskVM vm = new AskVM(labelMessage, (string s) => converter(s), verifier);
			vm.Text = (defaultText ?? string.Empty);
			win.DataContext = vm;
			win.Owner = (ownerWindow ?? this.appWindow.MainWindow);
			if (!string.IsNullOrWhiteSpace(title))
			{
				win.Title = title;
			}
			bool? flag = win.ShowDialog();
			bool flag2 = true;
			if (!(flag.GetValueOrDefault() == flag2 & flag != null))
			{
				return default(T);
			}
			return (T)((object)vm.Value);
		}

		// Token: 0x060017EF RID: 6127 RVA: 0x0005FA3C File Offset: 0x0005DC3C
		private Func<string, T> CreateDefaultConverter<T>()
		{
			TypeConverter c = TypeDescriptor.GetConverter(typeof(T));
			return (string s) => (T)((object)c.ConvertFromInvariantString(s));
		}

		// Token: 0x060017F0 RID: 6128 RVA: 0x0005FA63 File Offset: 0x0005DC63
		private Func<string, string> CreateDefaultVerifier<T>()
		{
			TypeConverter c = TypeDescriptor.GetConverter(typeof(T));
			return delegate(string s)
			{
				if (c.IsValid(s))
				{
					return string.Empty;
				}
				return dnSpy_Resources.InvalidInputTextMessageBox;
			};
		}

		// Token: 0x040008FF RID: 2303
		private static readonly Guid SETTINGS_GUID = new Guid("686C5CFB-FF63-4AA5-8C92-E08607AE5146");

		// Token: 0x04000900 RID: 2304
		private const string IGNORED_SECTION = "Ignored";

		// Token: 0x04000901 RID: 2305
		private const string IGNORED_ATTR = "id";

		// Token: 0x04000902 RID: 2306
		private readonly IAppWindow appWindow;

		// Token: 0x04000903 RID: 2307
		private readonly ISettingsService settingsService;

		// Token: 0x04000904 RID: 2308
		private readonly HashSet<Guid> ignoredMessages;
	}
}
