using System;
using System.Collections.Generic;
using dnlib.DotNet.Emit;
using dnlib.DotNet.Pdb.Symbols;
using dnlib.Threading;

namespace dnlib.DotNet.Pdb
{
	// Token: 0x020001F8 RID: 504
	public sealed class PdbState
	{
		// Token: 0x17000819 RID: 2073
		// (get) Token: 0x060019A3 RID: 6563 RVA: 0x0004E7C2 File Offset: 0x0004C9C2
		// (set) Token: 0x060019A4 RID: 6564 RVA: 0x0004E7CA File Offset: 0x0004C9CA
		public PdbFileKind PdbFileKind { get; set; }

		// Token: 0x1700081A RID: 2074
		// (get) Token: 0x060019A5 RID: 6565 RVA: 0x0004E7D3 File Offset: 0x0004C9D3
		// (set) Token: 0x060019A6 RID: 6566 RVA: 0x0004E7DB File Offset: 0x0004C9DB
		public MethodDef UserEntryPoint
		{
			get
			{
				return this.userEntryPoint;
			}
			set
			{
				this.userEntryPoint = value;
			}
		}

		// Token: 0x1700081B RID: 2075
		// (get) Token: 0x060019A7 RID: 6567 RVA: 0x0004E7E4 File Offset: 0x0004C9E4
		public IEnumerable<PdbDocument> Documents
		{
			get
			{
				this.theLock.EnterWriteLock();
				IEnumerable<PdbDocument> result;
				try
				{
					result = new List<PdbDocument>(this.docDict.Values);
				}
				finally
				{
					this.theLock.ExitWriteLock();
				}
				return result;
			}
		}

		// Token: 0x1700081C RID: 2076
		// (get) Token: 0x060019A8 RID: 6568 RVA: 0x0004E82C File Offset: 0x0004CA2C
		public bool HasDocuments
		{
			get
			{
				this.theLock.EnterWriteLock();
				bool result;
				try
				{
					result = (this.docDict.Count > 0);
				}
				finally
				{
					this.theLock.ExitWriteLock();
				}
				return result;
			}
		}

		// Token: 0x060019A9 RID: 6569 RVA: 0x0004E874 File Offset: 0x0004CA74
		public PdbState(ModuleDef module, PdbFileKind pdbFileKind)
		{
			if (module == null)
			{
				throw new ArgumentNullException("module");
			}
			this.compiler = PdbState.CalculateCompiler(module);
			this.PdbFileKind = pdbFileKind;
			this.originalPdbFileKind = pdbFileKind;
		}

		// Token: 0x060019AA RID: 6570 RVA: 0x0004E8C8 File Offset: 0x0004CAC8
		public PdbState(SymbolReader reader, ModuleDefMD module)
		{
			if (module == null)
			{
				throw new ArgumentNullException("module");
			}
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			this.reader = reader;
			reader.Initialize(module);
			this.PdbFileKind = reader.PdbFileKind;
			this.originalPdbFileKind = reader.PdbFileKind;
			this.compiler = PdbState.CalculateCompiler(module);
			this.userEntryPoint = (module.ResolveToken(reader.UserEntryPoint) as MethodDef);
			IList<SymbolDocument> documents = reader.Documents;
			int count = documents.Count;
			for (int i = 0; i < count; i++)
			{
				this.Add_NoLock(documents[i]);
			}
		}

		// Token: 0x060019AB RID: 6571 RVA: 0x0004E980 File Offset: 0x0004CB80
		public PdbDocument Add(PdbDocument doc)
		{
			this.theLock.EnterWriteLock();
			PdbDocument result;
			try
			{
				result = this.Add_NoLock(doc);
			}
			finally
			{
				this.theLock.ExitWriteLock();
			}
			return result;
		}

		// Token: 0x060019AC RID: 6572 RVA: 0x0004E9C0 File Offset: 0x0004CBC0
		private PdbDocument Add_NoLock(PdbDocument doc)
		{
			PdbDocument result;
			if (this.docDict.TryGetValue(doc, out result))
			{
				return result;
			}
			this.docDict.Add(doc, doc);
			return doc;
		}

		// Token: 0x060019AD RID: 6573 RVA: 0x0004E9F0 File Offset: 0x0004CBF0
		private PdbDocument Add_NoLock(SymbolDocument symDoc)
		{
			PdbDocument pdbDocument = PdbDocument.CreatePartialForCompare(symDoc);
			PdbDocument result;
			if (this.docDict.TryGetValue(pdbDocument, out result))
			{
				return result;
			}
			pdbDocument.Initialize(symDoc);
			this.docDict.Add(pdbDocument, pdbDocument);
			return pdbDocument;
		}

