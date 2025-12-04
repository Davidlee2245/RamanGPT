using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using dnlib.IO;
using dnlib.PE;

namespace dnlib.DotNet.Writer
{
	// Token: 0x0200017E RID: 382
	internal sealed class ManagedExportsWriter
	{
		// Token: 0x17000697 RID: 1687
		// (get) Token: 0x06001427 RID: 5159 RVA: 0x00036348 File Offset: 0x00034548
		private bool Is64Bit
		{
			get
			{
				return this.machine.Is64Bit();
			}
		}

		// Token: 0x17000698 RID: 1688
		// (get) Token: 0x06001428 RID: 5160 RVA: 0x00036355 File Offset: 0x00034555
		private FileOffset ExportDirOffset
		{
			get
			{
				return this.sdataChunk.FileOffset + this.exportDirOffset;
			}
		}

		// Token: 0x17000699 RID: 1689
		// (get) Token: 0x06001429 RID: 5161 RVA: 0x00036369 File Offset: 0x00034569
		private RVA ExportDirRVA
		{
			get
			{
				return this.sdataChunk.RVA + this.exportDirOffset;
			}
		}

		// Token: 0x1700069A RID: 1690
		// (get) Token: 0x0600142A RID: 5162 RVA: 0x0003637D File Offset: 0x0003457D
		private uint ExportDirSize
		{
			get
			{
				return 40U;
			}
		}

		// Token: 0x1700069B RID: 1691
		// (get) Token: 0x0600142B RID: 5163 RVA: 0x00036381 File Offset: 0x00034581
		internal bool HasExports
		{
			get
			{
				return this.vtables.Count != 0;
			}
		}

		// Token: 0x0600142C RID: 5164 RVA: 0x00036394 File Offset: 0x00034594
		public ManagedExportsWriter(string moduleName, Machine machine, RelocDirectory relocDirectory, Metadata metadata, PEHeaders peHeaders, Action<string, object[]> logError)
		{
			this.moduleName = moduleName;
			this.machine = machine;
			this.relocDirectory = relocDirectory;
			this.metadata = metadata;
			this.peHeaders = peHeaders;
			this.logError = logError;
			this.vtableFixups = new ManagedExportsWriter.VtableFixupsChunk(this);
			this.stubsChunk = new ManagedExportsWriter.StubsChunk(this);
			this.sdataChunk = new ManagedExportsWriter.SdataChunk(this);
			this.exportDir = new ManagedExportsWriter.ExportDir(this);
			this.vtables = new List<ManagedExportsWriter.VTableInfo>();
			this.allMethodInfos = new List<ManagedExportsWriter.MethodInfo>();
			this.sortedOrdinalMethodInfos = new List<ManagedExportsWriter.MethodInfo>();
			this.sortedNameMethodInfos = new List<ManagedExportsWriter.MethodInfo>();
			CpuArch.TryGetCpuArch(machine, out this.cpuArch);
		}

		// Token: 0x0600142D RID: 5165 RVA: 0x0003643D File Offset: 0x0003463D
		internal void AddTextChunks(PESection textSection)
		{
			textSection.Add(this.vtableFixups, 4U);
			if (this.cpuArch != null)
			{
				textSection.Add(this.stubsChunk, this.cpuArch.GetStubAlignment(StubType.Export));
			}
		}

		// Token: 0x0600142E RID: 5166 RVA: 0x0003646C File Offset: 0x0003466C
		internal void AddSdataChunks(PESection sdataSection)
		{
			sdataSection.Add(this.sdataChunk, 8U);
		}

		// Token: 0x0600142F RID: 5167 RVA: 0x0003647B File Offset: 0x0003467B
		internal void InitializeChunkProperties()
		{
			if (this.allMethodInfos.Count == 0)
			{
				return;
			}
			this.peHeaders.ExportDirectory = this.exportDir;
			this.peHeaders.ImageCor20Header.VtableFixups = this.vtableFixups;
		}

		// Token: 0x06001430 RID: 5168 RVA: 0x000364B4 File Offset: 0x000346B4
		internal void AddExportedMethods(List<MethodDef> methods, uint timestamp)
		{
			if (methods.Count == 0)
			{
				return;
			}
			if (this.cpuArch == null)
			{
				this.logError("The module has exported methods but the CPU architecture isn't supported: {0} (0x{1:X4})", new object[]
				{
					this.machine,
					(ushort)this.machine
				});
				return;
			}
			if (methods.Count > 65536)
			{
				this.logError("Too many methods have been exported. No more than 2^16 methods can be exported. Number of exported methods: {0}", new object[]
				{
					methods.Count
				});
				return;
			}
			this.Initialize(methods, timestamp);
		}

