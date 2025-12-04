using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Reflection.Emit;

namespace System.Xml.Serialization
{
	// Token: 0x02000596 RID: 1430
	internal class LocalScope
	{
		// Token: 0x06003B66 RID: 15206 RVA: 0x00194925 File Offset: 0x00193525
		public LocalScope()
		{
			this._locals = new Dictionary<string, LocalBuilder>();
		}

		// Token: 0x06003B67 RID: 15207 RVA: 0x00194938 File Offset: 0x00193538
		public LocalScope(LocalScope parent) : this()
		{
			this.parent = parent;
		}

		// Token: 0x06003B68 RID: 15208 RVA: 0x00194947 File Offset: 0x00193547
		public bool TryGetValue(string key, [NotNullWhen(true)] out LocalBuilder value)
		{
			if (this._locals.TryGetValue(key, out value))
			{
				return true;
			}
			if (this.parent != null)
			{
				return this.parent.TryGetValue(key, out value);
			}
			value = null;
			return false;
		}

		// Token: 0x17000EB3 RID: 3763
		public LocalBuilder this[string key]
		{
			get
			{
				LocalBuilder result;
				this.TryGetValue(key, out result);
				return result;
			}
			[param: DisallowNull]
			set
			{
				this._locals[key] = value;
			}
		}

		// Token: 0x06003B6B RID: 15211 RVA: 0x0019499C File Offset: 0x0019359C
		public void AddToFreeLocals(Dictionary<Tuple<Type, string>, Queue<LocalBuilder>> freeLocals)
		{
			foreach (KeyValuePair<string, LocalBuilder> keyValuePair in this._locals)
			{
				Tuple<Type, string> key = new Tuple<Type, string>(keyValuePair.Value.LocalType, keyValuePair.Key);
				Queue<LocalBuilder> queue;
				if (freeLocals.TryGetValue(key, out queue))
				{
					queue.Enqueue(keyValuePair.Value);
				}
				else
				{
					queue = new Queue<LocalBuilder>();
					queue.Enqueue(keyValuePair.Value);
					freeLocals.Add(key, queue);
				}
			}
		}

		// Token: 0x040020D0 RID: 8400
		public readonly LocalScope parent;

		// Token: 0x040020D1 RID: 8401
		private readonly Dictionary<string, LocalBuilder> _locals;
	}
}
