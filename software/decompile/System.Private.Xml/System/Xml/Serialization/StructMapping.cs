using System;
using System.Diagnostics.CodeAnalysis;

namespace System.Xml.Serialization
{
	// Token: 0x020005B5 RID: 1461
	internal class StructMapping : TypeMapping, INameScope
	{
		// Token: 0x17000EF0 RID: 3824
		// (get) Token: 0x06003C31 RID: 15409 RVA: 0x0019778E File Offset: 0x0019638E
		// (set) Token: 0x06003C32 RID: 15410 RVA: 0x00197798 File Offset: 0x00196398
		internal StructMapping BaseMapping
		{
			get
			{
				return this._baseMapping;
			}
			[param: DisallowNull]
			set
			{
				this._baseMapping = value;
				if (!base.IsAnonymousType && this._baseMapping != null)
				{
					this._nextDerivedMapping = this._baseMapping._derivedMappings;
					this._baseMapping._derivedMappings = this;
				}
				if (value._isSequence && !this._isSequence)
				{
					this._isSequence = true;
					if (this._baseMapping.IsSequence)
					{
						for (StructMapping structMapping = this._derivedMappings; structMapping != null; structMapping = structMapping.NextDerivedMapping)
						{
							structMapping.SetSequence();
						}
					}
				}
			}
		}

		// Token: 0x17000EF1 RID: 3825
		// (get) Token: 0x06003C33 RID: 15411 RVA: 0x00197816 File Offset: 0x00196416
		internal StructMapping DerivedMappings
		{
			get
			{
				return this._derivedMappings;
			}
		}

		// Token: 0x17000EF2 RID: 3826
		// (get) Token: 0x06003C34 RID: 15412 RVA: 0x0019781E File Offset: 0x0019641E
		internal bool IsFullyInitialized
		{
			get
			{
				return this._baseMapping != null && this.Members != null;
			}
		}

		// Token: 0x17000EF3 RID: 3827
		// (get) Token: 0x06003C35 RID: 15413 RVA: 0x00197833 File Offset: 0x00196433
		internal NameTable LocalElements
		{
			get
			{
				if (this._elements == null)
				{
					this._elements = new NameTable();
				}
				return this._elements;
			}
		}

		// Token: 0x17000EF4 RID: 3828
		// (get) Token: 0x06003C36 RID: 15414 RVA: 0x0019784E File Offset: 0x0019644E
		internal NameTable LocalAttributes
		{
			get
			{
				if (this._attributes == null)
				{
					this._attributes = new NameTable();
				}
				return this._attributes;
			}
		}

		// Token: 0x17000EF5 RID: 3829
		object INameScope.this[string name, string ns]
		{
			get
			{
				object obj = this.LocalElements[name, ns];
				if (obj != null)
				{
					return obj;
				}
				if (this._baseMapping != null)
				{
					return ((INameScope)this._baseMapping)[name, ns];
				}
				return null;
			}
			set
			{
				this.LocalElements[name, ns] = value;
			}
		}

		// Token: 0x17000EF6 RID: 3830
		// (get) Token: 0x06003C39 RID: 15417 RVA: 0x001978B3 File Offset: 0x001964B3
		internal StructMapping NextDerivedMapping
		{
			get
			{
				return this._nextDerivedMapping;
			}
		}

		// Token: 0x17000EF7 RID: 3831
		// (get) Token: 0x06003C3A RID: 15418 RVA: 0x001978BB File Offset: 0x001964BB
		internal bool HasSimpleContent
		{
			get
			{
				return this._hasSimpleContent;
			}
		}

