using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using dnlib.DotNet.Emit;
using dnlib.DotNet.Pdb.Symbols;
using dnlib.DotNet.Pdb.WindowsPdb;
using dnlib.IO;

namespace dnlib.DotNet.Pdb.Managed
{
	// Token: 0x0200022A RID: 554
	internal sealed class PdbReader : SymbolReader
	{
		// Token: 0x17000882 RID: 2178
		// (get) Token: 0x06001B19 RID: 6937 RVA: 0x0005627A File Offset: 0x0005447A
		public override PdbFileKind PdbFileKind
		{
			get
			{
				return PdbFileKind.WindowsPDB;
			}
		}

		// Token: 0x17000883 RID: 2179
		// (get) Token: 0x06001B1A RID: 6938 RVA: 0x0005627D File Offset: 0x0005447D
		// (set) Token: 0x06001B1B RID: 6939 RVA: 0x00056285 File Offset: 0x00054485
		private uint Age { get; set; }

		// Token: 0x17000884 RID: 2180
		// (get) Token: 0x06001B1C RID: 6940 RVA: 0x0005628E File Offset: 0x0005448E
		// (set) Token: 0x06001B1D RID: 6941 RVA: 0x00056296 File Offset: 0x00054496
		private Guid Guid { get; set; }

		// Token: 0x17000885 RID: 2181
		// (get) Token: 0x06001B1E RID: 6942 RVA: 0x0005629F File Offset: 0x0005449F
		internal bool MatchesModule
		{
			get
			{
				return this.expectedGuid == this.Guid && this.expectedAge == this.Age;
			}
		}

		// Token: 0x06001B1F RID: 6943 RVA: 0x000562C4 File Offset: 0x000544C4
		public PdbReader(Guid expectedGuid, uint expectedAge)
		{
			this.expectedGuid = expectedGuid;
			this.expectedAge = expectedAge;
		}

		// Token: 0x06001B20 RID: 6944 RVA: 0x000562DA File Offset: 0x000544DA
		public override void Initialize(ModuleDef module)
		{
			this.module = module;
		}

		// Token: 0x06001B21 RID: 6945 RVA: 0x000562E4 File Offset: 0x000544E4
		public void Read(DataReader reader)
		{
			try
			{
				this.ReadInternal(ref reader);
			}
			catch (Exception ex)
			{
				if (ex is PdbException)
				{
					throw;
				}
				throw new PdbException(ex);
			}
			finally
			{
				this.streams = null;
				this.names = null;
				this.strings = null;
				this.modules = null;
			}
		}

		// Token: 0x06001B22 RID: 6946 RVA: 0x00056344 File Offset: 0x00054544
		private static uint RoundUpDiv(uint value, uint divisor)
		{
			return (value + divisor - 1U) / divisor;
		}

		// Token: 0x06001B23 RID: 6947 RVA: 0x00056350 File Offset: 0x00054550
		private void ReadInternal(ref DataReader reader)
		{
			if (reader.ReadString(30, Encoding.ASCII) != "Microsoft C/C++ MSF 7.00\r\n\u001aDS\0")
			{
				throw new PdbException("Invalid signature");
			}
			reader.Position += 2U;
			uint num = reader.ReadUInt32();
			reader.ReadUInt32();
			uint num2 = reader.ReadUInt32();
			uint num3 = reader.ReadUInt32();
			reader.ReadUInt32();
			uint num4 = PdbReader.RoundUpDiv(num3, num);
			uint num5 = PdbReader.RoundUpDiv(num4 * 4U, num);
			if (num2 * num != reader.Length)
			{
				throw new PdbException("File size mismatch");
			}
			DataReader[] array = new DataReader[num2];
			uint num6 = 0U;
			for (uint num7 = 0U; num7 < num2; num7 += 1U)
			{
				array[(int)num7] = reader.Slice(num6, num);
				num6 += num;
			}
			DataReader[] array2 = new DataReader[num4];
			int num8 = 0;
			int num9 = 0;
			while ((long)num9 < (long)((ulong)num5) && (long)num8 < (long)((ulong)num4))
			{
				DataReader dataReader = array[(int)reader.ReadUInt32()];
				dataReader.Position = 0U;
				while (dataReader.Position < dataReader.Length && (long)num8 < (long)((ulong)num4))
				{
					array2[num8] = array[(int)dataReader.ReadUInt32()];
					num8++;
				}
				num9++;
			}
			this.ReadRootDirectory(new MsfStream(array2, num3), array, num);
			this.ReadNames();
			if (!this.MatchesModule)
			{
				return;
			}
			this.ReadStringTable();
			ushort? num10 = this.ReadModules();
			this.documents = new Dictionary<string, DbiDocument>(StringComparer.OrdinalIgnoreCase);
			foreach (DbiModule dbiModule in this.modules)
			{
				if (this.IsValidStreamIndex(dbiModule.StreamId))
				{
					dbiModule.LoadFunctions(this, ref this.streams[(int)dbiModule.StreamId].Content);
				}
			}
			if (this.IsValidStreamIndex(num10 ?? 65535))
			{
				this.ApplyRidMap(ref this.streams[(int)num10.Value].Content);
			}
			this.functions = new Dictionary<int, DbiFunction>();
			foreach (DbiModule dbiModule2 in this.modules)
			{
				foreach (DbiFunction dbiFunction in dbiModule2.Functions)
				{
					dbiFunction.reader = this;
					this.functions.Add(dbiFunction.Token, dbiFunction);
				}
			}
			this.sourcelinkData = this.TryGetRawFileData("sourcelink");
			this.srcsrvData = this.TryGetRawFileData("srcsrv");
		}

