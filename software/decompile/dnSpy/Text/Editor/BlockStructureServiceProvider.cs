using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000C0 RID: 192
	[Export(typeof(IBlockStructureServiceProvider))]
	internal sealed class BlockStructureServiceProvider : IBlockStructureServiceProvider
	{
		// Token: 0x0600070E RID: 1806 RVA: 0x0002048D File Offset: 0x0001E68D
		[ImportingConstructor]
		private BlockStructureServiceProvider(IEditorFormatMapService editorFormatMapService)
		{
			this.editorFormatMapService = editorFormatMapService;
		}

		// Token: 0x0600070F RID: 1807 RVA: 0x0002049C File Offset: 0x0001E69C
		public IBlockStructureService GetService(IWpfTextView wpfTextView)
		{
			if (wpfTextView == null)
			{
				throw new ArgumentNullException("wpfTextView");
			}
			return wpfTextView.Properties.GetOrCreateSingletonProperty<BlockStructureService>(typeof(BlockStructureService), () => new BlockStructureService(wpfTextView, this.editorFormatMapService));
		}

		// Token: 0x04000250 RID: 592
		private readonly IEditorFormatMapService editorFormatMapService;
	}
}
