using System;
using System.Collections.Generic;
using dnSpy.Contracts.Language.Intellisense;
using Microsoft.VisualStudio.Language.Intellisense;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Tagging;

namespace dnSpy.Language.Intellisense
{
	// Token: 0x020002F9 RID: 761
	internal sealed class SignatureHelpCurrentParameterTagger : ITagger<IClassificationTag>
	{
		// Token: 0x14000076 RID: 118
		// (add) Token: 0x06001A2E RID: 6702 RVA: 0x00066C28 File Offset: 0x00064E28
		// (remove) Token: 0x06001A2F RID: 6703 RVA: 0x00066C2A File Offset: 0x00064E2A
		public event EventHandler<SnapshotSpanEventArgs> TagsChanged
		{
			add
			{
			}
			remove
			{
			}
		}

		// Token: 0x06001A30 RID: 6704 RVA: 0x00066C2C File Offset: 0x00064E2C
		public SignatureHelpCurrentParameterTagger(ISignatureHelpSession session, ITextBuffer buffer, ClassificationTag signatureHelpCurrentParameterClassificationTag)
		{
			if (session == null)
			{
				throw new ArgumentNullException("session");
			}
			this.session = session;
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			this.buffer = buffer;
			if (signatureHelpCurrentParameterClassificationTag == null)
			{
				throw new ArgumentNullException("signatureHelpCurrentParameterClassificationTag");
			}
			this.signatureHelpCurrentParameterClassificationTag = signatureHelpCurrentParameterClassificationTag;
		}

		// Token: 0x06001A31 RID: 6705 RVA: 0x00066C81 File Offset: 0x00064E81
		public IEnumerable<ITagSpan<IClassificationTag>> GetTags(NormalizedSnapshotSpanCollection spans)
		{
			if (this.session.IsDismissed)
			{
				yield break;
			}
			ISignature selectedSignature = this.session.SelectedSignature;
			IParameter parameter = (selectedSignature != null) ? selectedSignature.CurrentParameter : null;
			if (parameter == null)
			{
				yield break;
			}
			Span locus = this.buffer.GetUsePrettyPrintedContent() ? parameter.PrettyPrintedLocus : parameter.Locus;
			ITextSnapshot snapshot = this.buffer.CurrentSnapshot;
			if (locus.End > snapshot.Length)
			{
				yield break;
			}
			yield return new TagSpan<IClassificationTag>(new SnapshotSpan(snapshot, locus), this.signatureHelpCurrentParameterClassificationTag);
			yield break;
		}

		// Token: 0x040009CF RID: 2511
		private readonly ITextBuffer buffer;

		// Token: 0x040009D0 RID: 2512
		private readonly ISignatureHelpSession session;

		// Token: 0x040009D1 RID: 2513
		private readonly ClassificationTag signatureHelpCurrentParameterClassificationTag;
	}
}
