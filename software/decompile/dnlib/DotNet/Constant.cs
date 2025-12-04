using System;
using dnlib.DotNet.MD;

namespace dnlib.DotNet
{
	// Token: 0x02000063 RID: 99
	public abstract class Constant : IMDTokenProvider
	{
		// Token: 0x17000165 RID: 357
		// (get) Token: 0x0600047E RID: 1150 RVA: 0x0000BFDD File Offset: 0x0000A1DD
		public MDToken MDToken
		{
			get
			{
				return new MDToken(Table.Constant, this.rid);
			}
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x0600047F RID: 1151 RVA: 0x0000BFEC File Offset: 0x0000A1EC
		// (set) Token: 0x06000480 RID: 1152 RVA: 0x0000BFF4 File Offset: 0x0000A1F4
		public uint Rid
		{
			get
			{
				return this.rid;
			}
			set
			{
				this.rid = value;
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x06000481 RID: 1153 RVA: 0x0000BFFD File Offset: 0x0000A1FD
		// (set) Token: 0x06000482 RID: 1154 RVA: 0x0000C005 File Offset: 0x0000A205
		public ElementType Type
		{
			get
			{
				return this.type;
			}
			set
			{
				this.type = value;
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x06000483 RID: 1155 RVA: 0x0000C00E File Offset: 0x0000A20E
		// (set) Token: 0x06000484 RID: 1156 RVA: 0x0000C016 File Offset: 0x0000A216
		public object Value
		{
			get
			{
				return this.value;
			}
			set
			{
				this.value = value;
			}
		}

		// Token: 0x040001BC RID: 444
		protected uint rid;

		// Token: 0x040001BD RID: 445
		protected ElementType type;

		// Token: 0x040001BE RID: 446
		protected object value;
	}
}
