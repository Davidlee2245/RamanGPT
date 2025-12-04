using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Tagging;

namespace dnSpy.Text.Tagging.Xml
{
	// Token: 0x02000059 RID: 89
	internal sealed class XamlTagger : XmlTaggerBase
	{
		// Token: 0x06000316 RID: 790 RVA: 0x00010D11 File Offset: 0x0000EF11
		public XamlTagger(XamlTaggerClassificationTypes xamlTaggerClassificationTypes) : base(xamlTaggerClassificationTypes)
		{
			this.xamlTaggerClassificationTypes = xamlTaggerClassificationTypes;
			this.xamlAttributeValueClassifier = new XamlAttributeValueClassifier();
		}

		// Token: 0x06000317 RID: 791 RVA: 0x00010D2C File Offset: 0x0000EF2C
		protected override IEnumerable<ITagSpan<IClassificationTag>> GetTags(SnapshotSpan span, ClassificationTag tag)
		{
			if (tag != this.xamlTaggerClassificationTypes.AttributeValueXaml)
			{
				return base.GetTags(span, tag);
			}
			if (!this.xamlAttributeValueClassifier.Initialize(span))
			{
				return base.GetTags(span, tag);
			}
			return this.GetXamlAttributeValueTags();
		}

		// Token: 0x06000318 RID: 792 RVA: 0x00010D62 File Offset: 0x0000EF62
		private IEnumerable<ITagSpan<IClassificationTag>> GetXamlAttributeValueTags()
		{
			foreach (XamlSpan info in this.xamlAttributeValueClassifier.GetTags())
			{
				ClassificationTag tag = this.GetClassificationTag(info.Kind);
				if (tag != null)
				{
					yield return new TagSpan<IClassificationTag>(info.Span, tag);
				}
			}
			IEnumerator<XamlSpan> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06000319 RID: 793 RVA: 0x00010D74 File Offset: 0x0000EF74
		private ClassificationTag GetClassificationTag(XamlKind kind)
		{
			switch (kind)
			{
			case XamlKind.Delimiter:
				return this.xamlTaggerClassificationTypes.Delimiter;
			case XamlKind.Class:
				return this.xamlTaggerClassificationTypes.MarkupExtensionClass;
			case XamlKind.ParameterName:
				return this.xamlTaggerClassificationTypes.MarkupExtensionParameterName;
			case XamlKind.ParameterValue:
				return this.xamlTaggerClassificationTypes.MarkupExtensionParameterValue;
			default:
				return null;
			}
		}

		// Token: 0x0400011E RID: 286
		private readonly XamlTaggerClassificationTypes xamlTaggerClassificationTypes;

		// Token: 0x0400011F RID: 287
		private readonly XamlAttributeValueClassifier xamlAttributeValueClassifier;
	}
}
