using System;
using System.Collections.Generic;
using dnlib.DotNet.Emit;
using dnlib.DotNet.MD;
using dnlib.DotNet.Pdb.Symbols;
using dnlib.IO;

namespace dnlib.DotNet.Pdb.Portable
{
	// Token: 0x02000217 RID: 535
	internal sealed class PortablePdbReader : SymbolReader
	{
		// Token: 0x17000841 RID: 2113
		// (get) Token: 0x06001A82 RID: 6786 RVA: 0x00053E42 File Offset: 0x00052042
		public override PdbFileKind PdbFileKind
		{
			get
			{
				return this.pdbFileKind;
			}
		}

		// Token: 0x17000842 RID: 2114
		// (get) Token: 0x06001A83 RID: 6787 RVA: 0x00053E4C File Offset: 0x0005204C
		public override int UserEntryPoint
		{
			get
			{
				return this.pdbMetadata.PdbStream.EntryPoint.ToInt32();
			}
		}

		// Token: 0x17000843 RID: 2115
		// (get) Token: 0x06001A84 RID: 6788 RVA: 0x00053E71 File Offset: 0x00052071
		public override IList<SymbolDocument> Documents
		{
			get
			{
				return this.documents;
			}
		}

		// Token: 0x06001A85 RID: 6789 RVA: 0x00053E79 File Offset: 0x00052079
		public PortablePdbReader(DataReaderFactory pdbStream, PdbFileKind pdbFileKind)
		{
			this.pdbFileKind = pdbFileKind;
			this.pdbMetadata = MetadataFactory.CreateStandalonePortablePDB(pdbStream, true);
		}

		// Token: 0x06001A86 RID: 6790 RVA: 0x00053E98 File Offset: 0x00052098
		internal bool MatchesModule(Guid pdbGuid, uint timestamp, uint age)
		{
			PdbStream pdbStream = this.pdbMetadata.PdbStream;
			if (pdbStream != null)
			{
				byte[] id = pdbStream.Id;
				Array.Resize<byte>(ref id, 16);
				return !(new Guid(id) != pdbGuid) && BitConverter.ToUInt32(pdbStream.Id, 16) == timestamp && age == 1U;
			}
			return false;
		}

		// Token: 0x06001A87 RID: 6791 RVA: 0x00053EEF File Offset: 0x000520EF
		public override void Initialize(ModuleDef module)
		{
			this.module = module;
			this.documents = this.ReadDocuments();
		}

		// Token: 0x06001A88 RID: 6792 RVA: 0x00053F04 File Offset: 0x00052104
		private static Guid GetLanguageVendor(Guid language)
		{
			if (language == PdbDocumentConstants.LanguageCSharp || language == PdbDocumentConstants.LanguageVisualBasic || language == PdbDocumentConstants.LanguageFSharp)
			{
				return PdbDocumentConstants.LanguageVendorMicrosoft;
			}
			return Guid.Empty;
		}

		// Token: 0x06001A89 RID: 6793 RVA: 0x00053F38 File Offset: 0x00052138
		private SymbolDocument[] ReadDocuments()
		{
			SymbolDocument[] array = new SymbolDocument[this.pdbMetadata.TablesStream.DocumentTable.Rows];
			DocumentNameReader documentNameReader = new DocumentNameReader(this.pdbMetadata.BlobStream);
			List<PdbCustomDebugInfo> list = ListCache<PdbCustomDebugInfo>.AllocList();
			GenericParamContext gpContext = default(GenericParamContext);
			for (int i = 0; i < array.Length; i++)
			{
				RawDocumentRow rawDocumentRow;
				this.pdbMetadata.TablesStream.TryReadDocumentRow((uint)(i + 1), out rawDocumentRow);
				string url = documentNameReader.ReadDocumentName(rawDocumentRow.Name);
				Guid language = this.pdbMetadata.GuidStream.Read(rawDocumentRow.Language) ?? Guid.Empty;
				Guid languageVendor = PortablePdbReader.GetLanguageVendor(language);
				Guid documentTypeText = PdbDocumentConstants.DocumentTypeText;
				Guid checkSumAlgorithmId = this.pdbMetadata.GuidStream.Read(rawDocumentRow.HashAlgorithm) ?? Guid.Empty;
				byte[] checkSum = this.pdbMetadata.BlobStream.ReadNoNull(rawDocumentRow.Hash);
				int token = new MDToken(Table.Document, i + 1).ToInt32();
				list.Clear();
				this.GetCustomDebugInfos(token, gpContext, list);
				PdbCustomDebugInfo[] customDebugInfos = (list.Count == 0) ? Array2.Empty<PdbCustomDebugInfo>() : list.ToArray();
				array[i] = new SymbolDocumentImpl(url, language, languageVendor, documentTypeText, checkSumAlgorithmId, checkSum, customDebugInfos);
			}
			ListCache<PdbCustomDebugInfo>.Free(ref list);
			return array;
		}

