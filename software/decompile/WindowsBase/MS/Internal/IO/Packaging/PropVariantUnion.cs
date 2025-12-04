using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using MS.Internal.WindowsBase;

namespace MS.Internal.IO.Packaging
{
	// Token: 0x020000BF RID: 191
	[FriendAccessAllowed]
	[StructLayout(LayoutKind.Explicit)]
	internal struct PropVariantUnion
	{
		// Token: 0x04000C4E RID: 3150
		[FieldOffset(0)]
		internal sbyte cVal;

		// Token: 0x04000C4F RID: 3151
		[FieldOffset(0)]
		internal byte bVal;

		// Token: 0x04000C50 RID: 3152
		[FieldOffset(0)]
		internal short iVal;

		// Token: 0x04000C51 RID: 3153
		[FieldOffset(0)]
		internal ushort uiVal;

		// Token: 0x04000C52 RID: 3154
		[FieldOffset(0)]
		internal int lVal;

		// Token: 0x04000C53 RID: 3155
		[FieldOffset(0)]
		internal uint ulVal;

		// Token: 0x04000C54 RID: 3156
		[FieldOffset(0)]
		internal int intVal;

		// Token: 0x04000C55 RID: 3157
		[FieldOffset(0)]
		internal uint uintVal;

		// Token: 0x04000C56 RID: 3158
		[FieldOffset(0)]
		internal long hVal;

		// Token: 0x04000C57 RID: 3159
		[FieldOffset(0)]
		internal ulong uhVal;

		// Token: 0x04000C58 RID: 3160
		[FieldOffset(0)]
		internal float fltVal;

		// Token: 0x04000C59 RID: 3161
		[FieldOffset(0)]
		internal double dblVal;

		// Token: 0x04000C5A RID: 3162
		[FieldOffset(0)]
		internal short boolVal;

		// Token: 0x04000C5B RID: 3163
		[FieldOffset(0)]
		internal int scode;

		// Token: 0x04000C5C RID: 3164
		[FieldOffset(0)]
		internal CY cyVal;

		// Token: 0x04000C5D RID: 3165
		[FieldOffset(0)]
		internal double date;

		// Token: 0x04000C5E RID: 3166
		[FieldOffset(0)]
		internal FILETIME filetime;

		// Token: 0x04000C5F RID: 3167
		[FieldOffset(0)]
		internal IntPtr puuid;

		// Token: 0x04000C60 RID: 3168
		[FieldOffset(0)]
		internal IntPtr pclipdata;

		// Token: 0x04000C61 RID: 3169
		[FieldOffset(0)]
		internal IntPtr bstrVal;

		// Token: 0x04000C62 RID: 3170
		[FieldOffset(0)]
		internal BSTRBLOB bstrblobVal;

		// Token: 0x04000C63 RID: 3171
		[FieldOffset(0)]
		internal BLOB blob;

		// Token: 0x04000C64 RID: 3172
		[FieldOffset(0)]
		internal IntPtr pszVal;

		// Token: 0x04000C65 RID: 3173
		[FieldOffset(0)]
		internal IntPtr pwszVal;

		// Token: 0x04000C66 RID: 3174
		[FieldOffset(0)]
		internal IntPtr punkVal;

		// Token: 0x04000C67 RID: 3175
		[FieldOffset(0)]
		internal IntPtr pdispVal;

		// Token: 0x04000C68 RID: 3176
		[FieldOffset(0)]
		internal IntPtr pStream;

		// Token: 0x04000C69 RID: 3177
		[FieldOffset(0)]
		internal IntPtr pStorage;

		// Token: 0x04000C6A RID: 3178
		[FieldOffset(0)]
		internal IntPtr pVersionedStream;

		// Token: 0x04000C6B RID: 3179
		[FieldOffset(0)]
		internal IntPtr parray;

		// Token: 0x04000C6C RID: 3180
		[FieldOffset(0)]
		internal CArray cArray;

		// Token: 0x04000C6D RID: 3181
		[FieldOffset(0)]
		internal IntPtr pcVal;

		// Token: 0x04000C6E RID: 3182
		[FieldOffset(0)]
		internal IntPtr pbVal;

		// Token: 0x04000C6F RID: 3183
		[FieldOffset(0)]
		internal IntPtr piVal;

		// Token: 0x04000C70 RID: 3184
		[FieldOffset(0)]
		internal IntPtr puiVal;

		// Token: 0x04000C71 RID: 3185
		[FieldOffset(0)]
		internal IntPtr plVal;

		// Token: 0x04000C72 RID: 3186
		[FieldOffset(0)]
		internal IntPtr pulVal;

		// Token: 0x04000C73 RID: 3187
		[FieldOffset(0)]
		internal IntPtr pintVal;

		// Token: 0x04000C74 RID: 3188
		[FieldOffset(0)]
		internal IntPtr puintVal;

		// Token: 0x04000C75 RID: 3189
		[FieldOffset(0)]
		internal IntPtr pfltVal;

		// Token: 0x04000C76 RID: 3190
		[FieldOffset(0)]
		internal IntPtr pdblVal;

		// Token: 0x04000C77 RID: 3191
		[FieldOffset(0)]
		internal IntPtr pboolVal;

		// Token: 0x04000C78 RID: 3192
		[FieldOffset(0)]
		internal IntPtr pdecVal;

		// Token: 0x04000C79 RID: 3193
		[FieldOffset(0)]
		internal IntPtr pscode;

		// Token: 0x04000C7A RID: 3194
		[FieldOffset(0)]
		internal IntPtr pcyVal;

		// Token: 0x04000C7B RID: 3195
		[FieldOffset(0)]
		internal IntPtr pdate;

		// Token: 0x04000C7C RID: 3196
		[FieldOffset(0)]
		internal IntPtr pbstrVal;

		// Token: 0x04000C7D RID: 3197
		[FieldOffset(0)]
		internal IntPtr ppunkVal;

		// Token: 0x04000C7E RID: 3198
		[FieldOffset(0)]
		internal IntPtr ppdispVal;

		// Token: 0x04000C7F RID: 3199
		[FieldOffset(0)]
		internal IntPtr pparray;

		// Token: 0x04000C80 RID: 3200
		[FieldOffset(0)]
		internal IntPtr pvarVal;
	}
}
