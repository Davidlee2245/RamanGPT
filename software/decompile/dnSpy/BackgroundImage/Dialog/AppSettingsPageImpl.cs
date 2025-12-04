using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using dnSpy.Contracts.BackgroundImage;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.Settings.Dialog;
using dnSpy.Properties;

namespace dnSpy.BackgroundImage.Dialog
{
	// Token: 0x0200075C RID: 1884
	internal sealed class AppSettingsPageImpl : AppSettingsPage
	{
		// Token: 0x17000F92 RID: 3986
		// (get) Token: 0x060038FB RID: 14587 RVA: 0x000DD2E3 File Offset: 0x000DB4E3
		public override Guid Guid
		{
			get
			{
				return new Guid("A36F0A79-E8D0-44C5-8F22-A50B28F6117E");
			}
		}

		// Token: 0x17000F93 RID: 3987
		// (get) Token: 0x060038FC RID: 14588 RVA: 0x000DD2EF File Offset: 0x000DB4EF
		public override double Order
		{
			get
			{
				return 10000.0;
			}
		}

		// Token: 0x17000F94 RID: 3988
		// (get) Token: 0x060038FD RID: 14589 RVA: 0x000DD2FA File Offset: 0x000DB4FA
		public override string Title
		{
			get
			{
				return dnSpy_Resources.BackgroundImageOptDlgTab;
			}
		}

		// Token: 0x17000F95 RID: 3989
		// (get) Token: 0x060038FE RID: 14590 RVA: 0x000DD301 File Offset: 0x000DB501
		public override object UIObject
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000F96 RID: 3990
		// (get) Token: 0x060038FF RID: 14591 RVA: 0x000DD304 File Offset: 0x000DB504
		public ICommand ResetCommand
		{
			get
			{
				return new RelayCommand(delegate(object a)
				{
					this.ResetSettings();
				}, (object a) => this.CanResetSettings);
			}
		}

		// Token: 0x17000F97 RID: 3991
		// (get) Token: 0x06003900 RID: 14592 RVA: 0x000DD323 File Offset: 0x000DB523
		public ICommand PickFilenamesCommand
		{
			get
			{
				return new RelayCommand(delegate(object a)
				{
					this.PickFilenames();
				}, (object a) => this.CanPickFilenames);
			}
		}

		// Token: 0x17000F98 RID: 3992
		// (get) Token: 0x06003901 RID: 14593 RVA: 0x000DD342 File Offset: 0x000DB542
		public ICommand PickDirectoryCommand
		{
			get
			{
				return new RelayCommand(delegate(object a)
				{
					this.PickDirectory();
				}, (object a) => this.CanPickDirectory);
			}
		}

		// Token: 0x17000F99 RID: 3993
		// (get) Token: 0x06003902 RID: 14594 RVA: 0x000DD361 File Offset: 0x000DB561
		// (set) Token: 0x06003903 RID: 14595 RVA: 0x000DD36C File Offset: 0x000DB56C
		public Settings CurrentItem
		{
			get
			{
				return this.currentItem;
			}
			set
			{
				if (this.currentItem != value)
				{
					this.currentItem = value;
					base.OnPropertyChanged("CurrentItem");
					base.OnPropertyChanged("Images");
					base.OnPropertyChanged("IsRandom");
					base.OnPropertyChanged("IsEnabled");
					this.OpacityVM.Value = this.currentItem.RawSettings.Opacity;
					this.HorizontalOffsetVM.Value = this.currentItem.RawSettings.HorizontalOffset;
					this.VerticalOffsetVM.Value = this.currentItem.RawSettings.VerticalOffset;
					this.LeftMarginWidthPercentVM.Value = this.currentItem.RawSettings.LeftMarginWidthPercent;
					this.RightMarginWidthPercentVM.Value = this.currentItem.RawSettings.RightMarginWidthPercent;
					this.TopMarginHeightPercentVM.Value = this.currentItem.RawSettings.TopMarginHeightPercent;
					this.BottomMarginHeightPercentVM.Value = this.currentItem.RawSettings.BottomMarginHeightPercent;
					this.MaxHeightVM.Value = this.currentItem.RawSettings.MaxHeight;
					this.MaxWidthVM.Value = this.currentItem.RawSettings.MaxWidth;
					this.ZoomVM.Value = this.currentItem.RawSettings.Zoom;
					this.IntervalVM.Value = this.currentItem.RawSettings.Interval;
					this.StretchVM.SelectedItem = this.currentItem.RawSettings.Stretch;
					this.StretchDirectionVM.SelectedItem = this.currentItem.RawSettings.StretchDirection;
					this.ImagePlacementVM.SelectedItem = this.currentItem.RawSettings.ImagePlacement;
				}
			}
		}