		// Token: 0x17000EF8 RID: 3832
		// (get) Token: 0x06003C3B RID: 15419 RVA: 0x001978C4 File Offset: 0x001964C4
		internal bool HasXmlnsMember
		{
			get
			{
				for (StructMapping structMapping = this; structMapping != null; structMapping = structMapping.BaseMapping)
				{
					if (structMapping.XmlnsMember != null)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x17000EF9 RID: 3833
		// (get) Token: 0x06003C3C RID: 15420 RVA: 0x001978EA File Offset: 0x001964EA
		// (set) Token: 0x06003C3D RID: 15421 RVA: 0x001978F2 File Offset: 0x001964F2
		internal MemberMapping[] Members
		{
			get
			{
				return this._members;
			}
			set
			{
				this._members = value;
			}
		}

		// Token: 0x17000EFA RID: 3834
		// (get) Token: 0x06003C3E RID: 15422 RVA: 0x001978FB File Offset: 0x001964FB
		// (set) Token: 0x06003C3F RID: 15423 RVA: 0x00197903 File Offset: 0x00196503
		internal MemberMapping XmlnsMember
		{
			get
			{
				return this._xmlnsMember;
			}
			set
			{
				this._xmlnsMember = value;
			}
		}

		// Token: 0x17000EFB RID: 3835
		// (get) Token: 0x06003C40 RID: 15424 RVA: 0x0019790C File Offset: 0x0019650C
		// (set) Token: 0x06003C41 RID: 15425 RVA: 0x00197914 File Offset: 0x00196514
		internal bool IsOpenModel
		{
			get
			{
				return this._openModel;
			}
			set
			{
				this._openModel = value;
			}
		}

		// Token: 0x17000EFC RID: 3836
		// (get) Token: 0x06003C42 RID: 15426 RVA: 0x0019791D File Offset: 0x0019651D
		// (set) Token: 0x06003C43 RID: 15427 RVA: 0x00197938 File Offset: 0x00196538
		internal CodeIdentifiers Scope
		{
			get
			{
				if (this._scope == null)
				{
					this._scope = new CodeIdentifiers();
				}
				return this._scope;
			}
			set
			{
				this._scope = value;
			}
		}

		// Token: 0x06003C44 RID: 15428 RVA: 0x00197944 File Offset: 0x00196544
		internal MemberMapping FindDeclaringMapping(MemberMapping member, out StructMapping declaringMapping, string parent)
		{
			declaringMapping = null;
			if (this.BaseMapping != null)
			{
				MemberMapping memberMapping = this.BaseMapping.FindDeclaringMapping(member, out declaringMapping, parent);
				if (memberMapping != null)
				{
					return memberMapping;
				}
			}
			if (this._members == null)
			{
				return null;
			}
			int i = 0;
			while (i < this._members.Length)
			{
				if (this._members[i].Name == member.Name)
				{
					if (this._members[i].TypeDesc != member.TypeDesc)
					{
						throw new InvalidOperationException(SR.Format(SR.XmlHiddenMember, new object[]
						{
							parent,
							member.Name,
							member.TypeDesc.FullName,
							base.TypeName,
							this._members[i].Name,
							this._members[i].TypeDesc.FullName
						}));
					}
					if (!this._members[i].Match(member))
					{
						throw new InvalidOperationException(SR.Format(SR.XmlInvalidXmlOverride, new object[]
						{
							parent,
							member.Name,
							base.TypeName,
							this._members[i].Name
						}));
					}
					declaringMapping = this;
					return this._members[i];
				}
				else
				{
					i++;
				}
			}
			return null;
		}

		// Token: 0x06003C45 RID: 15429 RVA: 0x00197A80 File Offset: 0x00196680
		internal bool Declares(MemberMapping member, string parent)
		{
			StructMapping structMapping;
			return this.FindDeclaringMapping(member, out structMapping, parent) != null;
		}

		// Token: 0x06003C46 RID: 15430 RVA: 0x00197A9C File Offset: 0x0019669C
		internal void SetContentModel(TextAccessor text, bool hasElements)
		{
			if (this.BaseMapping == null || this.BaseMapping.TypeDesc.IsRoot)
			{
				this._hasSimpleContent = (!hasElements && text != null && !text.Mapping.IsList);
			}
			else if (this.BaseMapping.HasSimpleContent)
			{
				if (text != null || hasElements)
				{
					throw new InvalidOperationException(SR.Format(SR.XmlIllegalSimpleContentExtension, base.TypeDesc.FullName, this.BaseMapping.TypeDesc.FullName));
				}
				this._hasSimpleContent = true;
			}
			else
			{
				this._hasSimpleContent = false;
			}
			if (!this._hasSimpleContent && text != null && !text.Mapping.TypeDesc.CanBeTextValue && (this.BaseMapping == null || this.BaseMapping.TypeDesc.IsRoot || (!text.Mapping.TypeDesc.IsEnum && !text.Mapping.TypeDesc.IsPrimitive)))
			{
				throw new InvalidOperationException(SR.Format(SR.XmlIllegalTypedTextAttribute, base.TypeDesc.FullName, text.Name, text.Mapping.TypeDesc.FullName));
			}
		}

		// Token: 0x06003C47 RID: 15431 RVA: 0x00197BC4 File Offset: 0x001967C4
		internal bool HasExplicitSequence()
		{
			if (this._members != null)
			{
				for (int i = 0; i < this._members.Length; i++)
				{
					if (this._members[i].IsParticle && this._members[i].IsSequence)
					{
						return true;
					}
				}
			}
			return this._baseMapping != null && this._baseMapping.HasExplicitSequence();
		}

		// Token: 0x06003C48 RID: 15432 RVA: 0x00197C24 File Offset: 0x00196824
		internal void SetSequence()
		{
			if (base.TypeDesc.IsRoot)
			{
				return;
			}
			StructMapping structMapping = this;
			while (structMapping.BaseMapping != null && !structMapping.BaseMapping.IsSequence && !structMapping.BaseMapping.TypeDesc.IsRoot)
			{
				structMapping = structMapping.BaseMapping;
			}
			structMapping.IsSequence = true;
			for (StructMapping structMapping2 = structMapping.DerivedMappings; structMapping2 != null; structMapping2 = structMapping2.NextDerivedMapping)
			{
				structMapping2.SetSequence();
			}
		}

		// Token: 0x17000EFD RID: 3837
		// (get) Token: 0x06003C49 RID: 15433 RVA: 0x00197C91 File Offset: 0x00196891
		// (set) Token: 0x06003C4A RID: 15434 RVA: 0x00197CAB File Offset: 0x001968AB
		internal bool IsSequence
		{
			get
			{
				return this._isSequence && !base.TypeDesc.IsRoot;
			}
			set
			{
				this._isSequence = value;
			}
		}

		// Token: 0x04002122 RID: 8482
		private MemberMapping[] _members;

		// Token: 0x04002123 RID: 8483
		private StructMapping _baseMapping;

		// Token: 0x04002124 RID: 8484
		private StructMapping _derivedMappings;

		// Token: 0x04002125 RID: 8485
		private StructMapping _nextDerivedMapping;

		// Token: 0x04002126 RID: 8486
		private MemberMapping _xmlnsMember;

		// Token: 0x04002127 RID: 8487
		private bool _hasSimpleContent;

		// Token: 0x04002128 RID: 8488
		private bool _openModel;

		// Token: 0x04002129 RID: 8489
		private bool _isSequence;

		// Token: 0x0400212A RID: 8490
		private NameTable _elements;

		// Token: 0x0400212B RID: 8491
		private NameTable _attributes;

		// Token: 0x0400212C RID: 8492
		private CodeIdentifiers _scope;
	}
}
