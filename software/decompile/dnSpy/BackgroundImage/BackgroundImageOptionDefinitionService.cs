using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.BackgroundImage;
using dnSpy.Contracts.Hex.Editor;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.BackgroundImage
{
	// Token: 0x02000749 RID: 1865
	[Export(typeof(IBackgroundImageOptionDefinitionService))]
	internal sealed class BackgroundImageOptionDefinitionService : IBackgroundImageOptionDefinitionService
	{
		// Token: 0x17000F36 RID: 3894
		// (get) Token: 0x06003824 RID: 14372 RVA: 0x000DB0AC File Offset: 0x000D92AC
		public Lazy<IBackgroundImageOptionDefinition, IBackgroundImageOptionDefinitionMetadata>[] AllSettings
		{
			get
			{
				return this.backgroundImageOptionDefinitions;
			}
		}

		// Token: 0x06003825 RID: 14373 RVA: 0x000DB0B4 File Offset: 0x000D92B4
		[ImportingConstructor]
		private BackgroundImageOptionDefinitionService([ImportMany] IEnumerable<Lazy<IBackgroundImageOptionDefinition, IBackgroundImageOptionDefinitionMetadata>> backgroundImageOptionDefinitions)
		{
			this.backgroundImageOptionDefinitions = (from a in backgroundImageOptionDefinitions
			orderby a.Metadata.Order
			select a).ToArray<Lazy<IBackgroundImageOptionDefinition, IBackgroundImageOptionDefinitionMetadata>>();
		}

		// Token: 0x06003826 RID: 14374 RVA: 0x000DB0EC File Offset: 0x000D92EC
		public Lazy<IBackgroundImageOptionDefinition, IBackgroundImageOptionDefinitionMetadata> GetOptionDefinition(IWpfTextView wpfTextView)
		{
			foreach (Lazy<IBackgroundImageOptionDefinition, IBackgroundImageOptionDefinitionMetadata> lz in this.backgroundImageOptionDefinitions)
			{
				if (lz.Value.IsSupported(wpfTextView))
				{
					return lz;
				}
			}
			throw new InvalidOperationException();
		}

		// Token: 0x06003827 RID: 14375 RVA: 0x000DB128 File Offset: 0x000D9328
		public Lazy<IBackgroundImageOptionDefinition, IBackgroundImageOptionDefinitionMetadata> GetOptionDefinition(WpfHexView wpfHexView)
		{
			foreach (Lazy<IBackgroundImageOptionDefinition, IBackgroundImageOptionDefinitionMetadata> lz in this.backgroundImageOptionDefinitions)
			{
				if (lz.Value.IsSupported(wpfHexView))
				{
					return lz;
				}
			}
			throw new InvalidOperationException();
		}

		// Token: 0x0400157B RID: 5499
		private readonly Lazy<IBackgroundImageOptionDefinition, IBackgroundImageOptionDefinitionMetadata>[] backgroundImageOptionDefinitions;
	}
}
