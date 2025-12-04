using System;
using System.Collections;
using System.ComponentModel;
using System.Text;
using System.Windows.Ink;
using MS.Internal.PresentationCore;
using MS.Win32;

namespace System.Windows
{
	// Token: 0x02000421 RID: 1057
	public static class DataFormats
	{
		// Token: 0x06002D0B RID: 11531 RVA: 0x00122408 File Offset: 0x00120A08
		public static DataFormat GetDataFormat(int id)
		{
			return DataFormats.InternalGetDataFormat(id);
		}

		// Token: 0x06002D0C RID: 11532 RVA: 0x00122410 File Offset: 0x00120A10
		public static DataFormat GetDataFormat(string format)
		{
			if (format == null)
			{
				throw new ArgumentNullException("format");
			}
			if (format == string.Empty)
			{
				throw new ArgumentException(SR.Get("DataObject_EmptyFormatNotAllowed"));
			}
			DataFormats.EnsurePredefined();
			object formatListlock = DataFormats._formatListlock;
			DataFormat result;
			lock (formatListlock)
			{
				for (int i = 0; i < DataFormats._formatList.Count; i++)
				{
					DataFormat dataFormat = (DataFormat)DataFormats._formatList[i];
					if (dataFormat.Name.Equals(format))
					{
						return dataFormat;
					}
				}
				for (int j = 0; j < DataFormats._formatList.Count; j++)
				{
					DataFormat dataFormat2 = (DataFormat)DataFormats._formatList[j];
					if (string.Compare(dataFormat2.Name, format, StringComparison.OrdinalIgnoreCase) == 0)
					{
						return dataFormat2;
					}
				}
				int num = UnsafeNativeMethods.RegisterClipboardFormat(format);
				if (num == 0)
				{
					throw new Win32Exception();
				}
				int index = DataFormats._formatList.Add(new DataFormat(format, num));
				result = (DataFormat)DataFormats._formatList[index];
			}
			return result;
		}

		// Token: 0x06002D0D RID: 11533 RVA: 0x00122538 File Offset: 0x00120B38
		internal static string ConvertToDataFormats(TextDataFormat textDataformat)
		{
			string result = DataFormats.UnicodeText;
			switch (textDataformat)
			{
			case TextDataFormat.Text:
				result = DataFormats.Text;
				break;
			case TextDataFormat.UnicodeText:
				result = DataFormats.UnicodeText;
				break;
			case TextDataFormat.Rtf:
				result = DataFormats.Rtf;
				break;
			case TextDataFormat.Html:
				result = DataFormats.Html;
				break;
			case TextDataFormat.CommaSeparatedValue:
				result = DataFormats.CommaSeparatedValue;
				break;
			case TextDataFormat.Xaml:
				result = DataFormats.Xaml;
				break;
			}
			return result;
		}

		// Token: 0x06002D0E RID: 11534 RVA: 0x0012259A File Offset: 0x00120B9A
		internal static bool IsValidTextDataFormat(TextDataFormat textDataFormat)
		{
			return textDataFormat == TextDataFormat.Text || textDataFormat == TextDataFormat.UnicodeText || textDataFormat == TextDataFormat.Rtf || textDataFormat == TextDataFormat.Html || textDataFormat == TextDataFormat.CommaSeparatedValue || textDataFormat == TextDataFormat.Xaml;
		}

		// Token: 0x06002D0F RID: 11535 RVA: 0x001225B8 File Offset: 0x00120BB8
		private static DataFormat InternalGetDataFormat(int id)
		{
			DataFormats.EnsurePredefined();
			object formatListlock = DataFormats._formatListlock;
			DataFormat result;
			lock (formatListlock)
			{
				for (int i = 0; i < DataFormats._formatList.Count; i++)
				{
					DataFormat dataFormat = (DataFormat)DataFormats._formatList[i];
					if ((dataFormat.Id & 65535) == (id & 65535))
					{
						return dataFormat;
					}
				}
				StringBuilder stringBuilder = new StringBuilder(260);
				if (UnsafeNativeMethods.GetClipboardFormatName(id, stringBuilder, stringBuilder.Capacity) == 0)
				{
					stringBuilder.Length = 0;
					stringBuilder.Append("Format").Append(id);
				}
				int index = DataFormats._formatList.Add(new DataFormat(stringBuilder.ToString(), id));
				result = (DataFormat)DataFormats._formatList[index];
			}
			return result;
		}