		// Token: 0x06001A8A RID: 6794 RVA: 0x000540A8 File Offset: 0x000522A8
		private bool TryGetSymbolDocument(uint rid, out SymbolDocument document)
		{
			int num = (int)(rid - 1U);
			if (num >= this.documents.Length)
			{
				document = null;
				return false;
			}
			document = this.documents[num];
			return true;
		}

		// Token: 0x06001A8B RID: 6795 RVA: 0x000540D4 File Offset: 0x000522D4
		public override SymbolMethod GetMethod(MethodDef method, int version)
		{
			if (version != 1)
			{
				return null;
			}
			MDTable methodDebugInformationTable = this.pdbMetadata.TablesStream.MethodDebugInformationTable;
			uint rid = method.Rid;
			if (!methodDebugInformationTable.IsValidRID(rid))
			{
				return null;
			}
			SymbolSequencePoint[] sequencePoints = this.ReadSequencePoints(rid) ?? Array2.Empty<SymbolSequencePoint>();
			GenericParamContext gpContext = GenericParamContext.Create(method);
			SymbolScopeImpl symbolScopeImpl = this.ReadScope(rid, gpContext);
			int kickoffMethod = this.GetKickoffMethod(rid);
			SymbolMethodImpl symbolMethodImpl = new SymbolMethodImpl(this, method.MDToken.ToInt32(), symbolScopeImpl, sequencePoints, kickoffMethod);
			symbolScopeImpl.method = symbolMethodImpl;
			return symbolMethodImpl;
		}

		// Token: 0x06001A8C RID: 6796 RVA: 0x00054158 File Offset: 0x00052358
		private int GetKickoffMethod(uint methodRid)
		{
			uint stateMachineMethodRid = this.pdbMetadata.GetStateMachineMethodRid(methodRid);
			if (stateMachineMethodRid == 0U)
			{
				return 0;
			}
			RawStateMachineMethodRow rawStateMachineMethodRow;
			if (!this.pdbMetadata.TablesStream.TryReadStateMachineMethodRow(stateMachineMethodRid, out rawStateMachineMethodRow))
			{
				return 0;
			}
			return (int)(100663296U + rawStateMachineMethodRow.KickoffMethod);
		}

