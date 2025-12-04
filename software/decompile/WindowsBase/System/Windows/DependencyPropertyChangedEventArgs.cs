using System;
using MS.Internal.WindowsBase;

namespace System.Windows
{
	// Token: 0x02000149 RID: 329
	public struct DependencyPropertyChangedEventArgs
	{
		// Token: 0x06000BFD RID: 3069 RVA: 0x0004E258 File Offset: 0x0004C858
		public DependencyPropertyChangedEventArgs(DependencyProperty property, object oldValue, object newValue)
		{
			this._property = property;
			this._metadata = null;
			this._oldEntry = new EffectiveValueEntry(property);
			this._newEntry = this._oldEntry;
			this._oldEntry.Value = oldValue;
			this._newEntry.Value = newValue;
			this._flags = (DependencyPropertyChangedEventArgs.PrivateFlags)0;
			this._operationType = OperationType.Unknown;
			this.IsAValueChange = true;
		}

		// Token: 0x06000BFE RID: 3070 RVA: 0x0004E2B8 File Offset: 0x0004C8B8
		[FriendAccessAllowed]
		internal DependencyPropertyChangedEventArgs(DependencyProperty property, PropertyMetadata metadata, object oldValue, object newValue)
		{
			this._property = property;
			this._metadata = metadata;
			this._oldEntry = new EffectiveValueEntry(property);
			this._newEntry = this._oldEntry;
			this._oldEntry.Value = oldValue;
			this._newEntry.Value = newValue;
			this._flags = (DependencyPropertyChangedEventArgs.PrivateFlags)0;
			this._operationType = OperationType.Unknown;
			this.IsAValueChange = true;
		}

		// Token: 0x06000BFF RID: 3071 RVA: 0x0004E31C File Offset: 0x0004C91C
		internal DependencyPropertyChangedEventArgs(DependencyProperty property, PropertyMetadata metadata, object value)
		{
			this._property = property;
			this._metadata = metadata;
			this._oldEntry = new EffectiveValueEntry(property);
			this._oldEntry.Value = value;
			this._newEntry = this._oldEntry;
			this._flags = (DependencyPropertyChangedEventArgs.PrivateFlags)0;
			this._operationType = OperationType.Unknown;
			this.IsASubPropertyChange = true;
		}

