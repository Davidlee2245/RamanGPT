using System;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace dnSpy.Hex.Operations
{
	// Token: 0x02000356 RID: 854
	internal sealed class Utf8StringHexSearchService : StringHexSearchService
	{
		// Token: 0x06001DEC RID: 7660 RVA: 0x000753B6 File Offset: 0x000735B6
		public Utf8StringHexSearchService(string pattern) : base(pattern)
		{
		}

		// Token: 0x06001DED RID: 7661 RVA: 0x000753BF File Offset: 0x000735BF
		protected override bool Initialize(string pattern, [NotNullWhen(true)] out byte[] lowerBytes, [NotNullWhen(true)] out byte[] upperBytes, [NotNullWhen(true)] out byte[] charLengths)
		{
			return base.Initialize(Encoding.UTF8, pattern, out lowerBytes, out upperBytes, out charLengths);
		}
	}
}
