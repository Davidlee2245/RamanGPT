using System;
using System.Collections.Generic;
using System.IO;
using dnlib.DotNet.Emit;
using dnlib.DotNet.MD;
using dnlib.IO;

namespace dnlib.DotNet.Pdb.Portable
{
	// Token: 0x02000214 RID: 532
	internal struct PortablePdbCustomDebugInfoReader
	{
		// Token: 0x06001A63 RID: 6755 RVA: 0x00053230 File Offset: 0x00051430
		public static PdbCustomDebugInfo Read(ModuleDef module, TypeDef typeOpt, CilBody bodyOpt, GenericParamContext gpContext, Guid kind, ref DataReader reader)
		{
			try
			{
				return new PortablePdbCustomDebugInfoReader(module, typeOpt, bodyOpt, gpContext, ref reader).Read(kind);
			}
			catch (ArgumentException)
			{
			}
			catch (OutOfMemoryException)
			{
			}
			catch (IOException)
			{
			}
			return null;
		}

		// Token: 0x06001A64 RID: 6756 RVA: 0x0005328C File Offset: 0x0005148C
		private PortablePdbCustomDebugInfoReader(ModuleDef module, TypeDef typeOpt, CilBody bodyOpt, GenericParamContext gpContext, ref DataReader reader)
		{
			this.module = module;
			this.typeOpt = typeOpt;
			this.bodyOpt = bodyOpt;
			this.gpContext = gpContext;
			this.reader = reader;
		}

		// Token: 0x06001A65 RID: 6757 RVA: 0x000532B8 File Offset: 0x000514B8
		private PdbCustomDebugInfo Read(Guid kind)
		{
			if (kind == CustomDebugInfoGuids.AsyncMethodSteppingInformationBlob)
			{
				return this.ReadAsyncMethodSteppingInformationBlob();
			}
			if (kind == CustomDebugInfoGuids.DefaultNamespace)
			{
				return this.ReadDefaultNamespace();
			}
			if (kind == CustomDebugInfoGuids.DynamicLocalVariables)
			{
				return this.ReadDynamicLocalVariables((long)((ulong)this.reader.Length));
			}
			if (kind == CustomDebugInfoGuids.EmbeddedSource)
			{
				return this.ReadEmbeddedSource();
			}
			if (kind == CustomDebugInfoGuids.EncLambdaAndClosureMap)
			{
				return this.ReadEncLambdaAndClosureMap((long)((ulong)this.reader.Length));
			}
			if (kind == CustomDebugInfoGuids.EncLocalSlotMap)
			{
				return this.ReadEncLocalSlotMap((long)((ulong)this.reader.Length));
			}
			if (kind == CustomDebugInfoGuids.SourceLink)
			{
				return this.ReadSourceLink();
			}
			if (kind == CustomDebugInfoGuids.StateMachineHoistedLocalScopes)
			{
				return this.ReadStateMachineHoistedLocalScopes();
			}
			if (kind == CustomDebugInfoGuids.TupleElementNames)
			{
				return this.ReadTupleElementNames();
			}
			return new PdbUnknownCustomDebugInfo(kind, this.reader.ReadRemainingBytes());
		}

