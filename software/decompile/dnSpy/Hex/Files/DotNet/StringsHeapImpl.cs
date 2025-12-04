using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DotNet;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003E3 RID: 995
	internal sealed class StringsHeapImpl : StringsHeap, IDotNetHeap
	{
		// Token: 0x17000A4E RID: 2638
		// (get) Token: 0x060021E3 RID: 8675 RVA: 0x00089245 File Offset: 0x00087445
		public override DotNetMetadataHeaders Metadata
		{
			get
			{
				return this.metadata;
			}
		}

		// Token: 0x060021E4 RID: 8676 RVA: 0x0008924D File Offset: 0x0008744D
		public StringsHeapImpl(HexBufferSpan span) : base(span)
		{
		}

		// Token: 0x060021E5 RID: 8677 RVA: 0x00089258 File Offset: 0x00087458
		public override ComplexData GetStructure(HexPosition position)
		{
			StringsHeapImpl.StringInfo? info = this.GetStringInfo(position);
			if (info != null)
			{
				return new StringsHeapRecordData(base.Span.Buffer, info.Value.String.StringSpan, info.Value.String.HasTerminator, this, info.Value.Tokens);
			}
			return null;
		}

		// Token: 0x060021E6 RID: 8678 RVA: 0x000892CC File Offset: 0x000874CC
		private StringsHeapImpl.StringInfo? GetStringInfo(HexPosition position)
		{
			if (!base.Span.Contains(position))
			{
				return null;
			}
			int index = this.GetIndex(position);
			if (index < 0)
			{
				return null;
			}
			HexPosition pos = this.knownStringInfos[index].Span.Start;
			HexPosition end = HexPosition.Min(base.Span.Span.End, pos + 4096);
			while (pos < end)
			{
				if (pos > position)
				{
					return null;
				}
				StringsHeapImpl.StringZ stringSpan = this.GetStringSpan(pos, end);
				if (stringSpan.FullSpan.Contains(position))
				{
					index = this.GetIndex(stringSpan.FullSpan.Start);
					uint[] tokens = (index >= 0 && this.knownStringInfos[index].Span.Start == stringSpan.FullSpan.Start) ? this.knownStringInfos[index].Tokens : Array.Empty<uint>();
					return new StringsHeapImpl.StringInfo?(new StringsHeapImpl.StringInfo(stringSpan, tokens));
				}
				pos = stringSpan.FullSpan.End;
			}
			return null;
		}

		// Token: 0x060021E7 RID: 8679 RVA: 0x00089428 File Offset: 0x00087628
		private StringsHeapImpl.StringZ GetStringSpan(HexPosition position, HexPosition end)
		{
			HexPosition pos = position;
			HexBuffer buffer = base.Span.Buffer;
			while (pos < end)
			{
				if (buffer.ReadByte(pos) == 0)
				{
					return new StringsHeapImpl.StringZ(HexSpan.FromBounds(position, pos), 1);
				}
				pos = ++pos;
			}
			return new StringsHeapImpl.StringZ(HexSpan.FromBounds(position, pos), 0);
		}

		// Token: 0x060021E8 RID: 8680 RVA: 0x0008947C File Offset: 0x0008767C
		private void Initialize()
		{
			if (this.knownStringInfos != null)
			{
				return;
			}
			if (this.metadata == null)
			{
				return;
			}
			this.knownStringInfos = this.CreateKnownStringInfos(this.metadata.TablesStream);
		}

		// Token: 0x060021E9 RID: 8681 RVA: 0x000894A8 File Offset: 0x000876A8
		private StringsHeapImpl.KnownStringInfo[] CreateKnownStringInfos(TablesHeap tables)
		{
			if (tables == null)
			{
				return Array.Empty<StringsHeapImpl.KnownStringInfo>();
			}
			Dictionary<uint, List<uint>> dict = new Dictionary<uint, List<uint>>();
			dict[0U] = new List<uint>();
			foreach (StringsHeapImpl.TableInitInfo info in StringsHeapImpl.tableInitInfos)
			{
				if (info.Column2 >= 0)
				{
					this.Add(dict, tables.MDTables[(int)info.Table], (int)info.Column1, (int)info.Column2);
				}
				else
				{
					this.Add(dict, tables.MDTables[(int)info.Table], (int)info.Column1);
				}
			}
			List<ValueTuple<uint, uint[]>> list = new List<ValueTuple<uint, uint[]>>(dict.Count);
			foreach (KeyValuePair<uint, List<uint>> kv in dict)
			{
				list.Add(new ValueTuple<uint, uint[]>(kv.Key, kv.Value.ToArray()));
			}
			list.Sort(([TupleElementNames(new string[]
			{
				"pos",
				"tokens"
			})] ValueTuple<uint, uint[]> a, [TupleElementNames(new string[]
			{
				"pos",
				"tokens"
			})] ValueTuple<uint, uint[]> b) => a.Item1.CompareTo(b.Item1));
			StringsHeapImpl.KnownStringInfo[] infos = new StringsHeapImpl.KnownStringInfo[list.Count];
			HexPosition start = base.Span.Span.Start;
			HexPosition end = base.Span.Span.End;
			int i;
			for (i = 0; i < infos.Length; i++)
			{
				ValueTuple<uint, uint[]> kv2 = list[i];
				HexPosition pos = start + kv2.Item1;
				if (pos >= end)
				{
					break;
				}
				HexSpan span = HexSpan.FromBounds(pos, (i + 1 < list.Count) ? (start + list[i + 1].Item1) : end);
				infos[i] = new StringsHeapImpl.KnownStringInfo(span, kv2.Item2);
			}
			if (i != infos.Length)
			{
				Array.Resize<StringsHeapImpl.KnownStringInfo>(ref infos, i);
			}
			return infos;
		}

		// Token: 0x060021EA RID: 8682 RVA: 0x000896A8 File Offset: 0x000878A8
		private void Add(Dictionary<uint, List<uint>> dict, MDTable mdTable, int column1)
		{
			HexBuffer buffer = base.Span.Buffer;
			HexPosition recPos = mdTable.Span.Start;
			uint rows = mdTable.Rows;
			ColumnInfo colInfo = mdTable.Columns[column1];
			uint recSize = mdTable.RowSize;
			bool bigStrings = colInfo.Size == 4;
			uint tokenBase = new MDToken(mdTable.Table, 0).Raw;
			uint rid = 1U;
			while (rid <= rows)
			{
				uint offs = bigStrings ? buffer.ReadUInt32(recPos + colInfo.Offset) : ((uint)buffer.ReadUInt16(recPos + colInfo.Offset));
				if (offs != 0U)
				{
					List<uint> list;
					if (!dict.TryGetValue(offs, out list))
					{
						list = (dict[offs] = new List<uint>());
					}
					list.Add(tokenBase + rid);
				}
				rid += 1U;
				recPos += recSize;
			}
		}

		// Token: 0x060021EB RID: 8683 RVA: 0x00089794 File Offset: 0x00087994
		private void Add(Dictionary<uint, List<uint>> dict, MDTable mdTable, int column1, int column2)
		{
			HexBuffer buffer = base.Span.Buffer;
			HexPosition recPos = mdTable.Span.Start;
			uint rows = mdTable.Rows;
			ColumnInfo colInfo = mdTable.Columns[column1];
			ColumnInfo colInfo2 = mdTable.Columns[column2];
			uint recSize = mdTable.RowSize;
			bool bigStrings = colInfo.Size == 4;
			uint tokenBase = new MDToken(mdTable.Table, 0).Raw;
			uint rid = 1U;
			while (rid <= rows)
			{
				uint offs;
				uint offs2;
				if (bigStrings)
				{
					offs = buffer.ReadUInt32(recPos + colInfo.Offset);
					offs2 = buffer.ReadUInt32(recPos + colInfo2.Offset);
				}
				else
				{
					offs = (uint)buffer.ReadUInt16(recPos + colInfo.Offset);
					offs2 = (uint)buffer.ReadUInt16(recPos + colInfo2.Offset);
				}
				if (offs != 0U)
				{
					List<uint> list;
					if (!dict.TryGetValue(offs, out list))
					{
						list = (dict[offs] = new List<uint>());
					}
					list.Add(tokenBase + rid);
				}
				if (offs2 != 0U && offs != offs2)
				{
					List<uint> list;
					if (!dict.TryGetValue(offs2, out list))
					{
						list = (dict[offs2] = new List<uint>());
					}
					list.Add(tokenBase + rid);
				}
				rid += 1U;
				recPos += recSize;
			}
		}

		// Token: 0x060021EC RID: 8684 RVA: 0x000898FC File Offset: 0x00087AFC
		private int GetIndex(HexPosition position)
		{
			StringsHeapImpl.KnownStringInfo[] array = this.knownStringInfos;
			if (array == null)
			{
				this.Initialize();
				array = this.knownStringInfos;
				if (array == null)
				{
					return -1;
				}
			}
			int lo = 0;
			int hi = array.Length - 1;
			while (lo <= hi)
			{
				int index = (lo + hi) / 2;
				StringsHeapImpl.KnownStringInfo info = array[index];
				if (position < info.Span.Start)
				{
					hi = index - 1;
				}
				else
				{
					if (!(position >= info.Span.End))
					{
						return index;
					}
					lo = index + 1;
				}
			}
			return -1;
		}

		// Token: 0x060021ED RID: 8685 RVA: 0x00089981 File Offset: 0x00087B81
		void IDotNetHeap.SetMetadata(DotNetMetadataHeaders metadata)
		{
			this.metadata = metadata;
		}

		// Token: 0x04000D1F RID: 3359
		private DotNetMetadataHeaders metadata;

		// Token: 0x04000D20 RID: 3360
		private StringsHeapImpl.KnownStringInfo[] knownStringInfos;

		// Token: 0x04000D21 RID: 3361
		private static readonly StringsHeapImpl.TableInitInfo[] tableInitInfos = new StringsHeapImpl.TableInitInfo[]
		{
			new StringsHeapImpl.TableInitInfo(Table.Module, 1),
			new StringsHeapImpl.TableInitInfo(Table.TypeRef, 1, 2),
			new StringsHeapImpl.TableInitInfo(Table.TypeDef, 1, 2),
			new StringsHeapImpl.TableInitInfo(Table.Field, 1),
			new StringsHeapImpl.TableInitInfo(Table.Method, 3),
			new StringsHeapImpl.TableInitInfo(Table.Param, 2),
			new StringsHeapImpl.TableInitInfo(Table.MemberRef, 1),
			new StringsHeapImpl.TableInitInfo(Table.Event, 1),
			new StringsHeapImpl.TableInitInfo(Table.Property, 1),
			new StringsHeapImpl.TableInitInfo(Table.ModuleRef, 0),
			new StringsHeapImpl.TableInitInfo(Table.ImplMap, 2),
			new StringsHeapImpl.TableInitInfo(Table.Assembly, 7, 8),
			new StringsHeapImpl.TableInitInfo(Table.AssemblyRef, 6, 7),
			new StringsHeapImpl.TableInitInfo(Table.File, 1),
			new StringsHeapImpl.TableInitInfo(Table.ExportedType, 2, 3),
			new StringsHeapImpl.TableInitInfo(Table.ManifestResource, 2),
			new StringsHeapImpl.TableInitInfo(Table.GenericParam, 3),
			new StringsHeapImpl.TableInitInfo(Table.LocalVariable, 2),
			new StringsHeapImpl.TableInitInfo(Table.LocalConstant, 0)
		};

		// Token: 0x02000A6E RID: 2670
		private readonly struct KnownStringInfo
		{
			// Token: 0x1700119F RID: 4511
			// (get) Token: 0x0600433B RID: 17211 RVA: 0x000FA887 File Offset: 0x000F8A87
			public HexSpan Span { get; }

			// Token: 0x170011A0 RID: 4512
			// (get) Token: 0x0600433C RID: 17212 RVA: 0x000FA88F File Offset: 0x000F8A8F
			public uint[] Tokens { get; }

			// Token: 0x0600433D RID: 17213 RVA: 0x000FA897 File Offset: 0x000F8A97
			public KnownStringInfo(HexSpan span, uint[] tokens)
			{
				this.Span = span;
				if (tokens == null)
				{
					throw new ArgumentNullException("tokens");
				}
				this.Tokens = tokens;
			}
		}

		// Token: 0x02000A6F RID: 2671
		private readonly struct StringInfo
		{
			// Token: 0x170011A1 RID: 4513
			// (get) Token: 0x0600433E RID: 17214 RVA: 0x000FA8B6 File Offset: 0x000F8AB6
			public StringsHeapImpl.StringZ String { get; }

			// Token: 0x170011A2 RID: 4514
			// (get) Token: 0x0600433F RID: 17215 RVA: 0x000FA8BE File Offset: 0x000F8ABE
			public uint[] Tokens { get; }

			// Token: 0x06004340 RID: 17216 RVA: 0x000FA8C6 File Offset: 0x000F8AC6
			public StringInfo(StringsHeapImpl.StringZ span, uint[] tokens)
			{
				this.String = span;
				if (tokens == null)
				{
					throw new ArgumentNullException("tokens");
				}
				this.Tokens = tokens;
			}
		}

		// Token: 0x02000A70 RID: 2672
		private readonly struct StringZ
		{
			// Token: 0x170011A3 RID: 4515
			// (get) Token: 0x06004341 RID: 17217 RVA: 0x000FA8E8 File Offset: 0x000F8AE8
			public bool HasTerminator
			{
				get
				{
					return this.StringSpan.End < this.FullSpan.End;
				}
			}

			// Token: 0x170011A4 RID: 4516
			// (get) Token: 0x06004342 RID: 17218 RVA: 0x000FA916 File Offset: 0x000F8B16
			public HexSpan StringSpan { get; }

			// Token: 0x170011A5 RID: 4517
			// (get) Token: 0x06004343 RID: 17219 RVA: 0x000FA91E File Offset: 0x000F8B1E
			public HexSpan FullSpan { get; }

			// Token: 0x06004344 RID: 17220 RVA: 0x000FA926 File Offset: 0x000F8B26
			public StringZ(HexSpan stringSpan, int terminatorLength)
			{
				this.StringSpan = stringSpan;
				this.FullSpan = HexSpan.FromBounds(stringSpan.Start, stringSpan.End + terminatorLength);
			}
		}

		// Token: 0x02000A71 RID: 2673
		private readonly struct TableInitInfo
		{
			// Token: 0x170011A6 RID: 4518
			// (get) Token: 0x06004345 RID: 17221 RVA: 0x000FA953 File Offset: 0x000F8B53
			public Table Table { get; }

			// Token: 0x170011A7 RID: 4519
			// (get) Token: 0x06004346 RID: 17222 RVA: 0x000FA95B File Offset: 0x000F8B5B
			public byte Column1 { get; }

			// Token: 0x170011A8 RID: 4520
			// (get) Token: 0x06004347 RID: 17223 RVA: 0x000FA963 File Offset: 0x000F8B63
			public sbyte Column2 { get; }

			// Token: 0x06004348 RID: 17224 RVA: 0x000FA96B File Offset: 0x000F8B6B
			public TableInitInfo(Table table, byte column1)
			{
				this.Table = table;
				this.Column1 = column1;
				this.Column2 = -1;
			}

			// Token: 0x06004349 RID: 17225 RVA: 0x000FA982 File Offset: 0x000F8B82
			public TableInitInfo(Table table, byte column1, sbyte column2)
			{
				this.Table = table;
				this.Column1 = column1;
				this.Column2 = column2;
			}
		}
	}
}