		// Token: 0x06001A8D RID: 6797 RVA: 0x0005419C File Offset: 0x0005239C
		private SymbolSequencePoint[] ReadSequencePoints(uint methodRid)
		{
			if (!this.pdbMetadata.TablesStream.MethodDebugInformationTable.IsValidRID(methodRid))
			{
				return null;
			}
			RawMethodDebugInformationRow rawMethodDebugInformationRow;
			if (!this.pdbMetadata.TablesStream.TryReadMethodDebugInformationRow(methodRid, out rawMethodDebugInformationRow))
			{
				return null;
			}
			if (rawMethodDebugInformationRow.SequencePoints == 0U)
			{
				return null;
			}
			uint num = rawMethodDebugInformationRow.Document;
			DataReader dataReader;
			if (!this.pdbMetadata.BlobStream.TryCreateReader(rawMethodDebugInformationRow.SequencePoints, out dataReader))
			{
				return null;
			}
			List<SymbolSequencePoint> list = ListCache<SymbolSequencePoint>.AllocList();
			dataReader.ReadCompressedUInt32();
			if (num == 0U)
			{
				num = dataReader.ReadCompressedUInt32();
			}
			SymbolDocument symbolDocument;
			this.TryGetSymbolDocument(num, out symbolDocument);
			uint num2 = uint.MaxValue;
			int num3 = -1;
			int num4 = 0;
			bool flag = false;
			while (dataReader.Position < dataReader.Length)
			{
				uint num5 = dataReader.ReadCompressedUInt32();
				if (num5 == 0U && flag)
				{
					num = dataReader.ReadCompressedUInt32();
					this.TryGetSymbolDocument(num, out symbolDocument);
				}
				else
				{
					if (symbolDocument == null)
					{
						return null;
					}
					SymbolSequencePoint item = new SymbolSequencePoint
					{
						Document = symbolDocument
					};
					if (num2 == 4294967295U)
					{
						num2 = num5;
					}
					else
					{
						if (num5 == 0U)
						{
							return null;
						}
						num2 += num5;
					}
					item.Offset = (int)num2;
					uint num6 = dataReader.ReadCompressedUInt32();
					int num7 = (int)((num6 == 0U) ? dataReader.ReadCompressedUInt32() : ((uint)dataReader.ReadCompressedInt32()));
					if (num6 == 0U && num7 == 0)
					{
						item.Line = 16707566;
						item.EndLine = 16707566;
						item.Column = 0;
						item.EndColumn = 0;
					}
					else
					{
						if (num3 < 0)
						{
							num3 = (int)dataReader.ReadCompressedUInt32();
							num4 = (int)dataReader.ReadCompressedUInt32();
						}
						else
						{
							num3 += dataReader.ReadCompressedInt32();
							num4 += dataReader.ReadCompressedInt32();
						}
						item.Line = num3;
						item.EndLine = num3 + (int)num6;
						item.Column = num4;
						item.EndColumn = num4 + num7;
					}
					list.Add(item);
				}
				flag = true;
			}
			return ListCache<SymbolSequencePoint>.FreeAndToArray(ref list);
		}

		// Token: 0x06001A8E RID: 6798 RVA: 0x00054374 File Offset: 0x00052574
		private SymbolScopeImpl ReadScope(uint methodRid, GenericParamContext gpContext)
		{
			RidList localScopeRidList = this.pdbMetadata.GetLocalScopeRidList(methodRid);
			SymbolScopeImpl symbolScopeImpl = null;
			if (localScopeRidList.Count != 0)
			{
				List<PdbCustomDebugInfo> list = ListCache<PdbCustomDebugInfo>.AllocList();
				List<SymbolScopeImpl> list2 = ListCache<SymbolScopeImpl>.AllocList();
				ImportScopeBlobReader importScopeBlobReader = new ImportScopeBlobReader(this.module, this.pdbMetadata.BlobStream);
				for (int i = 0; i < localScopeRidList.Count; i++)
				{
					uint num = localScopeRidList[i];
					int token = new MDToken(Table.LocalScope, num).ToInt32();
					RawLocalScopeRow rawLocalScopeRow;
					this.pdbMetadata.TablesStream.TryReadLocalScopeRow(num, out rawLocalScopeRow);
					uint startOffset = rawLocalScopeRow.StartOffset;
					uint num2 = startOffset + rawLocalScopeRow.Length;
					SymbolScopeImpl symbolScopeImpl2 = null;
					while (list2.Count > 0)
					{
						SymbolScopeImpl symbolScopeImpl3 = list2[list2.Count - 1];
						if ((ulong)startOffset >= (ulong)((long)symbolScopeImpl3.StartOffset) && (ulong)num2 <= (ulong)((long)symbolScopeImpl3.EndOffset))
						{
							symbolScopeImpl2 = symbolScopeImpl3;
							break;
						}
						list2.RemoveAt(list2.Count - 1);
					}
					list.Clear();
					this.GetCustomDebugInfos(token, gpContext, list);
					PdbCustomDebugInfo[] customDebugInfos = (list.Count == 0) ? Array2.Empty<PdbCustomDebugInfo>() : list.ToArray();
					SymbolScopeImpl symbolScopeImpl4 = new SymbolScopeImpl(this, symbolScopeImpl2, (int)startOffset, (int)num2, customDebugInfos);
					if (symbolScopeImpl == null)
					{
						symbolScopeImpl = symbolScopeImpl4;
					}
					list2.Add(symbolScopeImpl4);
					if (symbolScopeImpl2 != null)
					{
						symbolScopeImpl2.childrenList.Add(symbolScopeImpl4);
					}
					symbolScopeImpl4.importScope = this.ReadPdbImportScope(ref importScopeBlobReader, rawLocalScopeRow.ImportScope, gpContext);
					uint variableListEnd;
					uint constantListEnd;
					this.GetEndOfLists(num, out variableListEnd, out constantListEnd);
					this.ReadVariables(symbolScopeImpl4, gpContext, rawLocalScopeRow.VariableList, variableListEnd);
					this.ReadConstants(symbolScopeImpl4, rawLocalScopeRow.ConstantList, constantListEnd);
				}
				ListCache<SymbolScopeImpl>.Free(ref list2);
				ListCache<PdbCustomDebugInfo>.Free(ref list);
			}
			return symbolScopeImpl ?? new SymbolScopeImpl(this, null, 0, int.MaxValue, Array2.Empty<PdbCustomDebugInfo>());
		}

