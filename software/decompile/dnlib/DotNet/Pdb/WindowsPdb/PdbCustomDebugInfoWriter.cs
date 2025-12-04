using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using dnlib.DotNet.Emit;
using dnlib.DotNet.Writer;

namespace dnlib.DotNet.Pdb.WindowsPdb
{
	// Token: 0x02000201 RID: 513
	internal struct PdbCustomDebugInfoWriter
	{
		// Token: 0x060019DD RID: 6621 RVA: 0x0004FF24 File Offset: 0x0004E124
		public static byte[] Write(Metadata metadata, MethodDef method, PdbCustomDebugInfoWriterContext context, IList<PdbCustomDebugInfo> customDebugInfos)
		{
			PdbCustomDebugInfoWriter pdbCustomDebugInfoWriter = new PdbCustomDebugInfoWriter(metadata, method, context);
			return pdbCustomDebugInfoWriter.Write(customDebugInfos);
		}

		// Token: 0x060019DE RID: 6622 RVA: 0x0004FF44 File Offset: 0x0004E144
		private PdbCustomDebugInfoWriter(Metadata metadata, MethodDef method, PdbCustomDebugInfoWriterContext context)
		{
			this.metadata = metadata;
			this.method = method;
			this.logger = context.Logger;
			this.memoryStream = context.MemoryStream;
			this.writer = context.Writer;
			this.instructionToOffsetDict = context.InstructionToOffsetDict;
			this.bodySize = 0U;
			this.instructionToOffsetDictInitd = false;
			this.memoryStream.SetLength(0L);
			this.memoryStream.Position = 0L;
		}

		// Token: 0x060019DF RID: 6623 RVA: 0x0004FFB8 File Offset: 0x0004E1B8
		private void InitializeInstructionDictionary()
		{
			this.instructionToOffsetDict.Clear();
			CilBody body = this.method.Body;
			if (body == null)
			{
				return;
			}
			IList<Instruction> instructions = body.Instructions;
			uint num = 0U;
			for (int i = 0; i < instructions.Count; i++)
			{
				Instruction instruction = instructions[i];
				this.instructionToOffsetDict[instruction] = num;
				num += (uint)instruction.GetSize();
			}
			this.bodySize = num;
			this.instructionToOffsetDictInitd = true;
		}

		// Token: 0x060019E0 RID: 6624 RVA: 0x0005002C File Offset: 0x0004E22C
		private uint GetInstructionOffset(Instruction instr, bool nullIsEndOfMethod)
		{
			if (!this.instructionToOffsetDictInitd)
			{
				this.InitializeInstructionDictionary();
			}
			if (instr == null)
			{
				if (nullIsEndOfMethod)
				{
					return this.bodySize;
				}
				this.Error("Instruction is null", Array.Empty<object>());
				return uint.MaxValue;
			}
			else
			{
				uint result;
				if (this.instructionToOffsetDict.TryGetValue(instr, out result))
				{
					return result;
				}
				this.Error("Instruction is missing in body but it's still being referenced by PDB data. Method {0} (0x{1:X8}), instruction: {2}", new object[]
				{
					this.method,
					this.method.MDToken.Raw,
					instr
				});
				return uint.MaxValue;
			}
		}

		// Token: 0x060019E1 RID: 6625 RVA: 0x000500B2 File Offset: 0x0004E2B2
		private void Error(string message, params object[] args)
		{
			this.logger.Log(this, LoggerEvent.Error, message, args);
		}

