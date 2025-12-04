using System;
using System.Globalization;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Win32.SafeHandles;
using MS.Internal;
using MS.Internal.WindowsBase;
using MS.Utility;

namespace MS.Win32
{
	// Token: 0x02000006 RID: 6
	[FriendAccessAllowed]
	internal class NativeMethods
	{
		// Token: 0x06000009 RID: 9 RVA: 0x00022F7B File Offset: 0x0002157B
		public static bool Succeeded(int hr)
		{
			return hr >= 0;
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00022F84 File Offset: 0x00021584
		public static bool Failed(int hr)
		{
			return hr < 0;
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00022F8A File Offset: 0x0002158A
		public static int SignedHIWORD(int n)
		{
			return (int)((short)(n >> 16 & 65535));
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00022F97 File Offset: 0x00021597
		public static int SignedLOWORD(int n)
		{
			return (int)((short)(n & 65535));
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00022FA1 File Offset: 0x000215A1
		public static int MakeHRFromErrorCode(int errorCode)
		{
			return -2147024896 | errorCode;
		}

		// Token: 0x0600000E RID: 14
		[DllImport("gdi32.dll", CharSet = CharSet.Auto, ExactSpelling = true, SetLastError = true)]
		internal static extern IntPtr SetEnhMetaFileBits(uint cbBuffer, byte[] buffer);

		// Token: 0x0600000F RID: 15 RVA: 0x00022FAA File Offset: 0x000215AA
		public static int SignedHIWORD(IntPtr intPtr)
		{
			return NativeMethods.SignedHIWORD(NativeMethods.IntPtrToInt32(intPtr));
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00022FB7 File Offset: 0x000215B7
		public static int SignedLOWORD(IntPtr intPtr)
		{
			return NativeMethods.SignedLOWORD(NativeMethods.IntPtrToInt32(intPtr));
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00022FC4 File Offset: 0x000215C4
		public static int IntPtrToInt32(IntPtr intPtr)
		{
			return (int)intPtr.ToInt64();
		}

		// Token: 0x06000012 RID: 18
		[DllImport("gdi32.dll")]
		public static extern int EndDoc(NativeMethods.HDC hdc);

		// Token: 0x06000013 RID: 19
		[DllImport("gdi32.dll")]
		public unsafe static extern int ExtEscape(NativeMethods.HDC hdc, int nEscape, int cbInput, NativeMethods.PrinterEscape* lpvInData, int cbOutput, [Out] void* lpvOutData);

		// Token: 0x06000014 RID: 20
		[DllImport("gdi32.dll")]
		public static extern int StartDoc(NativeMethods.HDC hdc, ref NativeMethods.DocInfo docInfo);

		// Token: 0x06000015 RID: 21
		[DllImport("winspool.drv", BestFitMapping = false, ThrowOnUnmappableChar = true)]
		public unsafe static extern int OpenPrinterA(string printerName, IntPtr* phPrinter, void* pDefaults);

		// Token: 0x06000016 RID: 22
		[DllImport("winspool.drv")]
		public static extern int ClosePrinter(IntPtr hPrinter);

		// Token: 0x06000017 RID: 23
		[DllImport("gdi32.dll")]
		public static extern int EndPage(NativeMethods.HDC hdc);

		// Token: 0x06000018 RID: 24
		[DllImport("gdi32.dll")]
		public static extern int StartPage(NativeMethods.HDC hdc);

		// Token: 0x0400002F RID: 47
		public static IntPtr InvalidIntPtr = (IntPtr)(-1);

		// Token: 0x04000030 RID: 48
		public static IntPtr LPSTR_TEXTCALLBACK = (IntPtr)(-1);

		// Token: 0x04000031 RID: 49
		public static HandleRef NullHandleRef = new HandleRef(null, IntPtr.Zero);

		// Token: 0x04000032 RID: 50
		public const int ERROR = 0;

		// Token: 0x04000033 RID: 51
		public const int BITMAPINFO_MAX_COLORSIZE = 256;

		// Token: 0x04000034 RID: 52
		public const int PAGE_READWRITE = 4;

		// Token: 0x04000035 RID: 53
		public const int FILE_MAP_READ = 4;

		// Token: 0x04000036 RID: 54
		public const int APPCOMMAND_BROWSER_BACKWARD = 1;

		// Token: 0x04000037 RID: 55
		public const int APPCOMMAND_BROWSER_FORWARD = 2;

		// Token: 0x04000038 RID: 56
		public const int APPCOMMAND_BROWSER_REFRESH = 3;

		// Token: 0x04000039 RID: 57
		public const int APPCOMMAND_BROWSER_STOP = 4;

		// Token: 0x0400003A RID: 58
		public const int APPCOMMAND_BROWSER_SEARCH = 5;

		// Token: 0x0400003B RID: 59
		public const int APPCOMMAND_BROWSER_FAVORITES = 6;

		// Token: 0x0400003C RID: 60
		public const int APPCOMMAND_BROWSER_HOME = 7;

		// Token: 0x0400003D RID: 61
		public const int APPCOMMAND_VOLUME_MUTE = 8;

		// Token: 0x0400003E RID: 62
		public const int APPCOMMAND_VOLUME_DOWN = 9;

		// Token: 0x0400003F RID: 63
		public const int APPCOMMAND_VOLUME_UP = 10;

		// Token: 0x04000040 RID: 64
		public const int APPCOMMAND_MEDIA_NEXTTRACK = 11;

		// Token: 0x04000041 RID: 65
		public const int APPCOMMAND_MEDIA_PREVIOUSTRACK = 12;

		// Token: 0x04000042 RID: 66
		public const int APPCOMMAND_MEDIA_STOP = 13;

		// Token: 0x04000043 RID: 67
		public const int APPCOMMAND_MEDIA_PLAY_PAUSE = 14;

		// Token: 0x04000044 RID: 68
		public const int APPCOMMAND_LAUNCH_MAIL = 15;

		// Token: 0x04000045 RID: 69
		public const int APPCOMMAND_LAUNCH_MEDIA_SELECT = 16;

		// Token: 0x04000046 RID: 70
		public const int APPCOMMAND_LAUNCH_APP1 = 17;

		// Token: 0x04000047 RID: 71
		public const int APPCOMMAND_LAUNCH_APP2 = 18;

		// Token: 0x04000048 RID: 72
		public const int APPCOMMAND_BASS_DOWN = 19;

		// Token: 0x04000049 RID: 73
		public const int APPCOMMAND_BASS_BOOST = 20;

		// Token: 0x0400004A RID: 74
		public const int APPCOMMAND_BASS_UP = 21;

		// Token: 0x0400004B RID: 75
		public const int APPCOMMAND_TREBLE_DOWN = 22;

		// Token: 0x0400004C RID: 76
		public const int APPCOMMAND_TREBLE_UP = 23;

		// Token: 0x0400004D RID: 77
		public const int APPCOMMAND_MICROPHONE_VOLUME_MUTE = 24;

		// Token: 0x0400004E RID: 78
		public const int APPCOMMAND_MICROPHONE_VOLUME_DOWN = 25;

		// Token: 0x0400004F RID: 79
		public const int APPCOMMAND_MICROPHONE_VOLUME_UP = 26;

		// Token: 0x04000050 RID: 80
		public const int APPCOMMAND_HELP = 27;

		// Token: 0x04000051 RID: 81
		public const int APPCOMMAND_FIND = 28;

		// Token: 0x04000052 RID: 82
		public const int APPCOMMAND_NEW = 29;

		// Token: 0x04000053 RID: 83
		public const int APPCOMMAND_OPEN = 30;

		// Token: 0x04000054 RID: 84
		public const int APPCOMMAND_CLOSE = 31;

		// Token: 0x04000055 RID: 85
		public const int APPCOMMAND_SAVE = 32;

		// Token: 0x04000056 RID: 86
		public const int APPCOMMAND_PRINT = 33;

		// Token: 0x04000057 RID: 87
		public const int APPCOMMAND_UNDO = 34;

		// Token: 0x04000058 RID: 88
		public const int APPCOMMAND_REDO = 35;

		// Token: 0x04000059 RID: 89
		public const int APPCOMMAND_COPY = 36;

		// Token: 0x0400005A RID: 90
		public const int APPCOMMAND_CUT = 37;

		// Token: 0x0400005B RID: 91
		public const int APPCOMMAND_PASTE = 38;

		// Token: 0x0400005C RID: 92
		public const int APPCOMMAND_REPLY_TO_MAIL = 39;

		// Token: 0x0400005D RID: 93
		public const int APPCOMMAND_FORWARD_MAIL = 40;

		// Token: 0x0400005E RID: 94
		public const int APPCOMMAND_SEND_MAIL = 41;

		// Token: 0x0400005F RID: 95
		public const int APPCOMMAND_SPELL_CHECK = 42;

		// Token: 0x04000060 RID: 96
		public const int APPCOMMAND_DICTATE_OR_COMMAND_CONTROL_TOGGLE = 43;

		// Token: 0x04000061 RID: 97
		public const int APPCOMMAND_MIC_ON_OFF_TOGGLE = 44;

		// Token: 0x04000062 RID: 98
		public const int APPCOMMAND_CORRECTION_LIST = 45;

		// Token: 0x04000063 RID: 99
		public const int APPCOMMAND_MEDIA_PLAY = 46;

		// Token: 0x04000064 RID: 100
		public const int APPCOMMAND_MEDIA_PAUSE = 47;

		// Token: 0x04000065 RID: 101
		public const int APPCOMMAND_MEDIA_RECORD = 48;

		// Token: 0x04000066 RID: 102
		public const int APPCOMMAND_MEDIA_FAST_FORWARD = 49;

		// Token: 0x04000067 RID: 103
		public const int APPCOMMAND_MEDIA_REWIND = 50;

		// Token: 0x04000068 RID: 104
		public const int APPCOMMAND_MEDIA_CHANNEL_UP = 51;

		// Token: 0x04000069 RID: 105
		public const int APPCOMMAND_MEDIA_CHANNEL_DOWN = 52;

		// Token: 0x0400006A RID: 106
		public const int FAPPCOMMAND_MOUSE = 32768;

		// Token: 0x0400006B RID: 107
		public const int FAPPCOMMAND_KEY = 0;

		// Token: 0x0400006C RID: 108
		public const int FAPPCOMMAND_OEM = 4096;

		// Token: 0x0400006D RID: 109
		public const int FAPPCOMMAND_MASK = 61440;

		// Token: 0x0400006E RID: 110
		public const int BI_RGB = 0;

		// Token: 0x0400006F RID: 111
		public const int BITSPIXEL = 12;

		// Token: 0x04000070 RID: 112
		public const int cmb4 = 1139;

		// Token: 0x04000071 RID: 113
		public const int CS_DBLCLKS = 8;

		// Token: 0x04000072 RID: 114
		public const int CS_DROPSHADOW = 131072;

		// Token: 0x04000073 RID: 115
		public const int CS_SAVEBITS = 2048;

		// Token: 0x04000074 RID: 116
		public const int CF_TEXT = 1;

		// Token: 0x04000075 RID: 117
		public const int CF_BITMAP = 2;

		// Token: 0x04000076 RID: 118
		public const int CF_METAFILEPICT = 3;

		// Token: 0x04000077 RID: 119
		public const int CF_SYLK = 4;

		// Token: 0x04000078 RID: 120
		public const int CF_DIF = 5;

		// Token: 0x04000079 RID: 121
		public const int CF_TIFF = 6;

		// Token: 0x0400007A RID: 122
		public const int CF_OEMTEXT = 7;

		// Token: 0x0400007B RID: 123
		public const int CF_DIB = 8;

		// Token: 0x0400007C RID: 124
		public const int CF_PALETTE = 9;

		// Token: 0x0400007D RID: 125
		public const int CF_PENDATA = 10;

		// Token: 0x0400007E RID: 126
		public const int CF_RIFF = 11;

		// Token: 0x0400007F RID: 127
		public const int CF_WAVE = 12;

		// Token: 0x04000080 RID: 128
		public const int CF_UNICODETEXT = 13;

		// Token: 0x04000081 RID: 129
		public const int CF_ENHMETAFILE = 14;

		// Token: 0x04000082 RID: 130
		public const int CF_HDROP = 15;

		// Token: 0x04000083 RID: 131
		public const int CF_LOCALE = 16;

		// Token: 0x04000084 RID: 132
		public const int CLSCTX_INPROC_SERVER = 1;

		// Token: 0x04000085 RID: 133
		public const int CLSCTX_LOCAL_SERVER = 4;

		// Token: 0x04000086 RID: 134
		public const int CW_USEDEFAULT = -2147483648;

		// Token: 0x04000087 RID: 135
		public const int CWP_SKIPINVISIBLE = 1;

		// Token: 0x04000088 RID: 136
		public const int COLOR_WINDOW = 5;

		// Token: 0x04000089 RID: 137
		public const int CB_ERR = -1;

		// Token: 0x0400008A RID: 138
		public const int CBN_SELCHANGE = 1;

		// Token: 0x0400008B RID: 139
		public const int CBN_DBLCLK = 2;

		// Token: 0x0400008C RID: 140
		public const int CBN_EDITCHANGE = 5;

		// Token: 0x0400008D RID: 141
		public const int CBN_EDITUPDATE = 6;

		// Token: 0x0400008E RID: 142
		public const int CBN_DROPDOWN = 7;

		// Token: 0x0400008F RID: 143
		public const int CBN_CLOSEUP = 8;

		// Token: 0x04000090 RID: 144
		public const int CBN_SELENDOK = 9;

		// Token: 0x04000091 RID: 145
		public const int CBS_SIMPLE = 1;

		// Token: 0x04000092 RID: 146
		public const int CBS_DROPDOWN = 2;

		// Token: 0x04000093 RID: 147
		public const int CBS_DROPDOWNLIST = 3;

		// Token: 0x04000094 RID: 148
		public const int CBS_OWNERDRAWFIXED = 16;

		// Token: 0x04000095 RID: 149
		public const int CBS_OWNERDRAWVARIABLE = 32;

		// Token: 0x04000096 RID: 150
		public const int CBS_AUTOHSCROLL = 64;

		// Token: 0x04000097 RID: 151
		public const int CBS_HASSTRINGS = 512;

		// Token: 0x04000098 RID: 152
		public const int CBS_NOINTEGRALHEIGHT = 1024;

		// Token: 0x04000099 RID: 153
		public const int CB_GETEDITSEL = 320;

		// Token: 0x0400009A RID: 154
		public const int CB_LIMITTEXT = 321;

		// Token: 0x0400009B RID: 155
		public const int CB_SETEDITSEL = 322;

		// Token: 0x0400009C RID: 156
		public const int CB_ADDSTRING = 323;

		// Token: 0x0400009D RID: 157
		public const int CB_DELETESTRING = 324;

		// Token: 0x0400009E RID: 158
		public const int CB_GETCURSEL = 327;

		// Token: 0x0400009F RID: 159
		public const int CB_GETLBTEXT = 328;

		// Token: 0x040000A0 RID: 160
		public const int CB_GETLBTEXTLEN = 329;

		// Token: 0x040000A1 RID: 161
		public const int CB_INSERTSTRING = 330;

		// Token: 0x040000A2 RID: 162
		public const int CB_RESETCONTENT = 331;

		// Token: 0x040000A3 RID: 163
		public const int CB_FINDSTRING = 332;

		// Token: 0x040000A4 RID: 164
		public const int CB_SETCURSEL = 334;

		// Token: 0x040000A5 RID: 165
		public const int CB_SHOWDROPDOWN = 335;

		// Token: 0x040000A6 RID: 166
		public const int CB_GETITEMDATA = 336;

		// Token: 0x040000A7 RID: 167
		public const int CB_SETITEMHEIGHT = 339;

		// Token: 0x040000A8 RID: 168
		public const int CB_GETITEMHEIGHT = 340;

		// Token: 0x040000A9 RID: 169
		public const int CB_GETDROPPEDSTATE = 343;

		// Token: 0x040000AA RID: 170
		public const int CB_FINDSTRINGEXACT = 344;

		// Token: 0x040000AB RID: 171
		public const int CB_SETDROPPEDWIDTH = 352;

		// Token: 0x040000AC RID: 172
		public const int CDRF_DODEFAULT = 0;

		// Token: 0x040000AD RID: 173
		public const int CDRF_NEWFONT = 2;

		// Token: 0x040000AE RID: 174
		public const int CDRF_SKIPDEFAULT = 4;

		// Token: 0x040000AF RID: 175
		public const int CDRF_NOTIFYPOSTPAINT = 16;

		// Token: 0x040000B0 RID: 176
		public const int CDRF_NOTIFYITEMDRAW = 32;

		// Token: 0x040000B1 RID: 177
		public const int CDRF_NOTIFYSUBITEMDRAW = 32;

		// Token: 0x040000B2 RID: 178
		public const int CDDS_PREPAINT = 1;

		// Token: 0x040000B3 RID: 179
		public const int CDDS_POSTPAINT = 2;

		// Token: 0x040000B4 RID: 180
		public const int CDDS_ITEM = 65536;

		// Token: 0x040000B5 RID: 181
		public const int CDDS_SUBITEM = 131072;

		// Token: 0x040000B6 RID: 182
		public const int CDDS_ITEMPREPAINT = 65537;

		// Token: 0x040000B7 RID: 183
		public const int CDDS_ITEMPOSTPAINT = 65538;

		// Token: 0x040000B8 RID: 184
		public const int CDIS_SELECTED = 1;

		// Token: 0x040000B9 RID: 185
		public const int CDIS_GRAYED = 2;

		// Token: 0x040000BA RID: 186
		public const int CDIS_DISABLED = 4;

		// Token: 0x040000BB RID: 187
		public const int CDIS_CHECKED = 8;

		// Token: 0x040000BC RID: 188
		public const int CDIS_FOCUS = 16;

		// Token: 0x040000BD RID: 189
		public const int CDIS_DEFAULT = 32;

		// Token: 0x040000BE RID: 190
		public const int CDIS_HOT = 64;

		// Token: 0x040000BF RID: 191
		public const int CDIS_MARKED = 128;

		// Token: 0x040000C0 RID: 192
		public const int CDIS_INDETERMINATE = 256;

		// Token: 0x040000C1 RID: 193
		public const int CDIS_SHOWKEYBOARDCUES = 512;

		// Token: 0x040000C2 RID: 194
		public const int CLR_NONE = -1;

		// Token: 0x040000C3 RID: 195
		public const int CLR_DEFAULT = -16777216;

		// Token: 0x040000C4 RID: 196
		public const int CCM_SETVERSION = 8199;

		// Token: 0x040000C5 RID: 197
		public const int CCM_GETVERSION = 8200;

		// Token: 0x040000C6 RID: 198
		public const int CCS_NORESIZE = 4;

		// Token: 0x040000C7 RID: 199
		public const int CCS_NOPARENTALIGN = 8;

		// Token: 0x040000C8 RID: 200
		public const int CCS_NODIVIDER = 64;

		// Token: 0x040000C9 RID: 201
		public const int CBEM_INSERTITEMA = 1025;

		// Token: 0x040000CA RID: 202
		public const int CBEM_GETITEMA = 1028;

		// Token: 0x040000CB RID: 203
		public const int CBEM_SETITEMA = 1029;

		// Token: 0x040000CC RID: 204
		public const int CBEM_INSERTITEMW = 1035;

		// Token: 0x040000CD RID: 205
		public const int CBEM_SETITEMW = 1036;

		// Token: 0x040000CE RID: 206
		public const int CBEM_GETITEMW = 1037;

		// Token: 0x040000CF RID: 207
		public const int CBEN_ENDEDITA = -805;

		// Token: 0x040000D0 RID: 208
		public const int CBEN_ENDEDITW = -806;

		// Token: 0x040000D1 RID: 209
		public const int CONNECT_E_NOCONNECTION = -2147220992;

		// Token: 0x040000D2 RID: 210
		public const int CONNECT_E_CANNOTCONNECT = -2147220990;

		// Token: 0x040000D3 RID: 211
		public const int CTRLINFO_EATS_RETURN = 1;

		// Token: 0x040000D4 RID: 212
		public const int CTRLINFO_EATS_ESCAPE = 2;

		// Token: 0x040000D5 RID: 213
		public const int CSIDL_DESKTOP = 0;

		// Token: 0x040000D6 RID: 214
		public const int CSIDL_INTERNET = 1;

		// Token: 0x040000D7 RID: 215
		public const int CSIDL_PROGRAMS = 2;

		// Token: 0x040000D8 RID: 216
		public const int CSIDL_PERSONAL = 5;

		// Token: 0x040000D9 RID: 217
		public const int CSIDL_FAVORITES = 6;

		// Token: 0x040000DA RID: 218
		public const int CSIDL_STARTUP = 7;

		// Token: 0x040000DB RID: 219
		public const int CSIDL_RECENT = 8;

		// Token: 0x040000DC RID: 220
		public const int CSIDL_SENDTO = 9;

		// Token: 0x040000DD RID: 221
		public const int CSIDL_STARTMENU = 11;

		// Token: 0x040000DE RID: 222
		public const int CSIDL_DESKTOPDIRECTORY = 16;

		// Token: 0x040000DF RID: 223
		public const int CSIDL_TEMPLATES = 21;

		// Token: 0x040000E0 RID: 224
		public const int CSIDL_APPDATA = 26;

		// Token: 0x040000E1 RID: 225
		public const int CSIDL_LOCAL_APPDATA = 28;

		// Token: 0x040000E2 RID: 226
		public const int CSIDL_INTERNET_CACHE = 32;

		// Token: 0x040000E3 RID: 227
		public const int CSIDL_COOKIES = 33;

		// Token: 0x040000E4 RID: 228
		public const int CSIDL_HISTORY = 34;

		// Token: 0x040000E5 RID: 229
		public const int CSIDL_COMMON_APPDATA = 35;

		// Token: 0x040000E6 RID: 230
		public const int CSIDL_SYSTEM = 37;

		// Token: 0x040000E7 RID: 231
		public const int CSIDL_PROGRAM_FILES = 38;

		// Token: 0x040000E8 RID: 232
		public const int CSIDL_PROGRAM_FILES_COMMON = 43;

		// Token: 0x040000E9 RID: 233
		public const int DUPLICATE = 6;

		// Token: 0x040000EA RID: 234
		public const int DISPID_VALUE = 0;

		// Token: 0x040000EB RID: 235
		public const int DISPID_UNKNOWN = -1;

		// Token: 0x040000EC RID: 236
		public const int DISPID_PROPERTYPUT = -3;

		// Token: 0x040000ED RID: 237
		public const int DISPATCH_METHOD = 1;

		// Token: 0x040000EE RID: 238
		public const int DISPATCH_PROPERTYGET = 2;

		// Token: 0x040000EF RID: 239
		public const int DISPATCH_PROPERTYPUT = 4;

		// Token: 0x040000F0 RID: 240
		public const int DISPATCH_PROPERTYPUTREF = 8;

		// Token: 0x040000F1 RID: 241
		public const int DV_E_DVASPECT = -2147221397;

		// Token: 0x040000F2 RID: 242
		public const int DEFAULT_GUI_FONT = 17;

		// Token: 0x040000F3 RID: 243
		public const int DIB_RGB_COLORS = 0;

		// Token: 0x040000F4 RID: 244
		public const int DRAGDROP_E_NOTREGISTERED = -2147221248;

		// Token: 0x040000F5 RID: 245
		public const int DRAGDROP_E_ALREADYREGISTERED = -2147221247;

		// Token: 0x040000F6 RID: 246
		public const int DUPLICATE_SAME_ACCESS = 2;

		// Token: 0x040000F7 RID: 247
		public const int DFC_CAPTION = 1;

		// Token: 0x040000F8 RID: 248
		public const int DFC_MENU = 2;

		// Token: 0x040000F9 RID: 249
		public const int DFC_SCROLL = 3;

		// Token: 0x040000FA RID: 250
		public const int DFC_BUTTON = 4;

		// Token: 0x040000FB RID: 251
		public const int DFCS_CAPTIONCLOSE = 0;

		// Token: 0x040000FC RID: 252
		public const int DFCS_CAPTIONMIN = 1;

		// Token: 0x040000FD RID: 253
		public const int DFCS_CAPTIONMAX = 2;

		// Token: 0x040000FE RID: 254
		public const int DFCS_CAPTIONRESTORE = 3;

		// Token: 0x040000FF RID: 255
		public const int DFCS_CAPTIONHELP = 4;

		// Token: 0x04000100 RID: 256
		public const int DFCS_MENUARROW = 0;

		// Token: 0x04000101 RID: 257
		public const int DFCS_MENUCHECK = 1;

		// Token: 0x04000102 RID: 258
		public const int DFCS_MENUBULLET = 2;

		// Token: 0x04000103 RID: 259
		public const int DFCS_SCROLLUP = 0;

		// Token: 0x04000104 RID: 260
		public const int DFCS_SCROLLDOWN = 1;

		// Token: 0x04000105 RID: 261
		public const int DFCS_SCROLLLEFT = 2;

		// Token: 0x04000106 RID: 262
		public const int DFCS_SCROLLRIGHT = 3;

		// Token: 0x04000107 RID: 263
		public const int DFCS_SCROLLCOMBOBOX = 5;

		// Token: 0x04000108 RID: 264
		public const int DFCS_BUTTONCHECK = 0;

		// Token: 0x04000109 RID: 265
		public const int DFCS_BUTTONRADIO = 4;

		// Token: 0x0400010A RID: 266
		public const int DFCS_BUTTON3STATE = 8;

		// Token: 0x0400010B RID: 267
		public const int DFCS_BUTTONPUSH = 16;

		// Token: 0x0400010C RID: 268
		public const int DFCS_INACTIVE = 256;

		// Token: 0x0400010D RID: 269
		public const int DFCS_PUSHED = 512;

		// Token: 0x0400010E RID: 270
		public const int DFCS_CHECKED = 1024;

		// Token: 0x0400010F RID: 271
		public const int DFCS_FLAT = 16384;

		// Token: 0x04000110 RID: 272
		public const int DT_LEFT = 0;

		// Token: 0x04000111 RID: 273
		public const int DT_RIGHT = 2;

		// Token: 0x04000112 RID: 274
		public const int DT_VCENTER = 4;

		// Token: 0x04000113 RID: 275
		public const int DT_SINGLELINE = 32;

		// Token: 0x04000114 RID: 276
		public const int DT_NOCLIP = 256;

		// Token: 0x04000115 RID: 277
		public const int DT_CALCRECT = 1024;

		// Token: 0x04000116 RID: 278
		public const int DT_NOPREFIX = 2048;

		// Token: 0x04000117 RID: 279
		public const int DT_EDITCONTROL = 8192;

		// Token: 0x04000118 RID: 280
		public const int DT_EXPANDTABS = 64;

		// Token: 0x04000119 RID: 281
		public const int DT_END_ELLIPSIS = 32768;

		// Token: 0x0400011A RID: 282
		public const int DT_RTLREADING = 131072;

		// Token: 0x0400011B RID: 283
		public const int DT_WORDBREAK = 16;

		// Token: 0x0400011C RID: 284
		public const int DCX_WINDOW = 1;

		// Token: 0x0400011D RID: 285
		public const int DCX_CACHE = 2;

		// Token: 0x0400011E RID: 286
		public const int DCX_LOCKWINDOWUPDATE = 1024;

		// Token: 0x0400011F RID: 287
		public const int DI_NORMAL = 3;

		// Token: 0x04000120 RID: 288
		public const int DLGC_WANTARROWS = 1;

		// Token: 0x04000121 RID: 289
		public const int DLGC_WANTTAB = 2;

		// Token: 0x04000122 RID: 290
		public const int DLGC_WANTALLKEYS = 4;

		// Token: 0x04000123 RID: 291
		public const int DLGC_WANTCHARS = 128;

		// Token: 0x04000124 RID: 292
		public const int DTM_GETSYSTEMTIME = 4097;

		// Token: 0x04000125 RID: 293
		public const int DTM_SETSYSTEMTIME = 4098;

		// Token: 0x04000126 RID: 294
		public const int DTM_SETRANGE = 4100;

		// Token: 0x04000127 RID: 295
		public const int DTM_SETFORMATA = 4101;

		// Token: 0x04000128 RID: 296
		public const int DTM_SETFORMATW = 4146;

		// Token: 0x04000129 RID: 297
		public const int DTM_SETMCCOLOR = 4102;

		// Token: 0x0400012A RID: 298
		public const int DTM_SETMCFONT = 4105;

		// Token: 0x0400012B RID: 299
		public const int DTS_UPDOWN = 1;

		// Token: 0x0400012C RID: 300
		public const int DTS_SHOWNONE = 2;

		// Token: 0x0400012D RID: 301
		public const int DTS_LONGDATEFORMAT = 4;

		// Token: 0x0400012E RID: 302
		public const int DTS_TIMEFORMAT = 9;

		// Token: 0x0400012F RID: 303
		public const int DTS_RIGHTALIGN = 32;

		// Token: 0x04000130 RID: 304
		public const int DTN_DATETIMECHANGE = -759;

		// Token: 0x04000131 RID: 305
		public const int DTN_USERSTRINGA = -758;

		// Token: 0x04000132 RID: 306
		public const int DTN_USERSTRINGW = -745;

		// Token: 0x04000133 RID: 307
		public const int DTN_WMKEYDOWNA = -757;

		// Token: 0x04000134 RID: 308
		public const int DTN_WMKEYDOWNW = -744;

		// Token: 0x04000135 RID: 309
		public const int DTN_FORMATA = -756;

		// Token: 0x04000136 RID: 310
		public const int DTN_FORMATW = -743;

		// Token: 0x04000137 RID: 311
		public const int DTN_FORMATQUERYA = -755;

		// Token: 0x04000138 RID: 312
		public const int DTN_FORMATQUERYW = -742;

		// Token: 0x04000139 RID: 313
		public const int DTN_DROPDOWN = -754;

		// Token: 0x0400013A RID: 314
		public const int DTN_CLOSEUP = -753;

		// Token: 0x0400013B RID: 315
		public const int DVASPECT_CONTENT = 1;

		// Token: 0x0400013C RID: 316
		public const int DVASPECT_TRANSPARENT = 32;

		// Token: 0x0400013D RID: 317
		public const int DVASPECT_OPAQUE = 16;

		// Token: 0x0400013E RID: 318
		public const int E_NOTIMPL = -2147467263;

		// Token: 0x0400013F RID: 319
		public const int E_OUTOFMEMORY = -2147024882;

		// Token: 0x04000140 RID: 320
		public const int E_INVALIDARG = -2147024809;

		// Token: 0x04000141 RID: 321
		public const int E_NOINTERFACE = -2147467262;

		// Token: 0x04000142 RID: 322
		public const int E_FAIL = -2147467259;

		// Token: 0x04000143 RID: 323
		public const int E_ABORT = -2147467260;

		// Token: 0x04000144 RID: 324
		public const int E_ACCESSDENIED = -2147024891;

		// Token: 0x04000145 RID: 325
		public const int E_UNEXPECTED = -2147418113;

		// Token: 0x04000146 RID: 326
		public const int INET_E_DEFAULT_ACTION = -2146697199;

		// Token: 0x04000147 RID: 327
		public const int ETO_OPAQUE = 2;

		// Token: 0x04000148 RID: 328
		public const int ETO_CLIPPED = 4;

		// Token: 0x04000149 RID: 329
		public const int EMR_POLYTEXTOUTA = 96;

		// Token: 0x0400014A RID: 330
		public const int EMR_POLYTEXTOUTW = 97;

		// Token: 0x0400014B RID: 331
		public const int EDGE_RAISED = 5;

		// Token: 0x0400014C RID: 332
		public const int EDGE_SUNKEN = 10;

		// Token: 0x0400014D RID: 333
		public const int EDGE_ETCHED = 6;

		// Token: 0x0400014E RID: 334
		public const int EDGE_BUMP = 9;

		// Token: 0x0400014F RID: 335
		public const int ES_LEFT = 0;

		// Token: 0x04000150 RID: 336
		public const int ES_CENTER = 1;

		// Token: 0x04000151 RID: 337
		public const int ES_RIGHT = 2;

		// Token: 0x04000152 RID: 338
		public const int ES_MULTILINE = 4;

		// Token: 0x04000153 RID: 339
		public const int ES_UPPERCASE = 8;

		// Token: 0x04000154 RID: 340
		public const int ES_LOWERCASE = 16;

		// Token: 0x04000155 RID: 341
		public const int ES_AUTOVSCROLL = 64;

		// Token: 0x04000156 RID: 342
		public const int ES_AUTOHSCROLL = 128;

		// Token: 0x04000157 RID: 343
		public const int ES_NOHIDESEL = 256;

		// Token: 0x04000158 RID: 344
		public const int ES_READONLY = 2048;

		// Token: 0x04000159 RID: 345
		public const int ES_PASSWORD = 32;

		// Token: 0x0400015A RID: 346
		public const int EN_CHANGE = 768;

		// Token: 0x0400015B RID: 347
		public const int EN_UPDATE = 1024;

		// Token: 0x0400015C RID: 348
		public const int EN_HSCROLL = 1537;

		// Token: 0x0400015D RID: 349
		public const int EN_VSCROLL = 1538;

		// Token: 0x0400015E RID: 350
		public const int EN_ALIGN_LTR_EC = 1792;

		// Token: 0x0400015F RID: 351
		public const int EN_ALIGN_RTL_EC = 1793;

		// Token: 0x04000160 RID: 352
		public const int EC_LEFTMARGIN = 1;

		// Token: 0x04000161 RID: 353
		public const int EC_RIGHTMARGIN = 2;

		// Token: 0x04000162 RID: 354
		public const int EM_GETSEL = 176;

		// Token: 0x04000163 RID: 355
		public const int EM_SETSEL = 177;

		// Token: 0x04000164 RID: 356
		public const int EM_SCROLL = 181;

		// Token: 0x04000165 RID: 357
		public const int EM_SCROLLCARET = 183;

		// Token: 0x04000166 RID: 358
		public const int EM_GETMODIFY = 184;

		// Token: 0x04000167 RID: 359
		public const int EM_SETMODIFY = 185;

		// Token: 0x04000168 RID: 360
		public const int EM_GETLINECOUNT = 186;

		// Token: 0x04000169 RID: 361
		public const int EM_REPLACESEL = 194;

		// Token: 0x0400016A RID: 362
		public const int EM_GETLINE = 196;

		// Token: 0x0400016B RID: 363
		public const int EM_LIMITTEXT = 197;

		// Token: 0x0400016C RID: 364
		public const int EM_CANUNDO = 198;

		// Token: 0x0400016D RID: 365
		public const int EM_UNDO = 199;

		// Token: 0x0400016E RID: 366
		public const int EM_SETPASSWORDCHAR = 204;

		// Token: 0x0400016F RID: 367
		public const int EM_GETPASSWORDCHAR = 210;

		// Token: 0x04000170 RID: 368
		public const int EM_EMPTYUNDOBUFFER = 205;

		// Token: 0x04000171 RID: 369
		public const int EM_SETREADONLY = 207;

		// Token: 0x04000172 RID: 370
		public const int EM_SETMARGINS = 211;

		// Token: 0x04000173 RID: 371
		public const int EM_POSFROMCHAR = 214;

		// Token: 0x04000174 RID: 372
		public const int EM_CHARFROMPOS = 215;

		// Token: 0x04000175 RID: 373
		public const int EM_LINEFROMCHAR = 201;

		// Token: 0x04000176 RID: 374
		public const int EM_LINEINDEX = 187;

		// Token: 0x04000177 RID: 375
		public const int FNERR_SUBCLASSFAILURE = 12289;

		// Token: 0x04000178 RID: 376
		public const int FNERR_INVALIDFILENAME = 12290;

		// Token: 0x04000179 RID: 377
		public const int FNERR_BUFFERTOOSMALL = 12291;

		// Token: 0x0400017A RID: 378
		public const int GMEM_MOVEABLE = 2;

		// Token: 0x0400017B RID: 379
		public const int GMEM_ZEROINIT = 64;

		// Token: 0x0400017C RID: 380
		public const int GMEM_DDESHARE = 8192;

		// Token: 0x0400017D RID: 381
		public const int GCL_WNDPROC = -24;

		// Token: 0x0400017E RID: 382
		public const int GWL_WNDPROC = -4;

		// Token: 0x0400017F RID: 383
		public const int GWL_HWNDPARENT = -8;

		// Token: 0x04000180 RID: 384
		public const int GWL_STYLE = -16;

		// Token: 0x04000181 RID: 385
		public const int GWL_EXSTYLE = -20;

		// Token: 0x04000182 RID: 386
		public const int GWL_ID = -12;

		// Token: 0x04000183 RID: 387
		public const int GW_HWNDFIRST = 0;

		// Token: 0x04000184 RID: 388
		public const int GW_HWNDLAST = 1;

		// Token: 0x04000185 RID: 389
		public const int GW_HWNDNEXT = 2;

		// Token: 0x04000186 RID: 390
		public const int GW_HWNDPREV = 3;

		// Token: 0x04000187 RID: 391
		public const int GW_OWNER = 4;

		// Token: 0x04000188 RID: 392
		public const int GW_CHILD = 5;

		// Token: 0x04000189 RID: 393
		public const int GMR_VISIBLE = 0;

		// Token: 0x0400018A RID: 394
		public const int GMR_DAYSTATE = 1;

		// Token: 0x0400018B RID: 395
		public const int GDI_ERROR = -1;

		// Token: 0x0400018C RID: 396
		public const int GDTR_MIN = 1;

		// Token: 0x0400018D RID: 397
		public const int GDTR_MAX = 2;

		// Token: 0x0400018E RID: 398
		public const int GDT_VALID = 0;

		// Token: 0x0400018F RID: 399
		public const int GDT_NONE = 1;

		// Token: 0x04000190 RID: 400
		public const int GA_PARENT = 1;

		// Token: 0x04000191 RID: 401
		public const int GA_ROOT = 2;

		// Token: 0x04000192 RID: 402
		public const int GCS_COMPREADSTR = 1;

		// Token: 0x04000193 RID: 403
		public const int GCS_COMPREADATTR = 2;

		// Token: 0x04000194 RID: 404
		public const int GCS_COMPREADCLAUSE = 4;

		// Token: 0x04000195 RID: 405
		public const int GCS_COMPSTR = 8;

		// Token: 0x04000196 RID: 406
		public const int GCS_COMPATTR = 16;

		// Token: 0x04000197 RID: 407
		public const int GCS_COMPCLAUSE = 32;

		// Token: 0x04000198 RID: 408
		public const int GCS_CURSORPOS = 128;

		// Token: 0x04000199 RID: 409
		public const int GCS_DELTASTART = 256;

		// Token: 0x0400019A RID: 410
		public const int GCS_RESULTREADSTR = 512;

		// Token: 0x0400019B RID: 411
		public const int GCS_RESULTREADCLAUSE = 1024;

		// Token: 0x0400019C RID: 412
		public const int GCS_RESULTSTR = 2048;

		// Token: 0x0400019D RID: 413
		public const int GCS_RESULTCLAUSE = 4096;

		// Token: 0x0400019E RID: 414
		public const int ATTR_INPUT = 0;

		// Token: 0x0400019F RID: 415
		public const int ATTR_TARGET_CONVERTED = 1;

		// Token: 0x040001A0 RID: 416
		public const int ATTR_CONVERTED = 2;

		// Token: 0x040001A1 RID: 417
		public const int ATTR_TARGET_NOTCONVERTED = 3;

		// Token: 0x040001A2 RID: 418
		public const int ATTR_INPUT_ERROR = 4;

		// Token: 0x040001A3 RID: 419
		public const int ATTR_FIXEDCONVERTED = 5;

		// Token: 0x040001A4 RID: 420
		public const int NI_COMPOSITIONSTR = 21;

		// Token: 0x040001A5 RID: 421
		public const int IMN_CLOSESTATUSWINDOW = 1;

		// Token: 0x040001A6 RID: 422
		public const int IMN_OPENSTATUSWINDOW = 2;

		// Token: 0x040001A7 RID: 423
		public const int IMN_CHANGECANDIDATE = 3;

		// Token: 0x040001A8 RID: 424
		public const int IMN_CLOSECANDIDATE = 4;

		// Token: 0x040001A9 RID: 425
		public const int IMN_OPENCANDIDATE = 5;

		// Token: 0x040001AA RID: 426
		public const int IMN_SETCONVERSIONMODE = 6;

		// Token: 0x040001AB RID: 427
		public const int IMN_SETSENTENCEMODE = 7;

		// Token: 0x040001AC RID: 428
		public const int IMN_SETOPENSTATUS = 8;

		// Token: 0x040001AD RID: 429
		public const int IMN_SETCANDIDATEPOS = 9;

		// Token: 0x040001AE RID: 430
		public const int IMN_SETCOMPOSITIONFONT = 10;

		// Token: 0x040001AF RID: 431
		public const int IMN_SETCOMPOSITIONWINDOW = 11;

		// Token: 0x040001B0 RID: 432
		public const int IMN_SETSTATUSWINDOWPOS = 12;

		// Token: 0x040001B1 RID: 433
		public const int IMN_GUIDELINE = 13;

		// Token: 0x040001B2 RID: 434
		public const int IMN_PRIVATE = 14;

		// Token: 0x040001B3 RID: 435
		public const int CPS_COMPLETE = 1;

		// Token: 0x040001B4 RID: 436
		public const int CPS_CANCEL = 4;

		// Token: 0x040001B5 RID: 437
		public const int CFS_DEFAULT = 0;

		// Token: 0x040001B6 RID: 438
		public const int CFS_RECT = 1;

		// Token: 0x040001B7 RID: 439
		public const int CFS_POINT = 2;

		// Token: 0x040001B8 RID: 440
		public const int CFS_FORCE_POSITION = 32;

		// Token: 0x040001B9 RID: 441
		public const int CFS_CANDIDATEPOS = 64;

		// Token: 0x040001BA RID: 442
		public const int CFS_EXCLUDE = 128;

		// Token: 0x040001BB RID: 443
		public const int IME_CMODE_ALPHANUMERIC = 0;

		// Token: 0x040001BC RID: 444
		public const int IME_CMODE_NATIVE = 1;

		// Token: 0x040001BD RID: 445
		public const int IME_CMODE_CHINESE = 1;

		// Token: 0x040001BE RID: 446
		public const int IME_CMODE_HANGEUL = 1;

		// Token: 0x040001BF RID: 447
		public const int IME_CMODE_HANGUL = 1;

		// Token: 0x040001C0 RID: 448
		public const int IME_CMODE_JAPANESE = 1;

		// Token: 0x040001C1 RID: 449
		public const int IME_CMODE_KATAKANA = 2;

		// Token: 0x040001C2 RID: 450
		public const int IME_CMODE_LANGUAGE = 3;

		// Token: 0x040001C3 RID: 451
		public const int IME_CMODE_FULLSHAPE = 8;

		// Token: 0x040001C4 RID: 452
		public const int IME_CMODE_ROMAN = 16;

		// Token: 0x040001C5 RID: 453
		public const int IME_CMODE_CHARCODE = 32;

		// Token: 0x040001C6 RID: 454
		public const int IME_CMODE_HANJACONVERT = 64;

		// Token: 0x040001C7 RID: 455
		public const int IME_CMODE_SOFTKBD = 128;

		// Token: 0x040001C8 RID: 456
		public const int IME_CMODE_NOCONVERSION = 256;

		// Token: 0x040001C9 RID: 457
		public const int IME_CMODE_EUDC = 512;

		// Token: 0x040001CA RID: 458
		public const int IME_CMODE_SYMBOL = 1024;

		// Token: 0x040001CB RID: 459
		public const int IME_CMODE_FIXED = 2048;

		// Token: 0x040001CC RID: 460
		public const int IME_CMODE_RESERVED = -268435456;

		// Token: 0x040001CD RID: 461
		public const int IME_SMODE_NONE = 0;

		// Token: 0x040001CE RID: 462
		public const int IME_SMODE_PLAURALCLAUSE = 1;

		// Token: 0x040001CF RID: 463
		public const int IME_SMODE_SINGLECONVERT = 2;

		// Token: 0x040001D0 RID: 464
		public const int IME_SMODE_AUTOMATIC = 4;

		// Token: 0x040001D1 RID: 465
		public const int IME_SMODE_PHRASEPREDICT = 8;

		// Token: 0x040001D2 RID: 466
		public const int IME_SMODE_CONVERSATION = 16;

		// Token: 0x040001D3 RID: 467
		public const int IME_SMODE_RESERVED = 61440;

		// Token: 0x040001D4 RID: 468
		public const int IME_CAND_UNKNOWN = 0;

		// Token: 0x040001D5 RID: 469
		public const int IME_CAND_READ = 1;

		// Token: 0x040001D6 RID: 470
		public const int IME_CAND_CODE = 2;

		// Token: 0x040001D7 RID: 471
		public const int IME_CAND_MEANING = 3;

		// Token: 0x040001D8 RID: 472
		public const int IME_CAND_RADICAL = 4;

		// Token: 0x040001D9 RID: 473
		public const int IME_CAND_STROKE = 5;

		// Token: 0x040001DA RID: 474
		public const int IMR_COMPOSITIONWINDOW = 1;

		// Token: 0x040001DB RID: 475
		public const int IMR_CANDIDATEWINDOW = 2;

		// Token: 0x040001DC RID: 476
		public const int IMR_COMPOSITIONFONT = 3;

		// Token: 0x040001DD RID: 477
		public const int IMR_RECONVERTSTRING = 4;

		// Token: 0x040001DE RID: 478
		public const int IMR_CONFIRMRECONVERTSTRING = 5;

		// Token: 0x040001DF RID: 479
		public const int IMR_QUERYCHARPOSITION = 6;

		// Token: 0x040001E0 RID: 480
		public const int IMR_DOCUMENTFEED = 7;

		// Token: 0x040001E1 RID: 481
		public const int IME_CONFIG_GENERAL = 1;

		// Token: 0x040001E2 RID: 482
		public const int IME_CONFIG_REGISTERWORD = 2;

		// Token: 0x040001E3 RID: 483
		public const int IME_CONFIG_SELECTDICTIONARY = 3;

		// Token: 0x040001E4 RID: 484
		public const int IGP_GETIMEVERSION = -4;

		// Token: 0x040001E5 RID: 485
		public const int IGP_PROPERTY = 4;

		// Token: 0x040001E6 RID: 486
		public const int IGP_CONVERSION = 8;

		// Token: 0x040001E7 RID: 487
		public const int IGP_SENTENCE = 12;

		// Token: 0x040001E8 RID: 488
		public const int IGP_UI = 16;

		// Token: 0x040001E9 RID: 489
		public const int IGP_SETCOMPSTR = 20;

		// Token: 0x040001EA RID: 490
		public const int IGP_SELECT = 24;

		// Token: 0x040001EB RID: 491
		public const int IME_PROP_AT_CARET = 65536;

		// Token: 0x040001EC RID: 492
		public const int IME_PROP_SPECIAL_UI = 131072;

		// Token: 0x040001ED RID: 493
		public const int IME_PROP_CANDLIST_START_FROM_1 = 262144;

		// Token: 0x040001EE RID: 494
		public const int IME_PROP_UNICODE = 524288;

		// Token: 0x040001EF RID: 495
		public const int IME_PROP_COMPLETE_ON_UNSELECT = 1048576;

		// Token: 0x040001F0 RID: 496
		public const int HC_ACTION = 0;

		// Token: 0x040001F1 RID: 497
		public const int HC_GETNEXT = 1;

		// Token: 0x040001F2 RID: 498
		public const int HC_SKIP = 2;

		// Token: 0x040001F3 RID: 499
		public const int HTNOWHERE = 0;

		// Token: 0x040001F4 RID: 500
		public const int HTCLIENT = 1;

		// Token: 0x040001F5 RID: 501
		public const int HTBOTTOM = 15;

		// Token: 0x040001F6 RID: 502
		public const int HTTRANSPARENT = -1;

		// Token: 0x040001F7 RID: 503
		public const int HTBOTTOMLEFT = 16;

		// Token: 0x040001F8 RID: 504
		public const int HTBOTTOMRIGHT = 17;

		// Token: 0x040001F9 RID: 505
		public const int HELPINFO_WINDOW = 1;

		// Token: 0x040001FA RID: 506
		public const int HCF_HIGHCONTRASTON = 1;

		// Token: 0x040001FB RID: 507
		public const int HDI_ORDER = 128;

		// Token: 0x040001FC RID: 508
		public const int HDI_WIDTH = 1;

		// Token: 0x040001FD RID: 509
		public const int HDM_GETITEMCOUNT = 4608;

		// Token: 0x040001FE RID: 510
		public const int HDM_INSERTITEMA = 4609;

		// Token: 0x040001FF RID: 511
		public const int HDM_INSERTITEMW = 4618;

		// Token: 0x04000200 RID: 512
		public const int HDM_GETITEMA = 4611;

		// Token: 0x04000201 RID: 513
		public const int HDM_GETITEMW = 4619;

		// Token: 0x04000202 RID: 514
		public const int HDM_SETITEMA = 4612;

		// Token: 0x04000203 RID: 515
		public const int HDM_SETITEMW = 4620;

		// Token: 0x04000204 RID: 516
		public const int HDN_ITEMCHANGINGA = -300;

		// Token: 0x04000205 RID: 517
		public const int HDN_ITEMCHANGINGW = -320;

		// Token: 0x04000206 RID: 518
		public const int HDN_ITEMCHANGEDA = -301;

		// Token: 0x04000207 RID: 519
		public const int HDN_ITEMCHANGEDW = -321;

		// Token: 0x04000208 RID: 520
		public const int HDN_ITEMCLICKA = -302;

		// Token: 0x04000209 RID: 521
		public const int HDN_ITEMCLICKW = -322;

		// Token: 0x0400020A RID: 522
		public const int HDN_ITEMDBLCLICKA = -303;

		// Token: 0x0400020B RID: 523
		public const int HDN_ITEMDBLCLICKW = -323;

		// Token: 0x0400020C RID: 524
		public const int HDN_DIVIDERDBLCLICKA = -305;

		// Token: 0x0400020D RID: 525
		public const int HDN_DIVIDERDBLCLICKW = -325;

		// Token: 0x0400020E RID: 526
		public const int HDN_BEGINTDRAG = -310;

		// Token: 0x0400020F RID: 527
		public const int HDN_BEGINTRACKA = -306;

		// Token: 0x04000210 RID: 528
		public const int HDN_BEGINTRACKW = -326;

		// Token: 0x04000211 RID: 529
		public const int HDN_ENDDRAG = -311;

		// Token: 0x04000212 RID: 530
		public const int HDN_ENDTRACKA = -307;

		// Token: 0x04000213 RID: 531
		public const int HDN_ENDTRACKW = -327;

		// Token: 0x04000214 RID: 532
		public const int HDN_TRACKA = -308;

		// Token: 0x04000215 RID: 533
		public const int HDN_TRACKW = -328;

		// Token: 0x04000216 RID: 534
		public const int HDN_GETDISPINFOA = -309;

		// Token: 0x04000217 RID: 535
		public const int HDN_GETDISPINFOW = -329;

		// Token: 0x04000218 RID: 536
		public static HandleRef HWND_TOP = new HandleRef(null, (IntPtr)0);

		// Token: 0x04000219 RID: 537
		public static HandleRef HWND_BOTTOM = new HandleRef(null, (IntPtr)1);

		// Token: 0x0400021A RID: 538
		public static HandleRef HWND_TOPMOST = new HandleRef(null, new IntPtr(-1));

		// Token: 0x0400021B RID: 539
		public static HandleRef HWND_NOTOPMOST = new HandleRef(null, new IntPtr(-2));

		// Token: 0x0400021C RID: 540
		public const int INPLACE_E_NOTOOLSPACE = -2147221087;

		// Token: 0x0400021D RID: 541
		public const int ICON_SMALL = 0;

		// Token: 0x0400021E RID: 542
		public const int ICON_BIG = 1;

		// Token: 0x0400021F RID: 543
		public const int IDC_ARROW = 32512;

		// Token: 0x04000220 RID: 544
		public const int IDC_IBEAM = 32513;

		// Token: 0x04000221 RID: 545
		public const int IDC_WAIT = 32514;

		// Token: 0x04000222 RID: 546
		public const int IDC_CROSS = 32515;

		// Token: 0x04000223 RID: 547
		public const int IDC_SIZEALL = 32646;

		// Token: 0x04000224 RID: 548
		public const int IDC_SIZENWSE = 32642;

		// Token: 0x04000225 RID: 549
		public const int IDC_SIZENESW = 32643;

		// Token: 0x04000226 RID: 550
		public const int IDC_SIZEWE = 32644;

		// Token: 0x04000227 RID: 551
		public const int IDC_SIZENS = 32645;

		// Token: 0x04000228 RID: 552
		public const int IDC_UPARROW = 32516;

		// Token: 0x04000229 RID: 553
		public const int IDC_NO = 32648;

		// Token: 0x0400022A RID: 554
		public const int IDC_APPSTARTING = 32650;

		// Token: 0x0400022B RID: 555
		public const int IDC_HELP = 32651;

		// Token: 0x0400022C RID: 556
		public const int IMAGE_ICON = 1;

		// Token: 0x0400022D RID: 557
		public const int IMAGE_CURSOR = 2;

		// Token: 0x0400022E RID: 558
		public const int ICC_LISTVIEW_CLASSES = 1;

		// Token: 0x0400022F RID: 559
		public const int ICC_TREEVIEW_CLASSES = 2;

		// Token: 0x04000230 RID: 560
		public const int ICC_BAR_CLASSES = 4;

		// Token: 0x04000231 RID: 561
		public const int ICC_TAB_CLASSES = 8;

		// Token: 0x04000232 RID: 562
		public const int ICC_PROGRESS_CLASS = 32;

		// Token: 0x04000233 RID: 563
		public const int ICC_DATE_CLASSES = 256;

		// Token: 0x04000234 RID: 564
		public const int ILC_MASK = 1;

		// Token: 0x04000235 RID: 565
		public const int ILC_COLOR = 0;

		// Token: 0x04000236 RID: 566
		public const int ILC_COLOR4 = 4;

		// Token: 0x04000237 RID: 567
		public const int ILC_COLOR8 = 8;

		// Token: 0x04000238 RID: 568
		public const int ILC_COLOR16 = 16;

		// Token: 0x04000239 RID: 569
		public const int ILC_COLOR24 = 24;

		// Token: 0x0400023A RID: 570
		public const int ILC_COLOR32 = 32;

		// Token: 0x0400023B RID: 571
		public const int ILC_MIRROR = 8192;

		// Token: 0x0400023C RID: 572
		public const int ILD_NORMAL = 0;

		// Token: 0x0400023D RID: 573
		public const int ILD_TRANSPARENT = 1;

		// Token: 0x0400023E RID: 574
		public const int ILD_MASK = 16;

		// Token: 0x0400023F RID: 575
		public const int ILD_ROP = 64;

		// Token: 0x04000240 RID: 576
		public const int ILP_NORMAL = 0;

		// Token: 0x04000241 RID: 577
		public const int ILP_DOWNLEVEL = 1;

		// Token: 0x04000242 RID: 578
		public const int ILS_NORMAL = 0;

		// Token: 0x04000243 RID: 579
		public const int ILS_GLOW = 1;

		// Token: 0x04000244 RID: 580
		public const int ILS_SHADOW = 2;

		// Token: 0x04000245 RID: 581
		public const int ILS_SATURATE = 4;

		// Token: 0x04000246 RID: 582
		public const int ILS_ALPHA = 8;

		// Token: 0x04000247 RID: 583
		public const int CSC_NAVIGATEFORWARD = 1;

		// Token: 0x04000248 RID: 584
		public const int CSC_NAVIGATEBACK = 2;

		// Token: 0x04000249 RID: 585
		public const int STG_E_CANTSAVE = -2147286781;

		// Token: 0x0400024A RID: 586
		public const int LOGPIXELSX = 88;

		// Token: 0x0400024B RID: 587
		public const int LOGPIXELSY = 90;

		// Token: 0x0400024C RID: 588
		public const int LB_ERR = -1;

		// Token: 0x0400024D RID: 589
		public const int LB_ERRSPACE = -2;

		// Token: 0x0400024E RID: 590
		public const int LBN_SELCHANGE = 1;

		// Token: 0x0400024F RID: 591
		public const int LBN_DBLCLK = 2;

		// Token: 0x04000250 RID: 592
		public const int LB_ADDSTRING = 384;

		// Token: 0x04000251 RID: 593
		public const int LB_INSERTSTRING = 385;

		// Token: 0x04000252 RID: 594
		public const int LB_DELETESTRING = 386;

		// Token: 0x04000253 RID: 595
		public const int LB_RESETCONTENT = 388;

		// Token: 0x04000254 RID: 596
		public const int LB_SETSEL = 389;

		// Token: 0x04000255 RID: 597
		public const int LB_SETCURSEL = 390;

		// Token: 0x04000256 RID: 598
		public const int LB_GETSEL = 391;

		// Token: 0x04000257 RID: 599
		public const int LB_GETCARETINDEX = 415;

		// Token: 0x04000258 RID: 600
		public const int LB_GETCURSEL = 392;

		// Token: 0x04000259 RID: 601
		public const int LB_GETTEXT = 393;

		// Token: 0x0400025A RID: 602
		public const int LB_GETTEXTLEN = 394;

		// Token: 0x0400025B RID: 603
		public const int LB_GETTOPINDEX = 398;

		// Token: 0x0400025C RID: 604
		public const int LB_FINDSTRING = 399;

		// Token: 0x0400025D RID: 605
		public const int LB_GETSELCOUNT = 400;

		// Token: 0x0400025E RID: 606
		public const int LB_GETSELITEMS = 401;

		// Token: 0x0400025F RID: 607
		public const int LB_SETTABSTOPS = 402;

		// Token: 0x04000260 RID: 608
		public const int LB_SETHORIZONTALEXTENT = 404;

		// Token: 0x04000261 RID: 609
		public const int LB_SETCOLUMNWIDTH = 405;

		// Token: 0x04000262 RID: 610
		public const int LB_SETTOPINDEX = 407;

		// Token: 0x04000263 RID: 611
		public const int LB_GETITEMRECT = 408;

		// Token: 0x04000264 RID: 612
		public const int LB_SETITEMHEIGHT = 416;

		// Token: 0x04000265 RID: 613
		public const int LB_GETITEMHEIGHT = 417;

		// Token: 0x04000266 RID: 614
		public const int LB_FINDSTRINGEXACT = 418;

		// Token: 0x04000267 RID: 615
		public const int LB_ITEMFROMPOINT = 425;

		// Token: 0x04000268 RID: 616
		public const int LB_SETLOCALE = 421;

		// Token: 0x04000269 RID: 617
		public const int LWA_ALPHA = 2;

		// Token: 0x0400026A RID: 618
		public const int MEMBERID_NIL = -1;

		// Token: 0x0400026B RID: 619
		public const int MAX_PATH = 260;

		// Token: 0x0400026C RID: 620
		public const int MA_ACTIVATE = 1;

		// Token: 0x0400026D RID: 621
		public const int MA_ACTIVATEANDEAT = 2;

		// Token: 0x0400026E RID: 622
		public const int MA_NOACTIVATE = 3;

		// Token: 0x0400026F RID: 623
		public const int MA_NOACTIVATEANDEAT = 4;

		// Token: 0x04000270 RID: 624
		public const int MM_TEXT = 1;

		// Token: 0x04000271 RID: 625
		public const int MM_ANISOTROPIC = 8;

		// Token: 0x04000272 RID: 626
		public const int MK_LBUTTON = 1;

		// Token: 0x04000273 RID: 627
		public const int MK_RBUTTON = 2;

		// Token: 0x04000274 RID: 628
		public const int MK_SHIFT = 4;

		// Token: 0x04000275 RID: 629
		public const int MK_CONTROL = 8;

		// Token: 0x04000276 RID: 630
		public const int MK_MBUTTON = 16;

		// Token: 0x04000277 RID: 631
		public const int MNC_EXECUTE = 2;

		// Token: 0x04000278 RID: 632
		public const int MNC_SELECT = 3;

		// Token: 0x04000279 RID: 633
		public const int MIIM_STATE = 1;

		// Token: 0x0400027A RID: 634
		public const int MIIM_ID = 2;

		// Token: 0x0400027B RID: 635
		public const int MIIM_SUBMENU = 4;

		// Token: 0x0400027C RID: 636
		public const int MIIM_TYPE = 16;

		// Token: 0x0400027D RID: 637
		public const int MIIM_DATA = 32;

		// Token: 0x0400027E RID: 638
		public const int MIIM_STRING = 64;

		// Token: 0x0400027F RID: 639
		public const int MIIM_BITMAP = 128;

		// Token: 0x04000280 RID: 640
		public const int MIIM_FTYPE = 256;

		// Token: 0x04000281 RID: 641
		public const int MB_OK = 0;

		// Token: 0x04000282 RID: 642
		public const int MF_BYCOMMAND = 0;

		// Token: 0x04000283 RID: 643
		public const int MF_BYPOSITION = 1024;

		// Token: 0x04000284 RID: 644
		public const int MF_ENABLED = 0;

		// Token: 0x04000285 RID: 645
		public const int MF_GRAYED = 1;

		// Token: 0x04000286 RID: 646
		public const int MF_POPUP = 16;

		// Token: 0x04000287 RID: 647
		public const int MF_SYSMENU = 8192;

		// Token: 0x04000288 RID: 648
		public const int MFS_DISABLED = 3;

		// Token: 0x04000289 RID: 649
		public const int MFT_MENUBREAK = 64;

		// Token: 0x0400028A RID: 650
		public const int MFT_SEPARATOR = 2048;

		// Token: 0x0400028B RID: 651
		public const int MFT_RIGHTORDER = 8192;

		// Token: 0x0400028C RID: 652
		public const int MFT_RIGHTJUSTIFY = 16384;

		// Token: 0x0400028D RID: 653
		public const int MDIS_ALLCHILDSTYLES = 1;

		// Token: 0x0400028E RID: 654
		public const int MDITILE_VERTICAL = 0;

		// Token: 0x0400028F RID: 655
		public const int MDITILE_HORIZONTAL = 1;

		// Token: 0x04000290 RID: 656
		public const int MDITILE_SKIPDISABLED = 2;

		// Token: 0x04000291 RID: 657
		public const int MCM_SETMAXSELCOUNT = 4100;

		// Token: 0x04000292 RID: 658
		public const int MCM_SETSELRANGE = 4102;

		// Token: 0x04000293 RID: 659
		public const int MCM_GETMONTHRANGE = 4103;

		// Token: 0x04000294 RID: 660
		public const int MCM_GETMINREQRECT = 4105;

		// Token: 0x04000295 RID: 661
		public const int MCM_SETCOLOR = 4106;

		// Token: 0x04000296 RID: 662
		public const int MCM_SETTODAY = 4108;

		// Token: 0x04000297 RID: 663
		public const int MCM_GETTODAY = 4109;

		// Token: 0x04000298 RID: 664
		public const int MCM_HITTEST = 4110;

		// Token: 0x04000299 RID: 665
		public const int MCM_SETFIRSTDAYOFWEEK = 4111;

		// Token: 0x0400029A RID: 666
		public const int MCM_SETRANGE = 4114;

		// Token: 0x0400029B RID: 667
		public const int MCM_SETMONTHDELTA = 4116;

		// Token: 0x0400029C RID: 668
		public const int MCM_GETMAXTODAYWIDTH = 4117;

		// Token: 0x0400029D RID: 669
		public const int MCHT_TITLE = 65536;

		// Token: 0x0400029E RID: 670
		public const int MCHT_CALENDAR = 131072;

		// Token: 0x0400029F RID: 671
		public const int MCHT_TODAYLINK = 196608;

		// Token: 0x040002A0 RID: 672
		public const int MCHT_TITLEBK = 65536;

		// Token: 0x040002A1 RID: 673
		public const int MCHT_TITLEMONTH = 65537;

		// Token: 0x040002A2 RID: 674
		public const int MCHT_TITLEYEAR = 65538;

		// Token: 0x040002A3 RID: 675
		public const int MCHT_TITLEBTNNEXT = 16842755;

		// Token: 0x040002A4 RID: 676
		public const int MCHT_TITLEBTNPREV = 33619971;

		// Token: 0x040002A5 RID: 677
		public const int MCHT_CALENDARBK = 131072;

		// Token: 0x040002A6 RID: 678
		public const int MCHT_CALENDARDATE = 131073;

		// Token: 0x040002A7 RID: 679
		public const int MCHT_CALENDARDATENEXT = 16908289;

		// Token: 0x040002A8 RID: 680
		public const int MCHT_CALENDARDATEPREV = 33685505;

		// Token: 0x040002A9 RID: 681
		public const int MCHT_CALENDARDAY = 131074;

		// Token: 0x040002AA RID: 682
		public const int MCHT_CALENDARWEEKNUM = 131075;

		// Token: 0x040002AB RID: 683
		public const int MCSC_TEXT = 1;

		// Token: 0x040002AC RID: 684
		public const int MCSC_TITLEBK = 2;

		// Token: 0x040002AD RID: 685
		public const int MCSC_TITLETEXT = 3;

		// Token: 0x040002AE RID: 686
		public const int MCSC_MONTHBK = 4;

		// Token: 0x040002AF RID: 687
		public const int MCSC_TRAILINGTEXT = 5;

		// Token: 0x040002B0 RID: 688
		public const int MCN_SELCHANGE = -749;

		// Token: 0x040002B1 RID: 689
		public const int MCN_GETDAYSTATE = -747;

		// Token: 0x040002B2 RID: 690
		public const int MCN_SELECT = -746;

		// Token: 0x040002B3 RID: 691
		public const int MCS_DAYSTATE = 1;

		// Token: 0x040002B4 RID: 692
		public const int MCS_MULTISELECT = 2;

		// Token: 0x040002B5 RID: 693
		public const int MCS_WEEKNUMBERS = 4;

		// Token: 0x040002B6 RID: 694
		public const int MCS_NOTODAYCIRCLE = 8;

		// Token: 0x040002B7 RID: 695
		public const int MCS_NOTODAY = 16;

		// Token: 0x040002B8 RID: 696
		public const int MSAA_MENU_SIG = -1441927155;

		// Token: 0x040002B9 RID: 697
		public const int OLECONTF_EMBEDDINGS = 1;

		// Token: 0x040002BA RID: 698
		public const int OLECONTF_LINKS = 2;

		// Token: 0x040002BB RID: 699
		public const int OLECONTF_OTHERS = 4;

		// Token: 0x040002BC RID: 700
		public const int OLECONTF_ONLYUSER = 8;

		// Token: 0x040002BD RID: 701
		public const int OLECONTF_ONLYIFRUNNING = 16;

		// Token: 0x040002BE RID: 702
		public const int OLEMISC_RECOMPOSEONRESIZE = 1;

		// Token: 0x040002BF RID: 703
		public const int OLEMISC_INSIDEOUT = 128;

		// Token: 0x040002C0 RID: 704
		public const int OLEMISC_ACTIVATEWHENVISIBLE = 256;

		// Token: 0x040002C1 RID: 705
		public const int OLEMISC_ACTSLIKEBUTTON = 4096;

		// Token: 0x040002C2 RID: 706
		public const int OLEMISC_SETCLIENTSITEFIRST = 131072;

		// Token: 0x040002C3 RID: 707
		public const int OLEIVERB_PRIMARY = 0;

		// Token: 0x040002C4 RID: 708
		public const int OLEIVERB_SHOW = -1;

		// Token: 0x040002C5 RID: 709
		public const int OLEIVERB_HIDE = -3;

		// Token: 0x040002C6 RID: 710
		public const int OLEIVERB_UIACTIVATE = -4;

		// Token: 0x040002C7 RID: 711
		public const int OLEIVERB_INPLACEACTIVATE = -5;

		// Token: 0x040002C8 RID: 712
		public const int OLEIVERB_DISCARDUNDOSTATE = -6;

		// Token: 0x040002C9 RID: 713
		public const int OLEIVERB_PROPERTIES = -7;

		// Token: 0x040002CA RID: 714
		public const int XFORMCOORDS_POSITION = 1;

		// Token: 0x040002CB RID: 715
		public const int XFORMCOORDS_SIZE = 2;

		// Token: 0x040002CC RID: 716
		public const int XFORMCOORDS_HIMETRICTOCONTAINER = 4;

		// Token: 0x040002CD RID: 717
		public const int XFORMCOORDS_CONTAINERTOHIMETRIC = 8;

		// Token: 0x040002CE RID: 718
		public const int OFN_READONLY = 1;

		// Token: 0x040002CF RID: 719
		public const int OFN_OVERWRITEPROMPT = 2;

		// Token: 0x040002D0 RID: 720
		public const int OFN_HIDEREADONLY = 4;

		// Token: 0x040002D1 RID: 721
		public const int OFN_NOCHANGEDIR = 8;

		// Token: 0x040002D2 RID: 722
		public const int OFN_ENABLEHOOK = 32;

		// Token: 0x040002D3 RID: 723
		public const int OFN_NOVALIDATE = 256;

		// Token: 0x040002D4 RID: 724
		public const int OFN_ALLOWMULTISELECT = 512;

		// Token: 0x040002D5 RID: 725
		public const int OFN_PATHMUSTEXIST = 2048;

		// Token: 0x040002D6 RID: 726
		public const int OFN_FILEMUSTEXIST = 4096;

		// Token: 0x040002D7 RID: 727
		public const int OFN_CREATEPROMPT = 8192;

		// Token: 0x040002D8 RID: 728
		public const int OFN_EXPLORER = 524288;

		// Token: 0x040002D9 RID: 729
		public const int OFN_NODEREFERENCELINKS = 1048576;

		// Token: 0x040002DA RID: 730
		public const int OFN_ENABLESIZING = 8388608;

		// Token: 0x040002DB RID: 731
		public const int OFN_USESHELLITEM = 16777216;

		// Token: 0x040002DC RID: 732
		public const int PDERR_SETUPFAILURE = 4097;

		// Token: 0x040002DD RID: 733
		public const int PDERR_PARSEFAILURE = 4098;

		// Token: 0x040002DE RID: 734
		public const int PDERR_RETDEFFAILURE = 4099;

		// Token: 0x040002DF RID: 735
		public const int PDERR_LOADDRVFAILURE = 4100;

		// Token: 0x040002E0 RID: 736
		public const int PDERR_GETDEVMODEFAIL = 4101;

		// Token: 0x040002E1 RID: 737
		public const int PDERR_INITFAILURE = 4102;

		// Token: 0x040002E2 RID: 738
		public const int PDERR_NODEVICES = 4103;

		// Token: 0x040002E3 RID: 739
		public const int PDERR_NODEFAULTPRN = 4104;

		// Token: 0x040002E4 RID: 740
		public const int PDERR_DNDMMISMATCH = 4105;

		// Token: 0x040002E5 RID: 741
		public const int PDERR_CREATEICFAILURE = 4106;

		// Token: 0x040002E6 RID: 742
		public const int PDERR_PRINTERNOTFOUND = 4107;

		// Token: 0x040002E7 RID: 743
		public const int PDERR_DEFAULTDIFFERENT = 4108;

		// Token: 0x040002E8 RID: 744
		public const int PD_ALLPAGES = 0;

		// Token: 0x040002E9 RID: 745
		public const int PD_SELECTION = 1;

		// Token: 0x040002EA RID: 746
		public const int PD_PAGENUMS = 2;

		// Token: 0x040002EB RID: 747
		public const int PD_NOSELECTION = 4;

		// Token: 0x040002EC RID: 748
		public const int PD_NOPAGENUMS = 8;

		// Token: 0x040002ED RID: 749
		public const int PD_COLLATE = 16;

		// Token: 0x040002EE RID: 750
		public const int PD_PRINTTOFILE = 32;

		// Token: 0x040002EF RID: 751
		public const int PD_PRINTSETUP = 64;

		// Token: 0x040002F0 RID: 752
		public const int PD_NOWARNING = 128;

		// Token: 0x040002F1 RID: 753
		public const int PD_RETURNDC = 256;

		// Token: 0x040002F2 RID: 754
		public const int PD_RETURNIC = 512;

		// Token: 0x040002F3 RID: 755
		public const int PD_RETURNDEFAULT = 1024;

		// Token: 0x040002F4 RID: 756
		public const int PD_SHOWHELP = 2048;

		// Token: 0x040002F5 RID: 757
		public const int PD_ENABLEPRINTHOOK = 4096;

		// Token: 0x040002F6 RID: 758
		public const int PD_ENABLESETUPHOOK = 8192;

		// Token: 0x040002F7 RID: 759
		public const int PD_ENABLEPRINTTEMPLATE = 16384;

		// Token: 0x040002F8 RID: 760
		public const int PD_ENABLESETUPTEMPLATE = 32768;

		// Token: 0x040002F9 RID: 761
		public const int PD_ENABLEPRINTTEMPLATEHANDLE = 65536;

		// Token: 0x040002FA RID: 762
		public const int PD_ENABLESETUPTEMPLATEHANDLE = 131072;

		// Token: 0x040002FB RID: 763
		public const int PD_USEDEVMODECOPIES = 262144;

		// Token: 0x040002FC RID: 764
		public const int PD_USEDEVMODECOPIESANDCOLLATE = 262144;

		// Token: 0x040002FD RID: 765
		public const int PD_DISABLEPRINTTOFILE = 524288;

		// Token: 0x040002FE RID: 766
		public const int PD_HIDEPRINTTOFILE = 1048576;

		// Token: 0x040002FF RID: 767
		public const int PD_NONETWORKBUTTON = 2097152;

		// Token: 0x04000300 RID: 768
		public const int PD_CURRENTPAGE = 4194304;

		// Token: 0x04000301 RID: 769
		public const int PD_NOCURRENTPAGE = 8388608;

		// Token: 0x04000302 RID: 770
		public const int PD_EXCLUSIONFLAGS = 16777216;

		// Token: 0x04000303 RID: 771
		public const int PD_USELARGETEMPLATE = 268435456;

		// Token: 0x04000304 RID: 772
		public const int PSD_MINMARGINS = 1;

		// Token: 0x04000305 RID: 773
		public const int PSD_MARGINS = 2;

		// Token: 0x04000306 RID: 774
		public const int PSD_INHUNDREDTHSOFMILLIMETERS = 8;

		// Token: 0x04000307 RID: 775
		public const int PSD_DISABLEMARGINS = 16;

		// Token: 0x04000308 RID: 776
		public const int PSD_DISABLEPRINTER = 32;

		// Token: 0x04000309 RID: 777
		public const int PSD_DISABLEORIENTATION = 256;

		// Token: 0x0400030A RID: 778
		public const int PSD_DISABLEPAPER = 512;

		// Token: 0x0400030B RID: 779
		public const int PSD_SHOWHELP = 2048;

		// Token: 0x0400030C RID: 780
		public const int PSD_ENABLEPAGESETUPHOOK = 8192;

		// Token: 0x0400030D RID: 781
		public const int PSD_NONETWORKBUTTON = 2097152;

		// Token: 0x0400030E RID: 782
		public const int PS_SOLID = 0;

		// Token: 0x0400030F RID: 783
		public const int PS_DOT = 2;

		// Token: 0x04000310 RID: 784
		public const int PLANES = 14;

		// Token: 0x04000311 RID: 785
		public const int PRF_CHECKVISIBLE = 1;

		// Token: 0x04000312 RID: 786
		public const int PRF_NONCLIENT = 2;

		// Token: 0x04000313 RID: 787
		public const int PRF_CLIENT = 4;

		// Token: 0x04000314 RID: 788
		public const int PRF_ERASEBKGND = 8;

		// Token: 0x04000315 RID: 789
		public const int PRF_CHILDREN = 16;

		// Token: 0x04000316 RID: 790
		public const int PM_NOREMOVE = 0;

		// Token: 0x04000317 RID: 791
		public const int PM_REMOVE = 1;

		// Token: 0x04000318 RID: 792
		public const int PM_NOYIELD = 2;

		// Token: 0x04000319 RID: 793
		public const int PBM_SETRANGE = 1025;

		// Token: 0x0400031A RID: 794
		public const int PBM_SETPOS = 1026;

		// Token: 0x0400031B RID: 795
		public const int PBM_SETSTEP = 1028;

		// Token: 0x0400031C RID: 796
		public const int PBM_SETRANGE32 = 1030;

		// Token: 0x0400031D RID: 797
		public const int PBM_SETBARCOLOR = 1033;

		// Token: 0x0400031E RID: 798
		public const int PBM_SETBKCOLOR = 8193;

		// Token: 0x0400031F RID: 799
		public const int PSM_SETTITLEA = 1135;

		// Token: 0x04000320 RID: 800
		public const int PSM_SETTITLEW = 1144;

		// Token: 0x04000321 RID: 801
		public const int PSM_SETFINISHTEXTA = 1139;

		// Token: 0x04000322 RID: 802
		public const int PSM_SETFINISHTEXTW = 1145;

		// Token: 0x04000323 RID: 803
		public const int PATCOPY = 15728673;

		// Token: 0x04000324 RID: 804
		public const int PATINVERT = 5898313;

		// Token: 0x04000325 RID: 805
		public const int QS_KEY = 1;

		// Token: 0x04000326 RID: 806
		public const int QS_MOUSEMOVE = 2;

		// Token: 0x04000327 RID: 807
		public const int QS_MOUSEBUTTON = 4;

		// Token: 0x04000328 RID: 808
		public const int QS_POSTMESSAGE = 8;

		// Token: 0x04000329 RID: 809
		public const int QS_TIMER = 16;

		// Token: 0x0400032A RID: 810
		public const int QS_PAINT = 32;

		// Token: 0x0400032B RID: 811
		public const int QS_SENDMESSAGE = 64;

		// Token: 0x0400032C RID: 812
		public const int QS_HOTKEY = 128;

		// Token: 0x0400032D RID: 813
		public const int QS_ALLPOSTMESSAGE = 256;

		// Token: 0x0400032E RID: 814
		public const int QS_MOUSE = 6;

		// Token: 0x0400032F RID: 815
		public const int QS_INPUT = 7;

		// Token: 0x04000330 RID: 816
		public const int QS_ALLEVENTS = 191;

		// Token: 0x04000331 RID: 817
		public const int QS_ALLINPUT = 255;

		// Token: 0x04000332 RID: 818
		public const int RDW_INVALIDATE = 1;

		// Token: 0x04000333 RID: 819
		public const int RDW_ALLCHILDREN = 128;

		// Token: 0x04000334 RID: 820
		public const int stc4 = 1091;

		// Token: 0x04000335 RID: 821
		public const int SHGFP_TYPE_CURRENT = 0;

		// Token: 0x04000336 RID: 822
		public const int STGM_READ = 0;

		// Token: 0x04000337 RID: 823
		public const int STGM_WRITE = 1;

		// Token: 0x04000338 RID: 824
		public const int STGM_READWRITE = 2;

		// Token: 0x04000339 RID: 825
		public const int STGM_SHARE_EXCLUSIVE = 16;

		// Token: 0x0400033A RID: 826
		public const int STGM_CREATE = 4096;

		// Token: 0x0400033B RID: 827
		public const int STGM_TRANSACTED = 65536;

		// Token: 0x0400033C RID: 828
		public const int STGM_CONVERT = 131072;

		// Token: 0x0400033D RID: 829
		public const int STGM_DELETEONRELEASE = 67108864;

		// Token: 0x0400033E RID: 830
		public const int STGTY_STORAGE = 1;

		// Token: 0x0400033F RID: 831
		public const int STGTY_STREAM = 2;

		// Token: 0x04000340 RID: 832
		public const int STGTY_LOCKBYTES = 3;

		// Token: 0x04000341 RID: 833
		public const int STGTY_PROPERTY = 4;

		// Token: 0x04000342 RID: 834
		public const int STARTF_USESHOWWINDOW = 1;

		// Token: 0x04000343 RID: 835
		public const int SB_HORZ = 0;

		// Token: 0x04000344 RID: 836
		public const int SB_VERT = 1;

		// Token: 0x04000345 RID: 837
		public const int SB_CTL = 2;

		// Token: 0x04000346 RID: 838
		public const int SB_LINEUP = 0;

		// Token: 0x04000347 RID: 839
		public const int SB_LINELEFT = 0;

		// Token: 0x04000348 RID: 840
		public const int SB_LINEDOWN = 1;

		// Token: 0x04000349 RID: 841
		public const int SB_LINERIGHT = 1;

		// Token: 0x0400034A RID: 842
		public const int SB_PAGEUP = 2;

		// Token: 0x0400034B RID: 843
		public const int SB_PAGELEFT = 2;

		// Token: 0x0400034C RID: 844
		public const int SB_PAGEDOWN = 3;

		// Token: 0x0400034D RID: 845
		public const int SB_PAGERIGHT = 3;

		// Token: 0x0400034E RID: 846
		public const int SB_THUMBPOSITION = 4;

		// Token: 0x0400034F RID: 847
		public const int SB_THUMBTRACK = 5;

		// Token: 0x04000350 RID: 848
		public const int SB_LEFT = 6;

		// Token: 0x04000351 RID: 849
		public const int SB_RIGHT = 7;

		// Token: 0x04000352 RID: 850
		public const int SB_ENDSCROLL = 8;

		// Token: 0x04000353 RID: 851
		public const int SB_TOP = 6;

		// Token: 0x04000354 RID: 852
		public const int SB_BOTTOM = 7;

		// Token: 0x04000355 RID: 853
		public const int SIZE_MAXIMIZED = 2;

		// Token: 0x04000356 RID: 854
		public const int ESB_ENABLE_BOTH = 0;

		// Token: 0x04000357 RID: 855
		public const int ESB_DISABLE_BOTH = 3;

		// Token: 0x04000358 RID: 856
		public const int SORT_DEFAULT = 0;

		// Token: 0x04000359 RID: 857
		public const int SUBLANG_DEFAULT = 1;

		// Token: 0x0400035A RID: 858
		public const int SW_HIDE = 0;

		// Token: 0x0400035B RID: 859
		public const int SW_NORMAL = 1;

		// Token: 0x0400035C RID: 860
		public const int SW_SHOWMINIMIZED = 2;

		// Token: 0x0400035D RID: 861
		public const int SW_SHOWMAXIMIZED = 3;

		// Token: 0x0400035E RID: 862
		public const int SW_MAXIMIZE = 3;

		// Token: 0x0400035F RID: 863
		public const int SW_SHOWNOACTIVATE = 4;

		// Token: 0x04000360 RID: 864
		public const int SW_SHOW = 5;

		// Token: 0x04000361 RID: 865
		public const int SW_MINIMIZE = 6;

		// Token: 0x04000362 RID: 866
		public const int SW_SHOWMINNOACTIVE = 7;

		// Token: 0x04000363 RID: 867
		public const int SW_SHOWNA = 8;

		// Token: 0x04000364 RID: 868
		public const int SW_RESTORE = 9;

		// Token: 0x04000365 RID: 869
		public const int SW_MAX = 10;

		// Token: 0x04000366 RID: 870
		public const int SWP_NOSIZE = 1;

		// Token: 0x04000367 RID: 871
		public const int SWP_NOMOVE = 2;

		// Token: 0x04000368 RID: 872
		public const int SWP_NOZORDER = 4;

		// Token: 0x04000369 RID: 873
		public const int SWP_NOACTIVATE = 16;

		// Token: 0x0400036A RID: 874
		public const int SWP_SHOWWINDOW = 64;

		// Token: 0x0400036B RID: 875
		public const int SWP_HIDEWINDOW = 128;

		// Token: 0x0400036C RID: 876
		public const int SWP_DRAWFRAME = 32;

		// Token: 0x0400036D RID: 877
		public const int MB_ICONHAND = 16;

		// Token: 0x0400036E RID: 878
		public const int MB_ICONQUESTION = 32;

		// Token: 0x0400036F RID: 879
		public const int MB_ICONEXCLAMATION = 48;

		// Token: 0x04000370 RID: 880
		public const int MB_ICONASTERISK = 64;

		// Token: 0x04000371 RID: 881
		public const int SW_SCROLLCHILDREN = 1;

		// Token: 0x04000372 RID: 882
		public const int SW_INVALIDATE = 2;

		// Token: 0x04000373 RID: 883
		public const int SW_ERASE = 4;

		// Token: 0x04000374 RID: 884
		public const int SW_SMOOTHSCROLL = 16;

		// Token: 0x04000375 RID: 885
		public const int SC_SIZE = 61440;

		// Token: 0x04000376 RID: 886
		public const int SC_MINIMIZE = 61472;

		// Token: 0x04000377 RID: 887
		public const int SC_MAXIMIZE = 61488;

		// Token: 0x04000378 RID: 888
		public const int SC_CLOSE = 61536;

		// Token: 0x04000379 RID: 889
		public const int SC_KEYMENU = 61696;

		// Token: 0x0400037A RID: 890
		public const int SC_RESTORE = 61728;

		// Token: 0x0400037B RID: 891
		public const int SC_MOVE = 61456;

		// Token: 0x0400037C RID: 892
		public const int SS_LEFT = 0;

		// Token: 0x0400037D RID: 893
		public const int SS_CENTER = 1;

		// Token: 0x0400037E RID: 894
		public const int SS_RIGHT = 2;

		// Token: 0x0400037F RID: 895
		public const int SS_OWNERDRAW = 13;

		// Token: 0x04000380 RID: 896
		public const int SS_NOPREFIX = 128;

		// Token: 0x04000381 RID: 897
		public const int SS_SUNKEN = 4096;

		// Token: 0x04000382 RID: 898
		public const int SBS_HORZ = 0;

		// Token: 0x04000383 RID: 899
		public const int SBS_VERT = 1;

		// Token: 0x04000384 RID: 900
		public const int SIF_RANGE = 1;

		// Token: 0x04000385 RID: 901
		public const int SIF_PAGE = 2;

		// Token: 0x04000386 RID: 902
		public const int SIF_POS = 4;

		// Token: 0x04000387 RID: 903
		public const int SIF_TRACKPOS = 16;

		// Token: 0x04000388 RID: 904
		public const int SIF_ALL = 23;

		// Token: 0x04000389 RID: 905
		public const int SPI_GETFONTSMOOTHING = 74;

		// Token: 0x0400038A RID: 906
		public const int SPI_GETDROPSHADOW = 4132;

		// Token: 0x0400038B RID: 907
		public const int SPI_GETFLATMENU = 4130;

		// Token: 0x0400038C RID: 908
		public const int SPI_GETFONTSMOOTHINGTYPE = 8202;

		// Token: 0x0400038D RID: 909
		public const int SPI_GETFONTSMOOTHINGCONTRAST = 8204;

		// Token: 0x0400038E RID: 910
		public const int SPI_ICONHORIZONTALSPACING = 13;

		// Token: 0x0400038F RID: 911
		public const int SPI_ICONVERTICALSPACING = 24;

		// Token: 0x04000390 RID: 912
		public const int SPI_GETICONMETRICS = 45;

		// Token: 0x04000391 RID: 913
		public const int SPI_GETICONTITLEWRAP = 25;

		// Token: 0x04000392 RID: 914
		public const int SPI_GETICONTITLELOGFONT = 31;

		// Token: 0x04000393 RID: 915
		public const int SPI_GETKEYBOARDCUES = 4106;

		// Token: 0x04000394 RID: 916
		public const int SPI_GETKEYBOARDDELAY = 22;

		// Token: 0x04000395 RID: 917
		public const int SPI_GETKEYBOARDPREF = 68;

		// Token: 0x04000396 RID: 918
		public const int SPI_GETKEYBOARDSPEED = 10;

		// Token: 0x04000397 RID: 919
		public const int SPI_GETMOUSEHOVERWIDTH = 98;

		// Token: 0x04000398 RID: 920
		public const int SPI_GETMOUSEHOVERHEIGHT = 100;

		// Token: 0x04000399 RID: 921
		public const int SPI_GETMOUSEHOVERTIME = 102;

		// Token: 0x0400039A RID: 922
		public const int SPI_GETMOUSESPEED = 112;

		// Token: 0x0400039B RID: 923
		public const int SPI_GETMENUDROPALIGNMENT = 27;

		// Token: 0x0400039C RID: 924
		public const int SPI_GETMENUFADE = 4114;

		// Token: 0x0400039D RID: 925
		public const int SPI_GETMENUSHOWDELAY = 106;

		// Token: 0x0400039E RID: 926
		public const int SPI_GETCOMBOBOXANIMATION = 4100;

		// Token: 0x0400039F RID: 927
		public const int SPI_GETCLIENTAREAANIMATION = 4162;

		// Token: 0x040003A0 RID: 928
		public const int SPI_GETGRADIENTCAPTIONS = 4104;

		// Token: 0x040003A1 RID: 929
		public const int SPI_GETHOTTRACKING = 4110;

		// Token: 0x040003A2 RID: 930
		public const int SPI_GETLISTBOXSMOOTHSCROLLING = 4102;

		// Token: 0x040003A3 RID: 931
		public const int SPI_GETMENUANIMATION = 4098;

		// Token: 0x040003A4 RID: 932
		public const int SPI_GETSELECTIONFADE = 4116;

		// Token: 0x040003A5 RID: 933
		public const int SPI_GETTOOLTIPANIMATION = 4118;

		// Token: 0x040003A6 RID: 934
		public const int SPI_GETUIEFFECTS = 4158;

		// Token: 0x040003A7 RID: 935
		public const int SPI_GETACTIVEWINDOWTRACKING = 4096;

		// Token: 0x040003A8 RID: 936
		public const int SPI_GETACTIVEWNDTRKTIMEOUT = 8194;

		// Token: 0x040003A9 RID: 937
		public const int SPI_GETANIMATION = 72;

		// Token: 0x040003AA RID: 938
		public const int SPI_GETBORDER = 5;

		// Token: 0x040003AB RID: 939
		public const int SPI_GETCARETWIDTH = 8198;

		// Token: 0x040003AC RID: 940
		public const int SPI_GETMOUSEVANISH = 4128;

		// Token: 0x040003AD RID: 941
		public const int SPI_GETDRAGFULLWINDOWS = 38;

		// Token: 0x040003AE RID: 942
		public const int SPI_GETNONCLIENTMETRICS = 41;

		// Token: 0x040003AF RID: 943
		public const int SPI_GETWORKAREA = 48;

		// Token: 0x040003B0 RID: 944
		public const int SPI_GETHIGHCONTRAST = 66;

		// Token: 0x040003B1 RID: 945
		public const int SPI_GETDEFAULTINPUTLANG = 89;

		// Token: 0x040003B2 RID: 946
		public const int SPI_GETSNAPTODEFBUTTON = 95;

		// Token: 0x040003B3 RID: 947
		public const int SPI_GETWHEELSCROLLLINES = 104;

		// Token: 0x040003B4 RID: 948
		public const int SBARS_SIZEGRIP = 256;

		// Token: 0x040003B5 RID: 949
		public const int SB_SETTEXTA = 1025;

		// Token: 0x040003B6 RID: 950
		public const int SB_SETTEXTW = 1035;

		// Token: 0x040003B7 RID: 951
		public const int SB_GETTEXTA = 1026;

		// Token: 0x040003B8 RID: 952
		public const int SB_GETTEXTW = 1037;

		// Token: 0x040003B9 RID: 953
		public const int SB_GETTEXTLENGTHA = 1027;

		// Token: 0x040003BA RID: 954
		public const int SB_GETTEXTLENGTHW = 1036;

		// Token: 0x040003BB RID: 955
		public const int SB_SETPARTS = 1028;

		// Token: 0x040003BC RID: 956
		public const int SB_SIMPLE = 1033;

		// Token: 0x040003BD RID: 957
		public const int SB_GETRECT = 1034;

		// Token: 0x040003BE RID: 958
		public const int SB_SETICON = 1039;

		// Token: 0x040003BF RID: 959
		public const int SB_SETTIPTEXTA = 1040;

		// Token: 0x040003C0 RID: 960
		public const int SB_SETTIPTEXTW = 1041;

		// Token: 0x040003C1 RID: 961
		public const int SB_GETTIPTEXTA = 1042;

		// Token: 0x040003C2 RID: 962
		public const int SB_GETTIPTEXTW = 1043;

		// Token: 0x040003C3 RID: 963
		public const int SBT_OWNERDRAW = 4096;

		// Token: 0x040003C4 RID: 964
		public const int SBT_NOBORDERS = 256;

		// Token: 0x040003C5 RID: 965
		public const int SBT_POPOUT = 512;

		// Token: 0x040003C6 RID: 966
		public const int SBT_RTLREADING = 1024;

		// Token: 0x040003C7 RID: 967
		public const int SRCCOPY = 13369376;

		// Token: 0x040003C8 RID: 968
		public const int SRCAND = 8913094;

		// Token: 0x040003C9 RID: 969
		public const int SRCPAINT = 15597702;

		// Token: 0x040003CA RID: 970
		public const int NOTSRCCOPY = 3342344;

		// Token: 0x040003CB RID: 971
		public const int STATFLAG_DEFAULT = 0;

		// Token: 0x040003CC RID: 972
		public const int STATFLAG_NONAME = 1;

		// Token: 0x040003CD RID: 973
		public const int STATFLAG_NOOPEN = 2;

		// Token: 0x040003CE RID: 974
		public const int STGC_DEFAULT = 0;

		// Token: 0x040003CF RID: 975
		public const int STGC_OVERWRITE = 1;

		// Token: 0x040003D0 RID: 976
		public const int STGC_ONLYIFCURRENT = 2;

		// Token: 0x040003D1 RID: 977
		public const int STGC_DANGEROUSLYCOMMITMERELYTODISKCACHE = 4;

		// Token: 0x040003D2 RID: 978
		public const int STREAM_SEEK_SET = 0;

		// Token: 0x040003D3 RID: 979
		public const int STREAM_SEEK_CUR = 1;

		// Token: 0x040003D4 RID: 980
		public const int STREAM_SEEK_END = 2;

		// Token: 0x040003D5 RID: 981
		public const int S_OK = 0;

		// Token: 0x040003D6 RID: 982
		public const int S_FALSE = 1;

		// Token: 0x040003D7 RID: 983
		public const int TRANSPARENT = 1;

		// Token: 0x040003D8 RID: 984
		public const int OPAQUE = 2;

		// Token: 0x040003D9 RID: 985
		public const int TME_HOVER = 1;

		// Token: 0x040003DA RID: 986
		public const int TME_LEAVE = 2;

		// Token: 0x040003DB RID: 987
		public const int TPM_LEFTBUTTON = 0;

		// Token: 0x040003DC RID: 988
		public const int TPM_RIGHTBUTTON = 2;

		// Token: 0x040003DD RID: 989
		public const int TPM_LEFTALIGN = 0;

		// Token: 0x040003DE RID: 990
		public const int TPM_RIGHTALIGN = 8;

		// Token: 0x040003DF RID: 991
		public const int TPM_VERTICAL = 64;

		// Token: 0x040003E0 RID: 992
		public const int TV_FIRST = 4352;

		// Token: 0x040003E1 RID: 993
		public const int TBSTATE_CHECKED = 1;

		// Token: 0x040003E2 RID: 994
		public const int TBSTATE_ENABLED = 4;

		// Token: 0x040003E3 RID: 995
		public const int TBSTATE_HIDDEN = 8;

		// Token: 0x040003E4 RID: 996
		public const int TBSTATE_INDETERMINATE = 16;

		// Token: 0x040003E5 RID: 997
		public const int TBSTYLE_BUTTON = 0;

		// Token: 0x040003E6 RID: 998
		public const int TBSTYLE_SEP = 1;

		// Token: 0x040003E7 RID: 999
		public const int TBSTYLE_CHECK = 2;

		// Token: 0x040003E8 RID: 1000
		public const int TBSTYLE_DROPDOWN = 8;

		// Token: 0x040003E9 RID: 1001
		public const int TBSTYLE_TOOLTIPS = 256;

		// Token: 0x040003EA RID: 1002
		public const int TBSTYLE_FLAT = 2048;

		// Token: 0x040003EB RID: 1003
		public const int TBSTYLE_LIST = 4096;

		// Token: 0x040003EC RID: 1004
		public const int TBSTYLE_EX_DRAWDDARROWS = 1;

		// Token: 0x040003ED RID: 1005
		public const int TB_ENABLEBUTTON = 1025;

		// Token: 0x040003EE RID: 1006
		public const int TB_ISBUTTONCHECKED = 1034;

		// Token: 0x040003EF RID: 1007
		public const int TB_ISBUTTONINDETERMINATE = 1037;

		// Token: 0x040003F0 RID: 1008
		public const int TB_ADDBUTTONSA = 1044;

		// Token: 0x040003F1 RID: 1009
		public const int TB_ADDBUTTONSW = 1092;

		// Token: 0x040003F2 RID: 1010
		public const int TB_INSERTBUTTONA = 1045;

		// Token: 0x040003F3 RID: 1011
		public const int TB_INSERTBUTTONW = 1091;

		// Token: 0x040003F4 RID: 1012
		public const int TB_DELETEBUTTON = 1046;

		// Token: 0x040003F5 RID: 1013
		public const int TB_GETBUTTON = 1047;

		// Token: 0x040003F6 RID: 1014
		public const int TB_SAVERESTOREA = 1050;

		// Token: 0x040003F7 RID: 1015
		public const int TB_SAVERESTOREW = 1100;

		// Token: 0x040003F8 RID: 1016
		public const int TB_ADDSTRINGA = 1052;

		// Token: 0x040003F9 RID: 1017
		public const int TB_ADDSTRINGW = 1101;

		// Token: 0x040003FA RID: 1018
		public const int TB_BUTTONSTRUCTSIZE = 1054;

		// Token: 0x040003FB RID: 1019
		public const int TB_SETBUTTONSIZE = 1055;

		// Token: 0x040003FC RID: 1020
		public const int TB_AUTOSIZE = 1057;

		// Token: 0x040003FD RID: 1021
		public const int TB_GETROWS = 1064;

		// Token: 0x040003FE RID: 1022
		public const int TB_GETBUTTONTEXTA = 1069;

		// Token: 0x040003FF RID: 1023
		public const int TB_GETBUTTONTEXTW = 1099;

		// Token: 0x04000400 RID: 1024
		public const int TB_SETIMAGELIST = 1072;

		// Token: 0x04000401 RID: 1025
		public const int TB_GETRECT = 1075;

		// Token: 0x04000402 RID: 1026
		public const int TB_GETBUTTONSIZE = 1082;

		// Token: 0x04000403 RID: 1027
		public const int TB_GETBUTTONINFOW = 1087;

		// Token: 0x04000404 RID: 1028
		public const int TB_SETBUTTONINFOW = 1088;

		// Token: 0x04000405 RID: 1029
		public const int TB_GETBUTTONINFOA = 1089;

		// Token: 0x04000406 RID: 1030
		public const int TB_SETBUTTONINFOA = 1090;

		// Token: 0x04000407 RID: 1031
		public const int TB_MAPACCELERATORA = 1102;

		// Token: 0x04000408 RID: 1032
		public const int TB_SETEXTENDEDSTYLE = 1108;

		// Token: 0x04000409 RID: 1033
		public const int TB_MAPACCELERATORW = 1114;

		// Token: 0x0400040A RID: 1034
		public const int TB_GETTOOLTIPS = 1059;

		// Token: 0x0400040B RID: 1035
		public const int TB_SETTOOLTIPS = 1060;

		// Token: 0x0400040C RID: 1036
		public const int TBIF_IMAGE = 1;

		// Token: 0x0400040D RID: 1037
		public const int TBIF_TEXT = 2;

		// Token: 0x0400040E RID: 1038
		public const int TBIF_STATE = 4;

		// Token: 0x0400040F RID: 1039
		public const int TBIF_STYLE = 8;

		// Token: 0x04000410 RID: 1040
		public const int TBIF_COMMAND = 32;

		// Token: 0x04000411 RID: 1041
		public const int TBIF_SIZE = 64;

		// Token: 0x04000412 RID: 1042
		public const int TBN_GETBUTTONINFOA = -700;

		// Token: 0x04000413 RID: 1043
		public const int TBN_GETBUTTONINFOW = -720;

		// Token: 0x04000414 RID: 1044
		public const int TBN_QUERYINSERT = -706;

		// Token: 0x04000415 RID: 1045
		public const int TBN_DROPDOWN = -710;

		// Token: 0x04000416 RID: 1046
		public const int TBN_HOTITEMCHANGE = -713;

		// Token: 0x04000417 RID: 1047
		public const int TBN_GETDISPINFOA = -716;

		// Token: 0x04000418 RID: 1048
		public const int TBN_GETDISPINFOW = -717;

		// Token: 0x04000419 RID: 1049
		public const int TBN_GETINFOTIPA = -718;

		// Token: 0x0400041A RID: 1050
		public const int TBN_GETINFOTIPW = -719;

		// Token: 0x0400041B RID: 1051
		public const int TTS_ALWAYSTIP = 1;

		// Token: 0x0400041C RID: 1052
		public const int TTS_NOPREFIX = 2;

		// Token: 0x0400041D RID: 1053
		public const int TTS_NOANIMATE = 16;

		// Token: 0x0400041E RID: 1054
		public const int TTS_NOFADE = 32;

		// Token: 0x0400041F RID: 1055
		public const int TTS_BALLOON = 64;

		// Token: 0x04000420 RID: 1056
		public const int TTI_WARNING = 2;

		// Token: 0x04000421 RID: 1057
		public const int TTF_IDISHWND = 1;

		// Token: 0x04000422 RID: 1058
		public const int TTF_RTLREADING = 4;

		// Token: 0x04000423 RID: 1059
		public const int TTF_TRACK = 32;

		// Token: 0x04000424 RID: 1060
		public const int TTF_CENTERTIP = 2;

		// Token: 0x04000425 RID: 1061
		public const int TTF_SUBCLASS = 16;

		// Token: 0x04000426 RID: 1062
		public const int TTF_TRANSPARENT = 256;

		// Token: 0x04000427 RID: 1063
		public const int TTF_ABSOLUTE = 128;

		// Token: 0x04000428 RID: 1064
		public const int TTDT_AUTOMATIC = 0;

		// Token: 0x04000429 RID: 1065
		public const int TTDT_RESHOW = 1;

		// Token: 0x0400042A RID: 1066
		public const int TTDT_AUTOPOP = 2;

		// Token: 0x0400042B RID: 1067
		public const int TTDT_INITIAL = 3;

		// Token: 0x0400042C RID: 1068
		public const int TTM_TRACKACTIVATE = 1041;

		// Token: 0x0400042D RID: 1069
		public const int TTM_TRACKPOSITION = 1042;

		// Token: 0x0400042E RID: 1070
		public const int TTM_ACTIVATE = 1025;

		// Token: 0x0400042F RID: 1071
		public const int TTM_POP = 1052;

		// Token: 0x04000430 RID: 1072
		public const int TTM_ADJUSTRECT = 1055;

		// Token: 0x04000431 RID: 1073
		public const int TTM_SETDELAYTIME = 1027;

		// Token: 0x04000432 RID: 1074
		public const int TTM_SETTITLEA = 1056;

		// Token: 0x04000433 RID: 1075
		public const int TTM_SETTITLEW = 1057;

		// Token: 0x04000434 RID: 1076
		public const int TTM_ADDTOOLA = 1028;

		// Token: 0x04000435 RID: 1077
		public const int TTM_ADDTOOLW = 1074;

		// Token: 0x04000436 RID: 1078
		public const int TTM_DELTOOLA = 1029;

		// Token: 0x04000437 RID: 1079
		public const int TTM_DELTOOLW = 1075;

		// Token: 0x04000438 RID: 1080
		public const int TTM_NEWTOOLRECTA = 1030;

		// Token: 0x04000439 RID: 1081
		public const int TTM_NEWTOOLRECTW = 1076;

		// Token: 0x0400043A RID: 1082
		public const int TTM_RELAYEVENT = 1031;

		// Token: 0x0400043B RID: 1083
		public const int TTM_GETTIPBKCOLOR = 1046;

		// Token: 0x0400043C RID: 1084
		public const int TTM_SETTIPBKCOLOR = 1043;

		// Token: 0x0400043D RID: 1085
		public const int TTM_SETTIPTEXTCOLOR = 1044;

		// Token: 0x0400043E RID: 1086
		public const int TTM_GETTIPTEXTCOLOR = 1047;

		// Token: 0x0400043F RID: 1087
		public const int TTM_GETTOOLINFOA = 1032;

		// Token: 0x04000440 RID: 1088
		public const int TTM_GETTOOLINFOW = 1077;

		// Token: 0x04000441 RID: 1089
		public const int TTM_SETTOOLINFOA = 1033;

		// Token: 0x04000442 RID: 1090
		public const int TTM_SETTOOLINFOW = 1078;

		// Token: 0x04000443 RID: 1091
		public const int TTM_HITTESTA = 1034;

		// Token: 0x04000444 RID: 1092
		public const int TTM_HITTESTW = 1079;

		// Token: 0x04000445 RID: 1093
		public const int TTM_GETTEXTA = 1035;

		// Token: 0x04000446 RID: 1094
		public const int TTM_GETTEXTW = 1080;

		// Token: 0x04000447 RID: 1095
		public const int TTM_UPDATE = 1053;

		// Token: 0x04000448 RID: 1096
		public const int TTM_UPDATETIPTEXTA = 1036;

		// Token: 0x04000449 RID: 1097
		public const int TTM_UPDATETIPTEXTW = 1081;

		// Token: 0x0400044A RID: 1098
		public const int TTM_ENUMTOOLSA = 1038;

		// Token: 0x0400044B RID: 1099
		public const int TTM_ENUMTOOLSW = 1082;

		// Token: 0x0400044C RID: 1100
		public const int TTM_GETCURRENTTOOLA = 1039;

		// Token: 0x0400044D RID: 1101
		public const int TTM_GETCURRENTTOOLW = 1083;

		// Token: 0x0400044E RID: 1102
		public const int TTM_WINDOWFROMPOINT = 1040;

		// Token: 0x0400044F RID: 1103
		public const int TTM_GETDELAYTIME = 1045;

		// Token: 0x04000450 RID: 1104
		public const int TTM_SETMAXTIPWIDTH = 1048;

		// Token: 0x04000451 RID: 1105
		public const int TTN_GETDISPINFOA = -520;

		// Token: 0x04000452 RID: 1106
		public const int TTN_GETDISPINFOW = -530;

		// Token: 0x04000453 RID: 1107
		public const int TTN_SHOW = -521;

		// Token: 0x04000454 RID: 1108
		public const int TTN_POP = -522;

		// Token: 0x04000455 RID: 1109
		public const int TTN_NEEDTEXTA = -520;

		// Token: 0x04000456 RID: 1110
		public const int TTN_NEEDTEXTW = -530;

		// Token: 0x04000457 RID: 1111
		public const int TBS_AUTOTICKS = 1;

		// Token: 0x04000458 RID: 1112
		public const int TBS_VERT = 2;

		// Token: 0x04000459 RID: 1113
		public const int TBS_TOP = 4;

		// Token: 0x0400045A RID: 1114
		public const int TBS_BOTTOM = 0;

		// Token: 0x0400045B RID: 1115
		public const int TBS_BOTH = 8;

		// Token: 0x0400045C RID: 1116
		public const int TBS_NOTICKS = 16;

		// Token: 0x0400045D RID: 1117
		public const int TBM_GETPOS = 1024;

		// Token: 0x0400045E RID: 1118
		public const int TBM_SETTIC = 1028;

		// Token: 0x0400045F RID: 1119
		public const int TBM_SETPOS = 1029;

		// Token: 0x04000460 RID: 1120
		public const int TBM_SETRANGE = 1030;

		// Token: 0x04000461 RID: 1121
		public const int TBM_SETRANGEMIN = 1031;

		// Token: 0x04000462 RID: 1122
		public const int TBM_SETRANGEMAX = 1032;

		// Token: 0x04000463 RID: 1123
		public const int TBM_SETTICFREQ = 1044;

		// Token: 0x04000464 RID: 1124
		public const int TBM_SETPAGESIZE = 1045;

		// Token: 0x04000465 RID: 1125
		public const int TBM_SETLINESIZE = 1047;

		// Token: 0x04000466 RID: 1126
		public const int TB_LINEUP = 0;

		// Token: 0x04000467 RID: 1127
		public const int TB_LINEDOWN = 1;

		// Token: 0x04000468 RID: 1128
		public const int TB_PAGEUP = 2;

		// Token: 0x04000469 RID: 1129
		public const int TB_PAGEDOWN = 3;

		// Token: 0x0400046A RID: 1130
		public const int TB_THUMBPOSITION = 4;

		// Token: 0x0400046B RID: 1131
		public const int TB_THUMBTRACK = 5;

		// Token: 0x0400046C RID: 1132
		public const int TB_TOP = 6;

		// Token: 0x0400046D RID: 1133
		public const int TB_BOTTOM = 7;

		// Token: 0x0400046E RID: 1134
		public const int TB_ENDTRACK = 8;

		// Token: 0x0400046F RID: 1135
		public const int TVS_HASBUTTONS = 1;

		// Token: 0x04000470 RID: 1136
		public const int TVS_HASLINES = 2;

		// Token: 0x04000471 RID: 1137
		public const int TVS_LINESATROOT = 4;

		// Token: 0x04000472 RID: 1138
		public const int TVS_EDITLABELS = 8;

		// Token: 0x04000473 RID: 1139
		public const int TVS_SHOWSELALWAYS = 32;

		// Token: 0x04000474 RID: 1140
		public const int TVS_RTLREADING = 64;

		// Token: 0x04000475 RID: 1141
		public const int TVS_CHECKBOXES = 256;

		// Token: 0x04000476 RID: 1142
		public const int TVS_TRACKSELECT = 512;

		// Token: 0x04000477 RID: 1143
		public const int TVS_FULLROWSELECT = 4096;

		// Token: 0x04000478 RID: 1144
		public const int TVS_NONEVENHEIGHT = 16384;

		// Token: 0x04000479 RID: 1145
		public const int TVS_INFOTIP = 2048;

		// Token: 0x0400047A RID: 1146
		public const int TVS_NOTOOLTIPS = 128;

		// Token: 0x0400047B RID: 1147
		public const int TVIF_TEXT = 1;

		// Token: 0x0400047C RID: 1148
		public const int TVIF_IMAGE = 2;

		// Token: 0x0400047D RID: 1149
		public const int TVIF_PARAM = 4;

		// Token: 0x0400047E RID: 1150
		public const int TVIF_STATE = 8;

		// Token: 0x0400047F RID: 1151
		public const int TVIF_HANDLE = 16;

		// Token: 0x04000480 RID: 1152
		public const int TVIF_SELECTEDIMAGE = 32;

		// Token: 0x04000481 RID: 1153
		public const int TVIS_SELECTED = 2;

		// Token: 0x04000482 RID: 1154
		public const int TVIS_EXPANDED = 32;

		// Token: 0x04000483 RID: 1155
		public const int TVIS_EXPANDEDONCE = 64;

		// Token: 0x04000484 RID: 1156
		public const int TVIS_STATEIMAGEMASK = 61440;

		// Token: 0x04000485 RID: 1157
		public const int TVI_ROOT = -65536;

		// Token: 0x04000486 RID: 1158
		public const int TVI_FIRST = -65535;

		// Token: 0x04000487 RID: 1159
		public const int TVM_INSERTITEMA = 4352;

		// Token: 0x04000488 RID: 1160
		public const int TVM_INSERTITEMW = 4402;

		// Token: 0x04000489 RID: 1161
		public const int TVM_DELETEITEM = 4353;

		// Token: 0x0400048A RID: 1162
		public const int TVM_EXPAND = 4354;

		// Token: 0x0400048B RID: 1163
		public const int TVE_COLLAPSE = 1;

		// Token: 0x0400048C RID: 1164
		public const int TVE_EXPAND = 2;

		// Token: 0x0400048D RID: 1165
		public const int TVM_GETITEMRECT = 4356;

		// Token: 0x0400048E RID: 1166
		public const int TVM_GETINDENT = 4358;

		// Token: 0x0400048F RID: 1167
		public const int TVM_SETINDENT = 4359;

		// Token: 0x04000490 RID: 1168
		public const int TVM_SETIMAGELIST = 4361;

		// Token: 0x04000491 RID: 1169
		public const int TVM_GETNEXTITEM = 4362;

		// Token: 0x04000492 RID: 1170
		public const int TVGN_NEXT = 1;

		// Token: 0x04000493 RID: 1171
		public const int TVGN_PREVIOUS = 2;

		// Token: 0x04000494 RID: 1172
		public const int TVGN_FIRSTVISIBLE = 5;

		// Token: 0x04000495 RID: 1173
		public const int TVGN_NEXTVISIBLE = 6;

		// Token: 0x04000496 RID: 1174
		public const int TVGN_PREVIOUSVISIBLE = 7;

		// Token: 0x04000497 RID: 1175
		public const int TVGN_CARET = 9;

		// Token: 0x04000498 RID: 1176
		public const int TVM_SELECTITEM = 4363;

		// Token: 0x04000499 RID: 1177
		public const int TVM_GETITEMA = 4364;

		// Token: 0x0400049A RID: 1178
		public const int TVM_GETITEMW = 4414;

		// Token: 0x0400049B RID: 1179
		public const int TVM_SETITEMA = 4365;

		// Token: 0x0400049C RID: 1180
		public const int TVM_SETITEMW = 4415;

		// Token: 0x0400049D RID: 1181
		public const int TVM_EDITLABELA = 4366;

		// Token: 0x0400049E RID: 1182
		public const int TVM_EDITLABELW = 4417;

		// Token: 0x0400049F RID: 1183
		public const int TVM_GETEDITCONTROL = 4367;

		// Token: 0x040004A0 RID: 1184
		public const int TVM_GETVISIBLECOUNT = 4368;

		// Token: 0x040004A1 RID: 1185
		public const int TVM_HITTEST = 4369;

		// Token: 0x040004A2 RID: 1186
		public const int TVM_ENSUREVISIBLE = 4372;

		// Token: 0x040004A3 RID: 1187
		public const int TVM_ENDEDITLABELNOW = 4374;

		// Token: 0x040004A4 RID: 1188
		public const int TVM_GETISEARCHSTRINGA = 4375;

		// Token: 0x040004A5 RID: 1189
		public const int TVM_GETISEARCHSTRINGW = 4416;

		// Token: 0x040004A6 RID: 1190
		public const int TVM_SETITEMHEIGHT = 4379;

		// Token: 0x040004A7 RID: 1191
		public const int TVM_GETITEMHEIGHT = 4380;

		// Token: 0x040004A8 RID: 1192
		public const int TVN_SELCHANGINGA = -401;

		// Token: 0x040004A9 RID: 1193
		public const int TVN_SELCHANGINGW = -450;

		// Token: 0x040004AA RID: 1194
		public const int TVN_GETINFOTIPA = -413;

		// Token: 0x040004AB RID: 1195
		public const int TVN_GETINFOTIPW = -414;

		// Token: 0x040004AC RID: 1196
		public const int TVN_SELCHANGEDA = -402;

		// Token: 0x040004AD RID: 1197
		public const int TVN_SELCHANGEDW = -451;

		// Token: 0x040004AE RID: 1198
		public const int TVC_UNKNOWN = 0;

		// Token: 0x040004AF RID: 1199
		public const int TVC_BYMOUSE = 1;

		// Token: 0x040004B0 RID: 1200
		public const int TVC_BYKEYBOARD = 2;

		// Token: 0x040004B1 RID: 1201
		public const int TVN_GETDISPINFOA = -403;

		// Token: 0x040004B2 RID: 1202
		public const int TVN_GETDISPINFOW = -452;

		// Token: 0x040004B3 RID: 1203
		public const int TVN_SETDISPINFOA = -404;

		// Token: 0x040004B4 RID: 1204
		public const int TVN_SETDISPINFOW = -453;

		// Token: 0x040004B5 RID: 1205
		public const int TVN_ITEMEXPANDINGA = -405;

		// Token: 0x040004B6 RID: 1206
		public const int TVN_ITEMEXPANDINGW = -454;

		// Token: 0x040004B7 RID: 1207
		public const int TVN_ITEMEXPANDEDA = -406;

		// Token: 0x040004B8 RID: 1208
		public const int TVN_ITEMEXPANDEDW = -455;

		// Token: 0x040004B9 RID: 1209
		public const int TVN_BEGINDRAGA = -407;

		// Token: 0x040004BA RID: 1210
		public const int TVN_BEGINDRAGW = -456;

		// Token: 0x040004BB RID: 1211
		public const int TVN_BEGINRDRAGA = -408;

		// Token: 0x040004BC RID: 1212
		public const int TVN_BEGINRDRAGW = -457;

		// Token: 0x040004BD RID: 1213
		public const int TVN_BEGINLABELEDITA = -410;

		// Token: 0x040004BE RID: 1214
		public const int TVN_BEGINLABELEDITW = -459;

		// Token: 0x040004BF RID: 1215
		public const int TVN_ENDLABELEDITA = -411;

		// Token: 0x040004C0 RID: 1216
		public const int TVN_ENDLABELEDITW = -460;

		// Token: 0x040004C1 RID: 1217
		public const int TCS_BOTTOM = 2;

		// Token: 0x040004C2 RID: 1218
		public const int TCS_RIGHT = 2;

		// Token: 0x040004C3 RID: 1219
		public const int TCS_FLATBUTTONS = 8;

		// Token: 0x040004C4 RID: 1220
		public const int TCS_HOTTRACK = 64;

		// Token: 0x040004C5 RID: 1221
		public const int TCS_VERTICAL = 128;

		// Token: 0x040004C6 RID: 1222
		public const int TCS_TABS = 0;

		// Token: 0x040004C7 RID: 1223
		public const int TCS_BUTTONS = 256;

		// Token: 0x040004C8 RID: 1224
		public const int TCS_MULTILINE = 512;

		// Token: 0x040004C9 RID: 1225
		public const int TCS_RIGHTJUSTIFY = 0;

		// Token: 0x040004CA RID: 1226
		public const int TCS_FIXEDWIDTH = 1024;

		// Token: 0x040004CB RID: 1227
		public const int TCS_RAGGEDRIGHT = 2048;

		// Token: 0x040004CC RID: 1228
		public const int TCS_OWNERDRAWFIXED = 8192;

		// Token: 0x040004CD RID: 1229
		public const int TCS_TOOLTIPS = 16384;

		// Token: 0x040004CE RID: 1230
		public const int TCM_SETIMAGELIST = 4867;

		// Token: 0x040004CF RID: 1231
		public const int TCIF_TEXT = 1;

		// Token: 0x040004D0 RID: 1232
		public const int TCIF_IMAGE = 2;

		// Token: 0x040004D1 RID: 1233
		public const int TCM_GETITEMA = 4869;

		// Token: 0x040004D2 RID: 1234
		public const int TCM_GETITEMW = 4924;

		// Token: 0x040004D3 RID: 1235
		public const int TCM_SETITEMA = 4870;

		// Token: 0x040004D4 RID: 1236
		public const int TCM_SETITEMW = 4925;

		// Token: 0x040004D5 RID: 1237
		public const int TCM_INSERTITEMA = 4871;

		// Token: 0x040004D6 RID: 1238
		public const int TCM_INSERTITEMW = 4926;

		// Token: 0x040004D7 RID: 1239
		public const int TCM_DELETEITEM = 4872;

		// Token: 0x040004D8 RID: 1240
		public const int TCM_DELETEALLITEMS = 4873;

		// Token: 0x040004D9 RID: 1241
		public const int TCM_GETITEMRECT = 4874;

		// Token: 0x040004DA RID: 1242
		public const int TCM_GETCURSEL = 4875;

		// Token: 0x040004DB RID: 1243
		public const int TCM_SETCURSEL = 4876;

		// Token: 0x040004DC RID: 1244
		public const int TCM_ADJUSTRECT = 4904;

		// Token: 0x040004DD RID: 1245
		public const int TCM_SETITEMSIZE = 4905;

		// Token: 0x040004DE RID: 1246
		public const int TCM_SETPADDING = 4907;

		// Token: 0x040004DF RID: 1247
		public const int TCM_GETROWCOUNT = 4908;

		// Token: 0x040004E0 RID: 1248
		public const int TCM_GETTOOLTIPS = 4909;

		// Token: 0x040004E1 RID: 1249
		public const int TCM_SETTOOLTIPS = 4910;

		// Token: 0x040004E2 RID: 1250
		public const int TCN_SELCHANGE = -551;

		// Token: 0x040004E3 RID: 1251
		public const int TCN_SELCHANGING = -552;

		// Token: 0x040004E4 RID: 1252
		public const int TBSTYLE_WRAPPABLE = 512;

		// Token: 0x040004E5 RID: 1253
		public const int TVM_SETBKCOLOR = 4381;

		// Token: 0x040004E6 RID: 1254
		public const int TVM_SETTEXTCOLOR = 4382;

		// Token: 0x040004E7 RID: 1255
		public const int TYMED_NULL = 0;

		// Token: 0x040004E8 RID: 1256
		public const int TVM_GETLINECOLOR = 4393;

		// Token: 0x040004E9 RID: 1257
		public const int TVM_SETLINECOLOR = 4392;

		// Token: 0x040004EA RID: 1258
		public const int TVM_SETTOOLTIPS = 4376;

		// Token: 0x040004EB RID: 1259
		public const int TVSIL_STATE = 2;

		// Token: 0x040004EC RID: 1260
		public const int TVM_SORTCHILDRENCB = 4373;

		// Token: 0x040004ED RID: 1261
		public const int UIS_SET = 1;

		// Token: 0x040004EE RID: 1262
		public const int UIS_CLEAR = 2;

		// Token: 0x040004EF RID: 1263
		public const int UIS_INITIALIZE = 3;

		// Token: 0x040004F0 RID: 1264
		public const int UISF_HIDEFOCUS = 1;

		// Token: 0x040004F1 RID: 1265
		public const int UISF_HIDEACCEL = 2;

		// Token: 0x040004F2 RID: 1266
		public const int UISF_ACTIVE = 4;

		// Token: 0x040004F3 RID: 1267
		public const int VK_TAB = 9;

		// Token: 0x040004F4 RID: 1268
		public const int VK_SHIFT = 16;

		// Token: 0x040004F5 RID: 1269
		public const int VK_CONTROL = 17;

		// Token: 0x040004F6 RID: 1270
		public const int VK_MENU = 18;

		// Token: 0x040004F7 RID: 1271
		public const int WH_JOURNALPLAYBACK = 1;

		// Token: 0x040004F8 RID: 1272
		public const int WH_GETMESSAGE = 3;

		// Token: 0x040004F9 RID: 1273
		public const int WH_MOUSE = 7;

		// Token: 0x040004FA RID: 1274
		public const int WSF_VISIBLE = 1;

		// Token: 0x040004FB RID: 1275
		public const int WA_INACTIVE = 0;

		// Token: 0x040004FC RID: 1276
		public const int WA_ACTIVE = 1;

		// Token: 0x040004FD RID: 1277
		public const int WA_CLICKACTIVE = 2;

		// Token: 0x040004FE RID: 1278
		public const int WHEEL_DELTA = 120;

		// Token: 0x040004FF RID: 1279
		public const int WM_REFLECT = 8192;

		// Token: 0x04000500 RID: 1280
		public const int WM_CHOOSEFONT_GETLOGFONT = 1025;

		// Token: 0x04000501 RID: 1281
		public const int WS_OVERLAPPED = 0;

		// Token: 0x04000502 RID: 1282
		public const int WS_POPUP = -2147483648;

		// Token: 0x04000503 RID: 1283
		public const int WS_CHILD = 1073741824;

		// Token: 0x04000504 RID: 1284
		public const int WS_MINIMIZE = 536870912;

		// Token: 0x04000505 RID: 1285
		public const int WS_VISIBLE = 268435456;

		// Token: 0x04000506 RID: 1286
		public const int WS_DISABLED = 134217728;

		// Token: 0x04000507 RID: 1287
		public const int WS_CLIPSIBLINGS = 67108864;

		// Token: 0x04000508 RID: 1288
		public const int WS_CLIPCHILDREN = 33554432;

		// Token: 0x04000509 RID: 1289
		public const int WS_MAXIMIZE = 16777216;

		// Token: 0x0400050A RID: 1290
		public const int WS_CAPTION = 12582912;

		// Token: 0x0400050B RID: 1291
		public const int WS_BORDER = 8388608;

		// Token: 0x0400050C RID: 1292
		public const int WS_DLGFRAME = 4194304;

		// Token: 0x0400050D RID: 1293
		public const int WS_VSCROLL = 2097152;

		// Token: 0x0400050E RID: 1294
		public const int WS_HSCROLL = 1048576;

		// Token: 0x0400050F RID: 1295
		public const int WS_SYSMENU = 524288;

		// Token: 0x04000510 RID: 1296
		public const int WS_THICKFRAME = 262144;

		// Token: 0x04000511 RID: 1297
		public const int WS_TABSTOP = 65536;

		// Token: 0x04000512 RID: 1298
		public const int WS_MINIMIZEBOX = 131072;

		// Token: 0x04000513 RID: 1299
		public const int WS_MAXIMIZEBOX = 65536;

		// Token: 0x04000514 RID: 1300
		public const int WS_EX_DLGMODALFRAME = 1;

		// Token: 0x04000515 RID: 1301
		public const int WS_EX_TRANSPARENT = 32;

		// Token: 0x04000516 RID: 1302
		public const int WS_EX_MDICHILD = 64;

		// Token: 0x04000517 RID: 1303
		public const int WS_EX_TOOLWINDOW = 128;

		// Token: 0x04000518 RID: 1304
		public const int WS_EX_WINDOWEDGE = 256;

		// Token: 0x04000519 RID: 1305
		public const int WS_EX_CLIENTEDGE = 512;

		// Token: 0x0400051A RID: 1306
		public const int WS_EX_CONTEXTHELP = 1024;

		// Token: 0x0400051B RID: 1307
		public const int WS_EX_RIGHT = 4096;

		// Token: 0x0400051C RID: 1308
		public const int WS_EX_LEFT = 0;

		// Token: 0x0400051D RID: 1309
		public const int WS_EX_RTLREADING = 8192;

		// Token: 0x0400051E RID: 1310
		public const int WS_EX_LEFTSCROLLBAR = 16384;

		// Token: 0x0400051F RID: 1311
		public const int WS_EX_CONTROLPARENT = 65536;

		// Token: 0x04000520 RID: 1312
		public const int WS_EX_STATICEDGE = 131072;

		// Token: 0x04000521 RID: 1313
		public const int WS_EX_APPWINDOW = 262144;

		// Token: 0x04000522 RID: 1314
		public const int WS_EX_LAYERED = 524288;

		// Token: 0x04000523 RID: 1315
		public const int WS_EX_TOPMOST = 8;

		// Token: 0x04000524 RID: 1316
		public const int WS_EX_LAYOUTRTL = 4194304;

		// Token: 0x04000525 RID: 1317
		public const int WS_EX_NOINHERITLAYOUT = 1048576;

		// Token: 0x04000526 RID: 1318
		public const int WS_EX_COMPOSITED = 33554432;

		// Token: 0x04000527 RID: 1319
		public const int WPF_SETMINPOSITION = 1;

		// Token: 0x04000528 RID: 1320
		public const int WPF_RESTORETOMAXIMIZED = 2;

		// Token: 0x04000529 RID: 1321
		public const int WHITE_BRUSH = 0;

		// Token: 0x0400052A RID: 1322
		public const int NULL_BRUSH = 5;

		// Token: 0x0400052B RID: 1323
		public const int XBUTTON1 = 1;

		// Token: 0x0400052C RID: 1324
		public const int XBUTTON2 = 2;

		// Token: 0x0400052D RID: 1325
		public const int CDN_FIRST = -601;

		// Token: 0x0400052E RID: 1326
		public const int CDN_INITDONE = -601;

		// Token: 0x0400052F RID: 1327
		public const int CDN_SELCHANGE = -602;

		// Token: 0x04000530 RID: 1328
		public const int CDN_SHAREVIOLATION = -604;

		// Token: 0x04000531 RID: 1329
		public const int CDN_FILEOK = -606;

		// Token: 0x04000532 RID: 1330
		public const int CDM_FIRST = 1124;

		// Token: 0x04000533 RID: 1331
		public const int CDM_GETSPEC = 1124;

		// Token: 0x04000534 RID: 1332
		public const int CDM_GETFILEPATH = 1125;

		// Token: 0x04000535 RID: 1333
		public const int DWL_MSGRESULT = 0;

		// Token: 0x04000536 RID: 1334
		public const int PBT_APMPOWERSTATUSCHANGE = 10;

		// Token: 0x04000537 RID: 1335
		public const int EVENT_SYSTEM_MOVESIZESTART = 10;

		// Token: 0x04000538 RID: 1336
		public const int EVENT_SYSTEM_MOVESIZEEND = 11;

		// Token: 0x04000539 RID: 1337
		public const int EVENT_OBJECT_STATECHANGE = 32778;

		// Token: 0x0400053A RID: 1338
		public const int EVENT_OBJECT_FOCUS = 32773;

		// Token: 0x0400053B RID: 1339
		public const int OBJID_CLIENT = -4;

		// Token: 0x0400053C RID: 1340
		public const int WINEVENT_OUTOFCONTEXT = 0;

		// Token: 0x0400053D RID: 1341
		public const uint RIDI_DEVICEINFO = 536870923U;

		// Token: 0x0400053E RID: 1342
		public const uint RIM_TYPEHID = 2U;

		// Token: 0x0400053F RID: 1343
		public const ushort HID_USAGE_PAGE_DIGITIZER = 13;

		// Token: 0x04000540 RID: 1344
		public const ushort HID_USAGE_DIGITIZER_DIGITIZER = 1;

		// Token: 0x04000541 RID: 1345
		public const ushort HID_USAGE_DIGITIZER_PEN = 2;

		// Token: 0x04000542 RID: 1346
		public const ushort HID_USAGE_DIGITIZER_LIGHTPEN = 3;

		// Token: 0x04000543 RID: 1347
		public const ushort HID_USAGE_DIGITIZER_TOUCHSCREEN = 4;

		// Token: 0x04000544 RID: 1348
		public const int AC_SRC_OVER = 0;

		// Token: 0x04000545 RID: 1349
		public const int ULW_COLORKEY = 1;

		// Token: 0x04000546 RID: 1350
		public const int ULW_ALPHA = 2;

		// Token: 0x04000547 RID: 1351
		public const int ULW_OPAQUE = 4;

		// Token: 0x04000548 RID: 1352
		public static readonly IntPtr WTS_CURRENT_SERVER_HANDLE = IntPtr.Zero;

		// Token: 0x04000549 RID: 1353
		public const int WTS_CURRENT_SESSION = -1;

		// Token: 0x0400054A RID: 1354
		internal static readonly DpiAwarenessContextHandle DPI_AWARENESS_CONTEXT_UNAWARE = DpiAwarenessContextHandle.DPI_AWARENESS_CONTEXT_UNAWARE;

		// Token: 0x0400054B RID: 1355
		internal static readonly DpiAwarenessContextHandle DPI_AWARENESS_CONTEXT_SYSTEM_AWARE = DpiAwarenessContextHandle.DPI_AWARENESS_CONTEXT_SYSTEM_AWARE;

		// Token: 0x0400054C RID: 1356
		internal static readonly DpiAwarenessContextHandle DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE = DpiAwarenessContextHandle.DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE;

		// Token: 0x0400054D RID: 1357
		internal static readonly DpiAwarenessContextHandle DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 = DpiAwarenessContextHandle.DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2;

		// Token: 0x0400054E RID: 1358
		public const int FEATURE_OBJECT_CACHING = 0;

		// Token: 0x0400054F RID: 1359
		public const int FEATURE_ZONE_ELEVATION = 1;

		// Token: 0x04000550 RID: 1360
		public const int FEATURE_MIME_HANDLING = 2;

		// Token: 0x04000551 RID: 1361
		public const int FEATURE_MIME_SNIFFING = 3;

		// Token: 0x04000552 RID: 1362
		public const int FEATURE_WINDOW_RESTRICTIONS = 4;

		// Token: 0x04000553 RID: 1363
		public const int FEATURE_WEBOC_POPUPMANAGEMENT = 5;

		// Token: 0x04000554 RID: 1364
		public const int FEATURE_BEHAVIORS = 6;

		// Token: 0x04000555 RID: 1365
		public const int FEATURE_DISABLE_MK_PROTOCOL = 7;

		// Token: 0x04000556 RID: 1366
		public const int FEATURE_LOCALMACHINE_LOCKDOWN = 8;

		// Token: 0x04000557 RID: 1367
		public const int FEATURE_SECURITYBAND = 9;

		// Token: 0x04000558 RID: 1368
		public const int FEATURE_RESTRICT_ACTIVEXINSTALL = 10;

		// Token: 0x04000559 RID: 1369
		public const int FEATURE_VALIDATE_NAVIGATE_URL = 11;

		// Token: 0x0400055A RID: 1370
		public const int FEATURE_RESTRICT_FILEDOWNLOAD = 12;

		// Token: 0x0400055B RID: 1371
		public const int FEATURE_ADDON_MANAGEMENT = 13;

		// Token: 0x0400055C RID: 1372
		public const int FEATURE_PROTOCOL_LOCKDOWN = 14;

		// Token: 0x0400055D RID: 1373
		public const int FEATURE_HTTP_USERNAME_PASSWORD_DISABLE = 15;

		// Token: 0x0400055E RID: 1374
		public const int FEATURE_SAFE_BINDTOOBJECT = 16;

		// Token: 0x0400055F RID: 1375
		public const int FEATURE_UNC_SAVEDFILECHECK = 17;

		// Token: 0x04000560 RID: 1376
		public const int FEATURE_GET_URL_DOM_FILEPATH_UNENCODED = 18;

		// Token: 0x04000561 RID: 1377
		public const int FEATURE_TABBED_BROWSING = 19;

		// Token: 0x04000562 RID: 1378
		public const int FEATURE_SSLUX = 20;

		// Token: 0x04000563 RID: 1379
		public const int FEATURE_DISABLE_NAVIGATION_SOUNDS = 21;

		// Token: 0x04000564 RID: 1380
		public const int FEATURE_DISABLE_LEGACY_COMPRESSION = 22;

		// Token: 0x04000565 RID: 1381
		public const int FEATURE_FORCE_ADDR_AND_STATUS = 23;

		// Token: 0x04000566 RID: 1382
		public const int FEATURE_XMLHTTP = 24;

		// Token: 0x04000567 RID: 1383
		public const int FEATURE_DISABLE_TELNET_PROTOCOL = 25;

		// Token: 0x04000568 RID: 1384
		public const int FEATURE_FEEDS = 26;

		// Token: 0x04000569 RID: 1385
		public const int FEATURE_BLOCK_INPUT_PROMPTS = 27;

		// Token: 0x0400056A RID: 1386
		public const int GET_FEATURE_FROM_PROCESS = 2;

		// Token: 0x0400056B RID: 1387
		public const int SET_FEATURE_ON_PROCESS = 2;

		// Token: 0x0400056C RID: 1388
		public const int URLZONE_LOCAL_MACHINE = 0;

		// Token: 0x0400056D RID: 1389
		public const int URLZONE_INTRANET = 1;

		// Token: 0x0400056E RID: 1390
		public const int URLZONE_TRUSTED = 2;

		// Token: 0x0400056F RID: 1391
		public const int URLZONE_INTERNET = 3;

		// Token: 0x04000570 RID: 1392
		public const int URLZONE_UNTRUSTED = 4;

		// Token: 0x04000571 RID: 1393
		public const byte URLPOLICY_ALLOW = 0;

		// Token: 0x04000572 RID: 1394
		public const byte URLPOLICY_QUERY = 1;

		// Token: 0x04000573 RID: 1395
		public const byte URLPOLICY_DISALLOW = 3;

		// Token: 0x04000574 RID: 1396
		public const int URLACTION_FEATURE_ZONE_ELEVATION = 8449;

		// Token: 0x04000575 RID: 1397
		public const int PUAF_NOUI = 1;

		// Token: 0x04000576 RID: 1398
		public const int MUTZ_NOSAVEDFILECHECK = 1;

		// Token: 0x04000577 RID: 1399
		public const int SIZE_RESTORED = 0;

		// Token: 0x04000578 RID: 1400
		public const int SIZE_MINIMIZED = 1;

		// Token: 0x04000579 RID: 1401
		public const int WS_EX_NOACTIVATE = 134217728;

		// Token: 0x0400057A RID: 1402
		public const int VK_LSHIFT = 160;

		// Token: 0x0400057B RID: 1403
		public const int VK_RMENU = 165;

		// Token: 0x0400057C RID: 1404
		public const int VK_LMENU = 164;

		// Token: 0x0400057D RID: 1405
		public const int VK_LCONTROL = 162;

		// Token: 0x0400057E RID: 1406
		public const int VK_RCONTROL = 163;

		// Token: 0x0400057F RID: 1407
		public const int VK_LBUTTON = 1;

		// Token: 0x04000580 RID: 1408
		public const int VK_RBUTTON = 2;

		// Token: 0x04000581 RID: 1409
		public const int VK_MBUTTON = 4;

		// Token: 0x04000582 RID: 1410
		public const int VK_XBUTTON1 = 5;

		// Token: 0x04000583 RID: 1411
		public const int VK_XBUTTON2 = 6;

		// Token: 0x04000584 RID: 1412
		public const int PM_QS_SENDMESSAGE = 4194304;

		// Token: 0x04000585 RID: 1413
		public const int PM_QS_POSTMESSAGE = 9961472;

		// Token: 0x04000586 RID: 1414
		public const int MWMO_WAITALL = 1;

		// Token: 0x04000587 RID: 1415
		public const int MWMO_ALERTABLE = 2;

		// Token: 0x04000588 RID: 1416
		public const int MWMO_INPUTAVAILABLE = 4;

		// Token: 0x04000589 RID: 1417
		public static IntPtr HWND_MESSAGE = new IntPtr(-3);

		// Token: 0x0400058A RID: 1418
		internal const uint DELETE = 65536U;

		// Token: 0x0400058B RID: 1419
		internal const uint READ_CONTROL = 131072U;

		// Token: 0x0400058C RID: 1420
		internal const uint WRITE_DAC = 262144U;

		// Token: 0x0400058D RID: 1421
		internal const uint WRITE_OWNER = 524288U;

		// Token: 0x0400058E RID: 1422
		internal const uint SYNCHRONIZE = 1048576U;

		// Token: 0x0400058F RID: 1423
		internal const uint STANDARD_RIGHTS_REQUIRED = 983040U;

		// Token: 0x04000590 RID: 1424
		internal const uint STANDARD_RIGHTS_READ = 131072U;

		// Token: 0x04000591 RID: 1425
		internal const uint STANDARD_RIGHTS_WRITE = 131072U;

		// Token: 0x04000592 RID: 1426
		internal const uint STANDARD_RIGHTS_EXECUTE = 131072U;

		// Token: 0x04000593 RID: 1427
		internal const uint STANDARD_RIGHTS_ALL = 2031616U;

		// Token: 0x04000594 RID: 1428
		internal const uint SPECIFIC_RIGHTS_ALL = 65535U;

		// Token: 0x04000595 RID: 1429
		internal const uint ACCESS_SYSTEM_SECURITY = 16777216U;

		// Token: 0x04000596 RID: 1430
		internal const uint MAXIMUM_ALLOWED = 33554432U;

		// Token: 0x04000597 RID: 1431
		internal const uint GENERIC_READ = 2147483648U;

		// Token: 0x04000598 RID: 1432
		internal const uint GENERIC_WRITE = 1073741824U;

		// Token: 0x04000599 RID: 1433
		internal const uint GENERIC_EXECUTE = 536870912U;

		// Token: 0x0400059A RID: 1434
		internal const uint GENERIC_ALL = 268435456U;

		// Token: 0x0400059B RID: 1435
		internal const uint FILE_READ_DATA = 1U;

		// Token: 0x0400059C RID: 1436
		internal const uint FILE_LIST_DIRECTORY = 1U;

		// Token: 0x0400059D RID: 1437
		internal const uint FILE_WRITE_DATA = 2U;

		// Token: 0x0400059E RID: 1438
		internal const uint FILE_ADD_FILE = 2U;

		// Token: 0x0400059F RID: 1439
		internal const uint FILE_APPEND_DATA = 4U;

		// Token: 0x040005A0 RID: 1440
		internal const uint FILE_ADD_SUBDIRECTORY = 4U;

		// Token: 0x040005A1 RID: 1441
		internal const uint FILE_CREATE_PIPE_INSTANCE = 4U;

		// Token: 0x040005A2 RID: 1442
		internal const uint FILE_READ_EA = 8U;

		// Token: 0x040005A3 RID: 1443
		internal const uint FILE_WRITE_EA = 16U;

		// Token: 0x040005A4 RID: 1444
		internal const uint FILE_EXECUTE = 32U;

		// Token: 0x040005A5 RID: 1445
		internal const uint FILE_TRAVERSE = 32U;

		// Token: 0x040005A6 RID: 1446
		internal const uint FILE_DELETE_CHILD = 64U;

		// Token: 0x040005A7 RID: 1447
		internal const uint FILE_READ_ATTRIBUTES = 128U;

		// Token: 0x040005A8 RID: 1448
		internal const uint FILE_WRITE_ATTRIBUTES = 256U;

		// Token: 0x040005A9 RID: 1449
		internal const uint FILE_ALL_ACCESS = 2032127U;

		// Token: 0x040005AA RID: 1450
		internal const uint FILE_GENERIC_READ = 1179785U;

		// Token: 0x040005AB RID: 1451
		internal const uint FILE_GENERIC_WRITE = 1179926U;

		// Token: 0x040005AC RID: 1452
		internal const uint FILE_GENERIC_EXECUTE = 1179808U;

		// Token: 0x040005AD RID: 1453
		internal const uint FILE_SHARE_READ = 1U;

		// Token: 0x040005AE RID: 1454
		internal const uint FILE_SHARE_WRITE = 2U;

		// Token: 0x040005AF RID: 1455
		internal const uint FILE_SHARE_DELETE = 4U;

		// Token: 0x040005B0 RID: 1456
		internal const int ERROR_ALREADY_EXISTS = 183;

		// Token: 0x040005B1 RID: 1457
		internal const int OPEN_EXISTING = 3;

		// Token: 0x040005B2 RID: 1458
		internal const int PAGE_READONLY = 2;

		// Token: 0x040005B3 RID: 1459
		internal const int SECTION_MAP_READ = 4;

		// Token: 0x040005B4 RID: 1460
		internal const int FILE_ATTRIBUTE_NORMAL = 128;

		// Token: 0x040005B5 RID: 1461
		internal const int FILE_ATTRIBUTE_TEMPORARY = 256;

		// Token: 0x040005B6 RID: 1462
		internal const int FILE_FLAG_DELETE_ON_CLOSE = 67108864;

		// Token: 0x040005B7 RID: 1463
		internal const int CREATE_ALWAYS = 2;

		// Token: 0x040005B8 RID: 1464
		internal const int PROCESS_ALL_ACCESS = 2035711;

		// Token: 0x040005B9 RID: 1465
		public const int QS_EVENT = 8192;

		// Token: 0x040005BA RID: 1466
		public const int VK_CANCEL = 3;

		// Token: 0x040005BB RID: 1467
		public const int VK_BACK = 8;

		// Token: 0x040005BC RID: 1468
		public const int VK_CLEAR = 12;

		// Token: 0x040005BD RID: 1469
		public const int VK_RETURN = 13;

		// Token: 0x040005BE RID: 1470
		public const int VK_PAUSE = 19;

		// Token: 0x040005BF RID: 1471
		public const int VK_CAPITAL = 20;

		// Token: 0x040005C0 RID: 1472
		public const int VK_KANA = 21;

		// Token: 0x040005C1 RID: 1473
		public const int VK_HANGEUL = 21;

		// Token: 0x040005C2 RID: 1474
		public const int VK_HANGUL = 21;

		// Token: 0x040005C3 RID: 1475
		public const int VK_JUNJA = 23;

		// Token: 0x040005C4 RID: 1476
		public const int VK_FINAL = 24;

		// Token: 0x040005C5 RID: 1477
		public const int VK_HANJA = 25;

		// Token: 0x040005C6 RID: 1478
		public const int VK_KANJI = 25;

		// Token: 0x040005C7 RID: 1479
		public const int VK_ESCAPE = 27;

		// Token: 0x040005C8 RID: 1480
		public const int VK_CONVERT = 28;

		// Token: 0x040005C9 RID: 1481
		public const int VK_NONCONVERT = 29;

		// Token: 0x040005CA RID: 1482
		public const int VK_ACCEPT = 30;

		// Token: 0x040005CB RID: 1483
		public const int VK_MODECHANGE = 31;

		// Token: 0x040005CC RID: 1484
		public const int VK_SPACE = 32;

		// Token: 0x040005CD RID: 1485
		public const int VK_PRIOR = 33;

		// Token: 0x040005CE RID: 1486
		public const int VK_NEXT = 34;

		// Token: 0x040005CF RID: 1487
		public const int VK_END = 35;

		// Token: 0x040005D0 RID: 1488
		public const int VK_HOME = 36;

		// Token: 0x040005D1 RID: 1489
		public const int VK_LEFT = 37;

		// Token: 0x040005D2 RID: 1490
		public const int VK_UP = 38;

		// Token: 0x040005D3 RID: 1491
		public const int VK_RIGHT = 39;

		// Token: 0x040005D4 RID: 1492
		public const int VK_DOWN = 40;

		// Token: 0x040005D5 RID: 1493
		public const int VK_SELECT = 41;

		// Token: 0x040005D6 RID: 1494
		public const int VK_PRINT = 42;

		// Token: 0x040005D7 RID: 1495
		public const int VK_EXECUTE = 43;

		// Token: 0x040005D8 RID: 1496
		public const int VK_SNAPSHOT = 44;

		// Token: 0x040005D9 RID: 1497
		public const int VK_INSERT = 45;

		// Token: 0x040005DA RID: 1498
		public const int VK_DELETE = 46;

		// Token: 0x040005DB RID: 1499
		public const int VK_HELP = 47;

		// Token: 0x040005DC RID: 1500
		public const int VK_0 = 48;

		// Token: 0x040005DD RID: 1501
		public const int VK_1 = 49;

		// Token: 0x040005DE RID: 1502
		public const int VK_2 = 50;

		// Token: 0x040005DF RID: 1503
		public const int VK_3 = 51;

		// Token: 0x040005E0 RID: 1504
		public const int VK_4 = 52;

		// Token: 0x040005E1 RID: 1505
		public const int VK_5 = 53;

		// Token: 0x040005E2 RID: 1506
		public const int VK_6 = 54;

		// Token: 0x040005E3 RID: 1507
		public const int VK_7 = 55;

		// Token: 0x040005E4 RID: 1508
		public const int VK_8 = 56;

		// Token: 0x040005E5 RID: 1509
		public const int VK_9 = 57;

		// Token: 0x040005E6 RID: 1510
		public const int VK_A = 65;

		// Token: 0x040005E7 RID: 1511
		public const int VK_B = 66;

		// Token: 0x040005E8 RID: 1512
		public const int VK_C = 67;

		// Token: 0x040005E9 RID: 1513
		public const int VK_D = 68;

		// Token: 0x040005EA RID: 1514
		public const int VK_E = 69;

		// Token: 0x040005EB RID: 1515
		public const int VK_F = 70;

		// Token: 0x040005EC RID: 1516
		public const int VK_G = 71;

		// Token: 0x040005ED RID: 1517
		public const int VK_H = 72;

		// Token: 0x040005EE RID: 1518
		public const int VK_I = 73;

		// Token: 0x040005EF RID: 1519
		public const int VK_J = 74;

		// Token: 0x040005F0 RID: 1520
		public const int VK_K = 75;

		// Token: 0x040005F1 RID: 1521
		public const int VK_L = 76;

		// Token: 0x040005F2 RID: 1522
		public const int VK_M = 77;

		// Token: 0x040005F3 RID: 1523
		public const int VK_N = 78;

		// Token: 0x040005F4 RID: 1524
		public const int VK_O = 79;

		// Token: 0x040005F5 RID: 1525
		public const int VK_P = 80;

		// Token: 0x040005F6 RID: 1526
		public const int VK_Q = 81;

		// Token: 0x040005F7 RID: 1527
		public const int VK_R = 82;

		// Token: 0x040005F8 RID: 1528
		public const int VK_S = 83;

		// Token: 0x040005F9 RID: 1529
		public const int VK_T = 84;

		// Token: 0x040005FA RID: 1530
		public const int VK_U = 85;

		// Token: 0x040005FB RID: 1531
		public const int VK_V = 86;

		// Token: 0x040005FC RID: 1532
		public const int VK_W = 87;

		// Token: 0x040005FD RID: 1533
		public const int VK_X = 88;

		// Token: 0x040005FE RID: 1534
		public const int VK_Y = 89;

		// Token: 0x040005FF RID: 1535
		public const int VK_Z = 90;

		// Token: 0x04000600 RID: 1536
		public const int VK_LWIN = 91;

		// Token: 0x04000601 RID: 1537
		public const int VK_RWIN = 92;

		// Token: 0x04000602 RID: 1538
		public const int VK_APPS = 93;

		// Token: 0x04000603 RID: 1539
		public const int VK_POWER = 94;

		// Token: 0x04000604 RID: 1540
		public const int VK_SLEEP = 95;

		// Token: 0x04000605 RID: 1541
		public const int VK_NUMPAD0 = 96;

		// Token: 0x04000606 RID: 1542
		public const int VK_NUMPAD1 = 97;

		// Token: 0x04000607 RID: 1543
		public const int VK_NUMPAD2 = 98;

		// Token: 0x04000608 RID: 1544
		public const int VK_NUMPAD3 = 99;

		// Token: 0x04000609 RID: 1545
		public const int VK_NUMPAD4 = 100;

		// Token: 0x0400060A RID: 1546
		public const int VK_NUMPAD5 = 101;

		// Token: 0x0400060B RID: 1547
		public const int VK_NUMPAD6 = 102;

		// Token: 0x0400060C RID: 1548
		public const int VK_NUMPAD7 = 103;

		// Token: 0x0400060D RID: 1549
		public const int VK_NUMPAD8 = 104;

		// Token: 0x0400060E RID: 1550
		public const int VK_NUMPAD9 = 105;

		// Token: 0x0400060F RID: 1551
		public const int VK_MULTIPLY = 106;

		// Token: 0x04000610 RID: 1552
		public const int VK_ADD = 107;

		// Token: 0x04000611 RID: 1553
		public const int VK_SEPARATOR = 108;

		// Token: 0x04000612 RID: 1554
		public const int VK_SUBTRACT = 109;

		// Token: 0x04000613 RID: 1555
		public const int VK_DECIMAL = 110;

		// Token: 0x04000614 RID: 1556
		public const int VK_DIVIDE = 111;

		// Token: 0x04000615 RID: 1557
		public const int VK_F1 = 112;

		// Token: 0x04000616 RID: 1558
		public const int VK_F2 = 113;

		// Token: 0x04000617 RID: 1559
		public const int VK_F3 = 114;

		// Token: 0x04000618 RID: 1560
		public const int VK_F4 = 115;

		// Token: 0x04000619 RID: 1561
		public const int VK_F5 = 116;

		// Token: 0x0400061A RID: 1562
		public const int VK_F6 = 117;

		// Token: 0x0400061B RID: 1563
		public const int VK_F7 = 118;

		// Token: 0x0400061C RID: 1564
		public const int VK_F8 = 119;

		// Token: 0x0400061D RID: 1565
		public const int VK_F9 = 120;

		// Token: 0x0400061E RID: 1566
		public const int VK_F10 = 121;

		// Token: 0x0400061F RID: 1567
		public const int VK_F11 = 122;

		// Token: 0x04000620 RID: 1568
		public const int VK_F12 = 123;

		// Token: 0x04000621 RID: 1569
		public const int VK_F13 = 124;

		// Token: 0x04000622 RID: 1570
		public const int VK_F14 = 125;

		// Token: 0x04000623 RID: 1571
		public const int VK_F15 = 126;

		// Token: 0x04000624 RID: 1572
		public const int VK_F16 = 127;

		// Token: 0x04000625 RID: 1573
		public const int VK_F17 = 128;

		// Token: 0x04000626 RID: 1574
		public const int VK_F18 = 129;

		// Token: 0x04000627 RID: 1575
		public const int VK_F19 = 130;

		// Token: 0x04000628 RID: 1576
		public const int VK_F20 = 131;

		// Token: 0x04000629 RID: 1577
		public const int VK_F21 = 132;

		// Token: 0x0400062A RID: 1578
		public const int VK_F22 = 133;

		// Token: 0x0400062B RID: 1579
		public const int VK_F23 = 134;

		// Token: 0x0400062C RID: 1580
		public const int VK_F24 = 135;

		// Token: 0x0400062D RID: 1581
		public const int VK_NUMLOCK = 144;

		// Token: 0x0400062E RID: 1582
		public const int VK_SCROLL = 145;

		// Token: 0x0400062F RID: 1583
		public const int VK_RSHIFT = 161;

		// Token: 0x04000630 RID: 1584
		public const int VK_BROWSER_BACK = 166;

		// Token: 0x04000631 RID: 1585
		public const int VK_BROWSER_FORWARD = 167;

		// Token: 0x04000632 RID: 1586
		public const int VK_BROWSER_REFRESH = 168;

		// Token: 0x04000633 RID: 1587
		public const int VK_BROWSER_STOP = 169;

		// Token: 0x04000634 RID: 1588
		public const int VK_BROWSER_SEARCH = 170;

		// Token: 0x04000635 RID: 1589
		public const int VK_BROWSER_FAVORITES = 171;

		// Token: 0x04000636 RID: 1590
		public const int VK_BROWSER_HOME = 172;

		// Token: 0x04000637 RID: 1591
		public const int VK_VOLUME_MUTE = 173;

		// Token: 0x04000638 RID: 1592
		public const int VK_VOLUME_DOWN = 174;

		// Token: 0x04000639 RID: 1593
		public const int VK_VOLUME_UP = 175;

		// Token: 0x0400063A RID: 1594
		public const int VK_MEDIA_NEXT_TRACK = 176;

		// Token: 0x0400063B RID: 1595
		public const int VK_MEDIA_PREV_TRACK = 177;

		// Token: 0x0400063C RID: 1596
		public const int VK_MEDIA_STOP = 178;

		// Token: 0x0400063D RID: 1597
		public const int VK_MEDIA_PLAY_PAUSE = 179;

		// Token: 0x0400063E RID: 1598
		public const int VK_LAUNCH_MAIL = 180;

		// Token: 0x0400063F RID: 1599
		public const int VK_LAUNCH_MEDIA_SELECT = 181;

		// Token: 0x04000640 RID: 1600
		public const int VK_LAUNCH_APP1 = 182;

		// Token: 0x04000641 RID: 1601
		public const int VK_LAUNCH_APP2 = 183;

		// Token: 0x04000642 RID: 1602
		public const int VK_PROCESSKEY = 229;

		// Token: 0x04000643 RID: 1603
		public const int VK_PACKET = 231;

		// Token: 0x04000644 RID: 1604
		public const int VK_ATTN = 246;

		// Token: 0x04000645 RID: 1605
		public const int VK_CRSEL = 247;

		// Token: 0x04000646 RID: 1606
		public const int VK_EXSEL = 248;

		// Token: 0x04000647 RID: 1607
		public const int VK_EREOF = 249;

		// Token: 0x04000648 RID: 1608
		public const int VK_PLAY = 250;

		// Token: 0x04000649 RID: 1609
		public const int VK_ZOOM = 251;

		// Token: 0x0400064A RID: 1610
		public const int VK_NONAME = 252;

		// Token: 0x0400064B RID: 1611
		public const int VK_PA1 = 253;

		// Token: 0x0400064C RID: 1612
		public const int VK_OEM_CLEAR = 254;

		// Token: 0x0400064D RID: 1613
		internal const int ENDSESSION_LOGOFF = -2147483648;

		// Token: 0x0400064E RID: 1614
		internal const int ERROR_SUCCESS = 0;

		// Token: 0x0400064F RID: 1615
		public const int LOCALE_FONTSIGNATURE = 88;

		// Token: 0x04000650 RID: 1616
		public const int SWP_NOREDRAW = 8;

		// Token: 0x04000651 RID: 1617
		public const int SWP_FRAMECHANGED = 32;

		// Token: 0x04000652 RID: 1618
		public const int SWP_NOCOPYBITS = 256;

		// Token: 0x04000653 RID: 1619
		public const int SWP_NOOWNERZORDER = 512;

		// Token: 0x04000654 RID: 1620
		public const int SWP_NOSENDCHANGING = 1024;

		// Token: 0x04000655 RID: 1621
		public const int SWP_NOREPOSITION = 512;

		// Token: 0x04000656 RID: 1622
		public const int SWP_DEFERERASE = 8192;

		// Token: 0x04000657 RID: 1623
		public const int SWP_ASYNCWINDOWPOS = 16384;

		// Token: 0x04000658 RID: 1624
		public const int SPI_GETCURSORSHADOW = 4122;

		// Token: 0x04000659 RID: 1625
		public const int SPI_SETCURSORSHADOW = 4123;

		// Token: 0x0400065A RID: 1626
		public const int SPI_GETFOCUSBORDERWIDTH = 8206;

		// Token: 0x0400065B RID: 1627
		public const int SPI_SETFOCUSBORDERWIDTH = 8207;

		// Token: 0x0400065C RID: 1628
		public const int SPI_GETFOCUSBORDERHEIGHT = 8208;

		// Token: 0x0400065D RID: 1629
		public const int SPI_SETFOCUSBORDERHEIGHT = 8209;

		// Token: 0x0400065E RID: 1630
		public const int SPI_GETSTYLUSHOTTRACKING = 4112;

		// Token: 0x0400065F RID: 1631
		public const int SPI_SETSTYLUSHOTTRACKING = 4113;

		// Token: 0x04000660 RID: 1632
		public const int SPI_GETTOOLTIPFADE = 4120;

		// Token: 0x04000661 RID: 1633
		public const int SPI_SETTOOLTIPFADE = 4121;

		// Token: 0x04000662 RID: 1634
		public const int SPI_GETFOREGROUNDFLASHCOUNT = 8196;

		// Token: 0x04000663 RID: 1635
		public const int SPI_SETFOREGROUNDFLASHCOUNT = 8197;

		// Token: 0x04000664 RID: 1636
		public const int SPI_SETCARETWIDTH = 8199;

		// Token: 0x04000665 RID: 1637
		public const int SPI_SETMOUSEVANISH = 4129;

		// Token: 0x04000666 RID: 1638
		public const int SPI_SETHIGHCONTRAST = 67;

		// Token: 0x04000667 RID: 1639
		public const int SPI_SETKEYBOARDPREF = 69;

		// Token: 0x04000668 RID: 1640
		public const int SPI_SETFLATMENU = 4131;

		// Token: 0x04000669 RID: 1641
		public const int SPI_SETDROPSHADOW = 4133;

		// Token: 0x0400066A RID: 1642
		public const int SPI_SETWORKAREA = 47;

		// Token: 0x0400066B RID: 1643
		public const int SPI_SETICONMETRICS = 46;

		// Token: 0x0400066C RID: 1644
		public const int SPI_SETDRAGWIDTH = 76;

		// Token: 0x0400066D RID: 1645
		public const int SPI_SETDRAGHEIGHT = 77;

		// Token: 0x0400066E RID: 1646
		public const int SPI_SETPENWINDOWS = 49;

		// Token: 0x0400066F RID: 1647
		public const int SPI_SETMOUSEBUTTONSWAP = 33;

		// Token: 0x04000670 RID: 1648
		public const int SPI_SETSHOWSOUNDS = 57;

		// Token: 0x04000671 RID: 1649
		public const int SPI_SETKEYBOARDCUES = 4107;

		// Token: 0x04000672 RID: 1650
		public const int SPI_SETKEYBOARDDELAY = 23;

		// Token: 0x04000673 RID: 1651
		public const int SPI_SETSNAPTODEFBUTTON = 96;

		// Token: 0x04000674 RID: 1652
		public const int SPI_SETWHEELSCROLLLINES = 105;

		// Token: 0x04000675 RID: 1653
		public const int SPI_SETMOUSEHOVERWIDTH = 99;

		// Token: 0x04000676 RID: 1654
		public const int SPI_SETMOUSEHOVERHEIGHT = 101;

		// Token: 0x04000677 RID: 1655
		public const int SPI_SETMOUSEHOVERTIME = 103;

		// Token: 0x04000678 RID: 1656
		public const int SPI_SETMENUDROPALIGNMENT = 28;

		// Token: 0x04000679 RID: 1657
		public const int SPI_SETMENUFADE = 4115;

		// Token: 0x0400067A RID: 1658
		public const int SPI_SETMENUSHOWDELAY = 107;

		// Token: 0x0400067B RID: 1659
		public const int SPI_SETCOMBOBOXANIMATION = 4101;

		// Token: 0x0400067C RID: 1660
		public const int SPI_SETCLIENTAREAANIMATION = 4163;

		// Token: 0x0400067D RID: 1661
		public const int SPI_SETGRADIENTCAPTIONS = 4105;

		// Token: 0x0400067E RID: 1662
		public const int SPI_SETHOTTRACKING = 4111;

		// Token: 0x0400067F RID: 1663
		public const int SPI_SETLISTBOXSMOOTHSCROLLING = 4103;

		// Token: 0x04000680 RID: 1664
		public const int SPI_SETMENUANIMATION = 4099;

		// Token: 0x04000681 RID: 1665
		public const int SPI_SETSELECTIONFADE = 4117;

		// Token: 0x04000682 RID: 1666
		public const int SPI_SETTOOLTIPANIMATION = 4119;

		// Token: 0x04000683 RID: 1667
		public const int SPI_SETUIEFFECTS = 4159;

		// Token: 0x04000684 RID: 1668
		public const int SPI_SETANIMATION = 73;

		// Token: 0x04000685 RID: 1669
		public const int SPI_SETDRAGFULLWINDOWS = 37;

		// Token: 0x04000686 RID: 1670
		public const int SPI_SETBORDER = 6;

		// Token: 0x04000687 RID: 1671
		public const int SPI_SETNONCLIENTMETRICS = 42;

		// Token: 0x04000688 RID: 1672
		public const int LANG_KOREAN = 18;

		// Token: 0x04000689 RID: 1673
		public const int MB_YESNO = 4;

		// Token: 0x0400068A RID: 1674
		public const int MB_SYSTEMMODAL = 4096;

		// Token: 0x0400068B RID: 1675
		public const int IDYES = 6;

		// Token: 0x0400068C RID: 1676
		public const int PM_QS_INPUT = 458752;

		// Token: 0x0400068D RID: 1677
		public const int PM_QS_PAINT = 2097152;

		// Token: 0x0400068E RID: 1678
		public const int SW_PARENTCLOSING = 1;

		// Token: 0x0400068F RID: 1679
		public const int SW_PARENTOPENING = 3;

		// Token: 0x04000690 RID: 1680
		public const int SC_MOUSEMOVE = 61458;

		// Token: 0x04000691 RID: 1681
		public const int SPI_SETKEYBOARDSPEED = 11;

		// Token: 0x04000692 RID: 1682
		internal const int TYMED_HGLOBAL = 1;

		// Token: 0x04000693 RID: 1683
		internal const int TYMED_FILE = 2;

		// Token: 0x04000694 RID: 1684
		internal const int TYMED_ISTREAM = 4;

		// Token: 0x04000695 RID: 1685
		internal const int TYMED_ISTORAGE = 8;

		// Token: 0x04000696 RID: 1686
		internal const int TYMED_GDI = 16;

		// Token: 0x04000697 RID: 1687
		internal const int TYMED_MFPICT = 32;

		// Token: 0x04000698 RID: 1688
		internal const int TYMED_ENHMF = 64;

		// Token: 0x04000699 RID: 1689
		public const int WS_OVERLAPPEDWINDOW = 13565952;

		// Token: 0x0400069A RID: 1690
		public const int KEYEVENTF_EXTENDEDKEY = 1;

		// Token: 0x0400069B RID: 1691
		public const int KEYEVENTF_KEYUP = 2;

		// Token: 0x0400069C RID: 1692
		public const int KEYEVENTF_UNICODE = 4;

		// Token: 0x0400069D RID: 1693
		public const int KEYEVENTF_SCANCODE = 8;

		// Token: 0x0400069E RID: 1694
		public const int MOUSEEVENTF_MOVE = 1;

		// Token: 0x0400069F RID: 1695
		public const int MOUSEEVENTF_LEFTDOWN = 2;

		// Token: 0x040006A0 RID: 1696
		public const int MOUSEEVENTF_LEFTUP = 4;

		// Token: 0x040006A1 RID: 1697
		public const int MOUSEEVENTF_RIGHTDOWN = 8;

		// Token: 0x040006A2 RID: 1698
		public const int MOUSEEVENTF_RIGHTUP = 16;

		// Token: 0x040006A3 RID: 1699
		public const int MOUSEEVENTF_MIDDLEDOWN = 32;

		// Token: 0x040006A4 RID: 1700
		public const int MOUSEEVENTF_MIDDLEUP = 64;

		// Token: 0x040006A5 RID: 1701
		public const int MOUSEEVENTF_XDOWN = 128;

		// Token: 0x040006A6 RID: 1702
		public const int MOUSEEVENTF_XUP = 256;

		// Token: 0x040006A7 RID: 1703
		public const int MOUSEEVENTF_WHEEL = 2048;

		// Token: 0x040006A8 RID: 1704
		public const int MOUSEEVENTF_VIRTUALDESK = 16384;

		// Token: 0x040006A9 RID: 1705
		public const int MOUSEEVENTF_ABSOLUTE = 32768;

		// Token: 0x040006AA RID: 1706
		public const int MOUSEEVENTF_ACTUAL = 65536;

		// Token: 0x040006AB RID: 1707
		public const int GWL_HINSTANCE = -6;

		// Token: 0x040006AC RID: 1708
		public const int GWL_USERDATA = -21;

		// Token: 0x040006AD RID: 1709
		public const int GCL_MENUNAME = -8;

		// Token: 0x040006AE RID: 1710
		public const int GCL_HBRBACKGROUND = -10;

		// Token: 0x040006AF RID: 1711
		public const int GCL_HCURSOR = -12;

		// Token: 0x040006B0 RID: 1712
		public const int GCL_HICON = -14;

		// Token: 0x040006B1 RID: 1713
		public const int GCL_HMODULE = -16;

		// Token: 0x040006B2 RID: 1714
		public const int GCL_CBWNDEXTRA = -18;

		// Token: 0x040006B3 RID: 1715
		public const int GCL_CBCLSEXTRA = -20;

		// Token: 0x040006B4 RID: 1716
		public const int GCL_STYLE = -26;

		// Token: 0x040006B5 RID: 1717
		public const int GCW_ATOM = -32;

		// Token: 0x040006B6 RID: 1718
		public const int GCL_HICONSM = -34;

		// Token: 0x040006B7 RID: 1719
		public const int MONITOR_DEFAULTTONULL = 0;

		// Token: 0x040006B8 RID: 1720
		public const int MONITOR_DEFAULTTOPRIMARY = 1;

		// Token: 0x040006B9 RID: 1721
		public const int MONITOR_DEFAULTTONEAREST = 2;

		// Token: 0x040006BA RID: 1722
		public const uint WTNCA_NODRAWCAPTION = 1U;

		// Token: 0x040006BB RID: 1723
		public const uint WTNCA_NODRAWICON = 2U;

		// Token: 0x040006BC RID: 1724
		public const uint WTNCA_NOSYSMENU = 4U;

		// Token: 0x040006BD RID: 1725
		public const uint WTNCA_VALIDBITS = 7U;

		// Token: 0x040006BE RID: 1726
		internal const int NO_ERROR = 0;

		// Token: 0x040006BF RID: 1727
		public const int VK_OEM_1 = 186;

		// Token: 0x040006C0 RID: 1728
		public const int VK_OEM_PLUS = 187;

		// Token: 0x040006C1 RID: 1729
		public const int VK_OEM_COMMA = 188;

		// Token: 0x040006C2 RID: 1730
		public const int VK_OEM_MINUS = 189;

		// Token: 0x040006C3 RID: 1731
		public const int VK_OEM_PERIOD = 190;

		// Token: 0x040006C4 RID: 1732
		public const int VK_OEM_2 = 191;

		// Token: 0x040006C5 RID: 1733
		public const int VK_OEM_3 = 192;

		// Token: 0x040006C6 RID: 1734
		public const int VK_C1 = 193;

		// Token: 0x040006C7 RID: 1735
		public const int VK_C2 = 194;

		// Token: 0x040006C8 RID: 1736
		public const int VK_OEM_4 = 219;

		// Token: 0x040006C9 RID: 1737
		public const int VK_OEM_5 = 220;

		// Token: 0x040006CA RID: 1738
		public const int VK_OEM_6 = 221;

		// Token: 0x040006CB RID: 1739
		public const int VK_OEM_7 = 222;

		// Token: 0x040006CC RID: 1740
		public const int VK_OEM_8 = 223;

		// Token: 0x040006CD RID: 1741
		public const int VK_OEM_AX = 225;

		// Token: 0x040006CE RID: 1742
		public const int VK_OEM_102 = 226;

		// Token: 0x040006CF RID: 1743
		public const int VK_OEM_RESET = 233;

		// Token: 0x040006D0 RID: 1744
		public const int VK_OEM_JUMP = 234;

		// Token: 0x040006D1 RID: 1745
		public const int VK_OEM_PA1 = 235;

		// Token: 0x040006D2 RID: 1746
		public const int VK_OEM_PA2 = 236;

		// Token: 0x040006D3 RID: 1747
		public const int VK_OEM_PA3 = 237;

		// Token: 0x040006D4 RID: 1748
		public const int VK_OEM_WSCTRL = 238;

		// Token: 0x040006D5 RID: 1749
		public const int VK_OEM_CUSEL = 239;

		// Token: 0x040006D6 RID: 1750
		public const int VK_OEM_ATTN = 240;

		// Token: 0x040006D7 RID: 1751
		public const int VK_OEM_FINISH = 241;

		// Token: 0x040006D8 RID: 1752
		public const int VK_OEM_COPY = 242;

		// Token: 0x040006D9 RID: 1753
		public const int VK_OEM_AUTO = 243;

		// Token: 0x040006DA RID: 1754
		public const int VK_OEM_ENLW = 244;

		// Token: 0x040006DB RID: 1755
		public const int VK_OEM_BACKTAB = 245;

		// Token: 0x040006DC RID: 1756
		public const int DRAGDROP_S_DROP = 262400;

		// Token: 0x040006DD RID: 1757
		public const int DRAGDROP_S_CANCEL = 262401;

		// Token: 0x040006DE RID: 1758
		public const int DRAGDROP_S_USEDEFAULTCURSORS = 262402;

		// Token: 0x040006DF RID: 1759
		public const int TME_CANCEL = -2147483648;

		// Token: 0x040006E0 RID: 1760
		public const int IDC_HAND = 32649;

		// Token: 0x040006E1 RID: 1761
		public const int DM_ORIENTATION = 1;

		// Token: 0x040006E2 RID: 1762
		public const int DM_PAPERSIZE = 2;

		// Token: 0x040006E3 RID: 1763
		public const int DM_PAPERLENGTH = 4;

		// Token: 0x040006E4 RID: 1764
		public const int DM_PAPERWIDTH = 8;

		// Token: 0x040006E5 RID: 1765
		public const int DM_PRINTQUALITY = 1024;

		// Token: 0x040006E6 RID: 1766
		public const int DM_YRESOLUTION = 8192;

		// Token: 0x040006E7 RID: 1767
		public const int MM_ISOTROPIC = 7;

		// Token: 0x040006E8 RID: 1768
		public const int DM_OUT_BUFFER = 2;

		// Token: 0x040006E9 RID: 1769
		public const int E_HANDLE = -2147024890;

		// Token: 0x040006EA RID: 1770
		public const int SPI_SETFONTSMOOTHING = 75;

		// Token: 0x040006EB RID: 1771
		public const int SPI_SETFONTSMOOTHINGTYPE = 8203;

		// Token: 0x040006EC RID: 1772
		public const int SPI_SETFONTSMOOTHINGCONTRAST = 8205;

		// Token: 0x040006ED RID: 1773
		public const int SPI_SETFONTSMOOTHINGORIENTATION = 8211;

		// Token: 0x040006EE RID: 1774
		public const int SPI_SETDISPLAYPIXELSTRUCTURE = 8213;

		// Token: 0x040006EF RID: 1775
		public const int SPI_SETDISPLAYGAMMA = 8215;

		// Token: 0x040006F0 RID: 1776
		public const int SPI_SETDISPLAYCLEARTYPELEVEL = 8217;

		// Token: 0x040006F1 RID: 1777
		public const int SPI_SETDISPLAYTEXTCONTRASTLEVEL = 8219;

		// Token: 0x040006F2 RID: 1778
		public const int GMMP_USE_DISPLAY_POINTS = 1;

		// Token: 0x040006F3 RID: 1779
		public const int GMMP_USE_HIGH_RESOLUTION_POINTS = 2;

		// Token: 0x040006F4 RID: 1780
		public const int ERROR_FILE_NOT_FOUND = 2;

		// Token: 0x040006F5 RID: 1781
		public const int ERROR_PATH_NOT_FOUND = 3;

		// Token: 0x040006F6 RID: 1782
		public const int ERROR_ACCESS_DENIED = 5;

		// Token: 0x040006F7 RID: 1783
		public const int ERROR_INVALID_DRIVE = 15;

		// Token: 0x040006F8 RID: 1784
		public const int ERROR_SHARING_VIOLATION = 32;

		// Token: 0x040006F9 RID: 1785
		public const int ERROR_FILE_EXISTS = 80;

		// Token: 0x040006FA RID: 1786
		public const int ERROR_INVALID_PARAMETER = 87;

		// Token: 0x040006FB RID: 1787
		public const int ERROR_FILENAME_EXCED_RANGE = 206;

		// Token: 0x040006FC RID: 1788
		public const int ERROR_NO_MORE_ITEMS = 259;

		// Token: 0x040006FD RID: 1789
		public const int ERROR_OPERATION_ABORTED = 995;

		// Token: 0x040006FE RID: 1790
		public const int LR_DEFAULTCOLOR = 0;

		// Token: 0x040006FF RID: 1791
		public const int LR_MONOCHROME = 1;

		// Token: 0x04000700 RID: 1792
		public const int LR_COLOR = 2;

		// Token: 0x04000701 RID: 1793
		public const int LR_COPYRETURNORG = 4;

		// Token: 0x04000702 RID: 1794
		public const int LR_COPYDELETEORG = 8;

		// Token: 0x04000703 RID: 1795
		public const int LR_LOADFROMFILE = 16;

		// Token: 0x04000704 RID: 1796
		public const int LR_LOADTRANSPARENT = 32;

		// Token: 0x04000705 RID: 1797
		public const int LR_DEFAULTSIZE = 64;

		// Token: 0x04000706 RID: 1798
		public const int LR_VGACOLOR = 128;

		// Token: 0x04000707 RID: 1799
		public const int LR_LOADMAP3DCOLORS = 4096;

		// Token: 0x04000708 RID: 1800
		public const int LR_CREATEDIBSECTION = 8192;

		// Token: 0x04000709 RID: 1801
		public const int LR_COPYFROMRESOURCE = 16384;

		// Token: 0x0400070A RID: 1802
		public const int LR_SHARED = 32768;

		// Token: 0x0400070B RID: 1803
		public const int WTS_CONSOLE_CONNECT = 1;

		// Token: 0x0400070C RID: 1804
		public const int WTS_CONSOLE_DISCONNECT = 2;

		// Token: 0x0400070D RID: 1805
		public const int WTS_REMOTE_CONNECT = 3;

		// Token: 0x0400070E RID: 1806
		public const int WTS_REMOTE_DISCONNECT = 4;

		// Token: 0x0400070F RID: 1807
		public const int WTS_SESSION_LOCK = 7;

		// Token: 0x04000710 RID: 1808
		public const int WTS_SESSION_UNLOCK = 8;

		// Token: 0x04000711 RID: 1809
		public const uint NOTIFY_FOR_THIS_SESSION = 0U;

		// Token: 0x04000712 RID: 1810
		public const int PBT_APMSUSPEND = 4;

		// Token: 0x04000713 RID: 1811
		public const int PBT_APMRESUMECRITICAL = 6;

		// Token: 0x04000714 RID: 1812
		public const int PBT_APMRESUMESUSPEND = 7;

		// Token: 0x04000715 RID: 1813
		public const int PBT_APMRESUMEAUTOMATIC = 18;

		// Token: 0x04000716 RID: 1814
		public const int PBT_POWERSETTINGCHANGE = 32787;

		// Token: 0x04000717 RID: 1815
		public static readonly Guid GUID_MONITOR_POWER_ON = new Guid(41095189, 17680, 17702, 153, 230, 229, 161, 126, 189, 26, 234);

		// Token: 0x04000718 RID: 1816
		public const uint PROFILE_READ = 1U;

		// Token: 0x020001BE RID: 446
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
		public class XFORM
		{
			// Token: 0x06001147 RID: 4423 RVA: 0x0005E374 File Offset: 0x0005C974
			public XFORM()
			{
				this.eM11 = (this.eM22 = 1f);
			}

			// Token: 0x06001148 RID: 4424 RVA: 0x0005E39B File Offset: 0x0005C99B
			public XFORM(float em11, float em12, float em21, float em22, float edx, float edy)
			{
				this.eM11 = em11;
				this.eM12 = em12;
				this.eM21 = em21;
				this.eM22 = em22;
				this.eDx = edx;
				this.eDy = edy;
			}

			// Token: 0x06001149 RID: 4425 RVA: 0x0005E3D0 File Offset: 0x0005C9D0
			public XFORM(float[] elements)
			{
				this.eM11 = elements[0];
				this.eM12 = elements[1];
				this.eM21 = elements[2];
				this.eM22 = elements[3];
				this.eDx = elements[4];
				this.eDy = elements[5];
			}

			// Token: 0x0600114A RID: 4426 RVA: 0x0005E410 File Offset: 0x0005CA10
			public override string ToString()
			{
				return string.Format(CultureInfo.CurrentCulture, "[{0}, {1}, {2}, {3}, {4}, {5}]", new object[]
				{
					this.eM11,
					this.eM12,
					this.eM21,
					this.eM22,
					this.eDx,
					this.eDy
				});
			}

			// Token: 0x0600114B RID: 4427 RVA: 0x0005E488 File Offset: 0x0005CA88
			public override bool Equals(object obj)
			{
				NativeMethods.XFORM xform = obj as NativeMethods.XFORM;
				return xform != null && (this.eM11 == xform.eM11 && this.eM12 == xform.eM12 && this.eM21 == xform.eM21 && this.eM22 == xform.eM22 && this.eDx == xform.eDx) && this.eDy == xform.eDy;
			}

			// Token: 0x0600114C RID: 4428 RVA: 0x0005E4F7 File Offset: 0x0005CAF7
			public override int GetHashCode()
			{
				return this.ToString().GetHashCode();
			}

			// Token: 0x040013FA RID: 5114
			public float eM11;

			// Token: 0x040013FB RID: 5115
			public float eM12;

			// Token: 0x040013FC RID: 5116
			public float eM21;

			// Token: 0x040013FD RID: 5117
			public float eM22;

			// Token: 0x040013FE RID: 5118
			public float eDx;

			// Token: 0x040013FF RID: 5119
			public float eDy;
		}

		// Token: 0x020001BF RID: 447
		public struct CANDIDATEFORM
		{
			// Token: 0x04001400 RID: 5120
			public int dwIndex;

			// Token: 0x04001401 RID: 5121
			public int dwStyle;

			// Token: 0x04001402 RID: 5122
			public NativeMethods.POINT ptCurrentPos;

			// Token: 0x04001403 RID: 5123
			public NativeMethods.RECT rcArea;
		}

		// Token: 0x020001C0 RID: 448
		public struct COMPOSITIONFORM
		{
			// Token: 0x04001404 RID: 5124
			public int dwStyle;

			// Token: 0x04001405 RID: 5125
			public NativeMethods.POINT ptCurrentPos;

			// Token: 0x04001406 RID: 5126
			public NativeMethods.RECT rcArea;
		}

		// Token: 0x020001C1 RID: 449
		public struct RECONVERTSTRING
		{
			// Token: 0x04001407 RID: 5127
			public int dwSize;

			// Token: 0x04001408 RID: 5128
			public int dwVersion;

			// Token: 0x04001409 RID: 5129
			public int dwStrLen;

			// Token: 0x0400140A RID: 5130
			public int dwStrOffset;

			// Token: 0x0400140B RID: 5131
			public int dwCompStrLen;

			// Token: 0x0400140C RID: 5132
			public int dwCompStrOffset;

			// Token: 0x0400140D RID: 5133
			public int dwTargetStrLen;

			// Token: 0x0400140E RID: 5134
			public int dwTargetStrOffset;
		}

		// Token: 0x020001C2 RID: 450
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
		public struct REGISTERWORD
		{
			// Token: 0x0400140F RID: 5135
			public string lpReading;

			// Token: 0x04001410 RID: 5136
			public string lpWord;
		}

		// Token: 0x020001C3 RID: 451
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto, Pack = 4)]
		public class MONITORINFOEX
		{
			// Token: 0x0600114D RID: 4429 RVA: 0x0005E504 File Offset: 0x0005CB04
			private static int SizeOf()
			{
				return Marshal.SizeOf(typeof(NativeMethods.MONITORINFOEX));
			}

			// Token: 0x04001411 RID: 5137
			internal int cbSize = NativeMethods.MONITORINFOEX.SizeOf();

			// Token: 0x04001412 RID: 5138
			internal NativeMethods.RECT rcMonitor;

			// Token: 0x04001413 RID: 5139
			internal NativeMethods.RECT rcWork;

			// Token: 0x04001414 RID: 5140
			internal int dwFlags;

			// Token: 0x04001415 RID: 5141
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
			internal char[] szDevice = new char[32];
		}

		// Token: 0x020001C4 RID: 452
		[StructLayout(LayoutKind.Sequential)]
		public class TRACKMOUSEEVENT
		{
			// Token: 0x0600114F RID: 4431 RVA: 0x0005E535 File Offset: 0x0005CB35
			private static int SizeOf()
			{
				return Marshal.SizeOf(typeof(NativeMethods.TRACKMOUSEEVENT));
			}

			// Token: 0x04001416 RID: 5142
			public int cbSize = NativeMethods.TRACKMOUSEEVENT.SizeOf();

			// Token: 0x04001417 RID: 5143
			public int dwFlags;

			// Token: 0x04001418 RID: 5144
			public IntPtr hwndTrack = IntPtr.Zero;

			// Token: 0x04001419 RID: 5145
			public int dwHoverTime = 100;
		}

		// Token: 0x020001C5 RID: 453
		[StructLayout(LayoutKind.Sequential)]
		public class POINT
		{
			// Token: 0x06001151 RID: 4433 RVA: 0x00022FCE File Offset: 0x000215CE
			public POINT()
			{
			}

			// Token: 0x06001152 RID: 4434 RVA: 0x0005E56C File Offset: 0x0005CB6C
			public POINT(int x, int y)
			{
				this.x = x;
				this.y = y;
			}

			// Token: 0x0400141A RID: 5146
			public int x;

			// Token: 0x0400141B RID: 5147
			public int y;
		}

		// Token: 0x020001C6 RID: 454
		public struct POINTSTRUCT
		{
			// Token: 0x06001153 RID: 4435 RVA: 0x0005E582 File Offset: 0x0005CB82
			public POINTSTRUCT(int x, int y)
			{
				this.x = x;
				this.y = y;
			}

			// Token: 0x0400141C RID: 5148
			public int x;

			// Token: 0x0400141D RID: 5149
			public int y;
		}

		// Token: 0x020001C7 RID: 455
		// (Invoke) Token: 0x06001155 RID: 4437
		public delegate IntPtr WndProc(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

		// Token: 0x020001C8 RID: 456
		public struct MARGINS
		{
			// Token: 0x0400141E RID: 5150
			public int cxLeftWidth;

			// Token: 0x0400141F RID: 5151
			public int cxRightWidth;

			// Token: 0x04001420 RID: 5152
			public int cyTopHeight;

			// Token: 0x04001421 RID: 5153
			public int cyBottomHeight;
		}

		// Token: 0x020001C9 RID: 457
		[StructLayout(LayoutKind.Sequential)]
		public class NONCLIENTMETRICS
		{
			// Token: 0x06001158 RID: 4440 RVA: 0x0005E592 File Offset: 0x0005CB92
			private static int SizeOf()
			{
				return Marshal.SizeOf(typeof(NativeMethods.NONCLIENTMETRICS));
			}

			// Token: 0x04001422 RID: 5154
			public int cbSize = NativeMethods.NONCLIENTMETRICS.SizeOf();

			// Token: 0x04001423 RID: 5155
			public int iBorderWidth;

			// Token: 0x04001424 RID: 5156
			public int iScrollWidth;

			// Token: 0x04001425 RID: 5157
			public int iScrollHeight;

			// Token: 0x04001426 RID: 5158
			public int iCaptionWidth;

			// Token: 0x04001427 RID: 5159
			public int iCaptionHeight;

			// Token: 0x04001428 RID: 5160
			[MarshalAs(UnmanagedType.Struct)]
			public NativeMethods.LOGFONT lfCaptionFont;

			// Token: 0x04001429 RID: 5161
			public int iSmCaptionWidth;

			// Token: 0x0400142A RID: 5162
			public int iSmCaptionHeight;

			// Token: 0x0400142B RID: 5163
			[MarshalAs(UnmanagedType.Struct)]
			public NativeMethods.LOGFONT lfSmCaptionFont;

			// Token: 0x0400142C RID: 5164
			public int iMenuWidth;

			// Token: 0x0400142D RID: 5165
			public int iMenuHeight;

			// Token: 0x0400142E RID: 5166
			[MarshalAs(UnmanagedType.Struct)]
			public NativeMethods.LOGFONT lfMenuFont;

			// Token: 0x0400142F RID: 5167
			[MarshalAs(UnmanagedType.Struct)]
			public NativeMethods.LOGFONT lfStatusFont;

			// Token: 0x04001430 RID: 5168
			[MarshalAs(UnmanagedType.Struct)]
			public NativeMethods.LOGFONT lfMessageFont;
		}

		// Token: 0x020001CA RID: 458
		[StructLayout(LayoutKind.Sequential)]
		public class ICONMETRICS
		{
			// Token: 0x0600115A RID: 4442 RVA: 0x0005E5B6 File Offset: 0x0005CBB6
			private static int SizeOf()
			{
				return Marshal.SizeOf(typeof(NativeMethods.ICONMETRICS));
			}

			// Token: 0x04001431 RID: 5169
			public int cbSize = NativeMethods.ICONMETRICS.SizeOf();

			// Token: 0x04001432 RID: 5170
			public int iHorzSpacing;

			// Token: 0x04001433 RID: 5171
			public int iVertSpacing;

			// Token: 0x04001434 RID: 5172
			public int iTitleWrap;

			// Token: 0x04001435 RID: 5173
			[MarshalAs(UnmanagedType.Struct)]
			public NativeMethods.LOGFONT lfFont;
		}

		// Token: 0x020001CB RID: 459
		public struct PAINTSTRUCT
		{
			// Token: 0x04001436 RID: 5174
			public IntPtr hdc;

			// Token: 0x04001437 RID: 5175
			public bool fErase;

			// Token: 0x04001438 RID: 5176
			public int rcPaint_left;

			// Token: 0x04001439 RID: 5177
			public int rcPaint_top;

			// Token: 0x0400143A RID: 5178
			public int rcPaint_right;

			// Token: 0x0400143B RID: 5179
			public int rcPaint_bottom;

			// Token: 0x0400143C RID: 5180
			public bool fRestore;

			// Token: 0x0400143D RID: 5181
			public bool fIncUpdate;

			// Token: 0x0400143E RID: 5182
			public int reserved1;

			// Token: 0x0400143F RID: 5183
			public int reserved2;

			// Token: 0x04001440 RID: 5184
			public int reserved3;

			// Token: 0x04001441 RID: 5185
			public int reserved4;

			// Token: 0x04001442 RID: 5186
			public int reserved5;

			// Token: 0x04001443 RID: 5187
			public int reserved6;

			// Token: 0x04001444 RID: 5188
			public int reserved7;

			// Token: 0x04001445 RID: 5189
			public int reserved8;
		}

		// Token: 0x020001CC RID: 460
		[StructLayout(LayoutKind.Sequential)]
		public class SIZE
		{
			// Token: 0x0600115C RID: 4444 RVA: 0x00022FCE File Offset: 0x000215CE
			public SIZE()
			{
			}

			// Token: 0x0600115D RID: 4445 RVA: 0x0005E5DA File Offset: 0x0005CBDA
			public SIZE(int cx, int cy)
			{
				this.cx = cx;
				this.cy = cy;
			}

			// Token: 0x04001446 RID: 5190
			public int cx;

			// Token: 0x04001447 RID: 5191
			public int cy;
		}

		// Token: 0x020001CD RID: 461
		public struct WINDOWPLACEMENT
		{
			// Token: 0x04001448 RID: 5192
			public int length;

			// Token: 0x04001449 RID: 5193
			public int flags;

			// Token: 0x0400144A RID: 5194
			public int showCmd;

			// Token: 0x0400144B RID: 5195
			public int ptMinPosition_x;

			// Token: 0x0400144C RID: 5196
			public int ptMinPosition_y;

			// Token: 0x0400144D RID: 5197
			public int ptMaxPosition_x;

			// Token: 0x0400144E RID: 5198
			public int ptMaxPosition_y;

			// Token: 0x0400144F RID: 5199
			public int rcNormalPosition_left;

			// Token: 0x04001450 RID: 5200
			public int rcNormalPosition_top;

			// Token: 0x04001451 RID: 5201
			public int rcNormalPosition_right;

			// Token: 0x04001452 RID: 5202
			public int rcNormalPosition_bottom;
		}

		// Token: 0x020001CE RID: 462
		[StructLayout(LayoutKind.Sequential)]
		public class BITMAP
		{
			// Token: 0x04001453 RID: 5203
			public int bmType;

			// Token: 0x04001454 RID: 5204
			public int bmWidth;

			// Token: 0x04001455 RID: 5205
			public int bmHeight;

			// Token: 0x04001456 RID: 5206
			public int bmWidthBytes;

			// Token: 0x04001457 RID: 5207
			public short bmPlanes;

			// Token: 0x04001458 RID: 5208
			public short bmBitsPixel;

			// Token: 0x04001459 RID: 5209
			public int bmBits;
		}

		// Token: 0x020001CF RID: 463
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		public class LOGFONT
		{
			// Token: 0x0600115F RID: 4447 RVA: 0x00022FCE File Offset: 0x000215CE
			public LOGFONT()
			{
			}

			// Token: 0x06001160 RID: 4448 RVA: 0x0005E5F0 File Offset: 0x0005CBF0
			public LOGFONT(NativeMethods.LOGFONT lf)
			{
				if (lf == null)
				{
					throw new ArgumentNullException("lf");
				}
				this.lfHeight = lf.lfHeight;
				this.lfWidth = lf.lfWidth;
				this.lfEscapement = lf.lfEscapement;
				this.lfOrientation = lf.lfOrientation;
				this.lfWeight = lf.lfWeight;
				this.lfItalic = lf.lfItalic;
				this.lfUnderline = lf.lfUnderline;
				this.lfStrikeOut = lf.lfStrikeOut;
				this.lfCharSet = lf.lfCharSet;
				this.lfOutPrecision = lf.lfOutPrecision;
				this.lfClipPrecision = lf.lfClipPrecision;
				this.lfQuality = lf.lfQuality;
				this.lfPitchAndFamily = lf.lfPitchAndFamily;
				this.lfFaceName = lf.lfFaceName;
			}

			// Token: 0x0400145A RID: 5210
			public int lfHeight;

			// Token: 0x0400145B RID: 5211
			public int lfWidth;

			// Token: 0x0400145C RID: 5212
			public int lfEscapement;

			// Token: 0x0400145D RID: 5213
			public int lfOrientation;

			// Token: 0x0400145E RID: 5214
			public int lfWeight;

			// Token: 0x0400145F RID: 5215
			public byte lfItalic;

			// Token: 0x04001460 RID: 5216
			public byte lfUnderline;

			// Token: 0x04001461 RID: 5217
			public byte lfStrikeOut;

			// Token: 0x04001462 RID: 5218
			public byte lfCharSet;

			// Token: 0x04001463 RID: 5219
			public byte lfOutPrecision;

			// Token: 0x04001464 RID: 5220
			public byte lfClipPrecision;

			// Token: 0x04001465 RID: 5221
			public byte lfQuality;

			// Token: 0x04001466 RID: 5222
			public byte lfPitchAndFamily;

			// Token: 0x04001467 RID: 5223
			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
			public string lfFaceName;
		}

		// Token: 0x020001D0 RID: 464
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
		public class MENUITEMINFO_T
		{
			// Token: 0x06001161 RID: 4449 RVA: 0x0005E6B9 File Offset: 0x0005CCB9
			private static int SizeOf()
			{
				return Marshal.SizeOf(typeof(NativeMethods.MENUITEMINFO_T));
			}

			// Token: 0x04001468 RID: 5224
			public int cbSize = NativeMethods.MENUITEMINFO_T.SizeOf();

			// Token: 0x04001469 RID: 5225
			public int fMask;

			// Token: 0x0400146A RID: 5226
			public int fType;

			// Token: 0x0400146B RID: 5227
			public int fState;

			// Token: 0x0400146C RID: 5228
			public int wID;

			// Token: 0x0400146D RID: 5229
			public IntPtr hSubMenu = IntPtr.Zero;

			// Token: 0x0400146E RID: 5230
			public IntPtr hbmpChecked = IntPtr.Zero;

			// Token: 0x0400146F RID: 5231
			public IntPtr hbmpUnchecked = IntPtr.Zero;

			// Token: 0x04001470 RID: 5232
			public int dwItemData;

			// Token: 0x04001471 RID: 5233
			public string dwTypeData;

			// Token: 0x04001472 RID: 5234
			public int cch;
		}

		// Token: 0x020001D1 RID: 465
		// (Invoke) Token: 0x06001164 RID: 4452
		public delegate bool EnumThreadWindowsCallback(IntPtr hWnd, IntPtr lParam);

		// Token: 0x020001D2 RID: 466
		[StructLayout(LayoutKind.Sequential)]
		internal class OFNOTIFY
		{
			// Token: 0x04001473 RID: 5235
			internal IntPtr hdr_hwndFrom;

			// Token: 0x04001474 RID: 5236
			internal IntPtr hdr_idFrom;

			// Token: 0x04001475 RID: 5237
			internal int hdr_code;

			// Token: 0x04001476 RID: 5238
			internal IntPtr lpOFN;

			// Token: 0x04001477 RID: 5239
			internal IntPtr pszFile;
		}

		// Token: 0x020001D3 RID: 467
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		public class OPENFILENAME_I
		{
			// Token: 0x06001168 RID: 4456 RVA: 0x0005E6FE File Offset: 0x0005CCFE
			private static int SizeOf()
			{
				return Marshal.SizeOf(typeof(NativeMethods.OPENFILENAME_I));
			}

			// Token: 0x04001478 RID: 5240
			public int lStructSize = NativeMethods.OPENFILENAME_I.SizeOf();

			// Token: 0x04001479 RID: 5241
			public IntPtr hwndOwner;

			// Token: 0x0400147A RID: 5242
			public IntPtr hInstance;

			// Token: 0x0400147B RID: 5243
			public string lpstrFilter;

			// Token: 0x0400147C RID: 5244
			public IntPtr lpstrCustomFilter;

			// Token: 0x0400147D RID: 5245
			public int nMaxCustFilter;

			// Token: 0x0400147E RID: 5246
			public int nFilterIndex;

			// Token: 0x0400147F RID: 5247
			public IntPtr lpstrFile;

			// Token: 0x04001480 RID: 5248
			public int nMaxFile = 260;

			// Token: 0x04001481 RID: 5249
			public IntPtr lpstrFileTitle;

			// Token: 0x04001482 RID: 5250
			public int nMaxFileTitle = 260;

			// Token: 0x04001483 RID: 5251
			public string lpstrInitialDir;

			// Token: 0x04001484 RID: 5252
			public string lpstrTitle;

			// Token: 0x04001485 RID: 5253
			public int Flags;

			// Token: 0x04001486 RID: 5254
			public short nFileOffset;

			// Token: 0x04001487 RID: 5255
			public short nFileExtension;

			// Token: 0x04001488 RID: 5256
			public string lpstrDefExt;

			// Token: 0x04001489 RID: 5257
			public IntPtr lCustData;

			// Token: 0x0400148A RID: 5258
			public NativeMethods.WndProc lpfnHook;

			// Token: 0x0400148B RID: 5259
			public string lpTemplateName;

			// Token: 0x0400148C RID: 5260
			public IntPtr pvReserved;

			// Token: 0x0400148D RID: 5261
			public int dwReserved;

			// Token: 0x0400148E RID: 5262
			public int FlagsEx;
		}

		// Token: 0x020001D4 RID: 468
		public struct STYLESTRUCT
		{
			// Token: 0x0400148F RID: 5263
			public int styleOld;

			// Token: 0x04001490 RID: 5264
			public int styleNew;
		}

		// Token: 0x020001D5 RID: 469
		[StructLayout(LayoutKind.Sequential)]
		public class STATSTG
		{
			// Token: 0x04001491 RID: 5265
			[MarshalAs(UnmanagedType.LPWStr)]
			public string pwcsName;

			// Token: 0x04001492 RID: 5266
			public int type;

			// Token: 0x04001493 RID: 5267
			[MarshalAs(UnmanagedType.I8)]
			public long cbSize;

			// Token: 0x04001494 RID: 5268
			[MarshalAs(UnmanagedType.I8)]
			public long mtime;

			// Token: 0x04001495 RID: 5269
			[MarshalAs(UnmanagedType.I8)]
			public long ctime;

			// Token: 0x04001496 RID: 5270
			[MarshalAs(UnmanagedType.I8)]
			public long atime;

			// Token: 0x04001497 RID: 5271
			[MarshalAs(UnmanagedType.I4)]
			public int grfMode;

			// Token: 0x04001498 RID: 5272
			[MarshalAs(UnmanagedType.I4)]
			public int grfLocksSupported;

			// Token: 0x04001499 RID: 5273
			public int clsid_data1;

			// Token: 0x0400149A RID: 5274
			[MarshalAs(UnmanagedType.I2)]
			public short clsid_data2;

			// Token: 0x0400149B RID: 5275
			[MarshalAs(UnmanagedType.I2)]
			public short clsid_data3;

			// Token: 0x0400149C RID: 5276
			[MarshalAs(UnmanagedType.U1)]
			public byte clsid_b0;

			// Token: 0x0400149D RID: 5277
			[MarshalAs(UnmanagedType.U1)]
			public byte clsid_b1;

			// Token: 0x0400149E RID: 5278
			[MarshalAs(UnmanagedType.U1)]
			public byte clsid_b2;

			// Token: 0x0400149F RID: 5279
			[MarshalAs(UnmanagedType.U1)]
			public byte clsid_b3;

			// Token: 0x040014A0 RID: 5280
			[MarshalAs(UnmanagedType.U1)]
			public byte clsid_b4;

			// Token: 0x040014A1 RID: 5281
			[MarshalAs(UnmanagedType.U1)]
			public byte clsid_b5;

			// Token: 0x040014A2 RID: 5282
			[MarshalAs(UnmanagedType.U1)]
			public byte clsid_b6;

			// Token: 0x040014A3 RID: 5283
			[MarshalAs(UnmanagedType.U1)]
			public byte clsid_b7;

			// Token: 0x040014A4 RID: 5284
			[MarshalAs(UnmanagedType.I4)]
			public int grfStateBits;

			// Token: 0x040014A5 RID: 5285
			[MarshalAs(UnmanagedType.I4)]
			public int reserved;
		}

		// Token: 0x020001D6 RID: 470
		[Serializable]
		[StructLayout(LayoutKind.Sequential)]
		public class COMRECT
		{
			// Token: 0x0600116B RID: 4459 RVA: 0x0005E738 File Offset: 0x0005CD38
			public COMRECT(int x, int y, int right, int bottom)
			{
				this.left = x;
				this.top = y;
				this.right = right;
				this.bottom = bottom;
			}

			// Token: 0x0600116C RID: 4460 RVA: 0x0005E75D File Offset: 0x0005CD5D
			public COMRECT(NativeMethods.RECT rect)
			{
				this.left = rect.left;
				this.top = rect.top;
				this.bottom = rect.bottom;
				this.right = rect.right;
			}

			// Token: 0x0600116D RID: 4461 RVA: 0x0005E795 File Offset: 0x0005CD95
			public void CopyTo(NativeMethods.COMRECT destRect)
			{
				destRect.left = this.left;
				destRect.right = this.right;
				destRect.top = this.top;
				destRect.bottom = this.bottom;
			}

			// Token: 0x17000343 RID: 835
			// (get) Token: 0x0600116E RID: 4462 RVA: 0x0005E7C7 File Offset: 0x0005CDC7
			public bool IsEmpty
			{
				get
				{
					return this.left == this.right && this.top == this.bottom;
				}
			}

			// Token: 0x0600116F RID: 4463 RVA: 0x0005E7E8 File Offset: 0x0005CDE8
			public override string ToString()
			{
				return string.Concat(new string[]
				{
					"Left = ",
					this.left.ToString(),
					" Top ",
					this.top.ToString(),
					" Right = ",
					this.right.ToString(),
					" Bottom = ",
					this.bottom.ToString()
				});
			}

			// Token: 0x040014A6 RID: 5286
			public int left;

			// Token: 0x040014A7 RID: 5287
			public int top;

			// Token: 0x040014A8 RID: 5288
			public int right;

			// Token: 0x040014A9 RID: 5289
			public int bottom;
		}

		// Token: 0x020001D7 RID: 471
		[StructLayout(LayoutKind.Sequential)]
		public sealed class tagOleMenuGroupWidths
		{
			// Token: 0x040014AA RID: 5290
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
			public int[] widths = new int[6];
		}

		// Token: 0x020001D8 RID: 472
		[StructLayout(LayoutKind.Sequential)]
		public sealed class POINTF
		{
			// Token: 0x040014AB RID: 5291
			[MarshalAs(UnmanagedType.R4)]
			public float x;

			// Token: 0x040014AC RID: 5292
			[MarshalAs(UnmanagedType.R4)]
			public float y;
		}

		// Token: 0x020001D9 RID: 473
		[StructLayout(LayoutKind.Sequential)]
		public sealed class OLEINPLACEFRAMEINFO
		{
			// Token: 0x040014AD RID: 5293
			[MarshalAs(UnmanagedType.U4)]
			public uint cb;

			// Token: 0x040014AE RID: 5294
			public bool fMDIApp;

			// Token: 0x040014AF RID: 5295
			public IntPtr hwndFrame;

			// Token: 0x040014B0 RID: 5296
			public IntPtr hAccel;

			// Token: 0x040014B1 RID: 5297
			[MarshalAs(UnmanagedType.U4)]
			public uint cAccelEntries;
		}

		// Token: 0x020001DA RID: 474
		[StructLayout(LayoutKind.Sequential)]
		public sealed class tagOLEVERB
		{
			// Token: 0x040014B2 RID: 5298
			public int lVerb;

			// Token: 0x040014B3 RID: 5299
			[MarshalAs(UnmanagedType.LPWStr)]
			public string lpszVerbName;

			// Token: 0x040014B4 RID: 5300
			[MarshalAs(UnmanagedType.U4)]
			public uint fuFlags;

			// Token: 0x040014B5 RID: 5301
			[MarshalAs(UnmanagedType.U4)]
			public uint grfAttribs;
		}

		// Token: 0x020001DB RID: 475
		[StructLayout(LayoutKind.Sequential)]
		public sealed class tagLOGPALETTE
		{
			// Token: 0x040014B6 RID: 5302
			[MarshalAs(UnmanagedType.U2)]
			public ushort palVersion;

			// Token: 0x040014B7 RID: 5303
			[MarshalAs(UnmanagedType.U2)]
			public ushort palNumEntries;
		}

		// Token: 0x020001DC RID: 476
		[StructLayout(LayoutKind.Sequential)]
		public sealed class tagCONTROLINFO
		{
			// Token: 0x06001175 RID: 4469 RVA: 0x0005E86C File Offset: 0x0005CE6C
			private static int SizeOf()
			{
				return Marshal.SizeOf(typeof(NativeMethods.tagCONTROLINFO));
			}

			// Token: 0x040014B8 RID: 5304
			[MarshalAs(UnmanagedType.U4)]
			public uint cb = (uint)NativeMethods.tagCONTROLINFO.SizeOf();

			// Token: 0x040014B9 RID: 5305
			public IntPtr hAccel;

			// Token: 0x040014BA RID: 5306
			[MarshalAs(UnmanagedType.U2)]
			public ushort cAccel;

			// Token: 0x040014BB RID: 5307
			[MarshalAs(UnmanagedType.U4)]
			public uint dwFlags;
		}

		// Token: 0x020001DD RID: 477
		[StructLayout(LayoutKind.Sequential)]
		public sealed class VARIANT
		{
			// Token: 0x17000344 RID: 836
			// (get) Token: 0x06001177 RID: 4471 RVA: 0x0005E890 File Offset: 0x0005CE90
			public bool Byref
			{
				get
				{
					return (this.vt & 16384) != 0;
				}
			}

			// Token: 0x06001178 RID: 4472 RVA: 0x0005E8A4 File Offset: 0x0005CEA4
			public void Clear()
			{
				if ((this.vt == 13 || this.vt == 9) && this.data1.Value != IntPtr.Zero)
				{
					Marshal.Release(this.data1.Value);
				}
				if (this.vt == 8 && this.data1.Value != IntPtr.Zero)
				{
					NativeMethods.VARIANT.SysFreeString(this.data1.Value);
				}
				this.data1.Value = (this.data2.Value = IntPtr.Zero);
				this.vt = 0;
			}

			// Token: 0x06001179 RID: 4473 RVA: 0x0005E944 File Offset: 0x0005CF44
			~VARIANT()
			{
				this.Clear();
			}

			// Token: 0x0600117A RID: 4474 RVA: 0x0005E970 File Offset: 0x0005CF70
			public void SuppressFinalize()
			{
				GC.SuppressFinalize(this);
			}

			// Token: 0x0600117B RID: 4475
			[DllImport("oleaut32.dll", CharSet = CharSet.Auto)]
			private static extern IntPtr SysAllocString([MarshalAs(UnmanagedType.LPWStr)] [In] string s);

			// Token: 0x0600117C RID: 4476
			[DllImport("oleaut32.dll", CharSet = CharSet.Auto)]
			private static extern void SysFreeString(IntPtr pbstr);

			// Token: 0x0600117D RID: 4477 RVA: 0x0005E978 File Offset: 0x0005CF78
			public void SetLong(long lVal)
			{
				this.data1.Value = (IntPtr)(lVal & (long)((ulong)-1));
				this.data2.Value = (IntPtr)(lVal >> 32 & (long)((ulong)-1));
			}

			// Token: 0x0600117E RID: 4478 RVA: 0x0005E9A8 File Offset: 0x0005CFA8
			public IntPtr ToCoTaskMemPtr()
			{
				IntPtr intPtr = Marshal.AllocCoTaskMem(16);
				Marshal.WriteInt16(intPtr, this.vt);
				Marshal.WriteInt16(intPtr, 2, this.reserved1);
				Marshal.WriteInt16(intPtr, 4, this.reserved2);
				Marshal.WriteInt16(intPtr, 6, this.reserved3);
				Marshal.WriteInt32(intPtr, 8, (int)this.data1.Value);
				Marshal.WriteInt32(intPtr, 12, (int)this.data2.Value);
				return intPtr;
			}

			// Token: 0x0600117F RID: 4479 RVA: 0x0005EA20 File Offset: 0x0005D020
			public object ToObject()
			{
				IntPtr intPtr = this.data1.Value;
				int num = (int)(this.vt & 4095);
				switch (num)
				{
				case 0:
					return null;
				case 1:
					return Convert.DBNull;
				case 2:
					if (this.Byref)
					{
						intPtr = (IntPtr)((int)Marshal.ReadInt16(intPtr));
					}
					return (short)(65535 & (int)((short)((int)intPtr)));
				case 3:
					break;
				default:
					switch (num)
					{
					case 16:
						if (this.Byref)
						{
							intPtr = (IntPtr)((int)Marshal.ReadByte(intPtr));
						}
						return (sbyte)(255 & (int)((sbyte)((int)intPtr)));
					case 17:
						if (this.Byref)
						{
							intPtr = (IntPtr)((int)Marshal.ReadByte(intPtr));
						}
						return byte.MaxValue & (byte)((int)intPtr);
					case 18:
						if (this.Byref)
						{
							intPtr = (IntPtr)((int)Marshal.ReadInt16(intPtr));
						}
						return ushort.MaxValue & (ushort)((int)intPtr);
					case 19:
					case 23:
						if (this.Byref)
						{
							intPtr = (IntPtr)Marshal.ReadInt32(intPtr);
						}
						return (uint)((int)intPtr);
					case 20:
					case 21:
					{
						long num2;
						if (this.Byref)
						{
							num2 = Marshal.ReadInt64(intPtr);
						}
						else
						{
							num2 = (long)((ulong)(((int)this.data1.Value & -1) | (int)this.data2.Value));
						}
						if (this.vt == 20)
						{
							return num2;
						}
						return (ulong)num2;
					}
					case 22:
						break;
					default:
						if (this.Byref)
						{
							intPtr = NativeMethods.VARIANT.GetRefInt(intPtr);
						}
						if (num <= 72)
						{
							switch (num)
							{
							case 4:
							case 5:
								throw new FormatException();
							case 6:
							{
								long num2 = (long)((ulong)(((int)this.data1.Value & -1) | (int)this.data2.Value));
								return new decimal(num2);
							}
							case 7:
								throw new FormatException();
							case 8:
							case 31:
								return Marshal.PtrToStringUni(intPtr);
							case 9:
							case 13:
								return Marshal.GetObjectForIUnknown(intPtr);
							case 10:
							case 15:
							case 16:
							case 17:
							case 18:
							case 19:
							case 20:
							case 21:
							case 22:
							case 23:
							case 24:
							case 26:
							case 27:
							case 28:
							case 29:
							case 32:
							case 33:
							case 34:
							case 35:
							case 36:
								break;
							case 11:
								return intPtr != IntPtr.Zero;
							case 12:
								return ((NativeMethods.VARIANT)UnsafeNativeMethods.PtrToStructure(intPtr, typeof(NativeMethods.VARIANT))).ToObject();
							case 14:
							{
								long num2 = (long)((ulong)(((int)this.data1.Value & -1) | (int)this.data2.Value));
								return new decimal(num2);
							}
							case 25:
								return intPtr;
							case 30:
								return Marshal.PtrToStringAnsi(intPtr);
							default:
								switch (num)
								{
								case 64:
								{
									long num2 = (long)((ulong)(((int)this.data1.Value & -1) | (int)this.data2.Value));
									return new DateTime(num2);
								}
								case 72:
									return (Guid)UnsafeNativeMethods.PtrToStructure(intPtr, typeof(Guid));
								}
								break;
							}
						}
						else if (num - 4095 > 1 && num != 8192 && num != 16384)
						{
						}
						return null;
					}
					break;
				}
				if (this.Byref)
				{
					intPtr = (IntPtr)Marshal.ReadInt32(intPtr);
				}
				return (int)intPtr;
			}

			// Token: 0x06001180 RID: 4480 RVA: 0x0005EDC0 File Offset: 0x0005D3C0
			private static IntPtr GetRefInt(IntPtr value)
			{
				return Marshal.ReadIntPtr(value);
			}

			// Token: 0x040014BC RID: 5308
			[MarshalAs(UnmanagedType.I2)]
			public short vt;

			// Token: 0x040014BD RID: 5309
			[MarshalAs(UnmanagedType.I2)]
			public short reserved1;

			// Token: 0x040014BE RID: 5310
			[MarshalAs(UnmanagedType.I2)]
			public short reserved2;

			// Token: 0x040014BF RID: 5311
			[MarshalAs(UnmanagedType.I2)]
			public short reserved3;

			// Token: 0x040014C0 RID: 5312
			public SecurityCriticalDataForSet<IntPtr> data1;

			// Token: 0x040014C1 RID: 5313
			public SecurityCriticalDataForSet<IntPtr> data2;
		}

		// Token: 0x020001DE RID: 478
		public enum tagVT
		{
			// Token: 0x040014C3 RID: 5315
			VT_EMPTY,
			// Token: 0x040014C4 RID: 5316
			VT_NULL,
			// Token: 0x040014C5 RID: 5317
			VT_I2,
			// Token: 0x040014C6 RID: 5318
			VT_I4,
			// Token: 0x040014C7 RID: 5319
			VT_R4,
			// Token: 0x040014C8 RID: 5320
			VT_R8,
			// Token: 0x040014C9 RID: 5321
			VT_CY,
			// Token: 0x040014CA RID: 5322
			VT_DATE,
			// Token: 0x040014CB RID: 5323
			VT_BSTR,
			// Token: 0x040014CC RID: 5324
			VT_DISPATCH,
			// Token: 0x040014CD RID: 5325
			VT_ERROR,
			// Token: 0x040014CE RID: 5326
			VT_BOOL,
			// Token: 0x040014CF RID: 5327
			VT_VARIANT,
			// Token: 0x040014D0 RID: 5328
			VT_UNKNOWN,
			// Token: 0x040014D1 RID: 5329
			VT_DECIMAL,
			// Token: 0x040014D2 RID: 5330
			VT_I1 = 16,
			// Token: 0x040014D3 RID: 5331
			VT_UI1,
			// Token: 0x040014D4 RID: 5332
			VT_UI2,
			// Token: 0x040014D5 RID: 5333
			VT_UI4,
			// Token: 0x040014D6 RID: 5334
			VT_I8,
			// Token: 0x040014D7 RID: 5335
			VT_UI8,
			// Token: 0x040014D8 RID: 5336
			VT_INT,
			// Token: 0x040014D9 RID: 5337
			VT_UINT,
			// Token: 0x040014DA RID: 5338
			VT_VOID,
			// Token: 0x040014DB RID: 5339
			VT_HRESULT,
			// Token: 0x040014DC RID: 5340
			VT_PTR,
			// Token: 0x040014DD RID: 5341
			VT_SAFEARRAY,
			// Token: 0x040014DE RID: 5342
			VT_CARRAY,
			// Token: 0x040014DF RID: 5343
			VT_USERDEFINED,
			// Token: 0x040014E0 RID: 5344
			VT_LPSTR,
			// Token: 0x040014E1 RID: 5345
			VT_LPWSTR,
			// Token: 0x040014E2 RID: 5346
			VT_RECORD = 36,
			// Token: 0x040014E3 RID: 5347
			VT_FILETIME = 64,
			// Token: 0x040014E4 RID: 5348
			VT_BLOB,
			// Token: 0x040014E5 RID: 5349
			VT_STREAM,
			// Token: 0x040014E6 RID: 5350
			VT_STORAGE,
			// Token: 0x040014E7 RID: 5351
			VT_STREAMED_OBJECT,
			// Token: 0x040014E8 RID: 5352
			VT_STORED_OBJECT,
			// Token: 0x040014E9 RID: 5353
			VT_BLOB_OBJECT,
			// Token: 0x040014EA RID: 5354
			VT_CF,
			// Token: 0x040014EB RID: 5355
			VT_CLSID,
			// Token: 0x040014EC RID: 5356
			VT_BSTR_BLOB = 4095,
			// Token: 0x040014ED RID: 5357
			VT_VECTOR,
			// Token: 0x040014EE RID: 5358
			VT_ARRAY = 8192,
			// Token: 0x040014EF RID: 5359
			VT_BYREF = 16384,
			// Token: 0x040014F0 RID: 5360
			VT_RESERVED = 32768,
			// Token: 0x040014F1 RID: 5361
			VT_ILLEGAL = 65535,
			// Token: 0x040014F2 RID: 5362
			VT_ILLEGALMASKED = 4095,
			// Token: 0x040014F3 RID: 5363
			VT_TYPEMASK = 4095
		}

		// Token: 0x020001DF RID: 479
		// (Invoke) Token: 0x06001183 RID: 4483
		public delegate void TimerProc(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

		// Token: 0x020001E0 RID: 480
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
		public struct HIGHCONTRAST_I
		{
			// Token: 0x040014F4 RID: 5364
			public int cbSize;

			// Token: 0x040014F5 RID: 5365
			public int dwFlags;

			// Token: 0x040014F6 RID: 5366
			public IntPtr lpszDefaultScheme;
		}

		// Token: 0x020001E1 RID: 481
		[StructLayout(LayoutKind.Sequential)]
		public sealed class DISPPARAMS
		{
			// Token: 0x040014F7 RID: 5367
			public IntPtr rgvarg;

			// Token: 0x040014F8 RID: 5368
			public IntPtr rgdispidNamedArgs;

			// Token: 0x040014F9 RID: 5369
			[MarshalAs(UnmanagedType.U4)]
			public uint cArgs;

			// Token: 0x040014FA RID: 5370
			[MarshalAs(UnmanagedType.U4)]
			public uint cNamedArgs;
		}

		// Token: 0x020001E2 RID: 482
		[StructLayout(LayoutKind.Sequential)]
		public class EXCEPINFO
		{
			// Token: 0x040014FB RID: 5371
			[MarshalAs(UnmanagedType.U2)]
			public ushort wCode;

			// Token: 0x040014FC RID: 5372
			[MarshalAs(UnmanagedType.U2)]
			public ushort wReserved;

			// Token: 0x040014FD RID: 5373
			[MarshalAs(UnmanagedType.BStr)]
			public string bstrSource;

			// Token: 0x040014FE RID: 5374
			[MarshalAs(UnmanagedType.BStr)]
			public string bstrDescription;

			// Token: 0x040014FF RID: 5375
			[MarshalAs(UnmanagedType.BStr)]
			public string bstrHelpFile;

			// Token: 0x04001500 RID: 5376
			[MarshalAs(UnmanagedType.U4)]
			public uint dwHelpContext;

			// Token: 0x04001501 RID: 5377
			public IntPtr pvReserved;

			// Token: 0x04001502 RID: 5378
			public IntPtr pfnDeferredFillIn;

			// Token: 0x04001503 RID: 5379
			[MarshalAs(UnmanagedType.I4)]
			public int scode;
		}

		// Token: 0x020001E3 RID: 483
		public struct WINDOWPOS
		{
			// Token: 0x04001504 RID: 5380
			public IntPtr hwnd;

			// Token: 0x04001505 RID: 5381
			public IntPtr hwndInsertAfter;

			// Token: 0x04001506 RID: 5382
			public int x;

			// Token: 0x04001507 RID: 5383
			public int y;

			// Token: 0x04001508 RID: 5384
			public int cx;

			// Token: 0x04001509 RID: 5385
			public int cy;

			// Token: 0x0400150A RID: 5386
			public int flags;
		}

		// Token: 0x020001E4 RID: 484
		[StructLayout(LayoutKind.Sequential)]
		public class MINMAXINFO
		{
			// Token: 0x0400150B RID: 5387
			public NativeMethods.POINT ptReserved = new NativeMethods.POINT();

			// Token: 0x0400150C RID: 5388
			public NativeMethods.POINT ptMaxSize = new NativeMethods.POINT();

			// Token: 0x0400150D RID: 5389
			public NativeMethods.POINT ptMaxPosition = new NativeMethods.POINT();

			// Token: 0x0400150E RID: 5390
			public NativeMethods.POINT ptMinTrackSize = new NativeMethods.POINT();

			// Token: 0x0400150F RID: 5391
			public NativeMethods.POINT ptMaxTrackSize = new NativeMethods.POINT();
		}

		// Token: 0x020001E5 RID: 485
		internal abstract class CharBuffer
		{
			// Token: 0x06001189 RID: 4489 RVA: 0x0005EE07 File Offset: 0x0005D407
			internal static NativeMethods.CharBuffer CreateBuffer(int size)
			{
				if (Marshal.SystemDefaultCharSize == 1)
				{
					return new NativeMethods.AnsiCharBuffer(size);
				}
				return new NativeMethods.UnicodeCharBuffer(size);
			}

			// Token: 0x0600118A RID: 4490
			internal abstract IntPtr AllocCoTaskMem();

			// Token: 0x0600118B RID: 4491
			internal abstract string GetString();

			// Token: 0x0600118C RID: 4492
			internal abstract void PutCoTaskMem(IntPtr ptr);

			// Token: 0x0600118D RID: 4493
			internal abstract void PutString(string s);

			// Token: 0x17000345 RID: 837
			// (get) Token: 0x0600118E RID: 4494
			internal abstract int Length { get; }
		}

		// Token: 0x020001E6 RID: 486
		internal class AnsiCharBuffer : NativeMethods.CharBuffer
		{
			// Token: 0x06001190 RID: 4496 RVA: 0x0005EE1E File Offset: 0x0005D41E
			internal AnsiCharBuffer(int size)
			{
				this.buffer = new byte[size];
			}

			// Token: 0x17000346 RID: 838
			// (get) Token: 0x06001191 RID: 4497 RVA: 0x0005EE32 File Offset: 0x0005D432
			internal override int Length
			{
				get
				{
					return this.buffer.Length;
				}
			}

			// Token: 0x06001192 RID: 4498 RVA: 0x0005EE3C File Offset: 0x0005D43C
			internal override IntPtr AllocCoTaskMem()
			{
				IntPtr intPtr = Marshal.AllocCoTaskMem(this.buffer.Length);
				Marshal.Copy(this.buffer, 0, intPtr, this.buffer.Length);
				return intPtr;
			}

			// Token: 0x06001193 RID: 4499 RVA: 0x0005EE70 File Offset: 0x0005D470
			internal override string GetString()
			{
				int num = this.offset;
				while (num < this.buffer.Length && this.buffer[num] != 0)
				{
					num++;
				}
				string @string = Encoding.Default.GetString(this.buffer, this.offset, num - this.offset);
				if (num < this.buffer.Length)
				{
					num++;
				}
				this.offset = num;
				return @string;
			}

			// Token: 0x06001194 RID: 4500 RVA: 0x0005EED3 File Offset: 0x0005D4D3
			internal override void PutCoTaskMem(IntPtr ptr)
			{
				Marshal.Copy(ptr, this.buffer, 0, this.buffer.Length);
				this.offset = 0;
			}

			// Token: 0x06001195 RID: 4501 RVA: 0x0005EEF4 File Offset: 0x0005D4F4
			internal override void PutString(string s)
			{
				byte[] bytes = Encoding.Default.GetBytes(s);
				int num = Math.Min(bytes.Length, this.buffer.Length - this.offset);
				Array.Copy(bytes, 0, this.buffer, this.offset, num);
				this.offset += num;
				if (this.offset < this.buffer.Length)
				{
					byte[] array = this.buffer;
					int num2 = this.offset;
					this.offset = num2 + 1;
					array[num2] = 0;
				}
			}

			// Token: 0x04001510 RID: 5392
			internal byte[] buffer;

			// Token: 0x04001511 RID: 5393
			internal int offset;
		}

		// Token: 0x020001E7 RID: 487
		internal class UnicodeCharBuffer : NativeMethods.CharBuffer
		{
			// Token: 0x06001196 RID: 4502 RVA: 0x0005EF6E File Offset: 0x0005D56E
			internal UnicodeCharBuffer(int size)
			{
				this.buffer = new char[size];
			}

			// Token: 0x17000347 RID: 839
			// (get) Token: 0x06001197 RID: 4503 RVA: 0x0005EF82 File Offset: 0x0005D582
			internal override int Length
			{
				get
				{
					return this.buffer.Length;
				}
			}

			// Token: 0x06001198 RID: 4504 RVA: 0x0005EF8C File Offset: 0x0005D58C
			internal override IntPtr AllocCoTaskMem()
			{
				IntPtr intPtr = Marshal.AllocCoTaskMem(this.buffer.Length * 2);
				Marshal.Copy(this.buffer, 0, intPtr, this.buffer.Length);
				return intPtr;
			}

			// Token: 0x06001199 RID: 4505 RVA: 0x0005EFC0 File Offset: 0x0005D5C0
			internal override string GetString()
			{
				int num = this.offset;
				while (num < this.buffer.Length && this.buffer[num] != '\0')
				{
					num++;
				}
				string result = new string(this.buffer, this.offset, num - this.offset);
				if (num < this.buffer.Length)
				{
					num++;
				}
				this.offset = num;
				return result;
			}

			// Token: 0x0600119A RID: 4506 RVA: 0x0005F01E File Offset: 0x0005D61E
			internal override void PutCoTaskMem(IntPtr ptr)
			{
				Marshal.Copy(ptr, this.buffer, 0, this.buffer.Length);
				this.offset = 0;
			}

			// Token: 0x0600119B RID: 4507 RVA: 0x0005F03C File Offset: 0x0005D63C
			internal override void PutString(string s)
			{
				int num = Math.Min(s.Length, this.buffer.Length - this.offset);
				s.CopyTo(0, this.buffer, this.offset, num);
				this.offset += num;
				if (this.offset < this.buffer.Length)
				{
					char[] array = this.buffer;
					int num2 = this.offset;
					this.offset = num2 + 1;
					array[num2] = 0;
				}
			}

			// Token: 0x04001512 RID: 5394
			internal char[] buffer;

			// Token: 0x04001513 RID: 5395
			internal int offset;
		}

		// Token: 0x020001E8 RID: 488
		public static class CommonHandles
		{
			// Token: 0x04001514 RID: 5396
			public static readonly int Accelerator = HandleCollector.RegisterType("Accelerator", 80, 50);

			// Token: 0x04001515 RID: 5397
			public static readonly int Cursor = HandleCollector.RegisterType("Cursor", 20, 500);

			// Token: 0x04001516 RID: 5398
			public static readonly int EMF = HandleCollector.RegisterType("EnhancedMetaFile", 20, 500);

			// Token: 0x04001517 RID: 5399
			public static readonly int Find = HandleCollector.RegisterType("Find", 0, 1000);

			// Token: 0x04001518 RID: 5400
			public static readonly int GDI = HandleCollector.RegisterType("GDI", 50, 500);

			// Token: 0x04001519 RID: 5401
			public static readonly int HDC = HandleCollector.RegisterType("HDC", 100, 2);

			// Token: 0x0400151A RID: 5402
			public static readonly int Icon = HandleCollector.RegisterType("Icon", 20, 500);

			// Token: 0x0400151B RID: 5403
			public static readonly int Kernel = HandleCollector.RegisterType("Kernel", 0, 1000);

			// Token: 0x0400151C RID: 5404
			public static readonly int Menu = HandleCollector.RegisterType("Menu", 30, 1000);

			// Token: 0x0400151D RID: 5405
			public static readonly int Window = HandleCollector.RegisterType("Window", 5, 1000);
		}

		// Token: 0x020001E9 RID: 489
		public struct SYSTEM_POWER_STATUS
		{
			// Token: 0x0400151E RID: 5406
			public byte ACLineStatus;

			// Token: 0x0400151F RID: 5407
			public byte BatteryFlag;

			// Token: 0x04001520 RID: 5408
			public byte BatteryLifePercent;

			// Token: 0x04001521 RID: 5409
			public byte Reserved1;

			// Token: 0x04001522 RID: 5410
			public int BatteryLifeTime;

			// Token: 0x04001523 RID: 5411
			public int BatteryFullLifeTime;
		}

		// Token: 0x020001EA RID: 490
		// (Invoke) Token: 0x0600119E RID: 4510
		internal delegate void WinEventProcDef(int winEventHook, int eventId, IntPtr hwnd, int idObject, int idChild, int eventThread, int eventTime);

		// Token: 0x020001EB RID: 491
		public enum WebBrowserReadyState
		{
			// Token: 0x04001525 RID: 5413
			UnInitialized,
			// Token: 0x04001526 RID: 5414
			Loading,
			// Token: 0x04001527 RID: 5415
			Loaded,
			// Token: 0x04001528 RID: 5416
			Interactive,
			// Token: 0x04001529 RID: 5417
			Complete
		}

		// Token: 0x020001EC RID: 492
		public struct RAWINPUTDEVICELIST
		{
			// Token: 0x0400152A RID: 5418
			public IntPtr hDevice;

			// Token: 0x0400152B RID: 5419
			public uint dwType;
		}

		// Token: 0x020001ED RID: 493
		public struct RID_DEVICE_INFO_MOUSE
		{
			// Token: 0x0400152C RID: 5420
			public uint dwId;

			// Token: 0x0400152D RID: 5421
			public uint dwNumberOfButtons;

			// Token: 0x0400152E RID: 5422
			public uint dwSampleRate;
		}

		// Token: 0x020001EE RID: 494
		public struct RID_DEVICE_INFO_KEYBOARD
		{
			// Token: 0x0400152F RID: 5423
			public uint dwType;

			// Token: 0x04001530 RID: 5424
			public uint dwSubType;

			// Token: 0x04001531 RID: 5425
			public uint dwKeyboardMode;

			// Token: 0x04001532 RID: 5426
			public uint dwNumberOfFunctionKeys;

			// Token: 0x04001533 RID: 5427
			public uint dwNumberOfIndicators;

			// Token: 0x04001534 RID: 5428
			public uint dwNumberOfKeysTotal;
		}

		// Token: 0x020001EF RID: 495
		public struct RID_DEVICE_INFO_HID
		{
			// Token: 0x04001535 RID: 5429
			public uint dwVendorId;

			// Token: 0x04001536 RID: 5430
			public uint dwProductId;

			// Token: 0x04001537 RID: 5431
			public uint dwVersionNumber;

			// Token: 0x04001538 RID: 5432
			public ushort usUsagePage;

			// Token: 0x04001539 RID: 5433
			public ushort usUsage;
		}

		// Token: 0x020001F0 RID: 496
		[StructLayout(LayoutKind.Explicit)]
		public struct RID_DEVICE_INFO
		{
			// Token: 0x0400153A RID: 5434
			[FieldOffset(0)]
			public uint cbSize;

			// Token: 0x0400153B RID: 5435
			[FieldOffset(4)]
			public uint dwType;

			// Token: 0x0400153C RID: 5436
			[FieldOffset(8)]
			public NativeMethods.RID_DEVICE_INFO_MOUSE mouse;

			// Token: 0x0400153D RID: 5437
			[FieldOffset(8)]
			public NativeMethods.RID_DEVICE_INFO_KEYBOARD keyboard;

			// Token: 0x0400153E RID: 5438
			[FieldOffset(8)]
			public NativeMethods.RID_DEVICE_INFO_HID hid;
		}

		// Token: 0x020001F1 RID: 497
		public struct BLENDFUNCTION
		{
			// Token: 0x0400153F RID: 5439
			public byte BlendOp;

			// Token: 0x04001540 RID: 5440
			public byte BlendFlags;

			// Token: 0x04001541 RID: 5441
			public byte SourceConstantAlpha;

			// Token: 0x04001542 RID: 5442
			public byte AlphaFormat;
		}

		// Token: 0x020001F2 RID: 498
		public enum WTS_INFO_CLASS
		{
			// Token: 0x04001544 RID: 5444
			WTSInitialProgram,
			// Token: 0x04001545 RID: 5445
			WTSApplicationName,
			// Token: 0x04001546 RID: 5446
			WTSWorkingDirectory,
			// Token: 0x04001547 RID: 5447
			WTSOEMId,
			// Token: 0x04001548 RID: 5448
			WTSSessionId,
			// Token: 0x04001549 RID: 5449
			WTSUserName,
			// Token: 0x0400154A RID: 5450
			WTSWinStationName,
			// Token: 0x0400154B RID: 5451
			WTSDomainName,
			// Token: 0x0400154C RID: 5452
			WTSConnectState,
			// Token: 0x0400154D RID: 5453
			WTSClientBuildNumber,
			// Token: 0x0400154E RID: 5454
			WTSClientName,
			// Token: 0x0400154F RID: 5455
			WTSClientDirectory,
			// Token: 0x04001550 RID: 5456
			WTSClientProductId,
			// Token: 0x04001551 RID: 5457
			WTSClientHardwareId,
			// Token: 0x04001552 RID: 5458
			WTSClientAddress,
			// Token: 0x04001553 RID: 5459
			WTSClientDisplay,
			// Token: 0x04001554 RID: 5460
			WTSClientProtocolType,
			// Token: 0x04001555 RID: 5461
			WTSIdleTime,
			// Token: 0x04001556 RID: 5462
			WTSLogonTime,
			// Token: 0x04001557 RID: 5463
			WTSIncomingBytes,
			// Token: 0x04001558 RID: 5464
			WTSOutgoingBytes,
			// Token: 0x04001559 RID: 5465
			WTSIncomingFrames,
			// Token: 0x0400155A RID: 5466
			WTSOutgoingFrames,
			// Token: 0x0400155B RID: 5467
			WTSClientInfo,
			// Token: 0x0400155C RID: 5468
			WTSSessionInfo,
			// Token: 0x0400155D RID: 5469
			WTSSessionInfoEx,
			// Token: 0x0400155E RID: 5470
			WTSConfigInfo,
			// Token: 0x0400155F RID: 5471
			WTSValidationInfo,
			// Token: 0x04001560 RID: 5472
			WTSSessionAddressV4,
			// Token: 0x04001561 RID: 5473
			WTSIsRemoteSession
		}

		// Token: 0x020001F3 RID: 499
		public enum WTS_CONNECTSTATE_CLASS
		{
			// Token: 0x04001563 RID: 5475
			WTSActive,
			// Token: 0x04001564 RID: 5476
			WTSConnected,
			// Token: 0x04001565 RID: 5477
			WTSConnectQuery,
			// Token: 0x04001566 RID: 5478
			WTSShadow,
			// Token: 0x04001567 RID: 5479
			WTSDisconnected,
			// Token: 0x04001568 RID: 5480
			WTSIdle,
			// Token: 0x04001569 RID: 5481
			WTSListen,
			// Token: 0x0400156A RID: 5482
			WTSReset,
			// Token: 0x0400156B RID: 5483
			WTSDown,
			// Token: 0x0400156C RID: 5484
			WTSInit
		}

		// Token: 0x020001F4 RID: 500
		internal enum PROCESS_DPI_AWARENESS
		{
			// Token: 0x0400156E RID: 5486
			PROCESS_DPI_UNAWARE,
			// Token: 0x0400156F RID: 5487
			PROCESS_SYSTEM_DPI_AWARE,
			// Token: 0x04001570 RID: 5488
			PROCESS_PER_MONITOR_DPI_AWARE
		}

		// Token: 0x020001F5 RID: 501
		internal enum DPI_AWARENESS
		{
			// Token: 0x04001572 RID: 5490
			DPI_AWARENESS_INVALID = -1,
			// Token: 0x04001573 RID: 5491
			DPI_AWARENESS_UNAWARE,
			// Token: 0x04001574 RID: 5492
			DPI_AWARENESS_SYSTEM_AWARE,
			// Token: 0x04001575 RID: 5493
			DPI_AWARENESS_PER_MONITOR_AWARE
		}

		// Token: 0x020001F6 RID: 502
		internal enum DPI_HOSTING_BEHAVIOR
		{
			// Token: 0x04001577 RID: 5495
			DPI_HOSTING_BEHAVIOR_INVALID = -1,
			// Token: 0x04001578 RID: 5496
			DPI_HOSTING_BEHAVIOR_DEFAULT,
			// Token: 0x04001579 RID: 5497
			DPI_HOSTING_BEHAVIOR_MIXED
		}

		// Token: 0x020001F7 RID: 503
		// (Invoke) Token: 0x060011A2 RID: 4514
		[return: MarshalAs(UnmanagedType.Bool)]
		internal delegate bool MonitorEnumProc(IntPtr hMonitor, IntPtr hdcMonitor, ref NativeMethods.RECT lprcMonitor, IntPtr dwData);

		// Token: 0x020001F8 RID: 504
		internal enum MONITOR_DPI_TYPE
		{
			// Token: 0x0400157B RID: 5499
			MDT_EFFECTIVE_DPI,
			// Token: 0x0400157C RID: 5500
			MDT_ANGULAR_DPI,
			// Token: 0x0400157D RID: 5501
			MDT_RAW_DPI,
			// Token: 0x0400157E RID: 5502
			MDT_DEFAULT = 0
		}

		// Token: 0x020001F9 RID: 505
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		internal sealed class OSVERSIONINFOEX
		{
			// Token: 0x060011A5 RID: 4517 RVA: 0x0005F18F File Offset: 0x0005D78F
			private static int SizeOf()
			{
				return Marshal.SizeOf(typeof(NativeMethods.OSVERSIONINFOEX));
			}

			// Token: 0x0400157F RID: 5503
			public int osVersionInfoSize = NativeMethods.OSVERSIONINFOEX.SizeOf();

			// Token: 0x04001580 RID: 5504
			public int majorVersion;

			// Token: 0x04001581 RID: 5505
			public int minorVersion;

			// Token: 0x04001582 RID: 5506
			public int buildNumber;

			// Token: 0x04001583 RID: 5507
			public int platformId;

			// Token: 0x04001584 RID: 5508
			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
			public string csdVersion;

			// Token: 0x04001585 RID: 5509
			public short servicePackMajor;

			// Token: 0x04001586 RID: 5510
			public short servicePackMinor;

			// Token: 0x04001587 RID: 5511
			public short suiteMask;

			// Token: 0x04001588 RID: 5512
			public byte productType;

			// Token: 0x04001589 RID: 5513
			public byte reserved;
		}

		// Token: 0x020001FA RID: 506
		[Guid("79eac9ee-baf9-11ce-8c82-00aa004ba90b")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[ComImport]
		internal interface IInternetSecurityMgrSite
		{
			// Token: 0x060011A7 RID: 4519
			void GetWindow(ref IntPtr phwnd);

			// Token: 0x060011A8 RID: 4520
			void EnableModeless(bool fEnable);
		}

		// Token: 0x020001FB RID: 507
		[StructLayout(LayoutKind.Sequential)]
		internal class OLECMD
		{
			// Token: 0x0400158A RID: 5514
			[MarshalAs(UnmanagedType.U4)]
			public int cmdID;

			// Token: 0x0400158B RID: 5515
			[MarshalAs(UnmanagedType.U4)]
			public int cmdf;
		}

		// Token: 0x020001FC RID: 508
		[StructLayout(LayoutKind.Sequential)]
		internal class GUID
		{
			// Token: 0x060011AA RID: 4522 RVA: 0x0005F1B3 File Offset: 0x0005D7B3
			public GUID(Guid guid)
			{
				this.guid = guid;
			}

			// Token: 0x0400158C RID: 5516
			public Guid guid;
		}

		// Token: 0x020001FD RID: 509
		[ComVisible(true)]
		[Guid("B722BCCB-4E68-101B-A2BC-00AA00404770")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[ComImport]
		internal interface IOleCommandTarget
		{
			// Token: 0x060011AB RID: 4523
			[PreserveSig]
			[return: MarshalAs(UnmanagedType.I4)]
			int QueryStatus(NativeMethods.GUID pguidCmdGroup, int cCmds, [In] [Out] NativeMethods.OLECMD prgCmds, [In] [Out] IntPtr pCmdText);

			// Token: 0x060011AC RID: 4524
			[PreserveSig]
			[return: MarshalAs(UnmanagedType.I4)]
			int Exec(NativeMethods.GUID pguidCmdGroup, int nCmdID, int nCmdexecopt, [MarshalAs(UnmanagedType.LPArray)] [In] object[] pvaIn, int pvaOut);
		}

		// Token: 0x020001FE RID: 510
		[ComVisible(true)]
		[StructLayout(LayoutKind.Sequential)]
		internal class DOCHOSTUIINFO
		{
			// Token: 0x060011AD RID: 4525 RVA: 0x0005F1C2 File Offset: 0x0005D7C2
			private static int SizeOf()
			{
				return Marshal.SizeOf(typeof(NativeMethods.DOCHOSTUIINFO));
			}

			// Token: 0x0400158D RID: 5517
			[MarshalAs(UnmanagedType.U4)]
			internal int cbSize = NativeMethods.DOCHOSTUIINFO.SizeOf();

			// Token: 0x0400158E RID: 5518
			[MarshalAs(UnmanagedType.I4)]
			internal int dwFlags;

			// Token: 0x0400158F RID: 5519
			[MarshalAs(UnmanagedType.I4)]
			internal int dwDoubleClick;

			// Token: 0x04001590 RID: 5520
			[MarshalAs(UnmanagedType.I4)]
			internal int dwReserved1;

			// Token: 0x04001591 RID: 5521
			[MarshalAs(UnmanagedType.I4)]
			internal int dwReserved2;
		}

		// Token: 0x020001FF RID: 511
		public enum DOCHOSTUIFLAG
		{
			// Token: 0x04001593 RID: 5523
			DIALOG = 1,
			// Token: 0x04001594 RID: 5524
			DISABLE_HELP_MENU,
			// Token: 0x04001595 RID: 5525
			NO3DBORDER = 4,
			// Token: 0x04001596 RID: 5526
			SCROLL_NO = 8,
			// Token: 0x04001597 RID: 5527
			DISABLE_SCRIPT_INACTIVE = 16,
			// Token: 0x04001598 RID: 5528
			OPENNEWWIN = 32,
			// Token: 0x04001599 RID: 5529
			DISABLE_OFFSCREEN = 64,
			// Token: 0x0400159A RID: 5530
			FLAT_SCROLLBAR = 128,
			// Token: 0x0400159B RID: 5531
			DIV_BLOCKDEFAULT = 256,
			// Token: 0x0400159C RID: 5532
			ACTIVATE_CLIENTHIT_ONLY = 512,
			// Token: 0x0400159D RID: 5533
			NO3DOUTERBORDER = 2097152,
			// Token: 0x0400159E RID: 5534
			ENABLE_FORMS_AUTOCOMPLETE = 16384,
			// Token: 0x0400159F RID: 5535
			ENABLE_INPLACE_NAVIGATION = 65536,
			// Token: 0x040015A0 RID: 5536
			IME_ENABLE_RECONVERSION = 131072,
			// Token: 0x040015A1 RID: 5537
			THEME = 262144,
			// Token: 0x040015A2 RID: 5538
			NOTHEME = 524288,
			// Token: 0x040015A3 RID: 5539
			DISABLE_COOKIE = 1024,
			// Token: 0x040015A4 RID: 5540
			NOPICS = 1048576,
			// Token: 0x040015A5 RID: 5541
			DISABLE_EDIT_NS_FIXUP = 4194304,
			// Token: 0x040015A6 RID: 5542
			LOCAL_MACHINE_ACCESS_CHECK = 8388608,
			// Token: 0x040015A7 RID: 5543
			DISABLE_UNTRUSTEDPROTOCOL = 16777216,
			// Token: 0x040015A8 RID: 5544
			HOST_NAVIGATES = 33554432,
			// Token: 0x040015A9 RID: 5545
			ENABLE_REDIRECT_NOTIFICATION = 67108864
		}

		// Token: 0x02000200 RID: 512
		public enum DOCHOSTUIDBLCLICK
		{
			// Token: 0x040015AB RID: 5547
			DEFAULT,
			// Token: 0x040015AC RID: 5548
			SHOWPROPERTIES,
			// Token: 0x040015AD RID: 5549
			SHOWCODE
		}

		// Token: 0x02000201 RID: 513
		[StructLayout(LayoutKind.Sequential)]
		internal class ICONINFO
		{
			// Token: 0x040015AE RID: 5550
			public bool fIcon;

			// Token: 0x040015AF RID: 5551
			public int xHotspot;

			// Token: 0x040015B0 RID: 5552
			public int yHotspot;

			// Token: 0x040015B1 RID: 5553
			public NativeMethods.BitmapHandle hbmMask;

			// Token: 0x040015B2 RID: 5554
			public NativeMethods.BitmapHandle hbmColor;
		}

		// Token: 0x02000202 RID: 514
		internal abstract class WpfSafeHandle : SafeHandleZeroOrMinusOneIsInvalid
		{
			// Token: 0x060011B0 RID: 4528 RVA: 0x0005F1E6 File Offset: 0x0005D7E6
			protected WpfSafeHandle(bool ownsHandle, int collectorId) : base(ownsHandle)
			{
				HandleCollector.Add(collectorId);
				this._collectorId = collectorId;
			}

			// Token: 0x060011B1 RID: 4529 RVA: 0x0005F1FC File Offset: 0x0005D7FC
			protected override void Dispose(bool disposing)
			{
				HandleCollector.Remove(this._collectorId);
				base.Dispose(disposing);
			}

			// Token: 0x040015B3 RID: 5555
			private int _collectorId;
		}

		// Token: 0x02000203 RID: 515
		internal sealed class BitmapHandle : NativeMethods.WpfSafeHandle
		{
			// Token: 0x060011B2 RID: 4530 RVA: 0x0005F210 File Offset: 0x0005D810
			private BitmapHandle() : this(true)
			{
			}

			// Token: 0x060011B3 RID: 4531 RVA: 0x0005F219 File Offset: 0x0005D819
			private BitmapHandle(bool ownsHandle) : base(ownsHandle, NativeMethods.CommonHandles.GDI)
			{
			}

			// Token: 0x060011B4 RID: 4532 RVA: 0x0005F227 File Offset: 0x0005D827
			[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
			protected override bool ReleaseHandle()
			{
				return UnsafeNativeMethods.DeleteObject(this.handle);
			}

			// Token: 0x060011B5 RID: 4533 RVA: 0x0005F234 File Offset: 0x0005D834
			internal HandleRef MakeHandleRef(object obj)
			{
				return new HandleRef(obj, this.handle);
			}

			// Token: 0x060011B6 RID: 4534 RVA: 0x0005F242 File Offset: 0x0005D842
			internal static NativeMethods.BitmapHandle CreateFromHandle(IntPtr hbitmap, bool ownsHandle = true)
			{
				return new NativeMethods.BitmapHandle(ownsHandle)
				{
					handle = hbitmap
				};
			}
		}

		// Token: 0x02000204 RID: 516
		internal sealed class IconHandle : NativeMethods.WpfSafeHandle
		{
			// Token: 0x060011B7 RID: 4535 RVA: 0x0005F251 File Offset: 0x0005D851
			private IconHandle() : base(true, NativeMethods.CommonHandles.Icon)
			{
			}

			// Token: 0x060011B8 RID: 4536 RVA: 0x0005F25F File Offset: 0x0005D85F
			[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
			protected override bool ReleaseHandle()
			{
				return UnsafeNativeMethods.DestroyIcon(this.handle);
			}

			// Token: 0x060011B9 RID: 4537 RVA: 0x0005F26C File Offset: 0x0005D86C
			internal static NativeMethods.IconHandle GetInvalidIcon()
			{
				return new NativeMethods.IconHandle();
			}

			// Token: 0x060011BA RID: 4538 RVA: 0x0005F273 File Offset: 0x0005D873
			internal IntPtr CriticalGetHandle()
			{
				return this.handle;
			}
		}

		// Token: 0x02000205 RID: 517
		internal sealed class CursorHandle : NativeMethods.WpfSafeHandle
		{
			// Token: 0x060011BB RID: 4539 RVA: 0x0005F27B File Offset: 0x0005D87B
			private CursorHandle() : base(true, NativeMethods.CommonHandles.Cursor)
			{
			}

			// Token: 0x060011BC RID: 4540 RVA: 0x0005F289 File Offset: 0x0005D889
			[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
			protected override bool ReleaseHandle()
			{
				return UnsafeNativeMethods.DestroyCursor(this.handle);
			}

			// Token: 0x060011BD RID: 4541 RVA: 0x0005F296 File Offset: 0x0005D896
			internal static NativeMethods.CursorHandle GetInvalidCursor()
			{
				return new NativeMethods.CursorHandle();
			}
		}

		// Token: 0x02000206 RID: 518
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
		public class WNDCLASSEX_I
		{
			// Token: 0x040015B4 RID: 5556
			public int cbSize;

			// Token: 0x040015B5 RID: 5557
			public int style;

			// Token: 0x040015B6 RID: 5558
			public IntPtr lpfnWndProc = IntPtr.Zero;

			// Token: 0x040015B7 RID: 5559
			public int cbClsExtra;

			// Token: 0x040015B8 RID: 5560
			public int cbWndExtra;

			// Token: 0x040015B9 RID: 5561
			public IntPtr hInstance = IntPtr.Zero;

			// Token: 0x040015BA RID: 5562
			public IntPtr hIcon = IntPtr.Zero;

			// Token: 0x040015BB RID: 5563
			public IntPtr hCursor = IntPtr.Zero;

			// Token: 0x040015BC RID: 5564
			public IntPtr hbrBackground = IntPtr.Zero;

			// Token: 0x040015BD RID: 5565
			public IntPtr lpszMenuName = IntPtr.Zero;

			// Token: 0x040015BE RID: 5566
			public IntPtr lpszClassName = IntPtr.Zero;

			// Token: 0x040015BF RID: 5567
			public IntPtr hIconSm = IntPtr.Zero;
		}

		// Token: 0x02000207 RID: 519
		public struct RECT
		{
			// Token: 0x060011BF RID: 4543 RVA: 0x0005F30B File Offset: 0x0005D90B
			public RECT(int left, int top, int right, int bottom)
			{
				this.left = left;
				this.top = top;
				this.right = right;
				this.bottom = bottom;
			}

			// Token: 0x17000348 RID: 840
			// (get) Token: 0x060011C0 RID: 4544 RVA: 0x0005F32A File Offset: 0x0005D92A
			public int Width
			{
				get
				{
					return this.right - this.left;
				}
			}

			// Token: 0x17000349 RID: 841
			// (get) Token: 0x060011C1 RID: 4545 RVA: 0x0005F339 File Offset: 0x0005D939
			public int Height
			{
				get
				{
					return this.bottom - this.top;
				}
			}

			// Token: 0x060011C2 RID: 4546 RVA: 0x0005F348 File Offset: 0x0005D948
			public void Offset(int dx, int dy)
			{
				this.left += dx;
				this.top += dy;
				this.right += dx;
				this.bottom += dy;
			}

			// Token: 0x1700034A RID: 842
			// (get) Token: 0x060011C3 RID: 4547 RVA: 0x0005F382 File Offset: 0x0005D982
			public bool IsEmpty
			{
				get
				{
					return this.left >= this.right || this.top >= this.bottom;
				}
			}

			// Token: 0x040015C0 RID: 5568
			public int left;

			// Token: 0x040015C1 RID: 5569
			public int top;

			// Token: 0x040015C2 RID: 5570
			public int right;

			// Token: 0x040015C3 RID: 5571
			public int bottom;
		}

		// Token: 0x02000208 RID: 520
		[StructLayout(LayoutKind.Sequential)]
		internal class RefRECT
		{
			// Token: 0x060011C4 RID: 4548 RVA: 0x00022FCE File Offset: 0x000215CE
			public RefRECT()
			{
			}

			// Token: 0x060011C5 RID: 4549 RVA: 0x0005F3A5 File Offset: 0x0005D9A5
			public RefRECT(int left, int top, int right, int bottom)
			{
				this.left = left;
				this.top = top;
				this.right = right;
				this.bottom = bottom;
			}

			// Token: 0x1700034B RID: 843
			// (get) Token: 0x060011C6 RID: 4550 RVA: 0x0005F3CA File Offset: 0x0005D9CA
			public int Width
			{
				get
				{
					return this.right - this.left;
				}
			}

			// Token: 0x1700034C RID: 844
			// (get) Token: 0x060011C7 RID: 4551 RVA: 0x0005F3D9 File Offset: 0x0005D9D9
			public int Height
			{
				get
				{
					return this.bottom - this.top;
				}
			}

			// Token: 0x060011C8 RID: 4552 RVA: 0x0005F3E8 File Offset: 0x0005D9E8
			public void Offset(int dx, int dy)
			{
				this.left += dx;
				this.top += dy;
				this.right += dx;
				this.bottom += dy;
			}

			// Token: 0x1700034D RID: 845
			// (get) Token: 0x060011C9 RID: 4553 RVA: 0x0005F422 File Offset: 0x0005DA22
			public bool IsEmpty
			{
				get
				{
					return this.left >= this.right || this.top >= this.bottom;
				}
			}

			// Token: 0x040015C4 RID: 5572
			public int left;

			// Token: 0x040015C5 RID: 5573
			public int top;

			// Token: 0x040015C6 RID: 5574
			public int right;

			// Token: 0x040015C7 RID: 5575
			public int bottom;
		}

		// Token: 0x02000209 RID: 521
		[StructLayout(LayoutKind.Sequential, Pack = 2)]
		public struct BITMAPINFO
		{
			// Token: 0x060011CA RID: 4554 RVA: 0x0005F448 File Offset: 0x0005DA48
			public BITMAPINFO(int width, int height, short bpp)
			{
				this.bmiHeader_biSize = NativeMethods.BITMAPINFO.SizeOf();
				this.bmiHeader_biWidth = width;
				this.bmiHeader_biHeight = height;
				this.bmiHeader_biPlanes = 1;
				this.bmiHeader_biBitCount = bpp;
				this.bmiHeader_biCompression = 0;
				this.bmiHeader_biSizeImage = 0;
				this.bmiHeader_biXPelsPerMeter = 0;
				this.bmiHeader_biYPelsPerMeter = 0;
				this.bmiHeader_biClrUsed = 0;
				this.bmiHeader_biClrImportant = 0;
			}

			// Token: 0x060011CB RID: 4555 RVA: 0x0005F4A6 File Offset: 0x0005DAA6
			private static int SizeOf()
			{
				return Marshal.SizeOf(typeof(NativeMethods.BITMAPINFO));
			}

			// Token: 0x040015C8 RID: 5576
			public int bmiHeader_biSize;

			// Token: 0x040015C9 RID: 5577
			public int bmiHeader_biWidth;

			// Token: 0x040015CA RID: 5578
			public int bmiHeader_biHeight;

			// Token: 0x040015CB RID: 5579
			public short bmiHeader_biPlanes;

			// Token: 0x040015CC RID: 5580
			public short bmiHeader_biBitCount;

			// Token: 0x040015CD RID: 5581
			public int bmiHeader_biCompression;

			// Token: 0x040015CE RID: 5582
			public int bmiHeader_biSizeImage;

			// Token: 0x040015CF RID: 5583
			public int bmiHeader_biXPelsPerMeter;

			// Token: 0x040015D0 RID: 5584
			public int bmiHeader_biYPelsPerMeter;

			// Token: 0x040015D1 RID: 5585
			public int bmiHeader_biClrUsed;

			// Token: 0x040015D2 RID: 5586
			public int bmiHeader_biClrImportant;
		}

		// Token: 0x0200020A RID: 522
		[StructLayout(LayoutKind.Sequential)]
		internal class SECURITY_ATTRIBUTES
		{
			// Token: 0x060011CC RID: 4556 RVA: 0x0005F4B7 File Offset: 0x0005DAB7
			public SECURITY_ATTRIBUTES()
			{
				this.lpSecurityDescriptor = new NativeMethods.SafeLocalMemHandle();
			}

			// Token: 0x060011CD RID: 4557 RVA: 0x0005F4E0 File Offset: 0x0005DAE0
			public void Release()
			{
				if (this.lpSecurityDescriptor != null)
				{
					this.lpSecurityDescriptor.Dispose();
					this.lpSecurityDescriptor = new NativeMethods.SafeLocalMemHandle();
				}
			}

			// Token: 0x060011CE RID: 4558 RVA: 0x0005F500 File Offset: 0x0005DB00
			private static int SizeOf()
			{
				return Marshal.SizeOf(typeof(NativeMethods.SECURITY_ATTRIBUTES));
			}

			// Token: 0x040015D3 RID: 5587
			public int nLength = NativeMethods.SECURITY_ATTRIBUTES.SizeOf();

			// Token: 0x040015D4 RID: 5588
			public NativeMethods.SafeLocalMemHandle lpSecurityDescriptor = new NativeMethods.SafeLocalMemHandle();

			// Token: 0x040015D5 RID: 5589
			public bool bInheritHandle;
		}

		// Token: 0x0200020B RID: 523
		internal sealed class SafeLocalMemHandle : SafeHandleZeroOrMinusOneIsInvalid
		{
			// Token: 0x060011CF RID: 4559 RVA: 0x0005F511 File Offset: 0x0005DB11
			public SafeLocalMemHandle() : base(true)
			{
			}

			// Token: 0x060011D0 RID: 4560 RVA: 0x0005F51A File Offset: 0x0005DB1A
			public SafeLocalMemHandle(IntPtr existingHandle, bool ownsHandle) : base(ownsHandle)
			{
				base.SetHandle(existingHandle);
			}

			// Token: 0x060011D1 RID: 4561 RVA: 0x0005F52A File Offset: 0x0005DB2A
			protected override bool ReleaseHandle()
			{
				return NativeMethods.SafeLocalMemHandle.LocalFree(this.handle) == IntPtr.Zero;
			}

			// Token: 0x060011D2 RID: 4562
			[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
			[DllImport("kernel32.dll")]
			private static extern IntPtr LocalFree(IntPtr hMem);
		}

		// Token: 0x0200020C RID: 524
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		public class WNDCLASSEX_D
		{
			// Token: 0x040015D6 RID: 5590
			public int cbSize;

			// Token: 0x040015D7 RID: 5591
			public int style;

			// Token: 0x040015D8 RID: 5592
			public NativeMethods.WndProc lpfnWndProc;

			// Token: 0x040015D9 RID: 5593
			public int cbClsExtra;

			// Token: 0x040015DA RID: 5594
			public int cbWndExtra;

			// Token: 0x040015DB RID: 5595
			public IntPtr hInstance = IntPtr.Zero;

			// Token: 0x040015DC RID: 5596
			public IntPtr hIcon = IntPtr.Zero;

			// Token: 0x040015DD RID: 5597
			public IntPtr hCursor = IntPtr.Zero;

			// Token: 0x040015DE RID: 5598
			public IntPtr hbrBackground = IntPtr.Zero;

			// Token: 0x040015DF RID: 5599
			public string lpszMenuName;

			// Token: 0x040015E0 RID: 5600
			public string lpszClassName;

			// Token: 0x040015E1 RID: 5601
			public IntPtr hIconSm = IntPtr.Zero;
		}

		// Token: 0x0200020D RID: 525
		[StructLayout(LayoutKind.Sequential)]
		public class ANIMATIONINFO
		{
			// Token: 0x060011D4 RID: 4564 RVA: 0x0005F580 File Offset: 0x0005DB80
			private static int SizeOf()
			{
				return Marshal.SizeOf(typeof(NativeMethods.ANIMATIONINFO));
			}

			// Token: 0x040015E2 RID: 5602
			public int cbSize = NativeMethods.ANIMATIONINFO.SizeOf();

			// Token: 0x040015E3 RID: 5603
			public int iMinAnimate;
		}

		// Token: 0x0200020E RID: 526
		[StructLayout(LayoutKind.Sequential)]
		public sealed class STATDATA
		{
			// Token: 0x040015E4 RID: 5604
			[MarshalAs(UnmanagedType.U4)]
			public int advf;

			// Token: 0x040015E5 RID: 5605
			[MarshalAs(UnmanagedType.U4)]
			public int dwConnection;
		}

		// Token: 0x0200020F RID: 527
		public enum WINDOWTHEMEATTRIBUTETYPE
		{
			// Token: 0x040015E7 RID: 5607
			WTA_NONCLIENT = 1
		}

		// Token: 0x02000210 RID: 528
		public struct HWND
		{
			// Token: 0x060011D7 RID: 4567 RVA: 0x0005F5A4 File Offset: 0x0005DBA4
			public static NativeMethods.HWND Cast(IntPtr h)
			{
				return new NativeMethods.HWND
				{
					h = h
				};
			}

			// Token: 0x060011D8 RID: 4568 RVA: 0x0005F5C2 File Offset: 0x0005DBC2
			public HandleRef MakeHandleRef(object wrapper)
			{
				return new HandleRef(wrapper, this.h);
			}

			// Token: 0x060011D9 RID: 4569 RVA: 0x0005F5D0 File Offset: 0x0005DBD0
			public static implicit operator IntPtr(NativeMethods.HWND h)
			{
				return h.h;
			}

			// Token: 0x060011DA RID: 4570 RVA: 0x0005F5D8 File Offset: 0x0005DBD8
			public static bool operator ==(NativeMethods.HWND hl, NativeMethods.HWND hr)
			{
				return hl.h == hr.h;
			}

			// Token: 0x060011DB RID: 4571 RVA: 0x0005F5EB File Offset: 0x0005DBEB
			public static bool operator !=(NativeMethods.HWND hl, NativeMethods.HWND hr)
			{
				return hl.h != hr.h;
			}

			// Token: 0x060011DC RID: 4572 RVA: 0x0005F600 File Offset: 0x0005DC00
			public override bool Equals(object oCompare)
			{
				NativeMethods.HWND hwnd = NativeMethods.HWND.Cast((NativeMethods.HWND)oCompare);
				return this.h == hwnd.h;
			}

			// Token: 0x060011DD RID: 4573 RVA: 0x0005F62F File Offset: 0x0005DC2F
			public override int GetHashCode()
			{
				return (int)this.h;
			}

			// Token: 0x040015E8 RID: 5608
			public IntPtr h;
		}

		// Token: 0x02000211 RID: 529
		public struct HDC
		{
			// Token: 0x060011DE RID: 4574 RVA: 0x0005F63C File Offset: 0x0005DC3C
			public static NativeMethods.HDC Cast(IntPtr h)
			{
				return new NativeMethods.HDC
				{
					h = h
				};
			}

			// Token: 0x060011DF RID: 4575 RVA: 0x0005F65A File Offset: 0x0005DC5A
			public HandleRef MakeHandleRef(object wrapper)
			{
				return new HandleRef(wrapper, this.h);
			}

			// Token: 0x1700034E RID: 846
			// (get) Token: 0x060011E0 RID: 4576 RVA: 0x0005F668 File Offset: 0x0005DC68
			public static NativeMethods.HDC NULL
			{
				get
				{
					return new NativeMethods.HDC
					{
						h = IntPtr.Zero
					};
				}
			}

			// Token: 0x040015E9 RID: 5609
			public IntPtr h;
		}

		// Token: 0x02000212 RID: 530
		public struct PrinterEscape
		{
			// Token: 0x040015EA RID: 5610
			public int cbInput;

			// Token: 0x040015EB RID: 5611
			public uint cbOutput;

			// Token: 0x040015EC RID: 5612
			public uint opcode;

			// Token: 0x040015ED RID: 5613
			public int cbSize;

			// Token: 0x040015EE RID: 5614
			public unsafe void* buffer;
		}

		// Token: 0x02000213 RID: 531
		public struct DocInfo
		{
			// Token: 0x040015EF RID: 5615
			internal int cbSize;

			// Token: 0x040015F0 RID: 5616
			internal string lpszName;

			// Token: 0x040015F1 RID: 5617
			internal string lpszOutput;

			// Token: 0x040015F2 RID: 5618
			internal string lpszDatatype;

			// Token: 0x040015F3 RID: 5619
			internal int fwType;
		}

		// Token: 0x02000214 RID: 532
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
		public struct MOUSEMOVEPOINT
		{
			// Token: 0x040015F4 RID: 5620
			public int x;

			// Token: 0x040015F5 RID: 5621
			public int y;

			// Token: 0x040015F6 RID: 5622
			public int time;

			// Token: 0x040015F7 RID: 5623
			public IntPtr dwExtraInfo;
		}

		// Token: 0x02000215 RID: 533
		internal enum Win32SystemColors
		{
			// Token: 0x040015F9 RID: 5625
			ActiveBorder = 10,
			// Token: 0x040015FA RID: 5626
			ActiveCaption = 2,
			// Token: 0x040015FB RID: 5627
			ActiveCaptionText = 9,
			// Token: 0x040015FC RID: 5628
			AppWorkspace = 12,
			// Token: 0x040015FD RID: 5629
			Control = 15,
			// Token: 0x040015FE RID: 5630
			ControlDark,
			// Token: 0x040015FF RID: 5631
			ControlDarkDark = 21,
			// Token: 0x04001600 RID: 5632
			ControlLight,
			// Token: 0x04001601 RID: 5633
			ControlLightLight = 20,
			// Token: 0x04001602 RID: 5634
			ControlText = 18,
			// Token: 0x04001603 RID: 5635
			Desktop = 1,
			// Token: 0x04001604 RID: 5636
			GradientActiveCaption = 27,
			// Token: 0x04001605 RID: 5637
			GradientInactiveCaption,
			// Token: 0x04001606 RID: 5638
			GrayText = 17,
			// Token: 0x04001607 RID: 5639
			Highlight = 13,
			// Token: 0x04001608 RID: 5640
			HighlightText,
			// Token: 0x04001609 RID: 5641
			HotTrack = 26,
			// Token: 0x0400160A RID: 5642
			InactiveBorder = 11,
			// Token: 0x0400160B RID: 5643
			InactiveCaption = 3,
			// Token: 0x0400160C RID: 5644
			InactiveCaptionText = 19,
			// Token: 0x0400160D RID: 5645
			Info = 24,
			// Token: 0x0400160E RID: 5646
			InfoText = 23,
			// Token: 0x0400160F RID: 5647
			Menu = 4,
			// Token: 0x04001610 RID: 5648
			MenuBar = 30,
			// Token: 0x04001611 RID: 5649
			MenuHighlight = 29,
			// Token: 0x04001612 RID: 5650
			MenuText = 7,
			// Token: 0x04001613 RID: 5651
			ScrollBar = 0,
			// Token: 0x04001614 RID: 5652
			Window = 5,
			// Token: 0x04001615 RID: 5653
			WindowFrame,
			// Token: 0x04001616 RID: 5654
			WindowText = 8
		}

		// Token: 0x02000216 RID: 534
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		internal struct InternetCacheConfigInfo
		{
			// Token: 0x04001617 RID: 5655
			internal uint dwStructSize;

			// Token: 0x04001618 RID: 5656
			internal uint dwContainer;

			// Token: 0x04001619 RID: 5657
			internal uint dwQuota;

			// Token: 0x0400161A RID: 5658
			internal uint dwReserved4;

			// Token: 0x0400161B RID: 5659
			[MarshalAs(UnmanagedType.Bool)]
			internal bool fPerUser;

			// Token: 0x0400161C RID: 5660
			internal uint dwSyncMode;

			// Token: 0x0400161D RID: 5661
			internal uint dwNumCachePaths;

			// Token: 0x0400161E RID: 5662
			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
			internal string CachePath;

			// Token: 0x0400161F RID: 5663
			internal uint dwCacheSize;

			// Token: 0x04001620 RID: 5664
			internal uint dwNormalUsage;

			// Token: 0x04001621 RID: 5665
			internal uint dwExemptUsage;
		}

		// Token: 0x02000217 RID: 535
		[StructLayout(LayoutKind.Sequential, Pack = 4)]
		public struct POWERBROADCAST_SETTING
		{
			// Token: 0x04001622 RID: 5666
			public Guid PowerSetting;

			// Token: 0x04001623 RID: 5667
			public int DataLength;

			// Token: 0x04001624 RID: 5668
			public byte Data;
		}

		// Token: 0x02000218 RID: 536
		public enum ProfileType : uint
		{
			// Token: 0x04001626 RID: 5670
			PROFILE_FILENAME = 1U,
			// Token: 0x04001627 RID: 5671
			PROFILE_MEMBUFFER
		}

		// Token: 0x02000219 RID: 537
		public enum COLORTYPE : uint
		{
			// Token: 0x04001629 RID: 5673
			COLOR_GRAY = 1U,
			// Token: 0x0400162A RID: 5674
			COLOR_RGB,
			// Token: 0x0400162B RID: 5675
			COLOR_XYZ,
			// Token: 0x0400162C RID: 5676
			COLOR_Yxy,
			// Token: 0x0400162D RID: 5677
			COLOR_Lab,
			// Token: 0x0400162E RID: 5678
			COLOR_3_CHANNEL,
			// Token: 0x0400162F RID: 5679
			COLOR_CMYK,
			// Token: 0x04001630 RID: 5680
			COLOR_5_CHANNEL,
			// Token: 0x04001631 RID: 5681
			COLOR_6_CHANNEL,
			// Token: 0x04001632 RID: 5682
			COLOR_7_CHANNEL,
			// Token: 0x04001633 RID: 5683
			COLOR_8_CHANNEL,
			// Token: 0x04001634 RID: 5684
			COLOR_NAMED,
			// Token: 0x04001635 RID: 5685
			COLOR_UNDEFINED = 255U
		}

		// Token: 0x0200021A RID: 538
		public enum ColorSpace : uint
		{
			// Token: 0x04001637 RID: 5687
			SPACE_XYZ = 1482250784U,
			// Token: 0x04001638 RID: 5688
			SPACE_Lab = 1281450528U,
			// Token: 0x04001639 RID: 5689
			SPACE_Luv = 1282766368U,
			// Token: 0x0400163A RID: 5690
			SPACE_YCbCr = 1497588338U,
			// Token: 0x0400163B RID: 5691
			SPACE_Yxy = 1501067552U,
			// Token: 0x0400163C RID: 5692
			SPACE_RGB = 1380401696U,
			// Token: 0x0400163D RID: 5693
			SPACE_GRAY = 1196573017U,
			// Token: 0x0400163E RID: 5694
			SPACE_HSV = 1213421088U,
			// Token: 0x0400163F RID: 5695
			SPACE_HLS = 1212961568U,
			// Token: 0x04001640 RID: 5696
			SPACE_CMYK = 1129142603U,
			// Token: 0x04001641 RID: 5697
			SPACE_CMY = 1129142560U,
			// Token: 0x04001642 RID: 5698
			SPACE_2_CHANNEL = 843271250U,
			// Token: 0x04001643 RID: 5699
			SPACE_3_CHANNEL = 860048466U,
			// Token: 0x04001644 RID: 5700
			SPACE_4_CHANNEL = 876825682U,
			// Token: 0x04001645 RID: 5701
			SPACE_5_CHANNEL = 893602898U,
			// Token: 0x04001646 RID: 5702
			SPACE_6_CHANNEL = 910380114U,
			// Token: 0x04001647 RID: 5703
			SPACE_7_CHANNEL = 927157330U,
			// Token: 0x04001648 RID: 5704
			SPACE_8_CHANNEL = 943934546U,
			// Token: 0x04001649 RID: 5705
			SPACE_9_CHANNEL = 960711762U,
			// Token: 0x0400164A RID: 5706
			SPACE_A_CHANNEL = 1094929490U,
			// Token: 0x0400164B RID: 5707
			SPACE_B_CHANNEL = 1111706706U,
			// Token: 0x0400164C RID: 5708
			SPACE_C_CHANNEL = 1128483922U,
			// Token: 0x0400164D RID: 5709
			SPACE_D_CHANNEL = 1145261138U,
			// Token: 0x0400164E RID: 5710
			SPACE_E_CHANNEL = 1162038354U,
			// Token: 0x0400164F RID: 5711
			SPACE_F_CHANNEL = 1178815570U,
			// Token: 0x04001650 RID: 5712
			SPACE_sRGB = 1934772034U
		}
	}
}
