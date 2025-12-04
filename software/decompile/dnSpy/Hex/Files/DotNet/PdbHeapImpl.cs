using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DotNet;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003E0 RID: 992
	internal sealed class PdbHeapImpl : PdbHeap, IDotNetHeap
	{
		// Token: 0x17000A3E RID: 2622
		// (get) Token: 0x060021CD RID: 8653 RVA: 0x00088EA0 File Offset: 0x000870A0
		public override DotNetMetadataHeaders Metadata
		{
			get
			{
				return this.metadata;
			}
		}

		// Token: 0x17000A3F RID: 2623
		// (get) Token: 0x060021CE RID: 8654 RVA: 0x00088EA8 File Offset: 0x000870A8
		public override PdbStreamHeaderData Header
		{
			get
			{
				if (!this.initialized)
				{
					this.Initialize();
				}
				return this.pdbStreamHeaderData;
			}
		}

		// Token: 0x17000A40 RID: 2624
		// (get) Token: 0x060021CF RID: 8655 RVA: 0x00088EBE File Offset: 0x000870BE
		public override ReadOnlyCollection<byte> PdbId
		{
			get
			{
				if (!this.initialized)
				{
					this.Initialize();
				}
				return this.pdbId;
			}
		}

		// Token: 0x17000A41 RID: 2625
		// (get) Token: 0x060021D0 RID: 8656 RVA: 0x00088ED4 File Offset: 0x000870D4
		public override MDToken EntryPoint
		{
			get
			{
				if (!this.initialized)
				{
					this.Initialize();
				}
				return this.entryPoint;
			}
		}

		// Token: 0x17000A42 RID: 2626
		// (get) Token: 0x060021D1 RID: 8657 RVA: 0x00088EEA File Offset: 0x000870EA
		public override ulong ReferencedTypeSystemTables
		{
			get
			{
				if (!this.initialized)
				{
					this.Initialize();
				}
				return this.referencedTypeSystemTables;
			}
		}

		// Token: 0x17000A43 RID: 2627
		// (get) Token: 0x060021D2 RID: 8658 RVA: 0x00088F00 File Offset: 0x00087100
		public override ReadOnlyCollection<uint> TypeSystemTableRows
		{
			get
			{
				if (!this.initialized)
				{
					this.Initialize();
				}
				return this.typeSystemTableRowsReadOnly;
			}
		}

		// Token: 0x17000A44 RID: 2628
		// (get) Token: 0x060021D3 RID: 8659 RVA: 0x00088F16 File Offset: 0x00087116
		internal static int MinimumSize
		{
			get
			{
				return 32;
			}
		}

		// Token: 0x060021D4 RID: 8660 RVA: 0x00088F1A File Offset: 0x0008711A
		public PdbHeapImpl(HexBufferSpan span) : base(span)
		{
		}

		// Token: 0x060021D5 RID: 8661 RVA: 0x00088F24 File Offset: 0x00087124
		private void Initialize()
		{
			if (this.initialized)
			{
				return;
			}
			this.initialized = true;
			HexBuffer buffer = base.Span.Buffer;
			HexPosition pos = base.Span.Span.Start;
			this.pdbId = new ReadOnlyCollection<byte>(buffer.ReadBytes(pos, 20L));
			this.entryPoint = new MDToken(buffer.ReadUInt32(pos + 20));
			this.referencedTypeSystemTables = buffer.ReadUInt64(pos + 24);
			pos += 32;
			List<uint> typeSystemTableRows = new List<uint>();
			HexPosition end = base.Span.Span.End;
			ulong valid = this.referencedTypeSystemTables;
			for (int i = 0; i < 64; i++)
			{
				if ((valid & 1UL) != 0UL && base.Span.Span.Contains(pos + 3))
				{
					typeSystemTableRows.Add(buffer.ReadUInt32(pos));
					pos += 4;
				}
				valid >>= 1;
			}
			HexSpan headerSpan = HexSpan.FromBounds(base.Span.Span.Start, pos);
			this.typeSystemTableRowsReadOnly = new ReadOnlyCollection<uint>(typeSystemTableRows.ToArray());
			this.pdbStreamHeaderData = new PdbStreamHeaderDataImpl(new HexBufferSpan(buffer, headerSpan), this.typeSystemTableRowsReadOnly.Count);
		}

		// Token: 0x060021D6 RID: 8662 RVA: 0x00089094 File Offset: 0x00087294
		public override ComplexData GetStructure(HexPosition position)
		{
			if (!base.Span.Span.Contains(position))
			{
				return null;
			}
			if (this.Header.Span.Span.Contains(position))
			{
				return this.Header;
			}
			return null;
		}

		// Token: 0x060021D7 RID: 8663 RVA: 0x000890E2 File Offset: 0x000872E2
		void IDotNetHeap.SetMetadata(DotNetMetadataHeaders metadata)
		{
			this.metadata = metadata;
		}

		// Token: 0x04000D0F RID: 3343
		private DotNetMetadataHeaders metadata;

		// Token: 0x04000D10 RID: 3344
		private bool initialized;

		// Token: 0x04000D11 RID: 3345
		private PdbStreamHeaderData pdbStreamHeaderData;

		// Token: 0x04000D12 RID: 3346
		private ReadOnlyCollection<byte> pdbId;

		// Token: 0x04000D13 RID: 3347
		private MDToken entryPoint;

		// Token: 0x04000D14 RID: 3348
		private ulong referencedTypeSystemTables;

		// Token: 0x04000D15 RID: 3349
		private ReadOnlyCollection<uint> typeSystemTableRowsReadOnly;
	}
}
