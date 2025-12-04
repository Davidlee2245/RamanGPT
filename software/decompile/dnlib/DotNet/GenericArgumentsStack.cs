using System;
using System.Collections.Generic;

namespace dnlib.DotNet
{
	// Token: 0x0200008B RID: 139
	internal readonly struct GenericArgumentsStack
	{
		// Token: 0x0600074B RID: 1867 RVA: 0x00014EB5 File Offset: 0x000130B5
		public GenericArgumentsStack(bool isTypeVar)
		{
			this.argsStack = new List<IList<TypeSig>>();
			this.isTypeVar = isTypeVar;
		}

		// Token: 0x0600074C RID: 1868 RVA: 0x00014EC9 File Offset: 0x000130C9
		public void Push(IList<TypeSig> args)
		{
			this.argsStack.Add(args);
		}

		// Token: 0x0600074D RID: 1869 RVA: 0x00014ED8 File Offset: 0x000130D8
		public IList<TypeSig> Pop()
		{
			int index = this.argsStack.Count - 1;
			IList<TypeSig> result = this.argsStack[index];
			this.argsStack.RemoveAt(index);
			return result;
		}

		// Token: 0x0600074E RID: 1870 RVA: 0x00014F0C File Offset: 0x0001310C
		public TypeSig Resolve(uint number)
		{
			TypeSig result = null;
			for (int i = this.argsStack.Count - 1; i >= 0; i--)
			{
				IList<TypeSig> list = this.argsStack[i];
				if ((ulong)number >= (ulong)((long)list.Count))
				{
					return null;
				}
				TypeSig typeSig = list[(int)number];
				GenericSig genericSig = typeSig as GenericSig;
				if (genericSig == null || genericSig.IsTypeVar != this.isTypeVar)
				{
					return typeSig;
				}
				result = genericSig;
				number = genericSig.Number;
			}
			return result;
		}

		// Token: 0x04000282 RID: 642
		private readonly List<IList<TypeSig>> argsStack;

		// Token: 0x04000283 RID: 643
		private readonly bool isTypeVar;
	}
}
