using System;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x020005EB RID: 1515
	internal readonly struct BracePairResultCollection : IEquatable<BracePairResultCollection>
	{
		// Token: 0x06002EDF RID: 11999 RVA: 0x000BDCCC File Offset: 0x000BBECC
		public BracePairResultCollection(BracePairResult first, BracePairResult? second)
		{
			this.First = first;
			this.Second = second;
		}

		// Token: 0x06002EE0 RID: 12000 RVA: 0x000BDCDC File Offset: 0x000BBEDC
		public bool Equals(BracePairResultCollection other)
		{
			return this.First.Equals(other.First) && Nullable.Equals<BracePairResult>(this.Second, other.Second);
		}

		// Token: 0x06002EE1 RID: 12001 RVA: 0x000BDD04 File Offset: 0x000BBF04
		public override bool Equals(object obj)
		{
			return obj is BracePairResultCollection && this.Equals((BracePairResultCollection)obj);
		}

		// Token: 0x06002EE2 RID: 12002 RVA: 0x000BDD1C File Offset: 0x000BBF1C
		public override int GetHashCode()
		{
			return this.First.GetHashCode() ^ ((this.Second != null) ? this.Second.GetValueOrDefault().GetHashCode() : 0);
		}

		// Token: 0x06002EE3 RID: 12003 RVA: 0x000BDD60 File Offset: 0x000BBF60
		public override string ToString()
		{
			if (this.Second != null)
			{
				return string.Concat(new string[]
				{
					"{",
					this.First.ToString(),
					",",
					this.Second.Value.ToString(),
					"}"
				});
			}
			return this.First.ToString();
		}

		// Token: 0x040011F3 RID: 4595
		public readonly BracePairResult First;

		// Token: 0x040011F4 RID: 4596
		public readonly BracePairResult? Second;
	}
}