		// Token: 0x06001B24 RID: 6948 RVA: 0x00056628 File Offset: 0x00054828
		private byte[] TryGetRawFileData(string name)
		{
			uint num;
			if (!this.names.TryGetValue(name, out num))
			{
				return null;
			}
			if (num > 65535U || !this.IsValidStreamIndex((ushort)num))
			{
				return null;
			}
			return this.streams[(int)num].Content.ToArray();
		}

		// Token: 0x06001B25 RID: 6949 RVA: 0x0005666D File Offset: 0x0005486D
		private bool IsValidStreamIndex(ushort index)
		{
			return index != ushort.MaxValue && (int)index < this.streams.Length;
		}

		// Token: 0x06001B26 RID: 6950 RVA: 0x00056684 File Offset: 0x00054884
		private void ReadRootDirectory(MsfStream stream, DataReader[] pages, uint pageSize)
		{
			uint num = stream.Content.ReadUInt32();
			uint[] array = new uint[num];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = stream.Content.ReadUInt32();
			}
			this.streams = new MsfStream[num];
			for (int j = 0; j < array.Length; j++)
			{
				if (array[j] == 4294967295U)
				{
					this.streams[j] = null;
				}
				else
				{
					DataReader[] array2 = new DataReader[PdbReader.RoundUpDiv(array[j], pageSize)];
					for (int k = 0; k < array2.Length; k++)
					{
						array2[k] = pages[(int)stream.Content.ReadUInt32()];
					}
					this.streams[j] = new MsfStream(array2, array[j]);
				}
			}
		}

		// Token: 0x06001B27 RID: 6951 RVA: 0x0005673C File Offset: 0x0005493C
		private void ReadNames()
		{
			ref DataReader ptr = ref this.streams[1].Content;
			ptr.Position = 8U;
			this.Age = ptr.ReadUInt32();
			this.Guid = ptr.ReadGuid();
			uint num = ptr.ReadUInt32();
			DataReader dataReader = ptr.Slice(ptr.Position, num);
			ptr.Position += num;
			ptr.ReadUInt32();
			uint num2 = ptr.ReadUInt32();
			BitArray bitArray = new BitArray(ptr.ReadBytes(ptr.ReadInt32() * 4));
			if (ptr.ReadUInt32() != 0U)
			{
				throw new NotSupportedException();
			}
			this.names = new Dictionary<string, uint>(StringComparer.OrdinalIgnoreCase);
			num2 = Math.Min(num2, (uint)bitArray.Count);
			int num3 = 0;
			while ((long)num3 < (long)((ulong)num2))
			{
				if (bitArray[num3])
				{
					uint position = ptr.ReadUInt32();
					uint value = ptr.ReadUInt32();
					dataReader.Position = position;
					string key = PdbReader.ReadCString(ref dataReader);
					this.names[key] = value;
				}
				num3++;
			}
		}

		// Token: 0x06001B28 RID: 6952 RVA: 0x00056838 File Offset: 0x00054A38
		private void ReadStringTable()
		{
			uint num;
			if (!this.names.TryGetValue("/names", out num))
			{
				throw new PdbException("String table not found");
			}
			ref DataReader ptr = ref this.streams[(int)num].Content;
			ptr.Position = 8U;
			uint num2 = ptr.ReadUInt32();
			DataReader dataReader = ptr.Slice(ptr.Position, num2);
			ptr.Position += num2;
			uint num3 = ptr.ReadUInt32();
			this.strings = new Dictionary<uint, string>((int)num3);
			for (uint num4 = 0U; num4 < num3; num4 += 1U)
			{
				uint num5 = ptr.ReadUInt32();
				if (num5 != 0U)
				{
					dataReader.Position = num5;
					this.strings[num5] = PdbReader.ReadCString(ref dataReader);
				}
			}
		}

