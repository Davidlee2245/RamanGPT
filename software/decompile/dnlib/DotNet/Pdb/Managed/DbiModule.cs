using System;
using System.Collections.Generic;
using dnlib.DotNet.Pdb.Symbols;
using dnlib.IO;

namespace dnlib.DotNet.Pdb.Managed
{
	// Token: 0x02000220 RID: 544
	internal sealed class DbiModule
	{
		// Token: 0x06001AD9 RID: 6873 RVA: 0x00055420 File Offset: 0x00053620
		public DbiModule()
		{
			this.Functions = new List<DbiFunction>();
			this.Documents = new List<DbiDocument>();
		}

		// Token: 0x1700086E RID: 2158
		// (get) Token: 0x06001ADA RID: 6874 RVA: 0x0005543E File Offset: 0x0005363E
		// (set) Token: 0x06001ADB RID: 6875 RVA: 0x00055446 File Offset: 0x00053646
		public ushort StreamId { get; private set; }

		// Token: 0x1700086F RID: 2159
		// (get) Token: 0x06001ADC RID: 6876 RVA: 0x0005544F File Offset: 0x0005364F
		// (set) Token: 0x06001ADD RID: 6877 RVA: 0x00055457 File Offset: 0x00053657
		public string ModuleName { get; private set; }

		// Token: 0x17000870 RID: 2160
		// (get) Token: 0x06001ADE RID: 6878 RVA: 0x00055460 File Offset: 0x00053660
		// (set) Token: 0x06001ADF RID: 6879 RVA: 0x00055468 File Offset: 0x00053668
		public string ObjectName { get; private set; }

		// Token: 0x17000871 RID: 2161
		// (get) Token: 0x06001AE0 RID: 6880 RVA: 0x00055471 File Offset: 0x00053671
		// (set) Token: 0x06001AE1 RID: 6881 RVA: 0x00055479 File Offset: 0x00053679
		public List<DbiFunction> Functions { get; private set; }

		// Token: 0x17000872 RID: 2162
		// (get) Token: 0x06001AE2 RID: 6882 RVA: 0x00055482 File Offset: 0x00053682
		// (set) Token: 0x06001AE3 RID: 6883 RVA: 0x0005548A File Offset: 0x0005368A
		public List<DbiDocument> Documents { get; private set; }

		// Token: 0x06001AE4 RID: 6884 RVA: 0x00055494 File Offset: 0x00053694
		public void Read(ref DataReader reader)
		{
			reader.Position += 34U;
			this.StreamId = reader.ReadUInt16();
			this.cbSyms = reader.ReadUInt32();
			this.cbOldLines = reader.ReadUInt32();
			this.cbLines = reader.ReadUInt32();
			reader.Position += 16U;
			if (this.cbSyms < 0U)
			{
				this.cbSyms = 0U;
			}
			if (this.cbOldLines < 0U)
			{
				this.cbOldLines = 0U;
			}
			if (this.cbLines < 0U)
			{
				this.cbLines = 0U;
			}
			this.ModuleName = PdbReader.ReadCString(ref reader);
			this.ObjectName = PdbReader.ReadCString(ref reader);
			reader.Position = (reader.Position + 3U & 4294967292U);
		}

		// Token: 0x06001AE5 RID: 6885 RVA: 0x00055548 File Offset: 0x00053748
		public void LoadFunctions(PdbReader pdbReader, ref DataReader reader)
		{
			reader.Position = 0U;
			this.ReadFunctions(reader.Slice(reader.Position, this.cbSyms));
			if (this.Functions.Count > 0)
			{
				reader.Position += this.cbSyms + this.cbOldLines;
				this.ReadLines(pdbReader, reader.Slice(reader.Position, this.cbLines));
			}
		}

		// Token: 0x06001AE6 RID: 6886 RVA: 0x000555B8 File Offset: 0x000537B8
		private void ReadFunctions(DataReader reader)
		{
			if (reader.ReadUInt32() != 4U)
			{
				throw new PdbException("Invalid signature");
			}
			while (reader.Position < reader.Length)
			{
				ushort num = reader.ReadUInt16();
				uint num2 = reader.Position + (uint)num;
				SymbolType symbolType = (SymbolType)reader.ReadUInt16();
				if (symbolType - SymbolType.S_GMANPROC <= 1)
				{
					DbiFunction dbiFunction = new DbiFunction();
					dbiFunction.Read(ref reader, num2);
					this.Functions.Add(dbiFunction);
				}
				else
				{
					reader.Position = num2;
				}
			}
		}

