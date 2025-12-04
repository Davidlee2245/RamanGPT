using System;

namespace System.IO.Packaging
{
	// Token: 0x0200011F RID: 287
	public class SignatureVerificationEventArgs : EventArgs
	{
		// Token: 0x17000180 RID: 384
		// (get) Token: 0x060009BB RID: 2491 RVA: 0x000474BB File Offset: 0x00045ABB
		public PackageDigitalSignature Signature
		{
			get
			{
				return this._signature;
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x060009BC RID: 2492 RVA: 0x000474C3 File Offset: 0x00045AC3
		public VerifyResult VerifyResult
		{
			get
			{
				return this._result;
			}
		}

		// Token: 0x060009BD RID: 2493 RVA: 0x000474CB File Offset: 0x00045ACB
		internal SignatureVerificationEventArgs(PackageDigitalSignature signature, VerifyResult result)
		{
			if (signature == null)
			{
				throw new ArgumentNullException("signature");
			}
			if (result < VerifyResult.Success || result > VerifyResult.NotSigned)
			{
				throw new ArgumentOutOfRangeException("result");
			}
			this._signature = signature;
			this._result = result;
		}

		// Token: 0x0400110F RID: 4367
		private PackageDigitalSignature _signature;

		// Token: 0x04001110 RID: 4368
		private VerifyResult _result;
	}
}
