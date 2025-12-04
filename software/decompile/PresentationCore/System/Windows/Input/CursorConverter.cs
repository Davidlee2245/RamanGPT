using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.Net;
using System.Reflection;
using System.Windows.Media;
using MS.Internal;
using MS.Internal.PresentationCore;

namespace System.Windows.Input
{
	// Token: 0x0200047A RID: 1146
	public class CursorConverter : TypeConverter
	{
		// Token: 0x06003026 RID: 12326 RVA: 0x00128D67 File Offset: 0x00127367
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string);
		}

		// Token: 0x06003027 RID: 12327 RVA: 0x00128D67 File Offset: 0x00127367
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(string);
		}

		// Token: 0x06003028 RID: 12328 RVA: 0x0012CAB8 File Offset: 0x0012B0B8
		private PropertyInfo[] GetProperties()
		{
			return typeof(Cursors).GetProperties(BindingFlags.Static | BindingFlags.Public);
		}

		// Token: 0x06003029 RID: 12329 RVA: 0x0012CACC File Offset: 0x0012B0CC
		public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
		{
			if (this._standardValues == null)
			{
				ArrayList arrayList = new ArrayList();
				foreach (PropertyInfo propertyInfo in this.GetProperties())
				{
					object[] index = null;
					arrayList.Add(propertyInfo.GetValue(null, index));
				}
				this._standardValues = new TypeConverter.StandardValuesCollection(arrayList.ToArray());
			}
			return this._standardValues;
		}

		// Token: 0x0600302A RID: 12330 RVA: 0x00087B3A File Offset: 0x0008613A
		public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x0600302B RID: 12331 RVA: 0x0012CB2C File Offset: 0x0012B12C
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value is string)
			{
				string text = ((string)value).Trim();
				if (!(text != string.Empty))
				{
					return null;
				}
				if (text.LastIndexOf(".", StringComparison.Ordinal) == -1)
				{
					switch ((CursorType)Enum.Parse(typeof(CursorType), text))
					{
					case CursorType.None:
						return Cursors.None;
					case CursorType.No:
						return Cursors.No;
					case CursorType.Arrow:
						return Cursors.Arrow;
					case CursorType.AppStarting:
						return Cursors.AppStarting;
					case CursorType.Cross:
						return Cursors.Cross;
					case CursorType.Help:
						return Cursors.Help;
					case CursorType.IBeam:
						return Cursors.IBeam;
					case CursorType.SizeAll:
						return Cursors.SizeAll;
					case CursorType.SizeNESW:
						return Cursors.SizeNESW;
					case CursorType.SizeNS:
						return Cursors.SizeNS;
					case CursorType.SizeNWSE:
						return Cursors.SizeNWSE;
					case CursorType.SizeWE:
						return Cursors.SizeWE;
					case CursorType.UpArrow:
						return Cursors.UpArrow;
					case CursorType.Wait:
						return Cursors.Wait;
					case CursorType.Hand:
						return Cursors.Hand;
					case CursorType.Pen:
						return Cursors.Pen;
					case CursorType.ScrollNS:
						return Cursors.ScrollNS;
					case CursorType.ScrollWE:
						return Cursors.ScrollWE;
					case CursorType.ScrollAll:
						return Cursors.ScrollAll;
					case CursorType.ScrollN:
						return Cursors.ScrollN;
					case CursorType.ScrollS:
						return Cursors.ScrollS;
					case CursorType.ScrollW:
						return Cursors.ScrollW;
					case CursorType.ScrollE:
						return Cursors.ScrollE;
					case CursorType.ScrollNW:
						return Cursors.ScrollNW;
					case CursorType.ScrollNE:
						return Cursors.ScrollNE;
					case CursorType.ScrollSW:
						return Cursors.ScrollSW;
					case CursorType.ScrollSE:
						return Cursors.ScrollSE;
					case CursorType.ArrowCD:
						return Cursors.ArrowCD;
					}
				}
				else if (text.EndsWith(".cur", StringComparison.OrdinalIgnoreCase) || text.EndsWith(".ani", StringComparison.OrdinalIgnoreCase))
				{
					UriHolder uriFromUriContext = TypeConverterHelper.GetUriFromUriContext(context, text);
					Uri resolvedUri = BindUriHelper.GetResolvedUri(uriFromUriContext.BaseUri, uriFromUriContext.OriginalUri);
					if (resolvedUri.IsAbsoluteUri && resolvedUri.IsFile)
					{
						return new Cursor(resolvedUri.LocalPath);
					}
					WebRequest request = WpfWebRequestHelper.CreateRequest(resolvedUri);
					WpfWebRequestHelper.ConfigCachePolicy(request, false);
					return new Cursor(WpfWebRequestHelper.GetResponseStream(request));
				}
			}
			throw base.GetConvertFromException(value);
		}

		// Token: 0x0600302C RID: 12332 RVA: 0x0012CD20 File Offset: 0x0012B320
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == null)
			{
				throw new ArgumentNullException("destinationType");
			}
			if (!(destinationType == typeof(string)))
			{
				throw base.GetConvertToException(value, destinationType);
			}
			Cursor cursor = value as Cursor;
			if (cursor != null)
			{
				return cursor.ToString();
			}
			return string.Empty;
		}

		// Token: 0x04001F6C RID: 8044
		private TypeConverter.StandardValuesCollection _standardValues;
	}
}
