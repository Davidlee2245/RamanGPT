using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using dnSpy.Contracts.BackgroundImage;
using dnSpy.Contracts.Themes;

namespace dnSpy.BackgroundImage
{
	// Token: 0x02000754 RID: 1876
	internal sealed class ImageSourceService : IImageSourceService
	{
		// Token: 0x17000F6F RID: 3951
		// (get) Token: 0x06003894 RID: 14484 RVA: 0x000DBE64 File Offset: 0x000DA064
		public ImageSource ImageSource
		{
			get
			{
				return this.imageIterator.ImageSource;
			}
		}

		// Token: 0x17000F70 RID: 3952
		// (get) Token: 0x06003895 RID: 14485 RVA: 0x000DBE71 File Offset: 0x000DA071
		public Stretch Stretch
		{
			get
			{
				return this.backgroundImageSettings.Stretch;
			}
		}

		// Token: 0x17000F71 RID: 3953
		// (get) Token: 0x06003896 RID: 14486 RVA: 0x000DBE7E File Offset: 0x000DA07E
		public StretchDirection StretchDirection
		{
			get
			{
				return this.backgroundImageSettings.StretchDirection;
			}
		}

		// Token: 0x17000F72 RID: 3954
		// (get) Token: 0x06003897 RID: 14487 RVA: 0x000DBE8B File Offset: 0x000DA08B
		public double Opacity
		{
			get
			{
				return this.backgroundImageSettings.Opacity;
			}
		}

		// Token: 0x17000F73 RID: 3955
		// (get) Token: 0x06003898 RID: 14488 RVA: 0x000DBE98 File Offset: 0x000DA098
		public double HorizontalOffset
		{
			get
			{
				return this.backgroundImageSettings.HorizontalOffset;
			}
		}

		// Token: 0x17000F74 RID: 3956
		// (get) Token: 0x06003899 RID: 14489 RVA: 0x000DBEA5 File Offset: 0x000DA0A5
		public double VerticalOffset
		{
			get
			{
				return this.backgroundImageSettings.VerticalOffset;
			}
		}

		// Token: 0x17000F75 RID: 3957
		// (get) Token: 0x0600389A RID: 14490 RVA: 0x000DBEB2 File Offset: 0x000DA0B2
		public double LeftMarginWidthPercent
		{
			get
			{
				return this.backgroundImageSettings.LeftMarginWidthPercent;
			}
		}

		// Token: 0x17000F76 RID: 3958
		// (get) Token: 0x0600389B RID: 14491 RVA: 0x000DBEBF File Offset: 0x000DA0BF
		public double RightMarginWidthPercent
		{
			get
			{
				return this.backgroundImageSettings.RightMarginWidthPercent;
			}
		}

		// Token: 0x17000F77 RID: 3959
		// (get) Token: 0x0600389C RID: 14492 RVA: 0x000DBECC File Offset: 0x000DA0CC
		public double TopMarginHeightPercent
		{
			get
			{
				return this.backgroundImageSettings.TopMarginHeightPercent;
			}
		}

		// Token: 0x17000F78 RID: 3960
		// (get) Token: 0x0600389D RID: 14493 RVA: 0x000DBED9 File Offset: 0x000DA0D9
		public double BottomMarginHeightPercent
		{
			get
			{
				return this.backgroundImageSettings.BottomMarginHeightPercent;
			}
		}

		// Token: 0x17000F79 RID: 3961
		// (get) Token: 0x0600389E RID: 14494 RVA: 0x000DBEE6 File Offset: 0x000DA0E6
		public double MaxHeight
		{
			get
			{
				return this.backgroundImageSettings.MaxHeight;
			}
		}

		// Token: 0x17000F7A RID: 3962
		// (get) Token: 0x0600389F RID: 14495 RVA: 0x000DBEF3 File Offset: 0x000DA0F3
		public double MaxWidth
		{
			get
			{
				return this.backgroundImageSettings.MaxWidth;
			}
		}

