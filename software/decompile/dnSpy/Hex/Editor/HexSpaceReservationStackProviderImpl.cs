using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Hex.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.Editor
{
	// Token: 0x0200044E RID: 1102
	[Export(typeof(HexSpaceReservationStackProvider))]
	internal sealed class HexSpaceReservationStackProviderImpl : HexSpaceReservationStackProvider
	{
		// Token: 0x06002527 RID: 9511 RVA: 0x0009C6CC File Offset: 0x0009A8CC
		[ImportingConstructor]
		private HexSpaceReservationStackProviderImpl([ImportMany] IEnumerable<Lazy<HexSpaceReservationManagerDefinition, IOrderable>> spaceReservationManagerDefinitions)
		{
			this.spaceReservationManagerNames = (from a in Orderer.Order<HexSpaceReservationManagerDefinition, IOrderable>(spaceReservationManagerDefinitions)
			select a.Metadata.Name).ToArray<string>();
		}

		// Token: 0x06002528 RID: 9512 RVA: 0x0009C70C File Offset: 0x0009A90C
		public override HexSpaceReservationStack Create(WpfHexView wpfHexView)
		{
			if (wpfHexView == null)
			{
				throw new ArgumentNullException("wpfHexView");
			}
			return wpfHexView.Properties.GetOrCreateSingletonProperty<HexSpaceReservationStackImpl>(typeof(HexSpaceReservationStackImpl), () => new HexSpaceReservationStackImpl(wpfHexView, this.spaceReservationManagerNames));
		}

		// Token: 0x04000E65 RID: 3685
		private readonly string[] spaceReservationManagerNames;
	}
}
