using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Reflection.Emit;
using dnlib.DotNet.MD;
using dnlib.IO;

namespace dnlib.DotNet.Emit
{
	// Token: 0x020002B1 RID: 689
	public class DynamicMethodBodyReader : MethodBodyReaderBase, ISignatureReaderHelper
	{
		// Token: 0x0600200E RID: 8206 RVA: 0x00062350 File Offset: 0x00060550
		public DynamicMethodBodyReader(ModuleDef module, object obj) : this(module, obj, default(GenericParamContext))
		{
		}

		// Token: 0x0600200F RID: 8207 RVA: 0x0006236E File Offset: 0x0006056E
		public DynamicMethodBodyReader(ModuleDef module, object obj, GenericParamContext gpContext) : this(module, obj, new Importer(module, ImporterOptions.TryToUseDefs, gpContext), DynamicMethodBodyReaderOptions.None)
		{
		}

		// Token: 0x06002010 RID: 8208 RVA: 0x00062381 File Offset: 0x00060581
		public DynamicMethodBodyReader(ModuleDef module, object obj, Importer importer) : this(module, obj, importer, DynamicMethodBodyReaderOptions.None)
		{
		}

		// Token: 0x06002011 RID: 8209 RVA: 0x00062390 File Offset: 0x00060590
		public DynamicMethodBodyReader(ModuleDef module, object obj, Importer importer, DynamicMethodBodyReaderOptions options)
		{
			this.module = module;
			this.importer = importer;
			this.options = options;
			this.gpContext = importer.gpContext;
			this.methodName = null;
			if (obj == null)
			{
				throw new ArgumentNullException("obj");
			}
			Delegate @delegate = obj as Delegate;
			if (@delegate != null)
			{
				obj = @delegate.Method;
				if (obj == null)
				{
					throw new Exception("Delegate.Method is null");
				}
			}
			if (obj.GetType().ToString() == "System.Reflection.Emit.DynamicMethod+RTDynamicMethod")
			{
				obj = (DynamicMethodBodyReader.rtdmOwnerFieldInfo.Read(obj) as DynamicMethod);
				if (obj == null)
				{
					throw new Exception("RTDynamicMethod.m_owner is null or invalid");
				}
			}
			if (obj is DynamicMethod)
			{
				this.methodName = ((DynamicMethod)obj).Name;
				obj = DynamicMethodBodyReader.dmResolverFieldInfo.Read(obj);
				if (obj == null)
				{
					throw new Exception("No resolver found");
				}
			}
			if (obj.GetType().ToString() != "System.Reflection.Emit.DynamicResolver")
			{
				throw new Exception("Couldn't find DynamicResolver");
			}
			byte[] array = DynamicMethodBodyReader.rslvCodeFieldInfo.Read(obj) as byte[];
			if (array == null)
			{
				throw new Exception("No code");
			}
			this.codeSize = array.Length;
			MethodBase methodBase = DynamicMethodBodyReader.rslvMethodFieldInfo.Read(obj) as MethodBase;
			if (methodBase == null)
			{
				throw new Exception("No method");
			}
			this.maxStack = (int)DynamicMethodBodyReader.rslvMaxStackFieldInfo.Read(obj);
			object obj2 = DynamicMethodBodyReader.rslvDynamicScopeFieldInfo.Read(obj);
			if (obj2 == null)
			{
				throw new Exception("No scope");
			}
			IList list = DynamicMethodBodyReader.scopeTokensFieldInfo.Read(obj2) as IList;
			if (list == null)
			{
				throw new Exception("No tokens");
			}
			this.tokens = new List<object>(list.Count);
			for (int i = 0; i < list.Count; i++)
			{
				this.tokens.Add(list[i]);
			}
			this.ehInfos = (IList<object>)DynamicMethodBodyReader.rslvExceptionsFieldInfo.Read(obj);
			this.ehHeader = (DynamicMethodBodyReader.rslvExceptionHeaderFieldInfo.Read(obj) as byte[]);
			this.UpdateLocals(DynamicMethodBodyReader.rslvLocalsFieldInfo.Read(obj) as byte[]);
			this.reader = ByteArrayDataReaderFactory.CreateReader(array);
			this.method = this.CreateMethodDef(methodBase);
			this.parameters = this.method.Parameters;
		}