		// Token: 0x060019AE RID: 6574 RVA: 0x0004EA2C File Offset: 0x0004CC2C
		public bool Remove(PdbDocument doc)
		{
			this.theLock.EnterWriteLock();
			bool result;
			try
			{
				result = this.docDict.Remove(doc);
			}
			finally
			{
				this.theLock.ExitWriteLock();
			}
			return result;
		}

		// Token: 0x060019AF RID: 6575 RVA: 0x0004EA70 File Offset: 0x0004CC70
		public PdbDocument GetExisting(PdbDocument doc)
		{
			this.theLock.EnterWriteLock();
			PdbDocument result;
			try
			{
				PdbDocument pdbDocument;
				this.docDict.TryGetValue(doc, out pdbDocument);
				result = pdbDocument;
			}
			finally
			{
				this.theLock.ExitWriteLock();
			}
			return result;
		}

		// Token: 0x060019B0 RID: 6576 RVA: 0x0004EAB8 File Offset: 0x0004CCB8
		public void RemoveAllDocuments()
		{
			this.RemoveAllDocuments(false);
		}

		// Token: 0x060019B1 RID: 6577 RVA: 0x0004EAC4 File Offset: 0x0004CCC4
		public List<PdbDocument> RemoveAllDocuments(bool returnDocs)
		{
			this.theLock.EnterWriteLock();
			List<PdbDocument> result;
			try
			{
				List<PdbDocument> list = returnDocs ? new List<PdbDocument>(this.docDict.Values) : null;
				this.docDict.Clear();
				result = list;
			}
			finally
			{
				this.theLock.ExitWriteLock();
			}
			return result;
		}

		// Token: 0x1700081D RID: 2077
		// (get) Token: 0x060019B2 RID: 6578 RVA: 0x0004EB20 File Offset: 0x0004CD20
		internal Compiler Compiler
		{
			get
			{
				return this.compiler;
			}
		}

		// Token: 0x060019B3 RID: 6579 RVA: 0x0004EB28 File Offset: 0x0004CD28
		internal void InitializeMethodBody(ModuleDefMD module, MethodDef ownerMethod, CilBody body)
		{
			if (this.reader == null)
			{
				return;
			}
			SymbolMethod method = this.reader.GetMethod(ownerMethod, 1);
			if (method != null)
			{
				PdbMethod pdbMethod = new PdbMethod();
				pdbMethod.Scope = this.CreateScope(module, GenericParamContext.Create(ownerMethod), body, method.RootScope);
				this.AddSequencePoints(body, method);
				body.PdbMethod = pdbMethod;
			}
		}

		// Token: 0x060019B4 RID: 6580 RVA: 0x0004EB80 File Offset: 0x0004CD80
		internal void InitializeCustomDebugInfos(MethodDef ownerMethod, CilBody body, IList<PdbCustomDebugInfo> customDebugInfos)
		{
			if (this.reader == null)
			{
				return;
			}
			SymbolMethod method = this.reader.GetMethod(ownerMethod, 1);
			if (method != null)
			{
				method.GetCustomDebugInfos(ownerMethod, body, customDebugInfos);
			}
		}

		// Token: 0x060019B5 RID: 6581 RVA: 0x0004EBB0 File Offset: 0x0004CDB0
		private static Compiler CalculateCompiler(ModuleDef module)
		{
			if (module == null)
			{
				return Compiler.Other;
			}
			foreach (AssemblyRef assemblyRef in module.GetAssemblyRefs())
			{
				if (assemblyRef.Name == PdbState.nameAssemblyVisualBasic || assemblyRef.Name == PdbState.nameAssemblyVisualBasicCore)
				{
					return Compiler.VisualBasic;
				}
			}
			return Compiler.Other;
		}

		// Token: 0x060019B6 RID: 6582 RVA: 0x0004EC28 File Offset: 0x0004CE28
		private void AddSequencePoints(CilBody body, SymbolMethod method)
		{
			int num = 0;
			IList<SymbolSequencePoint> sequencePoints = method.SequencePoints;
			int count = sequencePoints.Count;
			for (int i = 0; i < count; i++)
			{
				SymbolSequencePoint symbolSequencePoint = sequencePoints[i];
				Instruction instruction = PdbState.GetInstruction(body.Instructions, symbolSequencePoint.Offset, ref num);
				if (instruction != null)
				{
					SequencePoint sequencePoint = new SequencePoint
					{
						Document = this.Add_NoLock(symbolSequencePoint.Document),
						StartLine = symbolSequencePoint.Line,
						StartColumn = symbolSequencePoint.Column,
						EndLine = symbolSequencePoint.EndLine,
						EndColumn = symbolSequencePoint.EndColumn
					};
					instruction.SequencePoint = sequencePoint;
				}
			}
		}

