using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using dnlib.Threading;
using dnlib.Utils;

namespace dnlib.DotNet
{
	// Token: 0x02000101 RID: 257
	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(ParameterList_CollectionDebugView))]
	public sealed class ParameterList : IList<Parameter>, ICollection<Parameter>, IEnumerable<Parameter>, IEnumerable
	{
		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x06000D7A RID: 3450 RVA: 0x00022241 File Offset: 0x00020441
		public MethodDef Method
		{
			get
			{
				return this.method;
			}
		}

		// Token: 0x170004AB RID: 1195
		// (get) Token: 0x06000D7B RID: 3451 RVA: 0x0002224C File Offset: 0x0002044C
		public int Count
		{
			get
			{
				this.theLock.EnterReadLock();
				int count;
				try
				{
					count = this.parameters.Count;
				}
				finally
				{
					this.theLock.ExitReadLock();
				}
				return count;
			}
		}

		// Token: 0x170004AC RID: 1196
		// (get) Token: 0x06000D7C RID: 3452 RVA: 0x00022290 File Offset: 0x00020490
		public int MethodSigIndexBase
		{
			get
			{
				this.theLock.EnterReadLock();
				int result;
				try
				{
					result = ((this.methodSigIndexBase == 1) ? 1 : 0);
				}
				finally
				{
					this.theLock.ExitReadLock();
				}
				return result;
			}
		}

		// Token: 0x170004AD RID: 1197
		public Parameter this[int index]
		{
			get
			{
				this.theLock.EnterReadLock();
				Parameter result;
				try
				{
					result = this.parameters[index];
				}
				finally
				{
					this.theLock.ExitReadLock();
				}
				return result;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x06000D7F RID: 3455 RVA: 0x00022324 File Offset: 0x00020524
		public Parameter ReturnParameter
		{
			get
			{
				this.theLock.EnterReadLock();
				Parameter result;
				try
				{
					result = this.returnParameter;
				}
				finally
				{
					this.theLock.ExitReadLock();
				}
				return result;
			}
		}

		// Token: 0x06000D80 RID: 3456 RVA: 0x00022364 File Offset: 0x00020564
		public ParameterList(MethodDef method, TypeDef declaringType)
		{
			this.method = method;
			this.parameters = new List<Parameter>();
			this.methodSigIndexBase = -1;
			this.hiddenThisParameter = new Parameter(this, 0, -2);
			this.returnParameter = new Parameter(this, -1, -1);
			this.UpdateThisParameterType(declaringType);
			this.UpdateParameterTypes();
		}

		// Token: 0x06000D81 RID: 3457 RVA: 0x000223C8 File Offset: 0x000205C8
		internal void UpdateThisParameterType(TypeDef methodDeclaringType)
		{
			this.theLock.EnterWriteLock();
			try
			{
				if (methodDeclaringType == null)
				{
					this.hiddenThisParameter.Type = null;
				}
				else if (methodDeclaringType.IsValueType)
				{
					this.hiddenThisParameter.Type = new ByRefSig(new ValueTypeSig(methodDeclaringType));
				}
				else
				{
					this.hiddenThisParameter.Type = new ClassSig(methodDeclaringType);
				}
			}
			finally
			{
				this.theLock.ExitWriteLock();
			}
		}

		// Token: 0x06000D82 RID: 3458 RVA: 0x00022440 File Offset: 0x00020640
		public void UpdateParameterTypes()
		{
			this.theLock.EnterWriteLock();
			try
			{
				MethodSig methodSig = this.method.MethodSig;
				if (methodSig == null)
				{
					this.methodSigIndexBase = -1;
					this.parameters.Clear();
				}
				else
				{
					if (this.UpdateThisParameter_NoLock(methodSig))
					{
						this.parameters.Clear();
					}
					this.returnParameter.Type = methodSig.RetType;
					this.ResizeParameters_NoLock(methodSig.Params.Count + this.methodSigIndexBase);
					if (this.methodSigIndexBase > 0)
					{
						this.parameters[0] = this.hiddenThisParameter;
					}
					for (int i = 0; i < methodSig.Params.Count; i++)
					{
						this.parameters[i + this.methodSigIndexBase].Type = methodSig.Params[i];
					}
				}
			}
			finally
			{
				this.theLock.ExitWriteLock();
			}
		}

		// Token: 0x06000D83 RID: 3459 RVA: 0x00022530 File Offset: 0x00020730
		private bool UpdateThisParameter_NoLock(MethodSig methodSig)
		{
			int num;
			if (methodSig == null)
			{
				num = -1;
			}
			else
			{
				num = (methodSig.ImplicitThis ? 1 : 0);
			}
			if (this.methodSigIndexBase == num)
			{
				return false;
			}
			this.methodSigIndexBase = num;
			return true;
		}

		// Token: 0x06000D84 RID: 3460 RVA: 0x00022564 File Offset: 0x00020764
		private void ResizeParameters_NoLock(int length)
		{
			if (this.parameters.Count == length)
			{
				return;
			}
			if (this.parameters.Count < length)
			{
				for (int i = this.parameters.Count; i < length; i++)
				{
					this.parameters.Add(new Parameter(this, i, i - this.methodSigIndexBase));
				}
				return;
			}
			while (this.parameters.Count > length)
			{
				this.parameters.RemoveAt(this.parameters.Count - 1);
			}
		}

		// Token: 0x06000D85 RID: 3461 RVA: 0x000225E8 File Offset: 0x000207E8
		internal ParamDef FindParamDef(Parameter param)
		{
			this.theLock.EnterReadLock();
			ParamDef result;
			try
			{
				result = this.FindParamDef_NoLock(param);
			}
			finally
			{
				this.theLock.ExitReadLock();
			}
			return result;
		}

		// Token: 0x06000D86 RID: 3462 RVA: 0x00022628 File Offset: 0x00020828
		private ParamDef FindParamDef_NoLock(Parameter param)
		{
			int num;
			if (param.IsReturnTypeParameter)
			{
				num = 0;
			}
			else
			{
				if (!param.IsNormalMethodParameter)
				{
					return this.hiddenThisParamDef;
				}
				num = param.MethodSigIndex + 1;
			}
			IList<ParamDef> paramDefs = this.method.ParamDefs;
			int count = paramDefs.Count;
			for (int i = 0; i < count; i++)
			{
				ParamDef paramDef = paramDefs[i];
				if (paramDef != null && (int)paramDef.Sequence == num)
				{
					return paramDef;
				}
			}
			return null;
		}

		// Token: 0x06000D87 RID: 3463 RVA: 0x00022698 File Offset: 0x00020898
		internal void TypeUpdated(Parameter param)
		{
			MethodSig methodSig = this.method.MethodSig;
			if (methodSig == null)
			{
				return;
			}
			int methodSigIndex = param.MethodSigIndex;
			if (methodSigIndex == -1)
			{
				methodSig.RetType = param.Type;
				return;
			}
			if (methodSigIndex >= 0)
			{
				methodSig.Params[methodSigIndex] = param.Type;
			}
		}

		// Token: 0x06000D88 RID: 3464 RVA: 0x000226E4 File Offset: 0x000208E4
		internal void CreateParamDef(Parameter param)
		{
			this.theLock.EnterWriteLock();
			try
			{
				ParamDef paramDef = this.FindParamDef_NoLock(param);
				if (paramDef == null)
				{
					if (param.IsHiddenThisParameter)
					{
						this.hiddenThisParamDef = this.UpdateRowId_NoLock(new ParamDefUser(UTF8String.Empty, ushort.MaxValue, (ParamAttributes)0));
					}
					else
					{
						int num = param.IsReturnTypeParameter ? 0 : (param.MethodSigIndex + 1);
						paramDef = this.UpdateRowId_NoLock(new ParamDefUser(UTF8String.Empty, (ushort)num, (ParamAttributes)0));
						this.method.ParamDefs.Add(paramDef);
					}
				}
			}
			finally
			{
				this.theLock.ExitWriteLock();
			}
		}

		// Token: 0x06000D89 RID: 3465 RVA: 0x00022788 File Offset: 0x00020988
		private ParamDef UpdateRowId_NoLock(ParamDef pd)
		{
			TypeDef declaringType = this.method.DeclaringType;
			if (declaringType == null)
			{
				return pd;
			}
			ModuleDef module = declaringType.Module;
			if (module == null)
			{
				return pd;
			}
			return module.UpdateRowId<ParamDef>(pd);
		}

		// Token: 0x06000D8A RID: 3466 RVA: 0x000227BC File Offset: 0x000209BC
		public int IndexOf(Parameter item)
		{
			this.theLock.EnterReadLock();
			int result;
			try
			{
				result = this.parameters.IndexOf(item);
			}
			finally
			{
				this.theLock.ExitReadLock();
			}
			return result;
		}

		// Token: 0x06000D8B RID: 3467 RVA: 0x00022800 File Offset: 0x00020A00
		void IList<Parameter>.Insert(int index, Parameter item)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000D8C RID: 3468 RVA: 0x00022807 File Offset: 0x00020A07
		void IList<Parameter>.RemoveAt(int index)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000D8D RID: 3469 RVA: 0x0002280E File Offset: 0x00020A0E
		void ICollection<Parameter>.Add(Parameter item)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000D8E RID: 3470 RVA: 0x00022815 File Offset: 0x00020A15
		void ICollection<Parameter>.Clear()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000D8F RID: 3471 RVA: 0x0002281C File Offset: 0x00020A1C
		bool ICollection<Parameter>.Contains(Parameter item)
		{
			this.theLock.EnterReadLock();
			bool result;
			try
			{
				result = this.parameters.Contains(item);
			}
			finally
			{
				this.theLock.ExitReadLock();
			}
			return result;
		}

		// Token: 0x06000D90 RID: 3472 RVA: 0x00022860 File Offset: 0x00020A60
		void ICollection<Parameter>.CopyTo(Parameter[] array, int arrayIndex)
		{
			this.theLock.EnterReadLock();
			try
			{
				this.parameters.CopyTo(array, arrayIndex);
			}
			finally
			{
				this.theLock.ExitReadLock();
			}
		}

		// Token: 0x170004AF RID: 1199
		// (get) Token: 0x06000D91 RID: 3473 RVA: 0x000228A4 File Offset: 0x00020AA4
		bool ICollection<Parameter>.IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000D92 RID: 3474 RVA: 0x000228A7 File Offset: 0x00020AA7
		bool ICollection<Parameter>.Remove(Parameter item)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000D93 RID: 3475 RVA: 0x000228AE File Offset: 0x00020AAE
		public ParameterList.Enumerator GetEnumerator()
		{
			return new ParameterList.Enumerator(this);
		}

		// Token: 0x06000D94 RID: 3476 RVA: 0x000228B6 File Offset: 0x00020AB6
		IEnumerator<Parameter> IEnumerable<Parameter>.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06000D95 RID: 3477 RVA: 0x000228C3 File Offset: 0x00020AC3
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x04000421 RID: 1057
		private readonly MethodDef method;

		// Token: 0x04000422 RID: 1058
		private readonly List<Parameter> parameters;

		// Token: 0x04000423 RID: 1059
		private readonly Parameter hiddenThisParameter;

		// Token: 0x04000424 RID: 1060
		private ParamDef hiddenThisParamDef;

		// Token: 0x04000425 RID: 1061
		private readonly Parameter returnParameter;

		// Token: 0x04000426 RID: 1062
		private int methodSigIndexBase;

		// Token: 0x04000427 RID: 1063
		private readonly Lock theLock = Lock.Create();

		// Token: 0x02000301 RID: 769
		public struct Enumerator : IEnumerator<Parameter>, IEnumerator, IDisposable
		{
			// Token: 0x0600223B RID: 8763 RVA: 0x0006B3E4 File Offset: 0x000695E4
			internal Enumerator(ParameterList list)
			{
				this.list = list;
				this.current = null;
				list.theLock.EnterReadLock();
				try
				{
					this.listEnumerator = list.parameters.GetEnumerator();
				}
				finally
				{
					list.theLock.ExitReadLock();
				}
			}

			// Token: 0x170009CE RID: 2510
			// (get) Token: 0x0600223C RID: 8764 RVA: 0x0006B43C File Offset: 0x0006963C
			public Parameter Current
			{
				get
				{
					return this.current;
				}
			}

			// Token: 0x170009CF RID: 2511
			// (get) Token: 0x0600223D RID: 8765 RVA: 0x0006B444 File Offset: 0x00069644
			Parameter IEnumerator<Parameter>.Current
			{
				get
				{
					return this.current;
				}
			}

			// Token: 0x170009D0 RID: 2512
			// (get) Token: 0x0600223E RID: 8766 RVA: 0x0006B44C File Offset: 0x0006964C
			object IEnumerator.Current
			{
				get
				{
					return this.current;
				}
			}

			// Token: 0x0600223F RID: 8767 RVA: 0x0006B454 File Offset: 0x00069654
			public bool MoveNext()
			{
				this.list.theLock.EnterWriteLock();
				bool result;
				try
				{
					bool flag = this.listEnumerator.MoveNext();
					this.current = this.listEnumerator.Current;
					result = flag;
				}
				finally
				{
					this.list.theLock.ExitWriteLock();
				}
				return result;
			}

			// Token: 0x06002240 RID: 8768 RVA: 0x0006B4B4 File Offset: 0x000696B4
			public void Dispose()
			{
				this.listEnumerator.Dispose();
			}

			// Token: 0x06002241 RID: 8769 RVA: 0x0006B4C1 File Offset: 0x000696C1
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			// Token: 0x040010AC RID: 4268
			private readonly ParameterList list;

			// Token: 0x040010AD RID: 4269
			private List<Parameter>.Enumerator listEnumerator;

			// Token: 0x040010AE RID: 4270
			private Parameter current;
		}
	}
}
