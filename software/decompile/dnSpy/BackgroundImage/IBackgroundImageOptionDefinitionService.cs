using System;
using dnSpy.Contracts.BackgroundImage;
using dnSpy.Contracts.Hex.Editor;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.BackgroundImage
{
	// Token: 0x02000748 RID: 1864
	internal interface IBackgroundImageOptionDefinitionService
	{
		// Token: 0x06003821 RID: 14369
		Lazy<IBackgroundImageOptionDefinition, IBackgroundImageOptionDefinitionMetadata> GetOptionDefinition(IWpfTextView wpfTextView);

		// Token: 0x06003822 RID: 14370
		Lazy<IBackgroundImageOptionDefinition, IBackgroundImageOptionDefinitionMetadata> GetOptionDefinition(WpfHexView wpfHexView);

		// Token: 0x17000F35 RID: 3893
		// (get) Token: 0x06003823 RID: 14371
		Lazy<IBackgroundImageOptionDefinition, IBackgroundImageOptionDefinitionMetadata>[] AllSettings { get; }
	}
}
