using System;
using System.Windows;

namespace MS.Internal.ComponentModel
{
	// Token: 0x020000AD RID: 173
	internal class PropertyChangeTracker : Expression
	{
		// Token: 0x060005AE RID: 1454 RVA: 0x00037D23 File Offset: 0x00036323
		internal PropertyChangeTracker(DependencyObject obj, DependencyProperty property) : base(ExpressionMode.SupportsUnboundSources)
		{
			this._object = obj;
			this._property = property;
			base.ChangeSources(this._object, this._property, new DependencySource[]
			{
				new DependencySource(obj, property)
			});
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x00037D5C File Offset: 0x0003635C
		internal override void OnPropertyInvalidation(DependencyObject d, DependencyPropertyChangedEventArgs args)
		{
			DependencyProperty property = args.Property;
			if (this._object == d && this._property == property && this.Changed != null)
			{
				this.Changed(this._object, EventArgs.Empty);
			}
		}

		// Token: 0x060005B0 RID: 1456 RVA: 0x00037DA1 File Offset: 0x000363A1
		internal void Close()
		{
			this._object = null;
			this._property = null;
			base.ChangeSources(null, null, null);
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x060005B1 RID: 1457 RVA: 0x00037DBA File Offset: 0x000363BA
		internal bool CanClose
		{
			get
			{
				return this.Changed == null;
			}
		}

		// Token: 0x04000C0D RID: 3085
		internal EventHandler Changed;

		// Token: 0x04000C0E RID: 3086
		private DependencyObject _object;

		// Token: 0x04000C0F RID: 3087
		private DependencyProperty _property;
	}
}
