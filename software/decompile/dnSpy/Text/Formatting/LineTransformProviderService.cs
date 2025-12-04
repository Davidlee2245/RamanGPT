using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Text.MEF;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Formatting;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Formatting
{
	// Token: 0x020000B0 RID: 176
	[Export(typeof(ILineTransformProviderService))]
	internal sealed class LineTransformProviderService : ILineTransformProviderService
	{
		// Token: 0x0600066F RID: 1647 RVA: 0x0001D2F9 File Offset: 0x0001B4F9
		[ImportingConstructor]
		private LineTransformProviderService(IContentTypeRegistryService contentTypeRegistryService, [ImportMany] IEnumerable<Lazy<ILineTransformSourceProvider, IContentTypeAndTextViewRoleMetadata>> lineTransformSourceProviders)
		{
			this.contentTypeRegistryService = contentTypeRegistryService;
			this.lineTransformSourceProviders = lineTransformSourceProviders.ToArray<Lazy<ILineTransformSourceProvider, IContentTypeAndTextViewRoleMetadata>>();
		}

		// Token: 0x06000670 RID: 1648 RVA: 0x0001D314 File Offset: 0x0001B514
		public ILineTransformProvider Create(IWpfTextView textView, bool removeExtraTextLineVerticalPixels)
		{
			if (this.providerSelector == null)
			{
				this.providerSelector = new ProviderSelector<ILineTransformSourceProvider, IContentTypeAndTextViewRoleMetadata>(this.contentTypeRegistryService, this.lineTransformSourceProviders);
			}
			IContentType contentType = textView.TextDataModel.ContentType;
			List<ILineTransformSource> list = new List<ILineTransformSource>();
			foreach (Lazy<ILineTransformSourceProvider, IContentTypeAndTextViewRoleMetadata> p in this.providerSelector.GetProviders(contentType))
			{
				if (textView.Roles.ContainsAny(p.Metadata.TextViewRoles))
				{
					ILineTransformSource source = p.Value.Create(textView);
					if (source != null)
					{
						list.Add(source);
					}
				}
			}
			return new LineTransformProviderService.LineTransformProvider(list.ToArray(), removeExtraTextLineVerticalPixels);
		}

		// Token: 0x04000208 RID: 520
		private readonly IContentTypeRegistryService contentTypeRegistryService;

		// Token: 0x04000209 RID: 521
		private readonly Lazy<ILineTransformSourceProvider, IContentTypeAndTextViewRoleMetadata>[] lineTransformSourceProviders;

		// Token: 0x0400020A RID: 522
		private ProviderSelector<ILineTransformSourceProvider, IContentTypeAndTextViewRoleMetadata> providerSelector;

		// Token: 0x020007B7 RID: 1975
		private sealed class LineTransformProvider : ILineTransformProvider, ILineTransformSource
		{
			// Token: 0x06003B10 RID: 15120 RVA: 0x000E4AEF File Offset: 0x000E2CEF
			public LineTransformProvider(ILineTransformSource[] lineTransformSources, bool removeExtraTextLineVerticalPixels)
			{
				if (lineTransformSources == null)
				{
					throw new ArgumentNullException("lineTransformSources");
				}
				this.lineTransformSources = lineTransformSources;
				this.removeExtraTextLineVerticalPixels = removeExtraTextLineVerticalPixels;
			}

			// Token: 0x06003B11 RID: 15121 RVA: 0x000E4B14 File Offset: 0x000E2D14
			public LineTransform GetLineTransform(ITextViewLine line, double yPosition, ViewRelativePosition placement)
			{
				LineTransform transform = this.removeExtraTextLineVerticalPixels ? new LineTransform(0.0, 0.0, line.DefaultLineTransform.VerticalScale, line.DefaultLineTransform.Right) : line.DefaultLineTransform;
				foreach (ILineTransformSource source in this.lineTransformSources)
				{
					transform = LineTransform.Combine(transform, source.GetLineTransform(line, yPosition, placement));
				}
				return transform;
			}

			// Token: 0x040017DD RID: 6109
			private readonly ILineTransformSource[] lineTransformSources;

			// Token: 0x040017DE RID: 6110
			private readonly bool removeExtraTextLineVerticalPixels;
		}
	}
}
