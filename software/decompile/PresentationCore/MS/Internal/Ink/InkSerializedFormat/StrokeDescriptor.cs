using System;
using System.Collections.Generic;

namespace MS.Internal.Ink.InkSerializedFormat
{
	// Token: 0x02000370 RID: 880
	internal class StrokeDescriptor
	{
		// Token: 0x17000726 RID: 1830
		// (get) Token: 0x060024B4 RID: 9396 RVA: 0x0010418C File Offset: 0x0010278C
		// (set) Token: 0x060024B5 RID: 9397 RVA: 0x00104194 File Offset: 0x00102794
		public uint Size
		{
			get
			{
				return this._Size;
			}
			set
			{
				this._Size = value;
			}
		}

		// Token: 0x17000727 RID: 1831
		// (get) Token: 0x060024B6 RID: 9398 RVA: 0x0010419D File Offset: 0x0010279D
		public List<KnownTagCache.KnownTagIndex> Template
		{
			get
			{
				return this._strokeDescriptor;
			}
		}

		// Token: 0x060024B8 RID: 9400 RVA: 0x001041B8 File Offset: 0x001027B8
		public bool IsEqual(StrokeDescriptor strd)
		{
			if (this._strokeDescriptor.Count != strd.Template.Count)
			{
				return false;
			}
			for (int i = 0; i < this._strokeDescriptor.Count; i++)
			{
				if (this._strokeDescriptor[i] != strd.Template[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x04001785 RID: 6021
		private List<KnownTagCache.KnownTagIndex> _strokeDescriptor = new List<KnownTagCache.KnownTagIndex>();

		// Token: 0x04001786 RID: 6022
		private uint _Size;
	}
}