		// Token: 0x06001AE7 RID: 6887 RVA: 0x00055634 File Offset: 0x00053834
		private void ReadLines(PdbReader pdbReader, DataReader reader)
		{
			Dictionary<uint, DbiDocument> documents = new Dictionary<uint, DbiDocument>();
			reader.Position = 0U;
			while (reader.Position < reader.Length)
			{
				int num = (int)reader.ReadUInt32();
				uint num2 = reader.ReadUInt32();
				uint num3 = reader.Position + num2 + 3U & 4294967292U;
				if (num == 244)
				{
					this.ReadFiles(pdbReader, documents, ref reader, num3);
				}
				reader.Position = num3;
			}
			DbiFunction[] array = new DbiFunction[this.Functions.Count];
			this.Functions.CopyTo(array, 0);
			Array.Sort<DbiFunction>(array, (DbiFunction a, DbiFunction b) => a.Address.CompareTo(b.Address));
			reader.Position = 0U;
			while (reader.Position < reader.Length)
			{
				int num4 = (int)reader.ReadUInt32();
				uint num5 = reader.ReadUInt32();
				uint num6 = reader.Position + num5;
				if (num4 == 242)
				{
					this.ReadLines(array, documents, ref reader, num6);
				}
				reader.Position = num6;
			}
		}

		// Token: 0x06001AE8 RID: 6888 RVA: 0x00055730 File Offset: 0x00053930
		private void ReadFiles(PdbReader pdbReader, Dictionary<uint, DbiDocument> documents, ref DataReader reader, uint end)
		{
			uint position = reader.Position;
			while (reader.Position < end)
			{
				uint key = reader.Position - position;
				uint nameId = reader.ReadUInt32();
				byte b = reader.ReadByte();
				reader.ReadByte();
				DbiDocument document = pdbReader.GetDocument(nameId);
				documents.Add(key, document);
				reader.Position += (uint)b;
				reader.Position = (reader.Position + 3U & 4294967292U);
			}
		}

		// Token: 0x06001AE9 RID: 6889 RVA: 0x000557A0 File Offset: 0x000539A0
		private void ReadLines(DbiFunction[] funcs, Dictionary<uint, DbiDocument> documents, ref DataReader reader, uint end)
		{
			PdbAddress b = PdbAddress.ReadAddress(ref reader);
			int i = 0;
			int num = funcs.Length - 1;
			int j = -1;
			while (i <= num)
			{
				int num2 = i + (num - i >> 1);
				PdbAddress address = funcs[num2].Address;
				if (address < b)
				{
					i = num2 + 1;
				}
				else
				{
					if (!(address > b))
					{
						j = num2;
						break;
					}
					num = num2 - 1;
				}
			}
			if (j == -1)
			{
				return;
			}
			ushort num3 = reader.ReadUInt16();
			reader.Position += 4U;
			if (funcs[j].Lines == null)
			{
				while (j > 0)
				{
					DbiFunction dbiFunction = funcs[j - 1];
					if (dbiFunction != null || dbiFunction.Address != b)
					{
						break;
					}
					j--;
				}
			}
			else
			{
				while (j < funcs.Length - 1 && funcs[j] != null && !(funcs[j + 1].Address != b))
				{
					j++;
				}
			}
			DbiFunction dbiFunction2 = funcs[j];
			if (dbiFunction2.Lines != null)
			{
				return;
			}
			dbiFunction2.Lines = new List<SymbolSequencePoint>();
			while (reader.Position < end)
			{
				DbiDocument document = documents[reader.ReadUInt32()];
				uint num4 = reader.ReadUInt32();
				reader.Position += 4U;
				uint position = reader.Position;
				uint num5 = reader.Position + num4 * 8U;
				for (uint num6 = 0U; num6 < num4; num6 += 1U)
				{
					reader.Position = position + num6 * 8U;
					SymbolSequencePoint symbolSequencePoint = new SymbolSequencePoint
					{
						Document = document
					};
					symbolSequencePoint.Offset = reader.ReadInt32();
					uint num7 = reader.ReadUInt32();
					symbolSequencePoint.Line = (int)(num7 & 16777215U);
					symbolSequencePoint.EndLine = symbolSequencePoint.Line + (int)(num7 >> 24 & 127U);
					if ((num3 & 1) != 0)
					{
						reader.Position = num5 + num6 * 4U;
						symbolSequencePoint.Column = (int)reader.ReadUInt16();
						symbolSequencePoint.EndColumn = (int)reader.ReadUInt16();
					}
					dbiFunction2.Lines.Add(symbolSequencePoint);
				}
			}
		}

		// Token: 0x040009CF RID: 2511
		private uint cbSyms;

		// Token: 0x040009D0 RID: 2512
		private uint cbOldLines;

		// Token: 0x040009D1 RID: 2513
		private uint cbLines;
	}
}