		// Token: 0x17000F9A RID: 3994
		// (get) Token: 0x06003904 RID: 14596 RVA: 0x000DD541 File Offset: 0x000DB741
		// (set) Token: 0x06003905 RID: 14597 RVA: 0x000DD54E File Offset: 0x000DB74E
		public string Images
		{
			get
			{
				return this.currentItem.Images;
			}
			set
			{
				if (this.currentItem.Images != value)
				{
					this.currentItem.Images = value;
					base.OnPropertyChanged("Images");
				}
			}
		}

		// Token: 0x17000F9B RID: 3995
		// (get) Token: 0x06003906 RID: 14598 RVA: 0x000DD57A File Offset: 0x000DB77A
		// (set) Token: 0x06003907 RID: 14599 RVA: 0x000DD58C File Offset: 0x000DB78C
		public bool IsRandom
		{
			get
			{
				return this.currentItem.RawSettings.IsRandom;
			}
			set
			{
				if (this.currentItem.RawSettings.IsRandom != value)
				{
					this.currentItem.RawSettings.IsRandom = value;
					base.OnPropertyChanged("IsRandom");
				}
			}
		}

		// Token: 0x17000F9C RID: 3996
		// (get) Token: 0x06003908 RID: 14600 RVA: 0x000DD5BD File Offset: 0x000DB7BD
		// (set) Token: 0x06003909 RID: 14601 RVA: 0x000DD5CF File Offset: 0x000DB7CF
		public bool IsEnabled
		{
			get
			{
				return this.currentItem.RawSettings.IsEnabled;
			}
			set
			{
				if (this.currentItem.RawSettings.IsEnabled != value)
				{
					this.currentItem.RawSettings.IsEnabled = value;
					base.OnPropertyChanged("IsEnabled");
				}
			}
		}

		// Token: 0x17000F9D RID: 3997
		// (get) Token: 0x0600390A RID: 14602 RVA: 0x000DD600 File Offset: 0x000DB800
		public DoubleVM OpacityVM
		{
			get
			{
				return this.opacityVM;
			}
		}

		// Token: 0x17000F9E RID: 3998
		// (get) Token: 0x0600390B RID: 14603 RVA: 0x000DD608 File Offset: 0x000DB808
		public DoubleVM HorizontalOffsetVM
		{
			get
			{
				return this.horizontalOffsetVM;
			}
		}

		// Token: 0x17000F9F RID: 3999
		// (get) Token: 0x0600390C RID: 14604 RVA: 0x000DD610 File Offset: 0x000DB810
		public DoubleVM VerticalOffsetVM
		{
			get
			{
				return this.verticalOffsetVM;
			}
		}

		// Token: 0x17000FA0 RID: 4000
		// (get) Token: 0x0600390D RID: 14605 RVA: 0x000DD618 File Offset: 0x000DB818
		public DoubleVM LeftMarginWidthPercentVM
		{
			get
			{
				return this.leftMarginWidthPercentVM;
			}
		}

		// Token: 0x17000FA1 RID: 4001
		// (get) Token: 0x0600390E RID: 14606 RVA: 0x000DD620 File Offset: 0x000DB820
		public DoubleVM RightMarginWidthPercentVM
		{
			get
			{
				return this.rightMarginWidthPercentVM;
			}
		}

		// Token: 0x17000FA2 RID: 4002
		// (get) Token: 0x0600390F RID: 14607 RVA: 0x000DD628 File Offset: 0x000DB828
		public DoubleVM TopMarginHeightPercentVM
		{
			get
			{
				return this.topMarginHeightPercentVM;
			}
		}

		// Token: 0x17000FA3 RID: 4003
		// (get) Token: 0x06003910 RID: 14608 RVA: 0x000DD630 File Offset: 0x000DB830
		public DoubleVM BottomMarginHeightPercentVM
		{
			get
			{
				return this.bottomMarginHeightPercentVM;
			}
		}

		// Token: 0x17000FA4 RID: 4004
		// (get) Token: 0x06003911 RID: 14609 RVA: 0x000DD638 File Offset: 0x000DB838
		public DoubleVM MaxHeightVM
		{
			get
			{
				return this.maxHeightVM;
			}
		}

