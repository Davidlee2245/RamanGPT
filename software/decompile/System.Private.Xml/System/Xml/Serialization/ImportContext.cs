using System;
using System.Collections;
using System.Collections.Specialized;
using System.Runtime.CompilerServices;

namespace System.Xml.Serialization
{
	// Token: 0x020005A2 RID: 1442
	[NullableContext(1)]
	[Nullable(0)]
	public class ImportContext
	{
		// Token: 0x06003BAB RID: 15275 RVA: 0x0019645B File Offset: 0x0019505B
		[NullableContext(2)]
		public ImportContext(CodeIdentifiers identifiers, bool shareTypes)
		{
			this._typeIdentifiers = identifiers;
			this._shareTypes = shareTypes;
		}

		// Token: 0x06003BAC RID: 15276 RVA: 0x00196471 File Offset: 0x00195071
		internal ImportContext() : this(null, false)
		{
		}

		// Token: 0x17000EB9 RID: 3769
		// (get) Token: 0x06003BAD RID: 15277 RVA: 0x0019647B File Offset: 0x0019507B
		internal SchemaObjectCache Cache
		{
			get
			{
				if (this._cache == null)
				{
					this._cache = new SchemaObjectCache();
				}
				return this._cache;
			}
		}

		// Token: 0x17000EBA RID: 3770
		// (get) Token: 0x06003BAE RID: 15278 RVA: 0x00196496 File Offset: 0x00195096
		internal Hashtable Elements
		{
			get
			{
				if (this._elements == null)
				{
					this._elements = new Hashtable();
				}
				return this._elements;
			}
		}

		// Token: 0x17000EBB RID: 3771
		// (get) Token: 0x06003BAF RID: 15279 RVA: 0x001964B1 File Offset: 0x001950B1
		internal Hashtable Mappings
		{
			get
			{
				if (this._mappings == null)
				{
					this._mappings = new Hashtable();
				}
				return this._mappings;
			}
		}

		// Token: 0x17000EBC RID: 3772
		// (get) Token: 0x06003BB0 RID: 15280 RVA: 0x001964CC File Offset: 0x001950CC
		public CodeIdentifiers TypeIdentifiers
		{
			get
			{
				if (this._typeIdentifiers == null)
				{
					this._typeIdentifiers = new CodeIdentifiers();
				}
				return this._typeIdentifiers;
			}
		}

		// Token: 0x17000EBD RID: 3773
		// (get) Token: 0x06003BB1 RID: 15281 RVA: 0x001964E7 File Offset: 0x001950E7
		public bool ShareTypes
		{
			get
			{
				return this._shareTypes;
			}
		}

		// Token: 0x17000EBE RID: 3774
		// (get) Token: 0x06003BB2 RID: 15282 RVA: 0x001964EF File Offset: 0x001950EF
		public StringCollection Warnings
		{
			get
			{
				return this.Cache.Warnings;
			}
		}

		// Token: 0x040020EB RID: 8427
		private readonly bool _shareTypes;

		// Token: 0x040020EC RID: 8428
		private SchemaObjectCache _cache;

		// Token: 0x040020ED RID: 8429
		private Hashtable _mappings;

		// Token: 0x040020EE RID: 8430
		private Hashtable _elements;

		// Token: 0x040020EF RID: 8431
		private CodeIdentifiers _typeIdentifiers;
	}
}
