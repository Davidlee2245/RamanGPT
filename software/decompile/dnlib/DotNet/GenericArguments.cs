using System;
using System.Collections.Generic;

namespace dnlib.DotNet
{
	// Token: 0x0200008C RID: 140
	internal sealed class GenericArguments
	{
		// Token: 0x0600074F RID: 1871 RVA: 0x00014F7F File Offset: 0x0001317F
		public void PushTypeArgs(IList<TypeSig> typeArgs)
		{
			this.typeArgsStack.Push(typeArgs);
		}

		// Token: 0x06000750 RID: 1872 RVA: 0x00014F8D File Offset: 0x0001318D
		public IList<TypeSig> PopTypeArgs()
		{
			return this.typeArgsStack.Pop();
		}

		// Token: 0x06000751 RID: 1873 RVA: 0x00014F9A File Offset: 0x0001319A
		public void PushMethodArgs(IList<TypeSig> methodArgs)
		{
			this.methodArgsStack.Push(methodArgs);
		}

		// Token: 0x06000752 RID: 1874 RVA: 0x00014FA8 File Offset: 0x000131A8
		public IList<TypeSig> PopMethodArgs()
		{
			return this.methodArgsStack.Pop();
		}

		// Token: 0x06000753 RID: 1875 RVA: 0x00014FB8 File Offset: 0x000131B8
		public TypeSig Resolve(TypeSig typeSig)
		{
			if (typeSig == null)
			{
				return null;
			}
			GenericMVar genericMVar = typeSig as GenericMVar;
			if (genericMVar != null)
			{
				TypeSig typeSig2 = this.methodArgsStack.Resolve(genericMVar.Number);
				if (typeSig2 == null || typeSig2 == typeSig)
				{
					return typeSig;
				}
				return typeSig2;
			}
			else
			{
				GenericVar genericVar = typeSig as GenericVar;
				if (genericVar == null)
				{
					return typeSig;
				}
				TypeSig typeSig3 = this.typeArgsStack.Resolve(genericVar.Number);
				if (typeSig3 == null || typeSig3 == typeSig)
				{
					return typeSig;
				}
				return typeSig3;
			}
		}

		// Token: 0x04000284 RID: 644
		private GenericArgumentsStack typeArgsStack = new GenericArgumentsStack(true);

		// Token: 0x04000285 RID: 645
		private GenericArgumentsStack methodArgsStack = new GenericArgumentsStack(false);
	}
}