		// Token: 0x06001A8F RID: 6799 RVA: 0x00054534 File Offset: 0x00052734
		private void GetEndOfLists(uint scopeRid, out uint variableListEnd, out uint constantListEnd)
		{
			uint rid = scopeRid + 1U;
			RawLocalScopeRow rawLocalScopeRow;
			if (!this.pdbMetadata.TablesStream.TryReadLocalScopeRow(rid, out rawLocalScopeRow))
			{
				variableListEnd = this.pdbMetadata.TablesStream.LocalVariableTable.Rows + 1U;
				constantListEnd = this.pdbMetadata.TablesStream.LocalConstantTable.Rows + 1U;
				return;
			}
			variableListEnd = rawLocalScopeRow.VariableList;
			constantListEnd = rawLocalScopeRow.ConstantList;
		}

		// Token: 0x06001A90 RID: 6800 RVA: 0x000545A0 File Offset: 0x000527A0
		private PdbImportScope ReadPdbImportScope(ref ImportScopeBlobReader importScopeBlobReader, uint importScope, GenericParamContext gpContext)
		{
			if (importScope == 0U)
			{
				return null;
			}
			PdbImportScope pdbImportScope = null;
			PdbImportScope pdbImportScope2 = null;
			int num = 0;
			while (importScope != 0U)
			{
				if (num >= 1000)
				{
					return null;
				}
				int token = new MDToken(Table.ImportScope, importScope).ToInt32();
				RawImportScopeRow rawImportScopeRow;
				if (!this.pdbMetadata.TablesStream.TryReadImportScopeRow(importScope, out rawImportScopeRow))
				{
					return null;
				}
				PdbImportScope pdbImportScope3 = new PdbImportScope();
				this.GetCustomDebugInfos(token, gpContext, pdbImportScope3.CustomDebugInfos);
				if (pdbImportScope == null)
				{
					pdbImportScope = pdbImportScope3;
				}
				if (pdbImportScope2 != null)
				{
					pdbImportScope2.Parent = pdbImportScope3;
				}
				importScopeBlobReader.Read(rawImportScopeRow.Imports, pdbImportScope3.Imports);
				pdbImportScope2 = pdbImportScope3;
				importScope = rawImportScopeRow.Parent;
				num++;
			}
			return pdbImportScope;
		}

		// Token: 0x06001A91 RID: 6801 RVA: 0x00054640 File Offset: 0x00052840
		private void ReadVariables(SymbolScopeImpl scope, GenericParamContext gpContext, uint variableList, uint variableListEnd)
		{
			if (variableList == 0U)
			{
				return;
			}
			if (variableList >= variableListEnd)
			{
				return;
			}
			MDTable localVariableTable = this.pdbMetadata.TablesStream.LocalVariableTable;
			if (!localVariableTable.IsValidRID(variableListEnd - 1U))
			{
				return;
			}
			if (!localVariableTable.IsValidRID(variableList))
			{
				return;
			}
			List<PdbCustomDebugInfo> list = ListCache<PdbCustomDebugInfo>.AllocList();
			for (uint num = variableList; num < variableListEnd; num += 1U)
			{
				int token = new MDToken(Table.LocalVariable, num).ToInt32();
				list.Clear();
				this.GetCustomDebugInfos(token, gpContext, list);
				PdbCustomDebugInfo[] customDebugInfos = (list.Count == 0) ? Array2.Empty<PdbCustomDebugInfo>() : list.ToArray();
				RawLocalVariableRow rawLocalVariableRow;
				this.pdbMetadata.TablesStream.TryReadLocalVariableRow(num, out rawLocalVariableRow);
				UTF8String s = this.pdbMetadata.StringsStream.Read(rawLocalVariableRow.Name);
				scope.localsList.Add(new SymbolVariableImpl(s, PortablePdbReader.ToSymbolVariableAttributes(rawLocalVariableRow.Attributes), (int)rawLocalVariableRow.Index, customDebugInfos));
			}
			ListCache<PdbCustomDebugInfo>.Free(ref list);
		}

