using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex.Classification;
using dnSpy.Contracts.Hex.Editor;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.Hex.Classification
{
	// Token: 0x020004ED RID: 1261
	[Export(typeof(HexEditorFormatMapService))]
	internal sealed class HexEditorFormatMapServiceImpl : HexEditorFormatMapService
	{
		// Token: 0x060028C5 RID: 10437 RVA: 0x000A9C4F File Offset: 0x000A7E4F
		[ImportingConstructor]
		private HexEditorFormatMapServiceImpl(IEditorFormatMapService editorFormatMapService)
		{
			this.editorFormatMapService = editorFormatMapService;
		}

		// Token: 0x060028C6 RID: 10438 RVA: 0x000A9C5E File Offset: 0x000A7E5E
		public override IEditorFormatMap GetEditorFormatMap(HexView view)
		{
			return this.editorFormatMapService.GetEditorFormatMap(HexTextView.GetOrCreate(view));
		}

		// Token: 0x060028C7 RID: 10439 RVA: 0x000A9C71 File Offset: 0x000A7E71
		public override IEditorFormatMap GetEditorFormatMap(string category)
		{
			return this.editorFormatMapService.GetEditorFormatMap(category);
		}

		// Token: 0x04000FC5 RID: 4037
		private readonly IEditorFormatMapService editorFormatMapService;
	}
}