		// Token: 0x06001B29 RID: 6953 RVA: 0x000568EC File Offset: 0x00054AEC
		private static uint ReadSizeField(ref DataReader reader)
		{
			int num = reader.ReadInt32();
			if (num > 0)
			{
				return (uint)num;
			}
			return 0U;
		}

		// Token: 0x06001B2A RID: 6954 RVA: 0x00056908 File Offset: 0x00054B08
		private ushort? ReadModules()
		{
			ref DataReader ptr = ref this.streams[3].Content;
			this.modules = new List<DbiModule>();
			if (ptr.Length == 0U)
			{
				return null;
			}
			ptr.Position = 20U;
			ushort num = ptr.ReadUInt16();
			ptr.Position += 2U;
			uint num2 = PdbReader.ReadSizeField(ref ptr);
			uint num3 = 0U;
			num3 += PdbReader.ReadSizeField(ref ptr);
			num3 += PdbReader.ReadSizeField(ref ptr);
			num3 += PdbReader.ReadSizeField(ref ptr);
			num3 += PdbReader.ReadSizeField(ref ptr);
			ptr.ReadUInt32();
			uint num4 = PdbReader.ReadSizeField(ref ptr);
			num3 += PdbReader.ReadSizeField(ref ptr);
			ptr.Position += 8U;
			DataReader dataReader = ptr.Slice(ptr.Position, num2);
			while (dataReader.Position < dataReader.Length)
			{
				DbiModule dbiModule = new DbiModule();
				dbiModule.Read(ref dataReader);
				this.modules.Add(dbiModule);
			}
			if (this.IsValidStreamIndex(num))
			{
				this.ReadGlobalSymbols(ref this.streams[(int)num].Content);
			}
			if (num4 != 0U)
			{
				ptr.Position += num2;
				ptr.Position += num3;
				ptr.Position += 12U;
				return new ushort?(ptr.ReadUInt16());
			}
			return null;
		}

		// Token: 0x06001B2B RID: 6955 RVA: 0x00056A50 File Offset: 0x00054C50
		internal DbiDocument GetDocument(uint nameId)
		{
			string text = this.strings[nameId];
			DbiDocument dbiDocument;
			if (!this.documents.TryGetValue(text, out dbiDocument))
			{
				dbiDocument = new DbiDocument(text);
				uint num;
				if (this.names.TryGetValue("/src/files/" + text, out num))
				{
					dbiDocument.Read(ref this.streams[(int)num].Content);
				}
				this.documents.Add(text, dbiDocument);
			}
			return dbiDocument;
		}

		// Token: 0x06001B2C RID: 6956 RVA: 0x00056ABC File Offset: 0x00054CBC
		private void ReadGlobalSymbols(ref DataReader reader)
		{
			reader.Position = 0U;
			while (reader.Position < reader.Length)
			{
				ushort num = reader.ReadUInt16();
				uint position = reader.Position + (uint)num;
				if (reader.ReadUInt16() == 4366)
				{
					reader.Position += 4U;
					uint num2 = reader.ReadUInt32();
					reader.Position += 2U;
					if (PdbReader.ReadCString(ref reader) == "COM+_Entry_Point")
					{
						this.entryPt = num2;
						return;
					}
				}
				reader.Position = position;
			}
		}

