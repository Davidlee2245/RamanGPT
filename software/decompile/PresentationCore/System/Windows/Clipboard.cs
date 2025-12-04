using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Threading;
using System.Windows.Media.Imaging;
using MS.Internal;
using MS.Internal.PresentationCore;
using MS.Win32;

namespace System.Windows
{
	// Token: 0x0200041F RID: 1055
	public static class Clipboard
	{
		// Token: 0x06002CDB RID: 11483 RVA: 0x00121B10 File Offset: 0x00120110
		public static void Clear()
		{
			int num = 10;
			for (;;)
			{
				int num2 = OleServicesContext.CurrentOleServicesContext.OleSetClipboard(null);
				if (NativeMethods.Succeeded(num2))
				{
					break;
				}
				if (--num == 0)
				{
					Marshal.ThrowExceptionForHR(num2);
				}
				Thread.Sleep(100);
			}
		}

		// Token: 0x06002CDC RID: 11484 RVA: 0x00121B4A File Offset: 0x0012014A
		public static bool ContainsAudio()
		{
			return Clipboard.ContainsDataInternal(DataFormats.WaveAudio);
		}

		// Token: 0x06002CDD RID: 11485 RVA: 0x00121B56 File Offset: 0x00120156
		public static bool ContainsData(string format)
		{
			if (format == null)
			{
				throw new ArgumentNullException("format");
			}
			if (format == string.Empty)
			{
				throw new ArgumentException(SR.Get("DataObject_EmptyFormatNotAllowed"));
			}
			return Clipboard.ContainsDataInternal(format);
		}

		// Token: 0x06002CDE RID: 11486 RVA: 0x00121B89 File Offset: 0x00120189
		public static bool ContainsFileDropList()
		{
			return Clipboard.ContainsDataInternal(DataFormats.FileDrop);
		}

		// Token: 0x06002CDF RID: 11487 RVA: 0x00121B95 File Offset: 0x00120195
		public static bool ContainsImage()
		{
			return Clipboard.ContainsDataInternal(DataFormats.Bitmap);
		}

		// Token: 0x06002CE0 RID: 11488 RVA: 0x00121BA1 File Offset: 0x001201A1
		public static bool ContainsText()
		{
			return Clipboard.ContainsDataInternal(DataFormats.UnicodeText);
		}

		// Token: 0x06002CE1 RID: 11489 RVA: 0x00121BAD File Offset: 0x001201AD
		public static bool ContainsText(TextDataFormat format)
		{
			if (!DataFormats.IsValidTextDataFormat(format))
			{
				throw new InvalidEnumArgumentException("format", (int)format, typeof(TextDataFormat));
			}
			return Clipboard.ContainsDataInternal(DataFormats.ConvertToDataFormats(format));
		}

		// Token: 0x06002CE2 RID: 11490 RVA: 0x00121BD8 File Offset: 0x001201D8
		public static void Flush()
		{
			int num = 10;
			for (;;)
			{
				int hr = OleServicesContext.CurrentOleServicesContext.OleFlushClipboard();
				if (NativeMethods.Succeeded(hr))
				{
					break;
				}
				if (--num == 0)
				{
					SecurityHelper.ThrowExceptionForHR(hr);
				}
				Thread.Sleep(100);
			}
		}

		// Token: 0x06002CE3 RID: 11491 RVA: 0x00121C11 File Offset: 0x00120211
		public static Stream GetAudioStream()
		{
			return Clipboard.GetDataInternal(DataFormats.WaveAudio) as Stream;
		}

		// Token: 0x06002CE4 RID: 11492 RVA: 0x00121C22 File Offset: 0x00120222
		public static object GetData(string format)
		{
			if (format == null)
			{
				throw new ArgumentNullException("format");
			}
			if (format == string.Empty)
			{
				throw new ArgumentException(SR.Get("DataObject_EmptyFormatNotAllowed"));
			}
			return Clipboard.GetDataInternal(format);
		}

