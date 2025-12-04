using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using dnlib.DotNet.Pdb.Symbols;
using dnlib.IO;

namespace dnlib.DotNet.Pdb.Managed
{
	// Token: 0x02000222 RID: 546
	internal sealed class DbiScope : SymbolScope
	{
		// Token: 0x17000874 RID: 2164
		// (get) Token: 0x06001AEC RID: 6892 RVA: 0x00055999 File Offset: 0x00053B99
		public override SymbolMethod Method
		{
			get
			{
				return this.method;
			}
		}

		// Token: 0x17000875 RID: 2165
		// (get) Token: 0x06001AED RID: 6893 RVA: 0x000559A1 File Offset: 0x00053BA1
		public override SymbolScope Parent
		{
			get
			{
				return this.parent;
			}
		}

		// Token: 0x17000876 RID: 2166
		// (get) Token: 0x06001AEE RID: 6894 RVA: 0x000559A9 File Offset: 0x00053BA9
		public override int StartOffset
		{
			get
			{
				return this.startOffset;
			}
		}

		// Token: 0x17000877 RID: 2167
		// (get) Token: 0x06001AEF RID: 6895 RVA: 0x000559B1 File Offset: 0x00053BB1
		public override int EndOffset
		{
			get
			{
				return this.endOffset;
			}
		}

		// Token: 0x17000878 RID: 2168
		// (get) Token: 0x06001AF0 RID: 6896 RVA: 0x000559B9 File Offset: 0x00053BB9
		public override IList<SymbolScope> Children
		{
			get
			{
				return this.childrenList;
			}
		}

		// Token: 0x17000879 RID: 2169
		// (get) Token: 0x06001AF1 RID: 6897 RVA: 0x000559C1 File Offset: 0x00053BC1
		public override IList<SymbolVariable> Locals
		{
			get
			{
				return this.localsList;
			}
		}

		// Token: 0x1700087A RID: 2170
		// (get) Token: 0x06001AF2 RID: 6898 RVA: 0x000559C9 File Offset: 0x00053BC9
		public override IList<SymbolNamespace> Namespaces
		{
			get
			{
				return this.namespacesList;
			}
		}

		// Token: 0x1700087B RID: 2171
		// (get) Token: 0x06001AF3 RID: 6899 RVA: 0x000559D1 File Offset: 0x00053BD1
		public override IList<PdbCustomDebugInfo> CustomDebugInfos
		{
			get
			{
				return Array2.Empty<PdbCustomDebugInfo>();
			}
		}

		// Token: 0x1700087C RID: 2172
		// (get) Token: 0x06001AF4 RID: 6900 RVA: 0x000559D8 File Offset: 0x00053BD8
		public override PdbImportScope ImportScope
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06001AF5 RID: 6901 RVA: 0x000559DC File Offset: 0x00053BDC
		public DbiScope(SymbolMethod method, SymbolScope parent, string name, uint offset, uint length)
		{
			this.method = method;
			this.parent = parent;
			this.Name = name;
			this.startOffset = (int)offset;
			this.endOffset = (int)(offset + length);
			this.childrenList = new List<SymbolScope>();
			this.localsList = new List<SymbolVariable>();
			this.namespacesList = new List<SymbolNamespace>();
		}

		// Token: 0x1700087D RID: 2173
		// (get) Token: 0x06001AF6 RID: 6902 RVA: 0x00055A38 File Offset: 0x00053C38
		// (set) Token: 0x06001AF7 RID: 6903 RVA: 0x00055A40 File Offset: 0x00053C40
		public string Name { get; private set; }

		// Token: 0x06001AF8 RID: 6904 RVA: 0x00055A4C File Offset: 0x00053C4C
		public void Read(RecursionCounter counter, ref DataReader reader, uint scopeEnd)
		{
			if (!counter.Increment())
			{
				throw new PdbException("Scopes too deep");
			}
			while (reader.Position < scopeEnd)
			{
				ushort num = reader.ReadUInt16();
				uint num2 = reader.Position + (uint)num;
				SymbolType symbolType = (SymbolType)reader.ReadUInt16();
				DbiScope dbiScope = null;
				uint? num3 = null;
				if (symbolType <= SymbolType.S_BLOCK32)
				{
					if (symbolType != SymbolType.S_END)
					{
						if (symbolType != SymbolType.S_OEM)
						{
							if (symbolType == SymbolType.S_BLOCK32)
							{
								reader.Position += 4U;
								num3 = new uint?(reader.ReadUInt32());
								uint length = reader.ReadUInt32();
								PdbAddress pdbAddress = PdbAddress.ReadAddress(ref reader);
								string text = PdbReader.ReadCString(ref reader);
								dbiScope = new DbiScope(this.method, this, text, pdbAddress.Offset, length);
							}
						}
						else if ((ulong)reader.Position + 20UL <= (ulong)num2 && DbiScope.ReadAndCompareBytes(ref reader, num2, DbiScope.dotNetOemGuid))
						{
							reader.Position += 4U;
							string text = DbiScope.ReadUnicodeString(ref reader, num2);
							if (text != null)
							{
								byte[] data = reader.ReadBytes((int)(num2 - reader.Position));
								if (this.oemInfos == null)
								{
									this.oemInfos = new List<DbiScope.OemInfo>(1);
								}
								this.oemInfos.Add(new DbiScope.OemInfo(text, data));
							}
						}
					}
				}
				else if (symbolType != SymbolType.S_MANSLOT)
				{
					if (symbolType != SymbolType.S_UNAMESPACE)
					{
						if (symbolType == SymbolType.S_MANCONSTANT)
						{
							uint signatureToken = reader.ReadUInt32();
							object value;
							if (NumericReader.TryReadNumeric(ref reader, (ulong)num2, out value))
							{
								string text = PdbReader.ReadCString(ref reader);
								if (this.constants == null)
								{
									this.constants = new List<DbiScope.ConstantInfo>();
								}
								this.constants.Add(new DbiScope.ConstantInfo(text, signatureToken, value));
							}
						}
					}
					else
					{
						this.namespacesList.Add(new DbiNamespace(PdbReader.ReadCString(ref reader)));
					}
				}
				else
				{
					DbiVariable dbiVariable = new DbiVariable();
					if (dbiVariable.Read(ref reader))
					{
						this.localsList.Add(dbiVariable);
					}
				}
				reader.Position = num2;
				if (dbiScope != null)
				{
					dbiScope.Read(counter, ref reader, num3.Value);
					this.childrenList.Add(dbiScope);
				}
			}
			counter.Decrement();
			if (reader.Position != scopeEnd)
			{
				Debugger.Break();
			}
		}

