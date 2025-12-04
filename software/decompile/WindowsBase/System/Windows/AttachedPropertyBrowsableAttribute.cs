using System;
using MS.Internal.WindowsBase;

namespace System.Windows
{
	// Token: 0x0200013B RID: 315
	public abstract class AttachedPropertyBrowsableAttribute : Attribute
	{
		// Token: 0x170001EC RID: 492
		// (get) Token: 0x06000B09 RID: 2825 RVA: 0x000312DA File Offset: 0x0002F8DA
		internal virtual bool UnionResults
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000B0A RID: 2826
		[FriendAccessAllowed]
		internal abstract bool IsBrowsable(DependencyObject d, DependencyProperty dp);
	}
}