		// Token: 0x06002CE5 RID: 11493 RVA: 0x00121C58 File Offset: 0x00120258
		public static StringCollection GetFileDropList()
		{
			StringCollection stringCollection = new StringCollection();
			string[] array = Clipboard.GetDataInternal(DataFormats.FileDrop) as string[];
			if (array != null)
			{
				stringCollection.AddRange(array);
			}
			return stringCollection;
		}

		// Token: 0x06002CE6 RID: 11494 RVA: 0x00121C86 File Offset: 0x00120286
		public static BitmapSource GetImage()
		{
			return Clipboard.GetDataInternal(DataFormats.Bitmap) as BitmapSource;
		}

		// Token: 0x06002CE7 RID: 11495 RVA: 0x00121C97 File Offset: 0x00120297
		public static string GetText()
		{
			return Clipboard.GetText(TextDataFormat.UnicodeText);
		}

		// Token: 0x06002CE8 RID: 11496 RVA: 0x00121CA0 File Offset: 0x001202A0
		public static string GetText(TextDataFormat format)
		{
			if (!DataFormats.IsValidTextDataFormat(format))
			{
				throw new InvalidEnumArgumentException("format", (int)format, typeof(TextDataFormat));
			}
			string text = (string)Clipboard.GetDataInternal(DataFormats.ConvertToDataFormats(format));
			if (text != null)
			{
				return text;
			}
			return string.Empty;
		}

		// Token: 0x06002CE9 RID: 11497 RVA: 0x00121CE6 File Offset: 0x001202E6
		public static void SetAudio(byte[] audioBytes)
		{
			if (audioBytes == null)
			{
				throw new ArgumentNullException("audioBytes");
			}
			Clipboard.SetAudio(new MemoryStream(audioBytes));
		}

		// Token: 0x06002CEA RID: 11498 RVA: 0x00121D01 File Offset: 0x00120301
		public static void SetAudio(Stream audioStream)
		{
			if (audioStream == null)
			{
				throw new ArgumentNullException("audioStream");
			}
			Clipboard.SetDataInternal(DataFormats.WaveAudio, audioStream);
		}

		// Token: 0x06002CEB RID: 11499 RVA: 0x00121D1C File Offset: 0x0012031C
		public static void SetData(string format, object data)
		{
			if (format == null)
			{
				throw new ArgumentNullException("format");
			}
			if (format == string.Empty)
			{
				throw new ArgumentException(SR.Get("DataObject_EmptyFormatNotAllowed"));
			}
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			Clipboard.SetDataInternal(format, data);
		}

		// Token: 0x06002CEC RID: 11500 RVA: 0x00121D6C File Offset: 0x0012036C
		public static void SetFileDropList(StringCollection fileDropList)
		{
			if (fileDropList == null)
			{
				throw new ArgumentNullException("fileDropList");
			}
			if (fileDropList.Count == 0)
			{
				throw new ArgumentException(SR.Get("DataObject_FileDropListIsEmpty", new object[]
				{
					fileDropList
				}));
			}
			foreach (string path in fileDropList)
			{
				try
				{
					Path.GetFullPath(path);
				}
				catch (ArgumentException)
				{
					throw new ArgumentException(SR.Get("DataObject_FileDropListHasInvalidFileDropPath", new object[]
					{
						fileDropList
					}));
				}
			}
			string[] array = new string[fileDropList.Count];
			fileDropList.CopyTo(array, 0);
			Clipboard.SetDataInternal(DataFormats.FileDrop, array);
		}

		// Token: 0x06002CED RID: 11501 RVA: 0x00121E34 File Offset: 0x00120434
		public static void SetImage(BitmapSource image)
		{
			if (image == null)
			{
				throw new ArgumentNullException("image");
			}
			Clipboard.SetDataInternal(DataFormats.Bitmap, image);
		}

		// Token: 0x06002CEE RID: 11502 RVA: 0x00121E4F File Offset: 0x0012044F
		public static void SetText(string text)
		{
			if (text == null)
			{
				throw new ArgumentNullException("text");
			}
			Clipboard.SetText(text, TextDataFormat.UnicodeText);
		}

