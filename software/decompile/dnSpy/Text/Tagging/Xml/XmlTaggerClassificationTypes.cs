using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Tagging;

namespace dnSpy.Text.Tagging.Xml
{
	// Token: 0x02000061 RID: 97
	[Export(typeof(XmlTaggerClassificationTypes))]
	internal sealed class XmlTaggerClassificationTypes : TaggerClassificationTypes
	{
		// Token: 0x06000339 RID: 825 RVA: 0x0001190C File Offset: 0x0000FB0C
		[ImportingConstructor]
		private XmlTaggerClassificationTypes(IClassificationTypeRegistryService classificationTypeRegistryService)
		{
			base.Attribute = new ClassificationTag(classificationTypeRegistryService.GetClassificationType("Theme-XmlAttribute"));
			base.AttributeQuotes = new ClassificationTag(classificationTypeRegistryService.GetClassificationType("Theme-XmlAttributeQuotes"));
			base.AttributeValue = new ClassificationTag(classificationTypeRegistryService.GetClassificationType("Theme-XmlAttributeValue"));
			base.AttributeValueXaml = new ClassificationTag(classificationTypeRegistryService.GetClassificationType("Theme-XmlAttributeValue"));
			base.CDataSection = new ClassificationTag(classificationTypeRegistryService.GetClassificationType("Theme-XmlCDataSection"));
			base.Comment = new ClassificationTag(classificationTypeRegistryService.GetClassificationType("Theme-XmlComment"));
			base.Delimiter = new ClassificationTag(classificationTypeRegistryService.GetClassificationType("Theme-XmlDelimiter"));
			base.Keyword = new ClassificationTag(classificationTypeRegistryService.GetClassificationType("Theme-XmlKeyword"));
			base.Name = new ClassificationTag(classificationTypeRegistryService.GetClassificationType("Theme-XmlName"));
			base.ProcessingInstruction = new ClassificationTag(classificationTypeRegistryService.GetClassificationType("Theme-XmlProcessingInstruction"));
			base.Text = new ClassificationTag(classificationTypeRegistryService.GetClassificationType("Theme-XmlText"));
		}
	}
}
