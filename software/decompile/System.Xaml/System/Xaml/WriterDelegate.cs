using System;

namespace System.Xaml
{
	// Token: 0x0200002F RID: 47
	internal class WriterDelegate : XamlWriter, IXamlLineInfoConsumer
	{
		// Token: 0x06000181 RID: 385 RVA: 0x0001F536 File Offset: 0x0001E336
		public WriterDelegate(XamlNodeAddDelegate add, XamlLineInfoAddDelegate addlineInfoDelegate, XamlSchemaContext xamlSchemaContext)
		{
			this._addDelegate = add;
			this._addLineInfoDelegate = addlineInfoDelegate;
			this._schemaContext = xamlSchemaContext;
		}

		// Token: 0x06000182 RID: 386 RVA: 0x0001F553 File Offset: 0x0001E353
		public override void WriteGetObject()
		{
			this.ThrowIsDisposed();
			this._addDelegate(XamlNodeType.GetObject, null);
		}

		// Token: 0x06000183 RID: 387 RVA: 0x0001F568 File Offset: 0x0001E368
		public override void WriteStartObject(XamlType xamlType)
		{
			this.ThrowIsDisposed();
			this._addDelegate(XamlNodeType.StartObject, xamlType);
		}

		// Token: 0x06000184 RID: 388 RVA: 0x0001F57D File Offset: 0x0001E37D
		public override void WriteEndObject()
		{
			this.ThrowIsDisposed();
			this._addDelegate(XamlNodeType.EndObject, null);
		}

		// Token: 0x06000185 RID: 389 RVA: 0x0001F592 File Offset: 0x0001E392
		public override void WriteStartMember(XamlMember member)
		{
			this.ThrowIsDisposed();
			this._addDelegate(XamlNodeType.StartMember, member);
		}

		// Token: 0x06000186 RID: 390 RVA: 0x0001F5A7 File Offset: 0x0001E3A7
		public override void WriteEndMember()
		{
			this.ThrowIsDisposed();
			this._addDelegate(XamlNodeType.EndMember, null);
		}

		// Token: 0x06000187 RID: 391 RVA: 0x0001F5BC File Offset: 0x0001E3BC
		public override void WriteValue(object value)
		{
			this.ThrowIsDisposed();
			this._addDelegate(XamlNodeType.Value, value);
		}

		// Token: 0x06000188 RID: 392 RVA: 0x0001F5D1 File Offset: 0x0001E3D1
		public override void WriteNamespace(NamespaceDeclaration namespaceDeclaration)
		{
			this.ThrowIsDisposed();
			this._addDelegate(XamlNodeType.NamespaceDeclaration, namespaceDeclaration);
		}

		// Token: 0x06000189 RID: 393 RVA: 0x0001F5E8 File Offset: 0x0001E3E8
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing && !base.IsDisposed)
				{
					this._addDelegate(XamlNodeType.None, XamlNode.InternalNodeType.EndOfStream);
					this._addDelegate = new XamlNodeAddDelegate(this.ThrowBecauseWriterIsClosed);
					this._addLineInfoDelegate = ((this._addLineInfoDelegate != null) ? new XamlLineInfoAddDelegate(this.ThrowBecauseWriterIsClosed2) : null);
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x0600018A RID: 394 RVA: 0x0001F65C File Offset: 0x0001E45C
		public override XamlSchemaContext SchemaContext
		{
			get
			{
				return this._schemaContext;
			}
		}

		// Token: 0x0600018B RID: 395 RVA: 0x0001F664 File Offset: 0x0001E464
		public void SetLineInfo(int lineNumber, int linePosition)
		{
			this.ThrowIsDisposed();
			this._addLineInfoDelegate(lineNumber, linePosition);
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x0600018C RID: 396 RVA: 0x0001F679 File Offset: 0x0001E479
		public bool ShouldProvideLineInfo
		{
			get
			{
				this.ThrowIsDisposed();
				return this._addLineInfoDelegate != null;
			}
		}

		// Token: 0x0600018D RID: 397 RVA: 0x0001F68A File Offset: 0x0001E48A
		private void ThrowBecauseWriterIsClosed(XamlNodeType nodeType, object data)
		{
			throw new XamlException(SR.Get("WriterIsClosed"));
		}

		// Token: 0x0600018E RID: 398 RVA: 0x0001F68A File Offset: 0x0001E48A
		private void ThrowBecauseWriterIsClosed2(int lineNumber, int linePosition)
		{
			throw new XamlException(SR.Get("WriterIsClosed"));
		}

		// Token: 0x0600018F RID: 399 RVA: 0x0001F69B File Offset: 0x0001E49B
		private void ThrowIsDisposed()
		{
			if (base.IsDisposed)
			{
				throw new ObjectDisposedException("XamlWriter");
			}
		}

		// Token: 0x040001BB RID: 443
		private XamlNodeAddDelegate _addDelegate;

		// Token: 0x040001BC RID: 444
		private XamlLineInfoAddDelegate _addLineInfoDelegate;

		// Token: 0x040001BD RID: 445
		private XamlSchemaContext _schemaContext;
	}
}
