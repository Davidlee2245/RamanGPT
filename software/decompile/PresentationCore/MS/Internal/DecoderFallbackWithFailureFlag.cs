using System;
using System.Text;

namespace MS.Internal
{
	// Token: 0x020000AF RID: 175
	internal class DecoderFallbackWithFailureFlag : DecoderFallback
	{
		// Token: 0x06000206 RID: 518 RVA: 0x00087EAB File Offset: 0x000864AB
		public override DecoderFallbackBuffer CreateFallbackBuffer()
		{
			return new DecoderFallbackWithFailureFlag.FallbackBuffer(this);
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000207 RID: 519 RVA: 0x000864F4 File Offset: 0x00084AF4
		public override int MaxCharCount
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000208 RID: 520 RVA: 0x00087EB3 File Offset: 0x000864B3
		// (set) Token: 0x06000209 RID: 521 RVA: 0x00087EBB File Offset: 0x000864BB
		public bool HasFailed
		{
			get
			{
				return this._hasFailed;
			}
			set
			{
				this._hasFailed = value;
			}
		}

		// Token: 0x04000435 RID: 1077
		private bool _hasFailed;

		// Token: 0x020000B0 RID: 176
		private class FallbackBuffer : DecoderFallbackBuffer
		{
			// Token: 0x0600020A RID: 522 RVA: 0x00087EC4 File Offset: 0x000864C4
			public FallbackBuffer(DecoderFallbackWithFailureFlag parent)
			{
				this._parent = parent;
			}

			// Token: 0x0600020B RID: 523 RVA: 0x00087ED3 File Offset: 0x000864D3
			public override bool Fallback(byte[] bytesUnknown, int index)
			{
				this._parent.HasFailed = true;
				return false;
			}

			// Token: 0x0600020C RID: 524 RVA: 0x000864F4 File Offset: 0x00084AF4
			public override char GetNextChar()
			{
				return '\0';
			}

			// Token: 0x0600020D RID: 525 RVA: 0x000864F4 File Offset: 0x00084AF4
			public override bool MovePrevious()
			{
				return false;
			}

			// Token: 0x17000033 RID: 51
			// (get) Token: 0x0600020E RID: 526 RVA: 0x000864F4 File Offset: 0x00084AF4
			public override int Remaining
			{
				get
				{
					return 0;
				}
			}

			// Token: 0x04000436 RID: 1078
			private DecoderFallbackWithFailureFlag _parent;
		}
	}
}
