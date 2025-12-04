using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Hex.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.Editor
{
	// Token: 0x0200044F RID: 1103
	[Export(typeof(HexStructureInfoAggregatorFactory))]
	internal sealed class HexStructureInfoAggregatorFactoryImpl : HexStructureInfoAggregatorFactory
	{
		// Token: 0x06002529 RID: 9513 RVA: 0x0009C766 File Offset: 0x0009A966
		[ImportingConstructor]
		private HexStructureInfoAggregatorFactoryImpl([ImportMany] IEnumerable<Lazy<HexStructureInfoProviderFactory, IOrderable>> hexStructureInfoProviderFactories)
		{
			this.hexStructureInfoProviderFactories = Orderer.Order<HexStructureInfoProviderFactory, IOrderable>(hexStructureInfoProviderFactories).ToArray<Lazy<HexStructureInfoProviderFactory, IOrderable>>();
		}

		// Token: 0x0600252A RID: 9514 RVA: 0x0009C780 File Offset: 0x0009A980
		public override HexStructureInfoAggregator Create(HexView hexView)
		{
			if (hexView == null)
			{
				throw new ArgumentNullException("hexView");
			}
			return hexView.Properties.GetOrCreateSingletonProperty<HexStructureInfoAggregatorImpl>(typeof(HexStructureInfoAggregatorImpl), delegate()
			{
				List<HexStructureInfoProvider> list = new List<HexStructureInfoProvider>(this.hexStructureInfoProviderFactories.Length);
				Lazy<HexStructureInfoProviderFactory, IOrderable>[] array = this.hexStructureInfoProviderFactories;
				for (int i = 0; i < array.Length; i++)
				{
					HexStructureInfoProvider provider = array[i].Value.Create(hexView);
					if (provider != null)
					{
						list.Add(provider);
					}
				}
				return new HexStructureInfoAggregatorImpl(list.ToArray());
			});
		}

		// Token: 0x04000E66 RID: 3686
		private readonly Lazy<HexStructureInfoProviderFactory, IOrderable>[] hexStructureInfoProviderFactories;
	}
}
