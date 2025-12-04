using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Resources;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.Themes;
using dnSpy.Controls;

namespace dnSpy.Images
{
	// Token: 0x02000308 RID: 776
	[Export(typeof(IImageService))]
	internal sealed class ImageService : IImageService
	{
		// Token: 0x06001AD5 RID: 6869 RVA: 0x00069638 File Offset: 0x00067838
		[ImportingConstructor]
		private ImageService(IThemeService themeService, IDpiService dpiService, [ImportMany] IEnumerable<Lazy<IImageSourceInfoProvider, IImageSourceInfoProviderMetadata>> imageSourceInfoProviders)
		{
			this.themeService = themeService;
			this.dpiService = dpiService;
			this.imageCache = new Dictionary<ImageService.ImageKey, WeakReference>();
			this.imageSourceInfoProvidersDict = new Dictionary<Assembly, List<Lazy<IImageSourceInfoProvider, IImageSourceInfoProviderMetadata>>>();
			this.themeService.ThemeChangedHighPriority += this.ThemeService_ThemeChangedHighPriority;
			foreach (Lazy<IImageSourceInfoProvider, IImageSourceInfoProviderMetadata> lz in from a in imageSourceInfoProviders
			orderby a.Metadata.Order
			select a)
			{
				List<Lazy<IImageSourceInfoProvider, IImageSourceInfoProviderMetadata>> list;
				if (!this.imageSourceInfoProvidersDict.TryGetValue(lz.Metadata.Type.Assembly, out list))
				{
					list = new List<Lazy<IImageSourceInfoProvider, IImageSourceInfoProviderMetadata>>();
					this.imageSourceInfoProvidersDict.Add(lz.Metadata.Type.Assembly, list);
					list.Add(this.CreateDefaultProvider(lz.Metadata.Type.Assembly));
				}
				list.Insert(list.Count - 1, lz);
			}
		}

		// Token: 0x06001AD6 RID: 6870 RVA: 0x0006974C File Offset: 0x0006794C
		private Lazy<IImageSourceInfoProvider, IImageSourceInfoProviderMetadata> CreateDefaultProvider(Assembly assembly)
		{
			if (assembly == null)
			{
				throw new ArgumentNullException("assembly");
			}
			ExportImageSourceInfoProviderAttribute attr = new ExportImageSourceInfoProviderAttribute(typeof(void), double.MaxValue);
			Lazy<IImageSourceInfoProvider, IImageSourceInfoProviderMetadata> lazy = new Lazy<IImageSourceInfoProvider, IImageSourceInfoProviderMetadata>(() => new DefaultImageSourceInfoProvider(assembly), attr, false);
			IImageSourceInfoProvider value = lazy.Value;
			return lazy;
		}

		// Token: 0x06001AD7 RID: 6871 RVA: 0x000697AC File Offset: 0x000679AC
		private List<Lazy<IImageSourceInfoProvider, IImageSourceInfoProviderMetadata>> GetProviders(Assembly assembly)
		{
			if (assembly == null)
			{
				throw new ArgumentNullException("assembly");
			}
			List<Lazy<IImageSourceInfoProvider, IImageSourceInfoProviderMetadata>> list;
			if (this.imageSourceInfoProvidersDict.TryGetValue(assembly, out list))
			{
				return list;
			}
			list = new List<Lazy<IImageSourceInfoProvider, IImageSourceInfoProviderMetadata>>();
			list.Add(this.CreateDefaultProvider(assembly));
			this.imageSourceInfoProvidersDict.Add(assembly, list);
			return list;
		}

		// Token: 0x06001AD8 RID: 6872 RVA: 0x000697FA File Offset: 0x000679FA
		private void ThemeService_ThemeChangedHighPriority(object sender, ThemeChangedEventArgs e)
		{
			this.imageCache.Clear();
			this.isHighContrast = this.themeService.Theme.IsHighContrast;
		}

		// Token: 0x06001AD9 RID: 6873 RVA: 0x00069820 File Offset: 0x00067A20
		private Color? GetColor(Brush brush)
		{
			SolidColorBrush scb = brush as SolidColorBrush;
			if (scb != null)
			{
				return new Color?(scb.Color);
			}
			GradientBrush gb = brush as GradientBrush;
			if (gb != null)
			{
				int count = gb.GradientStops.Count;
				if (count > 0)
				{
					return new Color?(gb.GradientStops[count / 2].Color);
				}
			}
			return null;
		}

