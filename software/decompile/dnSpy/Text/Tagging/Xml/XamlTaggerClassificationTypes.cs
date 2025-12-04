using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Tagging;

namespace dnSpy.Text.Tagging.Xml
{
	// Token: 0x0200005A RID: 90
	[Export(typeof(XamlTaggerClassificationTypes))]
	internal sealed class XamlTaggerClassificationTypes : TaggerClassificationTypes
	{
		// Token: 0x170000ED RID: 237
		// (get) Token: 0x0600031A RID: 794 RVA: 0x00010DCA File Offset: 0x0000EFCA
		public ClassificationTag MarkupExtensionClass { get; }

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x0600031B RID: 795 RVA: 0x00010DD2 File Offset: 0x0000EFD2
		public ClassificationTag MarkupExtensionParameterName { get; }

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x0600031C RID: 796 RVA: 0x00010DDA File Offset: 0x0000EFDA
		public ClassificationTag MarkupExtensionParameterValue { get; }

		// Token: 0x0600031D RID: 797 RVA: 0x00010DE4 File Offset: 0x0000EFE4
		[ImportingConstructor]
		private XamlTaggerClassificationTypes(IClassificationTypeRegistryService classificationTypeRegistryService)
		{
			base.Attribute = new ClassificationTag(classificationTypeRegistryService.GetClassificationType("Theme-XamlAttribute"));
			base.AttributeQuotes = new ClassificationTag(classificationTypeRegistryService.GetClassificationType("Theme-XamlAttributeQuotes"));
			base.AttributeValue = new ClassificationTag(classificationTypeRegistryService.GetClassificationType("Theme-XamlAttributeValue"));
			base.AttributeValueXaml = new ClassificationTag(classificationTypeRegistryService.GetClassificationType("Theme-XamlAttributeValue"));
			base.CDataSection = new ClassificationTag(classificationTypeRegistryService.GetClassificationType("Theme-XamlCDataSection"));
			base.Comment = new ClassificationTag(classificationTypeRegistryService.GetClassificationType("Theme-XamlComment"));
			base.Delimiter = new ClassificationTag(classificationTypeRegistryService.GetClassificationType("Theme-XamlDelimiter"));
			base.Keyword = new ClassificationTag(classificationTypeRegistryService.GetClassificationType("Theme-XamlKeyword"));
			this.MarkupExtensionClass = new ClassificationTag(classificationTypeRegistryService.GetClassificationType("Theme-XamlMarkupExtensionClass"));
			this.MarkupExtensionParameterName = new ClassificationTag(classificationTypeRegistryService.GetClassificationType("Theme-XamlMarkupExtensionParameterName"));
			this.MarkupExtensionParameterValue = new ClassificationTag(classificationTypeRegistryService.GetClassificationType("Theme-XamlMarkupExtensionParameterValue"));
			base.Name = new ClassificationTag(classificationTypeRegistryService.GetClassificationType("Theme-XamlName"));
			base.ProcessingInstruction = new ClassificationTag(classificationTypeRegistryService.GetClassificationType("Theme-XamlProcessingInstruction"));
			base.Text = new ClassificationTag(classificationTypeRegistryService.GetClassificationType("Theme-XamlText"));
		}
	}
}
