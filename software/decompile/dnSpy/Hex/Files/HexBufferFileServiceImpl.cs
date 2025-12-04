using System;
using System.Collections.Generic;
using System.Linq;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.Files
{
	// Token: 0x020003A5 RID: 933
	internal sealed class HexBufferFileServiceImpl : HexBufferFileService
	{
		// Token: 0x1400009C RID: 156
		// (add) Token: 0x06001FB4 RID: 8116 RVA: 0x0007C33C File Offset: 0x0007A53C
		// (remove) Token: 0x06001FB5 RID: 8117 RVA: 0x0007C374 File Offset: 0x0007A574
		public override event EventHandler<BufferFilesAddedEventArgs> BufferFilesAdded;

		// Token: 0x1400009D RID: 157
		// (add) Token: 0x06001FB6 RID: 8118 RVA: 0x0007C3AC File Offset: 0x0007A5AC
		// (remove) Token: 0x06001FB7 RID: 8119 RVA: 0x0007C3E4 File Offset: 0x0007A5E4
		public override event EventHandler<BufferFilesRemovedEventArgs> BufferFilesRemoved;

		// Token: 0x17000941 RID: 2369
		// (get) Token: 0x06001FB8 RID: 8120 RVA: 0x0007C419 File Offset: 0x0007A619
		public override HexBuffer Buffer
		{
			get
			{
				return this.buffer;
			}
		}

		// Token: 0x17000942 RID: 2370
		// (get) Token: 0x06001FB9 RID: 8121 RVA: 0x0007C421 File Offset: 0x0007A621
		public override IEnumerable<HexBufferFile> Files
		{
			get
			{
				if (this.files.Count == 0)
				{
					yield break;
				}
				int index = (this.GetHashCode() & int.MaxValue) % this.files.Count;
				int num;
				for (int i = this.files.Count - 1; i >= 0; i = num - 1)
				{
					yield return this.files[(index + i) % this.files.Count].Data;
					num = i;
				}
				yield break;
			}
		}

		// Token: 0x06001FBA RID: 8122 RVA: 0x0007C434 File Offset: 0x0007A634
		public HexBufferFileServiceImpl(HexBuffer buffer, Lazy<StructureProviderFactory, IOrderable>[] structureProviderFactories, Lazy<BufferFileHeadersProviderFactory>[] bufferFileHeadersProviderFactories)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			this.buffer = buffer;
			if (structureProviderFactories == null)
			{
				throw new ArgumentNullException("structureProviderFactories");
			}
			this.structureProviderFactories = structureProviderFactories;
			if (bufferFileHeadersProviderFactories == null)
			{
				throw new ArgumentNullException("bufferFileHeadersProviderFactories");
			}
			this.bufferFileHeadersProviderFactories = bufferFileHeadersProviderFactories;
			this.files = new SpanDataCollection<HexBufferFileImpl>();
		}

		// Token: 0x06001FBB RID: 8123 RVA: 0x0007C494 File Offset: 0x0007A694
		public override HexBufferFile[] CreateFiles(params BufferFileOptions[] options)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			HexBufferFileImpl[] newFiles = new HexBufferFileImpl[options.Length];
			for (int i = 0; i < newFiles.Length; i++)
			{
				BufferFileOptions opts = options[i];
				if (opts.IsDefault)
				{
					throw new ArgumentException();
				}
				newFiles[i] = new HexBufferFileImpl(null, this.structureProviderFactories, this.bufferFileHeadersProviderFactories, this.buffer, opts.Span, opts.Name, opts.Filename, opts.Tags);
			}
			this.files.Add(from a in newFiles
			select new SpanData<HexBufferFileImpl>(a.Span, a));
			EventHandler<BufferFilesAddedEventArgs> bufferFilesAdded = this.BufferFilesAdded;
			if (bufferFilesAdded != null)
			{
				HexBufferFile[] array = newFiles;
				bufferFilesAdded(this, new BufferFilesAddedEventArgs(array));
			}
			return newFiles;
		}

		// Token: 0x06001FBC RID: 8124 RVA: 0x0007C561 File Offset: 0x0007A761
		public override void RemoveFiles(HexSpan span)
		{
			this.RaiseRemovedFiles(this.files.Remove(new HexSpan[]
			{
				span
			}));
		}

		// Token: 0x06001FBD RID: 8125 RVA: 0x0007C582 File Offset: 0x0007A782
		public override void RemoveFile(HexBufferFile file)
		{
			if (file == null)
			{
				throw new ArgumentNullException("file");
			}
			this.RaiseRemovedFiles(this.files.Remove(new HexSpan[]
			{
				file.Span
			}).ToArray<SpanData<HexBufferFileImpl>>());
		}

		// Token: 0x06001FBE RID: 8126 RVA: 0x0007C5BC File Offset: 0x0007A7BC
		public override void RemoveFiles(IEnumerable<HexBufferFile> files)
		{
			if (files == null)
			{
				throw new ArgumentNullException("files");
			}
			this.RaiseRemovedFiles(this.files.Remove((from a in files
			select a.Span).ToArray<HexSpan>()));
		}

		// Token: 0x06001FBF RID: 8127 RVA: 0x0007C614 File Offset: 0x0007A814
		private void RaiseRemovedFiles(SpanData<HexBufferFileImpl>[] files)
		{
			if (files.Length == 0)
			{
				return;
			}
			foreach (SpanData<HexBufferFileImpl> file in files)
			{
				file.Data.RaiseRemoved();
			}
			EventHandler<BufferFilesRemovedEventArgs> bufferFilesRemoved = this.BufferFilesRemoved;
			if (bufferFilesRemoved == null)
			{
				return;
			}
			HexBufferFile[] array = (from a in files
			select a.Data).ToArray<HexBufferFileImpl>();
			bufferFilesRemoved(this, new BufferFilesRemovedEventArgs(array));
		}

		// Token: 0x06001FC0 RID: 8128 RVA: 0x0007C68C File Offset: 0x0007A88C
		public override HexBufferFile GetFile(HexPosition position, bool checkNestedFiles)
		{
			HexBufferFileImpl file = this.files.FindData(position);
			if (file == null || !checkNestedFiles)
			{
				return file;
			}
			return file.GetFile(position, checkNestedFiles) ?? file;
		}

		// Token: 0x04000BC0 RID: 3008
		private readonly HexBuffer buffer;

		// Token: 0x04000BC1 RID: 3009
		private readonly Lazy<StructureProviderFactory, IOrderable>[] structureProviderFactories;

		// Token: 0x04000BC2 RID: 3010
		private readonly Lazy<BufferFileHeadersProviderFactory>[] bufferFileHeadersProviderFactories;

		// Token: 0x04000BC3 RID: 3011
		private readonly SpanDataCollection<HexBufferFileImpl> files;
	}
}
