using System;
using System.Windows.Markup;
using System.Windows.Media.Imaging;

namespace System.Windows.Media
{
	// Token: 0x0200066F RID: 1647
	public class ImageSourceValueSerializer : ValueSerializer
	{
		// Token: 0x0600410C RID: 16652 RVA: 0x00087B3A File Offset: 0x0008613A
		public override bool CanConvertFromString(string value, IValueSerializerContext context)
		{
			return true;
		}

		// Token: 0x0600410D RID: 16653 RVA: 0x00163BEC File Offset: 0x001621EC
		public override bool CanConvertToString(object value, IValueSerializerContext context)
		{
			ImageSource imageSource = value as ImageSource;
			return imageSource != null && imageSource.CanSerializeToString();
		}

		// Token: 0x0600410E RID: 16654 RVA: 0x00163C0C File Offset: 0x0016220C
		public override object ConvertFromString(string value, IValueSerializerContext context)
		{
			if (!string.IsNullOrEmpty(value))
			{
				UriHolder uriFromUriContext = TypeConverterHelper.GetUriFromUriContext(context, value);
				return BitmapFrame.CreateFromUriOrStream(uriFromUriContext.BaseUri, uriFromUriContext.OriginalUri, null, BitmapCreateOptions.None, BitmapCacheOption.Default, null);
			}
			return base.ConvertFromString(value, context);
		}

		// Token: 0x0600410F RID: 16655 RVA: 0x00163C48 File Offset: 0x00162248
		public override string ConvertToString(object value, IValueSerializerContext context)
		{
			ImageSource imageSource = value as ImageSource;
			if (imageSource != null)
			{
				return imageSource.ConvertToString(null, TypeConverterHelper.InvariantEnglishUS);
			}
			return base.ConvertToString(value, context);
		}
	}
}
