using System;
using System.Collections.Generic;
using System.ComponentModel;
using MS.Internal.WindowsBase;

namespace System.Windows.Markup.Primitives
{
	// Token: 0x020001B8 RID: 440
	public abstract class MarkupObject
	{
		// Token: 0x06001121 RID: 4385 RVA: 0x00022FCE File Offset: 0x000215CE
		[FriendAccessAllowed]
		internal MarkupObject()
		{
		}

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x06001122 RID: 4386
		public abstract Type ObjectType { get; }

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x06001123 RID: 4387
		public abstract object Instance { get; }

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x06001124 RID: 4388 RVA: 0x0005E17E File Offset: 0x0005C77E
		public virtual IEnumerable<MarkupProperty> Properties
		{
			get
			{
				return this.GetProperties(true);
			}
		}

		// Token: 0x06001125 RID: 4389
		internal abstract IEnumerable<MarkupProperty> GetProperties(bool mapToConstructorArgs);

		// Token: 0x06001126 RID: 4390
		public abstract void AssignRootContext(IValueSerializerContext context);

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x06001127 RID: 4391
		public abstract AttributeCollection Attributes { get; }
	}
}
