using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Formatting;
using dnSpy.Hex.MEF;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Hex.Formatting
{
	// Token: 0x0200039E RID: 926
	[Export(typeof(HexLineTransformProviderService))]
	internal sealed class HexLineTransformProviderServiceImpl : HexLineTransformProviderService
	{
		// Token: 0x06001F84 RID: 8068 RVA: 0x0007B67A File Offset: 0x0007987A
		[ImportingConstructor]
		private HexLineTransformProviderServiceImpl([ImportMany] IEnumerable<Lazy<HexLineTransformSourceProvider, ITextViewRoleMetadata>> lineTransformSourceProviders)
		{
			this.lineTransformSourceProviders = lineTransformSourceProviders.ToArray<Lazy<HexLineTransformSourceProvider, ITextViewRoleMetadata>>();
		}

		// Token: 0x06001F85 RID: 8069 RVA: 0x0007B690 File Offset: 0x00079890
		public override HexLineTransformProvider Create(WpfHexView hexView, bool removeExtraTextLineVerticalPixels)
		{
			List<HexLineTransformSource> list = new List<HexLineTransformSource>();
			foreach (Lazy<HexLineTransformSourceProvider, ITextViewRoleMetadata> lz in this.lineTransformSourceProviders)
			{
				if (hexView.Roles.ContainsAny(lz.Metadata.TextViewRoles))
				{
					HexLineTransformSource source = lz.Value.Create(hexView);
					if (source != null)
					{
						list.Add(source);
					}
				}
			}
			return new HexLineTransformProviderServiceImpl.HexLineTransformProviderImpl(list.ToArray(), removeExtraTextLineVerticalPixels);
		}

		// Token: 0x04000BA4 RID: 2980
		private readonly Lazy<HexLineTransformSourceProvider, ITextViewRoleMetadata>[] lineTransformSourceProviders;

		// Token: 0x02000A4E RID: 2638
		private sealed class HexLineTransformProviderImpl : HexLineTransformProvider
		{
			// Token: 0x060042CE RID: 17102 RVA: 0x000F9C50 File Offset: 0x000F7E50
			public HexLineTransformProviderImpl(HexLineTransformSource[] lineTransformSources, bool removeExtraTextLineVerticalPixels)
			{
				if (lineTransformSources == null)
				{
					throw new ArgumentNullException("lineTransformSources");
				}
				this.lineTransformSources = lineTransformSources;
				this.removeExtraTextLineVerticalPixels = removeExtraTextLineVerticalPixels;
			}

			// Token: 0x060042CF RID: 17103 RVA: 0x000F9C78 File Offset: 0x000F7E78
			public override LineTransform GetLineTransform(HexViewLine line, double yPosition, ViewRelativePosition placement)
			{
				LineTransform transform = this.removeExtraTextLineVerticalPixels ? new LineTransform(0.0, 0.0, line.DefaultLineTransform.VerticalScale, line.DefaultLineTransform.Right) : line.DefaultLineTransform;
				foreach (HexLineTransformSource source in this.lineTransformSources)
				{
					transform = LineTransform.Combine(transform, source.GetLineTransform(line, yPosition, placement));
				}
				return transform;
			}

			// Token: 0x04001CF9 RID: 7417
			private readonly HexLineTransformSource[] lineTransformSources;

			// Token: 0x04001CFA RID: 7418
			private readonly bool removeExtraTextLineVerticalPixels;
		}
	}
}