		// Token: 0x060019E2 RID: 6626 RVA: 0x000500D0 File Offset: 0x0004E2D0
		private byte[] Write(IList<PdbCustomDebugInfo> customDebugInfos)
		{
			if (customDebugInfos.Count == 0)
			{
				return null;
			}
			if (customDebugInfos.Count > 255)
			{
				this.Error("Too many custom debug infos. Count must be <= 255", Array.Empty<object>());
				return null;
			}
			this.writer.WriteByte(4);
			this.writer.WriteByte((byte)customDebugInfos.Count);
			this.writer.WriteUInt16(0);
			for (int i = 0; i < customDebugInfos.Count; i++)
			{
				PdbCustomDebugInfo pdbCustomDebugInfo = customDebugInfos[i];
				if (pdbCustomDebugInfo == null)
				{
					this.Error("Custom debug info is null", Array.Empty<object>());
					return null;
				}
				if (pdbCustomDebugInfo.Kind > (PdbCustomDebugInfoKind)255)
				{
					this.Error("Invalid custom debug info kind", Array.Empty<object>());
					return null;
				}
				long position = this.writer.Position;
				this.writer.WriteByte(4);
				this.writer.WriteByte((byte)pdbCustomDebugInfo.Kind);
				this.writer.WriteUInt16(0);
				this.writer.WriteUInt32(0U);
				switch (pdbCustomDebugInfo.Kind)
				{
				case PdbCustomDebugInfoKind.UsingGroups:
				{
					PdbUsingGroupsCustomDebugInfo pdbUsingGroupsCustomDebugInfo = pdbCustomDebugInfo as PdbUsingGroupsCustomDebugInfo;
					if (pdbUsingGroupsCustomDebugInfo == null)
					{
						this.Error("Unsupported custom debug info type {0}", new object[]
						{
							pdbCustomDebugInfo.GetType()
						});
						return null;
					}
					int count = pdbUsingGroupsCustomDebugInfo.UsingCounts.Count;
					if (count > 65535)
					{
						this.Error("UsingCounts contains more than 0xFFFF elements", Array.Empty<object>());
						return null;
					}
					this.writer.WriteUInt16((ushort)count);
					for (int j = 0; j < count; j++)
					{
						this.writer.WriteUInt16(pdbUsingGroupsCustomDebugInfo.UsingCounts[j]);
					}
					break;
				}
				case PdbCustomDebugInfoKind.ForwardMethodInfo:
				{
					PdbForwardMethodInfoCustomDebugInfo pdbForwardMethodInfoCustomDebugInfo = pdbCustomDebugInfo as PdbForwardMethodInfoCustomDebugInfo;
					if (pdbForwardMethodInfoCustomDebugInfo == null)
					{
						this.Error("Unsupported custom debug info type {0}", new object[]
						{
							pdbCustomDebugInfo.GetType()
						});
						return null;
					}
					uint methodToken = this.GetMethodToken(pdbForwardMethodInfoCustomDebugInfo.Method);
					if (methodToken == 0U)
					{
						return null;
					}
					this.writer.WriteUInt32(methodToken);
					break;
				}
				case PdbCustomDebugInfoKind.ForwardModuleInfo:
				{
					PdbForwardModuleInfoCustomDebugInfo pdbForwardModuleInfoCustomDebugInfo = pdbCustomDebugInfo as PdbForwardModuleInfoCustomDebugInfo;
					if (pdbForwardModuleInfoCustomDebugInfo == null)
					{
						this.Error("Unsupported custom debug info type {0}", new object[]
						{
							pdbCustomDebugInfo.GetType()
						});
						return null;
					}
					uint methodToken = this.GetMethodToken(pdbForwardModuleInfoCustomDebugInfo.Method);
					if (methodToken == 0U)
					{
						return null;
					}
					this.writer.WriteUInt32(methodToken);
					break;
				}
				case PdbCustomDebugInfoKind.StateMachineHoistedLocalScopes:
				{
					PdbStateMachineHoistedLocalScopesCustomDebugInfo pdbStateMachineHoistedLocalScopesCustomDebugInfo = pdbCustomDebugInfo as PdbStateMachineHoistedLocalScopesCustomDebugInfo;
					if (pdbStateMachineHoistedLocalScopesCustomDebugInfo == null)
					{
						this.Error("Unsupported custom debug info type {0}", new object[]
						{
							pdbCustomDebugInfo.GetType()
						});
						return null;
					}
					int count = pdbStateMachineHoistedLocalScopesCustomDebugInfo.Scopes.Count;
					this.writer.WriteInt32(count);
					for (int j = 0; j < count; j++)
					{
						StateMachineHoistedLocalScope stateMachineHoistedLocalScope = pdbStateMachineHoistedLocalScopesCustomDebugInfo.Scopes[j];
						if (stateMachineHoistedLocalScope.IsSynthesizedLocal)
						{
							this.writer.WriteInt32(0);
							this.writer.WriteInt32(0);
						}
						else
						{
							this.writer.WriteUInt32(this.GetInstructionOffset(stateMachineHoistedLocalScope.Start, false));
							this.writer.WriteUInt32(this.GetInstructionOffset(stateMachineHoistedLocalScope.End, true) - 1U);
						}
					}
					break;
				}
				case PdbCustomDebugInfoKind.StateMachineTypeName:
				{
					PdbStateMachineTypeNameCustomDebugInfo pdbStateMachineTypeNameCustomDebugInfo = pdbCustomDebugInfo as PdbStateMachineTypeNameCustomDebugInfo;
					if (pdbStateMachineTypeNameCustomDebugInfo == null)
					{
						this.Error("Unsupported custom debug info type {0}", new object[]
						{
							pdbCustomDebugInfo.GetType()
						});
						return null;
					}
					TypeDef type = pdbStateMachineTypeNameCustomDebugInfo.Type;
					if (type == null)
					{
						this.Error("State machine type is null", Array.Empty<object>());
						return null;
					}
					this.WriteUnicodeZ(this.MetadataNameToRoslynName(type.Name));
					break;
				}
				case PdbCustomDebugInfoKind.DynamicLocals:
				{
					PdbDynamicLocalsCustomDebugInfo pdbDynamicLocalsCustomDebugInfo = pdbCustomDebugInfo as PdbDynamicLocalsCustomDebugInfo;
					if (pdbDynamicLocalsCustomDebugInfo == null)
					{
						this.Error("Unsupported custom debug info type {0}", new object[]
						{
							pdbCustomDebugInfo.GetType()
						});
						return null;
					}
					int count = pdbDynamicLocalsCustomDebugInfo.Locals.Count;
					this.writer.WriteInt32(count);
					for (int j = 0; j < count; j++)
					{
						PdbDynamicLocal pdbDynamicLocal = pdbDynamicLocalsCustomDebugInfo.Locals[j];
						if (pdbDynamicLocal == null)
						{
							this.Error("Dynamic local is null", Array.Empty<object>());
							return null;
						}
						if (pdbDynamicLocal.Flags.Count > 64)
						{
							this.Error("Dynamic local flags is longer than 64 bytes", Array.Empty<object>());
							return null;
						}
						string text = pdbDynamicLocal.Name;
						if (text == null)
						{
							text = string.Empty;
						}
						if (text.Length > 64)
						{
							this.Error("Dynamic local name is longer than 64 chars", Array.Empty<object>());
							return null;
						}
						if (text.IndexOf('\0') >= 0)
						{
							this.Error("Dynamic local name contains a NUL char", Array.Empty<object>());
							return null;
						}
						int k;
						for (k = 0; k < pdbDynamicLocal.Flags.Count; k++)
						{
							this.writer.WriteByte(pdbDynamicLocal.Flags[k]);
						}
						while (k++ < 64)
						{
							this.writer.WriteByte(0);
						}
						this.writer.WriteInt32(pdbDynamicLocal.Flags.Count);
						if (pdbDynamicLocal.Local == null)
						{
							this.writer.WriteInt32(0);
						}
						else
						{
							this.writer.WriteInt32(pdbDynamicLocal.Local.Index);
						}
						for (k = 0; k < text.Length; k++)
						{
							this.writer.WriteUInt16((ushort)text[k]);
						}
						while (k++ < 64)
						{
							this.writer.WriteUInt16(0);
						}
					}
					break;
				}
				case PdbCustomDebugInfoKind.EditAndContinueLocalSlotMap:
				{
					PdbEditAndContinueLocalSlotMapCustomDebugInfo pdbEditAndContinueLocalSlotMapCustomDebugInfo = pdbCustomDebugInfo as PdbEditAndContinueLocalSlotMapCustomDebugInfo;
					if (pdbEditAndContinueLocalSlotMapCustomDebugInfo == null)
					{
						this.Error("Unsupported custom debug info type {0}", new object[]
						{
							pdbCustomDebugInfo.GetType()
						});
						return null;
					}
					this.writer.WriteBytes(pdbEditAndContinueLocalSlotMapCustomDebugInfo.Data);
					break;
				}
				case PdbCustomDebugInfoKind.EditAndContinueLambdaMap:
				{
					PdbEditAndContinueLambdaMapCustomDebugInfo pdbEditAndContinueLambdaMapCustomDebugInfo = pdbCustomDebugInfo as PdbEditAndContinueLambdaMapCustomDebugInfo;
					if (pdbEditAndContinueLambdaMapCustomDebugInfo == null)
					{
						this.Error("Unsupported custom debug info type {0}", new object[]
						{
							pdbCustomDebugInfo.GetType()
						});
						return null;
					}
					this.writer.WriteBytes(pdbEditAndContinueLambdaMapCustomDebugInfo.Data);
					break;
				}
				case PdbCustomDebugInfoKind.TupleElementNames:
				{
					PdbTupleElementNamesCustomDebugInfo pdbTupleElementNamesCustomDebugInfo = pdbCustomDebugInfo as PdbTupleElementNamesCustomDebugInfo;
					if (pdbTupleElementNamesCustomDebugInfo == null)
					{
						this.Error("Unsupported custom debug info type {0}", new object[]
						{
							pdbCustomDebugInfo.GetType()
						});
						return null;
					}
					int count = pdbTupleElementNamesCustomDebugInfo.Names.Count;
					this.writer.WriteInt32(count);
					for (int j = 0; j < count; j++)
					{
						PdbTupleElementNames pdbTupleElementNames = pdbTupleElementNamesCustomDebugInfo.Names[j];
						if (pdbTupleElementNames == null)
						{
							this.Error("Tuple name info is null", Array.Empty<object>());
							return null;
						}
						this.writer.WriteInt32(pdbTupleElementNames.TupleElementNames.Count);
						for (int k = 0; k < pdbTupleElementNames.TupleElementNames.Count; k++)
						{
							this.WriteUTF8Z(pdbTupleElementNames.TupleElementNames[k]);
						}
						if (pdbTupleElementNames.Local == null)
						{
							this.writer.WriteInt32(-1);
							this.writer.WriteUInt32(this.GetInstructionOffset(pdbTupleElementNames.ScopeStart, false));
							this.writer.WriteUInt32(this.GetInstructionOffset(pdbTupleElementNames.ScopeEnd, true));
						}
						else
						{
							this.writer.WriteInt32(pdbTupleElementNames.Local.Index);
							this.writer.WriteInt64(0L);
						}
						this.WriteUTF8Z(pdbTupleElementNames.Name);
					}
					break;
				}
				default:
				{
					PdbUnknownCustomDebugInfo pdbUnknownCustomDebugInfo = pdbCustomDebugInfo as PdbUnknownCustomDebugInfo;
					if (pdbUnknownCustomDebugInfo == null)
					{
						this.Error("Unsupported custom debug info class {0}", new object[]
						{
							pdbCustomDebugInfo.GetType()
						});
						return null;
					}
					this.writer.WriteBytes(pdbUnknownCustomDebugInfo.Data);
					break;
				}
				}
				long position2 = this.writer.Position;
				long num = position2 - position;
				long num2 = num + 3L & -4L;
				if (num2 > (long)((ulong)-1))
				{
					this.Error("Custom debug info record is too big", Array.Empty<object>());
					return null;
				}
				this.writer.Position = position + 3L;
				if (pdbCustomDebugInfo.Kind <= PdbCustomDebugInfoKind.DynamicLocals)
				{
					this.writer.WriteByte(0);
				}
				else
				{
					this.writer.WriteByte((byte)(num2 - num));
				}
				this.writer.WriteUInt32((uint)num2);
				this.writer.Position = position2;
				while (this.writer.Position < position + num2)
				{
					this.writer.WriteByte(0);
				}
			}
			return this.memoryStream.ToArray();
		}