		// Token: 0x17000FA5 RID: 4005
		// (get) Token: 0x06003912 RID: 14610 RVA: 0x000DD640 File Offset: 0x000DB840
		public DoubleVM MaxWidthVM
		{
			get
			{
				return this.maxWidthVM;
			}
		}

		// Token: 0x17000FA6 RID: 4006
		// (get) Token: 0x06003913 RID: 14611 RVA: 0x000DD648 File Offset: 0x000DB848
		public DoubleVM ZoomVM
		{
			get
			{
				return this.zoomVM;
			}
		}

		// Token: 0x17000FA7 RID: 4007
		// (get) Token: 0x06003914 RID: 14612 RVA: 0x000DD650 File Offset: 0x000DB850
		public DefaultConverterVM<TimeSpan> IntervalVM
		{
			get
			{
				return this.intervalVM;
			}
		}

		// Token: 0x17000FA8 RID: 4008
		// (get) Token: 0x06003915 RID: 14613 RVA: 0x000DD658 File Offset: 0x000DB858
		public EnumListVM StretchVM
		{
			get
			{
				return this.stretchVM;
			}
		}

		// Token: 0x17000FA9 RID: 4009
		// (get) Token: 0x06003916 RID: 14614 RVA: 0x000DD660 File Offset: 0x000DB860
		public EnumListVM StretchDirectionVM
		{
			get
			{
				return this.stretchDirectionVM;
			}
		}

		// Token: 0x17000FAA RID: 4010
		// (get) Token: 0x06003917 RID: 14615 RVA: 0x000DD668 File Offset: 0x000DB868
		public EnumListVM ImagePlacementVM
		{
			get
			{
				return this.imagePlacementVM;
			}
		}

		// Token: 0x17000FAB RID: 4011
		// (get) Token: 0x06003918 RID: 14616 RVA: 0x000DD670 File Offset: 0x000DB870
		public ObservableCollection<Settings> Settings { get; }

