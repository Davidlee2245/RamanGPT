using System;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DotNet;
using dnSpy.Contracts.Hex.Files.PE;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003CD RID: 973
	internal sealed class DotNetStructureProvider : StructureProvider
	{
		// Token: 0x06002169 RID: 8553 RVA: 0x000863CA File Offset: 0x000845CA
		public DotNetStructureProvider(HexBufferFile file)
		{
			if (file == null)
			{
				throw new ArgumentNullException("file");
			}
			this.file = file;
		}

		// Token: 0x0600216A RID: 8554 RVA: 0x000863E8 File Offset: 0x000845E8
		public override bool Initialize()
		{
			HexSpan? resourcesSpan = null;
			PeHeaders peHeaders = this.file.GetHeaders<PeHeaders>();
			if (peHeaders != null)
			{
				if (peHeaders.OptionalHeader.DataDirectory.Data.FieldCount < 15)
				{
					return false;
				}
				HexSpan? cor20Span = this.Read(peHeaders, peHeaders.OptionalHeader.DataDirectory.Data[14].Data, true);
				if (cor20Span == null)
				{
					return false;
				}
				this.cor20 = DotNetCor20DataImpl.TryCreate(this.file, cor20Span.Value.Start);
				if (this.cor20 == null)
				{
					return false;
				}
				HexSpan? mdSpan = this.Read(peHeaders, this.cor20.Metadata.Data, true);
				resourcesSpan = this.Read(peHeaders, this.cor20.Resources.Data, false);
				HexSpan? snSpan = this.Read(peHeaders, this.cor20.StrongNameSignature.Data, false);
				this.ReadDotNetMetadataHeader(peHeaders, mdSpan);
				this.ReadStrongNameSignature(peHeaders, snSpan);
			}
			else
			{
				this.ReadDotNetMetadataHeader(this.file.Span);
			}
			if (this.mdHeader != null && this.dotNetHeaps != null)
			{
				this.dotNetMetadataHeaders = new DotNetMetadataHeadersImpl(this.metadataSpan, this.mdHeader, this.dotNetHeaps);
			}
			if (peHeaders != null && this.cor20 != null)
			{
				HexBufferFile hexBufferFile = this.file;
				PeHeaders peHeaders2 = peHeaders;
				DotNetMetadataHeaders dotNetMetadataHeaders = this.dotNetMetadataHeaders;
				this.dotNetMethodProvider = new DotNetMethodProviderImpl(hexBufferFile, peHeaders2, (dotNetMetadataHeaders != null) ? dotNetMetadataHeaders.TablesStream : null);
				this.dotNetResourceProvider = new DotNetResourceProviderImpl(this.file, peHeaders, this.dotNetMetadataHeaders, resourcesSpan);
				this.dotNetHeaders = new DotNetHeadersImpl(peHeaders, this.cor20, this.dotNetMetadataHeaders, this.strongNameSignature, this.dotNetMethodProvider, this.dotNetResourceProvider);
			}
			return this.cor20 != null || !this.metadataSpan.IsEmpty;
		}

		// Token: 0x0600216B RID: 8555 RVA: 0x000865AC File Offset: 0x000847AC
		private HexSpan? Read(PeHeaders peHeaders, DataDirectoryData dir, bool allowZeroSize)
		{
			uint rva = dir.VirtualAddress.Data.ReadValue();
			uint size = dir.Size.Data.ReadValue();
			if (rva == 0U || (!allowZeroSize && size == 0U))
			{
				return null;
			}
			HexPosition position = peHeaders.RvaToBufferPosition(rva);
			HexPosition end = position + size;
			if (end > HexPosition.MaxEndPosition)
			{
				return null;
			}
			HexSpan span = HexSpan.FromBounds(position, end);
			if (!this.file.Span.Contains(span))
			{
				return null;
			}
			return new HexSpan?(span);
		}

		// Token: 0x0600216C RID: 8556 RVA: 0x00086650 File Offset: 0x00084850
		private void ReadDotNetMetadataHeader(PeHeaders peHeaders, HexSpan? dir)
		{
			if (dir == null)
			{
				return;
			}
			this.ReadDotNetMetadataHeader(HexSpan.FromBounds(dir.Value.Start, this.file.Span.End));
		}

		// Token: 0x0600216D RID: 8557 RVA: 0x00086694 File Offset: 0x00084894
		private void ReadDotNetMetadataHeader(HexSpan span)
		{
			DotNetMetadataHeaderReader mdReader = DotNetMetadataHeaderReader.TryCreate(this.file, span);
			if (mdReader == null)
			{
				return;
			}
			this.mdHeader = DotNetMetadataHeaderDataImpl.TryCreate(this.file, mdReader.MetadataHeaderSpan, (int)mdReader.VersionStringSpan.Length.ToUInt64(), mdReader.StorageStreamHeaders);
			if (this.mdHeader == null)
			{
				return;
			}
			this.metadataSpan = mdReader.MetadataSpan;
			DotNetHeapsReader dnReader = new DotNetHeapsReader(this.file, this.mdHeader, mdReader.StorageStreamHeaders);
			if (dnReader.Read())
			{
				this.dotNetHeaps = dnReader.Streams;
			}
		}

		// Token: 0x0600216E RID: 8558 RVA: 0x00086727 File Offset: 0x00084927
		private void ReadStrongNameSignature(PeHeaders peHeaders, HexSpan? span)
		{
			if (span == null)
			{
				return;
			}
			this.strongNameSignature = ArrayData.CreateVirtualByteArray(new HexBufferSpan(this.file.Buffer, span.Value), "STRONGNAMESIGNATURE");
		}

		// Token: 0x0600216F RID: 8559 RVA: 0x0008675C File Offset: 0x0008495C
		public override ComplexData GetStructure(HexPosition position)
		{
			DotNetCor20Data cor20 = this.cor20;
			if (cor20 != null)
			{
				if (cor20.Span.Span.Contains(position))
				{
					return cor20;
				}
				VirtualArrayData<ByteData> virtualArrayData = this.strongNameSignature;
				if (virtualArrayData != null && virtualArrayData.Span.Span.Contains(position))
				{
					return this.strongNameSignature;
				}
				DotNetMethodProvider dotNetMethodProvider = this.dotNetMethodProvider;
				DotNetMethodBody body = (dotNetMethodProvider != null) ? dotNetMethodProvider.GetMethodBody(position) : null;
				if (body != null)
				{
					return body;
				}
				DotNetResourceProvider dotNetResourceProvider = this.dotNetResourceProvider;
				DotNetEmbeddedResource resource = (dotNetResourceProvider != null) ? dotNetResourceProvider.GetResource(position) : null;
				if (resource != null)
				{
					return resource;
				}
			}
			if (!this.metadataSpan.Contains(position))
			{
				return null;
			}
			DotNetMetadataHeaderData dotNetMetadataHeaderData = this.mdHeader;
			if (dotNetMetadataHeaderData != null && dotNetMetadataHeaderData.Span.Span.Contains(position))
			{
				return this.mdHeader;
			}
			DotNetMetadataHeaders dotNetMetadataHeaders = this.dotNetMetadataHeaders;
			if (dotNetMetadataHeaders == null)
			{
				return null;
			}
			return dotNetMetadataHeaders.GetStructure(position);
		}

		// Token: 0x06002170 RID: 8560 RVA: 0x00086840 File Offset: 0x00084A40
		public override ComplexData GetStructure(string id)
		{
			if (id == "Cor20")
			{
				return this.cor20;
			}
			if (id == "MetadataHeader")
			{
				return this.mdHeader;
			}
			if (!(id == "StrongNameSignature"))
			{
				return null;
			}
			return this.strongNameSignature;
		}

		// Token: 0x06002171 RID: 8561 RVA: 0x0008688C File Offset: 0x00084A8C
		public override THeader GetHeaders<THeader>()
		{
			THeader result;
			if ((result = (this.dotNetMetadataHeaders as THeader)) == null && (result = (this.dotNetHeaders as THeader)) == null && (result = (this.dotNetMethodProvider as THeader)) == null)
			{
				result = (this.dotNetResourceProvider as THeader);
			}
			return result;
		}

		// Token: 0x04000CC0 RID: 3264
		private readonly HexBufferFile file;

		// Token: 0x04000CC1 RID: 3265
		private DotNetCor20Data cor20;

		// Token: 0x04000CC2 RID: 3266
		private DotNetMetadataHeaderData mdHeader;

		// Token: 0x04000CC3 RID: 3267
		private HexSpan metadataSpan;

		// Token: 0x04000CC4 RID: 3268
		private DotNetHeap[] dotNetHeaps;

		// Token: 0x04000CC5 RID: 3269
		private DotNetMetadataHeaders dotNetMetadataHeaders;

		// Token: 0x04000CC6 RID: 3270
		private DotNetHeaders dotNetHeaders;

		// Token: 0x04000CC7 RID: 3271
		private VirtualArrayData<ByteData> strongNameSignature;

		// Token: 0x04000CC8 RID: 3272
		private DotNetMethodProvider dotNetMethodProvider;

		// Token: 0x04000CC9 RID: 3273
		private DotNetResourceProvider dotNetResourceProvider;
	}
}
