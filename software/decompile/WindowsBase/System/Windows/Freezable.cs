using System;
using System.Collections;
using System.Globalization;
using MS.Internal;
using MS.Internal.WindowsBase;
using MS.Utility;

namespace System.Windows
{
	// Token: 0x02000159 RID: 345
	public abstract class Freezable : DependencyObject, ISealable
	{
		// Token: 0x06000CA0 RID: 3232 RVA: 0x0004F998 File Offset: 0x0004DF98
		public Freezable Clone()
		{
			this.ReadPreamble();
			Freezable freezable = this.CreateInstance();
			freezable.CloneCore(this);
			Freezable.Debug_VerifyCloneCommon(this, freezable, true);
			return freezable;
		}

		// Token: 0x06000CA1 RID: 3233 RVA: 0x0004F9C4 File Offset: 0x0004DFC4
		public Freezable CloneCurrentValue()
		{
			this.ReadPreamble();
			Freezable freezable = this.CreateInstance();
			freezable.CloneCurrentValueCore(this);
			Freezable.Debug_VerifyCloneCommon(this, freezable, true);
			return freezable;
		}

		// Token: 0x06000CA2 RID: 3234 RVA: 0x0004F9F0 File Offset: 0x0004DFF0
		public Freezable GetAsFrozen()
		{
			this.ReadPreamble();
			if (this.IsFrozenInternal)
			{
				return this;
			}
			Freezable freezable = this.CreateInstance();
			freezable.GetAsFrozenCore(this);
			Freezable.Debug_VerifyCloneCommon(this, freezable, false);
			freezable.Freeze();
			return freezable;
		}

		// Token: 0x06000CA3 RID: 3235 RVA: 0x0004FA2C File Offset: 0x0004E02C
		public Freezable GetCurrentValueAsFrozen()
		{
			this.ReadPreamble();
			if (this.IsFrozenInternal)
			{
				return this;
			}
			Freezable freezable = this.CreateInstance();
			freezable.GetCurrentValueAsFrozenCore(this);
			Freezable.Debug_VerifyCloneCommon(this, freezable, false);
			freezable.Freeze();
			return freezable;
		}

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x06000CA4 RID: 3236 RVA: 0x0004FA66 File Offset: 0x0004E066
		public bool CanFreeze
		{
			get
			{
				return this.IsFrozenInternal || this.FreezeCore(true);
			}
		}

		// Token: 0x06000CA5 RID: 3237 RVA: 0x0004FA79 File Offset: 0x0004E079
		public void Freeze()
		{
			if (!this.CanFreeze)
			{
				throw new InvalidOperationException(SR.Get("Freezable_CantFreeze"));
			}
			this.Freeze(false);
		}

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x06000CA6 RID: 3238 RVA: 0x0004FA9B File Offset: 0x0004E09B
		public bool IsFrozen
		{
			get
			{
				this.ReadPreamble();
				return this.IsFrozenInternal;
			}
		}

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x06000CA7 RID: 3239 RVA: 0x0004FAA9 File Offset: 0x0004E0A9
		internal bool IsFrozenInternal
		{
			get
			{
				return base.Freezable_Frozen;
			}
		}

		// Token: 0x1400000D RID: 13
		// (add) Token: 0x06000CA8 RID: 3240 RVA: 0x0004FAB1 File Offset: 0x0004E0B1
		// (remove) Token: 0x06000CA9 RID: 3241 RVA: 0x0004FAC3 File Offset: 0x0004E0C3
		public event EventHandler Changed
		{
			add
			{
				this.WritePreamble();
				if (value != null)
				{
					this.ChangedInternal += value;
				}
			}
			remove
			{
				this.WritePreamble();
				if (value != null)
				{
					this.ChangedInternal -= value;
				}
			}
		}

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x06000CAA RID: 3242 RVA: 0x0004FAD5 File Offset: 0x0004E0D5
		// (remove) Token: 0x06000CAB RID: 3243 RVA: 0x0004FADE File Offset: 0x0004E0DE
		internal event EventHandler ChangedInternal
		{
			add
			{
				this.HandlerAdd(value);
			}
			remove
			{
				this.HandlerRemove(value);
			}
		}

		// Token: 0x06000CAC RID: 3244 RVA: 0x0004FAE7 File Offset: 0x0004E0E7
		protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
		{
			base.OnPropertyChanged(e);
			if (!e.IsASubPropertyChange || e.OperationType == OperationType.ChangeMutableDefaultValue)
			{
				this.WritePostscript();
			}
			this.Debug_DetectContextLeaks();
		}

		// Token: 0x06000CAD RID: 3245 RVA: 0x0004FB10 File Offset: 0x0004E110
		protected Freezable CreateInstance()
		{
			Freezable freezable = this.CreateInstanceCore();
			Freezable.Debug_VerifyInstance("CreateInstance", this, freezable);
			return freezable;
		}

		// Token: 0x06000CAE RID: 3246
		protected abstract Freezable CreateInstanceCore();

