using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace System.Windows
{
	// Token: 0x020003F8 RID: 1016
	public interface IContentHost
	{
		// Token: 0x06002A7C RID: 10876
		IInputElement InputHitTest(Point point);

		// Token: 0x06002A7D RID: 10877
		ReadOnlyCollection<Rect> GetRectangles(ContentElement child);

		// Token: 0x17000835 RID: 2101
		// (get) Token: 0x06002A7E RID: 10878
		IEnumerator<IInputElement> HostedElements { get; }

		// Token: 0x06002A7F RID: 10879
		void OnChildDesiredSizeChanged(UIElement child);
	}
}
