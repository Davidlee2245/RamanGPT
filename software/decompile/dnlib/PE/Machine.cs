using System;

namespace dnlib.PE
{
	// Token: 0x0200002E RID: 46
	public enum Machine : ushort
	{
		// Token: 0x040000C8 RID: 200
		Unknown,
		// Token: 0x040000C9 RID: 201
		I386 = 332,
		// Token: 0x040000CA RID: 202
		R3000 = 354,
		// Token: 0x040000CB RID: 203
		R4000 = 358,
		// Token: 0x040000CC RID: 204
		R10000 = 360,
		// Token: 0x040000CD RID: 205
		WCEMIPSV2,
		// Token: 0x040000CE RID: 206
		ALPHA = 388,
		// Token: 0x040000CF RID: 207
		SH3 = 418,
		// Token: 0x040000D0 RID: 208
		SH3DSP,
		// Token: 0x040000D1 RID: 209
		SH3E,
		// Token: 0x040000D2 RID: 210
		SH4 = 422,
		// Token: 0x040000D3 RID: 211
		SH5 = 424,
		// Token: 0x040000D4 RID: 212
		ARM = 448,
		// Token: 0x040000D5 RID: 213
		THUMB = 450,
		// Token: 0x040000D6 RID: 214
		ARMNT = 452,
		// Token: 0x040000D7 RID: 215
		AM33 = 467,
		// Token: 0x040000D8 RID: 216
		POWERPC = 496,
		// Token: 0x040000D9 RID: 217
		POWERPCFP,
		// Token: 0x040000DA RID: 218
		IA64 = 512,
		// Token: 0x040000DB RID: 219
		MIPS16 = 614,
		// Token: 0x040000DC RID: 220
		ALPHA64 = 644,
		// Token: 0x040000DD RID: 221
		MIPSFPU = 870,
		// Token: 0x040000DE RID: 222
		MIPSFPU16 = 1126,
		// Token: 0x040000DF RID: 223
		TRICORE = 1312,
		// Token: 0x040000E0 RID: 224
		CEF = 3311,
		// Token: 0x040000E1 RID: 225
		EBC = 3772,
		// Token: 0x040000E2 RID: 226
		AMD64 = 34404,
		// Token: 0x040000E3 RID: 227
		M32R = 36929,
		// Token: 0x040000E4 RID: 228
		ARM64 = 43620,
		// Token: 0x040000E5 RID: 229
		CEE = 49390,
		// Token: 0x040000E6 RID: 230
		I386_Native_Apple = 18184,
		// Token: 0x040000E7 RID: 231
		AMD64_Native_Apple = 49184,
		// Token: 0x040000E8 RID: 232
		ARMNT_Native_Apple = 18304,
		// Token: 0x040000E9 RID: 233
		ARM64_Native_Apple = 60448,
		// Token: 0x040000EA RID: 234
		I386_Native_FreeBSD = 44168,
		// Token: 0x040000EB RID: 235
		AMD64_Native_FreeBSD = 11168,
		// Token: 0x040000EC RID: 236
		ARMNT_Native_FreeBSD = 44032,
		// Token: 0x040000ED RID: 237
		ARM64_Native_FreeBSD = 1952,
		// Token: 0x040000EE RID: 238
		I386_Native_Linux = 31285,
		// Token: 0x040000EF RID: 239
		AMD64_Native_Linux = 64797,
		// Token: 0x040000F0 RID: 240
		ARMNT_Native_Linux = 31421,
		// Token: 0x040000F1 RID: 241
		ARM64_Native_Linux = 53533,
		// Token: 0x040000F2 RID: 242
		I386_Native_NetBSD = 6367,
		// Token: 0x040000F3 RID: 243
		AMD64_Native_NetBSD = 40951,
		// Token: 0x040000F4 RID: 244
		ARMNT_Native_NetBSD = 6231,
		// Token: 0x040000F5 RID: 245
		ARM64_Native_NetBSD = 46071
	}
}
