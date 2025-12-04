using System;
using System.Collections.Generic;
using System.IO;
using dnlib.IO;

namespace dnlib.DotNet.Emit
{
	// Token: 0x020002BF RID: 703
	public sealed class MethodBodyReader : MethodBodyReaderBase
	{
		// Token: 0x060020B0 RID: 8368 RVA: 0x0006451C File Offset: 0x0006271C
		public static CilBody CreateCilBody(IInstructionOperandResolver opResolver, DataReader reader, MethodDef method)
		{
			return MethodBodyReader.CreateCilBody(opResolver, reader, null, method.Parameters, default(GenericParamContext));
		}

		// Token: 0x060020B1 RID: 8369 RVA: 0x00064548 File Offset: 0x00062748
		public static CilBody CreateCilBody(IInstructionOperandResolver opResolver, DataReader reader, MethodDef method, GenericParamContext gpContext)
		{
			return MethodBodyReader.CreateCilBody(opResolver, reader, null, method.Parameters, gpContext);
		}

		// Token: 0x060020B2 RID: 8370 RVA: 0x0006456C File Offset: 0x0006276C
		public static CilBody CreateCilBody(IInstructionOperandResolver opResolver, DataReader reader, IList<Parameter> parameters)
		{
			return MethodBodyReader.CreateCilBody(opResolver, reader, null, parameters, default(GenericParamContext));
		}

		// Token: 0x060020B3 RID: 8371 RVA: 0x00064594 File Offset: 0x00062794
		public static CilBody CreateCilBody(IInstructionOperandResolver opResolver, DataReader reader, IList<Parameter> parameters, GenericParamContext gpContext)
		{
			return MethodBodyReader.CreateCilBody(opResolver, reader, null, parameters, gpContext);
		}

		// Token: 0x060020B4 RID: 8372 RVA: 0x000645B4 File Offset: 0x000627B4
		public static CilBody CreateCilBody(IInstructionOperandResolver opResolver, byte[] code, byte[] exceptions, IList<Parameter> parameters)
		{
			return MethodBodyReader.CreateCilBody(opResolver, ByteArrayDataReaderFactory.CreateReader(code), (exceptions == null) ? null : new DataReader?(ByteArrayDataReaderFactory.CreateReader(exceptions)), parameters, default(GenericParamContext));
		}

		// Token: 0x060020B5 RID: 8373 RVA: 0x000645F0 File Offset: 0x000627F0
		public static CilBody CreateCilBody(IInstructionOperandResolver opResolver, byte[] code, byte[] exceptions, IList<Parameter> parameters, GenericParamContext gpContext)
		{
			return MethodBodyReader.CreateCilBody(opResolver, ByteArrayDataReaderFactory.CreateReader(code), (exceptions == null) ? null : new DataReader?(ByteArrayDataReaderFactory.CreateReader(exceptions)), parameters, gpContext);
		}

		// Token: 0x060020B6 RID: 8374 RVA: 0x00064628 File Offset: 0x00062828
		public static CilBody CreateCilBody(IInstructionOperandResolver opResolver, DataReader codeReader, DataReader? ehReader, IList<Parameter> parameters)
		{
			return MethodBodyReader.CreateCilBody(opResolver, codeReader, ehReader, parameters, default(GenericParamContext));
		}

		// Token: 0x060020B7 RID: 8375 RVA: 0x00064648 File Offset: 0x00062848
		public static CilBody CreateCilBody(IInstructionOperandResolver opResolver, DataReader codeReader, DataReader? ehReader, IList<Parameter> parameters, GenericParamContext gpContext)
		{
			MethodBodyReader methodBodyReader = new MethodBodyReader(opResolver, codeReader, ehReader, parameters, gpContext);
			if (!methodBodyReader.Read())
			{
				return new CilBody();
			}
			return methodBodyReader.CreateCilBody();
		}

		// Token: 0x060020B8 RID: 8376 RVA: 0x00064678 File Offset: 0x00062878
		public static CilBody CreateCilBody(IInstructionOperandResolver opResolver, byte[] code, byte[] exceptions, IList<Parameter> parameters, ushort flags, ushort maxStack, uint codeSize, uint localVarSigTok)
		{
			return MethodBodyReader.CreateCilBody(opResolver, code, exceptions, parameters, flags, maxStack, codeSize, localVarSigTok, default(GenericParamContext));
		}