		// Token: 0x06002CEF RID: 11503 RVA: 0x00121E66 File Offset: 0x00120466
		public static void SetText(string text, TextDataFormat format)
		{
			if (text == null)
			{
				throw new ArgumentNullException("text");
			}
			if (!DataFormats.IsValidTextDataFormat(format))
			{
				throw new InvalidEnumArgumentException("format", (int)format, typeof(TextDataFormat));
			}
			Clipboard.SetDataInternal(DataFormats.ConvertToDataFormats(format), text);
		}

		// Token: 0x06002CF0 RID: 11504 RVA: 0x00121EA0 File Offset: 0x001204A0
		public static IDataObject GetDataObject()
		{
			return Clipboard.GetDataObjectInternal();
		}

		// Token: 0x06002CF1 RID: 11505 RVA: 0x00121EA8 File Offset: 0x001204A8
		public static bool IsCurrent(IDataObject data)
		{
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			bool result = false;
			if (data is IDataObject)
			{
				int num = 10;
				int num2;
				for (;;)
				{
					num2 = OleServicesContext.CurrentOleServicesContext.OleIsCurrentClipboard((IDataObject)data);
					if (NativeMethods.Succeeded(num2) || --num == 0)
					{
						break;
					}
					Thread.Sleep(100);
				}
				if (num2 == 0)
				{
					result = true;
				}
				else if (!NativeMethods.Succeeded(num2))
				{
					throw new ExternalException("OleIsCurrentClipboard()", num2);
				}
			}
			return result;
		}

		// Token: 0x06002CF2 RID: 11506 RVA: 0x00121F15 File Offset: 0x00120515
		public static void SetDataObject(object data)
		{
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			Clipboard.SetDataObject(data, false);
		}

		// Token: 0x06002CF3 RID: 11507 RVA: 0x00121F2C File Offset: 0x0012052C
		public static void SetDataObject(object data, bool copy)
		{
			Clipboard.CriticalSetDataObject(data, copy);
		}

		// Token: 0x06002CF4 RID: 11508 RVA: 0x00121F38 File Offset: 0x00120538
		[FriendAccessAllowed]
		internal static void CriticalSetDataObject(object data, bool copy)
		{
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			IDataObject dataObject;
			if (data is DataObject)
			{
				dataObject = (DataObject)data;
			}
			else if (data is IDataObject)
			{
				dataObject = (IDataObject)data;
			}
			else
			{
				dataObject = new DataObject(data);
			}
			int num = 10;
			for (;;)
			{
				int num2 = OleServicesContext.CurrentOleServicesContext.OleSetClipboard(dataObject);
				if (NativeMethods.Succeeded(num2))
				{
					break;
				}
				if (--num == 0)
				{
					Marshal.ThrowExceptionForHR(num2);
				}
				Thread.Sleep(100);
			}
			if (copy)
			{
				Thread.Sleep(10);
				Clipboard.Flush();
			}
		}

		// Token: 0x06002CF5 RID: 11509 RVA: 0x00121FB8 File Offset: 0x001205B8
		[FriendAccessAllowed]
		internal static bool IsClipboardPopulated()
		{
			return Clipboard.GetDataObjectInternal() != null;
		}

		// Token: 0x17000894 RID: 2196
		// (get) Token: 0x06002CF6 RID: 11510 RVA: 0x00121FC2 File Offset: 0x001205C2
		private static bool IsDeviceGuardEnabled
		{
			get
			{
				if (Clipboard._isDeviceGuardEnabled < 0)
				{
					return false;
				}
				if (Clipboard._isDeviceGuardEnabled > 0)
				{
					return true;
				}
				bool flag = Clipboard.IsDynamicCodePolicyEnabled();
				Clipboard._isDeviceGuardEnabled = (flag ? 1 : -1);
				return flag;
			}
		}