		// Token: 0x06000CAF RID: 3247 RVA: 0x0004FB31 File Offset: 0x0004E131
		protected virtual void CloneCore(Freezable sourceFreezable)
		{
			this.CloneCoreCommon(sourceFreezable, false, true);
		}

		// Token: 0x06000CB0 RID: 3248 RVA: 0x0004FB3C File Offset: 0x0004E13C
		protected virtual void CloneCurrentValueCore(Freezable sourceFreezable)
		{
			this.CloneCoreCommon(sourceFreezable, true, true);
		}

		// Token: 0x06000CB1 RID: 3249 RVA: 0x0004FB47 File Offset: 0x0004E147
		protected virtual void GetAsFrozenCore(Freezable sourceFreezable)
		{
			this.CloneCoreCommon(sourceFreezable, false, false);
		}

		// Token: 0x06000CB2 RID: 3250 RVA: 0x0004FB52 File Offset: 0x0004E152
		protected virtual void GetCurrentValueAsFrozenCore(Freezable sourceFreezable)
		{
			this.CloneCoreCommon(sourceFreezable, true, false);
		}

		// Token: 0x06000CB3 RID: 3251 RVA: 0x0004FB60 File Offset: 0x0004E160
		protected virtual bool FreezeCore(bool isChecking)
		{
			EffectiveValueEntry[] effectiveValues = base.EffectiveValues;
			uint effectiveValuesCount = base.EffectiveValuesCount;
			for (uint num = 0U; num < effectiveValuesCount; num += 1U)
			{
				DependencyProperty dependencyProperty = DependencyProperty.RegisteredPropertyList.List[effectiveValues[(int)num].PropertyIndex];
				if (dependencyProperty != null)
				{
					EntryIndex entryIndex = new EntryIndex(num);
					PropertyMetadata metadata = dependencyProperty.GetMetadata(base.DependencyObjectType);
					if (!metadata.FreezeValueCallback(this, dependencyProperty, entryIndex, metadata, isChecking))
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x06000CB4 RID: 3252 RVA: 0x0004FBD0 File Offset: 0x0004E1D0
		private Freezable.EventStorage CachedEventStorage
		{
			get
			{
				if (Freezable._eventStorage == null)
				{
					Freezable._eventStorage = new Freezable.EventStorage(4);
				}
				return Freezable._eventStorage;
			}
		}

		// Token: 0x06000CB5 RID: 3253 RVA: 0x0004FBEC File Offset: 0x0004E1EC
		private Freezable.EventStorage GetEventStorage()
		{
			Freezable.EventStorage eventStorage = this.CachedEventStorage;
			if (eventStorage.InUse)
			{
				eventStorage = new Freezable.EventStorage(eventStorage.PhysicalSize);
			}
			eventStorage.InUse = true;
			return eventStorage;
		}

		// Token: 0x06000CB6 RID: 3254 RVA: 0x0002771B File Offset: 0x00025D1B
		protected virtual void OnChanged()
		{
		}

		// Token: 0x06000CB7 RID: 3255 RVA: 0x0004FC1C File Offset: 0x0004E21C
		private void GetChangeHandlersAndInvalidateSubProperties(ref Freezable.EventStorage calledHandlers)
		{
			this.OnChanged();
			if (base.Freezable_UsingSingletonContext)
			{
				DependencyObject singletonContext = this.SingletonContext;
				Freezable freezable = singletonContext as Freezable;
				if (freezable != null)
				{
					freezable.GetChangeHandlersAndInvalidateSubProperties(ref calledHandlers);
				}
				if (this.SingletonContextProperty != null)
				{
					singletonContext.InvalidateSubProperty(this.SingletonContextProperty);
				}
			}
			else if (base.Freezable_UsingContextList)
			{
				FrugalObjectList<Freezable.FreezableContextPair> contextList = this.ContextList;
				DependencyObject dependencyObject = null;
				int num = 0;
				int i = 0;
				int count = contextList.Count;
				while (i < count)
				{
					Freezable.FreezableContextPair freezableContextPair = contextList[i];
					DependencyObject dependencyObject2 = (DependencyObject)freezableContextPair.Owner.Target;
					if (dependencyObject2 != null)
					{
						if (dependencyObject2 != dependencyObject)
						{
							Freezable freezable = dependencyObject2 as Freezable;
							if (freezable != null)
							{
								freezable.GetChangeHandlersAndInvalidateSubProperties(ref calledHandlers);
							}
							dependencyObject = dependencyObject2;
						}
						if (freezableContextPair.Property != null)
						{
							dependencyObject2.InvalidateSubProperty(freezableContextPair.Property);
						}
					}
					else
					{
						num++;
					}
					i++;
				}
				this.PruneContexts(contextList, num);
			}
			this.GetHandlers(ref calledHandlers);
		}

		// Token: 0x06000CB8 RID: 3256 RVA: 0x0004FD05 File Offset: 0x0004E305
		protected void ReadPreamble()
		{
			base.VerifyAccess();
		}

		// Token: 0x06000CB9 RID: 3257 RVA: 0x0004FD0D File Offset: 0x0004E30D
		protected void WritePreamble()
		{
			base.VerifyAccess();
			if (this.IsFrozenInternal)
			{
				throw new InvalidOperationException(SR.Get("Freezable_CantBeFrozen", new object[]
				{
					base.GetType().FullName
				}));
			}
		}

		// Token: 0x06000CBA RID: 3258 RVA: 0x0004FD41 File Offset: 0x0004E341
		protected void WritePostscript()
		{
			this.FireChanged();
		}

		// Token: 0x06000CBB RID: 3259 RVA: 0x0004FD49 File Offset: 0x0004E349
		protected void OnFreezablePropertyChanged(DependencyObject oldValue, DependencyObject newValue)
		{
			this.OnFreezablePropertyChanged(oldValue, newValue, null);
		}

		// Token: 0x06000CBC RID: 3260 RVA: 0x0004FD54 File Offset: 0x0004E354
		protected void OnFreezablePropertyChanged(DependencyObject oldValue, DependencyObject newValue, DependencyProperty property)
		{
			if (newValue != null)
			{
				Freezable.EnsureConsistentDispatchers(this, newValue);
			}
			if (oldValue != null)
			{
				base.RemoveSelfAsInheritanceContext(oldValue, property);
			}
			if (newValue != null)
			{
				base.ProvideSelfAsInheritanceContext(newValue, property);
			}
		}

		// Token: 0x06000CBD RID: 3261 RVA: 0x0004FD78 File Offset: 0x0004E378
		protected internal static bool Freeze(Freezable freezable, bool isChecking)
		{
			return freezable == null || freezable.Freeze(isChecking);
		}

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x06000CBE RID: 3262 RVA: 0x0004FD86 File Offset: 0x0004E386
		bool ISealable.CanSeal
		{
			get
			{
				return this.CanFreeze;
			}
		}

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x06000CBF RID: 3263 RVA: 0x0004FD8E File Offset: 0x0004E38E
		bool ISealable.IsSealed
		{
			get
			{
				return this.IsFrozen;
			}
		}

		// Token: 0x06000CC0 RID: 3264 RVA: 0x0004FD96 File Offset: 0x0004E396
		void ISealable.Seal()
		{
			this.Freeze();
		}

		// Token: 0x06000CC1 RID: 3265 RVA: 0x0004FD9E File Offset: 0x0004E39E
		internal void ClearContextAndHandlers()
		{
			base.Freezable_UsingHandlerList = false;
			base.Freezable_UsingContextList = false;
			base.Freezable_UsingSingletonHandler = false;
			base.Freezable_UsingSingletonContext = false;
			this._contextStorage = null;
			this._property = null;
		}

		// Token: 0x06000CC2 RID: 3266 RVA: 0x0004FDCC File Offset: 0x0004E3CC
		internal void FireChanged()
		{
			Freezable.EventStorage eventStorage = null;
			this.GetChangeHandlersAndInvalidateSubProperties(ref eventStorage);
			if (eventStorage != null)
			{
				int i = 0;
				int count = eventStorage.Count;
				while (i < count)
				{
					eventStorage[i](this, EventArgs.Empty);
					eventStorage[i] = null;
					i++;
				}
				eventStorage.Clear();
				eventStorage.InUse = false;
			}
		}

		// Token: 0x06000CC3 RID: 3267 RVA: 0x0004FE20 File Offset: 0x0004E420
		internal override void Seal()
		{
			Invariant.Assert(false);
		}

		// Token: 0x06000CC4 RID: 3268 RVA: 0x0004FE28 File Offset: 0x0004E428
		internal bool Freeze(bool isChecking)
		{
			if (isChecking)
			{
				this.ReadPreamble();
				return this.FreezeCore(true);
			}
			if (!this.IsFrozenInternal)
			{
				this.WritePreamble();
				this.FreezeCore(false);
				PropertyMetadata.RemoveAllCachedDefaultValues(this);
				DependencyObject.DependentListMapField.ClearValue(this);
				base.Freezable_Frozen = true;
				base.DetachFromDispatcher();
				this.FireChanged();
				this.ClearContextAndHandlers();
				this.WritePostscript();
			}
			return true;
		}

		// Token: 0x06000CC5 RID: 3269 RVA: 0x0004FE90 File Offset: 0x0004E490
		private void CloneCoreCommon(Freezable sourceFreezable, bool useCurrentValue, bool cloneFrozenValues)
		{
			EffectiveValueEntry[] effectiveValues = sourceFreezable.EffectiveValues;
			uint effectiveValuesCount = sourceFreezable.EffectiveValuesCount;
			for (uint num = 0U; num < effectiveValuesCount; num += 1U)
			{
				EffectiveValueEntry effectiveValueEntry = effectiveValues[(int)num];
				DependencyProperty dependencyProperty = DependencyProperty.RegisteredPropertyList.List[effectiveValueEntry.PropertyIndex];
				if (dependencyProperty != null && !dependencyProperty.ReadOnly)
				{
					EntryIndex entryIndex = new EntryIndex(num);
					object obj;
					if (useCurrentValue)
					{
						obj = sourceFreezable.GetValueEntry(entryIndex, dependencyProperty, null, RequestFlags.FullyResolved).Value;
					}
					else
					{
						obj = sourceFreezable.ReadLocalValueEntry(entryIndex, dependencyProperty, true);
						if (obj == DependencyProperty.UnsetValue)
						{
							goto IL_11C;
						}
						if (effectiveValueEntry.IsExpression)
						{
							obj = ((Expression)obj).Copy(this, dependencyProperty);
						}
					}
					Freezable freezable = obj as Freezable;
					if (freezable != null)
					{
						if (cloneFrozenValues)
						{
							Freezable freezable2 = freezable.CreateInstanceCore();
							if (useCurrentValue)
							{
								freezable2.CloneCurrentValueCore(freezable);
							}
							else
							{
								freezable2.CloneCore(freezable);
							}
							obj = freezable2;
							Freezable.Debug_VerifyCloneCommon(freezable, freezable2, true);
						}
						else if (!freezable.IsFrozen)
						{
							Freezable freezable2 = freezable.CreateInstanceCore();
							if (useCurrentValue)
							{
								freezable2.GetCurrentValueAsFrozenCore(freezable);
							}
							else
							{
								freezable2.GetAsFrozenCore(freezable);
							}
							obj = freezable2;
							Freezable.Debug_VerifyCloneCommon(freezable, freezable2, false);
						}
					}
					base.SetValue(dependencyProperty, obj);
				}
				IL_11C:;
			}
		}

		// Token: 0x06000CC6 RID: 3270 RVA: 0x0004FFC4 File Offset: 0x0004E5C4
		private static void EnsureConsistentDispatchers(DependencyObject owner, DependencyObject child)
		{
			if (owner.Dispatcher != null && child.Dispatcher != null && owner.Dispatcher != child.Dispatcher)
			{
				throw new InvalidOperationException(SR.Get("Freezable_AttemptToUseInnerValueWithDifferentThread"));
			}
		}

		// Token: 0x06000CC7 RID: 3271 RVA: 0x0004FFF4 File Offset: 0x0004E5F4
		private void RemoveContextInformation(DependencyObject context, DependencyProperty property)
		{
			bool flag = true;
			if (base.Freezable_UsingSingletonContext)
			{
				if (this.SingletonContext == context && this.SingletonContextProperty == property)
				{
					this.RemoveSingletonContext();
					flag = false;
				}
			}
			else if (base.Freezable_UsingContextList)
			{
				FrugalObjectList<Freezable.FreezableContextPair> contextList = this.ContextList;
				int num = 0;
				int num2 = -1;
				int count = contextList.Count;
				for (int i = 0; i < count; i++)
				{
					Freezable.FreezableContextPair freezableContextPair = contextList[i];
					object target = freezableContextPair.Owner.Target;
					if (target != null)
					{
						if (flag && freezableContextPair.Property == property && target == context)
						{
							num2 = i;
							flag = false;
						}
					}
					else
					{
						num++;
					}
				}
				if (num2 != -1)
				{
					contextList.RemoveAt(num2);
				}
				this.PruneContexts(contextList, num);
			}
			if (flag)
			{
				throw new ArgumentException(SR.Get("Freezable_NotAContext"), "context");
			}
		}

		// Token: 0x06000CC8 RID: 3272 RVA: 0x000500BD File Offset: 0x0004E6BD
		private void RemoveSingletonContext()
		{
			if (this.HasHandlers)
			{
				this._contextStorage = ((Freezable.HandlerContextStorage)this._contextStorage)._handlerStorage;
			}
			else
			{
				this._contextStorage = null;
			}
			base.Freezable_UsingSingletonContext = false;
		}

		// Token: 0x06000CC9 RID: 3273 RVA: 0x000500ED File Offset: 0x0004E6ED
		private void RemoveContextList()
		{
			if (this.HasHandlers)
			{
				this._contextStorage = ((Freezable.HandlerContextStorage)this._contextStorage)._handlerStorage;
			}
			else
			{
				this._contextStorage = null;
			}
			base.Freezable_UsingContextList = false;
		}

		// Token: 0x06000CCA RID: 3274 RVA: 0x0005011D File Offset: 0x0004E71D
		internal override void AddInheritanceContext(DependencyObject context, DependencyProperty property)
		{
			if (!this.IsFrozenInternal)
			{
				DependencyObject inheritanceContext = this.InheritanceContext;
				this.AddContextInformation(context, property);
				if (inheritanceContext != this.InheritanceContext)
				{
					base.OnInheritanceContextChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x06000CCB RID: 3275 RVA: 0x00050148 File Offset: 0x0004E748
		internal override void RemoveInheritanceContext(DependencyObject context, DependencyProperty property)
		{
			if (!this.IsFrozenInternal)
			{
				DependencyObject inheritanceContext = this.InheritanceContext;
				this.RemoveContextInformation(context, property);
				if (inheritanceContext != this.InheritanceContext)
				{
					base.OnInheritanceContextChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x06000CCC RID: 3276 RVA: 0x00050173 File Offset: 0x0004E773
		internal void AddContextInformation(DependencyObject context, DependencyProperty property)
		{
			if (base.Freezable_UsingSingletonContext)
			{
				this.ConvertToContextList();
			}
			if (base.Freezable_UsingContextList)
			{
				this.AddContextToList(context, property);
				return;
			}
			this.AddSingletonContext(context, property);
		}

		// Token: 0x06000CCD RID: 3277 RVA: 0x0005019C File Offset: 0x0004E79C
		private void ConvertToContextList()
		{
			FrugalObjectList<Freezable.FreezableContextPair> frugalObjectList = new FrugalObjectList<Freezable.FreezableContextPair>(2);
			frugalObjectList.Add(new Freezable.FreezableContextPair(this.SingletonContext, this.SingletonContextProperty));
			if (this.HasHandlers)
			{
				((Freezable.HandlerContextStorage)this._contextStorage)._contextStorage = frugalObjectList;
			}
			else
			{
				this._contextStorage = frugalObjectList;
			}
			base.Freezable_UsingContextList = true;
			base.Freezable_UsingSingletonContext = false;
			this._property = null;
		}

		// Token: 0x06000CCE RID: 3278 RVA: 0x00050200 File Offset: 0x0004E800
		private void AddSingletonContext(DependencyObject context, DependencyProperty property)
		{
			if (this.HasHandlers)
			{
				this._contextStorage = new Freezable.HandlerContextStorage
				{
					_handlerStorage = this._contextStorage,
					_contextStorage = context
				};
			}
			else
			{
				this._contextStorage = context;
			}
			this._property = property;
			base.Freezable_UsingSingletonContext = true;
		}

		// Token: 0x06000CCF RID: 3279 RVA: 0x0005024C File Offset: 0x0004E84C
		private void AddContextToList(DependencyObject context, DependencyProperty property)
		{
			FrugalObjectList<Freezable.FreezableContextPair> contextList = this.ContextList;
			int count = contextList.Count;
			int index = count;
			int num = 0;
			DependencyObject dependencyObject = null;
			bool flag = this.HasMultipleInheritanceContexts;
			bool flag2 = context.CanBeInheritanceContext && !base.IsInheritanceContextSealed;
			for (int i = 0; i < count; i++)
			{
				DependencyObject dependencyObject2 = (DependencyObject)contextList[i].Owner.Target;
				if (dependencyObject2 != null)
				{
					if (dependencyObject2 == context)
					{
						index = i + 1;
						flag2 = false;
					}
					if (flag2 && !flag)
					{
						if (dependencyObject2 != dependencyObject && dependencyObject2.CanBeInheritanceContext)
						{
							flag = true;
							base.Freezable_HasMultipleInheritanceContexts = true;
						}
						dependencyObject = dependencyObject2;
					}
				}
				else
				{
					num++;
				}
			}
			contextList.Insert(index, new Freezable.FreezableContextPair(context, property));
			this.PruneContexts(contextList, num);
		}

		// Token: 0x06000CD0 RID: 3280 RVA: 0x00050308 File Offset: 0x0004E908
		private void PruneContexts(FrugalObjectList<Freezable.FreezableContextPair> oldList, int numDead)
		{
			int count = oldList.Count;
			if (count - numDead == 0)
			{
				this.RemoveContextList();
				return;
			}
			if (numDead > 0)
			{
				FrugalObjectList<Freezable.FreezableContextPair> frugalObjectList = new FrugalObjectList<Freezable.FreezableContextPair>(count - numDead);
				for (int i = 0; i < count; i++)
				{
					if (oldList[i].Owner.IsAlive)
					{
						frugalObjectList.Add(oldList[i]);
					}
				}
				this.ContextList = frugalObjectList;
			}
		}

		// Token: 0x06000CD1 RID: 3281 RVA: 0x0005036C File Offset: 0x0004E96C
		private void GetHandlers(ref Freezable.EventStorage calledHandlers)
		{
			if (base.Freezable_UsingSingletonHandler)
			{
				if (calledHandlers == null)
				{
					calledHandlers = this.GetEventStorage();
				}
				calledHandlers.Add(this.SingletonHandler);
				return;
			}
			if (base.Freezable_UsingHandlerList)
			{
				if (calledHandlers == null)
				{
					calledHandlers = this.GetEventStorage();
				}
				FrugalObjectList<EventHandler> handlerList = this.HandlerList;
				int i = 0;
				int count = handlerList.Count;
				while (i < count)
				{
					calledHandlers.Add(handlerList[i]);
					i++;
				}
			}
		}

		// Token: 0x06000CD2 RID: 3282 RVA: 0x000503D7 File Offset: 0x0004E9D7
		private void HandlerAdd(EventHandler handler)
		{
			if (base.Freezable_UsingSingletonHandler)
			{
				this.ConvertToHandlerList();
			}
			if (base.Freezable_UsingHandlerList)
			{
				this.HandlerList.Add(handler);
				return;
			}
			this.AddSingletonHandler(handler);
		}

		// Token: 0x06000CD3 RID: 3283 RVA: 0x00050404 File Offset: 0x0004EA04
		private void HandlerRemove(EventHandler handler)
		{
			bool flag = true;
			if (base.Freezable_UsingSingletonHandler)
			{
				if (this.SingletonHandler == handler)
				{
					this.RemoveSingletonHandler();
					flag = false;
				}
			}
			else if (base.Freezable_UsingHandlerList)
			{
				FrugalObjectList<EventHandler> handlerList = this.HandlerList;
				int num = handlerList.IndexOf(handler);
				if (num >= 0)
				{
					handlerList.RemoveAt(num);
					flag = false;
				}
				if (handlerList.Count == 0)
				{
					this.RemoveHandlerList();
				}
			}
			if (flag)
			{
				throw new ArgumentException(SR.Get("Freezable_UnregisteredHandler"), "handler");
			}
		}

		// Token: 0x06000CD4 RID: 3284 RVA: 0x0005047D File Offset: 0x0004EA7D
		private void RemoveSingletonHandler()
		{
			if (this.HasContextInformation)
			{
				this._contextStorage = ((Freezable.HandlerContextStorage)this._contextStorage)._contextStorage;
			}
			else
			{
				this._contextStorage = null;
			}
			base.Freezable_UsingSingletonHandler = false;
		}

		// Token: 0x06000CD5 RID: 3285 RVA: 0x000504AD File Offset: 0x0004EAAD
		private void RemoveHandlerList()
		{
			if (this.HasContextInformation)
			{
				this._contextStorage = ((Freezable.HandlerContextStorage)this._contextStorage)._contextStorage;
			}
			else
			{
				this._contextStorage = null;
			}
			base.Freezable_UsingHandlerList = false;
		}

		// Token: 0x06000CD6 RID: 3286 RVA: 0x000504E0 File Offset: 0x0004EAE0
		private void ConvertToHandlerList()
		{
			EventHandler singletonHandler = this.SingletonHandler;
			FrugalObjectList<EventHandler> frugalObjectList = new FrugalObjectList<EventHandler>(2);
			frugalObjectList.Add(singletonHandler);
			if (this.HasContextInformation)
			{
				((Freezable.HandlerContextStorage)this._contextStorage)._handlerStorage = frugalObjectList;
			}
			else
			{
				this._contextStorage = frugalObjectList;
			}
			base.Freezable_UsingHandlerList = true;
			base.Freezable_UsingSingletonHandler = false;
		}

		// Token: 0x06000CD7 RID: 3287 RVA: 0x00050534 File Offset: 0x0004EB34
		private void AddSingletonHandler(EventHandler handler)
		{
			if (this.HasContextInformation)
			{
				this._contextStorage = new Freezable.HandlerContextStorage
				{
					_contextStorage = this._contextStorage,
					_handlerStorage = handler
				};
			}
			else
			{
				this._contextStorage = handler;
			}
			base.Freezable_UsingSingletonHandler = true;
		}

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x06000CD8 RID: 3288 RVA: 0x00050579 File Offset: 0x0004EB79
		// (set) Token: 0x06000CD9 RID: 3289 RVA: 0x000505A4 File Offset: 0x0004EBA4
		private FrugalObjectList<Freezable.FreezableContextPair> ContextList
		{
			get
			{
				if (this.HasHandlers)
				{
					return (FrugalObjectList<Freezable.FreezableContextPair>)((Freezable.HandlerContextStorage)this._contextStorage)._contextStorage;
				}
				return (FrugalObjectList<Freezable.FreezableContextPair>)this._contextStorage;
			}
			set
			{
				if (this.HasHandlers)
				{
					((Freezable.HandlerContextStorage)this._contextStorage)._contextStorage = value;
					return;
				}
				this._contextStorage = value;
			}
		}

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x06000CDA RID: 3290 RVA: 0x000505C7 File Offset: 0x0004EBC7
		private FrugalObjectList<EventHandler> HandlerList
		{
			get
			{
				if (this.HasContextInformation)
				{
					return (FrugalObjectList<EventHandler>)((Freezable.HandlerContextStorage)this._contextStorage)._handlerStorage;
				}
				return (FrugalObjectList<EventHandler>)this._contextStorage;
			}
		}

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x06000CDB RID: 3291 RVA: 0x000505F2 File Offset: 0x0004EBF2
		private EventHandler SingletonHandler
		{
			get
			{
				if (this.HasContextInformation)
				{
					return (EventHandler)((Freezable.HandlerContextStorage)this._contextStorage)._handlerStorage;
				}
				return (EventHandler)this._contextStorage;
			}
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x06000CDC RID: 3292 RVA: 0x0005061D File Offset: 0x0004EC1D
		private DependencyObject SingletonContext
		{
			get
			{
				if (this.HasHandlers)
				{
					return (DependencyObject)((Freezable.HandlerContextStorage)this._contextStorage)._contextStorage;
				}
				return (DependencyObject)this._contextStorage;
			}
		}

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06000CDD RID: 3293 RVA: 0x00050648 File Offset: 0x0004EC48
		private DependencyProperty SingletonContextProperty
		{
			get
			{
				return this._property;
			}
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x06000CDE RID: 3294 RVA: 0x00050650 File Offset: 0x0004EC50
		private bool HasHandlers
		{
			get
			{
				return base.Freezable_UsingHandlerList || base.Freezable_UsingSingletonHandler;
			}
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x06000CDF RID: 3295 RVA: 0x00050662 File Offset: 0x0004EC62
		private bool HasContextInformation
		{
			get
			{
				return base.Freezable_UsingContextList || base.Freezable_UsingSingletonContext;
			}
		}

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x06000CE0 RID: 3296 RVA: 0x00050674 File Offset: 0x0004EC74
		internal override DependencyObject InheritanceContext
		{
			[FriendAccessAllowed]
			get
			{
				if (!base.Freezable_HasMultipleInheritanceContexts)
				{
					if (base.Freezable_UsingSingletonContext)
					{
						DependencyObject singletonContext = this.SingletonContext;
						if (singletonContext.CanBeInheritanceContext)
						{
							return singletonContext;
						}
					}
					else if (base.Freezable_UsingContextList)
					{
						FrugalObjectList<Freezable.FreezableContextPair> contextList = this.ContextList;
						int count = contextList.Count;
						for (int i = 0; i < count; i++)
						{
							DependencyObject dependencyObject = (DependencyObject)contextList[i].Owner.Target;
							if (dependencyObject != null && dependencyObject.CanBeInheritanceContext)
							{
								return dependencyObject;
							}
						}
					}
				}
				return null;
			}
		}

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06000CE1 RID: 3297 RVA: 0x000506ED File Offset: 0x0004ECED
		internal override bool HasMultipleInheritanceContexts
		{
			[FriendAccessAllowed]
			get
			{
				return base.Freezable_HasMultipleInheritanceContexts;
			}
		}

		// Token: 0x06000CE2 RID: 3298 RVA: 0x000506F8 File Offset: 0x0004ECF8
		private static void Debug_VerifyCloneCommon(Freezable original, object clone, bool isDeepClone)
		{
			if (Invariant.Strict)
			{
				Freezable freezable = (Freezable)clone;
				Freezable.Debug_VerifyInstance("CloneCore", original, freezable);
				if (isDeepClone)
				{
					Invariant.Assert(clone != original, "CloneCore should not return the same instance as the original.");
				}
				Invariant.Assert(!freezable.HasHandlers, "CloneCore should not have handlers attached on construction.");
				IList list = original as IList;
				if (list != null)
				{
					IList list2 = clone as IList;
					Invariant.Assert(list.Count == list2.Count, "CloneCore didn't clone all of the elements in the list.");
					for (int i = 0; i < list2.Count; i++)
					{
						Freezable freezable2 = list[i] as Freezable;
						Freezable freezable3 = list2[i] as Freezable;
						if (isDeepClone && freezable3 != null && freezable3 != null)
						{
							Invariant.Assert(freezable2 != freezable3, "CloneCore didn't clone the elements in the list correctly.");
						}
					}
				}
			}
		}

		// Token: 0x06000CE3 RID: 3299 RVA: 0x000507C0 File Offset: 0x0004EDC0
		private static void Debug_VerifyInstance(string methodName, Freezable original, Freezable newInstance)
		{
			if (Invariant.Strict)
			{
				Invariant.Assert(newInstance != null, "{0} should not return null.", methodName);
				Invariant.Assert(newInstance.GetType() == original.GetType(), string.Format(CultureInfo.InvariantCulture, "{0} should return instance of same type. (Expected= '{1}', Actual='{2}')", methodName, original.GetType(), newInstance.GetType()));
				Invariant.Assert(!newInstance.IsFrozen, "{0} should return a mutable instance. Recieved a frozen instance.", methodName);
			}
		}

		// Token: 0x06000CE4 RID: 3300 RVA: 0x0005082C File Offset: 0x0004EE2C
		private void Debug_DetectContextLeaks()
		{
			if (Invariant.Strict)
			{
				if (base.Freezable_UsingSingletonContext)
				{
					this.Debug_VerifyContextIsValid(this.SingletonContext, this.SingletonContextProperty);
					return;
				}
				if (base.Freezable_UsingContextList)
				{
					FrugalObjectList<Freezable.FreezableContextPair> contextList = this.ContextList;
					int i = 0;
					int count = this.ContextList.Count;
					while (i < count)
					{
						Freezable.FreezableContextPair freezableContextPair = this.ContextList[i];
						DependencyObject owner = (DependencyObject)freezableContextPair.Owner.Target;
						if (freezableContextPair.Owner.IsAlive)
						{
							this.Debug_VerifyContextIsValid(owner, freezableContextPair.Property);
						}
						i++;
					}
				}
			}
		}

		// Token: 0x06000CE5 RID: 3301 RVA: 0x000508BC File Offset: 0x0004EEBC
		private void Debug_VerifyContextIsValid(DependencyObject owner, DependencyProperty property)
		{
			if (Invariant.Strict)
			{
				Invariant.Assert(owner != null, "We should not have null owners in the ContextList/SingletonContext.");
				if (property == null)
				{
					return;
				}
				owner.GetValue(property);
				if (property.Name == "Visual" && property.OwnerType.FullName == "System.Windows.Media.VisualBrush")
				{
					owner.GetType().FullName != "System.Windows.Media.VisualBrush";
				}
			}
		}

		// Token: 0x040011E2 RID: 4578
		[ThreadStatic]
		private static Freezable.EventStorage _eventStorage;

		// Token: 0x040011E3 RID: 4579
		private DependencyProperty _property;

		// Token: 0x040011E4 RID: 4580
		private const int INITIAL_EVENTSTORAGE_SIZE = 4;

		// Token: 0x02000319 RID: 793
		private class HandlerContextStorage
		{
			// Token: 0x04001A20 RID: 6688
			public object _handlerStorage;

			// Token: 0x04001A21 RID: 6689
			public object _contextStorage;
		}

		// Token: 0x0200031A RID: 794
		private struct FreezableContextPair
		{
			// Token: 0x060016C1 RID: 5825 RVA: 0x000619E5 File Offset: 0x0005FFE5
			public FreezableContextPair(DependencyObject dependObject, DependencyProperty dependProperty)
			{
				this.Owner = new WeakReference(dependObject);
				this.Property = dependProperty;
			}

			// Token: 0x04001A22 RID: 6690
			public readonly WeakReference Owner;

			// Token: 0x04001A23 RID: 6691
			public readonly DependencyProperty Property;
		}

		// Token: 0x0200031B RID: 795
		private class EventStorage
		{
			// Token: 0x060016C2 RID: 5826 RVA: 0x000619FA File Offset: 0x0005FFFA
			public EventStorage(int initialSize)
			{
				if (initialSize <= 0)
				{
					initialSize = 1;
				}
				this._events = new EventHandler[initialSize];
				this._logSize = 0;
				this._physSize = initialSize;
				this._inUse = false;
			}

			// Token: 0x060016C3 RID: 5827 RVA: 0x00061A2C File Offset: 0x0006002C
			public void Add(EventHandler e)
			{
				if (this._logSize == this._physSize)
				{
					this._physSize *= 2;
					EventHandler[] array = new EventHandler[this._physSize];
					for (int i = 0; i < this._logSize; i++)
					{
						array[i] = this._events[i];
					}
					this._events = array;
				}
				this._events[this._logSize] = e;
				this._logSize++;
			}

			// Token: 0x060016C4 RID: 5828 RVA: 0x00061AA0 File Offset: 0x000600A0
			public void Clear()
			{
				this._logSize = 0;
			}

			// Token: 0x170003A0 RID: 928
			// (get) Token: 0x060016C5 RID: 5829 RVA: 0x00061AA9 File Offset: 0x000600A9
			public int Count
			{
				get
				{
					return this._logSize;
				}
			}

			// Token: 0x170003A1 RID: 929
			// (get) Token: 0x060016C6 RID: 5830 RVA: 0x00061AB1 File Offset: 0x000600B1
			public int PhysicalSize
			{
				get
				{
					return this._physSize;
				}
			}

			// Token: 0x170003A2 RID: 930
			public EventHandler this[int idx]
			{
				get
				{
					return this._events[idx];
				}
				set
				{
					this._events[idx] = value;
				}
			}

			// Token: 0x170003A3 RID: 931
			// (get) Token: 0x060016C9 RID: 5833 RVA: 0x00061ACE File Offset: 0x000600CE
			// (set) Token: 0x060016CA RID: 5834 RVA: 0x00061AD6 File Offset: 0x000600D6
			public bool InUse
			{
				get
				{
					return this._inUse;
				}
				set
				{
					this._inUse = value;
				}
			}

			// Token: 0x04001A24 RID: 6692
			private EventHandler[] _events;

			// Token: 0x04001A25 RID: 6693
			private int _logSize;

			// Token: 0x04001A26 RID: 6694
			private int _physSize;

			// Token: 0x04001A27 RID: 6695
			private bool _inUse;
		}
	}
}
