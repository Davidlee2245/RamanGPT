using System;
using System.Collections.Generic;
using dnSpy.Contracts.Hex.Editor;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000450 RID: 1104
	internal sealed class HexStructureInfoAggregatorImpl : HexStructureInfoAggregator
	{
		// Token: 0x17000AD2 RID: 2770
		// (get) Token: 0x0600252B RID: 9515 RVA: 0x0009C7DA File Offset: 0x0009A9DA
		protected override IEnumerable<HexStructureInfoProvider> Providers
		{
			get
			{
				return this.providers;
			}
		}

		// Token: 0x0600252C RID: 9516 RVA: 0x0009C7E2 File Offset: 0x0009A9E2
		public HexStructureInfoAggregatorImpl(HexStructureInfoProvider[] providers)
		{
			if (providers == null)
			{
				throw new ArgumentNullException("providers");
			}
			this.providers = providers;
		}

		// Token: 0x04000E67 RID: 3687
		private readonly HexStructureInfoProvider[] providers;
	}
}
