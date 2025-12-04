using System;
using System.Diagnostics;
using System.Text;
using dnlib.DotNet.Pdb.Symbols;

namespace dnlib.DotNet.Pdb.Portable
{
	// Token: 0x02000219 RID: 537
	[DebuggerDisplay("{GetDebuggerString(),nq}")]
	internal sealed class SymbolDocumentImpl : SymbolDocument
	{
		// Token: 0x06001A9A RID: 6810 RVA: 0x000549E4 File Offset: 0x00052BE4
		private string GetDebuggerString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (this.language == PdbDocumentConstants.LanguageCSharp)
			{
				stringBuilder.Append("C#");
			}
			else if (this.language == PdbDocumentConstants.LanguageVisualBasic)
			{
				stringBuilder.Append("VB");
			}
			else if (this.language == PdbDocumentConstants.LanguageFSharp)
			{
				stringBuilder.Append("F#");
			}
			else
			{
				stringBuilder.Append(this.language.ToString());
			}
			stringBuilder.Append(", ");
			if (this.checkSumAlgorithmId == PdbDocumentConstants.HashSHA1)
			{
				stringBuilder.Append("SHA-1");
			}
			else if (this.checkSumAlgorithmId == PdbDocumentConstants.HashSHA256)
			{
				stringBuilder.Append("SHA-256");
			}
			else
			{
				stringBuilder.Append(this.checkSumAlgorithmId.ToString());
			}
			stringBuilder.Append(": ");
			stringBuilder.Append(this.url);
			return stringBuilder.ToString();
		}

		// Token: 0x17000844 RID: 2116
		// (get) Token: 0x06001A9B RID: 6811 RVA: 0x00054AF2 File Offset: 0x00052CF2
		public override string URL
		{
			get
			{
				return this.url;
			}
		}

		// Token: 0x17000845 RID: 2117
		// (get) Token: 0x06001A9C RID: 6812 RVA: 0x00054AFA File Offset: 0x00052CFA
		public override Guid Language
		{
			get
			{
				return this.language;
			}
		}

		// Token: 0x17000846 RID: 2118
		// (get) Token: 0x06001A9D RID: 6813 RVA: 0x00054B02 File Offset: 0x00052D02
		public override Guid LanguageVendor
		{
			get
			{
				return this.languageVendor;
			}
		}

		// Token: 0x17000847 RID: 2119
		// (get) Token: 0x06001A9E RID: 6814 RVA: 0x00054B0A File Offset: 0x00052D0A
		public override Guid DocumentType
		{
			get
			{
				return this.documentType;
			}
		}

		// Token: 0x17000848 RID: 2120
		// (get) Token: 0x06001A9F RID: 6815 RVA: 0x00054B12 File Offset: 0x00052D12
		public override Guid CheckSumAlgorithmId
		{
			get
			{
				return this.checkSumAlgorithmId;
			}
		}

		// Token: 0x17000849 RID: 2121
		// (get) Token: 0x06001AA0 RID: 6816 RVA: 0x00054B1A File Offset: 0x00052D1A
		public override byte[] CheckSum
		{
			get
			{
				return this.checkSum;
			}
		}

		// Token: 0x1700084A RID: 2122
		// (get) Token: 0x06001AA1 RID: 6817 RVA: 0x00054B22 File Offset: 0x00052D22
		public override PdbCustomDebugInfo[] CustomDebugInfos
		{
			get
			{
				return this.customDebugInfos;
			}
		}

		// Token: 0x06001AA2 RID: 6818 RVA: 0x00054B2A File Offset: 0x00052D2A
		public SymbolDocumentImpl(string url, Guid language, Guid languageVendor, Guid documentType, Guid checkSumAlgorithmId, byte[] checkSum, PdbCustomDebugInfo[] customDebugInfos)
		{
			this.url = url;
			this.language = language;
			this.languageVendor = languageVendor;
			this.documentType = documentType;
			this.checkSumAlgorithmId = checkSumAlgorithmId;
			this.checkSum = checkSum;
			this.customDebugInfos = customDebugInfos;
		}

		// Token: 0x040009A2 RID: 2466
		private readonly string url;

		// Token: 0x040009A3 RID: 2467
		private Guid language;

		// Token: 0x040009A4 RID: 2468
		private Guid languageVendor;

		// Token: 0x040009A5 RID: 2469
		private Guid documentType;

		// Token: 0x040009A6 RID: 2470
		private Guid checkSumAlgorithmId;

		// Token: 0x040009A7 RID: 2471
		private readonly byte[] checkSum;

		// Token: 0x040009A8 RID: 2472
		private readonly PdbCustomDebugInfo[] customDebugInfos;
	}
}