		// Token: 0x06003919 RID: 14617 RVA: 0x000DD678 File Offset: 0x000DB878
		public AppSettingsPageImpl(IBackgroundImageSettingsService backgroundImageSettingsService, IPickFilename pickFilename, IPickDirectory pickDirectory, ImageSettingsInfo[] settings)
		{
			AppSettingsPageImpl <>4__this = this;
			if (settings == null)
			{
				throw new ArgumentNullException("settings");
			}
			if (settings.Length == 0)
			{
				throw new ArgumentException();
			}
			IBackgroundImageSettingsService backgroundImageSettingsService2 = backgroundImageSettingsService;
			if (backgroundImageSettingsService2 == null)
			{
				throw new ArgumentNullException("backgroundImageSettingsService");
			}
			this.backgroundImageSettingsService = backgroundImageSettingsService2;
			if (pickFilename == null)
			{
				throw new ArgumentNullException("pickFilename");
			}
			this.pickFilename = pickFilename;
			if (pickDirectory == null)
			{
				throw new ArgumentNullException("pickDirectory");
			}
			this.pickDirectory = pickDirectory;
			this.Settings = new ObservableCollection<Settings>(from a in settings
			orderby a.Lazy.Value.UIOrder
			select new Settings(a));
			this.stretchVM = new EnumListVM(EnumVM.Create(false, typeof(Stretch), Array.Empty<object>()), delegate(int a, int b)
			{
				<>4__this.currentItem.RawSettings.Stretch = (Stretch)<>4__this.stretchVM.SelectedItem;
			});
			this.stretchDirectionVM = new EnumListVM(AppSettingsPageImpl.stretchDirectionList, delegate(int a, int b)
			{
				<>4__this.currentItem.RawSettings.StretchDirection = (StretchDirection)<>4__this.stretchDirectionVM.SelectedItem;
			});
			this.imagePlacementVM = new EnumListVM(AppSettingsPageImpl.imagePlacementList, delegate(int a, int b)
			{
				<>4__this.currentItem.RawSettings.ImagePlacement = (ImagePlacement)<>4__this.imagePlacementVM.SelectedItem;
			});
			this.opacityVM = new DoubleVM(delegate(DataFieldVM a)
			{
				if (!<>4__this.opacityVM.HasError)
				{
					<>4__this.currentItem.RawSettings.Opacity = AppSettingsPageImpl.FilterOpacity(<>4__this.opacityVM.Value);
				}
			});
			this.horizontalOffsetVM = new DoubleVM(delegate(DataFieldVM a)
			{
				if (!<>4__this.horizontalOffsetVM.HasError)
				{
					<>4__this.currentItem.RawSettings.HorizontalOffset = AppSettingsPageImpl.FilterOffset(<>4__this.horizontalOffsetVM.Value);
				}
			});
			this.verticalOffsetVM = new DoubleVM(delegate(DataFieldVM a)
			{
				if (!<>4__this.verticalOffsetVM.HasError)
				{
					<>4__this.currentItem.RawSettings.VerticalOffset = AppSettingsPageImpl.FilterOffset(<>4__this.verticalOffsetVM.Value);
				}
			});
			this.leftMarginWidthPercentVM = new DoubleVM(delegate(DataFieldVM a)
			{
				if (!<>4__this.leftMarginWidthPercentVM.HasError)
				{
					<>4__this.currentItem.RawSettings.LeftMarginWidthPercent = AppSettingsPageImpl.FilterMarginPercent(<>4__this.leftMarginWidthPercentVM.Value);
				}
			});
			this.rightMarginWidthPercentVM = new DoubleVM(delegate(DataFieldVM a)
			{
				if (!<>4__this.rightMarginWidthPercentVM.HasError)
				{
					<>4__this.currentItem.RawSettings.RightMarginWidthPercent = AppSettingsPageImpl.FilterMarginPercent(<>4__this.rightMarginWidthPercentVM.Value);
				}
			});
			this.topMarginHeightPercentVM = new DoubleVM(delegate(DataFieldVM a)
			{
				if (!<>4__this.topMarginHeightPercentVM.HasError)
				{
					<>4__this.currentItem.RawSettings.TopMarginHeightPercent = AppSettingsPageImpl.FilterMarginPercent(<>4__this.topMarginHeightPercentVM.Value);
				}
			});
			this.bottomMarginHeightPercentVM = new DoubleVM(delegate(DataFieldVM a)
			{
				if (!<>4__this.bottomMarginHeightPercentVM.HasError)
				{
					<>4__this.currentItem.RawSettings.BottomMarginHeightPercent = AppSettingsPageImpl.FilterMarginPercent(<>4__this.bottomMarginHeightPercentVM.Value);
				}
			});
			this.maxHeightVM = new DoubleVM(delegate(DataFieldVM a)
			{
				if (!<>4__this.maxHeightVM.HasError)
				{
					<>4__this.currentItem.RawSettings.MaxHeight = AppSettingsPageImpl.FilterLength(<>4__this.maxHeightVM.Value);
				}
			});
			this.maxWidthVM = new DoubleVM(delegate(DataFieldVM a)
			{
				if (!<>4__this.maxWidthVM.HasError)
				{
					<>4__this.currentItem.RawSettings.MaxWidth = AppSettingsPageImpl.FilterLength(<>4__this.maxWidthVM.Value);
				}
			});
			this.zoomVM = new DoubleVM(delegate(DataFieldVM a)
			{
				if (!<>4__this.zoomVM.HasError)
				{
					<>4__this.currentItem.RawSettings.Zoom = AppSettingsPageImpl.FilterZoom(<>4__this.zoomVM.Value);
				}
			});
			this.intervalVM = new DefaultConverterVM<TimeSpan>(delegate(DataFieldVM a)
			{
				if (!<>4__this.intervalVM.HasError)
				{
					<>4__this.currentItem.RawSettings.Interval = <>4__this.intervalVM.Value;
				}
			});
			this.CurrentItem = (this.Settings.FirstOrDefault((Settings a) => a.Id == backgroundImageSettingsService.LastSelectedId) ?? this.Settings[0]);
		}

		// Token: 0x0600391A RID: 14618 RVA: 0x000DD8E4 File Offset: 0x000DBAE4
		private static double FilterMarginPercent(double value)
		{
			if (double.IsNaN(value))
			{
				return 100.0;
			}
			if (value < 0.0)
			{
				return 0.0;
			}
			if (value > 100.0)
			{
				return 100.0;
			}
			return value;
		}

		// Token: 0x0600391B RID: 14619 RVA: 0x000DD930 File Offset: 0x000DBB30
		private static double FilterZoom(double value)
		{
			if (double.IsNaN(value))
			{
				return 1.0;
			}
			if (value < 0.0)
			{
				return 1.0;
			}
			return value;
		}

		// Token: 0x0600391C RID: 14620 RVA: 0x000DD95B File Offset: 0x000DBB5B
		private static double FilterLength(double value)
		{
			if (double.IsNaN(value))
			{
				return 0.0;
			}
			if (value < 0.0)
			{
				return 0.0;
			}
			return value;
		}

