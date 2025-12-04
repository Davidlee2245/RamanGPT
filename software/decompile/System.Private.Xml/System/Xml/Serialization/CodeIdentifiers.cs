using System;
using System.Collections;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace System.Xml.Serialization
{
	// Token: 0x0200059B RID: 1435
	[Nullable(0)]
	[NullableContext(1)]
	public class CodeIdentifiers
	{
		// Token: 0x06003B7E RID: 15230 RVA: 0x00194F8C File Offset: 0x00193B8C
		public CodeIdentifiers() : this(true)
		{
		}

		// Token: 0x06003B7F RID: 15231 RVA: 0x00194F98 File Offset: 0x00193B98
		public CodeIdentifiers(bool caseSensitive)
		{
			if (caseSensitive)
			{
				this._identifiers = new Hashtable();
				this._reservedIdentifiers = new Hashtable();
			}
			else
			{
				IEqualityComparer equalityComparer = new CaseInsensitiveKeyComparer();
				this._identifiers = new Hashtable(equalityComparer);
				this._reservedIdentifiers = new Hashtable(equalityComparer);
			}
			this._list = new ArrayList();
		}

		// Token: 0x06003B80 RID: 15232 RVA: 0x00194FEF File Offset: 0x00193BEF
		public void Clear()
		{
			this._identifiers.Clear();
			this._list.Clear();
		}

		// Token: 0x17000EB4 RID: 3764
		// (get) Token: 0x06003B81 RID: 15233 RVA: 0x00195007 File Offset: 0x00193C07
		// (set) Token: 0x06003B82 RID: 15234 RVA: 0x0019500F File Offset: 0x00193C0F
		public bool UseCamelCasing
		{
			get
			{
				return this._camelCase;
			}
			set
			{
				this._camelCase = value;
			}
		}

		// Token: 0x06003B83 RID: 15235 RVA: 0x00195018 File Offset: 0x00193C18
		public string MakeRightCase(string identifier)
		{
			if (this._camelCase)
			{
				return CodeIdentifier.MakeCamel(identifier);
			}
			return CodeIdentifier.MakePascal(identifier);
		}

		// Token: 0x06003B84 RID: 15236 RVA: 0x00195030 File Offset: 0x00193C30
		public string MakeUnique(string identifier)
		{
			if (this.IsInUse(identifier))
			{
				int num = 1;
				string text;
				for (;;)
				{
					text = identifier + num.ToString(CultureInfo.InvariantCulture);
					if (!this.IsInUse(text))
					{
						break;
					}
					num++;
				}
				identifier = text;
			}
			if (identifier.Length > 511)
			{
				return this.MakeUnique("Item");
			}
			return identifier;
		}

		// Token: 0x06003B85 RID: 15237 RVA: 0x00195089 File Offset: 0x00193C89
		public void AddReserved(string identifier)
		{
			this._reservedIdentifiers.Add(identifier, identifier);
		}

		// Token: 0x06003B86 RID: 15238 RVA: 0x00195098 File Offset: 0x00193C98
		public void RemoveReserved(string identifier)
		{
			this._reservedIdentifiers.Remove(identifier);
		}

		// Token: 0x06003B87 RID: 15239 RVA: 0x001950A6 File Offset: 0x00193CA6
		public string AddUnique(string identifier, [Nullable(2)] object value)
		{
			identifier = this.MakeUnique(identifier);
			this.Add(identifier, value);
			return identifier;
		}

		// Token: 0x06003B88 RID: 15240 RVA: 0x001950BA File Offset: 0x00193CBA
		public bool IsInUse(string identifier)
		{
			return this._identifiers.Contains(identifier) || this._reservedIdentifiers.Contains(identifier);
		}

		// Token: 0x06003B89 RID: 15241 RVA: 0x001950D8 File Offset: 0x00193CD8
		public void Add(string identifier, [Nullable(2)] object value)
		{
			this._identifiers.Add(identifier, value);
			this._list.Add(value);
		}

		// Token: 0x06003B8A RID: 15242 RVA: 0x001950F4 File Offset: 0x00193CF4
		public void Remove(string identifier)
		{
			this._list.Remove(this._identifiers[identifier]);
			this._identifiers.Remove(identifier);
		}

		// Token: 0x06003B8B RID: 15243 RVA: 0x0019511C File Offset: 0x00193D1C
		public object ToArray(Type type)
		{
			Array array = Array.CreateInstance(type, this._list.Count);
			this._list.CopyTo(array, 0);
			return array;
		}

		// Token: 0x06003B8C RID: 15244 RVA: 0x0019514C File Offset: 0x00193D4C
		internal CodeIdentifiers Clone()
		{
			return new CodeIdentifiers
			{
				_identifiers = (Hashtable)this._identifiers.Clone(),
				_reservedIdentifiers = (Hashtable)this._reservedIdentifiers.Clone(),
				_list = (ArrayList)this._list.Clone(),
				_camelCase = this._camelCase
			};
		}

		// Token: 0x040020D8 RID: 8408
		private Hashtable _identifiers;

		// Token: 0x040020D9 RID: 8409
		private Hashtable _reservedIdentifiers;

		// Token: 0x040020DA RID: 8410
		private ArrayList _list;

		// Token: 0x040020DB RID: 8411
		private bool _camelCase;
	}
}
