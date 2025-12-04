using System;
using System.Windows.Input.StylusPlugIns;

namespace System.Windows.Input.StylusPointer
{
	// Token: 0x02000544 RID: 1348
	internal class PointerStylusPlugInCollection : StylusPlugInCollectionBase
	{
		// Token: 0x17000B52 RID: 2898
		// (get) Token: 0x060036DC RID: 14044 RVA: 0x0014649B File Offset: 0x00144A9B
		internal override bool IsActiveForInput
		{
			get
			{
				return this._manager != null;
			}
		}

		// Token: 0x17000B53 RID: 2899
		// (get) Token: 0x060036DD RID: 14045 RVA: 0x000884F9 File Offset: 0x00086AF9
		internal override object SyncRoot
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060036DE RID: 14046 RVA: 0x001464A8 File Offset: 0x00144AA8
		internal override void UpdateState(UIElement element)
		{
			bool flag = true;
			if (element.IsVisible && element.IsEnabled && element.IsHitTestVisible)
			{
				PresentationSource presentationSource = PresentationSource.CriticalFromVisual(element);
				if (presentationSource != null)
				{
					flag = false;
					if (this._manager == null)
					{
						this._manager = StylusLogic.GetCurrentStylusLogicAs<PointerLogic>().PlugInManagers[presentationSource];
						if (this._manager != null)
						{
							this._manager.AddStylusPlugInCollection(base.Wrapper);
							foreach (StylusPlugIn stylusPlugIn in base.Wrapper)
							{
								stylusPlugIn.InvalidateIsActiveForInput();
							}
							base.Wrapper.OnLayoutUpdated(base.Wrapper, EventArgs.Empty);
						}
					}
				}
			}
			if (flag)
			{
				this.Unhook();
			}
		}

		// Token: 0x060036DF RID: 14047 RVA: 0x00146578 File Offset: 0x00144B78
		internal override void Unhook()
		{
			if (this._manager != null)
			{
				this._manager.RemoveStylusPlugInCollection(base.Wrapper);
				this._manager = null;
				foreach (StylusPlugIn stylusPlugIn in base.Wrapper)
				{
					stylusPlugIn.InvalidateIsActiveForInput();
				}
			}
		}

		// Token: 0x040023D8 RID: 9176
		private PointerStylusPlugInManager _manager;
	}
}
