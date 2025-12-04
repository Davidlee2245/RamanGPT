using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.IO.Packaging;
using System.Runtime.InteropServices;
using System.Windows.Navigation;
using MS.Internal.PresentationCore;
using MS.Win32;

namespace MS.Internal.FontCache
{
	// Token: 0x020002C5 RID: 709
	[FriendAccessAllowed]
	internal static class Util
	{
		// Token: 0x170005F9 RID: 1529
		// (get) Token: 0x06001E3E RID: 7742 RVA: 0x000E3B94 File Offset: 0x000E2194
		internal static string CompositeFontExtension
		{
			get
			{
				return Util.SupportedExtensions[0];
			}
		}

		// Token: 0x170005FA RID: 1530
		// (get) Token: 0x06001E40 RID: 7744 RVA: 0x000E3C3A File Offset: 0x000E223A
		internal static string WindowsFontsLocalPath
		{
			get
			{
				return Util._windowsFontsLocalPath;
			}
		}

		// Token: 0x170005FB RID: 1531
		// (get) Token: 0x06001E41 RID: 7745 RVA: 0x000E3C41 File Offset: 0x000E2241
		internal static float PixelsPerDip
		{
			get
			{
				return (float)Util.Dpi / 96f;
			}
		}

		// Token: 0x170005FC RID: 1532
		// (get) Token: 0x06001E42 RID: 7746 RVA: 0x000E3C50 File Offset: 0x000E2250
		internal static int Dpi
		{
			get
			{
				if (!Util._dpiInitialized)
				{
					object dpiLock = Util._dpiLock;
					lock (dpiLock)
					{
						if (!Util._dpiInitialized)
						{
							HandleRef hWnd = new HandleRef(null, IntPtr.Zero);
							IntPtr dc = UnsafeNativeMethods.GetDC(hWnd);
							if (dc == IntPtr.Zero)
							{
								throw new Win32Exception();
							}
							try
							{
								Util._dpi = UnsafeNativeMethods.GetDeviceCaps(new HandleRef(null, dc), 90);
								Util._dpiInitialized = true;
							}
							finally
							{
								UnsafeNativeMethods.ReleaseDC(hWnd, new HandleRef(null, dc));
							}
						}
					}
				}
				return Util._dpi;
			}
		}

		// Token: 0x170005FD RID: 1533
		// (get) Token: 0x06001E43 RID: 7747 RVA: 0x000E3CFC File Offset: 0x000E22FC
		internal static Uri WindowsFontsUriObject
		{
			get
			{
				return Util._windowsFontsUriObject;
			}
		}

		// Token: 0x170005FE RID: 1534
		// (get) Token: 0x06001E44 RID: 7748 RVA: 0x000E3D03 File Offset: 0x000E2303
		internal static string WindowsFontsUriString
		{
			get
			{
				return Util._windowsFontsUriString;
			}
		}

