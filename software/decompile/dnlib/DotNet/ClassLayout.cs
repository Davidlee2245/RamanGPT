using System;
using dnlib.DotNet.MD;

namespace dnlib.DotNet
{
	// Token: 0x02000060 RID: 96
	public abstract class ClassLayout : IMDTokenProvider
	{
		// Token: 0x17000160 RID: 352
		// (get) Token: 0x06000472 RID: 1138 RVA: 0x0000BF1F File Offset: 0x0000A11F
		public MDToken MDToken
		{
			get
			{
				return new MDToken(Table.ClassLayout, this.rid);
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x06000473 RID: 1139 RVA: 0x0000BF2E File Offset: 0x0000A12E
		// (set) Token: 0x06000474 RID: 1140 RVA: 0x0000BF36 File Offset: 0x0000A136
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

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x06000475 RID: 1141 RVA: 0x0000BF3F File Offset: 0x0000A13F
		// (set) Token: 0x06000476 RID: 1142 RVA: 0x0000BF47 File Offset: 0x0000A147
		public ushort PackingSize
		{
			get
			{
				return this.packingSize;
			}
			set
			{
				this.packingSize = value;
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x06000477 RID: 1143 RVA: 0x0000BF50 File Offset: 0x0000A150
		// (set) Token: 0x06000478 RID: 1144 RVA: 0x0000BF58 File Offset: 0x0000A158
		public uint ClassSize
		{
			get
			{
				return this.classSize;
			}
			set
			{
				this.classSize = value;
			}
		}

		// Token: 0x040001B8 RID: 440
		protected uint rid;

		// Token: 0x040001B9 RID: 441
		protected ushort packingSize;

		// Token: 0x040001BA RID: 442
		protected uint classSize;
	}
}