		// Token: 0x06001ADA RID: 6874 RVA: 0x00069880 File Offset: 0x00067A80
		private Size GetDpi(DependencyObject dpiObject, Size dpi)
		{
			if (dpiObject != null)
			{
				MetroWindow window = Window.GetWindow(dpiObject) as MetroWindow;
				if (window != null)
				{
					return window.WindowDpi;
				}
			}
			if (dpi != new Size(0.0, 0.0))
			{
				return dpi;
			}
			return this.dpiService.MainWindowDpi;
		}

		// Token: 0x06001ADB RID: 6875 RVA: 0x000698D2 File Offset: 0x00067AD2
		private static Size Round(Size size)
		{
			return new Size(Math.Round(size.Width), Math.Round(size.Height));
		}

		// Token: 0x06001ADC RID: 6876 RVA: 0x000698F4 File Offset: 0x00067AF4
		public BitmapSource GetImage(ImageReference imageReference, ImageOptions options)
		{
			ImageService.<>c__DisplayClass14_0 CS$<>8__locals1 = new ImageService.<>c__DisplayClass14_0();
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			if (imageReference.Name == null)
			{
				return null;
			}
			CS$<>8__locals1.internalOptions = default(ImageService.InternalImageOptions);
			ImageService.<>c__DisplayClass14_0 CS$<>8__locals2 = CS$<>8__locals1;
			Color? backgroundColor = options.BackgroundColor;
			CS$<>8__locals2.internalOptions.BackgroundColor = ((backgroundColor != null) ? backgroundColor : this.GetColor(options.BackgroundBrush));
			Size logicalSize = options.LogicalSize;
			if (logicalSize == new Size(0.0, 0.0))
			{
				logicalSize = new Size(16.0, 16.0);
			}
			CS$<>8__locals1.internalOptions.Dpi = this.GetDpi(options.DpiObject, options.Dpi);
			if (options.Zoom != new Size(0.0, 0.0))
			{
				CS$<>8__locals1.internalOptions.Dpi = new Size(CS$<>8__locals1.internalOptions.Dpi.Width * options.Zoom.Width, CS$<>8__locals1.internalOptions.Dpi.Height * options.Zoom.Height);
			}
			CS$<>8__locals1.internalOptions.Dpi = ImageService.Round(CS$<>8__locals1.internalOptions.Dpi);
			if (CS$<>8__locals1.internalOptions.Dpi.Width == 0.0 || CS$<>8__locals1.internalOptions.Dpi.Height == 0.0)
			{
				return null;
			}
			CS$<>8__locals1.internalOptions.PhysicalSize = ImageService.Round(new Size(logicalSize.Width * CS$<>8__locals1.internalOptions.Dpi.Width / 96.0, logicalSize.Height * CS$<>8__locals1.internalOptions.Dpi.Height / 96.0));
			if (CS$<>8__locals1.internalOptions.PhysicalSize.Width == 0.0 || CS$<>8__locals1.internalOptions.PhysicalSize.Height == 0.0)
			{
				return null;
			}
			if (imageReference.Assembly != null)
			{
				string name = imageReference.Name;
				foreach (Lazy<IImageSourceInfoProvider, IImageSourceInfoProviderMetadata> lazy in this.GetProviders(imageReference.Assembly))
				{
					ImageSourceInfo[] infos = lazy.Value.GetImageSourceInfos(name);
					if (infos != null)
					{
						List<ImageSourceInfo> list = new List<ImageSourceInfo>(infos);
						Comparison<ImageSourceInfo> comparison;
						if ((comparison = CS$<>8__locals1.<>9__0) == null)
						{
							comparison = (CS$<>8__locals1.<>9__0 = delegate(ImageSourceInfo a, ImageSourceInfo b)
							{
								if (a.Size == b.Size)
								{
									return 0;
								}
								if (a.Size == CS$<>8__locals1.internalOptions.PhysicalSize != (b.Size == CS$<>8__locals1.internalOptions.PhysicalSize))
								{
									if (!(a.Size == CS$<>8__locals1.internalOptions.PhysicalSize))
									{
										return 1;
									}
									return -1;
								}
								else if (a.Size == ImageSourceInfo.AnySize != (b.Size == ImageSourceInfo.AnySize))
								{
									if (!(a.Size == ImageSourceInfo.AnySize))
									{
										return 1;
									}
									return -1;
								}
								else if (a.Size.Height >= CS$<>8__locals1.internalOptions.PhysicalSize.Height)
								{
									if (b.Size.Height < CS$<>8__locals1.internalOptions.PhysicalSize.Height)
									{
										return -1;
									}
									return a.Size.Height.CompareTo(b.Size.Height);
								}
								else
								{
									if (b.Size.Height >= CS$<>8__locals1.internalOptions.PhysicalSize.Height)
									{
										return 1;
									}
									return b.Size.Height.CompareTo(a.Size.Height);
								}
							});
						}
						list.Sort(comparison);
						foreach (ImageSourceInfo info in list)
						{
							BitmapSource bitmapSource = this.TryGetImage(info.Uri, CS$<>8__locals1.internalOptions);
							if (bitmapSource != null)
							{
								return bitmapSource;
							}
						}
						return null;
					}
				}
				return null;
			}
			return this.TryGetImage(imageReference.Name, CS$<>8__locals1.internalOptions);
		}

