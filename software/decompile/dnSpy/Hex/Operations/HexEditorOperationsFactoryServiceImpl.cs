using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Formatting;
using dnSpy.Contracts.Hex.Operations;

namespace dnSpy.Hex.Operations
{
	// Token: 0x0200034E RID: 846
	[Export(typeof(HexEditorOperationsFactoryService))]
	internal sealed class HexEditorOperationsFactoryServiceImpl : HexEditorOperationsFactoryService
	{
		// Token: 0x06001D4C RID: 7500 RVA: 0x00071DD8 File Offset: 0x0006FFD8
		[ImportingConstructor]
		private HexEditorOperationsFactoryServiceImpl(HexHtmlBuilderService htmlBuilderService, HexBufferFileServiceFactory hexBufferFileServiceFactory, Lazy<HexStructureInfoAggregatorFactory> hexStructureInfoAggregatorFactory, Lazy<HexReferenceHandlerService> hexReferenceHandlerService, Lazy<HexFileStructureInfoServiceFactory> hexFileStructureInfoServiceFactory)
		{
			this.htmlBuilderService = htmlBuilderService;
			this.hexBufferFileServiceFactory = hexBufferFileServiceFactory;
			this.hexStructureInfoAggregatorFactory = hexStructureInfoAggregatorFactory;
			this.hexReferenceHandlerService = hexReferenceHandlerService;
			this.hexFileStructureInfoServiceFactory = hexFileStructureInfoServiceFactory;
		}

		// Token: 0x06001D4D RID: 7501 RVA: 0x00071E08 File Offset: 0x00070008
		public override HexEditorOperations GetEditorOperations(HexView hexView)
		{
			if (hexView == null)
			{
				throw new ArgumentNullException("hexView");
			}
			return hexView.Properties.GetOrCreateSingletonProperty<HexEditorOperationsImpl>(typeof(HexEditorOperations), () => new HexEditorOperationsImpl(hexView, this.htmlBuilderService, this.hexBufferFileServiceFactory, this.hexStructureInfoAggregatorFactory, this.hexReferenceHandlerService, this.hexFileStructureInfoServiceFactory));
		}

		// Token: 0x06001D4E RID: 7502 RVA: 0x00071E62 File Offset: 0x00070062
		internal static void RemoveFromProperties(HexEditorOperations editorOperations)
		{
			editorOperations.HexView.Properties.RemoveProperty(typeof(HexEditorOperations));
		}

		// Token: 0x04000AD2 RID: 2770
		private readonly HexHtmlBuilderService htmlBuilderService;

		// Token: 0x04000AD3 RID: 2771
		private readonly HexBufferFileServiceFactory hexBufferFileServiceFactory;

		// Token: 0x04000AD4 RID: 2772
		private readonly Lazy<HexStructureInfoAggregatorFactory> hexStructureInfoAggregatorFactory;

		// Token: 0x04000AD5 RID: 2773
		private readonly Lazy<HexReferenceHandlerService> hexReferenceHandlerService;

		// Token: 0x04000AD6 RID: 2774
		private readonly Lazy<HexFileStructureInfoServiceFactory> hexFileStructureInfoServiceFactory;
	}
}