		// Token: 0x17000F7B RID: 3963
		// (get) Token: 0x060038A0 RID: 14496 RVA: 0x000DBF00 File Offset: 0x000DA100
		public double Zoom
		{
			get
			{
				return this.backgroundImageSettings.Zoom;
			}
		}

		// Token: 0x17000F7C RID: 3964
		// (get) Token: 0x060038A1 RID: 14497 RVA: 0x000DBF0D File Offset: 0x000DA10D
		public ImagePlacement ImagePlacement
		{
			get
			{
				return this.backgroundImageSettings.ImagePlacement;
			}
		}

		// Token: 0x060038A2 RID: 14498 RVA: 0x000DBF1A File Offset: 0x000DA11A
		public ImageSourceService(IThemeService themeService, IBackgroundImageSettings backgroundImageSettings)
		{
			if (themeService == null)
			{
				throw new ArgumentNullException("themeService");
			}
			this.themeService = themeService;
			if (backgroundImageSettings == null)
			{
				throw new ArgumentNullException("backgroundImageSettings");
			}
			this.backgroundImageSettings = backgroundImageSettings;
			this.listeners = new List<IImageSourceServiceListener>();
		}

		// Token: 0x060038A3 RID: 14499 RVA: 0x000DBF59 File Offset: 0x000DA159
		private void ThemeService_ThemeChangedLowPriority(object sender, ThemeChangedEventArgs e)
		{
			if (this.backgroundImageSettings.IsEnabled && this.imageIterator.HasThemeImages)
			{
				this.OnSettingsChanged();
			}
		}

		// Token: 0x060038A4 RID: 14500 RVA: 0x000DBF7C File Offset: 0x000DA17C
		public void Register(IImageSourceServiceListener listener)
		{
			if (listener == null)
			{
				throw new ArgumentNullException("listener");
			}
			if (this.listeners.Contains(listener))
			{
				throw new InvalidOperationException();
			}
			if (this.listeners.Count == 0)
			{
				this.imageIterator = new ImageSourceService.ImageIterator(this.backgroundImageSettings.IsRandom);
				this.backgroundImageSettings.SettingsChanged += this.BackgroundImageSettings_SettingsChanged;
				this.themeService.ThemeChangedLowPriority += this.ThemeService_ThemeChangedLowPriority;
				this.OnSettingsChanged();
			}
			this.listeners.Add(listener);
			if (this.enabled)
			{
				listener.OnEnabled();
				listener.OnSettingsChanged();
			}
		}

		// Token: 0x060038A5 RID: 14501 RVA: 0x000DC024 File Offset: 0x000DA224
		public void Unregister(IImageSourceServiceListener listener)
		{
			if (listener == null)
			{
				throw new ArgumentNullException("listener");
			}
			int index = this.listeners.IndexOf(listener);
			if (index < 0)
			{
				throw new ArgumentException();
			}
			this.listeners.RemoveAt(index);
			if (this.listeners.Count == 0)
			{
				this.DisposeTimer();
				this.backgroundImageSettings.SettingsChanged -= this.BackgroundImageSettings_SettingsChanged;
				this.themeService.ThemeChangedLowPriority -= this.ThemeService_ThemeChangedLowPriority;
				this.imageIterator.Dispose();
				this.imageIterator = null;
			}
		}

		// Token: 0x060038A6 RID: 14502 RVA: 0x000DC0B5 File Offset: 0x000DA2B5
		private void BackgroundImageSettings_SettingsChanged(object sender, EventArgs e)
		{
			this.OnSettingsChanged();
		}

		// Token: 0x060038A7 RID: 14503 RVA: 0x000DC0C0 File Offset: 0x000DA2C0
		private void UpdateEnabled()
		{
			bool newEnabled = this.backgroundImageSettings.IsEnabled && this.imageIterator.HasImageSource;
			if (newEnabled != this.enabled)
			{
				this.enabled = newEnabled;
				this.UpdateTimer();
				if (this.enabled)
				{
					using (List<IImageSourceServiceListener>.Enumerator enumerator = this.listeners.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							IImageSourceServiceListener imageSourceServiceListener = enumerator.Current;
							imageSourceServiceListener.OnEnabled();
						}
						return;
					}
				}
				foreach (IImageSourceServiceListener imageSourceServiceListener2 in this.listeners)
				{
					imageSourceServiceListener2.OnDisabled();
				}
			}
		}