		// Token: 0x06001431 RID: 5169 RVA: 0x00036540 File Offset: 0x00034740
		private void Initialize(List<MethodDef> methods, uint timestamp)
		{
			Dictionary<int, List<ManagedExportsWriter.VTableInfo>> dictionary = new Dictionary<int, List<ManagedExportsWriter.VTableInfo>>();
			VTableFlags vtableFlags = this.Is64Bit ? VTableFlags.Bit64 : VTableFlags.Bit32;
			uint num = 0U;
			uint stubAlignment = this.cpuArch.GetStubAlignment(StubType.Export);
			uint stubCodeOffset = this.cpuArch.GetStubCodeOffset(StubType.Export);
			uint stubSize = this.cpuArch.GetStubSize(StubType.Export);
			foreach (MethodDef methodDef in methods)
			{
				MethodExportInfo exportInfo = methodDef.ExportInfo;
				if (exportInfo != null)
				{
					VTableFlags vtableFlags2 = vtableFlags;
					if ((exportInfo.Options & MethodExportInfoOptions.FromUnmanaged) != MethodExportInfoOptions.None)
					{
						vtableFlags2 |= VTableFlags.FromUnmanaged;
					}
					if ((exportInfo.Options & MethodExportInfoOptions.FromUnmanagedRetainAppDomain) != MethodExportInfoOptions.None)
					{
						vtableFlags2 |= VTableFlags.FromUnmanagedRetainAppDomain;
					}
					if ((exportInfo.Options & MethodExportInfoOptions.CallMostDerived) != MethodExportInfoOptions.None)
					{
						vtableFlags2 |= VTableFlags.CallMostDerived;
					}
					List<ManagedExportsWriter.VTableInfo> list;
					if (!dictionary.TryGetValue((int)vtableFlags2, out list))
					{
						dictionary.Add((int)vtableFlags2, list = new List<ManagedExportsWriter.VTableInfo>());
					}
					if (list.Count == 0 || list[list.Count - 1].Methods.Count >= 65535)
					{
						list.Add(new ManagedExportsWriter.VTableInfo(vtableFlags2));
					}
					ManagedExportsWriter.MethodInfo item = new ManagedExportsWriter.MethodInfo(methodDef, num + stubCodeOffset);
					this.allMethodInfos.Add(item);
					list[list.Count - 1].Methods.Add(item);
					num = (num + stubSize + stubAlignment - 1U & ~(stubAlignment - 1U));
				}
			}
			foreach (KeyValuePair<int, List<ManagedExportsWriter.VTableInfo>> keyValuePair in dictionary)
			{
				this.vtables.AddRange(keyValuePair.Value);
			}
			this.WriteSdataBlob(timestamp);
			this.vtableFixups.length = (uint)(this.vtables.Count * 8);
			this.stubsChunk.length = num;
			this.sdataChunk.length = (uint)this.sdataBytesInfo.Data.Length;
			uint num2 = 0U;
			foreach (ManagedExportsWriter.MethodInfo methodInfo in this.allMethodInfos)
			{
				uint num3 = methodInfo.StubChunkOffset - stubCodeOffset;
				if (num2 != num3)
				{
					throw new InvalidOperationException();
				}
				this.cpuArch.WriteStubRelocs(StubType.Export, this.relocDirectory, this.stubsChunk, num3);
				num2 = (num3 + stubSize + stubAlignment - 1U & ~(stubAlignment - 1U));
			}
			if (num2 != num)
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x06001432 RID: 5170 RVA: 0x000367C4 File Offset: 0x000349C4
		private void WriteSdataBlob(uint timestamp)
		{
			MemoryStream memoryStream = new MemoryStream();
			DataWriter dataWriter = new DataWriter(memoryStream);
			foreach (ManagedExportsWriter.VTableInfo vtableInfo in this.vtables)
			{
				vtableInfo.SdataChunkOffset = (uint)dataWriter.Position;
				foreach (ManagedExportsWriter.MethodInfo methodInfo in vtableInfo.Methods)
				{
					methodInfo.ManagedVtblOffset = (uint)dataWriter.Position;
					dataWriter.WriteUInt32(100663296U + this.metadata.GetRid(methodInfo.Method));
					if ((vtableInfo.Flags & VTableFlags.Bit64) != (VTableFlags)0)
					{
						dataWriter.WriteUInt32(0U);
					}
				}
			}
			ManagedExportsWriter.NamesBlob namesBlob = new ManagedExportsWriter.NamesBlob(false);
			int num = 0;
			foreach (ManagedExportsWriter.MethodInfo methodInfo2 in this.allMethodInfos)
			{
				MethodExportInfo exportInfo = methodInfo2.Method.ExportInfo;
				string text = exportInfo.Name;
				if (text == null)
				{
					if (exportInfo.Ordinal != null)
					{
						this.sortedOrdinalMethodInfos.Add(methodInfo2);
						continue;
					}
					text = methodInfo2.Method.Name;
				}
				if (string.IsNullOrEmpty(text))
				{
					this.logError("Exported method name is null or empty, method: {0} (0x{1:X8})", new object[]
					{
						methodInfo2.Method,
						methodInfo2.Method.MDToken.Raw
					});
				}
				else
				{
					methodInfo2.NameOffset = namesBlob.GetMethodNameOffset(text, out methodInfo2.NameBytes);
					methodInfo2.NameIndex = num++;
					this.sortedNameMethodInfos.Add(methodInfo2);
				}
			}
			this.sdataBytesInfo.MethodNameOffsets = namesBlob.GetMethodNameOffsets();
			this.sdataBytesInfo.moduleNameOffset = namesBlob.GetOtherNameOffset(this.moduleName);
			this.sortedOrdinalMethodInfos.Sort((ManagedExportsWriter.MethodInfo a, ManagedExportsWriter.MethodInfo b) => a.Method.ExportInfo.Ordinal.Value.CompareTo(b.Method.ExportInfo.Ordinal.Value));
			this.sortedNameMethodInfos.Sort((ManagedExportsWriter.MethodInfo a, ManagedExportsWriter.MethodInfo b) => ManagedExportsWriter.CompareTo(a.NameBytes, b.NameBytes));
			int num2;
			int num3;
			if (this.sortedOrdinalMethodInfos.Count == 0)
			{
				num2 = 0;
				num3 = 0;
			}
			else
			{
				num2 = (int)this.sortedOrdinalMethodInfos[0].Method.ExportInfo.Ordinal.Value;
				num3 = (int)(this.sortedOrdinalMethodInfos[this.sortedOrdinalMethodInfos.Count - 1].Method.ExportInfo.Ordinal.Value + 1);
			}
			int num4 = num3 - num2;
			int num5 = 0;
			for (int i = 0; i < this.sortedOrdinalMethodInfos.Count; i++)
			{
				int num6 = (int)this.sortedOrdinalMethodInfos[i].Method.ExportInfo.Ordinal.Value - num2;
				this.sortedOrdinalMethodInfos[i].FunctionIndex = num6;
				num5 = num6;
			}
			for (int j = 0; j < this.sortedNameMethodInfos.Count; j++)
			{
				num5 = num4 + j;
				this.sortedNameMethodInfos[j].FunctionIndex = num5;
			}
			int num7 = num5 + 1;
			if (num7 > 65536)
			{
				this.logError("Exported function array is too big", Array2.Empty<object>());
				return;
			}
			this.exportDirOffset = (uint)dataWriter.Position;
			dataWriter.WriteUInt32(0U);
			dataWriter.WriteUInt32(timestamp);
			dataWriter.WriteUInt32(0U);
			this.sdataBytesInfo.exportDirModuleNameStreamOffset = (uint)dataWriter.Position;
			dataWriter.WriteUInt32(0U);
			dataWriter.WriteInt32(num2);
			dataWriter.WriteUInt32((uint)num7);
			dataWriter.WriteInt32(this.sdataBytesInfo.MethodNameOffsets.Length);
			this.sdataBytesInfo.exportDirAddressOfFunctionsStreamOffset = (uint)dataWriter.Position;
			dataWriter.WriteUInt32(0U);
			dataWriter.WriteUInt32(0U);
			dataWriter.WriteUInt32(0U);
			this.sdataBytesInfo.addressOfFunctionsStreamOffset = (uint)dataWriter.Position;
			dataWriter.WriteZeroes(num7 * 4);
			this.sdataBytesInfo.addressOfNamesStreamOffset = (uint)dataWriter.Position;
			dataWriter.WriteZeroes(this.sdataBytesInfo.MethodNameOffsets.Length * 4);
			this.sdataBytesInfo.addressOfNameOrdinalsStreamOffset = (uint)dataWriter.Position;
			dataWriter.WriteZeroes(this.sdataBytesInfo.MethodNameOffsets.Length * 2);
			this.sdataBytesInfo.namesBlobStreamOffset = (uint)dataWriter.Position;
			namesBlob.Write(dataWriter);
			this.sdataBytesInfo.Data = memoryStream.ToArray();
		}

		// Token: 0x06001433 RID: 5171 RVA: 0x00036C90 File Offset: 0x00034E90
		private void WriteSdata(DataWriter writer)
		{
			if (this.sdataBytesInfo.Data == null)
			{
				return;
			}
			this.PatchSdataBytesBlob();
			writer.WriteBytes(this.sdataBytesInfo.Data);
		}

		// Token: 0x06001434 RID: 5172 RVA: 0x00036CB8 File Offset: 0x00034EB8
		private void PatchSdataBytesBlob()
		{
			uint rva = (uint)this.sdataChunk.RVA;
			uint num = rva + this.sdataBytesInfo.namesBlobStreamOffset;
			DataWriter dataWriter = new DataWriter(new MemoryStream(this.sdataBytesInfo.Data));
			dataWriter.Position = (long)((ulong)this.sdataBytesInfo.exportDirModuleNameStreamOffset);
			dataWriter.WriteUInt32(num + this.sdataBytesInfo.moduleNameOffset);
			dataWriter.Position = (long)((ulong)this.sdataBytesInfo.exportDirAddressOfFunctionsStreamOffset);
			dataWriter.WriteUInt32(rva + this.sdataBytesInfo.addressOfFunctionsStreamOffset);
			if (this.sdataBytesInfo.MethodNameOffsets.Length != 0)
			{
				dataWriter.WriteUInt32(rva + this.sdataBytesInfo.addressOfNamesStreamOffset);
				dataWriter.WriteUInt32(rva + this.sdataBytesInfo.addressOfNameOrdinalsStreamOffset);
			}
			uint rva2 = (uint)this.stubsChunk.RVA;
			dataWriter.Position = (long)((ulong)this.sdataBytesInfo.addressOfFunctionsStreamOffset);
			int num2 = 0;
			foreach (ManagedExportsWriter.MethodInfo methodInfo in this.sortedOrdinalMethodInfos)
			{
				int num3 = methodInfo.FunctionIndex - num2;
				if (num3 < 0)
				{
					throw new InvalidOperationException();
				}
				while (num3-- > 0)
				{
					dataWriter.WriteInt32(0);
				}
				dataWriter.WriteUInt32(rva2 + methodInfo.StubChunkOffset);
				num2 = methodInfo.FunctionIndex + 1;
			}
			foreach (ManagedExportsWriter.MethodInfo methodInfo2 in this.sortedNameMethodInfos)
			{
				if (methodInfo2.FunctionIndex != num2++)
				{
					throw new InvalidOperationException();
				}
				dataWriter.WriteUInt32(rva2 + methodInfo2.StubChunkOffset);
			}
			uint[] methodNameOffsets = this.sdataBytesInfo.MethodNameOffsets;
			if (methodNameOffsets.Length != 0)
			{
				dataWriter.Position = (long)((ulong)this.sdataBytesInfo.addressOfNamesStreamOffset);
				foreach (ManagedExportsWriter.MethodInfo methodInfo3 in this.sortedNameMethodInfos)
				{
					dataWriter.WriteUInt32(num + methodNameOffsets[methodInfo3.NameIndex]);
				}
				dataWriter.Position = (long)((ulong)this.sdataBytesInfo.addressOfNameOrdinalsStreamOffset);
				foreach (ManagedExportsWriter.MethodInfo methodInfo4 in this.sortedNameMethodInfos)
				{
					dataWriter.WriteUInt16((ushort)methodInfo4.FunctionIndex);
				}
			}
		}

		// Token: 0x06001435 RID: 5173 RVA: 0x00036F4C File Offset: 0x0003514C
		private void WriteVtableFixups(DataWriter writer)
		{
			if (this.vtables.Count == 0)
			{
				return;
			}
			foreach (ManagedExportsWriter.VTableInfo vtableInfo in this.vtables)
			{
				writer.WriteUInt32((uint)(this.sdataChunk.RVA + vtableInfo.SdataChunkOffset));
				writer.WriteUInt16((ushort)vtableInfo.Methods.Count);
				writer.WriteUInt16((ushort)vtableInfo.Flags);
			}
		}

		// Token: 0x06001436 RID: 5174 RVA: 0x00036FDC File Offset: 0x000351DC
		private void WriteStubs(DataWriter writer)
		{
			if (this.vtables.Count == 0)
			{
				return;
			}
			if (this.cpuArch == null)
			{
				return;
			}
			ulong imageBase = this.peHeaders.ImageBase;
			uint rva = (uint)this.stubsChunk.RVA;
			uint rva2 = (uint)this.sdataChunk.RVA;
			uint num = 0U;
			uint stubCodeOffset = this.cpuArch.GetStubCodeOffset(StubType.Export);
			uint stubSize = this.cpuArch.GetStubSize(StubType.Export);
			uint stubAlignment = this.cpuArch.GetStubAlignment(StubType.Export);
			int num2 = (int)((stubSize + stubAlignment - 1U & ~(int)(stubAlignment - 1U)) - stubSize);
			foreach (ManagedExportsWriter.MethodInfo methodInfo in this.allMethodInfos)
			{
				uint num3 = methodInfo.StubChunkOffset - stubCodeOffset;
				if (num != num3)
				{
					throw new InvalidOperationException();
				}
				ulong position = (ulong)writer.Position;
				this.cpuArch.WriteStub(StubType.Export, writer, imageBase, rva + num3, rva2 + methodInfo.ManagedVtblOffset);
				if (position + (ulong)stubSize != (ulong)writer.Position)
				{
					throw new InvalidOperationException();
				}
				if (num2 != 0)
				{
					writer.WriteZeroes(num2);
				}
				num = (num3 + stubSize + stubAlignment - 1U & ~(stubAlignment - 1U));
			}
			if (num != this.stubsChunk.length)
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x06001437 RID: 5175 RVA: 0x00037120 File Offset: 0x00035320
		private static int CompareTo(byte[] a, byte[] b)
		{
			if (a == b)
			{
				return 0;
			}
			int num = Math.Min(a.Length, b.Length);
			for (int i = 0; i < num; i++)
			{
				int num2 = (int)(a[i] - b[i]);
				if (num2 != 0)
				{
					return num2;
				}
			}
			return a.Length - b.Length;
		}

		// Token: 0x0400063A RID: 1594
		private const uint DEFAULT_VTBL_FIXUPS_ALIGNMENT = 4U;

		// Token: 0x0400063B RID: 1595
		private const uint DEFAULT_SDATA_ALIGNMENT = 8U;

		// Token: 0x0400063C RID: 1596
		private const StubType stubType = StubType.Export;

		// Token: 0x0400063D RID: 1597
		private readonly string moduleName;

		// Token: 0x0400063E RID: 1598
		private readonly Machine machine;

		// Token: 0x0400063F RID: 1599
		private readonly RelocDirectory relocDirectory;

		// Token: 0x04000640 RID: 1600
		private readonly Metadata metadata;

		// Token: 0x04000641 RID: 1601
		private readonly PEHeaders peHeaders;

		// Token: 0x04000642 RID: 1602
		private readonly Action<string, object[]> logError;

		// Token: 0x04000643 RID: 1603
		private readonly ManagedExportsWriter.VtableFixupsChunk vtableFixups;

		// Token: 0x04000644 RID: 1604
		private readonly ManagedExportsWriter.StubsChunk stubsChunk;

		// Token: 0x04000645 RID: 1605
		private readonly ManagedExportsWriter.SdataChunk sdataChunk;

		// Token: 0x04000646 RID: 1606
		private readonly ManagedExportsWriter.ExportDir exportDir;

		// Token: 0x04000647 RID: 1607
		private readonly List<ManagedExportsWriter.VTableInfo> vtables;

		// Token: 0x04000648 RID: 1608
		private readonly List<ManagedExportsWriter.MethodInfo> allMethodInfos;

		// Token: 0x04000649 RID: 1609
		private readonly List<ManagedExportsWriter.MethodInfo> sortedOrdinalMethodInfos;

		// Token: 0x0400064A RID: 1610
		private readonly List<ManagedExportsWriter.MethodInfo> sortedNameMethodInfos;

		// Token: 0x0400064B RID: 1611
		private readonly CpuArch cpuArch;

		// Token: 0x0400064C RID: 1612
		private uint exportDirOffset;

		// Token: 0x0400064D RID: 1613
		private ManagedExportsWriter.SdataBytesInfo sdataBytesInfo;

		// Token: 0x0200031D RID: 797
		private sealed class ExportDir : IChunk
		{
			// Token: 0x170009E5 RID: 2533
			// (get) Token: 0x060022B9 RID: 8889 RVA: 0x0006C5A7 File Offset: 0x0006A7A7
			public FileOffset FileOffset
			{
				get
				{
					return this.owner.ExportDirOffset;
				}
			}

			// Token: 0x170009E6 RID: 2534
			// (get) Token: 0x060022BA RID: 8890 RVA: 0x0006C5B4 File Offset: 0x0006A7B4
			public RVA RVA
			{
				get
				{
					return this.owner.ExportDirRVA;
				}
			}

			// Token: 0x060022BB RID: 8891 RVA: 0x0006C5C1 File Offset: 0x0006A7C1
			public ExportDir(ManagedExportsWriter owner)
			{
				this.owner = owner;
			}

			// Token: 0x060022BC RID: 8892 RVA: 0x0006C5D0 File Offset: 0x0006A7D0
			void IChunk.SetOffset(FileOffset offset, RVA rva)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060022BD RID: 8893 RVA: 0x0006C5D7 File Offset: 0x0006A7D7
			public uint GetFileLength()
			{
				return this.owner.ExportDirSize;
			}

			// Token: 0x060022BE RID: 8894 RVA: 0x0006C5E4 File Offset: 0x0006A7E4
			public uint GetVirtualSize()
			{
				return this.GetFileLength();
			}

			// Token: 0x060022BF RID: 8895 RVA: 0x0006C5EC File Offset: 0x0006A7EC
			void IChunk.WriteTo(DataWriter writer)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0400111D RID: 4381
			private readonly ManagedExportsWriter owner;
		}

		// Token: 0x0200031E RID: 798
		private sealed class VtableFixupsChunk : IChunk
		{
			// Token: 0x170009E7 RID: 2535
			// (get) Token: 0x060022C0 RID: 8896 RVA: 0x0006C5F3 File Offset: 0x0006A7F3
			public FileOffset FileOffset
			{
				get
				{
					return this.offset;
				}
			}

			// Token: 0x170009E8 RID: 2536
			// (get) Token: 0x060022C1 RID: 8897 RVA: 0x0006C5FB File Offset: 0x0006A7FB
			public RVA RVA
			{
				get
				{
					return this.rva;
				}
			}

			// Token: 0x060022C2 RID: 8898 RVA: 0x0006C603 File Offset: 0x0006A803
			public VtableFixupsChunk(ManagedExportsWriter owner)
			{
				this.owner = owner;
			}

			// Token: 0x060022C3 RID: 8899 RVA: 0x0006C612 File Offset: 0x0006A812
			public void SetOffset(FileOffset offset, RVA rva)
			{
				this.offset = offset;
				this.rva = rva;
			}

			// Token: 0x060022C4 RID: 8900 RVA: 0x0006C622 File Offset: 0x0006A822
			public uint GetFileLength()
			{
				return this.length;
			}

			// Token: 0x060022C5 RID: 8901 RVA: 0x0006C62A File Offset: 0x0006A82A
			public uint GetVirtualSize()
			{
				return this.GetFileLength();
			}

			// Token: 0x060022C6 RID: 8902 RVA: 0x0006C632 File Offset: 0x0006A832
			public void WriteTo(DataWriter writer)
			{
				this.owner.WriteVtableFixups(writer);
			}

			// Token: 0x0400111E RID: 4382
			private readonly ManagedExportsWriter owner;

			// Token: 0x0400111F RID: 4383
			private FileOffset offset;

			// Token: 0x04001120 RID: 4384
			private RVA rva;

			// Token: 0x04001121 RID: 4385
			internal uint length;
		}

		// Token: 0x0200031F RID: 799
		private sealed class StubsChunk : IChunk
		{
			// Token: 0x170009E9 RID: 2537
			// (get) Token: 0x060022C7 RID: 8903 RVA: 0x0006C640 File Offset: 0x0006A840
			public FileOffset FileOffset
			{
				get
				{
					return this.offset;
				}
			}

			// Token: 0x170009EA RID: 2538
			// (get) Token: 0x060022C8 RID: 8904 RVA: 0x0006C648 File Offset: 0x0006A848
			public RVA RVA
			{
				get
				{
					return this.rva;
				}
			}

			// Token: 0x060022C9 RID: 8905 RVA: 0x0006C650 File Offset: 0x0006A850
			public StubsChunk(ManagedExportsWriter owner)
			{
				this.owner = owner;
			}

			// Token: 0x060022CA RID: 8906 RVA: 0x0006C65F File Offset: 0x0006A85F
			public void SetOffset(FileOffset offset, RVA rva)
			{
				this.offset = offset;
				this.rva = rva;
			}

			// Token: 0x060022CB RID: 8907 RVA: 0x0006C66F File Offset: 0x0006A86F
			public uint GetFileLength()
			{
				return this.length;
			}

			// Token: 0x060022CC RID: 8908 RVA: 0x0006C677 File Offset: 0x0006A877
			public uint GetVirtualSize()
			{
				return this.GetFileLength();
			}

			// Token: 0x060022CD RID: 8909 RVA: 0x0006C67F File Offset: 0x0006A87F
			public void WriteTo(DataWriter writer)
			{
				this.owner.WriteStubs(writer);
			}

			// Token: 0x04001122 RID: 4386
			private readonly ManagedExportsWriter owner;

			// Token: 0x04001123 RID: 4387
			private FileOffset offset;

			// Token: 0x04001124 RID: 4388
			private RVA rva;

			// Token: 0x04001125 RID: 4389
			internal uint length;
		}

		// Token: 0x02000320 RID: 800
		private sealed class SdataChunk : IChunk
		{
			// Token: 0x170009EB RID: 2539
			// (get) Token: 0x060022CE RID: 8910 RVA: 0x0006C68D File Offset: 0x0006A88D
			public FileOffset FileOffset
			{
				get
				{
					return this.offset;
				}
			}

			// Token: 0x170009EC RID: 2540
			// (get) Token: 0x060022CF RID: 8911 RVA: 0x0006C695 File Offset: 0x0006A895
			public RVA RVA
			{
				get
				{
					return this.rva;
				}
			}

			// Token: 0x060022D0 RID: 8912 RVA: 0x0006C69D File Offset: 0x0006A89D
			public SdataChunk(ManagedExportsWriter owner)
			{
				this.owner = owner;
			}

			// Token: 0x060022D1 RID: 8913 RVA: 0x0006C6AC File Offset: 0x0006A8AC
			public void SetOffset(FileOffset offset, RVA rva)
			{
				this.offset = offset;
				this.rva = rva;
			}

			// Token: 0x060022D2 RID: 8914 RVA: 0x0006C6BC File Offset: 0x0006A8BC
			public uint GetFileLength()
			{
				return this.length;
			}

			// Token: 0x060022D3 RID: 8915 RVA: 0x0006C6C4 File Offset: 0x0006A8C4
			public uint GetVirtualSize()
			{
				return this.GetFileLength();
			}

			// Token: 0x060022D4 RID: 8916 RVA: 0x0006C6CC File Offset: 0x0006A8CC
			public void WriteTo(DataWriter writer)
			{
				this.owner.WriteSdata(writer);
			}

			// Token: 0x04001126 RID: 4390
			private readonly ManagedExportsWriter owner;

			// Token: 0x04001127 RID: 4391
			private FileOffset offset;

			// Token: 0x04001128 RID: 4392
			private RVA rva;

			// Token: 0x04001129 RID: 4393
			internal uint length;
		}

		// Token: 0x02000321 RID: 801
		private sealed class MethodInfo
		{
			// Token: 0x060022D5 RID: 8917 RVA: 0x0006C6DA File Offset: 0x0006A8DA
			public MethodInfo(MethodDef method, uint stubChunkOffset)
			{
				this.Method = method;
				this.StubChunkOffset = stubChunkOffset;
			}

			// Token: 0x0400112A RID: 4394
			public readonly MethodDef Method;

			// Token: 0x0400112B RID: 4395
			public readonly uint StubChunkOffset;

			// Token: 0x0400112C RID: 4396
			public int FunctionIndex;

			// Token: 0x0400112D RID: 4397
			public uint ManagedVtblOffset;

			// Token: 0x0400112E RID: 4398
			public uint NameOffset;

			// Token: 0x0400112F RID: 4399
			public int NameIndex;

			// Token: 0x04001130 RID: 4400
			public byte[] NameBytes;
		}

		// Token: 0x02000322 RID: 802
		private sealed class VTableInfo
		{
			// Token: 0x170009ED RID: 2541
			// (get) Token: 0x060022D6 RID: 8918 RVA: 0x0006C6F0 File Offset: 0x0006A8F0
			// (set) Token: 0x060022D7 RID: 8919 RVA: 0x0006C6F8 File Offset: 0x0006A8F8
			public uint SdataChunkOffset { get; set; }

			// Token: 0x060022D8 RID: 8920 RVA: 0x0006C701 File Offset: 0x0006A901
			public VTableInfo(VTableFlags flags)
			{
				this.Flags = flags;
				this.Methods = new List<ManagedExportsWriter.MethodInfo>();
			}

			// Token: 0x04001132 RID: 4402
			public readonly VTableFlags Flags;

			// Token: 0x04001133 RID: 4403
			public readonly List<ManagedExportsWriter.MethodInfo> Methods;
		}

		// Token: 0x02000323 RID: 803
		private struct NamesBlob
		{
			// Token: 0x170009EE RID: 2542
			// (get) Token: 0x060022D9 RID: 8921 RVA: 0x0006C71B File Offset: 0x0006A91B
			public int MethodNamesCount
			{
				get
				{
					return this.methodNamesCount;
				}
			}

			// Token: 0x060022DA RID: 8922 RVA: 0x0006C723 File Offset: 0x0006A923
			public NamesBlob(bool dummy)
			{
				this.nameOffsets = new Dictionary<string, ManagedExportsWriter.NamesBlob.NameInfo>(StringComparer.Ordinal);
				this.names = new List<byte[]>();
				this.methodNameOffsets = new List<uint>();
				this.currentOffset = 0U;
				this.methodNamesCount = 0;
				this.methodNamesIsFrozen = false;
			}

			// Token: 0x060022DB RID: 8923 RVA: 0x0006C760 File Offset: 0x0006A960
			public uint GetMethodNameOffset(string name, out byte[] bytes)
			{
				if (this.methodNamesIsFrozen)
				{
					throw new InvalidOperationException();
				}
				this.methodNamesCount++;
				uint offset = this.GetOffset(name, out bytes);
				this.methodNameOffsets.Add(offset);
				return offset;
			}

			// Token: 0x060022DC RID: 8924 RVA: 0x0006C7A0 File Offset: 0x0006A9A0
			public uint GetOtherNameOffset(string name)
			{
				this.methodNamesIsFrozen = true;
				byte[] array;
				return this.GetOffset(name, out array);
			}

			// Token: 0x060022DD RID: 8925 RVA: 0x0006C7C0 File Offset: 0x0006A9C0
			private uint GetOffset(string name, out byte[] bytes)
			{
				ManagedExportsWriter.NamesBlob.NameInfo nameInfo;
				if (this.nameOffsets.TryGetValue(name, out nameInfo))
				{
					bytes = nameInfo.Bytes;
					return nameInfo.Offset;
				}
				bytes = ManagedExportsWriter.NamesBlob.GetNameASCIIZ(name);
				this.names.Add(bytes);
				uint num = this.currentOffset;
				this.nameOffsets.Add(name, new ManagedExportsWriter.NamesBlob.NameInfo(num, bytes));
				this.currentOffset += (uint)bytes.Length;
				return num;
			}

			// Token: 0x060022DE RID: 8926 RVA: 0x0006C830 File Offset: 0x0006AA30
			private static byte[] GetNameASCIIZ(string name)
			{
				byte[] array = new byte[Encoding.UTF8.GetByteCount(name) + 1];
				Encoding.UTF8.GetBytes(name, 0, name.Length, array, 0);
				if (array[array.Length - 1] != 0)
				{
					throw new ModuleWriterException();
				}
				return array;
			}

			// Token: 0x060022DF RID: 8927 RVA: 0x0006C878 File Offset: 0x0006AA78
			public void Write(DataWriter writer)
			{
				foreach (byte[] source in this.names)
				{
					writer.WriteBytes(source);
				}
			}

			// Token: 0x060022E0 RID: 8928 RVA: 0x0006C8CC File Offset: 0x0006AACC
			public uint[] GetMethodNameOffsets()
			{
				return this.methodNameOffsets.ToArray();
			}

			// Token: 0x04001134 RID: 4404
			private readonly Dictionary<string, ManagedExportsWriter.NamesBlob.NameInfo> nameOffsets;

			// Token: 0x04001135 RID: 4405
			private readonly List<byte[]> names;

			// Token: 0x04001136 RID: 4406
			private readonly List<uint> methodNameOffsets;

			// Token: 0x04001137 RID: 4407
			private uint currentOffset;

			// Token: 0x04001138 RID: 4408
			private int methodNamesCount;

			// Token: 0x04001139 RID: 4409
			private bool methodNamesIsFrozen;

			// Token: 0x0200035C RID: 860
			private readonly struct NameInfo
			{
				// Token: 0x0600237B RID: 9083 RVA: 0x0006E56B File Offset: 0x0006C76B
				public NameInfo(uint offset, byte[] bytes)
				{
					this.Offset = offset;
					this.Bytes = bytes;
				}

				// Token: 0x04001202 RID: 4610
				public readonly uint Offset;

				// Token: 0x04001203 RID: 4611
				public readonly byte[] Bytes;
			}
		}

		// Token: 0x02000324 RID: 804
		private struct SdataBytesInfo
		{
			// Token: 0x0400113A RID: 4410
			public byte[] Data;

			// Token: 0x0400113B RID: 4411
			public uint namesBlobStreamOffset;

			// Token: 0x0400113C RID: 4412
			public uint moduleNameOffset;

			// Token: 0x0400113D RID: 4413
			public uint exportDirModuleNameStreamOffset;

			// Token: 0x0400113E RID: 4414
			public uint exportDirAddressOfFunctionsStreamOffset;

			// Token: 0x0400113F RID: 4415
			public uint addressOfFunctionsStreamOffset;

			// Token: 0x04001140 RID: 4416
			public uint addressOfNamesStreamOffset;

			// Token: 0x04001141 RID: 4417
			public uint addressOfNameOrdinalsStreamOffset;

			// Token: 0x04001142 RID: 4418
			public uint[] MethodNameOffsets;
		}
	}
}
