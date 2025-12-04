using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Intellisense;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Hex.Intellisense
{
	// Token: 0x02000364 RID: 868
	[Export(typeof(WpfHexViewCreationListener))]
	[TextViewRole("hex-Editable")]
	[TextViewRole("hex-CanHaveIntellisenseControllers")]
	internal sealed class HexIntellisenseControllerService : WpfHexViewCreationListener
	{
		// Token: 0x06001DFE RID: 7678 RVA: 0x000753D1 File Offset: 0x000735D1
		[ImportingConstructor]
		private HexIntellisenseControllerService([ImportMany] IEnumerable<Lazy<HexIntellisenseControllerProvider>> intellisenseControllerProviders)
		{
			this.intellisenseControllerProviders = intellisenseControllerProviders.ToArray<Lazy<HexIntellisenseControllerProvider>>();
		}

		// Token: 0x06001DFF RID: 7679 RVA: 0x000753E5 File Offset: 0x000735E5
		public override void HexViewCreated(WpfHexView hexView)
		{
			new HexIntellisenseControllerService.HexViewState(hexView, this.intellisenseControllerProviders);
		}

		// Token: 0x04000AE9 RID: 2793
		private readonly Lazy<HexIntellisenseControllerProvider>[] intellisenseControllerProviders;

		// Token: 0x02000A33 RID: 2611
		private sealed class HexViewState
		{
			// Token: 0x06004245 RID: 16965 RVA: 0x000F8350 File Offset: 0x000F6550
			public HexViewState(WpfHexView hexView, Lazy<HexIntellisenseControllerProvider>[] intellisenseControllerProviders)
			{
				this.hexView = hexView;
				List<HexIntellisenseController> list = new List<HexIntellisenseController>(intellisenseControllerProviders.Length);
				for (int i = 0; i < intellisenseControllerProviders.Length; i++)
				{
					HexIntellisenseController controller = intellisenseControllerProviders[i].Value.TryCreateIntellisenseController(hexView);
					if (controller != null)
					{
						list.Add(controller);
					}
				}
				this.intellisenseControllers = list.ToArray();
				if (this.intellisenseControllers.Length != 0)
				{
					hexView.Closed += this.HexView_Closed;
				}
			}

			// Token: 0x06004246 RID: 16966 RVA: 0x000F83C4 File Offset: 0x000F65C4
			private void HexView_Closed(object sender, EventArgs e)
			{
				this.hexView.Closed -= this.HexView_Closed;
				HexIntellisenseController[] array = this.intellisenseControllers;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].Detach(this.hexView);
				}
			}

			// Token: 0x04001CA8 RID: 7336
			private readonly WpfHexView hexView;

			// Token: 0x04001CA9 RID: 7337
			private readonly HexIntellisenseController[] intellisenseControllers;
		}
	}
}