		// Token: 0x060020B9 RID: 8377 RVA: 0x000646A0 File Offset: 0x000628A0
		public static CilBody CreateCilBody(IInstructionOperandResolver opResolver, byte[] code, byte[] exceptions, IList<Parameter> parameters, ushort flags, ushort maxStack, uint codeSize, uint localVarSigTok, GenericParamContext gpContext)
		{
			DataReader codeReader = ByteArrayDataReaderFactory.CreateReader(code);
			DataReader? ehReader = (exceptions == null) ? null : new DataReader?(ByteArrayDataReaderFactory.CreateReader(exceptions));
			MethodBodyReader methodBodyReader = new MethodBodyReader(opResolver, codeReader, ehReader, parameters, gpContext);
			methodBodyReader.SetHeader(flags, maxStack, codeSize, localVarSigTok);
			if (!methodBodyReader.Read())
			{
				return new CilBody();
			}
			return methodBodyReader.CreateCilBody();
		}

		// Token: 0x060020BA RID: 8378 RVA: 0x000646FC File Offset: 0x000628FC
		public MethodBodyReader(IInstructionOperandResolver opResolver, DataReader reader, MethodDef method) : this(opResolver, reader, null, method.Parameters, default(GenericParamContext))
		{
		}

		// Token: 0x060020BB RID: 8379 RVA: 0x0006472C File Offset: 0x0006292C
		public MethodBodyReader(IInstructionOperandResolver opResolver, DataReader reader, MethodDef method, GenericParamContext gpContext) : this(opResolver, reader, null, method.Parameters, gpContext)
		{
		}

		// Token: 0x060020BC RID: 8380 RVA: 0x00064754 File Offset: 0x00062954
		public MethodBodyReader(IInstructionOperandResolver opResolver, DataReader reader, IList<Parameter> parameters) : this(opResolver, reader, null, parameters, default(GenericParamContext))
		{
		}

		// Token: 0x060020BD RID: 8381 RVA: 0x0006477C File Offset: 0x0006297C
		public MethodBodyReader(IInstructionOperandResolver opResolver, DataReader reader, IList<Parameter> parameters, GenericParamContext gpContext) : this(opResolver, reader, null, parameters, gpContext)
		{
		}

		// Token: 0x060020BE RID: 8382 RVA: 0x000647A0 File Offset: 0x000629A0
		public MethodBodyReader(IInstructionOperandResolver opResolver, DataReader codeReader, DataReader? ehReader, IList<Parameter> parameters) : this(opResolver, codeReader, ehReader, parameters, default(GenericParamContext))
		{
		}

		// Token: 0x060020BF RID: 8383 RVA: 0x000647C1 File Offset: 0x000629C1
		public MethodBodyReader(IInstructionOperandResolver opResolver, DataReader codeReader, DataReader? ehReader, IList<Parameter> parameters, GenericParamContext gpContext) : base(codeReader, parameters)
		{
			this.opResolver = opResolver;
			this.exceptionsReader = ehReader;
			this.gpContext = gpContext;
			this.startOfHeader = uint.MaxValue;
		}

		// Token: 0x060020C0 RID: 8384 RVA: 0x000647E9 File Offset: 0x000629E9
		private void SetHeader(ushort flags, ushort maxStack, uint codeSize, uint localVarSigTok)
		{
			this.hasReadHeader = true;
			this.flags = flags;
			this.maxStack = maxStack;
			this.codeSize = codeSize;
			this.localVarSigTok = localVarSigTok;
		}