		// Token: 0x06002D10 RID: 11536 RVA: 0x0012269C File Offset: 0x00120C9C
		private static void EnsurePredefined()
		{
			object formatListlock = DataFormats._formatListlock;
			lock (formatListlock)
			{
				if (DataFormats._formatList == null)
				{
					DataFormats._formatList = new ArrayList(19);
					DataFormats._formatList.Add(new DataFormat(DataFormats.UnicodeText, 13));
					DataFormats._formatList.Add(new DataFormat(DataFormats.Text, 1));
					DataFormats._formatList.Add(new DataFormat(DataFormats.Bitmap, 2));
					DataFormats._formatList.Add(new DataFormat(DataFormats.MetafilePicture, 3));
					DataFormats._formatList.Add(new DataFormat(DataFormats.EnhancedMetafile, 14));
					DataFormats._formatList.Add(new DataFormat(DataFormats.Dif, 5));
					DataFormats._formatList.Add(new DataFormat(DataFormats.Tiff, 6));
					DataFormats._formatList.Add(new DataFormat(DataFormats.OemText, 7));
					DataFormats._formatList.Add(new DataFormat(DataFormats.Dib, 8));
					DataFormats._formatList.Add(new DataFormat(DataFormats.Palette, 9));
					DataFormats._formatList.Add(new DataFormat(DataFormats.PenData, 10));
					DataFormats._formatList.Add(new DataFormat(DataFormats.Riff, 11));
					DataFormats._formatList.Add(new DataFormat(DataFormats.WaveAudio, 12));
					DataFormats._formatList.Add(new DataFormat(DataFormats.SymbolicLink, 4));
					DataFormats._formatList.Add(new DataFormat(DataFormats.FileDrop, 15));
					DataFormats._formatList.Add(new DataFormat(DataFormats.Locale, 16));
					int num = UnsafeNativeMethods.RegisterClipboardFormat(DataFormats.Xaml);
					if (num != 0)
					{
						DataFormats._formatList.Add(new DataFormat(DataFormats.Xaml, num));
					}
					int num2 = UnsafeNativeMethods.RegisterClipboardFormat(DataFormats.ApplicationTrust);
					if (num2 != 0)
					{
						DataFormats._formatList.Add(new DataFormat(DataFormats.ApplicationTrust, num2));
					}
					int num3 = UnsafeNativeMethods.RegisterClipboardFormat(StrokeCollection.InkSerializedFormat);
					if (num3 != 0)
					{
						DataFormats._formatList.Add(new DataFormat(StrokeCollection.InkSerializedFormat, num3));
					}
				}
			}
		}

		// Token: 0x04001E39 RID: 7737
		public static readonly string Text = "Text";

		// Token: 0x04001E3A RID: 7738
		public static readonly string UnicodeText = "UnicodeText";

		// Token: 0x04001E3B RID: 7739
		public static readonly string Dib = "DeviceIndependentBitmap";

		// Token: 0x04001E3C RID: 7740
		public static readonly string Bitmap = "Bitmap";

		// Token: 0x04001E3D RID: 7741
		public static readonly string EnhancedMetafile = "EnhancedMetafile";

		// Token: 0x04001E3E RID: 7742
		public static readonly string MetafilePicture = "MetaFilePict";

		// Token: 0x04001E3F RID: 7743
		public static readonly string SymbolicLink = "SymbolicLink";

		// Token: 0x04001E40 RID: 7744
		public static readonly string Dif = "DataInterchangeFormat";

		// Token: 0x04001E41 RID: 7745
		public static readonly string Tiff = "TaggedImageFileFormat";

		// Token: 0x04001E42 RID: 7746
		public static readonly string OemText = "OEMText";

		// Token: 0x04001E43 RID: 7747
		public static readonly string Palette = "Palette";

		// Token: 0x04001E44 RID: 7748
		public static readonly string PenData = "PenData";

		// Token: 0x04001E45 RID: 7749
		public static readonly string Riff = "RiffAudio";

		// Token: 0x04001E46 RID: 7750
		public static readonly string WaveAudio = "WaveAudio";

		// Token: 0x04001E47 RID: 7751
		public static readonly string FileDrop = "FileDrop";

		// Token: 0x04001E48 RID: 7752
		public static readonly string Locale = "Locale";

		// Token: 0x04001E49 RID: 7753
		public static readonly string Html = "HTML Format";

		// Token: 0x04001E4A RID: 7754
		public static readonly string Rtf = "Rich Text Format";

		// Token: 0x04001E4B RID: 7755
		public static readonly string CommaSeparatedValue = "CSV";

		// Token: 0x04001E4C RID: 7756
		public static readonly string StringFormat = typeof(string).FullName;

		// Token: 0x04001E4D RID: 7757
		public static readonly string Serializable = "PersistentObject";

		// Token: 0x04001E4E RID: 7758
		public static readonly string Xaml = "Xaml";

		// Token: 0x04001E4F RID: 7759
		public static readonly string XamlPackage = "XamlPackage";

		// Token: 0x04001E50 RID: 7760
		internal static readonly string ApplicationTrust = "ApplicationTrust";

		// Token: 0x04001E51 RID: 7761
		internal static readonly string FileName = "FileName";

		// Token: 0x04001E52 RID: 7762
		internal static readonly string FileNameW = "FileNameW";

		// Token: 0x04001E53 RID: 7763
		private static ArrayList _formatList;

		// Token: 0x04001E54 RID: 7764
		private static object _formatListlock = new object();
	}
}