		// Token: 0x06001ADD RID: 6877 RVA: 0x00069C34 File Offset: 0x00067E34
		private BitmapSource TryGetImage(string uriString, ImageService.InternalImageOptions options)
		{
			if (uriString == null)
			{
				return null;
			}
			ImageService.ImageKey key = new ImageService.ImageKey(uriString, options);
			WeakReference weakImage;
			BitmapSource image;
			if (this.imageCache.TryGetValue(key, out weakImage))
			{
				image = (weakImage.Target as BitmapSource);
				if (image != null)
				{
					return image;
				}
			}
			image = this.TryLoadImage(uriString, options.PhysicalSize);
			if (image == null)
			{
				return null;
			}
			if (options.BackgroundColor != null)
			{
				image = ThemedImageCreator.CreateThemedBitmapSource(image, options.BackgroundColor.Value, this.isHighContrast);
			}
			this.imageCache[key] = new WeakReference(image);
			return image;
		}

		// Token: 0x06001ADE RID: 6878 RVA: 0x00069CC4 File Offset: 0x00067EC4
		private BitmapSource TryLoadImage(string uriString, Size physicalSize)
		{
			BitmapSource result;
			try
			{
				Uri uri = new Uri(uriString, UriKind.RelativeOrAbsolute);
				StreamResourceInfo info = Application.GetResourceStream(uri);
				if (info.ContentType.Equals("application/xaml+xml", StringComparison.OrdinalIgnoreCase) || info.ContentType.Equals("application/baml+xml", StringComparison.OrdinalIgnoreCase))
				{
					FrameworkElement elem = Application.LoadComponent(uri) as FrameworkElement;
					if (elem != null)
					{
						result = ImageService.ResizeElement(elem, physicalSize);
					}
					else
					{
						result = null;
					}
				}
				else if (info.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
				{
					BitmapDecoder decoder = BitmapDecoder.Create(info.Stream, BitmapCreateOptions.None, BitmapCacheOption.Default);
					if (decoder.Frames.Count == 0)
					{
						result = null;
					}
					else
					{
						result = ImageService.ResizeImage(decoder.Frames[0], physicalSize);
					}
				}
				else
				{
					result = null;
				}
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06001ADF RID: 6879 RVA: 0x00069D88 File Offset: 0x00067F88
		private static BitmapSource ResizeImage(BitmapSource bitmapImage, Size physicalSize)
		{
			if ((double)bitmapImage.PixelWidth == physicalSize.Width && (double)bitmapImage.PixelHeight == physicalSize.Height)
			{
				return bitmapImage;
			}
			Image image = new Image();
			image.Source = bitmapImage;
			RenderOptions.SetBitmapScalingMode(image, BitmapScalingMode.HighQuality);
			return ImageService.ResizeElement(image, physicalSize);
		}

		// Token: 0x06001AE0 RID: 6880 RVA: 0x00069DC8 File Offset: 0x00067FC8
		private static BitmapSource ResizeElement(FrameworkElement elem, Size physicalSize)
		{
			elem.Width = physicalSize.Width;
			elem.Height = physicalSize.Height;
			elem.Measure(physicalSize);
			elem.Arrange(new Rect(physicalSize));
			DrawingVisual dv = new DrawingVisual();
			using (DrawingContext dc = dv.RenderOpen())
			{
				VisualBrush brush = new VisualBrush(elem)
				{
					Stretch = Stretch.Uniform
				};
				dc.DrawRectangle(brush, null, new Rect(physicalSize));
			}
			RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap((int)physicalSize.Width, (int)physicalSize.Height, 96.0, 96.0, PixelFormats.Pbgra32);
			renderTargetBitmap.Render(dv);
			return new FormatConvertedBitmap(renderTargetBitmap, PixelFormats.Bgra32, null, 0.0);
		}

		// Token: 0x04000A0D RID: 2573
		private readonly Dictionary<ImageService.ImageKey, WeakReference> imageCache;

		// Token: 0x04000A0E RID: 2574
		private readonly Dictionary<Assembly, List<Lazy<IImageSourceInfoProvider, IImageSourceInfoProviderMetadata>>> imageSourceInfoProvidersDict;

		// Token: 0x04000A0F RID: 2575
		private bool isHighContrast;

		// Token: 0x04000A10 RID: 2576
		private readonly IThemeService themeService;

		// Token: 0x04000A11 RID: 2577
		private readonly IDpiService dpiService;

		// Token: 0x02000A0B RID: 2571
		private struct InternalImageOptions : IEquatable<ImageService.InternalImageOptions>
		{
			// Token: 0x17001121 RID: 4385
			// (get) Token: 0x06004137 RID: 16695 RVA: 0x000F2F33 File Offset: 0x000F1133
			// (set) Token: 0x06004138 RID: 16696 RVA: 0x000F2F3B File Offset: 0x000F113B
			public Color? BackgroundColor { readonly get; set; }

			// Token: 0x17001122 RID: 4386
			// (get) Token: 0x06004139 RID: 16697 RVA: 0x000F2F44 File Offset: 0x000F1144
			// (set) Token: 0x0600413A RID: 16698 RVA: 0x000F2F4C File Offset: 0x000F114C
			public Size PhysicalSize { readonly get; set; }

			// Token: 0x17001123 RID: 4387
			// (get) Token: 0x0600413B RID: 16699 RVA: 0x000F2F55 File Offset: 0x000F1155
			// (set) Token: 0x0600413C RID: 16700 RVA: 0x000F2F5D File Offset: 0x000F115D
			public Size Dpi { readonly get; set; }

			// Token: 0x0600413D RID: 16701 RVA: 0x000F2F68 File Offset: 0x000F1168
			public bool Equals(ImageService.InternalImageOptions other)
			{
				return Nullable.Equals<Color>(this.BackgroundColor, other.BackgroundColor) && this.PhysicalSize.Equals(other.PhysicalSize) && this.Dpi.Equals(other.Dpi);
			}

			// Token: 0x0600413E RID: 16702 RVA: 0x000F2FB7 File Offset: 0x000F11B7
			public override bool Equals(object obj)
			{
				return obj is ImageService.InternalImageOptions && this.Equals((ImageService.InternalImageOptions)obj);
			}

			// Token: 0x0600413F RID: 16703 RVA: 0x000F2FD0 File Offset: 0x000F11D0
			public override int GetHashCode()
			{
				Color? color;
				return ((this.BackgroundColor != null) ? color.GetValueOrDefault().GetHashCode() : 0) ^ this.PhysicalSize.GetHashCode() ^ this.Dpi.GetHashCode();
			}
		}

		// Token: 0x02000A0C RID: 2572
		private struct ImageKey : IEquatable<ImageService.ImageKey>
		{
			// Token: 0x06004140 RID: 16704 RVA: 0x000F302F File Offset: 0x000F122F
			public ImageKey(string uri, ImageService.InternalImageOptions options)
			{
				this.uri = uri;
				this.options = options;
			}

			// Token: 0x06004141 RID: 16705 RVA: 0x000F303F File Offset: 0x000F123F
			public bool Equals(ImageService.ImageKey other)
			{
				return StringComparer.OrdinalIgnoreCase.Equals(this.uri, other.uri) && this.options.Equals(other.options);
			}

			// Token: 0x06004142 RID: 16706 RVA: 0x000F306C File Offset: 0x000F126C
			public override bool Equals(object obj)
			{
				return obj is ImageService.ImageKey && this.Equals((ImageService.ImageKey)obj);
			}

			// Token: 0x06004143 RID: 16707 RVA: 0x000F3084 File Offset: 0x000F1284
			public override int GetHashCode()
			{
				return StringComparer.OrdinalIgnoreCase.GetHashCode(this.uri) ^ this.options.GetHashCode();
			}

			// Token: 0x06004144 RID: 16708 RVA: 0x000F30A8 File Offset: 0x000F12A8
			public override string ToString()
			{
				return this.uri;
			}

			// Token: 0x04001B73 RID: 7027
			private readonly string uri;

			// Token: 0x04001B74 RID: 7028
			private ImageService.InternalImageOptions options;
		}
	}
}
