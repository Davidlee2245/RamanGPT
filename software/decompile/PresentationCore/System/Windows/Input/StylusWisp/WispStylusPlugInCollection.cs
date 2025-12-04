using System;
using System.Windows.Input.StylusPlugIns;

namespace System.Windows.Input.StylusWisp
{
	// Token: 0x02000535 RID: 1333
	internal class WispStylusPlugInCollection : StylusPlugInCollectionBase
	{
		// Token: 0x17000B26 RID: 2854
		// (get) Token: 0x06003649 RID: 13897 RVA: 0x00143468 File Offset: 0x00141A68
		internal override bool IsActiveForInput
		{
			get
			{
				return this._penContexts != null;
			}
		}

		// Token: 0x17000B27 RID: 2855
		// (get) Token: 0x0600364A RID: 13898 RVA: 0x00143473 File Offset: 0x00141A73
		internal override object SyncRoot
		{
			get
			{
				if (this._penContexts == null)
				{
					return null;
				}
				return this._penContexts.SyncRoot;
			}
		}

		// Token: 0x17000B28 RID: 2856
		// (get) Token: 0x0600364B RID: 13899 RVA: 0x0014348A File Offset: 0x00141A8A
		internal PenContexts PenContexts
		{
			get
			{
				return this._penContexts;
			}
		}

		// Token: 0x0600364C RID: 13900 RVA: 0x00143494 File Offset: 0x00141A94
		internal override void UpdateState(UIElement element)
		{
			bool flag = true;
			using (element.Dispatcher.DisableProcessing())
			{
				if (element.IsVisible && element.IsEnabled && element.IsHitTestVisible)
				{
					PresentationSource presentationSource = PresentationSource.CriticalFromVisual(element);
					if (presentationSource != null)
					{
						flag = false;
						if (this._penContexts == null)
						{
							InputManager inputManager = (InputManager)element.Dispatcher.InputManager;
							PenContexts penContextsFromHwnd = StylusLogic.GetCurrentStylusLogicAs<WispLogic>().GetPenContextsFromHwnd(presentationSource);
							if (penContextsFromHwnd != null)
							{
								this._penContexts = penContextsFromHwnd;
								object syncRoot = penContextsFromHwnd.SyncRoot;
								lock (syncRoot)
								{
									penContextsFromHwnd.AddStylusPlugInCollection(base.Wrapper);
									foreach (StylusPlugIn stylusPlugIn in base.Wrapper)
									{
										stylusPlugIn.InvalidateIsActiveForInput();
									}
									base.Wrapper.OnLayoutUpdated(base.Wrapper, EventArgs.Empty);
								}
							}
						}
					}
				}
				if (flag)
				{
					this.Unhook();
				}
			}
		}

		// Token: 0x0600364D RID: 13901 RVA: 0x001435C8 File Offset: 0x00141BC8
		internal override void Unhook()
		{
			if (this._penContexts != null)
			{
				object syncRoot = this._penContexts.SyncRoot;
				lock (syncRoot)
				{
					this._penContexts.RemoveStylusPlugInCollection(base.Wrapper);
					this._penContexts = null;
					foreach (StylusPlugIn stylusPlugIn in base.Wrapper)
					{
						stylusPlugIn.InvalidateIsActiveForInput();
					}
				}
			}
		}

		// Token: 0x04002367 RID: 9063
		private PenContexts _penContexts;
	}
}
