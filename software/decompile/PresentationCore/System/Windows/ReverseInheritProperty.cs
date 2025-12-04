using System;
using System.Collections.Generic;
using MS.Internal;

namespace System.Windows
{
	// Token: 0x0200044D RID: 1101
	internal abstract class ReverseInheritProperty
	{
		// Token: 0x06002EE7 RID: 12007 RVA: 0x00129020 File Offset: 0x00127620
		internal ReverseInheritProperty(DependencyPropertyKey flagKey, CoreFlags flagCache, CoreFlags flagChanged) : this(flagKey, flagCache, flagChanged, CoreFlags.None, CoreFlags.None)
		{
		}

		// Token: 0x06002EE8 RID: 12008 RVA: 0x0012902D File Offset: 0x0012762D
		internal ReverseInheritProperty(DependencyPropertyKey flagKey, CoreFlags flagCache, CoreFlags flagChanged, CoreFlags flagOldOriginCache, CoreFlags flagNewOriginCache)
		{
			this.FlagKey = flagKey;
			this.FlagCache = flagCache;
			this.FlagChanged = flagChanged;
			this.FlagOldOriginCache = flagOldOriginCache;
			this.FlagNewOriginCache = flagNewOriginCache;
		}

		// Token: 0x06002EE9 RID: 12009
		internal abstract void FireNotifications(UIElement uie, ContentElement ce, UIElement3D uie3D, bool oldValue);

		// Token: 0x06002EEA RID: 12010 RVA: 0x0012905A File Offset: 0x0012765A
		internal void OnOriginValueChanged(DependencyObject oldOrigin, DependencyObject newOrigin, ref DeferredElementTreeState oldTreeState)
		{
			this.OnOriginValueChanged(oldOrigin, newOrigin, null, ref oldTreeState, null);
		}

		// Token: 0x06002EEB RID: 12011 RVA: 0x00129068 File Offset: 0x00127668
		internal void OnOriginValueChanged(DependencyObject oldOrigin, DependencyObject newOrigin, IList<DependencyObject> otherOrigins, ref DeferredElementTreeState oldTreeState, Action<DependencyObject, bool> originChangedAction)
		{
			DeferredElementTreeState deferredElementTreeState = oldTreeState;
			oldTreeState = null;
			bool setOriginCacheFlag = originChangedAction != null && this.FlagOldOriginCache != CoreFlags.None && this.FlagNewOriginCache > CoreFlags.None;
			if (oldOrigin != null)
			{
				this.SetCacheFlagInAncestry(oldOrigin, false, deferredElementTreeState, true, setOriginCacheFlag);
			}
			if (newOrigin != null)
			{
				this.SetCacheFlagInAncestry(newOrigin, true, null, true, setOriginCacheFlag);
			}
			int num = (otherOrigins != null) ? otherOrigins.Count : 0;
			for (int i = 0; i < num; i++)
			{
				this.SetCacheFlagInAncestry(otherOrigins[i], true, null, false, false);
			}
			if (oldOrigin != null)
			{
				this.FirePropertyChangeInAncestry(oldOrigin, true, deferredElementTreeState, originChangedAction);
			}
			if (newOrigin != null)
			{
				this.FirePropertyChangeInAncestry(newOrigin, false, null, originChangedAction);
			}
			if (oldTreeState == null && deferredElementTreeState != null)
			{
				deferredElementTreeState.Clear();
				oldTreeState = deferredElementTreeState;
			}
		}

		// Token: 0x06002EEC RID: 12012 RVA: 0x0012910C File Offset: 0x0012770C
		private void SetCacheFlagInAncestry(DependencyObject element, bool newValue, DeferredElementTreeState treeState, bool shortCircuit, bool setOriginCacheFlag)
		{
			UIElement uie;
			ContentElement ce;
			UIElement3D uie3D;
			ReverseInheritProperty.CastElement(element, out uie, out ce, out uie3D);
			bool flag = ReverseInheritProperty.IsFlagSet(uie, ce, uie3D, this.FlagCache);
			bool flag2 = setOriginCacheFlag && ReverseInheritProperty.IsFlagSet(uie, ce, uie3D, newValue ? this.FlagNewOriginCache : this.FlagOldOriginCache);
			if (newValue != flag || (setOriginCacheFlag && !flag2) || !shortCircuit)
			{
				if (newValue != flag)
				{
					ReverseInheritProperty.SetFlag(uie, ce, uie3D, this.FlagCache, newValue);
					ReverseInheritProperty.SetFlag(uie, ce, uie3D, this.FlagChanged, !ReverseInheritProperty.IsFlagSet(uie, ce, uie3D, this.FlagChanged));
				}
				if (setOriginCacheFlag && !flag2)
				{
					ReverseInheritProperty.SetFlag(uie, ce, uie3D, newValue ? this.FlagNewOriginCache : this.FlagOldOriginCache, true);
				}
				if (ReverseInheritProperty.BlockReverseInheritance(uie, ce, uie3D))
				{
					return;
				}
				DependencyObject inputElementParent = DeferredElementTreeState.GetInputElementParent(element, treeState);
				DependencyObject logicalParent = DeferredElementTreeState.GetLogicalParent(element, treeState);
				if (inputElementParent != null)
				{
					this.SetCacheFlagInAncestry(inputElementParent, newValue, treeState, shortCircuit, setOriginCacheFlag);
				}
				if (logicalParent != null && logicalParent != inputElementParent)
				{
					this.SetCacheFlagInAncestry(logicalParent, newValue, treeState, shortCircuit, setOriginCacheFlag);
				}
			}
		}

