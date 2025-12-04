using System;
using dnSpy.Text.MEF;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.Text.Classification
{
	// Token: 0x020001B8 RID: 440
	internal interface IEditorFormatDefinitionService
	{
		// Token: 0x17000395 RID: 917
		// (get) Token: 0x06000EAB RID: 3755
		Lazy<EditorFormatDefinition, IEditorFormatMetadata>[] EditorFormatDefinitions { get; }

		// Token: 0x17000396 RID: 918
		// (get) Token: 0x06000EAC RID: 3756
		Lazy<EditorFormatDefinition, IClassificationFormatMetadata>[] ClassificationFormatDefinitions { get; }

		// Token: 0x06000EAD RID: 3757
		EditorFormatDefinition GetDefinition(string key);
	}
}