		// Token: 0x06001E45 RID: 7749 RVA: 0x000E3D0C File Offset: 0x000E230C
		internal static bool IsReferenceToWindowsFonts(string s)
		{
			if (string.IsNullOrEmpty(s) || s[0] == '#')
			{
				return true;
			}
			int num = s.IndexOf('#');
			if (num < 0)
			{
				num = s.Length;
			}
			if (s.IndexOfAny(Util.InvalidFileNameChars, 0, num) >= 0)
			{
				return false;
			}
			for (int i = s.IndexOf('%', 0, num); i >= 0; i = s.IndexOf('%', i, num - i))
			{
				char value = Uri.HexUnescape(s, ref i);
				if (Array.IndexOf<char>(Util.InvalidFileNameChars, value) >= 0)
				{
					return false;
				}
			}
			if (s[0] == '.')
			{
				int j;
				for (j = 1; j < num; j++)
				{
					if (s[j] != '.')
					{
						break;
					}
				}
				while (j < num && char.IsWhiteSpace(s[j]))
				{
					j++;
				}
				if (j == num)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06001E46 RID: 7750 RVA: 0x000E3DCC File Offset: 0x000E23CC
		internal static bool IsSupportedSchemeForAbsoluteFontFamilyUri(Uri absoluteUri)
		{
			return absoluteUri.IsFile;
		}

		// Token: 0x06001E47 RID: 7751 RVA: 0x000E3DD4 File Offset: 0x000E23D4
		internal static void SplitFontFaceIndex(Uri fontUri, out Uri fontSourceUri, out int faceIndex)
		{
			string components = fontUri.GetComponents(UriComponents.Fragment, UriFormat.SafeUnescaped);
			if (string.IsNullOrEmpty(components))
			{
				faceIndex = 0;
				fontSourceUri = fontUri;
				return;
			}
			if (!int.TryParse(components, NumberStyles.None, CultureInfo.InvariantCulture, out faceIndex))
			{
				throw new ArgumentException(SR.Get("FaceIndexMustBePositiveOrZero"), "fontUri");
			}
			fontSourceUri = new Uri(fontUri.GetComponents(UriComponents.Scheme | UriComponents.UserInfo | UriComponents.Host | UriComponents.Port | UriComponents.Path | UriComponents.Query, UriFormat.SafeUnescaped));
		}

		// Token: 0x06001E48 RID: 7752 RVA: 0x000E3E30 File Offset: 0x000E2430
		internal static Uri CombineUriWithFaceIndex(string fontUri, int faceIndex)
		{
			if (faceIndex == 0)
			{
				return new Uri(fontUri);
			}
			string components = new Uri(fontUri).GetComponents(UriComponents.AbsoluteUri, UriFormat.SafeUnescaped);
			string str = faceIndex.ToString(CultureInfo.InvariantCulture);
			return new Uri(components + "#" + str);
		}

		// Token: 0x06001E49 RID: 7753 RVA: 0x000E3E74 File Offset: 0x000E2474
		internal static bool IsSupportedFontExtension(string extension, out bool isComposite)
		{
			for (int i = 0; i < Util.SupportedExtensions.Length; i++)
			{
				string strB = Util.SupportedExtensions[i];
				if (string.Compare(extension, strB, StringComparison.OrdinalIgnoreCase) == 0)
				{
					isComposite = (i == 0);
					return true;
				}
			}
			isComposite = false;
			return false;
		}

		// Token: 0x06001E4A RID: 7754 RVA: 0x000E3EB1 File Offset: 0x000E24B1
		internal static bool IsCompositeFont(string extension)
		{
			return string.Compare(extension, Util.CompositeFontExtension, StringComparison.OrdinalIgnoreCase) == 0;
		}

		// Token: 0x06001E4B RID: 7755 RVA: 0x000E3EC4 File Offset: 0x000E24C4
		internal static bool IsEnumerableFontUriScheme(Uri fontLocation)
		{
			bool result = false;
			if (fontLocation.IsAbsoluteUri)
			{
				Uri uri;
				if (fontLocation.IsFile)
				{
					result = true;
				}
				else if (fontLocation.Scheme == PackUriHelper.UriSchemePack && Uri.TryCreate(fontLocation, "X", out uri))
				{
					result = BaseUriHelper.IsPackApplicationUri(uri);
				}
			}
			return result;
		}

		// Token: 0x06001E4C RID: 7756 RVA: 0x000E3F10 File Offset: 0x000E2510
		internal static bool IsAppSpecificUri(Uri fontLocation)
		{
			return !fontLocation.IsAbsoluteUri || !fontLocation.IsFile || fontLocation.IsUnc;
		}

		// Token: 0x06001E4D RID: 7757 RVA: 0x000E3F2A File Offset: 0x000E252A
		internal static string GetUriExtension(Uri uri)
		{
			return Path.GetExtension(uri.GetComponents(UriComponents.Path, UriFormat.Unescaped));
		}

		// Token: 0x06001E4E RID: 7758 RVA: 0x000E3F3A File Offset: 0x000E253A
		internal static string GetNormalizedFontFamilyReference(string friendlyName, int startIndex, int length)
		{
			if (friendlyName.IndexOf(',', startIndex, length) < 0)
			{
				return Util.NormalizeFontFamilyReference(friendlyName, startIndex, length);
			}
			return Util.NormalizeFontFamilyReference(friendlyName.Substring(startIndex, length).Replace(",,", ","));
		}

		// Token: 0x06001E4F RID: 7759 RVA: 0x000E3F6E File Offset: 0x000E256E
		private static string NormalizeFontFamilyReference(string fontFamilyReference)
		{
			return Util.NormalizeFontFamilyReference(fontFamilyReference, 0, fontFamilyReference.Length);
		}

		// Token: 0x06001E50 RID: 7760 RVA: 0x000E3F80 File Offset: 0x000E2580
		private static string NormalizeFontFamilyReference(string fontFamilyReference, int startIndex, int length)
		{
			if (length == 0)
			{
				return "#";
			}
			int num = fontFamilyReference.IndexOf('#', startIndex, length);
			if (num < 0)
			{
				return "#" + fontFamilyReference.Substring(startIndex, length).ToUpperInvariant();
			}
			if (num + 1 == startIndex + length)
			{
				return "#";
			}
			if (num == startIndex)
			{
				return fontFamilyReference.Substring(startIndex, length).ToUpperInvariant();
			}
			string str = fontFamilyReference.Substring(startIndex, num - startIndex);
			string text = fontFamilyReference.Substring(num, startIndex + length - num);
			return str + text.ToUpperInvariant();
		}

		// Token: 0x06001E51 RID: 7761 RVA: 0x000E4000 File Offset: 0x000E2600
		internal static string ConvertFamilyNameAndLocationToFontFamilyReference(string familyName, string location)
		{
			string text = familyName.Replace("%", "%25").Replace("#", "%23");
			if (!string.IsNullOrEmpty(location))
			{
				text = location + "#" + text;
			}
			return text;
		}

		// Token: 0x06001E52 RID: 7762 RVA: 0x000E4043 File Offset: 0x000E2643
		internal static string ConvertFontFamilyReferenceToFriendlyName(string fontFamilyReference)
		{
			return fontFamilyReference.Replace(",", ",,");
		}

		// Token: 0x06001E53 RID: 7763 RVA: 0x000E4058 File Offset: 0x000E2658
		internal static int CompareOrdinalIgnoreCase(string a, string b)
		{
			int length = a.Length;
			int length2 = b.Length;
			int num = Math.Min(length, length2);
			for (int i = 0; i < num; i++)
			{
				int num2 = Util.CompareOrdinalIgnoreCase(a[i], b[i]);
				if (num2 != 0)
				{
					return num2;
				}
			}
			return length - length2;
		}

		// Token: 0x06001E54 RID: 7764 RVA: 0x000E40A8 File Offset: 0x000E26A8
		private static int CompareOrdinalIgnoreCase(char a, char b)
		{
			int num = (int)char.ToUpperInvariant(a);
			char c = char.ToUpperInvariant(b);
			return num - (int)c;
		}

		// Token: 0x06001E55 RID: 7765 RVA: 0x000E40C4 File Offset: 0x000E26C4
		internal static void ThrowWin32Exception(int errorCode, string fileName)
		{
			switch (errorCode)
			{
			case 2:
				throw new FileNotFoundException(SR.Get("FileNotFoundExceptionWithFileName", new object[]
				{
					fileName
				}), fileName);
			case 3:
				throw new DirectoryNotFoundException(SR.Get("DirectoryNotFoundExceptionWithFileName", new object[]
				{
					fileName
				}));
			case 4:
				break;
			case 5:
				throw new UnauthorizedAccessException(SR.Get("UnauthorizedAccessExceptionWithFileName", new object[]
				{
					fileName
				}));
			default:
				if (errorCode == 206)
				{
					throw new PathTooLongException(SR.Get("PathTooLongExceptionWithFileName", new object[]
					{
						fileName
					}));
				}
				break;
			}
			throw new IOException(SR.Get("IOExceptionWithFileName", new object[]
			{
				fileName
			}), NativeMethods.MakeHRFromErrorCode(errorCode));
		}

		// Token: 0x06001E56 RID: 7766 RVA: 0x000E417C File Offset: 0x000E277C
		internal static Exception ConvertInPageException(FontSource fontSource, SEHException e)
		{
			string text;
			if (fontSource.IsFile)
			{
				text = fontSource.Uri.LocalPath;
			}
			else
			{
				text = fontSource.GetUriString();
			}
			return new IOException(SR.Get("IOExceptionWithFileName", new object[]
			{
				text
			}), e);
		}

		// Token: 0x04001490 RID: 5264
		internal const int nullOffset = -1;

		// Token: 0x04001491 RID: 5265
		private static readonly string[] SupportedExtensions = new string[]
		{
			".COMPOSITEFONT",
			".OTF",
			".TTC",
			".TTF",
			".TTE"
		};

		// Token: 0x04001492 RID: 5266
		private static readonly char[] InvalidFileNameChars = Path.GetInvalidFileNameChars();

		// Token: 0x04001493 RID: 5267
		internal const UriComponents UriWithoutFragment = UriComponents.Scheme | UriComponents.UserInfo | UriComponents.Host | UriComponents.Port | UriComponents.Path | UriComponents.Query;

		// Token: 0x04001494 RID: 5268
		private const string WinDir = "windir";

		// Token: 0x04001495 RID: 5269
		private const string EmptyFontFamilyReference = "#";

		// Token: 0x04001496 RID: 5270
		private const string EmptyCanonicalName = "";

		// Token: 0x04001497 RID: 5271
		private static object _dpiLock = new object();

		// Token: 0x04001498 RID: 5272
		private static int _dpi;

		// Token: 0x04001499 RID: 5273
		private static bool _dpiInitialized = false;

		// Token: 0x0400149A RID: 5274
		private static readonly string _windowsFontsLocalPath = (Environment.GetEnvironmentVariable("windir") + "\\Fonts\\").ToUpperInvariant();

		// Token: 0x0400149B RID: 5275
		private static readonly Uri _windowsFontsUriObject = new Uri(Util._windowsFontsLocalPath, UriKind.Absolute);

		// Token: 0x0400149C RID: 5276
		private static readonly string _windowsFontsUriString = Util._windowsFontsUriObject.GetComponents(UriComponents.AbsoluteUri, UriFormat.SafeUnescaped);
	}
}