		// Token: 0x060019E3 RID: 6627 RVA: 0x000508B8 File Offset: 0x0004EAB8
		private string MetadataNameToRoslynName(string name)
		{
			if (name == null)
			{
				return name;
			}
			int num = name.LastIndexOf('`');
			if (num < 0)
			{
				return name;
			}
			return name.Substring(0, num);
		}

		// Token: 0x060019E4 RID: 6628 RVA: 0x000508E4 File Offset: 0x0004EAE4
		private void WriteUnicodeZ(string s)
		{
			if (s == null)
			{
				this.Error("String is null", Array.Empty<object>());
				return;
			}
			if (s.IndexOf('\0') >= 0)
			{
				this.Error("String contains a NUL char: {0}", new object[]
				{
					s
				});
				return;
			}
			for (int i = 0; i < s.Length; i++)
			{
				this.writer.WriteUInt16((ushort)s[i]);
			}
			this.writer.WriteUInt16(0);
		}

		// Token: 0x060019E5 RID: 6629 RVA: 0x00050954 File Offset: 0x0004EB54
		private void WriteUTF8Z(string s)
		{
			if (s == null)
			{
				this.Error("String is null", Array.Empty<object>());
				return;
			}
			if (s.IndexOf('\0') >= 0)
			{
				this.Error("String contains a NUL char: {0}", new object[]
				{
					s
				});
				return;
			}
			this.writer.WriteBytes(Encoding.UTF8.GetBytes(s));
			this.writer.WriteByte(0);
		}

