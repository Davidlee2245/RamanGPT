using System;
using System.Collections.Generic;

namespace dnlib.DotNet
{
	// Token: 0x02000049 RID: 73
	internal readonly struct AllTypesHelper
	{
		// Token: 0x06000250 RID: 592 RVA: 0x000069EC File Offset: 0x00004BEC
		public static IEnumerable<TypeDef> Types(IEnumerable<TypeDef> types)
		{
			Dictionary<TypeDef, bool> visited = new Dictionary<TypeDef, bool>();
			Stack<IEnumerator<TypeDef>> stack = new Stack<IEnumerator<TypeDef>>();
			if (types != null)
			{
				stack.Push(types.GetEnumerator());
			}
			while (stack.Count > 0)
			{
				IEnumerator<TypeDef> enumerator = stack.Pop();
				while (enumerator.MoveNext())
				{
					TypeDef type = enumerator.Current;
					if (!visited.ContainsKey(type))
					{
						visited[type] = true;
						yield return type;
						if (type.NestedTypes.Count > 0)
						{
							stack.Push(enumerator);
							enumerator = type.NestedTypes.GetEnumerator();
						}
						type = null;
					}
				}
				enumerator = null;
			}
			yield break;
		}
	}
}