		// Token: 0x060038A8 RID: 14504 RVA: 0x000DC18C File Offset: 0x000DA38C
		private void NotifyImageChanged()
		{
			if (this.enabled)
			{
				foreach (IImageSourceServiceListener imageSourceServiceListener in this.listeners)
				{
					imageSourceServiceListener.OnImageChanged();
				}
			}
		}

		// Token: 0x060038A9 RID: 14505 RVA: 0x000DC1E4 File Offset: 0x000DA3E4
		private void OnSettingsChanged()
		{
			if (this.backgroundImageSettings.IsEnabled)
			{
				this.imageIterator.SetImagePaths(this.backgroundImageSettings.Images, this.backgroundImageSettings.IsRandom, this.themeService.Theme);
			}
			this.UpdateEnabled();
			this.UpdateTimer();
			this.NotifySettingsChanged();
		}

		// Token: 0x060038AA RID: 14506 RVA: 0x000DC23C File Offset: 0x000DA43C
		private void TimerHandlerShowNextImage(object sender, EventArgs e)
		{
			if (this.dispatcherTimer != sender)
			{
				return;
			}
			if (this.imageIterator == null)
			{
				return;
			}
			if (this.imageIterator.NextImageSource())
			{
				this.UpdateEnabled();
				this.NotifyImageChanged();
			}
		}

		// Token: 0x060038AB RID: 14507 RVA: 0x000DC26C File Offset: 0x000DA46C
		private void UpdateTimer()
		{
			if (!this.enabled || this.backgroundImageSettings.Interval < TimeSpan.FromMilliseconds(50.0))
			{
				this.DisposeTimer();
				return;
			}
			if (this.dispatcherTimer != null)
			{
				this.dispatcherTimer.Interval = this.backgroundImageSettings.Interval;
				return;
			}
			this.dispatcherTimer = new DispatcherTimer(this.backgroundImageSettings.Interval, DispatcherPriority.Background, new EventHandler(this.TimerHandlerShowNextImage), Dispatcher.CurrentDispatcher);
		}

		// Token: 0x060038AC RID: 14508 RVA: 0x000DC2EF File Offset: 0x000DA4EF
		private void DisposeTimer()
		{
			if (this.dispatcherTimer == null)
			{
				return;
			}
			this.dispatcherTimer.Stop();
			this.dispatcherTimer = null;
		}

		// Token: 0x060038AD RID: 14509 RVA: 0x000DC30C File Offset: 0x000DA50C
		private void NotifySettingsChanged()
		{
			if (this.enabled)
			{
				foreach (IImageSourceServiceListener imageSourceServiceListener in this.listeners)
				{
					imageSourceServiceListener.OnSettingsChanged();
				}
			}
		}

		// Token: 0x0400159B RID: 5531
		private readonly IThemeService themeService;

		// Token: 0x0400159C RID: 5532
		private readonly IBackgroundImageSettings backgroundImageSettings;

		// Token: 0x0400159D RID: 5533
		private readonly List<IImageSourceServiceListener> listeners;

		// Token: 0x0400159E RID: 5534
		private ImageSourceService.ImageIterator imageIterator;

		// Token: 0x0400159F RID: 5535
		private bool enabled;

		// Token: 0x040015A0 RID: 5536
		private DispatcherTimer dispatcherTimer;

		// Token: 0x02000C5C RID: 3164
		private sealed class ImageIterator : IDisposable
		{
			// Token: 0x1700133B RID: 4923
			// (get) Token: 0x06004C60 RID: 19552 RVA: 0x0011388F File Offset: 0x00111A8F
			public ImageSource ImageSource
			{
				get
				{
					if (this.currentImageInfo == null)
					{
						throw new InvalidOperationException();
					}
					return this.currentImageInfo.ImageSource;
				}
			}

