using System;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using dnSpy.Contracts.Documents.Tabs.DocViewer.ToolTips;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.Text.Classification;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.Documents.Tabs.DocViewer.ToolTips
{
	// Token: 0x0200064A RID: 1610
	internal sealed class ToolTipProviderContext : IDocumentViewerToolTipProviderContext
	{
		// Token: 0x17000D0E RID: 3342
		// (get) Token: 0x060030FC RID: 12540 RVA: 0x000C6C2F File Offset: 0x000C4E2F
		public IDocumentViewer DocumentViewer { get; }

		// Token: 0x17000D0F RID: 3343
		// (get) Token: 0x060030FD RID: 12541 RVA: 0x000C6C37 File Offset: 0x000C4E37
		public IDecompiler Decompiler { get; }

		// Token: 0x060030FE RID: 12542 RVA: 0x000C6C40 File Offset: 0x000C4E40
		public ToolTipProviderContext(IDotNetImageService dotNetImageService, IDecompiler decompiler, ICodeToolTipSettings codeToolTipSettings, IDocumentViewer documentViewer, IClassificationFormatMap classificationFormatMap, IThemeClassificationTypeService themeClassificationTypeService, IClassificationTypeRegistryService classificationTypeRegistryService)
		{
			if (documentViewer == null)
			{
				throw new ArgumentNullException("documentViewer");
			}
			this.DocumentViewer = documentViewer;
			if (dotNetImageService == null)
			{
				throw new ArgumentNullException("dotNetImageService");
			}
			this.dotNetImageService = dotNetImageService;
			if (decompiler == null)
			{
				throw new ArgumentNullException("decompiler");
			}
			this.Decompiler = decompiler;
			if (codeToolTipSettings == null)
			{
				throw new ArgumentNullException("codeToolTipSettings");
			}
			this.codeToolTipSettings = codeToolTipSettings;
			if (classificationFormatMap == null)
			{
				throw new ArgumentNullException("classificationFormatMap");
			}
			this.classificationFormatMap = classificationFormatMap;
			if (themeClassificationTypeService == null)
			{
				throw new ArgumentNullException("themeClassificationTypeService");
			}
			this.themeClassificationTypeService = themeClassificationTypeService;
			if (classificationTypeRegistryService == null)
			{
				throw new ArgumentNullException("classificationTypeRegistryService");
			}
			this.classificationTypeRegistryService = classificationTypeRegistryService;
		}

		// Token: 0x060030FF RID: 12543 RVA: 0x000C6CF1 File Offset: 0x000C4EF1
		public ICodeToolTipProvider Create()
		{
			return new CodeToolTipProvider(this.DocumentViewer.TextView, this.dotNetImageService, this.classificationFormatMap, this.themeClassificationTypeService, this.classificationTypeRegistryService, this.codeToolTipSettings.SyntaxHighlight);
		}

		// Token: 0x040012CB RID: 4811
		private readonly IDotNetImageService dotNetImageService;

		// Token: 0x040012CC RID: 4812
		private readonly ICodeToolTipSettings codeToolTipSettings;

		// Token: 0x040012CD RID: 4813
		private readonly IClassificationFormatMap classificationFormatMap;

		// Token: 0x040012CE RID: 4814
		private readonly IThemeClassificationTypeService themeClassificationTypeService;

		// Token: 0x040012CF RID: 4815
		private readonly IClassificationTypeRegistryService classificationTypeRegistryService;
	}
}
