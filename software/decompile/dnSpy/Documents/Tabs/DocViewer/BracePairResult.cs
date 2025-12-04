using System;
using Microsoft.VisualStudio.Text;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x020005EC RID: 1516
	internal readonly struct BracePairResult : IEquatable<BracePairResult>
	{
		// Token: 0x17000CD2 RID: 3282
		// (get) Token: 0x06002EE4 RID: 12004 RVA: 0x000BDDE2 File Offset: 0x000BBFE2
		public Span Left { get; }

		// Token: 0x17000CD3 RID: 3283
		// (get) Token: 0x06002EE5 RID: 12005 RVA: 0x000BDDEA File Offset: 0x000BBFEA
		public Span Right { get; }

		// Token: 0x06002EE6 RID: 12006 RVA: 0x000BDDF2 File Offset: 0x000BBFF2
		public BracePairResult(Span left, Span right)
		{
			this.Left = left;
			this.Right = right;
		}

		// Token: 0x06002EE7 RID: 12007 RVA: 0x000BDE02 File Offset: 0x000BC002
		public static bool operator ==(BracePairResult left, BracePairResult right)
		{
			return left.Equals(right);
		}

		// Token: 0x06002EE8 RID: 12008 RVA: 0x000BDE0C File Offset: 0x000BC00C
		public static bool operator !=(BracePairResult left, BracePairResult right)
		{
			return !left.Equals(right);
		}

		// Token: 0x06002EE9 RID: 12009 RVA: 0x000BDE19 File Offset: 0x000BC019
		public bool Equals(BracePairResult other)
		{
			return this.Left == other.Left && this.Right == other.Right;
		}

		// Token: 0x06002EEA RID: 12010 RVA: 0x000BDE43 File Offset: 0x000BC043
		public override bool Equals(object obj)
		{
			return obj is BracePairResult && this.Equals((BracePairResult)obj);
		}

		// Token: 0x06002EEB RID: 12011 RVA: 0x000BDE5C File Offset: 0x000BC05C
		public override int GetHashCode()
		{
			return this.Left.GetHashCode() ^ this.Right.GetHashCode();
		}

		// Token: 0x06002EEC RID: 12012 RVA: 0x000BDE94 File Offset: 0x000BC094
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"[",
				this.Left.ToString(),
				",",
				this.Right.ToString(),
				"]"
			});
		}
	}
}