			// Token: 0x1700133C RID: 4924
			// (get) Token: 0x06004C61 RID: 19553 RVA: 0x001138AA File Offset: 0x00111AAA
			public bool HasImageSource
			{
				get
				{
					return this.currentImageInfo != null;
				}
			}

			// Token: 0x1700133D RID: 4925
			// (get) Token: 0x06004C62 RID: 19554 RVA: 0x001138B5 File Offset: 0x00111AB5
			public bool HasThemeImages
			{
				get
				{
					return this.filenameIterators.Any((ImageSourceService.ImageIterator.FilenameIterator a) => a.SourceOptions.HasThemeImages);
				}
			}

			// Token: 0x06004C63 RID: 19555 RVA: 0x001138E1 File Offset: 0x00111AE1
			public ImageIterator(bool isRandom)
			{
				this.filenameIterators = Array.Empty<ImageSourceService.ImageIterator.FilenameIterator>();
				this.currentFilenameIteratorIndex = 0;
				this.currentEnumeratorInfo = null;
				this.isRandom = isRandom;
			}

			// Token: 0x06004C64 RID: 19556 RVA: 0x0011390C File Offset: 0x00111B0C
			public void SetImagePaths(string[] imagePaths, bool isRandom, ITheme theme)
			{
				if (imagePaths == null)
				{
					throw new ArgumentNullException("imagePaths");
				}
				List<ImageSourceService.ImageIterator.FilenameIterator> list = new List<ImageSourceService.ImageIterator.FilenameIterator>(imagePaths.Length);
				foreach (string pathInfo in imagePaths)
				{
					if (pathInfo != null)
					{
						string path = pathInfo;
						string optionsString = string.Empty;
						int index = path.IndexOf('|');
						if (index >= 0)
						{
							optionsString = path.Substring(0, index);
							path = path.Substring(index + 1);
						}
						path = path.Trim();
						ImageSourceService.ImageIterator.SourceOptions sourceOptions = ImageSourceService.ImageIterator.SourceOptions.Create(optionsString);
						if (ImageSourceService.ImageIterator.HasAllowedUriScheme(path))
						{
							list.Add(new ImageSourceService.ImageIterator.FileIterator(path, sourceOptions));
						}
						else if (File.Exists(path))
						{
							list.Add(new ImageSourceService.ImageIterator.FileIterator(path, sourceOptions));
						}
						else if (Directory.Exists(path))
						{
							list.Add(new ImageSourceService.ImageIterator.DirectoryIterator(path, sourceOptions));
						}
					}
				}
				this.isRandom = isRandom;
				if (theme == null)
				{
					throw new ArgumentNullException("theme");
				}
				this.theme = theme;
				this.cachedAllFilenamesListWeakRef = null;
				ImageSourceService.ImageIterator.EnumeratorInfo enumeratorInfo = this.currentEnumeratorInfo;
				if (enumeratorInfo != null)
				{
					enumeratorInfo.Dispose();
				}
				this.currentEnumeratorInfo = null;
				this.filenameIterators = list.ToArray();
				this.currentFilenameIteratorIndex = 0;
				this.NextImageSource();
			}

			// Token: 0x06004C65 RID: 19557 RVA: 0x00113A38 File Offset: 0x00111C38
			public bool NextImageSource()
			{
				ImageSourceService.ImageIterator.ImageInfo imageInfo = this.currentImageInfo;
				if (this.isRandom)
				{
					List<string> list = ImageSourceService.ImageIterator.Shuffle<string>(ImageSourceService.ImageIterator.random, this.GetAllFilenames());
					this.currentImageInfo = this.TryCreateNextImageSource(list);
				}
				else
				{
					this.currentImageInfo = this.TryCreateNextImageSource();
				}
				return imageInfo != this.currentImageInfo;
			}

			// Token: 0x06004C66 RID: 19558 RVA: 0x00113A8C File Offset: 0x00111C8C
			private static List<T> Shuffle<T>(Random random, List<T> list)
			{
				int i = list.Count;
				while (i > 1)
				{
					i--;
					int j = random.Next(i + 1);
					T value = list[j];
					list[j] = list[i];
					list[i] = value;
				}
				return list;
			}

