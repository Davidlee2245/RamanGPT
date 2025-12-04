using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DotNet;
using dnSpy.Contracts.Hex.Files.PE;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003CA RID: 970
	internal sealed class DotNetResourceProviderImpl : DotNetResourceProvider
	{
		// Token: 0x17000A0A RID: 2570
		// (get) Token: 0x0600215A RID: 8538 RVA: 0x00085E3A File Offset: 0x0008403A
		public override HexSpan ResourcesSpan { get; }

		// Token: 0x0600215B RID: 8539 RVA: 0x00085E44 File Offset: 0x00084044
		public DotNetResourceProviderImpl(HexBufferFile file, PeHeaders peHeaders, DotNetMetadataHeaders metadataHeaders, HexSpan? resourcesSpan) : base(file)
		{
			if (peHeaders == null)
			{
				throw new ArgumentNullException("peHeaders");
			}
			this.peHeaders = peHeaders;
			if (((metadataHeaders != null) ? metadataHeaders.TablesStream : null) != null && resourcesSpan != null)
			{
				this.ResourcesSpan = resourcesSpan.Value;
				this.resourceInfos = this.CreateResourceInfos(file, metadataHeaders.TablesStream.MDTables[40], metadataHeaders.StringsStream);
			}
			else
			{
				this.resourceInfos = Array.Empty<DotNetResourceProviderImpl.ResourceInfo>();
			}
			if (this.resourceInfos.Length != 0)
			{
				HexPosition lastEnd = this.resourceInfos[0].Span.Start;
				List<BufferFileOptions> filesToCreate = new List<BufferFileOptions>();
				foreach (DotNetResourceProviderImpl.ResourceInfo info in this.resourceInfos)
				{
					if (!(info.Span.Start < lastEnd))
					{
						filesToCreate.Add(new BufferFileOptions(HexSpan.FromBounds(info.Span.Start + 4, info.Span.End), info.FilteredName, string.Empty, DotNetResourceProviderImpl.defaultTags));
						lastEnd = info.Span.End;
					}
				}
				if (filesToCreate.Count > 0)
				{
					file.CreateFiles(filesToCreate.ToArray());
				}
			}
		}

		// Token: 0x0600215C RID: 8540 RVA: 0x00085FA0 File Offset: 0x000841A0
		private DotNetResourceProviderImpl.ResourceInfo[] CreateResourceInfos(HexBufferFile file, MDTable resourceTable, StringsHeap stringsHeap)
		{
			if (resourceTable == null)
			{
				return Array.Empty<DotNetResourceProviderImpl.ResourceInfo>();
			}
			List<DotNetResourceProviderImpl.ResourceInfo> list = new List<DotNetResourceProviderImpl.ResourceInfo>((int)resourceTable.Rows);
			HexPosition recordPos = resourceTable.Span.Start;
			HexBuffer buffer = file.Buffer;
			uint rid = 1U;
			while (rid <= resourceTable.Rows)
			{
				uint offset = buffer.ReadUInt32(recordPos);
				uint nameOffset = (resourceTable.TableInfo.Columns[2].Size == 2) ? ((uint)buffer.ReadUInt16(recordPos + 8)) : buffer.ReadUInt32(recordPos + 8);
				uint implementation = (resourceTable.TableInfo.Columns[3].Size == 2) ? ((uint)buffer.ReadUInt16(recordPos + resourceTable.RowSize - 2)) : buffer.ReadUInt32(recordPos + resourceTable.RowSize - 4);
				MDToken implementationToken;
				if (CodedToken.Implementation.Decode(implementation, out implementationToken) && implementationToken.Rid == 0U)
				{
					HexSpan? resourceSpan = this.GetResourceSpan(file.Buffer, offset);
					if (resourceSpan != null)
					{
						MDToken token = new MDToken(Table.ManifestResource, rid);
						string filteredName = NameUtils.FilterName(((stringsHeap != null) ? stringsHeap.Read(nameOffset) : null) ?? string.Empty);
						list.Add(new DotNetResourceProviderImpl.ResourceInfo(token.Raw, resourceSpan.Value, filteredName));
					}
				}
				rid += 1U;
				recordPos += resourceTable.RowSize;
			}
			list.Sort(DotNetResourceProviderImpl.ResourceInfoComparer.Instance);
			return list.ToArray();
		}

		// Token: 0x0600215D RID: 8541 RVA: 0x00086138 File Offset: 0x00084338
		private HexSpan? GetResourceSpan(HexBuffer buffer, uint offset)
		{
			HexPosition start = this.ResourcesSpan.Start + offset;
			if (start + 4 > this.ResourcesSpan.End)
			{
				return null;
			}
			uint size = buffer.ReadUInt32(start);
			HexPosition end = start + 4 + size;
			if (end > this.ResourcesSpan.End)
			{
				return null;
			}
			return new HexSpan?(HexSpan.FromBounds(start, end));
		}

		// Token: 0x0600215E RID: 8542 RVA: 0x000861D8 File Offset: 0x000843D8
		public override bool IsResourcePosition(HexPosition position)
		{
			return this.ResourcesSpan.Contains(position);
		}

		// Token: 0x0600215F RID: 8543 RVA: 0x000861F4 File Offset: 0x000843F4
		public override DotNetEmbeddedResource GetResource(HexPosition position)
		{
			if (!this.IsResourcePosition(position))
			{
				return null;
			}
			int index = this.GetIndex(position);
			if (index < 0)
			{
				return null;
			}
			DotNetResourceProviderImpl.ResourceInfo info = this.resourceInfos[index];
			return new DotNetEmbeddedResourceImpl(this, new HexBufferSpan(base.File.Buffer, info.Span), info.Token);
		}

		// Token: 0x06002160 RID: 8544 RVA: 0x0008624C File Offset: 0x0008444C
		private int GetIndex(HexPosition position)
		{
			DotNetResourceProviderImpl.ResourceInfo[] array = this.resourceInfos;
			int lo = 0;
			int hi = array.Length - 1;
			while (lo <= hi)
			{
				int index = (lo + hi) / 2;
				DotNetResourceProviderImpl.ResourceInfo info = array[index];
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

		// Token: 0x04000CB9 RID: 3257
		private readonly PeHeaders peHeaders;

		// Token: 0x04000CBA RID: 3258
		private readonly DotNetResourceProviderImpl.ResourceInfo[] resourceInfos;

		// Token: 0x04000CBB RID: 3259
		private static readonly string[] defaultTags = new string[]
		{
			PredefinedBufferFileTags.DotNetResources
		};

		// Token: 0x02000A6C RID: 2668
		private readonly struct ResourceInfo
		{
			// Token: 0x1700119C RID: 4508
			// (get) Token: 0x06004334 RID: 17204 RVA: 0x000FA7E5 File Offset: 0x000F89E5
			public uint Token { get; }

			// Token: 0x1700119D RID: 4509
			// (get) Token: 0x06004335 RID: 17205 RVA: 0x000FA7ED File Offset: 0x000F89ED
			public HexSpan Span { get; }

			// Token: 0x1700119E RID: 4510
			// (get) Token: 0x06004336 RID: 17206 RVA: 0x000FA7F5 File Offset: 0x000F89F5
			public string FilteredName { get; }

			// Token: 0x06004337 RID: 17207 RVA: 0x000FA7FD File Offset: 0x000F89FD
			public ResourceInfo(uint token, HexSpan span, string filteredName)
			{
				this.Token = token;
				this.Span = span;
				if (filteredName == null)
				{
					throw new ArgumentNullException("filteredName");
				}
				this.FilteredName = filteredName;
			}
		}

		// Token: 0x02000A6D RID: 2669
		private sealed class ResourceInfoComparer : IComparer<DotNetResourceProviderImpl.ResourceInfo>
		{
			// Token: 0x06004338 RID: 17208 RVA: 0x000FA824 File Offset: 0x000F8A24
			public int Compare([AllowNull] DotNetResourceProviderImpl.ResourceInfo x, [AllowNull] DotNetResourceProviderImpl.ResourceInfo y)
			{
				int c = x.Span.Start.CompareTo(y.Span.Start);
				if (c != 0)
				{
					return c;
				}
				return x.Token.CompareTo(y.Token);
			}

			// Token: 0x04001D5B RID: 7515
			public static readonly DotNetResourceProviderImpl.ResourceInfoComparer Instance = new DotNetResourceProviderImpl.ResourceInfoComparer();
		}
	}
}
