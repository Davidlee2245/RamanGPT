using System;
using System.Collections.Generic;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DotNet;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003C0 RID: 960
	internal sealed class DotNetHeapsReader
	{
		// Token: 0x170009DB RID: 2523
		// (get) Token: 0x060020EB RID: 8427 RVA: 0x0008299C File Offset: 0x00080B9C
		// (set) Token: 0x060020EC RID: 8428 RVA: 0x000829A4 File Offset: 0x00080BA4
		public DotNetHeap[] Streams { get; private set; }

		// Token: 0x060020ED RID: 8429 RVA: 0x000829B0 File Offset: 0x00080BB0
		public DotNetHeapsReader(HexBufferFile file, DotNetMetadataHeaderData mdHeader, StorageStreamHeader[] storageStreamHeaders)
		{
			if (file == null)
			{
				throw new ArgumentNullException("file");
			}
			this.file = file;
			if (mdHeader == null)
			{
				throw new ArgumentNullException("mdHeader");
			}
			this.mdHeader = mdHeader;
			if (storageStreamHeaders == null)
			{
				throw new ArgumentNullException("storageStreamHeaders");
			}
			this.storageStreamHeaders = storageStreamHeaders;
		}

		// Token: 0x060020EE RID: 8430 RVA: 0x00082A08 File Offset: 0x00080C08
		public bool Read()
		{
			TablesHeapType metaDataType = DotNetHeapsReader.GetTablesHeapType(this.storageStreamHeaders);
			this.Streams = this.CreateHeaps(metaDataType);
			return true;
		}

		// Token: 0x060020EF RID: 8431 RVA: 0x00082A2F File Offset: 0x00080C2F
		private DotNetHeap[] CreateHeaps(TablesHeapType metaDataType)
		{
			if (metaDataType == TablesHeapType.Compressed)
			{
				return this.CreateCompressedHeaps();
			}
			if (metaDataType != TablesHeapType.ENC)
			{
				throw new InvalidOperationException();
			}
			return this.CreateENCHeaps();
		}

		// Token: 0x060020F0 RID: 8432 RVA: 0x00082A50 File Offset: 0x00080C50
		private DotNetHeap[] CreateCompressedHeaps()
		{
			List<DotNetHeap> list = new List<DotNetHeap>();
			StringsHeap stringsHeap = null;
			USHeap usHeap = null;
			BlobHeap blobHeap = null;
			GUIDHeap guidHeap = null;
			TablesHeap tablesHeap = null;
			PdbHeap pdbHeap = null;
			int i = this.storageStreamHeaders.Length - 1;
			while (i >= 0)
			{
				StorageStreamHeader ssh = this.storageStreamHeaders[i];
				HexBufferSpan span = new HexBufferSpan(this.file.Buffer, ssh.DataSpan);
				string name = ssh.Name;
				uint num = <PrivateImplementationDetails>.ComputeStringHash(name);
				if (num <= 491825896U)
				{
					if (num != 368124450U)
					{
						if (num != 415798089U)
						{
							if (num != 491825896U)
							{
								goto IL_239;
							}
							if (!(name == "#Strings"))
							{
								goto IL_239;
							}
							if (stringsHeap != null)
							{
								goto IL_239;
							}
							stringsHeap = new StringsHeapImpl(span);
							list.Add(stringsHeap);
						}
						else
						{
							if (!(name == "#!"))
							{
								goto IL_239;
							}
							list.Add(new HotHeapImpl(span));
						}
					}
					else
					{
						if (!(name == "#US"))
						{
							goto IL_239;
						}
						if (usHeap != null)
						{
							goto IL_239;
						}
						usHeap = new USHeapImpl(span);
						list.Add(usHeap);
					}
				}
				else if (num <= 1422005491U)
				{
					if (num != 1372122372U)
					{
						if (num != 1422005491U)
						{
							goto IL_239;
						}
						if (!(name == "#GUID"))
						{
							goto IL_239;
						}
						if (guidHeap != null)
						{
							goto IL_239;
						}
						guidHeap = new GUIDHeapImpl(span);
						list.Add(guidHeap);
					}
					else
					{
						if (!(name == "#~"))
						{
							goto IL_239;
						}
						if (tablesHeap != null || !(span.Length >= TablesHeapImpl.MinimumSize))
						{
							goto IL_239;
						}
						tablesHeap = new TablesHeapImpl(span, TablesHeapType.Compressed);
						list.Add(tablesHeap);
					}
				}
				else if (num != 1638201209U)
				{
					if (num != 2979271308U)
					{
						goto IL_239;
					}
					if (!(name == "#Pdb"))
					{
						goto IL_239;
					}
					if (pdbHeap != null || !(span.Length >= PdbHeapImpl.MinimumSize))
					{
						goto IL_239;
					}
					pdbHeap = new PdbHeapImpl(span);
					list.Add(pdbHeap);
				}
				else
				{
					if (!(name == "#Blob"))
					{
						goto IL_239;
					}
					if (blobHeap != null)
					{
						goto IL_239;
					}
					blobHeap = new BlobHeapImpl(span);
					list.Add(blobHeap);
				}
				IL_246:
				i--;
				continue;
				IL_239:
				list.Add(new UnknownHeapImpl(span));
				goto IL_246;
			}
			list.Reverse();
			return list.ToArray();
		}

		// Token: 0x060020F1 RID: 8433 RVA: 0x00082CC0 File Offset: 0x00080EC0
		private DotNetHeap[] CreateENCHeaps()
		{
			List<DotNetHeap> list = new List<DotNetHeap>();
			StringsHeap stringsHeap = null;
			USHeap usHeap = null;
			BlobHeap blobHeap = null;
			GUIDHeap guidHeap = null;
			TablesHeap tablesHeap = null;
			StorageStreamHeader[] array = this.storageStreamHeaders;
			int i = 0;
			while (i < array.Length)
			{
				StorageStreamHeader ssh = array[i];
				HexBufferSpan span = new HexBufferSpan(this.file.Buffer, ssh.DataSpan);
				string a = ssh.Name.ToUpperInvariant();
				if (!(a == "#STRINGS"))
				{
					if (!(a == "#US"))
					{
						if (!(a == "#BLOB"))
						{
							if (!(a == "#GUID"))
							{
								if (!(a == "#~") && !(a == "#-"))
								{
									goto IL_133;
								}
								if (tablesHeap != null || !(span.Length >= TablesHeapImpl.MinimumSize))
								{
									goto IL_133;
								}
								tablesHeap = new TablesHeapImpl(span, TablesHeapType.ENC);
								list.Add(tablesHeap);
							}
							else
							{
								if (guidHeap != null)
								{
									goto IL_133;
								}
								guidHeap = new GUIDHeapImpl(span);
								list.Add(guidHeap);
							}
						}
						else
						{
							if (blobHeap != null)
							{
								goto IL_133;
							}
							blobHeap = new BlobHeapImpl(span);
							list.Add(blobHeap);
						}
					}
					else
					{
						if (usHeap != null)
						{
							goto IL_133;
						}
						usHeap = new USHeapImpl(span);
						list.Add(usHeap);
					}
				}
				else
				{
					if (stringsHeap != null)
					{
						goto IL_133;
					}
					stringsHeap = new StringsHeapImpl(span);
					list.Add(stringsHeap);
				}
				IL_140:
				i++;
				continue;
				IL_133:
				list.Add(new UnknownHeapImpl(span));
				goto IL_140;
			}
			return list.ToArray();
		}

		// Token: 0x060020F2 RID: 8434 RVA: 0x00082E24 File Offset: 0x00081024
		private static TablesHeapType GetTablesHeapType(StorageStreamHeader[] storageStreamHeaders)
		{
			TablesHeapType? thType = null;
			foreach (StorageStreamHeader sh in storageStreamHeaders)
			{
				if (thType == null)
				{
					if (sh.Name == "#~")
					{
						thType = new TablesHeapType?(TablesHeapType.Compressed);
					}
					else if (sh.Name == "#-")
					{
						thType = new TablesHeapType?(TablesHeapType.ENC);
					}
				}
				if (sh.Name == "#Schema")
				{
					thType = new TablesHeapType?(TablesHeapType.ENC);
				}
			}
			return thType.GetValueOrDefault();
		}

		// Token: 0x04000C78 RID: 3192
		private readonly HexBufferFile file;

		// Token: 0x04000C79 RID: 3193
		private readonly DotNetMetadataHeaderData mdHeader;

		// Token: 0x04000C7A RID: 3194
		private readonly StorageStreamHeader[] storageStreamHeaders;
	}
}
