using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Windows;
using MS.Internal.WindowsBase;

namespace MS.Internal
{
	// Token: 0x0200004E RID: 78
	[FriendAccessAllowed]
	internal class ObservableCollectionDefaultValueFactory<T> : DefaultValueFactory
	{
		// Token: 0x060003D4 RID: 980 RVA: 0x000314CE File Offset: 0x0002FACE
		internal ObservableCollectionDefaultValueFactory()
		{
			this._default = new ObservableCollection<T>();
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060003D5 RID: 981 RVA: 0x000314E1 File Offset: 0x0002FAE1
		internal override object DefaultValue
		{
			get
			{
				return this._default;
			}
		}

		// Token: 0x060003D6 RID: 982 RVA: 0x000314EC File Offset: 0x0002FAEC
		internal override object CreateDefaultValue(DependencyObject owner, DependencyProperty property)
		{
			ObservableCollection<T> observableCollection = new ObservableCollection<T>();
			new ObservableCollectionDefaultValueFactory<T>.ObservableCollectionDefaultPromoter(owner, property, observableCollection);
			return observableCollection;
		}

		// Token: 0x0400089B RID: 2203
		private ObservableCollection<T> _default;

		// Token: 0x020002D5 RID: 725
		private class ObservableCollectionDefaultPromoter
		{
			// Token: 0x06001546 RID: 5446 RVA: 0x0005FE45 File Offset: 0x0005E445
			internal ObservableCollectionDefaultPromoter(DependencyObject owner, DependencyProperty property, ObservableCollection<T> collection)
			{
				this._owner = owner;
				this._property = property;
				this._collection = collection;
				this._collection.CollectionChanged += this.OnDefaultValueChanged;
			}

			// Token: 0x06001547 RID: 5447 RVA: 0x0005FE7C File Offset: 0x0005E47C
			internal void OnDefaultValueChanged(object sender, NotifyCollectionChangedEventArgs e)
			{
				this._property.GetMetadata(this._owner.DependencyObjectType).ClearCachedDefaultValue(this._owner, this._property);
				if (this._owner.ReadLocalValue(this._property) == DependencyProperty.UnsetValue)
				{
					if (this._property.ReadOnly)
					{
						this._owner.SetValue(this._property.DependencyPropertyKey, this._collection);
					}
					else
					{
						this._owner.SetValue(this._property, this._collection);
					}
				}
				this._collection.CollectionChanged -= this.OnDefaultValueChanged;
			}

			// Token: 0x0400195F RID: 6495
			private readonly DependencyObject _owner;

			// Token: 0x04001960 RID: 6496
			private readonly DependencyProperty _property;

			// Token: 0x04001961 RID: 6497
			private readonly ObservableCollection<T> _collection;
		}
	}
}