		// Token: 0x06001A66 RID: 6758 RVA: 0x000533B0 File Offset: 0x000515B0
		private PdbCustomDebugInfo ReadAsyncMethodSteppingInformationBlob()
		{
			if (this.bodyOpt == null)
			{
				return null;
			}
			uint num = this.reader.ReadUInt32() - 1U;
			Instruction instruction;
			if (num == 4294967295U)
			{
				instruction = null;
			}
			else
			{
				instruction = this.GetInstruction(num);
				if (instruction == null)
				{
					return null;
				}
			}
			PdbAsyncMethodSteppingInformationCustomDebugInfo pdbAsyncMethodSteppingInformationCustomDebugInfo = new PdbAsyncMethodSteppingInformationCustomDebugInfo();
			pdbAsyncMethodSteppingInformationCustomDebugInfo.CatchHandler = instruction;
			while (this.reader.Position < this.reader.Length)
			{
				Instruction instruction2 = this.GetInstruction(this.reader.ReadUInt32());
				if (instruction2 == null)
				{
					return null;
				}
				uint offset = this.reader.ReadUInt32();
				uint rid = this.reader.ReadCompressedUInt32();
				MDToken mdtoken = new MDToken(Table.Method, rid);
				MethodDef methodDef;
				Instruction instruction3;
				if (this.gpContext.Method != null && mdtoken == this.gpContext.Method.MDToken)
				{
					methodDef = this.gpContext.Method;
					instruction3 = this.GetInstruction(offset);
				}
				else
				{
					methodDef = (this.module.ResolveToken(mdtoken, this.gpContext) as MethodDef);
					if (methodDef == null)
					{
						return null;
					}
					instruction3 = PortablePdbCustomDebugInfoReader.GetInstruction(methodDef, offset);
				}
				if (instruction3 == null)
				{
					return null;
				}
				pdbAsyncMethodSteppingInformationCustomDebugInfo.AsyncStepInfos.Add(new PdbAsyncStepInfo(instruction2, methodDef, instruction3));
			}
			return pdbAsyncMethodSteppingInformationCustomDebugInfo;
		}

		// Token: 0x06001A67 RID: 6759 RVA: 0x000534D8 File Offset: 0x000516D8
		private PdbCustomDebugInfo ReadDefaultNamespace()
		{
			return new PdbDefaultNamespaceCustomDebugInfo(this.reader.ReadUtf8String((int)this.reader.BytesLeft));
		}

		// Token: 0x06001A68 RID: 6760 RVA: 0x000534F8 File Offset: 0x000516F8
		private PdbCustomDebugInfo ReadDynamicLocalVariables(long recPosEnd)
		{
			bool[] array = new bool[this.reader.Length * 8U];
			int num = 0;
			while (this.reader.Position < this.reader.Length)
			{
				int num2 = (int)this.reader.ReadByte();
				for (int i = 1; i < 256; i <<= 1)
				{
					array[num++] = ((num2 & i) != 0);
				}
			}
			return new PdbDynamicLocalVariablesCustomDebugInfo(array);
		}

		// Token: 0x06001A69 RID: 6761 RVA: 0x00053563 File Offset: 0x00051763
		private PdbCustomDebugInfo ReadEmbeddedSource()
		{
			return new PdbEmbeddedSourceCustomDebugInfo(this.reader.ReadRemainingBytes());
		}

		// Token: 0x06001A6A RID: 6762 RVA: 0x00053575 File Offset: 0x00051775
		private PdbCustomDebugInfo ReadEncLambdaAndClosureMap(long recPosEnd)
		{
			return new PdbEditAndContinueLambdaMapCustomDebugInfo(this.reader.ReadBytes((int)(recPosEnd - (long)((ulong)this.reader.Position))));
		}

		// Token: 0x06001A6B RID: 6763 RVA: 0x00053596 File Offset: 0x00051796
		private PdbCustomDebugInfo ReadEncLocalSlotMap(long recPosEnd)
		{
			return new PdbEditAndContinueLocalSlotMapCustomDebugInfo(this.reader.ReadBytes((int)(recPosEnd - (long)((ulong)this.reader.Position))));
		}

		// Token: 0x06001A6C RID: 6764 RVA: 0x000535B7 File Offset: 0x000517B7
		private PdbCustomDebugInfo ReadSourceLink()
		{
			return new PdbSourceLinkCustomDebugInfo(this.reader.ReadRemainingBytes());
		}

