using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Operations;
using dnSpy.Hex.MEF;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.Editor
{
	// Token: 0x0200045F RID: 1119
	[Export(typeof(WpfHexViewCreationListener))]
	[TextViewRole("hex-Interactive")]
	internal sealed class MouseWpfHexViewCreationListener : WpfHexViewCreationListener
	{
		// Token: 0x0600256A RID: 9578 RVA: 0x0009DCC6 File Offset: 0x0009BEC6
		[ImportingConstructor]
		private MouseWpfHexViewCreationListener(HexEditorOperationsFactoryService editorOperationsFactoryService, [ImportMany] IEnumerable<Lazy<HexMouseProcessorProvider, IOrderableTextViewRoleMetadata>> mouseProcessorProviders)
		{
			this.editorOperationsFactoryService = editorOperationsFactoryService;
			this.mouseProcessorProviders = Orderer.Order<HexMouseProcessorProvider, IOrderableTextViewRoleMetadata>(mouseProcessorProviders).ToArray<Lazy<HexMouseProcessorProvider, IOrderableTextViewRoleMetadata>>();
		}

		// Token: 0x0600256B RID: 9579 RVA: 0x0009DCE6 File Offset: 0x0009BEE6
		public override void HexViewCreated(WpfHexView hexView)
		{
			if (!hexView.Roles.Contains("hex-Interactive"))
			{
				return;
			}
			new HexViewMouseProcessorCollection(hexView, this.editorOperationsFactoryService, this.mouseProcessorProviders);
		}

		// Token: 0x04000E7D RID: 3709
		private readonly HexEditorOperationsFactoryService editorOperationsFactoryService;

		// Token: 0x04000E7E RID: 3710
		private readonly Lazy<HexMouseProcessorProvider, IOrderableTextViewRoleMetadata>[] mouseProcessorProviders;
	}
}
