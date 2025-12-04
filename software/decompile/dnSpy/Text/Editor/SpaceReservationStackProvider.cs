using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000151 RID: 337
	[Export(typeof(ISpaceReservationStackProvider))]
	internal sealed class SpaceReservationStackProvider : ISpaceReservationStackProvider
	{
		// Token: 0x06000AFB RID: 2811 RVA: 0x00033000 File Offset: 0x00031200
		[ImportingConstructor]
		private SpaceReservationStackProvider([ImportMany] IEnumerable<Lazy<SpaceReservationManagerDefinition, IOrderable>> spaceReservationManagerDefinitions)
		{
			this.spaceReservationManagerNames = (from a in Orderer.Order<SpaceReservationManagerDefinition, IOrderable>(spaceReservationManagerDefinitions)
			select a.Metadata.Name).ToArray<string>();
		}

		// Token: 0x06000AFC RID: 2812 RVA: 0x00033040 File Offset: 0x00031240
		public ISpaceReservationStack Create(IWpfTextView wpfTextView)
		{
			if (wpfTextView == null)
			{
				throw new ArgumentNullException("wpfTextView");
			}
			return wpfTextView.Properties.GetOrCreateSingletonProperty<SpaceReservationStack>(typeof(SpaceReservationStack), () => new SpaceReservationStack(wpfTextView, this.spaceReservationManagerNames));
		}

		// Token: 0x040003BC RID: 956
		private readonly string[] spaceReservationManagerNames;
	}
}