			// Token: 0x06004C67 RID: 19559 RVA: 0x00113AD4 File Offset: 0x00111CD4
			private List<string> GetAllFilenames()
			{
				WeakReference weakReference = this.cachedAllFilenamesListWeakRef;
				List<string> list = ((weakReference != null) ? weakReference.Target : null) as List<string>;
				if (list != null && (DateTimeOffset.UtcNow - this.cachedTime).TotalMilliseconds <= 5000.0)
				{
					return list;
				}
				HashSet<string> hash = new HashSet<string>(StringComparer.InvariantCultureIgnoreCase);
				foreach (ImageSourceService.ImageIterator.FilenameIterator iter in this.filenameIterators)
				{
					if (iter.SourceOptions.IsSupportedTheme(this.theme))
					{
						foreach (string filename in iter.Filenames)
						{
							hash.Add(filename);
						}
					}
				}
				this.cachedTime = DateTimeOffset.UtcNow;
				this.cachedAllFilenamesListWeakRef = new WeakReference(list = hash.ToList<string>());
				return list;
			}

			// Token: 0x06004C68 RID: 19560 RVA: 0x00113BC8 File Offset: 0x00111DC8
			private ImageSourceService.ImageIterator.ImageInfo TryCreateNextImageSource(List<string> filenames)
			{
				foreach (string filename in filenames)
				{
					ImageSourceService.ImageIterator.ImageInfo imgInfo = this.TryCreateImageSource(filename);
					if (imgInfo != null)
					{
						return imgInfo;
					}
				}
				return null;
			}

			// Token: 0x06004C69 RID: 19561 RVA: 0x00113C24 File Offset: 0x00111E24
			private ImageSourceService.ImageIterator.ImageInfo TryCreateNextImageSource()
			{
				if (this.filenameIterators.Length == 0)
				{
					return null;
				}
				if (this.currentEnumeratorInfo == null)
				{
					this.currentEnumeratorInfo = new ImageSourceService.ImageIterator.EnumeratorInfo(this.filenameIterators[this.currentFilenameIteratorIndex]);
				}
				ImageSourceService.ImageIterator.ImageInfo imgInfo = this.TryCreateNextImageSource(this.currentEnumeratorInfo);
				if (imgInfo != null)
				{
					return imgInfo;
				}
				int baseIndex = this.currentFilenameIteratorIndex;
				for (int i = 0; i < this.filenameIterators.Length; i++)
				{
					ImageSourceService.ImageIterator.EnumeratorInfo enumeratorInfo = this.currentEnumeratorInfo;
					if (enumeratorInfo != null)
					{
						enumeratorInfo.Dispose();
					}
					this.currentEnumeratorInfo = null;
					this.currentFilenameIteratorIndex = (i + 1 + baseIndex) % this.filenameIterators.Length;
					this.currentEnumeratorInfo = new ImageSourceService.ImageIterator.EnumeratorInfo(this.filenameIterators[this.currentFilenameIteratorIndex]);
					imgInfo = this.TryCreateNextImageSource(this.currentEnumeratorInfo);
					if (imgInfo != null)
					{
						return imgInfo;
					}
				}
				return null;
			}

			// Token: 0x06004C6A RID: 19562 RVA: 0x00113CE0 File Offset: 0x00111EE0
			private ImageSourceService.ImageIterator.ImageInfo TryCreateNextImageSource(ImageSourceService.ImageIterator.EnumeratorInfo info)
			{
				if (info == null)
				{
					return null;
				}
				if (!info.Iterator.SourceOptions.IsSupportedTheme(this.theme))
				{
					return null;
				}
				while (info.Enumerator.MoveNext())
				{
					ImageSourceService.ImageIterator.ImageInfo imgInfo = this.TryCreateImageSource(info.Enumerator.Current);
					if (imgInfo != null)
					{
						return imgInfo;
					}
				}
				return null;
			}

