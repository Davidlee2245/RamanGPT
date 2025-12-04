using System;
using dnlib.IO;

namespace dnlib.DotNet.Writer
{
	// Token: 0x020001A3 RID: 419
	public sealed class PdbHeap : HeapBase
	{
		// Token: 0x1700073B RID: 1851
		// (get) Token: 0x060016F5 RID: 5877 RVA: 0x00045387 File Offset: 0x00043587
		public override string Name
		{
			get
			{
				return "#Pdb";
			}
		}

		// Token: 0x1700073C RID: 1852
		// (get) Token: 0x060016F6 RID: 5878 RVA: 0x0004538E File Offset: 0x0004358E
		public byte[] PdbId
		{
			get
			{
				return this.pdbId;
			}
		}

		// Token: 0x1700073D RID: 1853
		// (get) Token: 0x060016F7 RID: 5879 RVA: 0x00045396 File Offset: 0x00043596
		// (set) Token: 0x060016F8 RID: 5880 RVA: 0x0004539E File Offset: 0x0004359E
		public uint EntryPoint
		{
			get
			{
				return this.entryPoint;
			}
			set
			{
				this.entryPoint = value;
			}
		}

		// Token: 0x1700073E RID: 1854
		// (get) Token: 0x060016F9 RID: 5881 RVA: 0x000453A7 File Offset: 0x000435A7
		public FileOffset PdbIdOffset
		{
			get
			{
				return base.FileOffset;
			}
		}

		// Token: 0x1700073F RID: 1855
		// (get) Token: 0x060016FA RID: 5882 RVA: 0x000453AF File Offset: 0x000435AF
		// (set) Token: 0x060016FB RID: 5883 RVA: 0x000453CC File Offset: 0x000435CC
		public ulong ReferencedTypeSystemTables
		{
			get
			{
				if (!this.referencedTypeSystemTablesInitd)
				{
					throw new InvalidOperationException("ReferencedTypeSystemTables hasn't been initialized yet");
				}
				return this.referencedTypeSystemTables;
			}
			set
			{
				if (this.isReadOnly)
				{
					throw new InvalidOperationException("Size has already been calculated, can't write a new value");
				}
				this.referencedTypeSystemTables = value;
				this.referencedTypeSystemTablesInitd = true;
				this.typeSystemTablesCount = 0;
				for (ulong num = value; num != 0UL; num >>= 1)
				{
					if (((int)num & 1) != 0)
					{
						this.typeSystemTablesCount++;
					}
				}
			}
		}

		// Token: 0x17000740 RID: 1856
		// (get) Token: 0x060016FC RID: 5884 RVA: 0x00045420 File Offset: 0x00043620
		public uint[] TypeSystemTableRows
		{
			get
			{
				return this.typeSystemTableRows;
			}
		}

		// Token: 0x060016FD RID: 5885 RVA: 0x00045428 File Offset: 0x00043628
		public PdbHeap()
		{
			this.pdbId = new byte[20];
			this.typeSystemTableRows = new uint[64];
		}

		// Token: 0x060016FE RID: 5886 RVA: 0x0004544A File Offset: 0x0004364A
		public override uint GetRawLength()
		{
			if (!this.referencedTypeSystemTablesInitd)
			{
				throw new InvalidOperationException("ReferencedTypeSystemTables hasn't been initialized yet");
			}
			return (uint)(this.pdbId.Length + 4 + 8 + 4 * this.typeSystemTablesCount);
		}

		// Token: 0x060016FF RID: 5887 RVA: 0x00045474 File Offset: 0x00043674
		protected override void WriteToImpl(DataWriter writer)
		{
			if (!this.referencedTypeSystemTablesInitd)
			{
				throw new InvalidOperationException("ReferencedTypeSystemTables hasn't been initialized yet");
			}
			writer.WriteBytes(this.pdbId);
			writer.WriteUInt32(this.entryPoint);
			writer.WriteUInt64(this.referencedTypeSystemTables);
			ulong num = this.referencedTypeSystemTables;
			int i = 0;
			while (i < this.typeSystemTableRows.Length)
			{
				if (((int)num & 1) != 0)
				{
					writer.WriteUInt32(this.typeSystemTableRows[i]);
				}
				i++;
				num >>= 1;
			}
		}

		// Token: 0x04000798 RID: 1944
		private readonly byte[] pdbId;

		// Token: 0x04000799 RID: 1945
		private uint entryPoint;

		// Token: 0x0400079A RID: 1946
		private ulong referencedTypeSystemTables;

		// Token: 0x0400079B RID: 1947
		private bool referencedTypeSystemTablesInitd;

		// Token: 0x0400079C RID: 1948
		private int typeSystemTablesCount;

		// Token: 0x0400079D RID: 1949
		private readonly uint[] typeSystemTableRows;
	}
}