		// Token: 0x06001A92 RID: 6802 RVA: 0x00054730 File Offset: 0x00052930
		private static PdbLocalAttributes ToSymbolVariableAttributes(ushort attributes)
		{
			PdbLocalAttributes pdbLocalAttributes = PdbLocalAttributes.None;
			if ((attributes & 1) != 0)
			{
				pdbLocalAttributes |= PdbLocalAttributes.DebuggerHidden;
			}
			return pdbLocalAttributes;
		}

		// Token: 0x06001A93 RID: 6803 RVA: 0x0005474C File Offset: 0x0005294C
		private void ReadConstants(SymbolScopeImpl scope, uint constantList, uint constantListEnd)
		{
			if (constantList == 0U)
			{
				return;
			}
			if (constantList >= constantListEnd)
			{
				return;
			}
			MDTable localConstantTable = this.pdbMetadata.TablesStream.LocalConstantTable;
			if (!localConstantTable.IsValidRID(constantListEnd - 1U))
			{
				return;
			}
			if (!localConstantTable.IsValidRID(constantList))
			{
				return;
			}
			scope.SetConstants(this.pdbMetadata, constantList, constantListEnd);
		}

		// Token: 0x06001A94 RID: 6804 RVA: 0x00054798 File Offset: 0x00052998
		internal void GetCustomDebugInfos(SymbolMethodImpl symMethod, MethodDef method, CilBody body, IList<PdbCustomDebugInfo> result)
		{
			PdbAsyncMethodSteppingInformationCustomDebugInfo pdbAsyncMethodSteppingInformationCustomDebugInfo;
			this.GetCustomDebugInfos(method.MDToken.ToInt32(), GenericParamContext.Create(method), result, method, body, out pdbAsyncMethodSteppingInformationCustomDebugInfo);
			if (pdbAsyncMethodSteppingInformationCustomDebugInfo != null)
			{
				PdbAsyncMethodCustomDebugInfo pdbAsyncMethodCustomDebugInfo = this.TryCreateAsyncMethod(this.module, symMethod.KickoffMethod, pdbAsyncMethodSteppingInformationCustomDebugInfo.AsyncStepInfos, pdbAsyncMethodSteppingInformationCustomDebugInfo.CatchHandler);
				if (pdbAsyncMethodCustomDebugInfo != null)
				{
					result.Add(pdbAsyncMethodCustomDebugInfo);
					return;
				}
			}
			else if (symMethod.KickoffMethod != 0)
			{
				PdbIteratorMethodCustomDebugInfo pdbIteratorMethodCustomDebugInfo = this.TryCreateIteratorMethod(this.module, symMethod.KickoffMethod);
				if (pdbIteratorMethodCustomDebugInfo != null)
				{
					result.Add(pdbIteratorMethodCustomDebugInfo);
				}
			}
		}

		// Token: 0x06001A95 RID: 6805 RVA: 0x0005481C File Offset: 0x00052A1C
		private PdbAsyncMethodCustomDebugInfo TryCreateAsyncMethod(ModuleDef module, int asyncKickoffMethod, IList<PdbAsyncStepInfo> asyncStepInfos, Instruction asyncCatchHandler)
		{
			MDToken mdToken = new MDToken(asyncKickoffMethod);
			if (mdToken.Table != Table.Method)
			{
				return null;
			}
			PdbAsyncMethodCustomDebugInfo pdbAsyncMethodCustomDebugInfo = new PdbAsyncMethodCustomDebugInfo(asyncStepInfos.Count);
			pdbAsyncMethodCustomDebugInfo.KickoffMethod = (module.ResolveToken(mdToken) as MethodDef);
			pdbAsyncMethodCustomDebugInfo.CatchHandlerInstruction = asyncCatchHandler;
			int count = asyncStepInfos.Count;
			for (int i = 0; i < count; i++)
			{
				pdbAsyncMethodCustomDebugInfo.StepInfos.Add(asyncStepInfos[i]);
			}
			return pdbAsyncMethodCustomDebugInfo;
		}

