using System;
using System.Collections;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace System.Windows.Markup
{
	// Token: 0x02000086 RID: 134
	[TypeForwardedFrom("PresentationFramework, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35")]
	[ContentProperty("Items")]
	[MarkupExtensionReturnType(typeof(Array))]
	public class ArrayExtension : MarkupExtension
	{
		// Token: 0x060006BF RID: 1727 RVA: 0x0003211F File Offset: 0x00030F1F
		public ArrayExtension()
		{
		}

		// Token: 0x060006C0 RID: 1728 RVA: 0x00032132 File Offset: 0x00030F32
		public ArrayExtension(Type arrayType)
		{
			if (arrayType == null)
			{
				throw new ArgumentNullException("arrayType");
			}
			this._arrayType = arrayType;
		}

		// Token: 0x060006C1 RID: 1729 RVA: 0x0003215B File Offset: 0x00030F5B
		public ArrayExtension(Array elements)
		{
			if (elements == null)
			{
				throw new ArgumentNullException("elements");
			}
			this._arrayList.AddRange(elements);
			this._arrayType = elements.GetType().GetElementType();
		}

		// Token: 0x060006C2 RID: 1730 RVA: 0x00032199 File Offset: 0x00030F99
		public void AddChild(object value)
		{
			this._arrayList.Add(value);
		}

		// Token: 0x060006C3 RID: 1731 RVA: 0x000321A8 File Offset: 0x00030FA8
		public void AddText(string text)
		{
			this.AddChild(text);
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x060006C4 RID: 1732 RVA: 0x000321B1 File Offset: 0x00030FB1
		// (set) Token: 0x060006C5 RID: 1733 RVA: 0x000321B9 File Offset: 0x00030FB9
		[ConstructorArgument("type")]
		public Type Type
		{
			get
			{
				return this._arrayType;
			}
			set
			{
				this._arrayType = value;
			}
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x060006C6 RID: 1734 RVA: 0x000321C2 File Offset: 0x00030FC2
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public IList Items
		{
			get
			{
				return this._arrayList;
			}
		}

		// Token: 0x060006C7 RID: 1735 RVA: 0x000321CC File Offset: 0x00030FCC
		public override object ProvideValue(IServiceProvider serviceProvider)
		{
			if (this._arrayType == null)
			{
				throw new InvalidOperationException(SR.Get("MarkupExtensionArrayType"));
			}
			object result = null;
			try
			{
				result = this._arrayList.ToArray(this._arrayType);
			}
			catch (InvalidCastException)
			{
				throw new InvalidOperationException(SR.Get("MarkupExtensionArrayBadType", new object[]
				{
					this._arrayType.Name
				}));
			}
			return result;
		}

		// Token: 0x04000392 RID: 914
		private ArrayList _arrayList = new ArrayList();

		// Token: 0x04000393 RID: 915
		private Type _arrayType;
	}
}