		// Token: 0x06002012 RID: 8210 RVA: 0x000625C8 File Offset: 0x000607C8
		private static List<DynamicMethodBodyReader.ExceptionInfo> CreateExceptionInfos(IList<object> ehInfos)
		{
			if (ehInfos == null)
			{
				return new List<DynamicMethodBodyReader.ExceptionInfo>();
			}
			List<DynamicMethodBodyReader.ExceptionInfo> list = new List<DynamicMethodBodyReader.ExceptionInfo>(ehInfos.Count);
			int count = ehInfos.Count;
			for (int i = 0; i < count; i++)
			{
				object instance = ehInfos[i];
				DynamicMethodBodyReader.ExceptionInfo item = new DynamicMethodBodyReader.ExceptionInfo
				{
					CatchAddr = (int[])DynamicMethodBodyReader.ehCatchAddrFieldInfo.Read(instance),
					CatchClass = (Type[])DynamicMethodBodyReader.ehCatchClassFieldInfo.Read(instance),
					CatchEndAddr = (int[])DynamicMethodBodyReader.ehCatchEndAddrFieldInfo.Read(instance),
					CurrentCatch = (int)DynamicMethodBodyReader.ehCurrentCatchFieldInfo.Read(instance),
					Type = (int[])DynamicMethodBodyReader.ehTypeFieldInfo.Read(instance),
					StartAddr = (int)DynamicMethodBodyReader.ehStartAddrFieldInfo.Read(instance),
					EndAddr = (int)DynamicMethodBodyReader.ehEndAddrFieldInfo.Read(instance),
					EndFinally = (int)DynamicMethodBodyReader.ehEndFinallyFieldInfo.Read(instance)
				};
				list.Add(item);
			}
			return list;
		}

		// Token: 0x06002013 RID: 8211 RVA: 0x000626CC File Offset: 0x000608CC
		private void UpdateLocals(byte[] localsSig)
		{
			if (localsSig == null || localsSig.Length == 0)
			{
				return;
			}
			LocalSig localSig = SignatureReader.ReadSig(this, this.module.CorLibTypes, localsSig, this.gpContext) as LocalSig;
			if (localSig == null)
			{
				return;
			}
			IList<TypeSig> locals = localSig.Locals;
			int count = locals.Count;
			for (int i = 0; i < count; i++)
			{
				this.locals.Add(new Local(locals[i]));
			}
		}

		// Token: 0x06002014 RID: 8212 RVA: 0x00062734 File Offset: 0x00060934
		private MethodDef CreateMethodDef(MethodBase delMethod)
		{
			int num = 1;
			MethodDefUser methodDefUser = new MethodDefUser();
			TypeSig returnType = this.GetReturnType(delMethod);
			List<TypeSig> parameters = this.GetParameters(delMethod);
			if (num != 0)
			{
				methodDefUser.Signature = MethodSig.CreateStatic(returnType, parameters.ToArray());
			}
			else
			{
				methodDefUser.Signature = MethodSig.CreateInstance(returnType, parameters.ToArray());
			}
			methodDefUser.Parameters.UpdateParameterTypes();
			methodDefUser.ImplAttributes = MethodImplAttributes.IL;
			methodDefUser.Attributes = MethodAttributes.PrivateScope;
			if (num != 0)
			{
				methodDefUser.Attributes |= MethodAttributes.Static;
			}
			return this.module.UpdateRowId<MethodDefUser>(methodDefUser);
		}

		// Token: 0x06002015 RID: 8213 RVA: 0x000627B8 File Offset: 0x000609B8
		private TypeSig GetReturnType(MethodBase mb)
		{
			MethodInfo methodInfo = mb as MethodInfo;
			if (methodInfo != null)
			{
				return this.importer.ImportAsTypeSig(methodInfo.ReturnType);
			}
			return this.module.CorLibTypes.Void;
		}

