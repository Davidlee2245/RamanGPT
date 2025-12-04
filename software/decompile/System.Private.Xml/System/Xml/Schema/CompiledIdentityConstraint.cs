using System;

namespace System.Xml.Schema
{
	// Token: 0x020002B8 RID: 696
	internal class CompiledIdentityConstraint
	{
		// Token: 0x170008F8 RID: 2296
		// (get) Token: 0x06001D5B RID: 7515 RVA: 0x0010347D File Offset: 0x0010207D
		public CompiledIdentityConstraint.ConstraintRole Role
		{
			get
			{
				return this._role;
			}
		}

		// Token: 0x170008F9 RID: 2297
		// (get) Token: 0x06001D5C RID: 7516 RVA: 0x00103485 File Offset: 0x00102085
		public Asttree Selector
		{
			get
			{
				return this._selector;
			}
		}

		// Token: 0x170008FA RID: 2298
		// (get) Token: 0x06001D5D RID: 7517 RVA: 0x0010348D File Offset: 0x0010208D
		public Asttree[] Fields
		{
			get
			{
				return this._fields;
			}
		}

		// Token: 0x06001D5E RID: 7518 RVA: 0x00103495 File Offset: 0x00102095
		private CompiledIdentityConstraint()
		{
		}

		// Token: 0x06001D5F RID: 7519 RVA: 0x001034B4 File Offset: 0x001020B4
		public CompiledIdentityConstraint(XmlSchemaIdentityConstraint constraint, XmlNamespaceManager nsmgr)
		{
			this.name = constraint.QualifiedName;
			try
			{
				this._selector = new Asttree(constraint.Selector.XPath, false, nsmgr);
			}
			catch (XmlSchemaException ex)
			{
				ex.SetSource(constraint.Selector);
				throw;
			}
			XmlSchemaObjectCollection fields = constraint.Fields;
			this._fields = new Asttree[fields.Count];
			for (int i = 0; i < fields.Count; i++)
			{
				try
				{
					this._fields[i] = new Asttree(((XmlSchemaXPath)fields[i]).XPath, true, nsmgr);
				}
				catch (XmlSchemaException ex2)
				{
					ex2.SetSource(constraint.Fields[i]);
					throw;
				}
			}
			if (constraint is XmlSchemaUnique)
			{
				this._role = CompiledIdentityConstraint.ConstraintRole.Unique;
				return;
			}
			if (constraint is XmlSchemaKey)
			{
				this._role = CompiledIdentityConstraint.ConstraintRole.Key;
				return;
			}
			this._role = CompiledIdentityConstraint.ConstraintRole.Keyref;
			this.refer = ((XmlSchemaKeyref)constraint).Refer;
		}

		// Token: 0x04000FB9 RID: 4025
		internal XmlQualifiedName name = XmlQualifiedName.Empty;

		// Token: 0x04000FBA RID: 4026
		private readonly CompiledIdentityConstraint.ConstraintRole _role;

		// Token: 0x04000FBB RID: 4027
		private readonly Asttree _selector;

		// Token: 0x04000FBC RID: 4028
		private readonly Asttree[] _fields;

		// Token: 0x04000FBD RID: 4029
		internal XmlQualifiedName refer = XmlQualifiedName.Empty;

		// Token: 0x04000FBE RID: 4030
		public static readonly CompiledIdentityConstraint Empty = new CompiledIdentityConstraint();

		// Token: 0x020002B9 RID: 697
		public enum ConstraintRole
		{
			// Token: 0x04000FC0 RID: 4032
			Unique,
			// Token: 0x04000FC1 RID: 4033
			Key,
			// Token: 0x04000FC2 RID: 4034
			Keyref
		}
	}
}
