using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using dnSpy.Contracts.Images;

namespace dnSpy.Images
{
	// Token: 0x02000306 RID: 774
	internal sealed class DsImageConverter : IMultiValueConverter
	{
		// Token: 0x06001AD1 RID: 6865 RVA: 0x000694E0 File Offset: 0x000676E0
		public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
		{
			if (values == null)
			{
				throw new ArgumentNullException("values");
			}
			if (values.Length != 7)
			{
				return null;
			}
			double width = (double)values[0];
			double height = (double)values[1];
			ImageReference imageReference = (ImageReference)values[2];
			Color? backgroundColor = (Color?)values[3];
			Brush backgroundBrush = (Brush)values[4];
			double zoom = (double)values[5];
			double dpi = (double)values[6];
			ImageOptions options = new ImageOptions
			{
				BackgroundColor = backgroundColor,
				BackgroundBrush = backgroundBrush,
				LogicalSize = new Size(width, height),
				Zoom = new Size(zoom, zoom),
				Dpi = new Size(dpi, dpi)
			};
			return DsImageConverter.imageService.GetImage(imageReference, options);
		}

		// Token: 0x06001AD2 RID: 6866 RVA: 0x00069595 File Offset: 0x00067795
		public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
		{
			throw new NotSupportedException();
		}

		// Token: 0x04000A0C RID: 2572
		internal static IImageService imageService;
	}
}