		// Token: 0x06002016 RID: 8214 RVA: 0x000627F4 File Offset: 0x000609F4
		private List<TypeSig> GetParameters(MethodBase delMethod)
		{
			List<TypeSig> list = new List<TypeSig>();
			foreach (ParameterInfo parameterInfo in delMethod.GetParameters())
			{
				list.Add(this.importer.ImportAsTypeSig(parameterInfo.ParameterType));
			}
			return list;
		}

		// Token: 0x06002017 RID: 8215 RVA: 0x0006283C File Offset: 0x00060A3C
		public bool Read()
		{
			base.ReadInstructionsNumBytes((uint)this.codeSize);
			this.CreateExceptionHandlers();
			return true;
		}

		// Token: 0x06002018 RID: 8216 RVA: 0x00062854 File Offset: 0x00060A54
		private void CreateExceptionHandlers()
		{
			if (this.ehHeader != null)
			{
				if (this.ehHeader.Length < 4)
				{
					return;
				}
				BinaryReader binaryReader = new BinaryReader(new MemoryStream(this.ehHeader));
				if ((binaryReader.ReadByte() & 64) == 0)
				{
					int num = (int)((ushort)((binaryReader.ReadByte() - 2) / 12));
					binaryReader.ReadUInt16();
					for (int i = 0; i < num; i++)
					{
						if (binaryReader.BaseStream.Position + 12L > binaryReader.BaseStream.Length)
						{
							return;
						}
						ExceptionHandler exceptionHandler = new ExceptionHandler();
						exceptionHandler.HandlerType = (ExceptionHandlerType)binaryReader.ReadUInt16();
						int num2 = (int)binaryReader.ReadUInt16();
						exceptionHandler.TryStart = base.GetInstructionThrow((uint)num2);
						exceptionHandler.TryEnd = base.GetInstruction((uint)((int)binaryReader.ReadByte() + num2));
						num2 = (int)binaryReader.ReadUInt16();
						exceptionHandler.HandlerStart = base.GetInstructionThrow((uint)num2);
						exceptionHandler.HandlerEnd = base.GetInstruction((uint)((int)binaryReader.ReadByte() + num2));
						if (exceptionHandler.HandlerType == ExceptionHandlerType.Catch)
						{
							exceptionHandler.CatchType = (this.ReadToken(binaryReader.ReadUInt32()) as ITypeDefOrRef);
						}
						else if (exceptionHandler.HandlerType == ExceptionHandlerType.Filter)
						{
							exceptionHandler.FilterStart = base.GetInstruction(binaryReader.ReadUInt32());
						}
						else
						{
							binaryReader.ReadUInt32();
						}
						this.exceptionHandlers.Add(exceptionHandler);
					}
					return;
				}
				Stream baseStream = binaryReader.BaseStream;
				long position = baseStream.Position;
				baseStream.Position = position - 1L;
				int num3 = (int)((ushort)(((binaryReader.ReadUInt32() >> 8) - 4U) / 24U));
				for (int j = 0; j < num3; j++)
				{
					if (binaryReader.BaseStream.Position + 24L > binaryReader.BaseStream.Length)
					{
						return;
					}
					ExceptionHandler exceptionHandler2 = new ExceptionHandler();
					exceptionHandler2.HandlerType = (ExceptionHandlerType)binaryReader.ReadUInt32();
					uint num4 = binaryReader.ReadUInt32();
					exceptionHandler2.TryStart = base.GetInstructionThrow(num4);
					exceptionHandler2.TryEnd = base.GetInstruction(binaryReader.ReadUInt32() + num4);
					num4 = binaryReader.ReadUInt32();
					exceptionHandler2.HandlerStart = base.GetInstructionThrow(num4);
					exceptionHandler2.HandlerEnd = base.GetInstruction(binaryReader.ReadUInt32() + num4);
					if (exceptionHandler2.HandlerType == ExceptionHandlerType.Catch)
					{
						exceptionHandler2.CatchType = (this.ReadToken(binaryReader.ReadUInt32()) as ITypeDefOrRef);
					}
					else if (exceptionHandler2.HandlerType == ExceptionHandlerType.Filter)
					{
						exceptionHandler2.FilterStart = base.GetInstruction(binaryReader.ReadUInt32());
					}
					else
					{
						binaryReader.ReadUInt32();
					}
					this.exceptionHandlers.Add(exceptionHandler2);
				}
				return;
			}
			else if (this.ehInfos != null)
			{
				foreach (DynamicMethodBodyReader.ExceptionInfo exceptionInfo in DynamicMethodBodyReader.CreateExceptionInfos(this.ehInfos))
				{
					Instruction instructionThrow = base.GetInstructionThrow((uint)exceptionInfo.StartAddr);
					Instruction instruction = base.GetInstruction((uint)exceptionInfo.EndAddr);
					Instruction instruction2 = (exceptionInfo.EndFinally < 0) ? null : base.GetInstruction((uint)exceptionInfo.EndFinally);
					for (int k = 0; k < exceptionInfo.CurrentCatch; k++)
					{
						ExceptionHandler exceptionHandler3 = new ExceptionHandler();
						exceptionHandler3.HandlerType = (ExceptionHandlerType)exceptionInfo.Type[k];
						exceptionHandler3.TryStart = instructionThrow;
						exceptionHandler3.TryEnd = ((exceptionHandler3.HandlerType == ExceptionHandlerType.Finally) ? instruction2 : instruction);
						exceptionHandler3.FilterStart = null;
						exceptionHandler3.HandlerStart = base.GetInstructionThrow((uint)exceptionInfo.CatchAddr[k]);
						exceptionHandler3.HandlerEnd = base.GetInstruction((uint)exceptionInfo.CatchEndAddr[k]);
						exceptionHandler3.CatchType = this.importer.Import(exceptionInfo.CatchClass[k]);
						this.exceptionHandlers.Add(exceptionHandler3);
					}
				}
			}
		}

