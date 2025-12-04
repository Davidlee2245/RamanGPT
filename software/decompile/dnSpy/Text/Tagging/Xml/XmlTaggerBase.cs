using System;
using System.Collections.Generic;
using dnSpy.Contracts.Text;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Tagging;

namespace dnSpy.Text.Tagging.Xml
{
	// Token: 0x02000060 RID: 96
	internal abstract class XmlTaggerBase : ITagger<IClassificationTag>
	{
		// Token: 0x14000018 RID: 24
		// (add) Token: 0x06000332 RID: 818 RVA: 0x0001179E File Offset: 0x0000F99E
		// (remove) Token: 0x06000333 RID: 819 RVA: 0x000117A0 File Offset: 0x0000F9A0
		public event EventHandler<SnapshotSpanEventArgs> TagsChanged
		{
			add
			{
			}
			remove
			{
			}
		}

		// Token: 0x06000334 RID: 820 RVA: 0x000117A2 File Offset: 0x0000F9A2
		protected XmlTaggerBase(TaggerClassificationTypes taggerClassificationTypes)
		{
			if (taggerClassificationTypes == null)
			{
				throw new ArgumentNullException("taggerClassificationTypes");
			}
			this.taggerClassificationTypes = taggerClassificationTypes;
		}

		// Token: 0x06000335 RID: 821 RVA: 0x000117BF File Offset: 0x0000F9BF
		public IEnumerable<ITagSpan<IClassificationTag>> GetTags(NormalizedSnapshotSpanCollection spans)
		{
			if (spans.Count == 0)
			{
				yield break;
			}
			ITextSnapshot snapshot = spans[0].Snapshot;
			if (this.classifications == null || this.classificationsVersion != snapshot.Version.VersionNumber)
			{
				this.classificationsVersion = snapshot.Version.VersionNumber;
				this.classifications = this.CreateClassifications(snapshot);
			}
			foreach (SnapshotSpan span in spans)
			{
				int index = this.classifications.GetStartIndex(span.Span.Start);
				if (index >= 0)
				{
					int num;
					for (int i = index; i < this.classifications.Count; i = num + 1)
					{
						SpanData<ClassificationTag> spanData = this.classifications[i];
						if (spanData.Span.Start > span.Span.End || spanData.Span.End > snapshot.Length)
						{
							break;
						}
						foreach (ITagSpan<IClassificationTag> t in this.GetTags(new SnapshotSpan(snapshot, spanData.Span), spanData.Data))
						{
							yield return t;
						}
						IEnumerator<ITagSpan<IClassificationTag>> enumerator2 = null;
						num = i;
					}
					span = default(SnapshotSpan);
				}
			}
			IEnumerator<SnapshotSpan> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06000336 RID: 822 RVA: 0x000117D6 File Offset: 0x0000F9D6
		protected virtual IEnumerable<ITagSpan<IClassificationTag>> GetTags(SnapshotSpan span, ClassificationTag tag)
		{
			yield return new TagSpan<IClassificationTag>(span, tag);
			yield break;
		}

		// Token: 0x06000337 RID: 823 RVA: 0x000117F0 File Offset: 0x0000F9F0
		private SpanDataCollection<ClassificationTag> CreateClassifications(ITextSnapshot snapshot)
		{
			SpanDataCollectionBuilder<ClassificationTag> builder = SpanDataCollectionBuilder<ClassificationTag>.CreateBuilder();
			XmlClassifier classifier = new XmlClassifier(snapshot);
			for (;;)
			{
				XmlSpanKind? info = classifier.GetNext();
				if (info == null)
				{
					break;
				}
				ClassificationTag classificationTag = this.GetClassificationTag(info.Value.Kind);
				if (classificationTag != null)
				{
					builder.Add(info.Value.Span, classificationTag);
				}
			}
			return builder.Create();
		}

		// Token: 0x06000338 RID: 824 RVA: 0x00011858 File Offset: 0x0000FA58
		private ClassificationTag GetClassificationTag(XmlKind kind)
		{
			switch (kind)
			{
			case XmlKind.EntityReference:
				return this.taggerClassificationTypes.Attribute;
			case XmlKind.Text:
				return this.taggerClassificationTypes.Text;
			case XmlKind.TextWhitespace:
				return null;
			case XmlKind.Delimiter:
				return this.taggerClassificationTypes.Delimiter;
			case XmlKind.Comment:
				return this.taggerClassificationTypes.Comment;
			case XmlKind.ElementWhitespace:
				return null;
			case XmlKind.ElementName:
				return this.taggerClassificationTypes.Name;
			case XmlKind.AttributeName:
				return this.taggerClassificationTypes.Attribute;
			case XmlKind.AttributeQuote:
				return this.taggerClassificationTypes.AttributeQuotes;
			case XmlKind.AttributeValue:
				return this.taggerClassificationTypes.AttributeValue;
			case XmlKind.AttributeValueXaml:
				return this.taggerClassificationTypes.AttributeValueXaml;
			default:
				return null;
			}
		}

		// Token: 0x0400013C RID: 316
		private readonly TaggerClassificationTypes taggerClassificationTypes;

		// Token: 0x0400013D RID: 317
		private SpanDataCollection<ClassificationTag> classifications;

		// Token: 0x0400013E RID: 318
		private int classificationsVersion;
	}
}
