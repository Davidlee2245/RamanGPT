using System;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace dnSpy.Hex.Operations
{
	// Token: 0x02000355 RID: 853
	internal sealed class BigEndianUtf16StringHexSearchService : StringHexSearchService
	{
		// Token: 0x06001DEA RID: 7658 RVA: 0x0007539B File Offset: 0x0007359B
		public BigEndianUtf16StringHexSearchService(string pattern) : base(pattern)
		{
		}

		// Token: 0x06001DEB RID: 7659 RVA: 0x000753A4 File Offset: 0x000735A4
		protected override bool Initialize(string pattern, [NotNullWhen(true)] out byte[] lowerBytes, [NotNullWhen(true)] out byte[] upperBytes, [NotNullWhen(true)] out byte[] charLengths)
		{
			return base.Initialize(Encoding.BigEndianUnicode, pattern, out lowerBytes, out upperBytes, out charLengths);
		}
	}
}