		// Token: 0x06002019 RID: 8217 RVA: 0x00062C10 File Offset: 0x00060E10
		public MethodDef GetMethod()
		{
			CilBody cilBody = new CilBody(true, this.instructions, this.exceptionHandlers, this.locals);
			cilBody.MaxStack = (ushort)Math.Min(this.maxStack, 65535);
			this.instructions = null;
			this.exceptionHandlers = null;
			this.locals = null;
			this.method.Body = cilBody;
			this.method.Name = this.methodName;
			return this.method;
		}

		// Token: 0x0600201A RID: 8218 RVA: 0x00062C8A File Offset: 0x00060E8A
		protected override IField ReadInlineField(Instruction instr)
		{
			return this.ReadToken(this.reader.ReadUInt32()) as IField;
		}

		// Token: 0x0600201B RID: 8219 RVA: 0x00062CA2 File Offset: 0x00060EA2
		protected override IMethod ReadInlineMethod(Instruction instr)
		{
			return this.ReadToken(this.reader.ReadUInt32()) as IMethod;
		}

		// Token: 0x0600201C RID: 8220 RVA: 0x00062CBA File Offset: 0x00060EBA
		protected override MethodSig ReadInlineSig(Instruction instr)
		{
			return this.ReadToken(this.reader.ReadUInt32()) as MethodSig;
		}

		// Token: 0x0600201D RID: 8221 RVA: 0x00062CD2 File Offset: 0x00060ED2
		protected override string ReadInlineString(Instruction instr)
		{
			return (this.ReadToken(this.reader.ReadUInt32()) as string) ?? string.Empty;
		}

		// Token: 0x0600201E RID: 8222 RVA: 0x00062CF3 File Offset: 0x00060EF3
		protected override ITokenOperand ReadInlineTok(Instruction instr)
		{
			return this.ReadToken(this.reader.ReadUInt32()) as ITokenOperand;
		}

		// Token: 0x0600201F RID: 8223 RVA: 0x00062D0B File Offset: 0x00060F0B
		protected override ITypeDefOrRef ReadInlineType(Instruction instr)
		{
			return this.ReadToken(this.reader.ReadUInt32()) as ITypeDefOrRef;
		}

