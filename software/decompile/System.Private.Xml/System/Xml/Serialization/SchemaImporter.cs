using System;
using System.Collections;
using System.Runtime.CompilerServices;

namespace System.Xml.Serialization
{
	// Token: 0x020005F4 RID: 1524
	[NullableContext(1)]
	[Nullable(0)]
	public abstract class SchemaImporter
	{
		// Token: 0x06003D8F RID: 15759 RVA: 0x0019F050 File Offset: 0x0019DC50
		internal SchemaImporter(XmlSchemas schemas, CodeGenerationOptions options, ImportContext context)
		{
			if (!schemas.Contains("http://www.w3.org/2001/XMLSchema"))
			{
				schemas.AddReference(XmlSchemas.XsdSchema);
				schemas.SchemaSet.Add(XmlSchemas.XsdSchema);
			}
			if (!schemas.Contains("http://www.w3.org/XML/1998/namespace"))
			{
				schemas.AddReference(XmlSchemas.XmlSchema);
				schemas.SchemaSet.Add(XmlSchemas.XmlSchema);
			}
			this._schemas = schemas;
			this._options = options;
			this._context = context;
			this.Schemas.SetCache(this.Context.Cache, this.Context.ShareTypes);
		}

		// Token: 0x17000F44 RID: 3908
		// (get) Token: 0x06003D90 RID: 15760 RVA: 0x0019F0EB File Offset: 0x0019DCEB
		internal ImportContext Context
		{
			get
			{
				if (this._context == null)
				{
					this._context = new ImportContext();
				}
				return this._context;
			}
		}

		// Token: 0x17000F45 RID: 3909
		// (get) Token: 0x06003D91 RID: 15761 RVA: 0x0019F106 File Offset: 0x0019DD06
		internal Hashtable ImportedElements
		{
			get
			{
				return this.Context.Elements;
			}
		}

		// Token: 0x17000F46 RID: 3910
		// (get) Token: 0x06003D92 RID: 15762 RVA: 0x0019F113 File Offset: 0x0019DD13
		internal Hashtable ImportedMappings
		{
			get
			{
				return this.Context.Mappings;
			}
		}

		// Token: 0x17000F47 RID: 3911
		// (get) Token: 0x06003D93 RID: 15763 RVA: 0x0019F120 File Offset: 0x0019DD20
		internal CodeIdentifiers TypeIdentifiers
		{
			get
			{
				return this.Context.TypeIdentifiers;
			}
		}

		// Token: 0x17000F48 RID: 3912
		// (get) Token: 0x06003D94 RID: 15764 RVA: 0x0019F12D File Offset: 0x0019DD2D
		internal XmlSchemas Schemas
		{
			get
			{
				if (this._schemas == null)
				{
					this._schemas = new XmlSchemas();
				}
				return this._schemas;
			}
		}

		// Token: 0x17000F49 RID: 3913
		// (get) Token: 0x06003D95 RID: 15765 RVA: 0x0019F148 File Offset: 0x0019DD48
		internal TypeScope Scope
		{
			get
			{
				if (this._scope == null)
				{
					this._scope = new TypeScope();
				}
				return this._scope;
			}
		}

		// Token: 0x17000F4A RID: 3914
		// (get) Token: 0x06003D96 RID: 15766 RVA: 0x0019F163 File Offset: 0x0019DD63
		internal NameTable GroupsInUse
		{
			get
			{
				if (this._groupsInUse == null)
				{
					this._groupsInUse = new NameTable();
				}
				return this._groupsInUse;
			}
		}

		// Token: 0x17000F4B RID: 3915
		// (get) Token: 0x06003D97 RID: 15767 RVA: 0x0019F17E File Offset: 0x0019DD7E
		internal NameTable TypesInUse
		{
			get
			{
				if (this._typesInUse == null)
				{
					this._typesInUse = new NameTable();
				}
				return this._typesInUse;
			}
		}

		// Token: 0x17000F4C RID: 3916
		// (get) Token: 0x06003D98 RID: 15768 RVA: 0x0019F199 File Offset: 0x0019DD99
		internal CodeGenerationOptions Options
		{
			get
			{
				return this._options;
			}
		}

