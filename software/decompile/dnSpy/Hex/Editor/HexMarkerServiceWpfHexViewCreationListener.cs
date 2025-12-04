using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex.Classification;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Tagging;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Hex.Editor
{
	// Token: 0x0200043E RID: 1086
	[Export(typeof(WpfHexViewCreationListener))]
	[TextViewRole("hex-Analyzable")]
	[TextViewRole("hex-Interactive")]
	internal sealed class HexMarkerServiceWpfHexViewCreationListener : WpfHexViewCreationListener
	{
		// Token: 0x06002459 RID: 9305 RVA: 0x00097F27 File Offset: 0x00096127
		[ImportingConstructor]
		private HexMarkerServiceWpfHexViewCreationListener(HexViewTagAggregatorFactoryService viewTagAggregatorFactoryService, HexEditorFormatMapService editorFormatMapService)
		{
			this.viewTagAggregatorFactoryService = viewTagAggregatorFactoryService;
			this.editorFormatMapService = editorFormatMapService;
		}

		// Token: 0x0600245A RID: 9306 RVA: 0x00097F3D File Offset: 0x0009613D
		public override void HexViewCreated(WpfHexView hexView)
		{
			new HexMarkerService(hexView, this.viewTagAggregatorFactoryService.CreateTagAggregator<HexMarkerTag>(hexView), this.editorFormatMapService.GetEditorFormatMap(hexView));
		}

		// Token: 0x04000E23 RID: 3619
		private readonly HexViewTagAggregatorFactoryService viewTagAggregatorFactoryService;

		// Token: 0x04000E24 RID: 3620
		private readonly HexEditorFormatMapService editorFormatMapService;
	}
}