		// Token: 0x06001B2D RID: 6957 RVA: 0x00056B44 File Offset: 0x00054D44
		private void ApplyRidMap(ref DataReader reader)
		{
			reader.Position = 0U;
			uint[] array = new uint[reader.Length / 4U];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = reader.ReadUInt32();
			}
			foreach (DbiModule dbiModule in this.modules)
			{
				foreach (DbiFunction dbiFunction in dbiModule.Functions)
				{
					uint num = (uint)(dbiFunction.Token & 16777215);
					num = array[(int)num];
					dbiFunction.token = (int)(((long)dbiFunction.Token & (long)((ulong)-16777216)) | (long)((ulong)num));
				}
			}
			if (this.entryPt != 0U)
			{
				uint num2 = this.entryPt & 16777215U;
				num2 = array[(int)num2];
				this.entryPt = ((this.entryPt & 4278190080U) | num2);
			}
		}

		// Token: 0x06001B2E RID: 6958 RVA: 0x00056C54 File Offset: 0x00054E54
		internal static string ReadCString(ref DataReader reader)
		{
			return reader.TryReadZeroTerminatedUtf8String() ?? string.Empty;
		}

		// Token: 0x06001B2F RID: 6959 RVA: 0x00056C68 File Offset: 0x00054E68
		public override SymbolMethod GetMethod(MethodDef method, int version)
		{
			if (version != 1)
			{
				return null;
			}
			DbiFunction result;
			if (this.functions.TryGetValue(method.MDToken.ToInt32(), out result))
			{
				return result;
			}
			return null;
		}

		// Token: 0x17000886 RID: 2182
		// (get) Token: 0x06001B30 RID: 6960 RVA: 0x00056C9C File Offset: 0x00054E9C
		public override IList<SymbolDocument> Documents
		{
			get
			{
				if (this.documentsResult == null)
				{
					SymbolDocument[] array = new SymbolDocument[this.documents.Count];
					int num = 0;
					foreach (KeyValuePair<string, DbiDocument> keyValuePair in this.documents)
					{
						array[num++] = keyValuePair.Value;
					}
					this.documentsResult = array;
				}
				return this.documentsResult;
			}
		}

		// Token: 0x17000887 RID: 2183
		// (get) Token: 0x06001B31 RID: 6961 RVA: 0x00056D24 File Offset: 0x00054F24
		public override int UserEntryPoint
		{
			get
			{
				return (int)this.entryPt;
			}
		}

		// Token: 0x06001B32 RID: 6962 RVA: 0x00056D2C File Offset: 0x00054F2C
		internal void GetCustomDebugInfos(DbiFunction symMethod, MethodDef method, CilBody body, IList<PdbCustomDebugInfo> result)
		{
			PdbAsyncMethodCustomDebugInfo pdbAsyncMethodCustomDebugInfo = PseudoCustomDebugInfoFactory.TryCreateAsyncMethod(method.Module, method, body, symMethod.AsyncKickoffMethod, symMethod.AsyncStepInfos, symMethod.AsyncCatchHandlerILOffset);
			if (pdbAsyncMethodCustomDebugInfo != null)
			{
				result.Add(pdbAsyncMethodCustomDebugInfo);
			}
			byte[] symAttribute = symMethod.Root.GetSymAttribute("MD2");
			if (symAttribute == null)
			{
				return;
			}
			PdbCustomDebugInfoReader.Read(method, body, result, symAttribute);
		}

		// Token: 0x06001B33 RID: 6963 RVA: 0x00056D83 File Offset: 0x00054F83
		public override void GetCustomDebugInfos(int token, GenericParamContext gpContext, IList<PdbCustomDebugInfo> result)
		{
			if (token == 1)
			{
				this.GetCustomDebugInfos_ModuleDef(result);
			}
		}

		// Token: 0x06001B34 RID: 6964 RVA: 0x00056D90 File Offset: 0x00054F90
		private void GetCustomDebugInfos_ModuleDef(IList<PdbCustomDebugInfo> result)
		{
			if (this.sourcelinkData != null)
			{
				result.Add(new PdbSourceLinkCustomDebugInfo(this.sourcelinkData));
			}
			if (this.srcsrvData != null)
			{
				result.Add(new PdbSourceServerCustomDebugInfo(this.srcsrvData));
			}
		}

		// Token: 0x04000A14 RID: 2580
		private MsfStream[] streams;

		// Token: 0x04000A15 RID: 2581
		private Dictionary<string, uint> names;

		// Token: 0x04000A16 RID: 2582
		private Dictionary<uint, string> strings;

		// Token: 0x04000A17 RID: 2583
		private List<DbiModule> modules;

		// Token: 0x04000A18 RID: 2584
		private ModuleDef module;

		// Token: 0x04000A19 RID: 2585
		private const int STREAM_ROOT = 0;

		// Token: 0x04000A1A RID: 2586
		private const int STREAM_NAMES = 1;

		// Token: 0x04000A1B RID: 2587
		private const int STREAM_TPI = 2;

		// Token: 0x04000A1C RID: 2588
		private const int STREAM_DBI = 3;

		// Token: 0x04000A1D RID: 2589
		private const ushort STREAM_INVALID_INDEX = 65535;

		// Token: 0x04000A1E RID: 2590
		private Dictionary<string, DbiDocument> documents;

		// Token: 0x04000A1F RID: 2591
		private Dictionary<int, DbiFunction> functions;

		// Token: 0x04000A20 RID: 2592
		private byte[] sourcelinkData;

		// Token: 0x04000A21 RID: 2593
		private byte[] srcsrvData;

		// Token: 0x04000A22 RID: 2594
		private uint entryPt;

		// Token: 0x04000A25 RID: 2597
		private readonly Guid expectedGuid;

		// Token: 0x04000A26 RID: 2598
		private readonly uint expectedAge;

		// Token: 0x04000A27 RID: 2599
		private volatile SymbolDocument[] documentsResult;
	}
}
