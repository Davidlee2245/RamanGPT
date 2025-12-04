using System;
using System.ComponentModel.Composition;
using System.Text;
using dnSpy.Contracts.Hex.Operations;

namespace dnSpy.Hex.Operations
{
	// Token: 0x02000351 RID: 849
	[Export(typeof(HexSearchServiceProvider))]
	internal sealed class HexSearchServiceProviderImpl : HexSearchServiceProvider
	{
		// Token: 0x06001DD4 RID: 7636 RVA: 0x00074C22 File Offset: 0x00072E22
		public override HexSearchService CreateByteSearchService(byte[] pattern, byte[] mask)
		{
			return new ByteHexSearchService(pattern, mask);
		}

		// Token: 0x06001DD5 RID: 7637 RVA: 0x00074C2B File Offset: 0x00072E2B
		public override HexSearchService CreateUtf8StringSearchService(string pattern, bool isCaseSensitive)
		{
			if (pattern == null)
			{
				throw new ArgumentNullException("pattern");
			}
			if (pattern.Length == 0)
			{
				throw new ArgumentOutOfRangeException("pattern");
			}
			if (isCaseSensitive)
			{
				return base.CreateByteSearchService(Encoding.UTF8.GetBytes(pattern));
			}
			return new Utf8StringHexSearchService(pattern);
		}

		// Token: 0x06001DD6 RID: 7638 RVA: 0x00074C6C File Offset: 0x00072E6C
		public override HexSearchService CreateUtf16StringSearchService(string pattern, bool isCaseSensitive, bool isBigEndian)
		{
			if (pattern == null)
			{
				throw new ArgumentNullException("pattern");
			}
			if (pattern.Length == 0)
			{
				throw new ArgumentOutOfRangeException("pattern");
			}
			if (isCaseSensitive)
			{
				return base.CreateByteSearchService(Encoding.Unicode.GetBytes(pattern));
			}
			if (isBigEndian)
			{
				return new BigEndianUtf16StringHexSearchService(pattern);
			}
			return new Utf16StringHexSearchService(pattern);
		}
	}
}
