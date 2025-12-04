using System;
using System.Diagnostics.SymbolStore;
using dnlib.DotNet.Pdb.Symbols;
using dnlib.IO;

namespace dnlib.DotNet.Pdb.Managed
{
	// Token: 0x0200021E RID: 542
	internal sealed class DbiDocument : SymbolDocument
	{
		// Token: 0x1700085C RID: 2140
		// (get) Token: 0x06001ABC RID: 6844 RVA: 0x00054FFE File Offset: 0x000531FE
		public override string URL
		{
			get
			{
				return this.url;
			}
		}

		// Token: 0x1700085D RID: 2141
		// (get) Token: 0x06001ABD RID: 6845 RVA: 0x00055006 File Offset: 0x00053206
		public override Guid Language
		{
			get
			{
				return this.language;
			}
		}

		// Token: 0x1700085E RID: 2142
		// (get) Token: 0x06001ABE RID: 6846 RVA: 0x0005500E File Offset: 0x0005320E
		public override Guid LanguageVendor
		{
			get
			{
				return this.languageVendor;
			}
		}

		// Token: 0x1700085F RID: 2143
		// (get) Token: 0x06001ABF RID: 6847 RVA: 0x00055016 File Offset: 0x00053216
		public override Guid DocumentType
		{
			get
			{
				return this.documentType;
			}
		}

		// Token: 0x17000860 RID: 2144
		// (get) Token: 0x06001AC0 RID: 6848 RVA: 0x0005501E File Offset: 0x0005321E
		public override Guid CheckSumAlgorithmId
		{
			get
			{
				return this.checkSumAlgorithmId;
			}
		}

		// Token: 0x17000861 RID: 2145
		// (get) Token: 0x06001AC1 RID: 6849 RVA: 0x00055026 File Offset: 0x00053226
		public override byte[] CheckSum
		{
			get
			{
				return this.checkSum;
			}
		}

		// Token: 0x17000862 RID: 2146
		// (get) Token: 0x06001AC2 RID: 6850 RVA: 0x0005502E File Offset: 0x0005322E
		private byte[] SourceCode
		{
			get
			{
				return this.sourceCode;
			}
		}

		// Token: 0x17000863 RID: 2147
		// (get) Token: 0x06001AC3 RID: 6851 RVA: 0x00055038 File Offset: 0x00053238
		public override PdbCustomDebugInfo[] CustomDebugInfos
		{
			get
			{
				if (this.customDebugInfos == null)
				{
					byte[] array = this.SourceCode;
					if (array != null)
					{
						this.customDebugInfos = new PdbCustomDebugInfo[]
						{
							new PdbEmbeddedSourceCustomDebugInfo(array)
						};
					}
					else
					{
						this.customDebugInfos = Array2.Empty<PdbCustomDebugInfo>();
					}
				}
				return this.customDebugInfos;
			}
		}

		// Token: 0x06001AC4 RID: 6852 RVA: 0x0005507F File Offset: 0x0005327F
		public DbiDocument(string url)
		{
			this.url = url;
			this.documentType = SymDocumentType.Text;
		}

		// Token: 0x06001AC5 RID: 6853 RVA: 0x0005509C File Offset: 0x0005329C
		public void Read(ref DataReader reader)
		{
			reader.Position = 0U;
			this.language = reader.ReadGuid();
			this.languageVendor = reader.ReadGuid();
			this.documentType = reader.ReadGuid();
			this.checkSumAlgorithmId = reader.ReadGuid();
			int length = reader.ReadInt32();
			int num = reader.ReadInt32();
			this.checkSum = reader.ReadBytes(length);
			this.sourceCode = ((num == 0) ? null : reader.ReadBytes(num));
		}

		// Token: 0x040009BE RID: 2494
		private readonly string url;

		// Token: 0x040009BF RID: 2495
		private Guid language;

		// Token: 0x040009C0 RID: 2496
		private Guid languageVendor;

		// Token: 0x040009C1 RID: 2497
		private Guid documentType;

		// Token: 0x040009C2 RID: 2498
		private Guid checkSumAlgorithmId;

		// Token: 0x040009C3 RID: 2499
		private byte[] checkSum;

		// Token: 0x040009C4 RID: 2500
		private byte[] sourceCode;

		// Token: 0x040009C5 RID: 2501
		private PdbCustomDebugInfo[] customDebugInfos;
	}
}
