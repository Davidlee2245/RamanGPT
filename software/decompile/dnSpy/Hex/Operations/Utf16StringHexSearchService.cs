using System;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace dnSpy.Hex.Operations
{
	// Token: 0x02000354 RID: 852
	internal sealed class Utf16StringHexSearchService : StringHexSearchService
	{
		// Token: 0x06001DE8 RID: 7656 RVA: 0x00075380 File Offset: 0x00073580
		public Utf16StringHexSearchService(string pattern) : base(pattern)
		{
		}

		// Token: 0x06001DE9 RID: 7657 RVA: 0x00075389 File Offset: 0x00073589
		protected override bool Initialize(string pattern, [NotNullWhen(true)] out byte[] lowerBytes, [NotNullWhen(true)] out byte[] upperBytes, [NotNullWhen(true)] out byte[] charLengths)
		{
			return base.Initialize(Encoding.Unicode, pattern, out lowerBytes, out upperBytes, out charLengths);
		}
	}
}