			// Token: 0x06004C6B RID: 19563 RVA: 0x00113D34 File Offset: 0x00111F34
			private static bool HasAllowedUriScheme(string filename)
			{
				foreach (string scheme in ImageSourceService.ImageIterator.allowedUriSchemes)
				{
					if (filename.StartsWith(scheme, StringComparison.OrdinalIgnoreCase))
					{
						return true;
					}
				}
				return false;
			}

			// Token: 0x06004C6C RID: 19564 RVA: 0x00113D68 File Offset: 0x00111F68
			private ImageSourceService.ImageIterator.ImageInfo TryCreateImageSource(string filename)
			{
				if (!ImageSourceService.ImageIterator.HasAllowedUriScheme(filename) && !File.Exists(filename))
				{
					return null;
				}
				if (this.currentImageInfo != null && StringComparer.InvariantCultureIgnoreCase.Equals(filename, this.currentImageInfo.Filename))
				{
					return this.currentImageInfo;
				}
				try
				{
					BitmapImage bitmapImage = new BitmapImage(new Uri(filename, filename.StartsWith("\\\\") ? UriKind.Relative : UriKind.RelativeOrAbsolute));
					bitmapImage.Freeze();
					return new ImageSourceService.ImageIterator.ImageInfo(bitmapImage, filename);
				}
				catch
				{
				}
				return null;
			}

			// Token: 0x06004C6D RID: 19565 RVA: 0x00113DF0 File Offset: 0x00111FF0
			public void Dispose()
			{
				ImageSourceService.ImageIterator.EnumeratorInfo enumeratorInfo = this.currentEnumeratorInfo;
				if (enumeratorInfo == null)
				{
					return;
				}
				enumeratorInfo.Dispose();
			}

			// Token: 0x040023CE RID: 9166
			private ImageSourceService.ImageIterator.ImageInfo currentImageInfo;

			// Token: 0x040023CF RID: 9167
			private ImageSourceService.ImageIterator.FilenameIterator[] filenameIterators;

			// Token: 0x040023D0 RID: 9168
			private int currentFilenameIteratorIndex;

			// Token: 0x040023D1 RID: 9169
			private ImageSourceService.ImageIterator.EnumeratorInfo currentEnumeratorInfo;

			// Token: 0x040023D2 RID: 9170
			private bool isRandom;

			// Token: 0x040023D3 RID: 9171
			private ITheme theme;

			// Token: 0x040023D4 RID: 9172
			private static readonly Random random = new Random();

			// Token: 0x040023D5 RID: 9173
			private WeakReference cachedAllFilenamesListWeakRef;

			// Token: 0x040023D6 RID: 9174
			private DateTimeOffset cachedTime;

			// Token: 0x040023D7 RID: 9175
			private const double cachedFilenamesMaxMilliseconds = 5000.0;

			// Token: 0x040023D8 RID: 9176
			private static readonly string[] allowedUriSchemes = new string[]
			{
				"pack://",
				"file://"
			};

			// Token: 0x02000CA3 RID: 3235
			private sealed class EnumeratorInfo
			{
				// Token: 0x17001387 RID: 4999
				// (get) Token: 0x06004DA3 RID: 19875 RVA: 0x001167EA File Offset: 0x001149EA
				public ImageSourceService.ImageIterator.FilenameIterator Iterator { get; }

				// Token: 0x17001388 RID: 5000
				// (get) Token: 0x06004DA4 RID: 19876 RVA: 0x001167F2 File Offset: 0x001149F2
				public IEnumerator<string> Enumerator { get; }

				// Token: 0x06004DA5 RID: 19877 RVA: 0x001167FA File Offset: 0x001149FA
				public EnumeratorInfo(ImageSourceService.ImageIterator.FilenameIterator iterator)
				{
					this.Iterator = iterator;
					this.Enumerator = iterator.Filenames.GetEnumerator();
				}

				// Token: 0x06004DA6 RID: 19878 RVA: 0x0011681A File Offset: 0x00114A1A
				public void Dispose()
				{
					this.Enumerator.Dispose();
				}
			}

			// Token: 0x02000CA4 RID: 3236
			private sealed class ImageInfo
			{
				// Token: 0x17001389 RID: 5001
				// (get) Token: 0x06004DA7 RID: 19879 RVA: 0x00116827 File Offset: 0x00114A27
				public ImageSource ImageSource { get; }