		// Token: 0x0600391D RID: 14621 RVA: 0x000DD986 File Offset: 0x000DBB86
		private static double FilterOffset(double value)
		{
			if (double.IsNaN(value))
			{
				return 0.0;
			}
			return value;
		}

		// Token: 0x0600391E RID: 14622 RVA: 0x000DD99C File Offset: 0x000DBB9C
		private static double FilterOpacity(double value)
		{
			if (double.IsNaN(value))
			{
				return 1.0;
			}
			if (value < 0.0)
			{
				return 0.0;
			}
			if (value > 1.0)
			{
				return 1.0;
			}
			return value;
		}

		// Token: 0x17000FAC RID: 4012
		// (get) Token: 0x0600391F RID: 14623 RVA: 0x000DD9E8 File Offset: 0x000DBBE8
		private bool CanResetSettings
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06003920 RID: 14624 RVA: 0x000DD9EC File Offset: 0x000DBBEC
		private void ResetSettings()
		{
			this.IsRandom = false;
			this.IsEnabled = true;
			this.OpacityVM.Value = 0.35;
			this.HorizontalOffsetVM.Value = 0.0;
			this.VerticalOffsetVM.Value = 0.0;
			this.LeftMarginWidthPercentVM.Value = 0.0;
			this.RightMarginWidthPercentVM.Value = 0.0;
			this.TopMarginHeightPercentVM.Value = 0.0;
			this.BottomMarginHeightPercentVM.Value = 0.0;
			this.MaxHeightVM.Value = 0.0;
			this.MaxWidthVM.Value = 0.0;
			this.ZoomVM.Value = 100.0;
			this.IntervalVM.Value = DefaultRawSettings.Interval;
			this.StretchVM.SelectedItem = Stretch.None;
			this.StretchDirectionVM.SelectedItem = StretchDirection.Both;
			this.ImagePlacementVM.SelectedItem = ImagePlacement.BottomRight;
		}

		// Token: 0x17000FAD RID: 4013
		// (get) Token: 0x06003921 RID: 14625 RVA: 0x000DDB12 File Offset: 0x000DBD12
		private bool CanPickFilenames
		{
			get
			{
				return this.IsEnabled;
			}
		}

		// Token: 0x06003922 RID: 14626 RVA: 0x000DDB1A File Offset: 0x000DBD1A
		private void PickFilenames()
		{
			this.AddToImages(this.pickFilename.GetFilenames(null, null, AppSettingsPageImpl.ImagesFilter));
		}

		// Token: 0x17000FAE RID: 4014
		// (get) Token: 0x06003923 RID: 14627 RVA: 0x000DDB34 File Offset: 0x000DBD34
		private bool CanPickDirectory
		{
			get
			{
				return this.IsEnabled;
			}
		}

		// Token: 0x06003924 RID: 14628 RVA: 0x000DDB3C File Offset: 0x000DBD3C
		private void PickDirectory()
		{
			this.AddToImages(new string[]
			{
				this.pickDirectory.GetDirectory(this.GetLastDirectory())
			});
		}

		// Token: 0x06003925 RID: 14629 RVA: 0x000DDB60 File Offset: 0x000DBD60
		private string GetLastDirectory()
		{
			foreach (string text in this.Images.Split(new string[]
			{
				Environment.NewLine
			}, StringSplitOptions.RemoveEmptyEntries).Reverse<string>())
			{
				string f = text.Trim();
				if (Directory.Exists(f))
				{
					return f;
				}
				if (File.Exists(f))
				{
					try
					{
						return Path.GetDirectoryName(f);
					}
					catch
					{
					}
				}
			}
			return null;
		}

		// Token: 0x06003926 RID: 14630 RVA: 0x000DDBF4 File Offset: 0x000DBDF4
		private void AddToImages(string[] filenames)
		{
			string images = this.Images;
			foreach (string name in filenames)
			{
				if (string.IsNullOrWhiteSpace(name))
				{
					return;
				}
				if (images.Length != 0 && !images.EndsWith(Environment.NewLine))
				{
					images += Environment.NewLine;
				}
				images = images + name + Environment.NewLine;
			}
			this.Images = images;
		}

		// Token: 0x06003927 RID: 14631 RVA: 0x000DDC5A File Offset: 0x000DBE5A
		public override void OnApply()
		{
			this.backgroundImageSettingsService.SetRawSettings((from a in this.Settings
			select a.GetUpdatedRawSettings()).ToArray<RawSettings>());
		}

