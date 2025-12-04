using System;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.PE;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.Files.PE
{
	// Token: 0x020003BB RID: 955
	internal sealed class PeStructureProvider : StructureProvider
	{
		// Token: 0x060020BA RID: 8378 RVA: 0x0008136A File Offset: 0x0007F56A
		public PeStructureProvider(HexBufferFile file, Lazy<PeFileLayoutProvider, IOrderable>[] peFileLayoutProviders)
		{
			if (file == null)
			{
				throw new ArgumentNullException("file");
			}
			this.file = file;
			if (peFileLayoutProviders == null)
			{
				throw new ArgumentNullException("peFileLayoutProviders");
			}
			this.peFileLayoutProviders = peFileLayoutProviders;
		}

		// Token: 0x060020BB RID: 8379 RVA: 0x000813A0 File Offset: 0x0007F5A0
		public override bool Initialize()
		{
			PeHeadersReader reader = new PeHeadersReader(this.file, this.peFileLayoutProviders);
			if (reader.Read())
			{
				this.peHeadersImpl = new PeHeadersImpl(reader, this.file.Span);
				this.peHeadersSpan = this.GetSpan(new HexSpan[]
				{
					this.peHeadersImpl.DosHeader.Span.Span,
					this.peHeadersImpl.FileHeader.Span.Span,
					this.peHeadersImpl.OptionalHeader.Span.Span,
					this.peHeadersImpl.Sections.Span.Span
				});
			}
			return this.peHeadersImpl != null;
		}

		// Token: 0x060020BC RID: 8380 RVA: 0x00081478 File Offset: 0x0007F678
		private HexSpan GetSpan(params HexSpan[] spans)
		{
			HexPosition start = HexPosition.MaxEndPosition;
			HexPosition end = HexPosition.Zero;
			foreach (HexSpan span in spans)
			{
				if (span.Start < start)
				{
					start = span.Start;
				}
				if (span.End > end)
				{
					end = span.End;
				}
			}
			if (start < end)
			{
				return HexSpan.FromBounds(start, end);
			}
			return default(HexSpan);
		}

		// Token: 0x060020BD RID: 8381 RVA: 0x000814F4 File Offset: 0x0007F6F4
		public override ComplexData GetStructure(HexPosition position)
		{
			if (!this.peHeadersSpan.Contains(position))
			{
				return null;
			}
			PeHeadersImpl peHeaders = this.peHeadersImpl;
			if (peHeaders == null)
			{
				return null;
			}
			if (peHeaders.DosHeader.Span.Span.Contains(position))
			{
				return peHeaders.DosHeader;
			}
			if (peHeaders.FileHeader.Span.Span.Contains(position))
			{
				return peHeaders.FileHeader;
			}
			if (peHeaders.OptionalHeader.Span.Span.Contains(position))
			{
				return peHeaders.OptionalHeader;
			}
			if (peHeaders.Sections.Span.Span.Contains(position))
			{
				return peHeaders.Sections;
			}
			return null;
		}

		// Token: 0x060020BE RID: 8382 RVA: 0x000815B4 File Offset: 0x0007F7B4
		public override ComplexData GetStructure(string id)
		{
			PeHeadersImpl peHeaders = this.peHeadersImpl;
			if (peHeaders == null)
			{
				return null;
			}
			if (id == "PeDosHeader")
			{
				return peHeaders.DosHeader;
			}
			if (id == "PeFileHeader")
			{
				return peHeaders.FileHeader;
			}
			if (id == "PeOptionalHeader")
			{
				return peHeaders.OptionalHeader;
			}
			if (!(id == "PeSections"))
			{
				return null;
			}
			return peHeaders.Sections;
		}

		// Token: 0x060020BF RID: 8383 RVA: 0x00081620 File Offset: 0x0007F820
		public override THeader GetHeaders<THeader>()
		{
			return this.peHeadersImpl as THeader;
		}

		// Token: 0x04000C59 RID: 3161
		private readonly HexBufferFile file;

		// Token: 0x04000C5A RID: 3162
		private readonly Lazy<PeFileLayoutProvider, IOrderable>[] peFileLayoutProviders;

		// Token: 0x04000C5B RID: 3163
		private PeHeadersImpl peHeadersImpl;

		// Token: 0x04000C5C RID: 3164
		private HexSpan peHeadersSpan;
	}
}