		// Token: 0x060020C1 RID: 8385 RVA: 0x00064810 File Offset: 0x00062A10
		public bool Read()
		{
			bool result;
			try
			{
				if (!this.ReadHeader())
				{
					result = false;
				}
				else
				{
					base.SetLocals(this.ReadLocals());
					this.ReadInstructions();
					this.ReadExceptionHandlers(out this.totalBodySize);
					result = true;
				}
			}
			catch (InvalidMethodException)
			{
				result = false;
			}
			catch (IOException)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060020C2 RID: 8386 RVA: 0x00064874 File Offset: 0x00062A74
		private bool ReadHeader()
		{
			if (this.hasReadHeader)
			{
				return true;
			}
			this.hasReadHeader = true;
			this.startOfHeader = this.reader.Position;
			byte b = this.reader.ReadByte();
			switch (b & 7)
			{
			case 2:
			case 6:
				this.flags = 2;
				this.maxStack = 8;
				this.codeSize = (uint)(b >> 2);
				this.localVarSigTok = 0U;
				this.headerSize = 1;
				goto IL_127;
			case 3:
				this.flags = (ushort)((int)this.reader.ReadByte() << 8 | (int)b);
				this.headerSize = (byte)(this.flags >> 12);
				this.maxStack = this.reader.ReadUInt16();
				this.codeSize = this.reader.ReadUInt32();
				this.localVarSigTok = this.reader.ReadUInt32();
				this.reader.Position = this.reader.Position - 12U + (uint)(this.headerSize * 4);
				if (this.headerSize < 3)
				{
					this.flags &= 65527;
				}
				this.headerSize *= 4;
				goto IL_127;
			}
			return false;
			IL_127:
			return (ulong)this.reader.Position + (ulong)this.codeSize <= (ulong)this.reader.Length;
		}

		// Token: 0x060020C3 RID: 8387 RVA: 0x000649D0 File Offset: 0x00062BD0
		private IList<TypeSig> ReadLocals()
		{
			StandAloneSig standAloneSig = this.opResolver.ResolveToken(this.localVarSigTok, this.gpContext) as StandAloneSig;
			if (standAloneSig == null)
			{
				return null;
			}
			LocalSig localSig = standAloneSig.LocalSig;
			if (localSig == null)
			{
				return null;
			}
			return localSig.Locals;
		}

		// Token: 0x060020C4 RID: 8388 RVA: 0x00064A11 File Offset: 0x00062C11
		private void ReadInstructions()
		{
			base.ReadInstructionsNumBytes(this.codeSize);
		}

		// Token: 0x060020C5 RID: 8389 RVA: 0x00064A1F File Offset: 0x00062C1F
		protected override IField ReadInlineField(Instruction instr)
		{
			return this.opResolver.ResolveToken(this.reader.ReadUInt32(), this.gpContext) as IField;
		}

		// Token: 0x060020C6 RID: 8390 RVA: 0x00064A42 File Offset: 0x00062C42
		protected override IMethod ReadInlineMethod(Instruction instr)
		{
			return this.opResolver.ResolveToken(this.reader.ReadUInt32(), this.gpContext) as IMethod;
		}

		// Token: 0x060020C7 RID: 8391 RVA: 0x00064A68 File Offset: 0x00062C68
		protected override MethodSig ReadInlineSig(Instruction instr)
		{
			StandAloneSig standAloneSig = this.opResolver.ResolveToken(this.reader.ReadUInt32(), this.gpContext) as StandAloneSig;
			if (standAloneSig == null)
			{
				return null;
			}
			MethodSig methodSig = standAloneSig.MethodSig;
			if (methodSig != null)
			{
				methodSig.OriginalToken = standAloneSig.MDToken.Raw;
			}
			return methodSig;
		}

		// Token: 0x060020C8 RID: 8392 RVA: 0x00064ABB File Offset: 0x00062CBB
		protected override string ReadInlineString(Instruction instr)
		{
			return this.opResolver.ReadUserString(this.reader.ReadUInt32()) ?? string.Empty;
		}

		// Token: 0x060020C9 RID: 8393 RVA: 0x00064ADC File Offset: 0x00062CDC
		protected override ITokenOperand ReadInlineTok(Instruction instr)
		{
			return this.opResolver.ResolveToken(this.reader.ReadUInt32(), this.gpContext) as ITokenOperand;
		}

		// Token: 0x060020CA RID: 8394 RVA: 0x00064AFF File Offset: 0x00062CFF
		protected override ITypeDefOrRef ReadInlineType(Instruction instr)
		{
			return this.opResolver.ResolveToken(this.reader.ReadUInt32(), this.gpContext) as ITypeDefOrRef;
		}

		// Token: 0x060020CB RID: 8395 RVA: 0x00064B24 File Offset: 0x00062D24
		private void ReadExceptionHandlers(out uint totalBodySize)
		{
			if ((this.flags & 8) == 0)
			{
				totalBodySize = ((this.startOfHeader == uint.MaxValue) ? 0U : (this.reader.Position - this.startOfHeader));
				return;
			}
			DataReader? dataReader = this.exceptionsReader;
			bool flag;
			DataReader dataReader2;
			if (dataReader != null)
			{
				flag = false;
				dataReader2 = this.exceptionsReader.Value;
			}
			else
			{
				flag = true;
				dataReader2 = this.reader;
				dataReader2.Position = (dataReader2.Position + 3U & 4294967292U);
			}
			byte b = dataReader2.ReadByte();
			if ((b & 63) != 1)
			{
				totalBodySize = ((this.startOfHeader == uint.MaxValue) ? 0U : (this.reader.Position - this.startOfHeader));
				return;
			}
			if ((b & 64) != 0)
			{
				this.ReadFatExceptionHandlers(ref dataReader2);
			}
			else
			{
				this.ReadSmallExceptionHandlers(ref dataReader2);
			}
			if (flag)
			{
				totalBodySize = ((this.startOfHeader == uint.MaxValue) ? 0U : (dataReader2.Position - this.startOfHeader));
				return;
			}
			totalBodySize = 0U;
		}

		// Token: 0x060020CC RID: 8396 RVA: 0x00064C03 File Offset: 0x00062E03
		private static ushort GetNumberOfExceptionHandlers(uint num)
		{
			return (ushort)num;
		}

		// Token: 0x060020CD RID: 8397 RVA: 0x00064C08 File Offset: 0x00062E08
		private void ReadFatExceptionHandlers(ref DataReader ehReader)
		{
			uint position = ehReader.Position;
			ehReader.Position = position - 1U;
			int numberOfExceptionHandlers = (int)MethodBodyReader.GetNumberOfExceptionHandlers((ehReader.ReadUInt32() >> 8) / 24U);
			for (int i = 0; i < numberOfExceptionHandlers; i++)
			{
				ExceptionHandler exceptionHandler = new ExceptionHandler((ExceptionHandlerType)ehReader.ReadUInt32());
				uint num = ehReader.ReadUInt32();
				exceptionHandler.TryStart = base.GetInstruction(num);
				exceptionHandler.TryEnd = base.GetInstruction(num + ehReader.ReadUInt32());
				num = ehReader.ReadUInt32();
				exceptionHandler.HandlerStart = base.GetInstruction(num);
				exceptionHandler.HandlerEnd = base.GetInstruction(num + ehReader.ReadUInt32());
				if (exceptionHandler.HandlerType == ExceptionHandlerType.Catch)
				{
					exceptionHandler.CatchType = (this.opResolver.ResolveToken(ehReader.ReadUInt32(), this.gpContext) as ITypeDefOrRef);
				}
				else if (exceptionHandler.HandlerType == ExceptionHandlerType.Filter)
				{
					exceptionHandler.FilterStart = base.GetInstruction(ehReader.ReadUInt32());
				}
				else
				{
					ehReader.ReadUInt32();
				}
				base.Add(exceptionHandler);
			}
		}

		// Token: 0x060020CE RID: 8398 RVA: 0x00064D04 File Offset: 0x00062F04
		private void ReadSmallExceptionHandlers(ref DataReader ehReader)
		{
			int numberOfExceptionHandlers = (int)MethodBodyReader.GetNumberOfExceptionHandlers((uint)(ehReader.ReadByte() / 12));
			ehReader.Position += 2U;
			for (int i = 0; i < numberOfExceptionHandlers; i++)
			{
				ExceptionHandler exceptionHandler = new ExceptionHandler((ExceptionHandlerType)ehReader.ReadUInt16());
				uint num = (uint)ehReader.ReadUInt16();
				exceptionHandler.TryStart = base.GetInstruction(num);
				exceptionHandler.TryEnd = base.GetInstruction(num + (uint)ehReader.ReadByte());
				num = (uint)ehReader.ReadUInt16();
				exceptionHandler.HandlerStart = base.GetInstruction(num);
				exceptionHandler.HandlerEnd = base.GetInstruction(num + (uint)ehReader.ReadByte());
				if (exceptionHandler.HandlerType == ExceptionHandlerType.Catch)
				{
					exceptionHandler.CatchType = (this.opResolver.ResolveToken(ehReader.ReadUInt32(), this.gpContext) as ITypeDefOrRef);
				}
				else if (exceptionHandler.HandlerType == ExceptionHandlerType.Filter)
				{
					exceptionHandler.FilterStart = base.GetInstruction(ehReader.ReadUInt32());
				}
				else
				{
					ehReader.ReadUInt32();
				}
				base.Add(exceptionHandler);
			}
		}

		// Token: 0x060020CF RID: 8399 RVA: 0x00064DF4 File Offset: 0x00062FF4
		public CilBody CreateCilBody()
		{
			CilBody cilBody = new CilBody(this.flags == 2 || (this.flags & 16) > 0, this.instructions, this.exceptionHandlers, this.locals);
			cilBody.HeaderSize = this.headerSize;
			cilBody.MaxStack = this.maxStack;
			cilBody.LocalVarSigTok = this.localVarSigTok;
			cilBody.MetadataBodySize = this.totalBodySize;
			this.instructions = null;
			this.exceptionHandlers = null;
			this.locals = null;
			return cilBody;
		}

		// Token: 0x04000E49 RID: 3657
		private readonly IInstructionOperandResolver opResolver;

		// Token: 0x04000E4A RID: 3658
		private bool hasReadHeader;

		// Token: 0x04000E4B RID: 3659
		private byte headerSize;

		// Token: 0x04000E4C RID: 3660
		private ushort flags;

		// Token: 0x04000E4D RID: 3661
		private ushort maxStack;

		// Token: 0x04000E4E RID: 3662
		private uint codeSize;

		// Token: 0x04000E4F RID: 3663
		private uint localVarSigTok;

		// Token: 0x04000E50 RID: 3664
		private uint startOfHeader;

		// Token: 0x04000E51 RID: 3665
		private uint totalBodySize;

		// Token: 0x04000E52 RID: 3666
		private DataReader? exceptionsReader;

		// Token: 0x04000E53 RID: 3667
		private readonly GenericParamContext gpContext;
	}
}
