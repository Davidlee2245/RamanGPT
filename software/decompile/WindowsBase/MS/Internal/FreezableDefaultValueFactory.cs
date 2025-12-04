using System;
using System.Windows;
using MS.Internal.WindowsBase;

namespace MS.Internal
{
	// Token: 0x02000046 RID: 70
	[FriendAccessAllowed]
	internal class FreezableDefaultValueFactory : DefaultValueFactory
	{
		// Token: 0x0600038B RID: 907 RVA: 0x00030A90 File Offset: 0x0002F090
		internal FreezableDefaultValueFactory(Freezable defaultValue)
		{
			this._defaultValuePrototype = defaultValue.GetAsFrozen();
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600038C RID: 908 RVA: 0x00030AA4 File Offset: 0x0002F0A4
		internal override object DefaultValue
		{
			get
			{
				return this._defaultValuePrototype;
			}
		}

		// Token: 0x0600038D RID: 909 RVA: 0x00030AAC File Offset: 0x0002F0AC
		internal override object CreateDefaultValue(DependencyObject owner, DependencyProperty property)
		{
			Freezable freezable = this._defaultValuePrototype;
			Freezable freezable2 = owner as Freezable;
			if (freezable2 != null && freezable2.IsFrozen)
			{
				return freezable;
			}
			freezable = this._defaultValuePrototype.Clone();
			FreezableDefaultValueFactory.FreezableDefaultPromoter freezableDefaultPromoter = new FreezableDefaultValueFactory.FreezableDefaultPromoter(owner, property);
			freezableDefaultPromoter.SetFreezableDefaultValue(freezable);
			freezable.Changed += freezableDefaultPromoter.OnDefaultValueChanged;
			return freezable;
		}

		// Token: 0x04000889 RID: 2185
		private readonly Freezable _defaultValuePrototype;

		// Token: 0x020002D1 RID: 721
		private class FreezableDefaultPromoter
		{
			// Token: 0x06001537 RID: 5431 RVA: 0x0005FD4C File Offset: 0x0005E34C
			internal FreezableDefaultPromoter(DependencyObject owner, DependencyProperty property)
			{
				this._owner = owner;
				this._property = property;
			}

			// Token: 0x06001538 RID: 5432 RVA: 0x0005FD64 File Offset: 0x0005E364
			internal void OnDefaultValueChanged(object sender, EventArgs e)
			{
				this._property.GetMetadata(this._owner.DependencyObjectType).ClearCachedDefaultValue(this._owner, this._property);
				if (!this._mutableDefaultValue.IsFrozen)
				{
					this._mutableDefaultValue.Changed -= this.OnDefaultValueChanged;
				}
				if (this._owner.ReadLocalValue(this._property) == DependencyProperty.UnsetValue)
				{
					this._owner.SetMutableDefaultValue(this._property, this._mutableDefaultValue);
				}
			}

			// Token: 0x06001539 RID: 5433 RVA: 0x0005FDEB File Offset: 0x0005E3EB
			internal void SetFreezableDefaultValue(Freezable mutableDefaultValue)
			{
				this._mutableDefaultValue = mutableDefaultValue;
			}

			// Token: 0x04001959 RID: 6489
			private readonly DependencyObject _owner;

			// Token: 0x0400195A RID: 6490
			private readonly DependencyProperty _property;

			// Token: 0x0400195B RID: 6491
			private Freezable _mutableDefaultValue;
		}
	}
}
