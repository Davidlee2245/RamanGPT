using System;
using dnSpy.Contracts.Settings.Groups;

namespace dnSpy.Text.Groups
{
	// Token: 0x0200009E RID: 158
	internal sealed class TextViewGroupOption
	{
		// Token: 0x170001BC RID: 444
		// (get) Token: 0x060005FF RID: 1535 RVA: 0x0001B041 File Offset: 0x00019241
		public string OptionId { get; }

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x06000600 RID: 1536 RVA: 0x0001B049 File Offset: 0x00019249
		public object DefaultValue
		{
			get
			{
				return this.Definition.DefaultValue;
			}
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x06000601 RID: 1537 RVA: 0x0001B056 File Offset: 0x00019256
		// (set) Token: 0x06000602 RID: 1538 RVA: 0x0001B05E File Offset: 0x0001925E
		public object Value
		{
			get
			{
				return this.theValue;
			}
			set
			{
				if (!object.Equals(this.theValue, value))
				{
					this.theValue = value;
					this.owner.OptionChanged(this);
				}
			}
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000603 RID: 1539 RVA: 0x0001B081 File Offset: 0x00019281
		public ContentTypeOptionDefinition Definition { get; }

		// Token: 0x06000604 RID: 1540 RVA: 0x0001B08C File Offset: 0x0001928C
		public TextViewGroupOption(TextViewOptionsGroup owner, ContentTypeOptionDefinition definition)
		{
			if (owner == null)
			{
				throw new ArgumentNullException("owner");
			}
			this.owner = owner;
			if (definition == null)
			{
				throw new ArgumentNullException("definition");
			}
			this.Definition = definition;
			this.theValue = this.Definition.DefaultValue;
			string name = this.Definition.Name;
			if (name == null)
			{
				throw new ArgumentException();
			}
			this.OptionId = name;
		}

		// Token: 0x040001C5 RID: 453
		private object theValue;

		// Token: 0x040001C7 RID: 455
		private readonly TextViewOptionsGroup owner;
	}
}
