using System;
using System.Collections;
using System.Collections.Generic;
using dnlib.PE;

namespace dnlib.DotNet
{
	// Token: 0x0200015F RID: 351
	public sealed class VTable : IEnumerable<IMethod>, IEnumerable
	{
		// Token: 0x17000664 RID: 1636
		// (get) Token: 0x06001318 RID: 4888 RVA: 0x000320E0 File Offset: 0x000302E0
		// (set) Token: 0x06001319 RID: 4889 RVA: 0x000320E8 File Offset: 0x000302E8
		public RVA RVA
		{
			get
			{
				return this.rva;
			}
			set
			{
				this.rva = value;
			}
		}

		// Token: 0x17000665 RID: 1637
		// (get) Token: 0x0600131A RID: 4890 RVA: 0x000320F1 File Offset: 0x000302F1
		// (set) Token: 0x0600131B RID: 4891 RVA: 0x000320F9 File Offset: 0x000302F9
		public VTableFlags Flags
		{
			get
			{
				return this.flags;
			}
			set
			{
				this.flags = value;
			}
		}

		// Token: 0x17000666 RID: 1638
		// (get) Token: 0x0600131C RID: 4892 RVA: 0x00032102 File Offset: 0x00030302
		public bool Is32Bit
		{
			get
			{
				return (this.flags & VTableFlags.Bit32) > (VTableFlags)0;
			}
		}

		// Token: 0x17000667 RID: 1639
		// (get) Token: 0x0600131D RID: 4893 RVA: 0x0003210F File Offset: 0x0003030F
		public bool Is64Bit
		{
			get
			{
				return (this.flags & VTableFlags.Bit64) > (VTableFlags)0;
			}
		}

		// Token: 0x17000668 RID: 1640
		// (get) Token: 0x0600131E RID: 4894 RVA: 0x0003211C File Offset: 0x0003031C
		public IList<IMethod> Methods
		{
			get
			{
				return this.methods;
			}
		}

		// Token: 0x0600131F RID: 4895 RVA: 0x00032124 File Offset: 0x00030324
		public VTable()
		{
			this.methods = new List<IMethod>();
		}

		// Token: 0x06001320 RID: 4896 RVA: 0x00032137 File Offset: 0x00030337
		public VTable(VTableFlags flags)
		{
			this.flags = flags;
			this.methods = new List<IMethod>();
		}

		// Token: 0x06001321 RID: 4897 RVA: 0x00032151 File Offset: 0x00030351
		public VTable(RVA rva, VTableFlags flags, int numSlots)
		{
			this.rva = rva;
			this.flags = flags;
			this.methods = new List<IMethod>(numSlots);
		}

		// Token: 0x06001322 RID: 4898 RVA: 0x00032173 File Offset: 0x00030373
		public VTable(RVA rva, VTableFlags flags, IEnumerable<IMethod> methods)
		{
			this.rva = rva;
			this.flags = flags;
			this.methods = new List<IMethod>(methods);
		}

		// Token: 0x06001323 RID: 4899 RVA: 0x00032195 File Offset: 0x00030395
		public IEnumerator<IMethod> GetEnumerator()
		{
			return this.methods.GetEnumerator();
		}

		// Token: 0x06001324 RID: 4900 RVA: 0x000321A2 File Offset: 0x000303A2
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06001325 RID: 4901 RVA: 0x000321AC File Offset: 0x000303AC
		public override string ToString()
		{
			if (this.methods.Count == 0)
			{
				return string.Format("{0} {1:X8}", this.methods.Count, (uint)this.rva);
			}
			return string.Format("{0} {1:X8} {2}", this.methods.Count, (uint)this.rva, this.methods[0]);
		}

		// Token: 0x040005C1 RID: 1473
		private RVA rva;

		// Token: 0x040005C2 RID: 1474
		private VTableFlags flags;

		// Token: 0x040005C3 RID: 1475
		private readonly IList<IMethod> methods;
	}
}
