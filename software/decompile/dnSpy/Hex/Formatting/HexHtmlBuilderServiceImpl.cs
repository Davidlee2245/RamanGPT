using System;
using System.ComponentModel.Composition;
using System.Threading;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Classification;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Formatting;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.Hex.Formatting
{
	// Token: 0x02000398 RID: 920
	[Export(typeof(HexHtmlBuilderService))]
	internal sealed class HexHtmlBuilderServiceImpl : HexHtmlBuilderService
	{
		// Token: 0x06001F63 RID: 8035 RVA: 0x0007ADC9 File Offset: 0x00078FC9
		[ImportingConstructor]
		private HexHtmlBuilderServiceImpl(HexClassificationFormatMapService classificationFormatMapService, HexClassifierAggregatorService classifierAggregatorService, HexViewClassifierAggregatorService viewClassifierAggregatorService)
		{
			this.classificationFormatMapService = classificationFormatMapService;
			this.classifierAggregatorService = classifierAggregatorService;
			this.viewClassifierAggregatorService = viewClassifierAggregatorService;
		}

		// Token: 0x06001F64 RID: 8036 RVA: 0x0007ADE8 File Offset: 0x00078FE8
		public override string GenerateHtmlFragment(NormalizedHexBufferSpanCollection spans, HexBufferLineFormatter bufferLines, string delimiter, CancellationToken cancellationToken)
		{
			if (spans == null)
			{
				throw new ArgumentNullException("spans");
			}
			if (bufferLines == null)
			{
				throw new ArgumentNullException("bufferLines");
			}
			if (delimiter == null)
			{
				throw new ArgumentNullException("delimiter");
			}
			if (spans.Count != 0 && spans[0].Buffer != bufferLines.Buffer)
			{
				throw new ArgumentException();
			}
			return this.GenerateHtmlFragmentCore(bufferLines, spans, null, delimiter, cancellationToken);
		}

		// Token: 0x06001F65 RID: 8037 RVA: 0x0007AE50 File Offset: 0x00079050
		public override string GenerateHtmlFragment(NormalizedHexBufferSpanCollection spans, HexView hexView, string delimiter, CancellationToken cancellationToken)
		{
			if (spans == null)
			{
				throw new ArgumentNullException("spans");
			}
			if (hexView == null)
			{
				throw new ArgumentNullException("hexView");
			}
			if (delimiter == null)
			{
				throw new ArgumentNullException("delimiter");
			}
			return this.GenerateHtmlFragmentCore(hexView.BufferLines, spans, hexView, delimiter, cancellationToken);
		}

		// Token: 0x06001F66 RID: 8038 RVA: 0x0007AE90 File Offset: 0x00079090
		private string GenerateHtmlFragmentCore(HexBufferLineFormatter bufferLines, NormalizedHexBufferSpanCollection spans, HexView hexView, string delimiter, CancellationToken cancellationToken)
		{
			HexClassifier classifier = null;
			string result;
			try
			{
				IClassificationFormatMap classificationFormatMap;
				if (hexView != null)
				{
					classifier = this.viewClassifierAggregatorService.GetClassifier(hexView);
					classificationFormatMap = this.classificationFormatMapService.GetClassificationFormatMap(hexView);
				}
				else
				{
					classifier = ((spans.Count == 0) ? null : this.classifierAggregatorService.GetClassifier(spans[0].Buffer));
					classificationFormatMap = this.classificationFormatMapService.GetClassificationFormatMap("HexEditor");
				}
				HexHtmlBuilder builder = new HexHtmlBuilder(classificationFormatMap, delimiter, 4);
				if (spans.Count != 0)
				{
					builder.Add(bufferLines, classifier, spans, cancellationToken);
				}
				result = builder.Create();
			}
			finally
			{
				if (classifier != null)
				{
					classifier.Dispose();
				}
			}
			return result;
		}

		// Token: 0x04000B93 RID: 2963
		private readonly HexClassificationFormatMapService classificationFormatMapService;

		// Token: 0x04000B94 RID: 2964
		private readonly HexClassifierAggregatorService classifierAggregatorService;

		// Token: 0x04000B95 RID: 2965
		private readonly HexViewClassifierAggregatorService viewClassifierAggregatorService;
	}
}
