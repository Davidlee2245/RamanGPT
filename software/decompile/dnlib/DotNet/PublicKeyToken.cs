using System;

namespace dnlib.DotNet
{
	// Token: 0x0200010A RID: 266
	public sealed class PublicKeyToken : PublicKeyBase
	{
		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x06000E15 RID: 3605 RVA: 0x00023448 File Offset: 0x00021648
		public override PublicKeyToken Token
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06000E16 RID: 3606 RVA: 0x0002344B File Offset: 0x0002164B
		public PublicKeyToken() : base(null)
		{
		}

		// Token: 0x06000E17 RID: 3607 RVA: 0x00023454 File Offset: 0x00021654
		public PublicKeyToken(byte[] data) : base(data)
		{
		}

		// Token: 0x06000E18 RID: 3608 RVA: 0x0002345D File Offset: 0x0002165D
		public PublicKeyToken(string hexString) : base(hexString)
		{
		}

		// Token: 0x06000E19 RID: 3609 RVA: 0x00023468 File Offset: 0x00021668
		public override bool Equals(object obj)
		{
			if (this == obj)
			{
				return true;
			}
			PublicKeyToken publicKeyToken = obj as PublicKeyToken;
			return publicKeyToken != null && Utils.Equals(this.Data, publicKeyToken.Data);
		}

		// Token: 0x06000E1A RID: 3610 RVA: 0x00023498 File Offset: 0x00021698
		public override int GetHashCode()
		{
			return Utils.GetHashCode(this.Data);
		}
	}
}