				// Token: 0x1700138A RID: 5002
				// (get) Token: 0x06004DA8 RID: 19880 RVA: 0x0011682F File Offset: 0x00114A2F
				public string Filename { get; }

				// Token: 0x06004DA9 RID: 19881 RVA: 0x00116837 File Offset: 0x00114A37
				public ImageInfo(ImageSource imageSource, string filename)
				{
					if (imageSource == null)
					{
						throw new ArgumentNullException("imageSource");
					}
					this.ImageSource = imageSource;
					if (filename == null)
					{
						throw new ArgumentNullException("filename");
					}
					this.Filename = filename;
				}
			}

			// Token: 0x02000CA5 RID: 3237
			private sealed class SourceOptions
			{
				// Token: 0x1700138B RID: 5003
				// (get) Token: 0x06004DAA RID: 19882 RVA: 0x0011686B File Offset: 0x00114A6B
				public bool HasThemeImages
				{
					get
					{
						return this.themeNames.Length != 0;
					}
				}

				// Token: 0x06004DAB RID: 19883 RVA: 0x00116877 File Offset: 0x00114A77
				private SourceOptions(string[] themeNames)
				{
					this.themeNames = themeNames;
				}

				// Token: 0x06004DAC RID: 19884 RVA: 0x00116888 File Offset: 0x00114A88
				public bool IsSupportedTheme(ITheme theme)
				{
					if (this.themeNames.Length == 0)
					{
						return true;
					}
					foreach (string themeName in this.themeNames)
					{
						if (this.IsSupported(theme, themeName))
						{
							return true;
						}
					}
					return false;
				}

				// Token: 0x06004DAD RID: 19885 RVA: 0x001168C8 File Offset: 0x00114AC8
				private bool IsSupported(ITheme theme, string themeName)
				{
					Guid guid;
					return (StringComparer.OrdinalIgnoreCase.Equals(themeName, "d") && theme.IsDark) || (StringComparer.OrdinalIgnoreCase.Equals(themeName, "l") && theme.IsLight) || StringComparer.InvariantCultureIgnoreCase.Equals(theme.Name, themeName) || (Guid.TryParse(themeName, out guid) && theme.Guid == guid);
				}

				// Token: 0x06004DAE RID: 19886 RVA: 0x00116940 File Offset: 0x00114B40
				public static ImageSourceService.ImageIterator.SourceOptions Create(string options)
				{
					if (string.IsNullOrWhiteSpace(options))
					{
						return ImageSourceService.ImageIterator.SourceOptions.Empty;
					}
					string[] optionsArray = options.Split(ImageSourceService.ImageIterator.SourceOptions.optionsSeparator, StringSplitOptions.RemoveEmptyEntries);
					if (optionsArray.Length == 0)
					{
						return ImageSourceService.ImageIterator.SourceOptions.Empty;
					}
					List<string> themes = new List<string>();
					foreach (string option in optionsArray)
					{
						int index = option.IndexOf('=');
						string key;
						string value;
						if (index >= 0)
						{
							key = option.Substring(0, index);
							value = option.Substring(index + 1);
						}
						else
						{
							key = option;
							value = string.Empty;
						}
						key = key.Trim();
						value = value.Trim();
						string a = key.ToLowerInvariant();
						if (!(a == "d") && !(a == "l"))
						{
							if (a == "theme" || a == "t")
							{
								if (!string.IsNullOrWhiteSpace(value))
								{
									themes.Add(value);
								}
							}
						}
						else
						{
							themes.Add(key);
						}
					}
					return new ImageSourceService.ImageIterator.SourceOptions(themes.ToArray());
				}

				// Token: 0x040024BB RID: 9403
				private static readonly ImageSourceService.ImageIterator.SourceOptions Empty = new ImageSourceService.ImageIterator.SourceOptions(Array.Empty<string>());

				// Token: 0x040024BC RID: 9404
				private const string ANY_DARK_THEME = "d";

				// Token: 0x040024BD RID: 9405
				private const string ANY_LIGHT_THEME = "l";

