using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DotNet;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003BC RID: 956
	internal sealed class BlobHeapImpl : BlobHeap, IDotNetHeap
	{
		// Token: 0x170009C4 RID: 2500
		// (get) Token: 0x060020C0 RID: 8384 RVA: 0x00081632 File Offset: 0x0007F832
		public override DotNetMetadataHeaders Metadata
		{
			get
			{
				return this.metadata;
			}
		}

		// Token: 0x060020C1 RID: 8385 RVA: 0x0008163A File Offset: 0x0007F83A
		public BlobHeapImpl(HexBufferSpan span) : base(span)
		{
		}

		// Token: 0x060020C2 RID: 8386 RVA: 0x00081643 File Offset: 0x0007F843
		private void Initialize()
		{
			if (this.blobDataInfos != null)
			{
				return;
			}
			if (this.metadata == null)
			{
				return;
			}
			this.blobDataInfos = this.CreateBlobDataInfos(this.metadata.TablesStream);
		}

		// Token: 0x060020C3 RID: 8387 RVA: 0x00081670 File Offset: 0x0007F870
		public override ComplexData GetStructure(HexPosition position)
		{
			BlobHeapImpl.BlobDataInfo? info = this.GetBlobDataInfo(position);
			if (info != null)
			{
				return this.GetStructure(info.Value, position);
			}
			return null;
		}

		// Token: 0x060020C4 RID: 8388 RVA: 0x000816A0 File Offset: 0x0007F8A0
		private ComplexData GetStructure(BlobHeapImpl.BlobDataInfo info, HexPosition position)
		{
			HexPosition pos = info.Span.Start;
			HexPosition lengthStart = pos;
			int len = base.ReadCompressedUInt32(ref pos) ?? -1;
			if (len < 0)
			{
				return null;
			}
			if (pos + len > base.Span.Span.End)
			{
				return null;
			}
			HexSpan lengthSpan = HexSpan.FromBounds(lengthStart, pos);
			HexSpan dataSpan = new HexSpan(lengthSpan.End, (ulong)((long)len));
			HexSpan fullSpan = HexSpan.FromBounds(lengthSpan.Start, dataSpan.End);
			if (!fullSpan.Contains(position))
			{
				return null;
			}
			BlobHeapImpl.BlobDataKind kind = info.Kind;
			if (kind <= BlobHeapImpl.BlobDataKind.CustomDebugInformationValue)
			{
				VirtualArrayData<ByteData> varray = ArrayData.CreateVirtualByteArray(new HexBufferSpan(base.Span.Buffer, dataSpan), null);
				return new BlobHeapRecordData(base.Span.Buffer, fullSpan, lengthSpan, varray, info.Tokens, this);
			}
			throw new InvalidOperationException();
		}

		// Token: 0x060020C5 RID: 8389 RVA: 0x000817A0 File Offset: 0x0007F9A0
		private BlobHeapImpl.BlobDataInfo? GetBlobDataInfo(HexPosition position)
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
			return new BlobHeapImpl.BlobDataInfo?(this.blobDataInfos[index]);
		}

		// Token: 0x060020C6 RID: 8390 RVA: 0x000817F0 File Offset: 0x0007F9F0
		private BlobHeapImpl.BlobDataInfo[] CreateBlobDataInfos(TablesHeap tables)
		{
			if (tables == null || base.Span.IsEmpty)
			{
				return Array.Empty<BlobHeapImpl.BlobDataInfo>();
			}
			Dictionary<uint, BlobHeapImpl.BlobDataInfoPosition> dict = new Dictionary<uint, BlobHeapImpl.BlobDataInfoPosition>();
			foreach (BlobHeapImpl.TableInitInfo info in BlobHeapImpl.tableInitInfos)
			{
				if (info.Column2 >= 0)
				{
					this.Add(dict, tables.MDTables[(int)info.Table], (int)info.Column1, info.Kind1, (int)info.Column2, info.Kind2);
				}
				else
				{
					this.Add(dict, tables.MDTables[(int)info.Table], (int)info.Column1, info.Kind1);
				}
			}
			this.AddNameIndexes(dict, tables, Table.Document, 0);
			this.AddImportScopeIndexes(dict, tables, Table.ImportScope, 1);
			dict[0U] = new BlobHeapImpl.BlobDataInfoPosition(base.Span.Span.Start, BlobHeapImpl.BlobDataKind.None);
			BlobHeapImpl.BlobDataInfoPosition[] infos = dict.Values.ToArray<BlobHeapImpl.BlobDataInfoPosition>();
			BlobHeapImpl.BlobDataInfo[] res = new BlobHeapImpl.BlobDataInfo[infos.Length];
			Array.Sort<BlobHeapImpl.BlobDataInfoPosition>(infos, (BlobHeapImpl.BlobDataInfoPosition a, BlobHeapImpl.BlobDataInfoPosition b) => a.Position.CompareTo(b.Position));
			for (int i = 0; i < infos.Length; i++)
			{
				BlobHeapImpl.BlobDataInfoPosition info2 = infos[i];
				HexPosition end = (i + 1 < infos.Length) ? infos[i + 1].Position : base.Span.Span.End;
				res[i] = new BlobHeapImpl.BlobDataInfo(HexSpan.FromBounds(info2.Position, end), info2.Tokens.ToArray(), info2.Kind);
			}
			return res;
		}

		// Token: 0x060020C7 RID: 8391 RVA: 0x000819A0 File Offset: 0x0007FBA0
		private void Add(Dictionary<uint, BlobHeapImpl.BlobDataInfoPosition> dict, MDTable mdTable, int column1, BlobHeapImpl.BlobDataKind kind1)
		{
			HexPosition heapStart = base.Span.Span.Start;
			HexPosition heapEnd = base.Span.Span.End;
			HexBuffer buffer = base.Span.Buffer;
			HexPosition recPos = mdTable.Span.Start;
			uint rows = mdTable.Rows;
			ColumnInfo colInfo = mdTable.Columns[column1];
			uint recSize = mdTable.RowSize;
			bool bigBlob = colInfo.Size == 4;
			uint tokenBase = new MDToken(mdTable.Table, 0).Raw;
			uint rid = 1U;
			while (rid <= rows)
			{
				uint offs = bigBlob ? buffer.ReadUInt32(recPos + colInfo.Offset) : ((uint)buffer.ReadUInt16(recPos + colInfo.Offset));
				if (offs != 0U)
				{
					BlobHeapImpl.BlobDataInfoPosition info;
					List<uint> tokens;
					if (dict.TryGetValue(offs, out info))
					{
						tokens = info.Tokens;
					}
					else
					{
						HexPosition pos = heapStart + offs;
						if (pos < heapEnd)
						{
							uint key = offs;
							info = new BlobHeapImpl.BlobDataInfoPosition(pos, kind1);
							dict[key] = info;
							tokens = info.Tokens;
						}
						else
						{
							tokens = null;
						}
					}
					if (tokens != null)
					{
						tokens.Add(tokenBase + rid);
					}
				}
				rid += 1U;
				recPos += recSize;
			}
		}

		// Token: 0x060020C8 RID: 8392 RVA: 0x00081B04 File Offset: 0x0007FD04
		private void Add(Dictionary<uint, BlobHeapImpl.BlobDataInfoPosition> dict, MDTable mdTable, int column1, BlobHeapImpl.BlobDataKind kind1, int column2, BlobHeapImpl.BlobDataKind kind2)
		{
			HexPosition heapStart = base.Span.Span.Start;
			HexPosition heapEnd = base.Span.Span.End;
			HexBuffer buffer = base.Span.Buffer;
			HexPosition recPos = mdTable.Span.Start;
			uint rows = mdTable.Rows;
			ColumnInfo colInfo = mdTable.Columns[column1];
			ColumnInfo colInfo2 = mdTable.Columns[column2];
			uint recSize = mdTable.RowSize;
			bool bigBlob = colInfo.Size == 4;
			uint tokenBase = new MDToken(mdTable.Table, 0).Raw;
			uint rid = 1U;
			while (rid <= rows)
			{
				uint offs = bigBlob ? buffer.ReadUInt32(recPos + colInfo.Offset) : ((uint)buffer.ReadUInt16(recPos + colInfo.Offset));
				uint offs2 = bigBlob ? buffer.ReadUInt32(recPos + colInfo2.Offset) : ((uint)buffer.ReadUInt16(recPos + colInfo2.Offset));
				List<uint> tokens;
				BlobHeapImpl.BlobDataInfoPosition info;
				if (offs == 0U)
				{
					tokens = null;
				}
				else if (dict.TryGetValue(offs, out info))
				{
					tokens = info.Tokens;
				}
				else
				{
					HexPosition pos = heapStart + offs;
					if (pos < heapEnd)
					{
						uint key = offs;
						info = new BlobHeapImpl.BlobDataInfoPosition(pos, kind1);
						dict[key] = info;
						tokens = info.Tokens;
					}
					else
					{
						tokens = null;
					}
				}
				if (tokens != null)
				{
					tokens.Add(tokenBase + rid);
				}
				List<uint> tokens2;
				BlobHeapImpl.BlobDataInfoPosition info2;
				if (offs2 == 0U)
				{
					tokens2 = null;
				}
				else if (dict.TryGetValue(offs2, out info2))
				{
					tokens2 = info2.Tokens;
				}
				else
				{
					HexPosition pos2 = heapStart + offs2;
					if (pos2 < heapEnd)
					{
						uint key2 = offs2;
						info2 = new BlobHeapImpl.BlobDataInfoPosition(pos2, kind2);
						dict[key2] = info2;
						tokens2 = info2.Tokens;
					}
					else
					{
						tokens2 = null;
					}
				}
				if (tokens2 != null)
				{
					tokens2.Add(tokenBase + rid);
				}
				rid += 1U;
				recPos += recSize;
			}
		}

		// Token: 0x060020C9 RID: 8393 RVA: 0x00081D20 File Offset: 0x0007FF20
		private void AddNameIndexes(Dictionary<uint, BlobHeapImpl.BlobDataInfoPosition> dict, TablesHeap tables, Table table, int column)
		{
			MDTable mdTable = tables.MDTables[(int)table];
			if (mdTable.Rows == 0U)
			{
				return;
			}
			HexPosition heapStart = base.Span.Span.Start;
			HexPosition heapEnd = base.Span.Span.End;
			HexBuffer buffer = base.Span.Buffer;
			HexPosition recPos = mdTable.Span.Start;
			uint rows = mdTable.Rows;
			ColumnInfo colInfo = mdTable.Columns[column];
			uint recSize = mdTable.RowSize;
			bool bigBlob = colInfo.Size == 4;
			uint rid = 1U;
			while (rid <= rows)
			{
				uint offs = bigBlob ? buffer.ReadUInt32(recPos + colInfo.Offset) : ((uint)buffer.ReadUInt16(recPos + colInfo.Offset));
				if (offs != 0U)
				{
					HexPosition pos = heapStart + offs;
					int len = base.ReadCompressedUInt32(ref pos) ?? -1;
					if (len > 0)
					{
						HexPosition end = HexPosition.Min(heapEnd, pos + len);
						pos = this.SkipUtf8Char(pos, end);
						while (pos < end)
						{
							int nameOffs = base.ReadCompressedUInt32(ref pos) ?? -1;
							if (nameOffs < 0)
							{
								break;
							}
							if (nameOffs != 0 && !dict.ContainsKey((uint)nameOffs))
							{
								HexPosition namePos = heapStart + nameOffs;
								if (namePos < heapEnd)
								{
									dict[(uint)nameOffs] = new BlobHeapImpl.BlobDataInfoPosition(namePos, BlobHeapImpl.BlobDataKind.Utf8Name);
								}
							}
						}
					}
				}
				rid += 1U;
				recPos += recSize;
			}
		}

		// Token: 0x060020CA RID: 8394 RVA: 0x00081EEC File Offset: 0x000800EC
		private HexPosition SkipUtf8Char(HexPosition pos, HexPosition end)
		{
			Decoder decoder = Encoding.UTF8.GetDecoder();
			byte[] bytes = new byte[1];
			char[] chars = new char[2];
			while (pos < end)
			{
				HexBuffer buffer = base.Span.Buffer;
				HexPosition hexPosition = pos;
				pos = ++hexPosition;
				buffer.ReadByte(hexPosition);
				int bytesUsed;
				int charsUsed;
				bool completed;
				decoder.Convert(bytes, 0, 1, chars, 0, 2, pos == end, out bytesUsed, out charsUsed, out completed);
				if (charsUsed > 0)
				{
					break;
				}
			}
			return pos;
		}

		// Token: 0x060020CB RID: 8395 RVA: 0x00081F5C File Offset: 0x0008015C
		private void AddImportScopeIndexes(Dictionary<uint, BlobHeapImpl.BlobDataInfoPosition> dict, TablesHeap tables, Table table, int column)
		{
			MDTable mdTable = tables.MDTables[(int)table];
			if (mdTable.Rows == 0U)
			{
				return;
			}
			HexPosition heapStart = base.Span.Span.Start;
			HexPosition heapEnd = base.Span.Span.End;
			HexBuffer buffer = base.Span.Buffer;
			HexPosition recPos = mdTable.Span.Start;
			uint rows = mdTable.Rows;
			ColumnInfo colInfo = mdTable.Columns[column];
			uint recSize = mdTable.RowSize;
			bool bigBlob = colInfo.Size == 4;
			uint rid = 1U;
			while (rid <= rows)
			{
				uint offs = bigBlob ? buffer.ReadUInt32(recPos + colInfo.Offset) : ((uint)buffer.ReadUInt16(recPos + colInfo.Offset));
				if (offs != 0U)
				{
					HexPosition pos = heapStart + offs;
					int len = base.ReadCompressedUInt32(ref pos) ?? -1;
					if (len > 0)
					{
						HexPosition end = HexPosition.Min(heapEnd, pos + len);
						while (pos < end)
						{
							int? kind = base.ReadCompressedUInt32(ref pos);
							if (kind == null || pos > end)
							{
								break;
							}
							BlobHeapImpl.ImportFlags flags = BlobHeapImpl.GetImportFlags(kind.Value);
							if (flags == BlobHeapImpl.ImportFlags.None)
							{
								break;
							}
							if ((flags & BlobHeapImpl.ImportFlags.Alias) != BlobHeapImpl.ImportFlags.None)
							{
								int? valueTmp = base.ReadCompressedUInt32(ref pos);
								if (valueTmp == null || pos > end)
								{
									break;
								}
								int value = valueTmp.Value;
								if (value != 0 && !dict.ContainsKey((uint)value))
								{
									HexPosition namePos = heapStart + value;
									if (namePos < heapEnd)
									{
										dict[(uint)value] = new BlobHeapImpl.BlobDataInfoPosition(namePos, BlobHeapImpl.BlobDataKind.Utf8Name);
									}
								}
							}
							if ((flags & BlobHeapImpl.ImportFlags.TargetAssembly) != BlobHeapImpl.ImportFlags.None && (base.ReadCompressedUInt32(ref pos) == null || pos > end))
							{
								break;
							}
							if ((flags & BlobHeapImpl.ImportFlags.TargetNamespace) != BlobHeapImpl.ImportFlags.None)
							{
								int? valueTmp2 = base.ReadCompressedUInt32(ref pos);
								if (valueTmp2 == null || pos > end)
								{
									break;
								}
								int value2 = valueTmp2.Value;
								if (value2 != 0 && !dict.ContainsKey((uint)value2))
								{
									HexPosition namePos2 = heapStart + value2;
									if (namePos2 < heapEnd)
									{
										dict[(uint)value2] = new BlobHeapImpl.BlobDataInfoPosition(namePos2, BlobHeapImpl.BlobDataKind.Utf8Name);
									}
								}
							}
							if ((flags & BlobHeapImpl.ImportFlags.TargetType) != BlobHeapImpl.ImportFlags.None && (base.ReadCompressedUInt32(ref pos) == null || pos > end))
							{
								break;
							}
						}
					}
				}
				rid += 1U;
				recPos += recSize;
			}
		}

		// Token: 0x060020CC RID: 8396 RVA: 0x0008221C File Offset: 0x0008041C
		private static BlobHeapImpl.ImportFlags GetImportFlags(int kind)
		{
			switch (kind)
			{
			case 1:
				return BlobHeapImpl.ImportFlags.TargetNamespace;
			case 2:
				return BlobHeapImpl.ImportFlags.TargetAssembly | BlobHeapImpl.ImportFlags.TargetNamespace;
			case 3:
				return BlobHeapImpl.ImportFlags.TargetType;
			case 4:
				return BlobHeapImpl.ImportFlags.Alias | BlobHeapImpl.ImportFlags.TargetNamespace;
			case 5:
				return BlobHeapImpl.ImportFlags.Alias;
			case 6:
				return BlobHeapImpl.ImportFlags.Alias | BlobHeapImpl.ImportFlags.TargetAssembly;
			case 7:
				return BlobHeapImpl.ImportFlags.Alias | BlobHeapImpl.ImportFlags.TargetNamespace;
			case 8:
				return BlobHeapImpl.ImportFlags.Alias | BlobHeapImpl.ImportFlags.TargetAssembly | BlobHeapImpl.ImportFlags.TargetNamespace;
			case 9:
				return BlobHeapImpl.ImportFlags.Alias | BlobHeapImpl.ImportFlags.TargetType;
			default:
				return BlobHeapImpl.ImportFlags.None;
			}
		}

		// Token: 0x060020CD RID: 8397 RVA: 0x0008226C File Offset: 0x0008046C
		private int GetIndex(HexPosition position)
		{
			BlobHeapImpl.BlobDataInfo[] array = this.blobDataInfos;
			if (array == null)
			{
				this.Initialize();
				array = this.blobDataInfos;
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
				BlobHeapImpl.BlobDataInfo info = array[index];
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

		// Token: 0x060020CE RID: 8398 RVA: 0x000822F1 File Offset: 0x000804F1
		void IDotNetHeap.SetMetadata(DotNetMetadataHeaders metadata)
		{
			this.metadata = metadata;
		}

		// Token: 0x04000C5D RID: 3165
		private DotNetMetadataHeaders metadata;

		// Token: 0x04000C5E RID: 3166
		private BlobHeapImpl.BlobDataInfo[] blobDataInfos;

		// Token: 0x04000C5F RID: 3167
		private static readonly BlobHeapImpl.TableInitInfo[] tableInitInfos = new BlobHeapImpl.TableInitInfo[]
		{
			new BlobHeapImpl.TableInitInfo(Table.Field, 2, BlobHeapImpl.BlobDataKind.Signature),
			new BlobHeapImpl.TableInitInfo(Table.Method, 4, BlobHeapImpl.BlobDataKind.Signature),
			new BlobHeapImpl.TableInitInfo(Table.MemberRef, 2, BlobHeapImpl.BlobDataKind.Signature),
			new BlobHeapImpl.TableInitInfo(Table.Constant, 3, BlobHeapImpl.BlobDataKind.Constant),
			new BlobHeapImpl.TableInitInfo(Table.CustomAttribute, 2, BlobHeapImpl.BlobDataKind.CustomAttribute),
			new BlobHeapImpl.TableInitInfo(Table.FieldMarshal, 1, BlobHeapImpl.BlobDataKind.NativeType),
			new BlobHeapImpl.TableInitInfo(Table.DeclSecurity, 2, BlobHeapImpl.BlobDataKind.PermissionSet),
			new BlobHeapImpl.TableInitInfo(Table.StandAloneSig, 0, BlobHeapImpl.BlobDataKind.Signature),
			new BlobHeapImpl.TableInitInfo(Table.Property, 2, BlobHeapImpl.BlobDataKind.Signature),
			new BlobHeapImpl.TableInitInfo(Table.TypeSpec, 0, BlobHeapImpl.BlobDataKind.TypeSignature),
			new BlobHeapImpl.TableInitInfo(Table.Assembly, 6, BlobHeapImpl.BlobDataKind.PublicKey),
			new BlobHeapImpl.TableInitInfo(Table.AssemblyRef, 5, BlobHeapImpl.BlobDataKind.PublicKeyOrToken, 8, BlobHeapImpl.BlobDataKind.HashValue),
			new BlobHeapImpl.TableInitInfo(Table.File, 2, BlobHeapImpl.BlobDataKind.HashValue),
			new BlobHeapImpl.TableInitInfo(Table.MethodSpec, 1, BlobHeapImpl.BlobDataKind.Signature),
			new BlobHeapImpl.TableInitInfo(Table.Document, 0, BlobHeapImpl.BlobDataKind.Name, 2, BlobHeapImpl.BlobDataKind.HashValue),
			new BlobHeapImpl.TableInitInfo(Table.MethodDebugInformation, 1, BlobHeapImpl.BlobDataKind.SequencePoints),
			new BlobHeapImpl.TableInitInfo(Table.LocalConstant, 1, BlobHeapImpl.BlobDataKind.LocalConstantSig),
			new BlobHeapImpl.TableInitInfo(Table.ImportScope, 1, BlobHeapImpl.BlobDataKind.Imports),
			new BlobHeapImpl.TableInitInfo(Table.CustomDebugInformation, 2, BlobHeapImpl.BlobDataKind.CustomDebugInformationValue)
		};

		// Token: 0x02000A58 RID: 2648
		private enum BlobDataKind
		{
			// Token: 0x04001D1D RID: 7453
			None,
			// Token: 0x04001D1E RID: 7454
			TypeSignature,
			// Token: 0x04001D1F RID: 7455
			Signature,
			// Token: 0x04001D20 RID: 7456
			Constant,
			// Token: 0x04001D21 RID: 7457
			CustomAttribute,
			// Token: 0x04001D22 RID: 7458
			NativeType,
			// Token: 0x04001D23 RID: 7459
			PermissionSet,
			// Token: 0x04001D24 RID: 7460
			PublicKey,
			// Token: 0x04001D25 RID: 7461
			PublicKeyOrToken,
			// Token: 0x04001D26 RID: 7462
			HashValue,
			// Token: 0x04001D27 RID: 7463
			Utf8Name,
			// Token: 0x04001D28 RID: 7464
			Name,
			// Token: 0x04001D29 RID: 7465
			SequencePoints,
			// Token: 0x04001D2A RID: 7466
			LocalConstantSig,
			// Token: 0x04001D2B RID: 7467
			Imports,
			// Token: 0x04001D2C RID: 7468
			CustomDebugInformationValue
		}

		// Token: 0x02000A59 RID: 2649
		private readonly struct BlobDataInfo
		{
			// Token: 0x1700117E RID: 4478
			// (get) Token: 0x060042FB RID: 17147 RVA: 0x000FA39E File Offset: 0x000F859E
			public HexSpan Span { get; }

			// Token: 0x1700117F RID: 4479
			// (get) Token: 0x060042FC RID: 17148 RVA: 0x000FA3A6 File Offset: 0x000F85A6
			public ReadOnlyCollection<uint> Tokens { get; }

			// Token: 0x17001180 RID: 4480
			// (get) Token: 0x060042FD RID: 17149 RVA: 0x000FA3AE File Offset: 0x000F85AE
			public BlobHeapImpl.BlobDataKind Kind { get; }

			// Token: 0x060042FE RID: 17150 RVA: 0x000FA3B6 File Offset: 0x000F85B6
			public BlobDataInfo(HexSpan span, uint[] tokens, BlobHeapImpl.BlobDataKind kind)
			{
				this.Span = span;
				this.Tokens = new ReadOnlyCollection<uint>(tokens);
				this.Kind = kind;
			}
		}

		// Token: 0x02000A5A RID: 2650
		private readonly struct BlobDataInfoPosition
		{
			// Token: 0x17001181 RID: 4481
			// (get) Token: 0x060042FF RID: 17151 RVA: 0x000FA3D2 File Offset: 0x000F85D2
			public HexPosition Position { get; }

			// Token: 0x17001182 RID: 4482
			// (get) Token: 0x06004300 RID: 17152 RVA: 0x000FA3DA File Offset: 0x000F85DA
			public List<uint> Tokens { get; }

			// Token: 0x17001183 RID: 4483
			// (get) Token: 0x06004301 RID: 17153 RVA: 0x000FA3E2 File Offset: 0x000F85E2
			public BlobHeapImpl.BlobDataKind Kind { get; }

			// Token: 0x06004302 RID: 17154 RVA: 0x000FA3EA File Offset: 0x000F85EA
			public BlobDataInfoPosition(HexPosition position, BlobHeapImpl.BlobDataKind kind)
			{
				this.Position = position;
				this.Tokens = new List<uint>();
				this.Kind = kind;
			}
		}

		// Token: 0x02000A5B RID: 2651
		private readonly struct TableInitInfo
		{
			// Token: 0x17001184 RID: 4484
			// (get) Token: 0x06004303 RID: 17155 RVA: 0x000FA405 File Offset: 0x000F8605
			public Table Table { get; }

			// Token: 0x17001185 RID: 4485
			// (get) Token: 0x06004304 RID: 17156 RVA: 0x000FA40D File Offset: 0x000F860D
			public byte Column1 { get; }

			// Token: 0x17001186 RID: 4486
			// (get) Token: 0x06004305 RID: 17157 RVA: 0x000FA415 File Offset: 0x000F8615
			public BlobHeapImpl.BlobDataKind Kind1 { get; }

			// Token: 0x17001187 RID: 4487
			// (get) Token: 0x06004306 RID: 17158 RVA: 0x000FA41D File Offset: 0x000F861D
			public sbyte Column2 { get; }

			// Token: 0x17001188 RID: 4488
			// (get) Token: 0x06004307 RID: 17159 RVA: 0x000FA425 File Offset: 0x000F8625
			public BlobHeapImpl.BlobDataKind Kind2 { get; }

			// Token: 0x06004308 RID: 17160 RVA: 0x000FA42D File Offset: 0x000F862D
			public TableInitInfo(Table table, byte column1, BlobHeapImpl.BlobDataKind kind1)
			{
				this.Table = table;
				this.Column1 = column1;
				this.Kind1 = kind1;
				this.Column2 = -1;
				this.Kind2 = 0;
			}

			// Token: 0x06004309 RID: 17161 RVA: 0x000FA452 File Offset: 0x000F8652
			public TableInitInfo(Table table, byte column1, BlobHeapImpl.BlobDataKind kind1, sbyte column2, BlobHeapImpl.BlobDataKind kind2)
			{
				this.Table = table;
				this.Column1 = column1;
				this.Kind1 = kind1;
				this.Column2 = column2;
				this.Kind2 = kind2;
			}
		}

		// Token: 0x02000A5C RID: 2652
		[Flags]
		private enum ImportFlags
		{
			// Token: 0x04001D39 RID: 7481
			None = 0,
			// Token: 0x04001D3A RID: 7482
			Alias = 1,
			// Token: 0x04001D3B RID: 7483
			TargetAssembly = 2,
			// Token: 0x04001D3C RID: 7484
			TargetNamespace = 4,
			// Token: 0x04001D3D RID: 7485
			TargetType = 8
		}
	}
}
