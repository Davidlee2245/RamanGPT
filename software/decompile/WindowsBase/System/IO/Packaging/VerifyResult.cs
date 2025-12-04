using System;

namespace System.IO.Packaging
{
	// Token: 0x0200011B RID: 283
	public enum VerifyResult
	{
		// Token: 0x040010FE RID: 4350
		Success,
		// Token: 0x040010FF RID: 4351
		InvalidSignature,
		// Token: 0x04001100 RID: 4352
		CertificateRequired,
		// Token: 0x04001101 RID: 4353
		InvalidCertificate,
		// Token: 0x04001102 RID: 4354
		ReferenceNotFound,
		// Token: 0x04001103 RID: 4355
		NotSigned
	}
}
