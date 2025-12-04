using System;

namespace System.Xaml
{
	// Token: 0x02000049 RID: 73
	public abstract class XamlReader : IDisposable
	{
		// Token: 0x060002EA RID: 746
		public abstract bool Read();

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x060002EB RID: 747
		public abstract XamlNodeType NodeType { get; }

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x060002EC RID: 748
		public abstract bool IsEof { get; }

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060002ED RID: 749
		public abstract NamespaceDeclaration Namespace { get; }

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x060002EE RID: 750
		public abstract XamlType Type { get; }

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x060002EF RID: 751
		public abstract object Value { get; }

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x060002F0 RID: 752
		public abstract XamlMember Member { get; }

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x060002F1 RID: 753
		public abstract XamlSchemaContext SchemaContext { get; }

		// Token: 0x060002F2 RID: 754 RVA: 0x000234FC File Offset: 0x000222FC
		public virtual void Skip()
		{
			switch (this.NodeType)
			{
			case XamlNodeType.StartObject:
				this.SkipFromTo(XamlNodeType.StartObject, XamlNodeType.EndObject);
				break;
			case XamlNodeType.StartMember:
				this.SkipFromTo(XamlNodeType.StartMember, XamlNodeType.EndMember);
				break;
			}
			this.Read();
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x00023551 File Offset: 0x00022351
		void IDisposable.Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060002F4 RID: 756 RVA: 0x00023560 File Offset: 0x00022360
		// (set) Token: 0x060002F5 RID: 757 RVA: 0x00023568 File Offset: 0x00022368
		private protected bool IsDisposed { protected get; private set; }

		// Token: 0x060002F6 RID: 758 RVA: 0x00023571 File Offset: 0x00022371
		protected virtual void Dispose(bool disposing)
		{
			this.IsDisposed = true;
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x0002357A File Offset: 0x0002237A
		public void Close()
		{
			((IDisposable)this).Dispose();
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x00023582 File Offset: 0x00022382
		public virtual XamlReader ReadSubtree()
		{
			return new XamlSubreader(this);
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x0002358C File Offset: 0x0002238C
		private void SkipFromTo(XamlNodeType startNodeType, XamlNodeType endNodeType)
		{
			int i = 1;
			while (i > 0)
			{
				this.Read();
				XamlNodeType nodeType = this.NodeType;
				if (nodeType == startNodeType)
				{
					i++;
				}
				else if (nodeType == endNodeType)
				{
					i--;
				}
			}
		}
	}
}