		// Token: 0x06002020 RID: 8224 RVA: 0x00062D24 File Offset: 0x00060F24
		private object ReadToken(uint token)
		{
			uint num = token & 16777215U;
			uint num2 = token >> 24;
			if (num2 <= 10U)
			{
				switch (num2)
				{
				case 2U:
					return this.ImportType(num);
				case 3U:
				case 5U:
					goto IL_6E;
				case 4U:
					return this.ImportField(num);
				case 6U:
					break;
				default:
					if (num2 != 10U)
					{
						goto IL_6E;
					}
					break;
				}
				return this.ImportMethod(num);
			}
			if (num2 == 17U)
			{
				return this.ImportSignature(num);
			}
			if (num2 == 112U)
			{
				return this.Resolve(num) as string;
			}
			IL_6E:
			return null;
		}

		// Token: 0x06002021 RID: 8225 RVA: 0x00062DA0 File Offset: 0x00060FA0
		private IMethod ImportMethod(uint rid)
		{
			object obj = this.Resolve(rid);
			if (obj == null)
			{
				return null;
			}
			if (obj is RuntimeMethodHandle)
			{
				if ((this.options & DynamicMethodBodyReaderOptions.UnknownDeclaringType) != DynamicMethodBodyReaderOptions.None)
				{
					return this.importer.Import(MethodBase.GetMethodFromHandle((RuntimeMethodHandle)obj, default(RuntimeTypeHandle)));
				}
				return this.importer.Import(MethodBase.GetMethodFromHandle((RuntimeMethodHandle)obj));
			}
			else
			{
				if (obj.GetType().ToString() == "System.Reflection.Emit.GenericMethodInfo")
				{
					RuntimeTypeHandle declaringType = (RuntimeTypeHandle)DynamicMethodBodyReader.gmiContextFieldInfo.Read(obj);
					MethodBase methodFromHandle = MethodBase.GetMethodFromHandle((RuntimeMethodHandle)DynamicMethodBodyReader.gmiMethodHandleFieldInfo.Read(obj), declaringType);
					return this.importer.Import(methodFromHandle);
				}
				if (obj.GetType().ToString() == "System.Reflection.Emit.VarArgMethod")
				{
					MethodInfo varArgMethod = this.GetVarArgMethod(obj);
					if (!(varArgMethod is DynamicMethod))
					{
						return this.importer.Import(varArgMethod);
					}
					obj = varArgMethod;
				}
				if (obj is DynamicMethod)
				{
					throw new Exception("DynamicMethod calls another DynamicMethod");
				}
				return null;
			}
		}

		// Token: 0x06002022 RID: 8226 RVA: 0x00062EAC File Offset: 0x000610AC
		private MethodInfo GetVarArgMethod(object obj)
		{
			if (DynamicMethodBodyReader.vamDynamicMethodFieldInfo.Exists(obj))
			{
				MethodInfo methodInfo = DynamicMethodBodyReader.vamMethodFieldInfo.Read(obj) as MethodInfo;
				return (DynamicMethodBodyReader.vamDynamicMethodFieldInfo.Read(obj) as DynamicMethod) ?? methodInfo;
			}
			return DynamicMethodBodyReader.vamMethodFieldInfo.Read(obj) as MethodInfo;
		}

