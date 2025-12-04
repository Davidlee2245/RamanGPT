using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace System.Xml.Serialization
{
	// Token: 0x02000612 RID: 1554
	[Nullable(0)]
	[NullableContext(1)]
	public class XmlAttributeOverrides
	{
		// Token: 0x06003EFE RID: 16126 RVA: 0x001A6170 File Offset: 0x001A4D70
		public void Add(Type type, XmlAttributes attributes)
		{
			this.Add(type, string.Empty, attributes);
		}

		// Token: 0x06003EFF RID: 16127 RVA: 0x001A6180 File Offset: 0x001A4D80
		public void Add(Type type, string member, [Nullable(2)] XmlAttributes attributes)
		{
			Dictionary<string, XmlAttributes> dictionary;
			if (!this._types.TryGetValue(type, out dictionary))
			{
				dictionary = new Dictionary<string, XmlAttributes>();
				this._types.Add(type, dictionary);
			}
			else if (dictionary.ContainsKey(member))
			{
				throw new InvalidOperationException(SR.Format(SR.XmlAttributeSetAgain, type.FullName, member));
			}
			dictionary.Add(member, attributes);
		}

		// Token: 0x17000FAC RID: 4012
		[Nullable(2)]
		public XmlAttributes this[Type type]
		{
			[return: Nullable(2)]
			get
			{
				return this[type, string.Empty];
			}
		}

		// Token: 0x17000FAD RID: 4013
		[Nullable(2)]
		public XmlAttributes this[Type type, string member]
		{
			[return: Nullable(2)]
			get
			{
				Dictionary<string, XmlAttributes> dictionary;
				XmlAttributes result;
				if (!this._types.TryGetValue(type, out dictionary) || !dictionary.TryGetValue(member, out result))
				{
					return null;
				}
				return result;
			}
		}

		// Token: 0x0400224E RID: 8782
		private readonly Dictionary<Type, Dictionary<string, XmlAttributes>> _types = new Dictionary<Type, Dictionary<string, XmlAttributes>>();
	}
}
