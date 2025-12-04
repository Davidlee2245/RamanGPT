using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using MS.Internal.WindowsBase;

namespace System.Windows.Markup.Primitives
{
	// Token: 0x020001B9 RID: 441
	public abstract class MarkupProperty
	{
		// Token: 0x06001128 RID: 4392 RVA: 0x00022FCE File Offset: 0x000215CE
		[FriendAccessAllowed]
		internal MarkupProperty()
		{
		}

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x06001129 RID: 4393
		public abstract string Name { get; }

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x0600112A RID: 4394
		public abstract Type PropertyType { get; }

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x0600112B RID: 4395 RVA: 0x0005E188 File Offset: 0x0005C788
		internal bool IsCollectionProperty
		{
			get
			{
				Type propertyType = this.PropertyType;
				return typeof(IList).IsAssignableFrom(propertyType) || typeof(IDictionary).IsAssignableFrom(propertyType) || propertyType.IsArray;
			}
		}

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x0600112C RID: 4396 RVA: 0x0004C95B File Offset: 0x0004AF5B
		public virtual PropertyDescriptor PropertyDescriptor
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x0600112D RID: 4397 RVA: 0x0004C95B File Offset: 0x0004AF5B
		public virtual DependencyProperty DependencyProperty
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x0600112E RID: 4398 RVA: 0x000312DA File Offset: 0x0002F8DA
		public virtual bool IsAttached
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x0600112F RID: 4399 RVA: 0x000312DA File Offset: 0x0002F8DA
		public virtual bool IsConstructorArgument
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x06001130 RID: 4400 RVA: 0x000312DA File Offset: 0x0002F8DA
		public virtual bool IsValueAsString
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x06001131 RID: 4401 RVA: 0x000312DA File Offset: 0x0002F8DA
		public virtual bool IsContent
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x06001132 RID: 4402 RVA: 0x000312DA File Offset: 0x0002F8DA
		public virtual bool IsKey
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x06001133 RID: 4403 RVA: 0x000312DA File Offset: 0x0002F8DA
		public virtual bool IsComposite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x06001134 RID: 4404
		public abstract object Value { get; }

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x06001135 RID: 4405
		public abstract string StringValue { get; }

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x06001136 RID: 4406
		public abstract IEnumerable<Type> TypeReferences { get; }

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x06001137 RID: 4407
		public abstract IEnumerable<MarkupObject> Items { get; }

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x06001138 RID: 4408
		public abstract AttributeCollection Attributes { get; }

		// Token: 0x06001139 RID: 4409 RVA: 0x0002771B File Offset: 0x00025D1B
		internal virtual void VerifyOnlySerializableTypes()
		{
		}
	}
}