		// Token: 0x06001A6D RID: 6765 RVA: 0x000535CC File Offset: 0x000517CC
		private PdbCustomDebugInfo ReadStateMachineHoistedLocalScopes()
		{
			if (this.bodyOpt == null)
			{
				return null;
			}
			int num = (int)(this.reader.Length / 8U);
			PdbStateMachineHoistedLocalScopesCustomDebugInfo pdbStateMachineHoistedLocalScopesCustomDebugInfo = new PdbStateMachineHoistedLocalScopesCustomDebugInfo(num);
			for (int i = 0; i < num; i++)
			{
				uint num2 = this.reader.ReadUInt32();
				uint num3 = this.reader.ReadUInt32();
				if (num2 == 0U && num3 == 0U)
				{
					pdbStateMachineHoistedLocalScopesCustomDebugInfo.Scopes.Add(default(StateMachineHoistedLocalScope));
				}
				else
				{
					Instruction instruction = this.GetInstruction(num2);
					Instruction instruction2 = this.GetInstruction(num2 + num3);
					if (instruction == null)
					{
						return null;
					}
					pdbStateMachineHoistedLocalScopesCustomDebugInfo.Scopes.Add(new StateMachineHoistedLocalScope(instruction, instruction2));
				}
			}
			return pdbStateMachineHoistedLocalScopesCustomDebugInfo;
		}

		// Token: 0x06001A6E RID: 6766 RVA: 0x0005366C File Offset: 0x0005186C
		private PdbCustomDebugInfo ReadTupleElementNames()
		{
			PortablePdbTupleElementNamesCustomDebugInfo portablePdbTupleElementNamesCustomDebugInfo = new PortablePdbTupleElementNamesCustomDebugInfo();
			while (this.reader.Position < this.reader.Length)
			{
				string item = this.ReadUTF8Z((long)((ulong)this.reader.Length));
				portablePdbTupleElementNamesCustomDebugInfo.Names.Add(item);
			}
			return portablePdbTupleElementNamesCustomDebugInfo;
		}

		// Token: 0x06001A6F RID: 6767 RVA: 0x000536B9 File Offset: 0x000518B9
		private string ReadUTF8Z(long recPosEnd)
		{
			if ((ulong)this.reader.Position > (ulong)recPosEnd)
			{
				return null;
			}
			return this.reader.TryReadZeroTerminatedUtf8String();
		}

		// Token: 0x06001A70 RID: 6768 RVA: 0x000536D8 File Offset: 0x000518D8
		private Instruction GetInstruction(uint offset)
		{
			IList<Instruction> instructions = this.bodyOpt.Instructions;
			int num = 0;
			int num2 = instructions.Count - 1;
			while (num <= num2 && num2 != -1)
			{
				int num3 = (num + num2) / 2;
				Instruction instruction = instructions[num3];
				if (instruction.Offset == offset)
				{
					return instruction;
				}
				if (offset < instruction.Offset)
				{
					num2 = num3 - 1;
				}
				else
				{
					num = num3 + 1;
				}
			}
			return null;
		}

		// Token: 0x06001A71 RID: 6769 RVA: 0x00053738 File Offset: 0x00051938
		private static Instruction GetInstruction(MethodDef method, uint offset)
		{
			if (method == null)
			{
				return null;
			}
			CilBody body = method.Body;
			if (body == null)
			{
				return null;
			}
			IList<Instruction> instructions = body.Instructions;
			int num = 0;
			int num2 = instructions.Count - 1;
			while (num <= num2 && num2 != -1)
			{
				int num3 = (num + num2) / 2;
				Instruction instruction = instructions[num3];
				if (instruction.Offset == offset)
				{
					return instruction;
				}
				if (offset < instruction.Offset)
				{
					num2 = num3 - 1;
				}
				else
				{
					num = num3 + 1;
				}
			}
			return null;
		}

		// Token: 0x04000992 RID: 2450
		private readonly ModuleDef module;

		// Token: 0x04000993 RID: 2451
		private readonly TypeDef typeOpt;

		// Token: 0x04000994 RID: 2452
		private readonly CilBody bodyOpt;

		// Token: 0x04000995 RID: 2453
		private readonly GenericParamContext gpContext;

		// Token: 0x04000996 RID: 2454
		private DataReader reader;
	}
}
