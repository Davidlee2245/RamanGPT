using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace dnSpy.Images
{
	// Token: 0x02000305 RID: 773
	internal sealed class DsImageBitmapScalingModeConverter : IMultiValueConverter
	{
		// Token: 0x06001ACD RID: 6861 RVA: 0x00069454 File Offset: 0x00067654
		public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
		{
			if (values == null)
			{
				throw new ArgumentNullException("values");
			}
			if (values.Length != 2)
			{
				return null;
			}
			double num = (double)values[0];
			double dpi = (double)values[1];
			if (num * dpi / 96.0 % 1.0 < 0.05)
			{
				return DsImageBitmapScalingModeConverter.boxedBitmapScalingModeHighQuality;
			}
			return DsImageBitmapScalingModeConverter.boxedBitmapScalingModeNearestNeighbor;
		}

		// Token: 0x06001ACE RID: 6862 RVA: 0x000694B6 File Offset: 0x000676B6
		public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
		{
			throw new NotSupportedException();
		}

		// Token: 0x04000A0A RID: 2570
		private static readonly object boxedBitmapScalingModeHighQuality = BitmapScalingMode.HighQuality;

		// Token: 0x04000A0B RID: 2571
		private static readonly object boxedBitmapScalingModeNearestNeighbor = BitmapScalingMode.NearestNeighbor;
	}
}
