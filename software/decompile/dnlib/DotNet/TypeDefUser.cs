using System;
using dnlib.Utils;

namespace dnlib.DotNet
{
	// Token: 0x02000131 RID: 305
	public class TypeDefUser : TypeDef
	{
		// Token: 0x06001105 RID: 4357 RVA: 0x0002DBDB File Offset: 0x0002BDDB
		public TypeDefUser(UTF8String name) : this(null, name, null)
		{
		}

		// Token: 0x06001106 RID: 4358 RVA: 0x0002DBE6 File Offset: 0x0002BDE6
		public TypeDefUser(UTF8String @namespace, UTF8String name) : this(@namespace, name, null)
		{
		}

		// Token: 0x06001107 RID: 4359 RVA: 0x0002DBF1 File Offset: 0x0002BDF1
		public TypeDefUser(UTF8String name, ITypeDefOrRef baseType) : this(null, name, baseType)
		{
		}

		// Token: 0x06001108 RID: 4360 RVA: 0x0002DBFC File Offset: 0x0002BDFC
		public TypeDefUser(UTF8String @namespace, UTF8String name, ITypeDefOrRef baseType)
		{
			this.fields = new LazyList<FieldDef>(this);
			this.methods = new LazyList<MethodDef>(this);
			this.genericParameters = new LazyList<GenericParam>(this);
			this.nestedTypes = new LazyList<TypeDef>(this);
			this.events = new LazyList<EventDef>(this);
			this.properties = new LazyList<PropertyDef>(this);
			this.@namespace = @namespace;
			this.name = name;
			this.baseType = baseType;
			this.baseType_isInitialized = true;
		}
	}
}
