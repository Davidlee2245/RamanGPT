using System;
using System.Collections.Generic;
using System.Linq;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.Files
{
	// Token: 0x020003A3 RID: 931
	internal sealed class HexBufferFileImpl : HexBufferFile
	{
		// Token: 0x1700093D RID: 2365
		// (get) Token: 0x06001F9E RID: 8094 RVA: 0x0007BC1B File Offset: 0x00079E1B
		public override HexBufferFile ParentFile { get; }

		// Token: 0x14000098 RID: 152
		// (add) Token: 0x06001F9F RID: 8095 RVA: 0x0007BC24 File Offset: 0x00079E24
		// (remove) Token: 0x06001FA0 RID: 8096 RVA: 0x0007BC5C File Offset: 0x00079E5C
		public override event EventHandler<BufferFilesAddedEventArgs> BufferFilesAdded;

		// Token: 0x1700093E RID: 2366
		// (get) Token: 0x06001FA1 RID: 8097 RVA: 0x0007BC91 File Offset: 0x00079E91
		public override bool IsRemoved
		{
			get
			{
				return this.isRemoved;
			}
		}

		// Token: 0x14000099 RID: 153
		// (add) Token: 0x06001FA2 RID: 8098 RVA: 0x0007BC9C File Offset: 0x00079E9C
		// (remove) Token: 0x06001FA3 RID: 8099 RVA: 0x0007BCD4 File Offset: 0x00079ED4
		public override event EventHandler Removed;

		// Token: 0x1700093F RID: 2367
		// (get) Token: 0x06001FA4 RID: 8100 RVA: 0x0007BD09 File Offset: 0x00079F09
		public override bool IsStructuresInitialized
		{
			get
			{
				return this.isStructuresInitialized;
			}
		}

		// Token: 0x1400009A RID: 154
		// (add) Token: 0x06001FA5 RID: 8101 RVA: 0x0007BD14 File Offset: 0x00079F14
		// (remove) Token: 0x06001FA6 RID: 8102 RVA: 0x0007BD4C File Offset: 0x00079F4C
		public override event EventHandler StructuresInitialized;

		// Token: 0x17000940 RID: 2368
		// (get) Token: 0x06001FA7 RID: 8103 RVA: 0x0007BD81 File Offset: 0x00079F81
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

		// Token: 0x06001FA8 RID: 8104 RVA: 0x0007BD94 File Offset: 0x00079F94
		public HexBufferFileImpl(HexBufferFile parentFile, Lazy<StructureProviderFactory, IOrderable>[] structureProviderFactories, Lazy<BufferFileHeadersProviderFactory>[] bufferFileHeadersProviderFactories, HexBuffer buffer, HexSpan span, string name, string filename, string[] tags) : base(buffer, span, name, filename, tags)
		{
			if (parentFile != null && !parentFile.Span.Contains(span))
			{
				throw new ArgumentOutOfRangeException("span");
			}
			this.ParentFile = parentFile;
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

		// Token: 0x06001FA9 RID: 8105 RVA: 0x0007BE10 File Offset: 0x0007A010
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
				if (!base.Span.Contains(opts.Span))
				{
					throw new ArgumentOutOfRangeException();
				}
				newFiles[i] = new HexBufferFileImpl(this, this.structureProviderFactories, this.bufferFileHeadersProviderFactories, base.Buffer, opts.Span, opts.Name, opts.Filename, opts.Tags);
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

		// Token: 0x06001FAA RID: 8106 RVA: 0x0007BF00 File Offset: 0x0007A100
		public override HexBufferFile GetFile(HexPosition position, bool checkNestedFiles)
		{
			HexBufferFileImpl file = this.files.FindData(position);
			if (file == null || !checkNestedFiles)
			{
				return file;
			}
			return file.GetFile(position, checkNestedFiles) ?? file;
		}

		// Token: 0x06001FAB RID: 8107 RVA: 0x0007BF30 File Offset: 0x0007A130
		private void CreateStructureProviders(bool initialize)
		{
			if (this.structureProviders == null)
			{
				List<StructureProvider> list = new List<StructureProvider>(this.structureProviderFactories.Length);
				Lazy<StructureProviderFactory, IOrderable>[] array = this.structureProviderFactories;
				for (int i = 0; i < array.Length; i++)
				{
					StructureProvider provider = array[i].Value.Create(this);
					if (provider != null)
					{
						list.Add(provider);
					}
				}
				this.structureProviders = list.ToArray();
			}
			if (initialize && !this.isStructuresInitialized && !this.isInitializing)
			{
				this.isInitializing = true;
				List<StructureProvider> list2 = new List<StructureProvider>(this.structureProviders.Length);
				foreach (StructureProvider provider2 in this.structureProviders)
				{
					if (provider2.Initialize())
					{
						list2.Add(provider2);
					}
				}
				this.structureProviders = list2.ToArray();
				this.isStructuresInitialized = true;
				EventHandler structuresInitialized = this.StructuresInitialized;
				if (structuresInitialized != null)
				{
					structuresInitialized(this, EventArgs.Empty);
				}
				this.isInitializing = false;
			}
		}

		// Token: 0x06001FAC RID: 8108 RVA: 0x0007C01C File Offset: 0x0007A21C
		public override FileAndStructure? GetFileAndStructure(HexPosition position, bool checkNestedFiles)
		{
			this.CreateStructureProviders(true);
			if (checkNestedFiles && this.files.Count != 0)
			{
				HexBufferFileImpl hexBufferFileImpl = this.files.FindData(position);
				FileAndStructure? info = (hexBufferFileImpl != null) ? hexBufferFileImpl.GetFileAndStructure(position, checkNestedFiles) : null;
				if (info != null)
				{
					return info;
				}
			}
			StructureProvider[] array = this.structureProviders;
			for (int i = 0; i < array.Length; i++)
			{
				ComplexData structure = array[i].GetStructure(position);
				if (structure != null)
				{
					return new FileAndStructure?(new FileAndStructure(this, structure));
				}
			}
			return null;
		}

		// Token: 0x06001FAD RID: 8109 RVA: 0x0007C0AC File Offset: 0x0007A2AC
		public override ComplexData GetStructure(string id)
		{
			this.CreateStructureProviders(true);
			StructureProvider[] array = this.structureProviders;
			for (int i = 0; i < array.Length; i++)
			{
				ComplexData structure = array[i].GetStructure(id);
				if (structure != null)
				{
					return structure;
				}
			}
			return null;
		}

		// Token: 0x06001FAE RID: 8110 RVA: 0x0007C0E8 File Offset: 0x0007A2E8
		public override THeaders GetHeaders<THeaders>()
		{
			if (this.bufferFileHeadersProviders == null)
			{
				this.CreateStructureProviders(true);
				List<BufferFileHeadersProvider> list = new List<BufferFileHeadersProvider>(this.bufferFileHeadersProviderFactories.Length);
				Lazy<BufferFileHeadersProviderFactory>[] array = this.bufferFileHeadersProviderFactories;
				for (int i = 0; i < array.Length; i++)
				{
					BufferFileHeadersProvider provider = array[i].Value.Create(this);
					if (provider != null)
					{
						list.Add(provider);
					}
				}
				this.bufferFileHeadersProviders = list.ToArray();
			}
			StructureProvider[] array2 = this.structureProviders;
			for (int i = 0; i < array2.Length; i++)
			{
				THeaders headers = array2[i].GetHeaders<THeaders>();
				if (headers != null)
				{
					return headers;
				}
			}
			BufferFileHeadersProvider[] array3 = this.bufferFileHeadersProviders;
			for (int i = 0; i < array3.Length; i++)
			{
				THeaders headers2 = array3[i].GetHeaders<THeaders>();
				if (headers2 != null)
				{
					return headers2;
				}
			}
			return default(THeaders);
		}

		// Token: 0x06001FAF RID: 8111 RVA: 0x0007C1B4 File Offset: 0x0007A3B4
		internal void RaiseRemoved()
		{
			if (this.isRemoved)
			{
				throw new InvalidOperationException();
			}
			this.isRemoved = true;
			EventHandler removed = this.Removed;
			if (removed != null)
			{
				removed(this, EventArgs.Empty);
			}
			foreach (SpanData<HexBufferFileImpl> file in this.files.Remove(new HexSpan[]
			{
				base.Span
			}))
			{
				file.Data.RaiseRemoved();
			}
		}

		// Token: 0x04000BB3 RID: 2995
		private readonly Lazy<StructureProviderFactory, IOrderable>[] structureProviderFactories;

		// Token: 0x04000BB4 RID: 2996
		private readonly Lazy<BufferFileHeadersProviderFactory>[] bufferFileHeadersProviderFactories;

		// Token: 0x04000BB5 RID: 2997
		private readonly SpanDataCollection<HexBufferFileImpl> files;

		// Token: 0x04000BB6 RID: 2998
		private StructureProvider[] structureProviders;

		// Token: 0x04000BB7 RID: 2999
		private BufferFileHeadersProvider[] bufferFileHeadersProviders;

		// Token: 0x04000BB8 RID: 3000
		private bool isInitializing;

		// Token: 0x04000BB9 RID: 3001
		private bool isStructuresInitialized;

		// Token: 0x04000BBA RID: 3002
		private bool isRemoved;
	}
}
