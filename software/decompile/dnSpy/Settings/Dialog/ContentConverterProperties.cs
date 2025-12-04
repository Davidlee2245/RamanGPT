using System;
using System.Windows;

namespace dnSpy.Settings.Dialog
{
	// Token: 0x020001FF RID: 511
	internal static class ContentConverterProperties
	{
		// Token: 0x0600113E RID: 4414 RVA: 0x0004BC72 File Offset: 0x00049E72
		public static IContentConverter GetContentConverter(DependencyObject depo)
		{
			return (IContentConverter)depo.GetValue(ContentConverterProperties.ContentConverterProperty);
		}

		// Token: 0x0600113F RID: 4415 RVA: 0x0004BC84 File Offset: 0x00049E84
		public static void SetContentConverter(DependencyObject depo, IContentConverter value)
		{
			depo.SetValue(ContentConverterProperties.ContentConverterProperty, value);
		}

		// Token: 0x06001140 RID: 4416 RVA: 0x0004BC92 File Offset: 0x00049E92
		public static int GetContentConverterVersion(DependencyObject depo)
		{
			return (int)depo.GetValue(ContentConverterProperties.ContentConverterVersionProperty);
		}

		// Token: 0x06001141 RID: 4417 RVA: 0x0004BCA4 File Offset: 0x00049EA4
		public static void SetContentConverterVersion(DependencyObject depo, int value)
		{
			depo.SetValue(ContentConverterProperties.ContentConverterVersionProperty, value);
		}

		// Token: 0x04000748 RID: 1864
		public static readonly DependencyProperty ContentConverterProperty = DependencyProperty.RegisterAttached("ContentConverter", typeof(IContentConverter), typeof(ContentConverterProperties), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.Inherits));

		// Token: 0x04000749 RID: 1865
		public static readonly DependencyProperty ContentConverterVersionProperty = DependencyProperty.RegisterAttached("ContentConverterVersion", typeof(int), typeof(ContentConverterProperties), new FrameworkPropertyMetadata(-1, FrameworkPropertyMetadataOptions.Inherits));

		// Token: 0x0400074A RID: 1866
		public const int DefaultContentConverterVersion = -1;
	}
}