		// Token: 0x060019B7 RID: 6583 RVA: 0x0004ECD0 File Offset: 0x0004CED0
		private PdbScope CreateScope(ModuleDefMD module, GenericParamContext gpContext, CilBody body, SymbolScope symScope)
		{
			if (symScope == null)
			{
				return null;
			}
			Stack<PdbState.CreateScopeState> stack = new Stack<PdbState.CreateScopeState>();
			PdbState.CreateScopeState createScopeState = new PdbState.CreateScopeState
			{
				SymScope = symScope
			};
			int num = PdbUtils.IsEndInclusive(this.originalPdbFileKind, this.Compiler) ? 1 : 0;
			for (;;)
			{
				int num2 = 0;
				createScopeState.PdbScope = new PdbScope
				{
					Start = PdbState.GetInstruction(body.Instructions, createScopeState.SymScope.StartOffset, ref num2),
					End = PdbState.GetInstruction(body.Instructions, createScopeState.SymScope.EndOffset + num, ref num2)
				};
				IList<PdbCustomDebugInfo> customDebugInfos = createScopeState.SymScope.CustomDebugInfos;
				int count = customDebugInfos.Count;
				for (int i = 0; i < count; i++)
				{
					createScopeState.PdbScope.CustomDebugInfos.Add(customDebugInfos[i]);
				}
				IList<SymbolVariable> locals = createScopeState.SymScope.Locals;
				count = locals.Count;
				for (int j = 0; j < count; j++)
				{
					SymbolVariable symbolVariable = locals[j];
					int index = symbolVariable.Index;
					if (index < body.Variables.Count)
					{
						Local local = body.Variables[index];
						string name = symbolVariable.Name;
						local.SetName(name);
						PdbLocalAttributes attributes = symbolVariable.Attributes;
						local.SetAttributes(attributes);
						PdbLocal pdbLocal = new PdbLocal(local, name, attributes);
						customDebugInfos = symbolVariable.CustomDebugInfos;
						int count2 = customDebugInfos.Count;
						for (int k = 0; k < count2; k++)
						{
							pdbLocal.CustomDebugInfos.Add(customDebugInfos[k]);
						}
						createScopeState.PdbScope.Variables.Add(pdbLocal);
					}
				}
				IList<SymbolNamespace> namespaces = createScopeState.SymScope.Namespaces;
				count = namespaces.Count;
				for (int l = 0; l < count; l++)
				{
					createScopeState.PdbScope.Namespaces.Add(namespaces[l].Name);
				}
				createScopeState.PdbScope.ImportScope = createScopeState.SymScope.ImportScope;
				IList<PdbConstant> constants = createScopeState.SymScope.GetConstants(module, gpContext);
				for (int m = 0; m < constants.Count; m++)
				{
					PdbConstant pdbConstant = constants[m];
					TypeSig typeSig = pdbConstant.Type.RemovePinnedAndModifiers();
					if (typeSig != null)
					{
						switch (typeSig.ElementType)
						{
						case ElementType.Void:
						case ElementType.I2:
						case ElementType.U2:
						case ElementType.I4:
						case ElementType.U4:
						case ElementType.I8:
						case ElementType.U8:
						case ElementType.R4:
						case ElementType.R8:
						case ElementType.Ptr:
						case ElementType.ByRef:
						case ElementType.ValueType:
						case ElementType.TypedByRef:
						case ElementType.I:
						case ElementType.U:
						case ElementType.FnPtr:
							goto IL_420;
						case ElementType.Boolean:
							if (pdbConstant.Value is short)
							{
								pdbConstant.Value = ((short)pdbConstant.Value != 0);
								goto IL_420;
							}
							goto IL_420;
						case ElementType.Char:
							if (pdbConstant.Value is ushort)
							{
								pdbConstant.Value = (char)((ushort)pdbConstant.Value);
								goto IL_420;
							}
							goto IL_420;
						case ElementType.I1:
							if (pdbConstant.Value is short)
							{
								pdbConstant.Value = (sbyte)((short)pdbConstant.Value);
								goto IL_420;
							}
							goto IL_420;
						case ElementType.U1:
							if (pdbConstant.Value is short)
							{
								pdbConstant.Value = (byte)((short)pdbConstant.Value);
								goto IL_420;
							}
							goto IL_420;
						case ElementType.String:
							if (this.PdbFileKind != PdbFileKind.WindowsPDB)
							{
								goto IL_420;
							}
							if (pdbConstant.Value is int && (int)pdbConstant.Value == 0)
							{
								pdbConstant.Value = null;
								goto IL_420;
							}
							if (pdbConstant.Value == null)
							{
								pdbConstant.Value = string.Empty;
								goto IL_420;
							}
							goto IL_420;
						case ElementType.Var:
						case ElementType.MVar:
						{
							GenericParam genericParam = ((GenericSig)typeSig).GenericParam;
							if (genericParam == null || genericParam.HasNotNullableValueTypeConstraint || !genericParam.HasReferenceTypeConstraint)
							{
								goto IL_420;
							}
							break;
						}
						case ElementType.GenericInst:
							if (((GenericInstSig)typeSig).GenericType is ValueTypeSig)
							{
								goto IL_420;
							}
							break;
						}
						if (pdbConstant.Value is int && (int)pdbConstant.Value == 0)
						{
							pdbConstant.Value = null;
						}
					}
					IL_420:
					createScopeState.PdbScope.Constants.Add(pdbConstant);
				}
				createScopeState.ChildrenIndex = 0;
				createScopeState.Children = createScopeState.SymScope.Children;
				while (createScopeState.ChildrenIndex >= createScopeState.Children.Count)
				{
					if (stack.Count == 0)
					{
						goto Block_25;
					}
					PdbScope pdbScope = createScopeState.PdbScope;
					createScopeState = stack.Pop();
					createScopeState.PdbScope.Scopes.Add(pdbScope);
					createScopeState.ChildrenIndex++;
				}
				SymbolScope symScope2 = createScopeState.Children[createScopeState.ChildrenIndex];
				stack.Push(createScopeState);
				createScopeState = new PdbState.CreateScopeState
				{
					SymScope = symScope2
				};
			}
			Block_25:
			return createScopeState.PdbScope;
		}

