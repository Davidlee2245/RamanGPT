using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Media;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.Settings.Dialog;
using dnSpy.Contracts.Settings.Fonts;
using dnSpy.Contracts.Settings.FontsAndColors;
using dnSpy.Properties;

namespace dnSpy.MainApp.Settings
{
	// Token: 0x020002C5 RID: 709
	internal sealed class FontAppSettingsPage : AppSettingsPage
	{
		// Token: 0x170007AB RID: 1963
		// (get) Token: 0x06001842 RID: 6210 RVA: 0x000607BC File Offset: 0x0005E9BC
		public override Guid ParentGuid
		{
			get
			{
				return new Guid("66B8E553-3961-4B0D-8948-F399FA78A809");
			}
		}

		// Token: 0x170007AC RID: 1964
		// (get) Token: 0x06001843 RID: 6211 RVA: 0x000607C8 File Offset: 0x0005E9C8
		public override Guid Guid
		{
			get
			{
				return new Guid("915F7258-1441-4F80-9DB2-6DF6948C2E09");
			}
		}

		// Token: 0x170007AD RID: 1965
		// (get) Token: 0x06001844 RID: 6212 RVA: 0x000607D4 File Offset: 0x0005E9D4
		public override double Order
		{
			get
			{
				return 1000.0;
			}
		}

		// Token: 0x170007AE RID: 1966
		// (get) Token: 0x06001845 RID: 6213 RVA: 0x000607DF File Offset: 0x0005E9DF
		public override string Title
		{
			get
			{
				return dnSpy_Resources.FontSettings;
			}
		}

		// Token: 0x170007AF RID: 1967
		// (get) Token: 0x06001846 RID: 6214 RVA: 0x000607E6 File Offset: 0x0005E9E6
		public override object UIObject
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170007B0 RID: 1968
		// (get) Token: 0x06001847 RID: 6215 RVA: 0x000607E9 File Offset: 0x0005E9E9
		public ObservableCollection<FontAndColorOptionsVM> FontAndColorOptions { get; }

		// Token: 0x170007B1 RID: 1969
		// (get) Token: 0x06001848 RID: 6216 RVA: 0x000607F1 File Offset: 0x0005E9F1
		// (set) Token: 0x06001849 RID: 6217 RVA: 0x000607F9 File Offset: 0x0005E9F9
		public FontAndColorOptionsVM SelectedFontAndColorOptions
		{
			get
			{
				return this.selectedFontAndColorOptions;
			}
			set
			{
				if (this.selectedFontAndColorOptions != value)
				{
					this.selectedFontAndColorOptions = value;
					base.OnPropertyChanged("SelectedFontAndColorOptions");
				}
			}
		}

		// Token: 0x0600184A RID: 6218 RVA: 0x00060818 File Offset: 0x0005EA18
		public FontAppSettingsPage(FontAndColorOptions[] options, FontAppSettingsPageOptions fontAppSettingsPageOptions)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			this.fontAppSettingsPageOptions = fontAppSettingsPageOptions;
			this.allFonts = new FontCollection();
			this.monospacedFonts = new FontCollection();
			this.FontAndColorOptions = new ObservableCollection<FontAndColorOptionsVM>(from a in options.OrderBy((FontAndColorOptions a) => a.DisplayName, StringComparer.CurrentCultureIgnoreCase)
			select new FontAndColorOptionsVM(a, this.GetFontCollection(a.FontOption.FontType)));
			this.SelectedFontAndColorOptions = ((fontAppSettingsPageOptions.SelectedIndex < this.FontAndColorOptions.Count) ? this.FontAndColorOptions[fontAppSettingsPageOptions.SelectedIndex] : this.GetBestFontAndColorOptions());
			Task.Factory.StartNew<FontFamilyVM[]>(() => (from a in (from a in Fonts.SystemFontFamilies
			where !FontUtilities.IsSymbol(a)
			select a).OrderBy((FontFamily a) => a.Source, StringComparer.CurrentCultureIgnoreCase)
			select new FontFamilyVM(a)).ToArray<FontFamilyVM>()).ContinueWith(delegate(Task<FontFamilyVM[]> t)
			{
				AggregateException exception = t.Exception;
				if (!t.IsCanceled && !t.IsFaulted)
				{
					this.allFonts.FontFamilies = t.Result;
					this.monospacedFonts.FontFamilies = (from a in t.Result
					where FontUtilities.IsMonospacedFont(a.FontFamily)
					select a).ToArray<FontFamilyVM>();
				}
			}, CancellationToken.None, TaskContinuationOptions.None, TaskScheduler.FromCurrentSynchronizationContext());
		}

		// Token: 0x0600184B RID: 6219 RVA: 0x00060914 File Offset: 0x0005EB14
		private FontAndColorOptionsVM GetBestFontAndColorOptions()
		{
			return this.FontAndColorOptions.FirstOrDefault((FontAndColorOptionsVM a) => a.Name == "text") ?? this.FontAndColorOptions.FirstOrDefault<FontAndColorOptionsVM>();
		}

		// Token: 0x0600184C RID: 6220 RVA: 0x0006094F File Offset: 0x0005EB4F
		private FontCollection GetFontCollection(FontType fontType)
		{
			switch (fontType)
			{
			default:
				return this.allFonts;
			case FontType.HexEditor:
			case FontType.Monospaced:
				return this.monospacedFonts;
			}
		}

		// Token: 0x0600184D RID: 6221 RVA: 0x00060974 File Offset: 0x0005EB74
		public override void OnApply()
		{
			foreach (FontAndColorOptionsVM fontAndColorOptionsVM in this.FontAndColorOptions)
			{
				fontAndColorOptionsVM.OnApply();
			}
		}

		// Token: 0x0600184E RID: 6222 RVA: 0x000609C0 File Offset: 0x0005EBC0
		public override void OnClosed()
		{
			this.fontAppSettingsPageOptions.SelectedIndex = this.FontAndColorOptions.IndexOf(this.SelectedFontAndColorOptions);
			foreach (FontAndColorOptionsVM fontAndColorOptionsVM in this.FontAndColorOptions)
			{
				fontAndColorOptionsVM.OnClosed();
			}
		}

		// Token: 0x0400092B RID: 2347
		private FontAndColorOptionsVM selectedFontAndColorOptions;

		// Token: 0x0400092C RID: 2348
		private readonly FontAppSettingsPageOptions fontAppSettingsPageOptions;

		// Token: 0x0400092D RID: 2349
		private readonly FontCollection allFonts;

		// Token: 0x0400092E RID: 2350
		private readonly FontCollection monospacedFonts;
	}
}
