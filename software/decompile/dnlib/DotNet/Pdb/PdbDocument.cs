using System;
using System.Collections.Generic;
using System.Diagnostics;
using dnlib.DotNet.Pdb.Symbols;

namespace dnlib.DotNet.Pdb
{
	// Token: 0x020001E3 RID: 483
	[DebuggerDisplay("{Url}")]
	public sealed class PdbDocument : IHasCustomDebugInformation
	{
		// Token: 0x170007D6 RID: 2006
		// (get) Token: 0x06001906 RID: 6406 RVA: 0x0004DE37 File Offset: 0x0004C037
		// (set) Token: 0x06001907 RID: 6407 RVA: 0x0004DE3F File Offset: 0x0004C03F
		public string Url { get; set; }

		// Token: 0x170007D7 RID: 2007
		// (get) Token: 0x06001908 RID: 6408 RVA: 0x0004DE48 File Offset: 0x0004C048
		// (set) Token: 0x06001909 RID: 6409 RVA: 0x0004DE50 File Offset: 0x0004C050
		public Guid Language { get; set; }

		// Token: 0x170007D8 RID: 2008
		// (get) Token: 0x0600190A RID: 6410 RVA: 0x0004DE59 File Offset: 0x0004C059
		// (set) Token: 0x0600190B RID: 6411 RVA: 0x0004DE61 File Offset: 0x0004C061
		public Guid LanguageVendor { get; set; }

		// Token: 0x170007D9 RID: 2009
		// (get) Token: 0x0600190C RID: 6412 RVA: 0x0004DE6A File Offset: 0x0004C06A
		// (set) Token: 0x0600190D RID: 6413 RVA: 0x0004DE72 File Offset: 0x0004C072
		public Guid DocumentType { get; set; }

		// Token: 0x170007DA RID: 2010
		// (get) Token: 0x0600190E RID: 6414 RVA: 0x0004DE7B File Offset: 0x0004C07B
		// (set) Token: 0x0600190F RID: 6415 RVA: 0x0004DE83 File Offset: 0x0004C083
		public Guid CheckSumAlgorithmId { get; set; }

		// Token: 0x170007DB RID: 2011
		// (get) Token: 0x06001910 RID: 6416 RVA: 0x0004DE8C File Offset: 0x0004C08C
		// (set) Token: 0x06001911 RID: 6417 RVA: 0x0004DE94 File Offset: 0x0004C094
		public byte[] CheckSum { get; set; }

		// Token: 0x170007DC RID: 2012
		// (get) Token: 0x06001912 RID: 6418 RVA: 0x0004DE9D File Offset: 0x0004C09D
		public int HasCustomDebugInformationTag
		{
			get
			{
				return 22;
			}
		}

		// Token: 0x170007DD RID: 2013
		// (get) Token: 0x06001913 RID: 6419 RVA: 0x0004DEA1 File Offset: 0x0004C0A1
		public bool HasCustomDebugInfos
		{
			get
			{
				return this.CustomDebugInfos.Count > 0;
			}
		}

		// Token: 0x170007DE RID: 2014
		// (get) Token: 0x06001914 RID: 6420 RVA: 0x0004DEB1 File Offset: 0x0004C0B1
		public IList<PdbCustomDebugInfo> CustomDebugInfos
		{
			get
			{
				return this.customDebugInfos;
			}
		}

		// Token: 0x06001915 RID: 6421 RVA: 0x0004DEB9 File Offset: 0x0004C0B9
		public PdbDocument()
		{
		}

		// Token: 0x06001916 RID: 6422 RVA: 0x0004DEC1 File Offset: 0x0004C0C1
		public PdbDocument(SymbolDocument symDoc) : this(symDoc, false)
		{
		}

		// Token: 0x06001917 RID: 6423 RVA: 0x0004DECB File Offset: 0x0004C0CB
		private PdbDocument(SymbolDocument symDoc, bool partial)
		{
			if (symDoc == null)
			{
				throw new ArgumentNullException("symDoc");
			}
			this.Url = symDoc.URL;
			if (!partial)
			{
				this.Initialize(symDoc);
			}
		}

		// Token: 0x06001918 RID: 6424 RVA: 0x0004DEF7 File Offset: 0x0004C0F7
		internal static PdbDocument CreatePartialForCompare(SymbolDocument symDoc)
		{
			return new PdbDocument(symDoc, true);
		}

		// Token: 0x06001919 RID: 6425 RVA: 0x0004DF00 File Offset: 0x0004C100
		internal void Initialize(SymbolDocument symDoc)
		{
			this.Language = symDoc.Language;
			this.LanguageVendor = symDoc.LanguageVendor;
			this.DocumentType = symDoc.DocumentType;
			this.CheckSumAlgorithmId = symDoc.CheckSumAlgorithmId;
			this.CheckSum = symDoc.CheckSum;
			this.customDebugInfos = new List<PdbCustomDebugInfo>();
			foreach (PdbCustomDebugInfo item in symDoc.CustomDebugInfos)
			{
				this.customDebugInfos.Add(item);
			}
		}

		// Token: 0x0600191A RID: 6426 RVA: 0x0004DF79 File Offset: 0x0004C179
		public PdbDocument(string url, Guid language, Guid languageVendor, Guid documentType, Guid checkSumAlgorithmId, byte[] checkSum)
		{
			this.Url = url;
			this.Language = language;
			this.LanguageVendor = languageVendor;
			this.DocumentType = documentType;
			this.CheckSumAlgorithmId = checkSumAlgorithmId;
			this.CheckSum = checkSum;
		}

		// Token: 0x0600191B RID: 6427 RVA: 0x0004DFAE File Offset: 0x0004C1AE
		public override int GetHashCode()
		{
			return StringComparer.OrdinalIgnoreCase.GetHashCode(this.Url ?? string.Empty);
		}

		// Token: 0x0600191C RID: 6428 RVA: 0x0004DFCC File Offset: 0x0004C1CC
		public override bool Equals(object obj)
		{
			PdbDocument pdbDocument = obj as PdbDocument;
			return pdbDocument != null && StringComparer.OrdinalIgnoreCase.Equals(this.Url ?? string.Empty, pdbDocument.Url ?? string.Empty);
		}

		// Token: 0x040008FB RID: 2299
		private IList<PdbCustomDebugInfo> customDebugInfos;
	}
}
