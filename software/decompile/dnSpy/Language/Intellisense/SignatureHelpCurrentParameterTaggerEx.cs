using System;
using System.Collections.Generic;
using dnSpy.Contracts.Language.Intellisense;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Tagging;

namespace dnSpy.Language.Intellisense
{
	// Token: 0x020002FA RID: 762
	internal sealed class SignatureHelpCurrentParameterTaggerEx : ITagger<IClassificationTag>
	{
		// Token: 0x14000077 RID: 119
		// (add) Token: 0x06001A32 RID: 6706 RVA: 0x00066C91 File Offset: 0x00064E91
		// (remove) Token: 0x06001A33 RID: 6707 RVA: 0x00066C93 File Offset: 0x00064E93
		public event EventHandler<SnapshotSpanEventArgs> TagsChanged
		{
			add
			{
			}
			remove
			{
			}
		}

		// Token: 0x06001A34 RID: 6708 RVA: 0x00066C98 File Offset: 0x00064E98
		public SignatureHelpCurrentParameterTaggerEx(ITextBuffer buffer, ClassificationTag signatureHelpDocumentationClassificationTag, ClassificationTag signatureHelpParameterClassificationTag, ClassificationTag signatureHelpParameterDocumentationClassificationTag)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			this.buffer = buffer;
			if (signatureHelpDocumentationClassificationTag == null)
			{
				throw new ArgumentNullException("signatureHelpDocumentationClassificationTag");
			}
			this.signatureHelpDocumentationClassificationTag = signatureHelpDocumentationClassificationTag;
			if (signatureHelpParameterClassificationTag == null)
			{
				throw new ArgumentNullException("signatureHelpParameterClassificationTag");
			}
			this.signatureHelpParameterClassificationTag = signatureHelpParameterClassificationTag;
			if (signatureHelpParameterDocumentationClassificationTag == null)
			{
				throw new ArgumentNullException("signatureHelpParameterDocumentationClassificationTag");
			}
			this.signatureHelpParameterDocumentationClassificationTag = signatureHelpParameterDocumentationClassificationTag;
		}

		// Token: 0x06001A35 RID: 6709 RVA: 0x00066D04 File Offset: 0x00064F04
		public IEnumerable<ITagSpan<IClassificationTag>> GetTags(NormalizedSnapshotSpanCollection spans)
		{
			SignatureHelpClassifierContext context = this.buffer.TryGetSignatureHelpClassifierContext();
			if (context == null || context.Session.IsDismissed)
			{
				yield break;
			}
			ClassificationTag tag;
			if (context.Type == SignatureHelpClassifierContextTypes.SignatureDocumentation)
			{
				tag = this.signatureHelpDocumentationClassificationTag;
			}
			else if (context.Type == SignatureHelpClassifierContextTypes.ParameterName)
			{
				tag = this.signatureHelpParameterClassificationTag;
			}
			else
			{
				if (!(context.Type == SignatureHelpClassifierContextTypes.ParameterDocumentation))
				{
					yield break;
				}
				tag = this.signatureHelpParameterDocumentationClassificationTag;
			}
			yield return new TagSpan<IClassificationTag>(new SnapshotSpan(this.buffer.CurrentSnapshot, 0, this.buffer.CurrentSnapshot.Length), tag);
			yield break;
		}

		// Token: 0x040009D2 RID: 2514
		private readonly ITextBuffer buffer;

		// Token: 0x040009D3 RID: 2515
		private readonly ClassificationTag signatureHelpDocumentationClassificationTag;

		// Token: 0x040009D4 RID: 2516
		private readonly ClassificationTag signatureHelpParameterClassificationTag;

		// Token: 0x040009D5 RID: 2517
		private readonly ClassificationTag signatureHelpParameterDocumentationClassificationTag;
	}
}