		// Token: 0x060019B8 RID: 6584 RVA: 0x0004F1C4 File Offset: 0x0004D3C4
		private static Instruction GetInstruction(IList<Instruction> instrs, int offset, ref int index)
		{
			if (instrs.Count > 0 && (long)offset > (long)((ulong)instrs[instrs.Count - 1].Offset))
			{
				return null;
			}
			int i = index;
			while (i < instrs.Count)
			{
				Instruction instruction = instrs[i];
				if ((ulong)instruction.Offset >= (ulong)((long)offset))
				{
					if ((ulong)instruction.Offset == (ulong)((long)offset))
					{
						index = i;
						return instruction;
					}
					break;
				}
				else
				{
					i++;
				}
			}
			int j = 0;
			while (j < index)
			{
				Instruction instruction2 = instrs[j];
				if ((ulong)instruction2.Offset >= (ulong)((long)offset))
				{
					if ((ulong)instruction2.Offset == (ulong)((long)offset))
					{
						index = j;
						return instruction2;
					}
					break;
				}
				else
				{
					j++;
				}
			}
			return null;
		}

		// Token: 0x060019B9 RID: 6585 RVA: 0x0004F25A File Offset: 0x0004D45A
		internal void InitializeCustomDebugInfos(MDToken token, GenericParamContext gpContext, IList<PdbCustomDebugInfo> result)
		{
			SymbolReader symbolReader = this.reader;
			if (symbolReader == null)
			{
				return;
			}
			symbolReader.GetCustomDebugInfos(token.ToInt32(), gpContext, result);
		}

		// Token: 0x060019BA RID: 6586 RVA: 0x0004F275 File Offset: 0x0004D475
		internal void Dispose()
		{
			SymbolReader symbolReader = this.reader;
			if (symbolReader == null)
			{
				return;
			}
			symbolReader.Dispose();
		}

		// Token: 0x0400093C RID: 2364
		private readonly SymbolReader reader;

		// Token: 0x0400093D RID: 2365
		private readonly Dictionary<PdbDocument, PdbDocument> docDict = new Dictionary<PdbDocument, PdbDocument>();

		// Token: 0x0400093E RID: 2366
		private MethodDef userEntryPoint;

		// Token: 0x0400093F RID: 2367
		private readonly Compiler compiler;

		// Token: 0x04000940 RID: 2368
		private readonly PdbFileKind originalPdbFileKind;

		// Token: 0x04000941 RID: 2369
		private readonly Lock theLock = Lock.Create();

		// Token: 0x04000943 RID: 2371
		private static readonly UTF8String nameAssemblyVisualBasic = new UTF8String("Microsoft.VisualBasic");

		// Token: 0x04000944 RID: 2372
		private static readonly UTF8String nameAssemblyVisualBasicCore = new UTF8String("Microsoft.VisualBasic.Core");

		// Token: 0x0200033F RID: 831
		private struct CreateScopeState
		{
			// Token: 0x040011AC RID: 4524
			public SymbolScope SymScope;

			// Token: 0x040011AD RID: 4525
			public PdbScope PdbScope;

			// Token: 0x040011AE RID: 4526
			public IList<SymbolScope> Children;

			// Token: 0x040011AF RID: 4527
			public int ChildrenIndex;
		}
	}
}