		// Token: 0x06000C00 RID: 3072 RVA: 0x0004E370 File Offset: 0x0004C970
		internal DependencyPropertyChangedEventArgs(DependencyProperty property, PropertyMetadata metadata, bool isAValueChange, EffectiveValueEntry oldEntry, EffectiveValueEntry newEntry, OperationType operationType)
		{
			this._property = property;
			this._metadata = metadata;
			this._oldEntry = oldEntry;
			this._newEntry = newEntry;
			this._flags = (DependencyPropertyChangedEventArgs.PrivateFlags)0;
			this._operationType = operationType;
			this.IsAValueChange = isAValueChange;
			this.IsASubPropertyChange = (operationType == OperationType.ChangeMutableDefaultValue);
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x06000C01 RID: 3073 RVA: 0x0004E3BC File Offset: 0x0004C9BC
		public DependencyProperty Property
		{
			get
			{
				return this._property;
			}
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06000C02 RID: 3074 RVA: 0x0004E3C4 File Offset: 0x0004C9C4
		// (set) Token: 0x06000C03 RID: 3075 RVA: 0x0004E3CD File Offset: 0x0004C9CD
		[FriendAccessAllowed]
		internal bool IsAValueChange
		{
			get
			{
				return this.ReadPrivateFlag(DependencyPropertyChangedEventArgs.PrivateFlags.IsAValueChange);
			}
			set
			{
				this.WritePrivateFlag(DependencyPropertyChangedEventArgs.PrivateFlags.IsAValueChange, value);
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06000C04 RID: 3076 RVA: 0x0004E3D7 File Offset: 0x0004C9D7
		// (set) Token: 0x06000C05 RID: 3077 RVA: 0x0004E3E0 File Offset: 0x0004C9E0
		[FriendAccessAllowed]
		internal bool IsASubPropertyChange
		{
			get
			{
				return this.ReadPrivateFlag(DependencyPropertyChangedEventArgs.PrivateFlags.IsASubPropertyChange);
			}
			set
			{
				this.WritePrivateFlag(DependencyPropertyChangedEventArgs.PrivateFlags.IsASubPropertyChange, value);
			}
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x06000C06 RID: 3078 RVA: 0x0004E3EA File Offset: 0x0004C9EA
		[FriendAccessAllowed]
		internal PropertyMetadata Metadata
		{
			get
			{
				return this._metadata;
			}
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06000C07 RID: 3079 RVA: 0x0004E3F2 File Offset: 0x0004C9F2
		[FriendAccessAllowed]
		internal OperationType OperationType
		{
			get
			{
				return this._operationType;
			}
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06000C08 RID: 3080 RVA: 0x0004E3FC File Offset: 0x0004C9FC
		public object OldValue
		{
			get
			{
				EffectiveValueEntry flattenedEntry = this.OldEntry.GetFlattenedEntry(RequestFlags.FullyResolved);
				if (flattenedEntry.IsDeferredReference)
				{
					flattenedEntry.Value = ((DeferredReference)flattenedEntry.Value).GetValue(flattenedEntry.BaseValueSourceInternal);
				}
				return flattenedEntry.Value;
			}
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06000C09 RID: 3081 RVA: 0x0004E448 File Offset: 0x0004CA48
		[FriendAccessAllowed]
		internal EffectiveValueEntry OldEntry
		{
			get
			{
				return this._oldEntry;
			}
		}

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x06000C0A RID: 3082 RVA: 0x0004E450 File Offset: 0x0004CA50
		[FriendAccessAllowed]
		internal BaseValueSourceInternal OldValueSource
		{
			get
			{
				return this._oldEntry.BaseValueSourceInternal;
			}
		}

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x06000C0B RID: 3083 RVA: 0x0004E45D File Offset: 0x0004CA5D
		[FriendAccessAllowed]
		internal bool IsOldValueModified
		{
			get
			{
				return this._oldEntry.HasModifiers;
			}
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x06000C0C RID: 3084 RVA: 0x0004E46A File Offset: 0x0004CA6A
		[FriendAccessAllowed]
		internal bool IsOldValueDeferred
		{
			get
			{
				return this._oldEntry.IsDeferredReference;
			}
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x06000C0D RID: 3085 RVA: 0x0004E478 File Offset: 0x0004CA78
		public object NewValue
		{
			get
			{
				EffectiveValueEntry flattenedEntry = this.NewEntry.GetFlattenedEntry(RequestFlags.FullyResolved);
				if (flattenedEntry.IsDeferredReference)
				{
					flattenedEntry.Value = ((DeferredReference)flattenedEntry.Value).GetValue(flattenedEntry.BaseValueSourceInternal);
				}
				return flattenedEntry.Value;
			}
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x06000C0E RID: 3086 RVA: 0x0004E4C4 File Offset: 0x0004CAC4
		[FriendAccessAllowed]
		internal EffectiveValueEntry NewEntry
		{
			get
			{
				return this._newEntry;
			}
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06000C0F RID: 3087 RVA: 0x0004E4CC File Offset: 0x0004CACC
		[FriendAccessAllowed]
		internal BaseValueSourceInternal NewValueSource
		{
			get
			{
				return this._newEntry.BaseValueSourceInternal;
			}
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x06000C10 RID: 3088 RVA: 0x0004E4D9 File Offset: 0x0004CAD9
		[FriendAccessAllowed]
		internal bool IsNewValueModified
		{
			get
			{
				return this._newEntry.HasModifiers;
			}
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x06000C11 RID: 3089 RVA: 0x0004E4E6 File Offset: 0x0004CAE6
		[FriendAccessAllowed]
		internal bool IsNewValueDeferred
		{
			get
			{
				return this._newEntry.IsDeferredReference;
			}
		}

		// Token: 0x06000C12 RID: 3090 RVA: 0x0004E4F3 File Offset: 0x0004CAF3
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06000C13 RID: 3091 RVA: 0x0004E505 File Offset: 0x0004CB05
		public override bool Equals(object obj)
		{
			return this.Equals((DependencyPropertyChangedEventArgs)obj);
		}

		// Token: 0x06000C14 RID: 3092 RVA: 0x0004E514 File Offset: 0x0004CB14
		public bool Equals(DependencyPropertyChangedEventArgs args)
		{
			return this._property == args._property && this._metadata == args._metadata && this._oldEntry.Value == args._oldEntry.Value && this._newEntry.Value == args._newEntry.Value && this._flags == args._flags && this._oldEntry.BaseValueSourceInternal == args._oldEntry.BaseValueSourceInternal && this._newEntry.BaseValueSourceInternal == args._newEntry.BaseValueSourceInternal && this._oldEntry.HasModifiers == args._oldEntry.HasModifiers && this._newEntry.HasModifiers == args._newEntry.HasModifiers && this._oldEntry.IsDeferredReference == args._oldEntry.IsDeferredReference && this._newEntry.IsDeferredReference == args._newEntry.IsDeferredReference && this._operationType == args._operationType;
		}

		// Token: 0x06000C15 RID: 3093 RVA: 0x0004E635 File Offset: 0x0004CC35
		public static bool operator ==(DependencyPropertyChangedEventArgs left, DependencyPropertyChangedEventArgs right)
		{
			return left.Equals(right);
		}

		// Token: 0x06000C16 RID: 3094 RVA: 0x0004E63F File Offset: 0x0004CC3F
		public static bool operator !=(DependencyPropertyChangedEventArgs left, DependencyPropertyChangedEventArgs right)
		{
			return !left.Equals(right);
		}

		// Token: 0x06000C17 RID: 3095 RVA: 0x0004E64C File Offset: 0x0004CC4C
		private void WritePrivateFlag(DependencyPropertyChangedEventArgs.PrivateFlags bit, bool value)
		{
			if (value)
			{
				this._flags |= bit;
				return;
			}
			this._flags &= ~bit;
		}

		// Token: 0x06000C18 RID: 3096 RVA: 0x0004E670 File Offset: 0x0004CC70
		private bool ReadPrivateFlag(DependencyPropertyChangedEventArgs.PrivateFlags bit)
		{
			return (this._flags & bit) > (DependencyPropertyChangedEventArgs.PrivateFlags)0;
		}

		// Token: 0x040011AA RID: 4522
		private DependencyProperty _property;

		// Token: 0x040011AB RID: 4523
		private PropertyMetadata _metadata;

		// Token: 0x040011AC RID: 4524
		private DependencyPropertyChangedEventArgs.PrivateFlags _flags;

		// Token: 0x040011AD RID: 4525
		private EffectiveValueEntry _oldEntry;

		// Token: 0x040011AE RID: 4526
		private EffectiveValueEntry _newEntry;

		// Token: 0x040011AF RID: 4527
		private OperationType _operationType;

		// Token: 0x02000315 RID: 789
		private enum PrivateFlags : byte
		{
			// Token: 0x04001A16 RID: 6678
			IsAValueChange = 1,
			// Token: 0x04001A17 RID: 6679
			IsASubPropertyChange
		}
	}
}
