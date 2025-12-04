using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace System.Windows.Input
{
	// Token: 0x0200050B RID: 1291
	public class StylusButtonCollection : ReadOnlyCollection<StylusButton>
	{
		// Token: 0x06003487 RID: 13447 RVA: 0x001395F2 File Offset: 0x00137BF2
		internal StylusButtonCollection(StylusButton[] buttons) : base(new List<StylusButton>(buttons))
		{
		}

		// Token: 0x06003488 RID: 13448 RVA: 0x00139600 File Offset: 0x00137C00
		internal StylusButtonCollection(List<StylusButton> buttons) : base(buttons)
		{
		}

		// Token: 0x06003489 RID: 13449 RVA: 0x0013960C File Offset: 0x00137C0C
		public StylusButton GetStylusButtonByGuid(Guid guid)
		{
			for (int i = 0; i < base.Count; i++)
			{
				if (base[i].Guid == guid)
				{
					return base[i];
				}
			}
			return null;
		}
	}
}
