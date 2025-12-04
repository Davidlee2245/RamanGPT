using System;

namespace dnlib.DotNet
{
	// Token: 0x0200004F RID: 79
	public enum AssemblyHashAlgorithm : uint
	{
		// Token: 0x04000162 RID: 354
		None,
		// Token: 0x04000163 RID: 355
		MD2 = 32769U,
		// Token: 0x04000164 RID: 356
		MD4,
		// Token: 0x04000165 RID: 357
		MD5,
		// Token: 0x04000166 RID: 358
		SHA1,
		// Token: 0x04000167 RID: 359
		MAC,
		// Token: 0x04000168 RID: 360
		SSL3_SHAMD5 = 32776U,
		// Token: 0x04000169 RID: 361
		HMAC,
		// Token: 0x0400016A RID: 362
		TLS1PRF,
		// Token: 0x0400016B RID: 363
		HASH_REPLACE_OWF,
		// Token: 0x0400016C RID: 364
		SHA_256,
		// Token: 0x0400016D RID: 365
		SHA_384,
		// Token: 0x0400016E RID: 366
		SHA_512
	}
}
