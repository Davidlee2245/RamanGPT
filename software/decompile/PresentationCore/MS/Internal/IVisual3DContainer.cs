using System;
using System.Windows;
using System.Windows.Media.Media3D;

namespace MS.Internal
{
	// Token: 0x020000E9 RID: 233
	internal interface IVisual3DContainer
	{
		// Token: 0x0600097A RID: 2426
		void AddChild(Visual3D child);

		// Token: 0x0600097B RID: 2427
		void RemoveChild(Visual3D child);

		// Token: 0x0600097C RID: 2428
		int GetChildrenCount();

		// Token: 0x0600097D RID: 2429
		Visual3D GetChild(int index);

		// Token: 0x0600097E RID: 2430
		void VerifyAPIReadOnly();

		// Token: 0x0600097F RID: 2431
		void VerifyAPIReadOnly(DependencyObject other);

		// Token: 0x06000980 RID: 2432
		void VerifyAPIReadWrite();

		// Token: 0x06000981 RID: 2433
		void VerifyAPIReadWrite(DependencyObject other);
	}
}