		// Token: 0x06002EED RID: 12013 RVA: 0x00129204 File Offset: 0x00127804
		private void FirePropertyChangeInAncestry(DependencyObject element, bool oldValue, DeferredElementTreeState treeState, Action<DependencyObject, bool> originChangedAction)
		{
			UIElement uie;
			ContentElement ce;
			UIElement3D uie3D;
			ReverseInheritProperty.CastElement(element, out uie, out ce, out uie3D);
			bool flag = ReverseInheritProperty.IsFlagSet(uie, ce, uie3D, this.FlagChanged);
			bool flag2 = this.FlagOldOriginCache != CoreFlags.None && ReverseInheritProperty.IsFlagSet(uie, ce, uie3D, this.FlagOldOriginCache);
			bool flag3 = this.FlagNewOriginCache != CoreFlags.None && ReverseInheritProperty.IsFlagSet(uie, ce, uie3D, this.FlagNewOriginCache);
			if (flag || flag2 || flag3)
			{
				if (flag)
				{
					ReverseInheritProperty.SetFlag(uie, ce, uie3D, this.FlagChanged, false);
					if (oldValue)
					{
						element.ClearValue(this.FlagKey);
					}
					else
					{
						element.SetValue(this.FlagKey, true);
					}
					this.FireNotifications(uie, ce, uie3D, oldValue);
				}
				if (flag2 || flag3)
				{
					ReverseInheritProperty.SetFlag(uie, ce, uie3D, this.FlagOldOriginCache, false);
					ReverseInheritProperty.SetFlag(uie, ce, uie3D, this.FlagNewOriginCache, false);
					if (flag2 != flag3)
					{
						originChangedAction(element, oldValue);
					}
				}
				if (ReverseInheritProperty.BlockReverseInheritance(uie, ce, uie3D))
				{
					return;
				}
				DependencyObject inputElementParent = DeferredElementTreeState.GetInputElementParent(element, treeState);
				DependencyObject logicalParent = DeferredElementTreeState.GetLogicalParent(element, treeState);
				if (inputElementParent != null)
				{
					this.FirePropertyChangeInAncestry(inputElementParent, oldValue, treeState, originChangedAction);
				}
				if (logicalParent != null && logicalParent != inputElementParent)
				{
					this.FirePropertyChangeInAncestry(logicalParent, oldValue, treeState, originChangedAction);
				}
			}
		}

		// Token: 0x06002EEE RID: 12014 RVA: 0x0012931F File Offset: 0x0012791F
		private static bool BlockReverseInheritance(UIElement uie, ContentElement ce, UIElement3D uie3D)
		{
			if (uie != null)
			{
				return uie.BlockReverseInheritance();
			}
			if (ce != null)
			{
				return ce.BlockReverseInheritance();
			}
			return uie3D != null && uie3D.BlockReverseInheritance();
		}

		// Token: 0x06002EEF RID: 12015 RVA: 0x00129340 File Offset: 0x00127940
		private static void SetFlag(UIElement uie, ContentElement ce, UIElement3D uie3D, CoreFlags flag, bool value)
		{
			if (uie != null)
			{
				uie.WriteFlag(flag, value);
				return;
			}
			if (ce != null)
			{
				ce.WriteFlag(flag, value);
				return;
			}
			if (uie3D != null)
			{
				uie3D.WriteFlag(flag, value);
			}
		}

		// Token: 0x06002EF0 RID: 12016 RVA: 0x00129368 File Offset: 0x00127968
		private static bool IsFlagSet(UIElement uie, ContentElement ce, UIElement3D uie3D, CoreFlags flag)
		{
			if (uie != null)
			{
				return uie.ReadFlag(flag);
			}
			if (ce != null)
			{
				return ce.ReadFlag(flag);
			}
			return uie3D != null && uie3D.ReadFlag(flag);
		}

		// Token: 0x06002EF1 RID: 12017 RVA: 0x0012938C File Offset: 0x0012798C
		private static void CastElement(DependencyObject o, out UIElement uie, out ContentElement ce, out UIElement3D uie3D)
		{
			uie = (o as UIElement);
			ce = ((uie != null) ? null : (o as ContentElement));
			uie3D = ((uie != null || ce != null) ? null : (o as UIElement3D));
		}

		// Token: 0x04001EEA RID: 7914
		protected DependencyPropertyKey FlagKey;

		// Token: 0x04001EEB RID: 7915
		protected CoreFlags FlagCache;

		// Token: 0x04001EEC RID: 7916
		protected CoreFlags FlagChanged;

		// Token: 0x04001EED RID: 7917
		protected CoreFlags FlagOldOriginCache;

		// Token: 0x04001EEE RID: 7918
		protected CoreFlags FlagNewOriginCache;
	}
}
