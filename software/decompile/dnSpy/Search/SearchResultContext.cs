using System;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Text.Classification;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.Search
{
	// Token: 0x0200022C RID: 556
	internal sealed class SearchResultContext
	{
		// Token: 0x17000454 RID: 1108
		// (get) Token: 0x0600126A RID: 4714 RVA: 0x00053115 File Offset: 0x00051315
		// (set) Token: 0x0600126B RID: 4715 RVA: 0x0005311D File Offset: 0x0005131D
		public bool SyntaxHighlight { get; set; }

		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x0600126C RID: 4716 RVA: 0x00053126 File Offset: 0x00051326
		// (set) Token: 0x0600126D RID: 4717 RVA: 0x0005312E File Offset: 0x0005132E
		public IDecompiler Decompiler { get; set; }

		// Token: 0x17000456 RID: 1110
		// (get) Token: 0x0600126E RID: 4718 RVA: 0x00053137 File Offset: 0x00051337
		public IClassificationFormatMap ClassificationFormatMap { get; }

		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x0600126F RID: 4719 RVA: 0x0005313F File Offset: 0x0005133F
		public ITextElementProvider TextElementProvider { get; }

		// Token: 0x06001270 RID: 4720 RVA: 0x00053148 File Offset: 0x00051348
		public SearchResultContext(IClassificationFormatMap classificationFormatMap, ITextElementProvider textElementProvider, IDecompiler decompiler)
		{
			this.SyntaxHighlight = true;
			if (classificationFormatMap == null)
			{
				throw new ArgumentNullException("classificationFormatMap");
			}
			this.ClassificationFormatMap = classificationFormatMap;
			if (textElementProvider == null)
			{
				throw new ArgumentNullException("textElementProvider");
			}
			this.TextElementProvider = textElementProvider;
			if (decompiler == null)
			{
				throw new ArgumentNullException("decompiler");
			}
			this.Decompiler = decompiler;
		}
	}
}
