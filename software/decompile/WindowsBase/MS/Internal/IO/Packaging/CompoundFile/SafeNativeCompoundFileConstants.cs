using System;

namespace MS.Internal.IO.Packaging.CompoundFile
{
	// Token: 0x020000E1 RID: 225
	internal static class SafeNativeCompoundFileConstants
	{
		// Token: 0x04000D15 RID: 3349
		internal const int STGM_READ = 0;

		// Token: 0x04000D16 RID: 3350
		internal const int STGM_WRITE = 1;

		// Token: 0x04000D17 RID: 3351
		internal const int STGM_READWRITE = 2;

		// Token: 0x04000D18 RID: 3352
		internal const int STGM_READWRITE_Bits = 3;

		// Token: 0x04000D19 RID: 3353
		internal const int STGM_SHARE_DENY_NONE = 64;

		// Token: 0x04000D1A RID: 3354
		internal const int STGM_SHARE_DENY_READ = 48;

		// Token: 0x04000D1B RID: 3355
		internal const int STGM_SHARE_DENY_WRITE = 32;

		// Token: 0x04000D1C RID: 3356
		internal const int STGM_SHARE_EXCLUSIVE = 16;

		// Token: 0x04000D1D RID: 3357
		internal const int STGM_PRIORITY = 262144;

		// Token: 0x04000D1E RID: 3358
		internal const int STGM_CREATE = 4096;

		// Token: 0x04000D1F RID: 3359
		internal const int STGM_CONVERT = 131072;

		// Token: 0x04000D20 RID: 3360
		internal const int STGM_FAILIFTHERE = 0;

		// Token: 0x04000D21 RID: 3361
		internal const int STGM_DIRECT = 0;

		// Token: 0x04000D22 RID: 3362
		internal const int STGM_TRANSACTED = 65536;

		// Token: 0x04000D23 RID: 3363
		internal const int STGM_NOSCRATCH = 1048576;

		// Token: 0x04000D24 RID: 3364
		internal const int STGM_NOSNAPSHOT = 2097152;

		// Token: 0x04000D25 RID: 3365
		internal const int STGM_SIMPLE = 134217728;

		// Token: 0x04000D26 RID: 3366
		internal const int STGM_DIRECT_SWMR = 4194304;

		// Token: 0x04000D27 RID: 3367
		internal const int STGM_DELETEONRELEASE = 67108864;

		// Token: 0x04000D28 RID: 3368
		internal const int STREAM_SEEK_SET = 0;

		// Token: 0x04000D29 RID: 3369
		internal const int STREAM_SEEK_CUR = 1;

		// Token: 0x04000D2A RID: 3370
		internal const int STREAM_SEEK_END = 2;

		// Token: 0x04000D2B RID: 3371
		internal const int STATFLAG_NONAME = 1;

		// Token: 0x04000D2C RID: 3372
		internal const int STATFLAG_NOOPEN = 2;

		// Token: 0x04000D2D RID: 3373
		internal const int STGTY_STORAGE = 1;

		// Token: 0x04000D2E RID: 3374
		internal const int STGTY_STREAM = 2;

		// Token: 0x04000D2F RID: 3375
		internal const int STGTY_LOCKBYTES = 3;

		// Token: 0x04000D30 RID: 3376
		internal const int STGTY_PROPERTY = 4;

		// Token: 0x04000D31 RID: 3377
		internal const uint PROPSETFLAG_ANSI = 2U;

		// Token: 0x04000D32 RID: 3378
		internal const int S_OK = 0;

		// Token: 0x04000D33 RID: 3379
		internal const int S_FALSE = 1;

		// Token: 0x04000D34 RID: 3380
		internal const int STG_E_FILENOTFOUND = -2147287038;

		// Token: 0x04000D35 RID: 3381
		internal const int STG_E_ACCESSDENIED = -2147287035;

		// Token: 0x04000D36 RID: 3382
		internal const int STG_E_FILEALREADYEXISTS = -2147286960;

		// Token: 0x04000D37 RID: 3383
		internal const int STG_E_INVALIDNAME = -2147286788;

		// Token: 0x04000D38 RID: 3384
		internal const int STG_E_INVALIDFLAG = -2147286785;
	}
}