		// Token: 0x06003928 RID: 14632 RVA: 0x000DDC96 File Offset: 0x000DBE96
		public override void OnClosed()
		{
			this.backgroundImageSettingsService.LastSelectedId = this.currentItem.Id;
		}

		// Token: 0x06003929 RID: 14633 RVA: 0x000DDCB0 File Offset: 0x000DBEB0
		public override string[] GetSearchStrings()
		{
			return (from a in this.StretchVM.Items
			select a.Name).Concat(from a in this.StretchDirectionVM.Items
			select a.Name).Concat(from a in this.ImagePlacementVM.Items
			select a.Name).Concat(from a in this.Settings
			select a.Name).ToArray<string>();
		}

		// Token: 0x040015C0 RID: 5568
		private Settings currentItem;

		// Token: 0x040015C1 RID: 5569
		private readonly DoubleVM opacityVM;

		// Token: 0x040015C2 RID: 5570
		private readonly DoubleVM horizontalOffsetVM;

		// Token: 0x040015C3 RID: 5571
		private readonly DoubleVM verticalOffsetVM;

		// Token: 0x040015C4 RID: 5572
		private readonly DoubleVM leftMarginWidthPercentVM;

		// Token: 0x040015C5 RID: 5573
		private readonly DoubleVM rightMarginWidthPercentVM;

		// Token: 0x040015C6 RID: 5574
		private readonly DoubleVM topMarginHeightPercentVM;

		// Token: 0x040015C7 RID: 5575
		private readonly DoubleVM bottomMarginHeightPercentVM;

		// Token: 0x040015C8 RID: 5576
		private readonly DoubleVM maxHeightVM;

		// Token: 0x040015C9 RID: 5577
		private readonly DoubleVM maxWidthVM;

		// Token: 0x040015CA RID: 5578
		private readonly DoubleVM zoomVM;

		// Token: 0x040015CB RID: 5579
		private readonly DefaultConverterVM<TimeSpan> intervalVM;

		// Token: 0x040015CC RID: 5580
		private readonly EnumListVM stretchVM;

		// Token: 0x040015CD RID: 5581
		private readonly EnumListVM stretchDirectionVM;

		// Token: 0x040015CE RID: 5582
		private static readonly EnumVM[] stretchDirectionList = new EnumVM[]
		{
			new EnumVM(StretchDirection.Both, dnSpy_Resources.StretchDirection_Both),
			new EnumVM(StretchDirection.UpOnly, dnSpy_Resources.StretchDirection_UpOnly),
			new EnumVM(StretchDirection.DownOnly, dnSpy_Resources.StretchDirection_DownOnly)
		};

		// Token: 0x040015CF RID: 5583
		private readonly EnumListVM imagePlacementVM;

		// Token: 0x040015D0 RID: 5584
		private static readonly EnumVM[] imagePlacementList = new EnumVM[]
		{
			new EnumVM(ImagePlacement.TopLeft, dnSpy_Resources.ImagePlacement_TopLeft),
			new EnumVM(ImagePlacement.TopRight, dnSpy_Resources.ImagePlacement_TopRight),
			new EnumVM(ImagePlacement.BottomLeft, dnSpy_Resources.ImagePlacement_BottomLeft),
			new EnumVM(ImagePlacement.BottomRight, dnSpy_Resources.ImagePlacement_BottomRight),
			new EnumVM(ImagePlacement.Top, dnSpy_Resources.ImagePlacement_Top),
			new EnumVM(ImagePlacement.Left, dnSpy_Resources.ImagePlacement_Left),
			new EnumVM(ImagePlacement.Right, dnSpy_Resources.ImagePlacement_Right),
			new EnumVM(ImagePlacement.Bottom, dnSpy_Resources.ImagePlacement_Bottom),
			new EnumVM(ImagePlacement.Center, dnSpy_Resources.ImagePlacement_Center)
		};

		// Token: 0x040015D2 RID: 5586
		private readonly IBackgroundImageSettingsService backgroundImageSettingsService;

		// Token: 0x040015D3 RID: 5587
		private readonly IPickFilename pickFilename;

		// Token: 0x040015D4 RID: 5588
		private readonly IPickDirectory pickDirectory;

		// Token: 0x040015D5 RID: 5589
		private static readonly string ImagesFilter = dnSpy_Resources.Files_Images + "|*.png;*.gif;*.bmp;*.jpg;*.jpeg|" + dnSpy_Resources.AllFiles + " (*.*)|*.*";
	}
}