		// Token: 0x06002023 RID: 8227 RVA: 0x00062F00 File Offset: 0x00061100
		private IField ImportField(uint rid)
		{
			object obj = this.Resolve(rid);
			if (obj == null)
			{
				return null;
			}
			if (obj is RuntimeFieldHandle)
			{
				if ((this.options & DynamicMethodBodyReaderOptions.UnknownDeclaringType) != DynamicMethodBodyReaderOptions.None)
				{
					return this.importer.Import(FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)obj, default(RuntimeTypeHandle)));
				}
				return this.importer.Import(FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)obj));
			}
			else
			{
				if (obj.GetType().ToString() == "System.Reflection.Emit.GenericFieldInfo")
				{
					RuntimeTypeHandle declaringType = (RuntimeTypeHandle)DynamicMethodBodyReader.gfiContextFieldInfo.Read(obj);
					FieldInfo fieldFromHandle = FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)DynamicMethodBodyReader.gfiFieldHandleFieldInfo.Read(obj), declaringType);
					return this.importer.Import(fieldFromHandle);
				}
				return null;
			}
		}

		// Token: 0x06002024 RID: 8228 RVA: 0x00062FBC File Offset: 0x000611BC
		private ITypeDefOrRef ImportType(uint rid)
		{
			object obj = this.Resolve(rid);
			if (obj is RuntimeTypeHandle)
			{
				return this.importer.Import(Type.GetTypeFromHandle((RuntimeTypeHandle)obj));
			}
			return null;
		}

		// Token: 0x06002025 RID: 8229 RVA: 0x00062FF4 File Offset: 0x000611F4
		private CallingConventionSig ImportSignature(uint rid)
		{
			byte[] array = this.Resolve(rid) as byte[];
			if (array == null)
			{
				return null;
			}
			return SignatureReader.ReadSig(this, this.module.CorLibTypes, array, this.gpContext);
		}

		// Token: 0x06002026 RID: 8230 RVA: 0x0006302B File Offset: 0x0006122B
		private object Resolve(uint index)
		{
			if (index >= (uint)this.tokens.Count)
			{
				return null;
			}
			return this.tokens[(int)index];
		}

		// Token: 0x06002027 RID: 8231 RVA: 0x0006304C File Offset: 0x0006124C
		ITypeDefOrRef ISignatureReaderHelper.ResolveTypeDefOrRef(uint codedToken, GenericParamContext gpContext)
		{
			uint token;
			if (!CodedToken.TypeDefOrRef.Decode(codedToken, out token))
			{
				return null;
			}
			Table table = MDToken.ToTable(token);
			if (table - Table.TypeRef <= 1 || table == Table.TypeSpec)
			{
				return this.module.ResolveToken(token) as ITypeDefOrRef;
			}
			return null;
		}

		// Token: 0x06002028 RID: 8232 RVA: 0x00063090 File Offset: 0x00061290
		TypeSig ISignatureReaderHelper.ConvertRTInternalAddress(IntPtr address)
		{
			return this.importer.ImportAsTypeSig(MethodTableToTypeConverter.Convert(address));
		}

		// Token: 0x04000DFA RID: 3578
		private static readonly DynamicMethodBodyReader.ReflectionFieldInfo rtdmOwnerFieldInfo = new DynamicMethodBodyReader.ReflectionFieldInfo("m_owner");

		// Token: 0x04000DFB RID: 3579
		private static readonly DynamicMethodBodyReader.ReflectionFieldInfo dmResolverFieldInfo = new DynamicMethodBodyReader.ReflectionFieldInfo("m_resolver");

		// Token: 0x04000DFC RID: 3580
		private static readonly DynamicMethodBodyReader.ReflectionFieldInfo rslvCodeFieldInfo = new DynamicMethodBodyReader.ReflectionFieldInfo("m_code");

		// Token: 0x04000DFD RID: 3581
		private static readonly DynamicMethodBodyReader.ReflectionFieldInfo rslvDynamicScopeFieldInfo = new DynamicMethodBodyReader.ReflectionFieldInfo("m_scope");

		// Token: 0x04000DFE RID: 3582
		private static readonly DynamicMethodBodyReader.ReflectionFieldInfo rslvMethodFieldInfo = new DynamicMethodBodyReader.ReflectionFieldInfo("m_method");

		// Token: 0x04000DFF RID: 3583
		private static readonly DynamicMethodBodyReader.ReflectionFieldInfo rslvLocalsFieldInfo = new DynamicMethodBodyReader.ReflectionFieldInfo("m_localSignature");

		// Token: 0x04000E00 RID: 3584
		private static readonly DynamicMethodBodyReader.ReflectionFieldInfo rslvMaxStackFieldInfo = new DynamicMethodBodyReader.ReflectionFieldInfo("m_stackSize");

		// Token: 0x04000E01 RID: 3585
		private static readonly DynamicMethodBodyReader.ReflectionFieldInfo rslvExceptionsFieldInfo = new DynamicMethodBodyReader.ReflectionFieldInfo("m_exceptions");

		// Token: 0x04000E02 RID: 3586
		private static readonly DynamicMethodBodyReader.ReflectionFieldInfo rslvExceptionHeaderFieldInfo = new DynamicMethodBodyReader.ReflectionFieldInfo("m_exceptionHeader");

		// Token: 0x04000E03 RID: 3587
		private static readonly DynamicMethodBodyReader.ReflectionFieldInfo scopeTokensFieldInfo = new DynamicMethodBodyReader.ReflectionFieldInfo("m_tokens");

		// Token: 0x04000E04 RID: 3588
		private static readonly DynamicMethodBodyReader.ReflectionFieldInfo gfiFieldHandleFieldInfo = new DynamicMethodBodyReader.ReflectionFieldInfo("m_field", "m_fieldHandle");

		// Token: 0x04000E05 RID: 3589
		private static readonly DynamicMethodBodyReader.ReflectionFieldInfo gfiContextFieldInfo = new DynamicMethodBodyReader.ReflectionFieldInfo("m_context");

		// Token: 0x04000E06 RID: 3590
		private static readonly DynamicMethodBodyReader.ReflectionFieldInfo gmiMethodHandleFieldInfo = new DynamicMethodBodyReader.ReflectionFieldInfo("m_method", "m_methodHandle");

		// Token: 0x04000E07 RID: 3591
		private static readonly DynamicMethodBodyReader.ReflectionFieldInfo gmiContextFieldInfo = new DynamicMethodBodyReader.ReflectionFieldInfo("m_context");

		// Token: 0x04000E08 RID: 3592
		private static readonly DynamicMethodBodyReader.ReflectionFieldInfo ehCatchAddrFieldInfo = new DynamicMethodBodyReader.ReflectionFieldInfo("m_catchAddr");

		// Token: 0x04000E09 RID: 3593
		private static readonly DynamicMethodBodyReader.ReflectionFieldInfo ehCatchClassFieldInfo = new DynamicMethodBodyReader.ReflectionFieldInfo("m_catchClass");

		// Token: 0x04000E0A RID: 3594
		private static readonly DynamicMethodBodyReader.ReflectionFieldInfo ehCatchEndAddrFieldInfo = new DynamicMethodBodyReader.ReflectionFieldInfo("m_catchEndAddr");

		// Token: 0x04000E0B RID: 3595
		private static readonly DynamicMethodBodyReader.ReflectionFieldInfo ehCurrentCatchFieldInfo = new DynamicMethodBodyReader.ReflectionFieldInfo("m_currentCatch");

		// Token: 0x04000E0C RID: 3596
		private static readonly DynamicMethodBodyReader.ReflectionFieldInfo ehTypeFieldInfo = new DynamicMethodBodyReader.ReflectionFieldInfo("m_type");

		// Token: 0x04000E0D RID: 3597
		private static readonly DynamicMethodBodyReader.ReflectionFieldInfo ehStartAddrFieldInfo = new DynamicMethodBodyReader.ReflectionFieldInfo("m_startAddr");

		// Token: 0x04000E0E RID: 3598
		private static readonly DynamicMethodBodyReader.ReflectionFieldInfo ehEndAddrFieldInfo = new DynamicMethodBodyReader.ReflectionFieldInfo("m_endAddr");

		// Token: 0x04000E0F RID: 3599
		private static readonly DynamicMethodBodyReader.ReflectionFieldInfo ehEndFinallyFieldInfo = new DynamicMethodBodyReader.ReflectionFieldInfo("m_endFinally");

		// Token: 0x04000E10 RID: 3600
		private static readonly DynamicMethodBodyReader.ReflectionFieldInfo vamMethodFieldInfo = new DynamicMethodBodyReader.ReflectionFieldInfo("m_method");

		// Token: 0x04000E11 RID: 3601
		private static readonly DynamicMethodBodyReader.ReflectionFieldInfo vamDynamicMethodFieldInfo = new DynamicMethodBodyReader.ReflectionFieldInfo("m_dynamicMethod");

		// Token: 0x04000E12 RID: 3602
		private readonly ModuleDef module;

		// Token: 0x04000E13 RID: 3603
		private readonly Importer importer;

		// Token: 0x04000E14 RID: 3604
		private readonly GenericParamContext gpContext;

		// Token: 0x04000E15 RID: 3605
		private readonly MethodDef method;

		// Token: 0x04000E16 RID: 3606
		private readonly int codeSize;

		// Token: 0x04000E17 RID: 3607
		private readonly int maxStack;

		// Token: 0x04000E18 RID: 3608
		private readonly List<object> tokens;

		// Token: 0x04000E19 RID: 3609
		private readonly IList<object> ehInfos;

		// Token: 0x04000E1A RID: 3610
		private readonly byte[] ehHeader;

		// Token: 0x04000E1B RID: 3611
		private readonly string methodName;

		// Token: 0x04000E1C RID: 3612
		private readonly DynamicMethodBodyReaderOptions options;

		// Token: 0x0200034E RID: 846
		private class ReflectionFieldInfo
		{
			// Token: 0x06002375 RID: 9077 RVA: 0x0006E462 File Offset: 0x0006C662
			public ReflectionFieldInfo(string fieldName)
			{
				this.fieldName1 = fieldName;
			}

			// Token: 0x06002376 RID: 9078 RVA: 0x0006E471 File Offset: 0x0006C671
			public ReflectionFieldInfo(string fieldName1, string fieldName2)
			{
				this.fieldName1 = fieldName1;
				this.fieldName2 = fieldName2;
			}

			// Token: 0x06002377 RID: 9079 RVA: 0x0006E488 File Offset: 0x0006C688
			public object Read(object instance)
			{
				if (this.fieldInfo == null)
				{
					this.InitializeField(instance.GetType());
				}
				if (this.fieldInfo == null)
				{
					throw new Exception(string.Concat(new string[]
					{
						"Couldn't find field '",
						this.fieldName1,
						"' or '",
						this.fieldName2,
						"'"
					}));
				}
				return this.fieldInfo.GetValue(instance);
			}

			// Token: 0x06002378 RID: 9080 RVA: 0x0006E4F8 File Offset: 0x0006C6F8
			public bool Exists(object instance)
			{
				this.InitializeField(instance.GetType());
				return this.fieldInfo != null;
			}

			// Token: 0x06002379 RID: 9081 RVA: 0x0006E514 File Offset: 0x0006C714
			private void InitializeField(Type type)
			{
				if (this.fieldInfo != null)
				{
					return;
				}
				BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
				this.fieldInfo = type.GetField(this.fieldName1, bindingAttr);
				if (this.fieldInfo == null && this.fieldName2 != null)
				{
					this.fieldInfo = type.GetField(this.fieldName2, bindingAttr);
				}
			}

			// Token: 0x040011E5 RID: 4581
			private FieldInfo fieldInfo;

			// Token: 0x040011E6 RID: 4582
			private readonly string fieldName1;

			// Token: 0x040011E7 RID: 4583
			private readonly string fieldName2;
		}

		// Token: 0x0200034F RID: 847
		private class ExceptionInfo
		{
			// Token: 0x040011E8 RID: 4584
			public int[] CatchAddr;

			// Token: 0x040011E9 RID: 4585
			public Type[] CatchClass;

			// Token: 0x040011EA RID: 4586
			public int[] CatchEndAddr;

			// Token: 0x040011EB RID: 4587
			public int CurrentCatch;

			// Token: 0x040011EC RID: 4588
			public int[] Type;

			// Token: 0x040011ED RID: 4589
			public int StartAddr;

			// Token: 0x040011EE RID: 4590
			public int EndAddr;

			// Token: 0x040011EF RID: 4591
			public int EndFinally;
		}
	}
}