		// Token: 0x06001A96 RID: 6806 RVA: 0x0005488C File Offset: 0x00052A8C
		private PdbIteratorMethodCustomDebugInfo TryCreateIteratorMethod(ModuleDef module, int iteratorKickoffMethod)
		{
			MDToken mdToken = new MDToken(iteratorKickoffMethod);
			if (mdToken.Table != Table.Method)
			{
				return null;
			}
			return new PdbIteratorMethodCustomDebugInfo(module.ResolveToken(mdToken) as MethodDef);
		}

		// Token: 0x06001A97 RID: 6807 RVA: 0x000548C0 File Offset: 0x00052AC0
		public override void GetCustomDebugInfos(int token, GenericParamContext gpContext, IList<PdbCustomDebugInfo> result)
		{
			PdbAsyncMethodSteppingInformationCustomDebugInfo pdbAsyncMethodSteppingInformationCustomDebugInfo;
			this.GetCustomDebugInfos(token, gpContext, result, null, null, out pdbAsyncMethodSteppingInformationCustomDebugInfo);
		}

		// Token: 0x06001A98 RID: 6808 RVA: 0x000548DC File Offset: 0x00052ADC
		private void GetCustomDebugInfos(int token, GenericParamContext gpContext, IList<PdbCustomDebugInfo> result, MethodDef methodOpt, CilBody bodyOpt, out PdbAsyncMethodSteppingInformationCustomDebugInfo asyncStepInfo)
		{
			asyncStepInfo = null;
			MDToken mdtoken = new MDToken(token);
			RidList customDebugInformationRidList = this.pdbMetadata.GetCustomDebugInformationRidList(mdtoken.Table, mdtoken.Rid);
			if (customDebugInformationRidList.Count == 0)
			{
				return;
			}
			TypeDef typeOpt = (methodOpt != null) ? methodOpt.DeclaringType : null;
			for (int i = 0; i < customDebugInformationRidList.Count; i++)
			{
				uint rid = customDebugInformationRidList[i];
				RawCustomDebugInformationRow rawCustomDebugInformationRow;
				if (this.pdbMetadata.TablesStream.TryReadCustomDebugInformationRow(rid, out rawCustomDebugInformationRow))
				{
					Guid? guid = this.pdbMetadata.GuidStream.Read(rawCustomDebugInformationRow.Kind);
					DataReader dataReader;
					if (this.pdbMetadata.BlobStream.TryCreateReader(rawCustomDebugInformationRow.Value, out dataReader) && guid != null)
					{
						PdbCustomDebugInfo pdbCustomDebugInfo = PortablePdbCustomDebugInfoReader.Read(this.module, typeOpt, bodyOpt, gpContext, guid.Value, ref dataReader);
						if (pdbCustomDebugInfo != null)
						{
							PdbAsyncMethodSteppingInformationCustomDebugInfo pdbAsyncMethodSteppingInformationCustomDebugInfo = pdbCustomDebugInfo as PdbAsyncMethodSteppingInformationCustomDebugInfo;
							if (pdbAsyncMethodSteppingInformationCustomDebugInfo != null)
							{
								asyncStepInfo = pdbAsyncMethodSteppingInformationCustomDebugInfo;
							}
							else
							{
								result.Add(pdbCustomDebugInfo);
							}
						}
					}
				}
			}
		}

		// Token: 0x06001A99 RID: 6809 RVA: 0x000549D7 File Offset: 0x00052BD7
		public override void Dispose()
		{
			this.pdbMetadata.Dispose();
		}

		// Token: 0x0400099C RID: 2460
		private readonly PdbFileKind pdbFileKind;

		// Token: 0x0400099D RID: 2461
		private ModuleDef module;

		// Token: 0x0400099E RID: 2462
		private readonly Metadata pdbMetadata;

		// Token: 0x0400099F RID: 2463
		private SymbolDocument[] documents;
	}
}