		// Token: 0x06003D99 RID: 15769 RVA: 0x0019F1A4 File Offset: 0x0019DDA4
		internal void MakeDerived(StructMapping structMapping, Type baseType, bool baseTypeCanBeIndirect)
		{
			structMapping.ReferencedByTopLevelElement = true;
			if (baseType != null)
			{
				TypeDesc typeDesc = this.Scope.GetTypeDesc(baseType);
				if (typeDesc != null)
				{
					TypeDesc typeDesc2 = structMapping.TypeDesc;
					if (baseTypeCanBeIndirect)
					{
						while (typeDesc2.BaseTypeDesc != null && typeDesc2.BaseTypeDesc != typeDesc)
						{
							typeDesc2 = typeDesc2.BaseTypeDesc;
						}
					}
					if (typeDesc2.BaseTypeDesc != null && typeDesc2.BaseTypeDesc != typeDesc)
					{
						throw new InvalidOperationException(SR.Format(SR.XmlInvalidBaseType, structMapping.TypeDesc.FullName, baseType.FullName, typeDesc2.BaseTypeDesc.FullName));
					}
					typeDesc2.BaseTypeDesc = typeDesc;
				}
			}
		}

		// Token: 0x06003D9A RID: 15770 RVA: 0x0019F239 File Offset: 0x0019DE39
		internal string GenerateUniqueTypeName(string typeName)
		{
			typeName = CodeIdentifier.MakeValid(typeName);
			return this.TypeIdentifiers.AddUnique(typeName, typeName);
		}

		// Token: 0x06003D9B RID: 15771 RVA: 0x0019F250 File Offset: 0x0019DE50
		private StructMapping CreateRootMapping()
		{
			TypeDesc typeDesc = this.Scope.GetTypeDesc(typeof(object));
			return new StructMapping
			{
				TypeDesc = typeDesc,
				Members = Array.Empty<MemberMapping>(),
				IncludeInSchema = false,
				TypeName = "anyType",
				Namespace = "http://www.w3.org/2001/XMLSchema"
			};
		}

		// Token: 0x06003D9C RID: 15772 RVA: 0x0019F2A9 File Offset: 0x0019DEA9
		internal StructMapping GetRootMapping()
		{
			if (this._root == null)
			{
				this._root = this.CreateRootMapping();
			}
			return this._root;
		}

		// Token: 0x06003D9D RID: 15773 RVA: 0x0019F2C5 File Offset: 0x0019DEC5
		internal StructMapping ImportRootMapping()
		{
			if (!this._rootImported)
			{
				this._rootImported = true;
				this.ImportDerivedTypes(XmlQualifiedName.Empty);
			}
			return this.GetRootMapping();
		}

		// Token: 0x06003D9E RID: 15774
		internal abstract void ImportDerivedTypes(XmlQualifiedName baseName);

		// Token: 0x06003D9F RID: 15775 RVA: 0x0019F2E7 File Offset: 0x0019DEE7
		internal void AddReference(XmlQualifiedName name, NameTable references, string error)
		{
			if (name.Namespace == "http://www.w3.org/2001/XMLSchema")
			{
				return;
			}
			if (references[name] != null)
			{
				throw new InvalidOperationException(string.Format(error, name.Name, name.Namespace));
			}
			references[name] = name;
		}

		// Token: 0x06003DA0 RID: 15776 RVA: 0x0019F325 File Offset: 0x0019DF25
		internal void RemoveReference(XmlQualifiedName name, NameTable references)
		{
			references[name] = null;
		}

		// Token: 0x06003DA1 RID: 15777 RVA: 0x0019F32F File Offset: 0x0019DF2F
		internal void AddReservedIdentifiersForDataBinding(CodeIdentifiers scope)
		{
			if ((this._options & CodeGenerationOptions.EnableDataBinding) != CodeGenerationOptions.None)
			{
				scope.AddReserved("PropertyChanged");
				scope.AddReserved("RaisePropertyChanged");
			}
		}

		// Token: 0x040021CB RID: 8651
		private XmlSchemas _schemas;

		// Token: 0x040021CC RID: 8652
		private StructMapping _root;

		// Token: 0x040021CD RID: 8653
		private readonly CodeGenerationOptions _options;

		// Token: 0x040021CE RID: 8654
		private TypeScope _scope;

		// Token: 0x040021CF RID: 8655
		private ImportContext _context;

		// Token: 0x040021D0 RID: 8656
		private bool _rootImported;

		// Token: 0x040021D1 RID: 8657
		private NameTable _typesInUse;

		// Token: 0x040021D2 RID: 8658
		private NameTable _groupsInUse;
	}
}
