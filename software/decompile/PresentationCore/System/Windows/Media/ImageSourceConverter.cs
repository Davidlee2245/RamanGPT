using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Markup;
using System.Windows.Media.Imaging;
using MS.Internal;
using MS.Internal.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x0200066B RID: 1643
	public class ImageSourceConverter : TypeConverter
	{
		// Token: 0x06004106 RID: 16646 RVA: 0x00163874 File Offset: 0x00161E74
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || sourceType == typeof(Stream) || sourceType == typeof(Uri) || sourceType == typeof(byte[]) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x06004107 RID: 16647 RVA: 0x001638D4 File Offset: 0x00161ED4
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			if (!(destinationType == typeof(string)))
			{
				return base.CanConvertTo(context, destinationType);
			}
			if (context == null || context.Instance == null)
			{
				return true;
			}
			if (!(context.Instance is ImageSource))
			{
				throw new ArgumentException(SR.Get("General_Expected_Type", new object[]
				{
					"ImageSource"
				}), "context");
			}
			return ((ImageSource)context.Instance).CanSerializeToString();
		}

		// Token: 0x06004108 RID: 16648 RVA: 0x0016394C File Offset: 0x00161F4C
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			object result;
			try
			{
				if (value == null)
				{
					throw base.GetConvertFromException(value);
				}
				if ((value is string && !string.IsNullOrEmpty((string)value)) || value is Uri)
				{
					UriHolder uriFromUriContext = TypeConverterHelper.GetUriFromUriContext(context, value);
					result = BitmapFrame.CreateFromUriOrStream(uriFromUriContext.BaseUri, uriFromUriContext.OriginalUri, null, BitmapCreateOptions.None, BitmapCacheOption.Default, null);
				}
				else
				{
					if (value is byte[])
					{
						byte[] array = (byte[])value;
						if (array != null)
						{
							Stream stream = this.GetBitmapStream(array);
							if (stream == null)
							{
								stream = new MemoryStream(array);
							}
							return BitmapFrame.Create(stream, BitmapCreateOptions.None, BitmapCacheOption.Default);
						}
					}
					else if (value is Stream)
					{
						return BitmapFrame.Create((Stream)value, BitmapCreateOptions.None, BitmapCacheOption.Default);
					}
					result = base.ConvertFrom(context, culture, value);
				}
			}
			catch (Exception ex)
			{
				if (!CriticalExceptions.IsCriticalException(ex))
				{
					if (context == null && CoreAppContextSwitches.OverrideExceptionWithNullReferenceException)
					{
						throw new NullReferenceException();
					}
					IProvideValueTarget provideValueTarget = ((context != null) ? context.GetService(typeof(IProvideValueTarget)) : null) as IProvideValueTarget;
					if (provideValueTarget != null)
					{
						IProvidePropertyFallback providePropertyFallback = provideValueTarget.TargetObject as IProvidePropertyFallback;
						DependencyProperty dependencyProperty = provideValueTarget.TargetProperty as DependencyProperty;
						if (providePropertyFallback != null && dependencyProperty != null && providePropertyFallback.CanProvidePropertyFallback(dependencyProperty.Name))
						{
							return providePropertyFallback.ProvidePropertyFallback(dependencyProperty.Name, ex);
						}
					}
				}
				throw;
			}
			return result;
		}

		// Token: 0x06004109 RID: 16649 RVA: 0x00163A98 File Offset: 0x00162098
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType != null && value is ImageSource)
			{
				ImageSource imageSource = (ImageSource)value;
				if (destinationType == typeof(string))
				{
					if (context != null && context.Instance != null && !imageSource.CanSerializeToString())
					{
						throw new NotSupportedException(SR.Get("Converter_ConvertToNotSupported"));
					}
					return imageSource.ConvertToString(null, culture);
				}
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}

		// Token: 0x0600410A RID: 16650 RVA: 0x00163B08 File Offset: 0x00162108
		private unsafe Stream GetBitmapStream(byte[] rawData)
		{
			fixed (byte[] array = rawData)
			{
				byte* ptr;
				if (rawData == null || array.Length == 0)
				{
					ptr = null;
				}
				else
				{
					ptr = &array[0];
				}
				IntPtr intPtr = (IntPtr)((void*)ptr);
				if (intPtr == IntPtr.Zero)
				{
					return null;
				}
				if (Marshal.ReadInt16(intPtr) != 7189)
				{
					return null;
				}
				ImageSourceConverter.OBJECTHEADER objectheader = (ImageSourceConverter.OBJECTHEADER)Marshal.PtrToStructure(intPtr, typeof(ImageSourceConverter.OBJECTHEADER));
				if (Encoding.ASCII.GetString(rawData, (int)(objectheader.headersize + 12), 6) != "PBrush")
				{
					return null;
				}
				byte[] bytes = Encoding.ASCII.GetBytes("BM");
				for (int i = (int)(objectheader.headersize + 18); i < (int)(objectheader.headersize + 510); i++)
				{
					if (bytes[0] == ptr[i] && bytes[1] == ptr[i + 1])
					{
						return new MemoryStream(rawData, i, rawData.Length - i);
					}
				}
			}
			return null;
		}

		// Token: 0x0200066C RID: 1644
		private struct OBJECTHEADER
		{
			// Token: 0x0400296B RID: 10603
			public short signature;

			// Token: 0x0400296C RID: 10604
			public short headersize;

			// Token: 0x0400296D RID: 10605
			public short objectType;

			// Token: 0x0400296E RID: 10606
			public short nameLen;

			// Token: 0x0400296F RID: 10607
			public short classLen;

			// Token: 0x04002970 RID: 10608
			public short nameOffset;

			// Token: 0x04002971 RID: 10609
			public short classOffset;

			// Token: 0x04002972 RID: 10610
			public short width;

			// Token: 0x04002973 RID: 10611
			public short height;

			// Token: 0x04002974 RID: 10612
			public IntPtr pInfo;
		}
	}
}