		// Token: 0x06001AF9 RID: 6905 RVA: 0x00055C74 File Offset: 0x00053E74
		private static string ReadUnicodeString(ref DataReader reader, uint end)
		{
			StringBuilder stringBuilder = new StringBuilder();
			while ((ulong)reader.Position + 2UL <= (ulong)end)
			{
				char c = reader.ReadChar();
				if (c == '\0')
				{
					return stringBuilder.ToString();
				}
				stringBuilder.Append(c);
			}
			return null;
		}

		// Token: 0x06001AFA RID: 6906 RVA: 0x00055CB4 File Offset: 0x00053EB4
		private static bool ReadAndCompareBytes(ref DataReader reader, uint end, byte[] bytes)
		{
			if ((ulong)reader.Position + (ulong)bytes.Length > (ulong)end)
			{
				return false;
			}
			for (int i = 0; i < bytes.Length; i++)
			{
				if (reader.ReadByte() != bytes[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06001AFB RID: 6907 RVA: 0x00055CF0 File Offset: 0x00053EF0
		public override IList<PdbConstant> GetConstants(ModuleDef module, GenericParamContext gpContext)
		{
			if (this.constants == null)
			{
				return Array2.Empty<PdbConstant>();
			}
			PdbConstant[] array = new PdbConstant[this.constants.Count];
			for (int i = 0; i < array.Length; i++)
			{
				DbiScope.ConstantInfo constantInfo = this.constants[i];
				StandAloneSig standAloneSig = module.ResolveToken(constantInfo.SignatureToken, gpContext) as StandAloneSig;
				FieldSig fieldSig = (standAloneSig == null) ? null : (standAloneSig.Signature as FieldSig);
				TypeSig type;
				if (fieldSig == null)
				{
					type = null;
				}
				else
				{
					type = fieldSig.Type;
				}
				array[i] = new PdbConstant(constantInfo.Name, type, constantInfo.Value);
			}
			return array;
		}

		// Token: 0x06001AFC RID: 6908 RVA: 0x00055D88 File Offset: 0x00053F88
		internal byte[] GetSymAttribute(string name)
		{
			if (this.oemInfos == null)
			{
				return null;
			}
			foreach (DbiScope.OemInfo oemInfo in this.oemInfos)
			{
				if (oemInfo.Name == name)
				{
					return oemInfo.Data;
				}
			}
			return null;
		}

		// Token: 0x040009D7 RID: 2519
		private readonly SymbolMethod method;

		// Token: 0x040009D8 RID: 2520
		private readonly SymbolScope parent;

		// Token: 0x040009D9 RID: 2521
		internal int startOffset;

		// Token: 0x040009DA RID: 2522
		internal int endOffset;

		// Token: 0x040009DB RID: 2523
		private readonly List<SymbolScope> childrenList;

		// Token: 0x040009DC RID: 2524
		private readonly List<SymbolVariable> localsList;

		// Token: 0x040009DD RID: 2525
		private readonly List<SymbolNamespace> namespacesList;

		// Token: 0x040009DF RID: 2527
		private List<DbiScope.OemInfo> oemInfos;

		// Token: 0x040009E0 RID: 2528
		private List<DbiScope.ConstantInfo> constants;

		// Token: 0x040009E1 RID: 2529
		private static readonly byte[] dotNetOemGuid = new byte[]
		{
			201,
			63,
			234,
			198,
			179,
			89,
			214,
			73,
			188,
			37,
			9,
			2,
			187,
			171,
			180,
			96
		};

		// Token: 0x02000343 RID: 835
		private readonly struct ConstantInfo
		{
			// Token: 0x06002367 RID: 9063 RVA: 0x0006E155 File Offset: 0x0006C355
			public ConstantInfo(string name, uint signatureToken, object value)
			{
				this.Name = name;
				this.SignatureToken = signatureToken;
				this.Value = value;
			}

			// Token: 0x040011BC RID: 4540
			public readonly string Name;

			// Token: 0x040011BD RID: 4541
			public readonly uint SignatureToken;

			// Token: 0x040011BE RID: 4542
			public readonly object Value;
		}

		// Token: 0x02000344 RID: 836
		internal readonly struct OemInfo
		{
			// Token: 0x06002368 RID: 9064 RVA: 0x0006E16C File Offset: 0x0006C36C
			public OemInfo(string name, byte[] data)
			{
				this.Name = name;
				this.Data = data;
			}

			// Token: 0x06002369 RID: 9065 RVA: 0x0006E17C File Offset: 0x0006C37C
			public override string ToString()
			{
				return this.Name + " = (" + this.Data.Length.ToString() + " bytes)";
			}

			// Token: 0x040011BF RID: 4543
			public readonly string Name;

			// Token: 0x040011C0 RID: 4544
			public readonly byte[] Data;
		}
	}
}
