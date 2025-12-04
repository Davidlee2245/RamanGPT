using System;
using System.Threading;

namespace dnlib.DotNet
{
	// Token: 0x02000108 RID: 264
	public sealed class PublicKey : PublicKeyBase
	{
		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x06000DF9 RID: 3577 RVA: 0x0002322B File Offset: 0x0002142B
		public override PublicKeyToken Token
		{
			get
			{
				if (this.publicKeyToken == null && !base.IsNullOrEmpty)
				{
					Interlocked.CompareExchange<PublicKeyToken>(ref this.publicKeyToken, AssemblyHash.CreatePublicKeyToken(this.data), null);
				}
				return this.publicKeyToken;
			}
		}

		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x06000DFA RID: 3578 RVA: 0x0002325B File Offset: 0x0002145B
		public override byte[] Data
		{
			get
			{
				return this.data;
			}
		}

		// Token: 0x06000DFB RID: 3579 RVA: 0x00023263 File Offset: 0x00021463
		public PublicKey() : base(null)
		{
		}

		// Token: 0x06000DFC RID: 3580 RVA: 0x0002326C File Offset: 0x0002146C
		public PublicKey(byte[] data) : base(data)
		{
		}

		// Token: 0x06000DFD RID: 3581 RVA: 0x00023275 File Offset: 0x00021475
		public PublicKey(string hexString) : base(hexString)
		{
		}

		// Token: 0x06000DFE RID: 3582 RVA: 0x00023280 File Offset: 0x00021480
		public override bool Equals(object obj)
		{
			if (this == obj)
			{
				return true;
			}
			PublicKey publicKey = obj as PublicKey;
			return publicKey != null && Utils.Equals(this.Data, publicKey.Data);
		}

		// Token: 0x06000DFF RID: 3583 RVA: 0x000232B0 File Offset: 0x000214B0
		public override int GetHashCode()
		{
			return Utils.GetHashCode(this.Data);
		}

		// Token: 0x04000458 RID: 1112
		private const AssemblyHashAlgorithm DEFAULT_ALGORITHM = AssemblyHashAlgorithm.SHA1;

		// Token: 0x04000459 RID: 1113
		private PublicKeyToken publicKeyToken;
	}
}
