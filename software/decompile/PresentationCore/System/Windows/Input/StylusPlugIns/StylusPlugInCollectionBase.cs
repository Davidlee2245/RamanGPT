using System;
using System.Windows.Input.StylusPointer;
using System.Windows.Input.StylusWisp;

namespace System.Windows.Input.StylusPlugIns
{
	// Token: 0x02000536 RID: 1334
	internal abstract class StylusPlugInCollectionBase
	{
		// Token: 0x0600364F RID: 13903 RVA: 0x00143668 File Offset: 0x00141C68
		internal static StylusPlugInCollectionBase Create(StylusPlugInCollection wrapper)
		{
			StylusPlugInCollectionBase stylusPlugInCollectionBase;
			if (StylusLogic.IsPointerStackEnabled)
			{
				stylusPlugInCollectionBase = new PointerStylusPlugInCollection();
			}
			else
			{
				stylusPlugInCollectionBase = new WispStylusPlugInCollection();
			}
			stylusPlugInCollectionBase.Wrapper = wrapper;
			return stylusPlugInCollectionBase;
		}

		// Token: 0x17000B29 RID: 2857
		// (get) Token: 0x06003650 RID: 13904 RVA: 0x00143692 File Offset: 0x00141C92
		// (set) Token: 0x06003651 RID: 13905 RVA: 0x0014369A File Offset: 0x00141C9A
		internal StylusPlugInCollection Wrapper { get; private set; }

		// Token: 0x17000B2A RID: 2858
		// (get) Token: 0x06003652 RID: 13906
		internal abstract bool IsActiveForInput { get; }

		// Token: 0x17000B2B RID: 2859
		// (get) Token: 0x06003653 RID: 13907
		internal abstract object SyncRoot { get; }

		// Token: 0x06003654 RID: 13908
		internal abstract void UpdateState(UIElement element);

		// Token: 0x06003655 RID: 13909
		internal abstract void Unhook();
	}
}