		// Token: 0x06002CF7 RID: 11511 RVA: 0x00121FEC File Offset: 0x001205EC
		private static bool IsDynamicCodePolicyEnabled()
		{
			bool result = false;
			IntPtr intPtr = IntPtr.Zero;
			try
			{
				intPtr = LoadLibraryHelper.SecureLoadLibraryEx("wldp.dll", IntPtr.Zero, UnsafeNativeMethods.LoadLibraryFlags.LOAD_LIBRARY_SEARCH_SYSTEM32);
				if (intPtr != IntPtr.Zero && UnsafeNativeMethods.GetProcAddressNoThrow(new HandleRef(null, intPtr), "WldpIsDynamicCodePolicyEnabled") != IntPtr.Zero && UnsafeNativeMethods.WldpIsDynamicCodePolicyEnabled(out result) != 0)
				{
					result = false;
				}
			}
			catch
			{
			}
			finally
			{
				if (intPtr != IntPtr.Zero)
				{
					UnsafeNativeMethods.FreeLibrary(intPtr);
				}
			}
			return result;
		}

		// Token: 0x06002CF8 RID: 11512 RVA: 0x00122084 File Offset: 0x00120684
		private static IDataObject GetDataObjectInternal()
		{
			int num = 10;
			IDataObject dataObject;
			for (;;)
			{
				dataObject = null;
				int num2 = OleServicesContext.CurrentOleServicesContext.OleGetClipboard(ref dataObject);
				if (NativeMethods.Succeeded(num2))
				{
					break;
				}
				if (--num == 0)
				{
					Marshal.ThrowExceptionForHR(num2);
				}
				Thread.Sleep(100);
			}
			IDataObject result;
			if (dataObject is IDataObject && !Marshal.IsComObject(dataObject))
			{
				result = (IDataObject)dataObject;
			}
			else if (dataObject != null)
			{
				result = new DataObject(dataObject);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06002CF9 RID: 11513 RVA: 0x001220EC File Offset: 0x001206EC
		private static bool ContainsDataInternal(string format)
		{
			bool result = false;
			if (Clipboard.IsDataFormatAutoConvert(format))
			{
				string[] mappedFormats = DataObject.GetMappedFormats(format);
				for (int i = 0; i < mappedFormats.Length; i++)
				{
					if (SafeNativeMethods.IsClipboardFormatAvailable(DataFormats.GetDataFormat(mappedFormats[i]).Id))
					{
						result = true;
						break;
					}
				}
			}
			else
			{
				result = SafeNativeMethods.IsClipboardFormatAvailable(DataFormats.GetDataFormat(format).Id);
			}
			return result;
		}

		// Token: 0x06002CFA RID: 11514 RVA: 0x00122144 File Offset: 0x00120744
		private static object GetDataInternal(string format)
		{
			IDataObject dataObject = Clipboard.GetDataObject();
			if (dataObject != null)
			{
				bool autoConvert = Clipboard.IsDataFormatAutoConvert(format);
				return dataObject.GetData(format, autoConvert);
			}
			return null;
		}

		// Token: 0x06002CFB RID: 11515 RVA: 0x00122174 File Offset: 0x00120774
		private static void SetDataInternal(string format, object data)
		{
			bool autoConvert = Clipboard.IsDataFormatAutoConvert(format);
			DataObject dataObject = new DataObject();
			((IDataObject)dataObject).SetData(format, data, autoConvert);
			Clipboard.SetDataObject(dataObject, true);
		}

		// Token: 0x06002CFC RID: 11516 RVA: 0x001221A4 File Offset: 0x001207A4
		private static bool IsDataFormatAutoConvert(string format)
		{
			return string.CompareOrdinal(format, DataFormats.FileDrop) == 0 || string.CompareOrdinal(format, DataFormats.Bitmap) == 0;
		}

		// Token: 0x04001E34 RID: 7732
		private const int OleRetryCount = 10;

		// Token: 0x04001E35 RID: 7733
		private const int OleRetryDelay = 100;

		// Token: 0x04001E36 RID: 7734
		private const int OleFlushDelay = 10;

		// Token: 0x04001E37 RID: 7735
		private static int _isDeviceGuardEnabled;
	}
}
