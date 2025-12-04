using System;

namespace System.Xaml
{
	// Token: 0x0200004E RID: 78
	public abstract class XamlWriter : IDisposable
	{
		// Token: 0x060003C3 RID: 963
		public abstract void WriteGetObject();

		// Token: 0x060003C4 RID: 964
		public abstract void WriteStartObject(XamlType type);

		// Token: 0x060003C5 RID: 965
		public abstract void WriteEndObject();

		// Token: 0x060003C6 RID: 966
		public abstract void WriteStartMember(XamlMember xamlMember);

		// Token: 0x060003C7 RID: 967
		public abstract void WriteEndMember();

		// Token: 0x060003C8 RID: 968
		public abstract void WriteValue(object value);

		// Token: 0x060003C9 RID: 969
		public abstract void WriteNamespace(NamespaceDeclaration namespaceDeclaration);

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x060003CA RID: 970
		public abstract XamlSchemaContext SchemaContext { get; }

		// Token: 0x060003CB RID: 971 RVA: 0x000273C0 File Offset: 0x000261C0
		public void WriteNode(XamlReader reader)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			switch (reader.NodeType)
			{
			case XamlNodeType.None:
				return;
			case XamlNodeType.StartObject:
				this.WriteStartObject(reader.Type);
				return;
			case XamlNodeType.GetObject:
				this.WriteGetObject();
				return;
			case XamlNodeType.EndObject:
				this.WriteEndObject();
				return;
			case XamlNodeType.StartMember:
				this.WriteStartMember(reader.Member);
				return;
			case XamlNodeType.EndMember:
				this.WriteEndMember();
				return;
			case XamlNodeType.Value:
				this.WriteValue(reader.Value);
				return;
			case XamlNodeType.NamespaceDeclaration:
				this.WriteNamespace(reader.Namespace);
				return;
			default:
				throw new NotImplementedException(SR.Get("MissingCaseXamlNodes"));
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x060003CC RID: 972 RVA: 0x00027463 File Offset: 0x00026263
		// (set) Token: 0x060003CD RID: 973 RVA: 0x0002746B File Offset: 0x0002626B
		private protected bool IsDisposed { protected get; private set; }

		// Token: 0x060003CE RID: 974 RVA: 0x00027474 File Offset: 0x00026274
		void IDisposable.Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060003CF RID: 975 RVA: 0x00027483 File Offset: 0x00026283
		protected virtual void Dispose(bool disposing)
		{
			this.IsDisposed = true;
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x0002357A File Offset: 0x0002237A
		public void Close()
		{
			((IDisposable)this).Dispose();
		}
	}
}