				// Token: 0x040024BE RID: 9406
				private const string THEME_KEY1 = "theme";

				// Token: 0x040024BF RID: 9407
				private const string THEME_KEY2 = "t";

				// Token: 0x040024C0 RID: 9408
				private readonly string[] themeNames;

				// Token: 0x040024C1 RID: 9409
				private static readonly char[] optionsSeparator = new char[]
				{
					','
				};
			}

			// Token: 0x02000CA6 RID: 3238
			private abstract class FilenameIterator
			{
				// Token: 0x1700138C RID: 5004
				// (get) Token: 0x06004DB0 RID: 19888
				public abstract IEnumerable<string> Filenames { get; }

				// Token: 0x1700138D RID: 5005
				// (get) Token: 0x06004DB1 RID: 19889 RVA: 0x00116A65 File Offset: 0x00114C65
				public ImageSourceService.ImageIterator.SourceOptions SourceOptions { get; }

				// Token: 0x06004DB2 RID: 19890 RVA: 0x00116A6D File Offset: 0x00114C6D
				protected FilenameIterator(ImageSourceService.ImageIterator.SourceOptions sourceOptions)
				{
					this.SourceOptions = sourceOptions;
				}
			}

			// Token: 0x02000CA7 RID: 3239
			private sealed class FileIterator : ImageSourceService.ImageIterator.FilenameIterator
			{
				// Token: 0x06004DB3 RID: 19891 RVA: 0x00116A7C File Offset: 0x00114C7C
				public FileIterator(string filename, ImageSourceService.ImageIterator.SourceOptions sourceOptions) : base(sourceOptions)
				{
					this.filename = filename;
				}

				// Token: 0x1700138E RID: 5006
				// (get) Token: 0x06004DB4 RID: 19892 RVA: 0x00116A8C File Offset: 0x00114C8C
				public override IEnumerable<string> Filenames
				{
					get
					{
						yield return this.filename;
						yield break;
					}
				}

				// Token: 0x040024C3 RID: 9411
				private readonly string filename;
			}

			// Token: 0x02000CA8 RID: 3240
			private sealed class DirectoryIterator : ImageSourceService.ImageIterator.FilenameIterator
			{
				// Token: 0x06004DB5 RID: 19893 RVA: 0x00116A9C File Offset: 0x00114C9C
				public DirectoryIterator(string dirPath, ImageSourceService.ImageIterator.SourceOptions sourceOptions) : base(sourceOptions)
				{
					this.dirPath = dirPath;
				}

				// Token: 0x1700138F RID: 5007
				// (get) Token: 0x06004DB6 RID: 19894 RVA: 0x00116AAC File Offset: 0x00114CAC
				public override IEnumerable<string> Filenames
				{
					get
					{
						return this.GetFiles();
					}
				}

				// Token: 0x06004DB7 RID: 19895 RVA: 0x00116AB4 File Offset: 0x00114CB4
				private string[] GetFiles()
				{
					List<string> list = new List<string>();
					foreach (string searchPattern in ImageSourceService.ImageIterator.DirectoryIterator.imageFileExtensions)
					{
						list.AddRange(this.GetFiles(searchPattern));
					}
					list.Sort(StringComparer.InvariantCultureIgnoreCase);
					return list.ToArray();
				}

				// Token: 0x06004DB8 RID: 19896 RVA: 0x00116B00 File Offset: 0x00114D00
				private string[] GetFiles(string searchPattern)
				{
					if (!Directory.Exists(this.dirPath))
					{
						return Array.Empty<string>();
					}
					try
					{
						return Directory.GetFiles(this.dirPath, searchPattern);
					}
					catch
					{
					}
					return Array.Empty<string>();
				}

				// Token: 0x040024C4 RID: 9412
				private static readonly string[] imageFileExtensions = new string[]
				{
					"*.png",
					"*.bmp",
					"*.jpg",
					"*.jpeg",
					"*.gif"
				};

				// Token: 0x040024C5 RID: 9413
				private readonly string dirPath;
			}
		}
	}
}
