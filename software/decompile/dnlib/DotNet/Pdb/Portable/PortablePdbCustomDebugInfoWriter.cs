using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using dnlib.DotNet.Emit;
using dnlib.DotNet.Writer;

namespace dnlib.DotNet.Pdb.Portable
{
	// Token: 0x02000216 RID: 534
	internal readonly struct PortablePdbCustomDebugInfoWriter
	{
		// Token: 0x06001A72 RID: 6770 RVA: 0x000537A8 File Offset: 0x000519A8
		public static byte[] Write(IPortablePdbCustomDebugInfoWriterHelper helper, SerializerMethodContext methodContext, Metadata systemMetadata, PdbCustomDebugInfo cdi, DataWriterContext context)
		{
			PortablePdbCustomDebugInfoWriter portablePdbCustomDebugInfoWriter = new PortablePdbCustomDebugInfoWriter(helper, methodContext, systemMetadata, context);
			return portablePdbCustomDebugInfoWriter.Write(cdi);
		}

		// Token: 0x06001A73 RID: 6771 RVA: 0x000537CC File Offset: 0x000519CC
		private PortablePdbCustomDebugInfoWriter(IPortablePdbCustomDebugInfoWriterHelper helper, SerializerMethodContext methodContext, Metadata systemMetadata, DataWriterContext context)
		{
			this.helper = helper;
			this.methodContext = methodContext;
			this.systemMetadata = systemMetadata;
			this.outStream = context.OutStream;
			this.writer = context.Writer;
			this.outStream.SetLength(0L);
			this.outStream.Position = 0L;
		}

		// Token: 0x06001A74 RID: 6772 RVA: 0x00053824 File Offset: 0x00051A24
		private byte[] Write(PdbCustomDebugInfo cdi)
		{
			PdbCustomDebugInfoKind kind = cdi.Kind;
			switch (kind)
			{
			case PdbCustomDebugInfoKind.Unknown:
				this.WriteUnknown((PdbUnknownCustomDebugInfo)cdi);
				goto IL_FD;
			case PdbCustomDebugInfoKind.TupleElementNames_PortablePdb:
				this.WriteTupleElementNames((PortablePdbTupleElementNamesCustomDebugInfo)cdi);
				goto IL_FD;
			case PdbCustomDebugInfoKind.DefaultNamespace:
				this.WriteDefaultNamespace((PdbDefaultNamespaceCustomDebugInfo)cdi);
				goto IL_FD;
			case PdbCustomDebugInfoKind.DynamicLocalVariables:
				this.WriteDynamicLocalVariables((PdbDynamicLocalVariablesCustomDebugInfo)cdi);
				goto IL_FD;
			case PdbCustomDebugInfoKind.EmbeddedSource:
				this.WriteEmbeddedSource((PdbEmbeddedSourceCustomDebugInfo)cdi);
				goto IL_FD;
			case PdbCustomDebugInfoKind.SourceLink:
				this.WriteSourceLink((PdbSourceLinkCustomDebugInfo)cdi);
				goto IL_FD;
			case PdbCustomDebugInfoKind.SourceServer:
			case PdbCustomDebugInfoKind.IteratorMethod:
				break;
			case PdbCustomDebugInfoKind.AsyncMethod:
				this.WriteAsyncMethodSteppingInformation((PdbAsyncMethodCustomDebugInfo)cdi);
				goto IL_FD;
			default:
				switch (kind)
				{
				case PdbCustomDebugInfoKind.StateMachineHoistedLocalScopes:
					this.WriteStateMachineHoistedLocalScopes((PdbStateMachineHoistedLocalScopesCustomDebugInfo)cdi);
					goto IL_FD;
				case PdbCustomDebugInfoKind.EditAndContinueLocalSlotMap:
					this.WriteEditAndContinueLocalSlotMap((PdbEditAndContinueLocalSlotMapCustomDebugInfo)cdi);
					goto IL_FD;
				case PdbCustomDebugInfoKind.EditAndContinueLambdaMap:
					this.WriteEditAndContinueLambdaMap((PdbEditAndContinueLambdaMapCustomDebugInfo)cdi);
					goto IL_FD;
				}
				break;
			}
			this.helper.Error("Unreachable code, caller should filter these out");
			return null;
			IL_FD:
			return this.outStream.ToArray();
		}

		// Token: 0x06001A75 RID: 6773 RVA: 0x0005393C File Offset: 0x00051B3C
		private void WriteUTF8Z(string s)
		{
			byte[] bytes = Encoding.UTF8.GetBytes(s);
			this.writer.WriteBytes(bytes);
			this.writer.WriteByte(0);
		}

		// Token: 0x06001A76 RID: 6774 RVA: 0x00053970 File Offset: 0x00051B70
		private void WriteStateMachineHoistedLocalScopes(PdbStateMachineHoistedLocalScopesCustomDebugInfo cdi)
		{
			if (!this.methodContext.HasBody)
			{
				this.helper.Error("Method has no body, can't write custom debug info: " + cdi.Kind.ToString());
				return;
			}
			IList<StateMachineHoistedLocalScope> scopes = cdi.Scopes;
			int count = scopes.Count;
			for (int i = 0; i < count; i++)
			{
				StateMachineHoistedLocalScope stateMachineHoistedLocalScope = scopes[i];
				uint num;
				uint num2;
				if (stateMachineHoistedLocalScope.IsSynthesizedLocal)
				{
					num = 0U;
					num2 = 0U;
				}
				else
				{
					Instruction start = stateMachineHoistedLocalScope.Start;
					if (start == null)
					{
						this.helper.Error("Instruction is null");
						return;
					}
					num = this.methodContext.GetOffset(start);
					num2 = this.methodContext.GetOffset(stateMachineHoistedLocalScope.End);
				}
				if (num > num2)
				{
					this.helper.Error("End instruction is before start instruction");
					return;
				}
				this.writer.WriteUInt32(num);
				this.writer.WriteUInt32(num2 - num);
			}
		}

		// Token: 0x06001A77 RID: 6775 RVA: 0x00053A64 File Offset: 0x00051C64
		private void WriteEditAndContinueLocalSlotMap(PdbEditAndContinueLocalSlotMapCustomDebugInfo cdi)
		{
			byte[] data = cdi.Data;
			if (data == null)
			{
				this.helper.Error("Data blob is null");
				return;
			}
			this.writer.WriteBytes(data);
		}

		// Token: 0x06001A78 RID: 6776 RVA: 0x00053A98 File Offset: 0x00051C98
		private void WriteEditAndContinueLambdaMap(PdbEditAndContinueLambdaMapCustomDebugInfo cdi)
		{
			byte[] data = cdi.Data;
			if (data == null)
			{
				this.helper.Error("Data blob is null");
				return;
			}
			this.writer.WriteBytes(data);
		}

		// Token: 0x06001A79 RID: 6777 RVA: 0x00053ACC File Offset: 0x00051CCC
		private void WriteUnknown(PdbUnknownCustomDebugInfo cdi)
		{
			byte[] data = cdi.Data;
			if (data == null)
			{
				this.helper.Error("Data blob is null");
				return;
			}
			this.writer.WriteBytes(data);
		}

		// Token: 0x06001A7A RID: 6778 RVA: 0x00053B00 File Offset: 0x00051D00
		private void WriteTupleElementNames(PortablePdbTupleElementNamesCustomDebugInfo cdi)
		{
			IList<string> names = cdi.Names;
			int count = names.Count;
			for (int i = 0; i < count; i++)
			{
				string text = names[i];
				if (text == null)
				{
					this.helper.Error("Tuple name is null");
					return;
				}
				this.WriteUTF8Z(text);
			}
		}

		// Token: 0x06001A7B RID: 6779 RVA: 0x00053B4C File Offset: 0x00051D4C
		private void WriteDefaultNamespace(PdbDefaultNamespaceCustomDebugInfo cdi)
		{
			string @namespace = cdi.Namespace;
			if (@namespace == null)
			{
				this.helper.Error("Default namespace is null");
				return;
			}
			byte[] bytes = Encoding.UTF8.GetBytes(@namespace);
			this.writer.WriteBytes(bytes);
		}

		// Token: 0x06001A7C RID: 6780 RVA: 0x00053B8C File Offset: 0x00051D8C
		private void WriteDynamicLocalVariables(PdbDynamicLocalVariablesCustomDebugInfo cdi)
		{
			bool[] flags = cdi.Flags;
			for (int i = 0; i < flags.Length; i += 8)
			{
				this.writer.WriteByte(PortablePdbCustomDebugInfoWriter.ToByte(flags, i));
			}
		}

		// Token: 0x06001A7D RID: 6781 RVA: 0x00053BC0 File Offset: 0x00051DC0
		private static byte ToByte(bool[] flags, int index)
		{
			int num = 0;
			int num2 = 1;
			int i = index;
			while (i < flags.Length)
			{
				if (flags[i])
				{
					num |= num2;
				}
				i++;
				num2 <<= 1;
			}
			return (byte)num;
		}

		// Token: 0x06001A7E RID: 6782 RVA: 0x00053BF0 File Offset: 0x00051DF0
		private void WriteEmbeddedSource(PdbEmbeddedSourceCustomDebugInfo cdi)
		{
			byte[] sourceCodeBlob = cdi.SourceCodeBlob;
			if (sourceCodeBlob == null)
			{
				this.helper.Error("Source code blob is null");
				return;
			}
			this.writer.WriteBytes(sourceCodeBlob);
		}

		// Token: 0x06001A7F RID: 6783 RVA: 0x00053C24 File Offset: 0x00051E24
		private void WriteSourceLink(PdbSourceLinkCustomDebugInfo cdi)
		{
			byte[] fileBlob = cdi.FileBlob;
			if (fileBlob == null)
			{
				this.helper.Error("Source link blob is null");
				return;
			}
			this.writer.WriteBytes(fileBlob);
		}

		// Token: 0x06001A80 RID: 6784 RVA: 0x00053C58 File Offset: 0x00051E58
		private void WriteAsyncMethodSteppingInformation(PdbAsyncMethodCustomDebugInfo cdi)
		{
			if (!this.methodContext.HasBody)
			{
				this.helper.Error("Method has no body, can't write custom debug info: " + cdi.Kind.ToString());
				return;
			}
			uint value;
			if (cdi.CatchHandlerInstruction == null)
			{
				value = 0U;
			}
			else
			{
				value = this.methodContext.GetOffset(cdi.CatchHandlerInstruction) + 1U;
			}
			this.writer.WriteUInt32(value);
			IList<PdbAsyncStepInfo> stepInfos = cdi.StepInfos;
			int count = stepInfos.Count;
			for (int i = 0; i < count; i++)
			{
				PdbAsyncStepInfo pdbAsyncStepInfo = stepInfos[i];
				if (pdbAsyncStepInfo.YieldInstruction == null)
				{
					this.helper.Error("YieldInstruction is null");
					return;
				}
				if (pdbAsyncStepInfo.BreakpointMethod == null)
				{
					this.helper.Error("BreakpointMethod is null");
					return;
				}
				if (pdbAsyncStepInfo.BreakpointInstruction == null)
				{
					this.helper.Error("BreakpointInstruction is null");
					return;
				}
				uint offset = this.methodContext.GetOffset(pdbAsyncStepInfo.YieldInstruction);
				uint value2;
				if (this.methodContext.IsSameMethod(pdbAsyncStepInfo.BreakpointMethod))
				{
					value2 = this.methodContext.GetOffset(pdbAsyncStepInfo.BreakpointInstruction);
				}
				else
				{
					value2 = this.GetOffsetSlow(pdbAsyncStepInfo.BreakpointMethod, pdbAsyncStepInfo.BreakpointInstruction);
				}
				uint rid = this.systemMetadata.GetRid(pdbAsyncStepInfo.BreakpointMethod);
				this.writer.WriteUInt32(offset);
				this.writer.WriteUInt32(value2);
				this.writer.WriteCompressedUInt32(rid);
			}
		}

		// Token: 0x06001A81 RID: 6785 RVA: 0x00053DD4 File Offset: 0x00051FD4
		private uint GetOffsetSlow(MethodDef method, Instruction instr)
		{
			CilBody body = method.Body;
			if (body == null)
			{
				this.helper.Error("Method has no body");
				return uint.MaxValue;
			}
			IList<Instruction> instructions = body.Instructions;
			uint num = 0U;
			for (int i = 0; i < instructions.Count; i++)
			{
				Instruction instruction = instructions[i];
				if (instruction == instr)
				{
					return num;
				}
				num += (uint)instruction.GetSize();
			}
			this.helper.Error("Couldn't find an instruction, maybe it was removed. It's still being referenced by some code or by the PDB");
			return uint.MaxValue;
		}

		// Token: 0x04000997 RID: 2455
		private readonly IPortablePdbCustomDebugInfoWriterHelper helper;

		// Token: 0x04000998 RID: 2456
		private readonly SerializerMethodContext methodContext;

		// Token: 0x04000999 RID: 2457
		private readonly Metadata systemMetadata;

		// Token: 0x0400099A RID: 2458
		private readonly MemoryStream outStream;

		// Token: 0x0400099B RID: 2459
		private readonly DataWriter writer;
	}
}
