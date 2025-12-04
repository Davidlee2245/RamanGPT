using System;
using System.Collections.Generic;
using System.Diagnostics.SymbolStore;
using System.Threading;
using dnlib.DotNet.Emit;
using dnlib.DotNet.Pdb.Symbols;

namespace dnlib.DotNet.Pdb.Dss
{
	// Token: 0x02000251 RID: 593
	internal sealed class SymbolMethodImpl : SymbolMethod
	{
		// Token: 0x06001CF2 RID: 7410 RVA: 0x00057F55 File Offset: 0x00056155
		public SymbolMethodImpl(SymbolReaderImpl reader, ISymUnmanagedMethod method)
		{
			this.reader = reader;
			this.method = method;
			this.asyncMethod = (method as ISymUnmanagedAsyncMethod);
		}

		// Token: 0x17000892 RID: 2194
		// (get) Token: 0x06001CF3 RID: 7411 RVA: 0x00057F78 File Offset: 0x00056178
		public override int Token
		{
			get
			{
				uint result;
				this.method.GetToken(out result);
				return (int)result;
			}
		}

		// Token: 0x17000893 RID: 2195
		// (get) Token: 0x06001CF4 RID: 7412 RVA: 0x00057F94 File Offset: 0x00056194
		public override SymbolScope RootScope
		{
			get
			{
				if (this.rootScope == null)
				{
					ISymUnmanagedScope symUnmanagedScope;
					this.method.GetRootScope(out symUnmanagedScope);
					Interlocked.CompareExchange<SymbolScope>(ref this.rootScope, (symUnmanagedScope == null) ? null : new SymbolScopeImpl(symUnmanagedScope, this, null), null);
				}
				return this.rootScope;
			}
		}

		// Token: 0x17000894 RID: 2196
		// (get) Token: 0x06001CF5 RID: 7413 RVA: 0x00057FDC File Offset: 0x000561DC
		public override IList<SymbolSequencePoint> SequencePoints
		{
			get
			{
				if (this.sequencePoints == null)
				{
					uint num;
					this.method.GetSequencePointCount(out num);
					SymbolSequencePoint[] array = new SymbolSequencePoint[num];
					int[] array2 = new int[array.Length];
					new ISymbolDocument[array.Length];
					int[] array3 = new int[array.Length];
					int[] array4 = new int[array.Length];
					int[] array5 = new int[array.Length];
					int[] array6 = new int[array.Length];
					ISymUnmanagedDocument[] array7 = new ISymUnmanagedDocument[array.Length];
					if (array.Length != 0)
					{
						uint num2;
						this.method.GetSequencePoints((uint)array.Length, out num2, array2, array7, array3, array4, array5, array6);
					}
					for (int i = 0; i < array.Length; i++)
					{
						array[i] = new SymbolSequencePoint
						{
							Offset = array2[i],
							Document = new SymbolDocumentImpl(array7[i]),
							Line = array3[i],
							Column = array4[i],
							EndLine = array5[i],
							EndColumn = array6[i]
						};
					}
					this.sequencePoints = array;
				}
				return this.sequencePoints;
			}
		}

		// Token: 0x17000895 RID: 2197
		// (get) Token: 0x06001CF6 RID: 7414 RVA: 0x000580EB File Offset: 0x000562EB
		public int AsyncKickoffMethod
		{
			get
			{
				if (this.asyncMethod == null || !this.asyncMethod.IsAsyncMethod())
				{
					return 0;
				}
				return (int)this.asyncMethod.GetKickoffMethod();
			}
		}

		// Token: 0x17000896 RID: 2198
		// (get) Token: 0x06001CF7 RID: 7415 RVA: 0x00058110 File Offset: 0x00056310
		public uint? AsyncCatchHandlerILOffset
		{
			get
			{
				if (this.asyncMethod == null || !this.asyncMethod.IsAsyncMethod())
				{
					return null;
				}
				if (!this.asyncMethod.HasCatchHandlerILOffset())
				{
					return null;
				}
				return new uint?(this.asyncMethod.GetCatchHandlerILOffset());
			}
		}

		// Token: 0x17000897 RID: 2199
		// (get) Token: 0x06001CF8 RID: 7416 RVA: 0x00058164 File Offset: 0x00056364
		public IList<SymbolAsyncStepInfo> AsyncStepInfos
		{
			get
			{
				if (this.asyncMethod == null || !this.asyncMethod.IsAsyncMethod())
				{
					return null;
				}
				if (this.asyncStepInfos == null)
				{
					uint asyncStepInfoCount = this.asyncMethod.GetAsyncStepInfoCount();
					uint[] array = new uint[asyncStepInfoCount];
					uint[] array2 = new uint[asyncStepInfoCount];
					uint[] array3 = new uint[asyncStepInfoCount];
					this.asyncMethod.GetAsyncStepInfo(asyncStepInfoCount, out asyncStepInfoCount, array, array2, array3);
					SymbolAsyncStepInfo[] array4 = new SymbolAsyncStepInfo[asyncStepInfoCount];
					for (int i = 0; i < array4.Length; i++)
					{
						array4[i] = new SymbolAsyncStepInfo(array[i], array2[i], array3[i]);
					}
					this.asyncStepInfos = array4;
				}
				return this.asyncStepInfos;
			}
		}

		// Token: 0x06001CF9 RID: 7417 RVA: 0x0005820B File Offset: 0x0005640B
		public override void GetCustomDebugInfos(MethodDef method, CilBody body, IList<PdbCustomDebugInfo> result)
		{
			this.reader.GetCustomDebugInfos(this, method, body, result);
		}

		// Token: 0x04000AF6 RID: 2806
		private readonly SymbolReaderImpl reader;

		// Token: 0x04000AF7 RID: 2807
		private readonly ISymUnmanagedMethod method;

		// Token: 0x04000AF8 RID: 2808
		private readonly ISymUnmanagedAsyncMethod asyncMethod;

		// Token: 0x04000AF9 RID: 2809
		private volatile SymbolScope rootScope;

		// Token: 0x04000AFA RID: 2810
		private volatile SymbolSequencePoint[] sequencePoints;

		// Token: 0x04000AFB RID: 2811
		private volatile SymbolAsyncStepInfo[] asyncStepInfos;
	}
}