		// Token: 0x060019E6 RID: 6630 RVA: 0x000509B8 File Offset: 0x0004EBB8
		private uint GetMethodToken(IMethodDefOrRef method)
		{
			if (method == null)
			{
				this.Error("Method is null", Array.Empty<object>());
				return 0U;
			}
			MethodDef methodDef = method as MethodDef;
			if (methodDef != null)
			{
				uint rid = this.metadata.GetRid(methodDef);
				if (rid == 0U)
				{
					this.Error("Method {0} ({1:X8}) is not defined in this module ({2})", new object[]
					{
						method,
						method.MDToken.Raw,
						this.metadata.Module
					});
					return 0U;
				}
				return new MDToken(methodDef.MDToken.Table, rid).Raw;
			}
			else
			{
				MemberRef memberRef = method as MemberRef;
				if (memberRef != null && memberRef.IsMethodRef)
				{
					return this.metadata.GetToken(memberRef).Raw;
				}
				this.Error("Not a method", Array.Empty<object>());
				return 0U;
			}
		}

		// Token: 0x0400095B RID: 2395
		private readonly Metadata metadata;

		// Token: 0x0400095C RID: 2396
		private readonly MethodDef method;

		// Token: 0x0400095D RID: 2397
		private readonly ILogger logger;

		// Token: 0x0400095E RID: 2398
		private readonly MemoryStream memoryStream;

		// Token: 0x0400095F RID: 2399
		private readonly DataWriter writer;

		// Token: 0x04000960 RID: 2400
		private readonly Dictionary<Instruction, uint> instructionToOffsetDict;

		// Token: 0x04000961 RID: 2401
		private uint bodySize;

		// Token: 0x04000962 RID: 2402
		private bool instructionToOffsetDictInitd;
	}
}
