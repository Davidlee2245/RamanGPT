using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000EA RID: 234
	internal sealed class EditorOptions : IEditorOptions
	{
		// Token: 0x17000248 RID: 584
		// (get) Token: 0x060007F6 RID: 2038 RVA: 0x00023F52 File Offset: 0x00022152
		public IEditorOptions GlobalOptions
		{
			get
			{
				return this.service.GlobalOptions;
			}
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x060007F7 RID: 2039 RVA: 0x00023F5F File Offset: 0x0002215F
		// (set) Token: 0x060007F8 RID: 2040 RVA: 0x00023F68 File Offset: 0x00022168
		public IEditorOptions Parent
		{
			get
			{
				return this.parent;
			}
			set
			{
				if (this.parent == null)
				{
					throw new InvalidOperationException();
				}
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (this.parent == value)
				{
					return;
				}
				EditorOptions oldParent = this.parent;
				this.parent = (EditorOptions)value;
				this.UpdateOptions(oldParent);
			}
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x060007F9 RID: 2041 RVA: 0x00023FB5 File Offset: 0x000221B5
		public IEnumerable<EditorOptionDefinition> SupportedOptions
		{
			get
			{
				foreach (EditorOptionDefinition def in this.service.EditorOptionDefinitions)
				{
					if (this.scope == null || def.IsApplicableToScope(this.scope))
					{
						yield return def;
					}
				}
				IEnumerator<EditorOptionDefinition> enumerator = null;
				yield break;
				yield break;
			}
		}

		// Token: 0x060007FA RID: 2042 RVA: 0x00023FC5 File Offset: 0x000221C5
		public EditorOptions(EditorOptionsFactoryService service, EditorOptions parent, IPropertyOwner scope)
		{
			this.service = service;
			this.parent = parent;
			this.dict = new Dictionary<string, object>(StringComparer.Ordinal);
			this.weakChildren = new List<WeakReference>();
			this.scope = scope;
			this.UpdateOptions(null);
		}

		// Token: 0x060007FB RID: 2043 RVA: 0x00024004 File Offset: 0x00022204
		private void UpdateOptions(EditorOptions oldParent)
		{
			if (oldParent != null)
			{
				for (int i = 0; i < oldParent.weakChildren.Count; i++)
				{
					if (oldParent.weakChildren[i].Target == this)
					{
						oldParent.weakChildren.RemoveAt(i);
						break;
					}
				}
			}
			if (this.parent != null)
			{
				this.parent.weakChildren.Add(new WeakReference(this));
			}
			if (this.parent != null || oldParent != null)
			{
				foreach (EditorOptionDefinition o in this.SupportedOptions)
				{
					if (!this.dict.ContainsKey(o.Name))
					{
						object objA = (oldParent == null) ? o.DefaultValue : oldParent.GetValueOrDefault(o.Name);
						object newValue = (this.parent == null) ? o.DefaultValue : this.parent.GetValueOrDefault(o.Name);
						if (!object.Equals(objA, newValue))
						{
							this.OnChanged(o.Name);
						}
					}
				}
			}
		}

		// Token: 0x060007FC RID: 2044 RVA: 0x00024114 File Offset: 0x00022314
		private bool TryGetValue(string optionId, out object value)
		{
			if (this.scope != null && !this.service.GetOption(optionId).IsApplicableToScope(this.scope))
			{
				throw new InvalidOperationException();
			}
			for (EditorOptions p = this; p != null; p = p.parent)
			{
				if (p.dict.TryGetValue(optionId, out value))
				{
					return true;
				}
			}
			value = null;
			return false;
		}

		// Token: 0x060007FD RID: 2045 RVA: 0x0002416C File Offset: 0x0002236C
		private object GetValueOrDefault(string optionId)
		{
			object value;
			if (!this.TryGetValue(optionId, out value))
			{
				value = this.service.GetOption(optionId).DefaultValue;
			}
			return value;
		}

		// Token: 0x1400001F RID: 31
		// (add) Token: 0x060007FE RID: 2046 RVA: 0x00024198 File Offset: 0x00022398
		// (remove) Token: 0x060007FF RID: 2047 RVA: 0x000241D0 File Offset: 0x000223D0
		public event EventHandler<EditorOptionChangedEventArgs> OptionChanged;

		// Token: 0x06000800 RID: 2048 RVA: 0x00024208 File Offset: 0x00022408
		private void OnChanged(string optionId)
		{
			if (this.scope == null || this.service.GetOption(optionId).IsApplicableToScope(this.scope))
			{
				EventHandler<EditorOptionChangedEventArgs> optionChanged = this.OptionChanged;
				if (optionChanged != null)
				{
					optionChanged(this, new EditorOptionChangedEventArgs(optionId));
				}
			}
			for (int i = this.weakChildren.Count - 1; i >= 0; i--)
			{
				EditorOptions child = this.weakChildren[i].Target as EditorOptions;
				if (child == null)
				{
					this.weakChildren.RemoveAt(i);
				}
				else if (!child.dict.ContainsKey(optionId))
				{
					child.OnChanged(optionId);
				}
			}
		}

		// Token: 0x06000801 RID: 2049 RVA: 0x000242A3 File Offset: 0x000224A3
		public bool IsOptionDefined<T>(EditorOptionKey<T> key, bool localScopeOnly)
		{
			return this.IsOptionDefined(key.Name, localScopeOnly);
		}

		// Token: 0x06000802 RID: 2050 RVA: 0x000242B4 File Offset: 0x000224B4
		public bool IsOptionDefined(string optionId, bool localScopeOnly)
		{
			if (optionId == null)
			{
				throw new ArgumentNullException("optionId");
			}
			if (this.parent != null && localScopeOnly)
			{
				return this.dict.ContainsKey(optionId);
			}
			EditorOptionDefinition def = this.service.GetOption(optionId);
			return this.scope == null || def.IsApplicableToScope(this.scope);
		}

		// Token: 0x06000803 RID: 2051 RVA: 0x0002430C File Offset: 0x0002250C
		public bool ClearOptionValue<T>(EditorOptionKey<T> key)
		{
			return this.ClearOptionValue(key.Name);
		}

		// Token: 0x06000804 RID: 2052 RVA: 0x0002431C File Offset: 0x0002251C
		public bool ClearOptionValue(string optionId)
		{
			if (optionId == null)
			{
				throw new ArgumentNullException("optionId");
			}
			object oldValue;
			if (this.parent == null || !this.dict.TryGetValue(optionId, out oldValue))
			{
				return false;
			}
			this.dict.Remove(optionId);
			object newValue = this.GetValueOrDefault(optionId);
			if (!object.Equals(oldValue, newValue))
			{
				this.OnChanged(optionId);
			}
			return true;
		}

		// Token: 0x06000805 RID: 2053 RVA: 0x00024377 File Offset: 0x00022577
		public T GetOptionValue<T>(string optionId)
		{
			return (T)((object)this.GetOptionValue(optionId));
		}

		// Token: 0x06000806 RID: 2054 RVA: 0x00024385 File Offset: 0x00022585
		public T GetOptionValue<T>(EditorOptionKey<T> key)
		{
			return (T)((object)this.GetOptionValue(key.Name));
		}

		// Token: 0x06000807 RID: 2055 RVA: 0x00024399 File Offset: 0x00022599
		public object GetOptionValue(string optionId)
		{
			if (optionId == null)
			{
				throw new ArgumentNullException("optionId");
			}
			return this.GetValueOrDefault(optionId);
		}

		// Token: 0x06000808 RID: 2056 RVA: 0x000243B0 File Offset: 0x000225B0
		public void SetOptionValue<T>(EditorOptionKey<T> key, T value)
		{
			this.SetOptionValue(key.Name, value);
		}

		// Token: 0x06000809 RID: 2057 RVA: 0x000243C8 File Offset: 0x000225C8
		public void SetOptionValue(string optionId, object value)
		{
			if (optionId == null)
			{
				throw new ArgumentNullException("optionId");
			}
			EditorOptionDefinition def = this.service.GetOption(optionId);
			if (this.scope != null && !def.IsApplicableToScope(this.scope))
			{
				throw new InvalidOperationException();
			}
			if (!def.IsValid(ref value))
			{
				throw new ArgumentException();
			}
			object valueOrDefault = this.GetValueOrDefault(optionId);
			this.dict[optionId] = value;
			if (!object.Equals(valueOrDefault, value))
			{
				this.OnChanged(optionId);
			}
		}

		// Token: 0x04000290 RID: 656
		private EditorOptions parent;

		// Token: 0x04000291 RID: 657
		private readonly Dictionary<string, object> dict;

		// Token: 0x04000292 RID: 658
		private readonly EditorOptionsFactoryService service;

		// Token: 0x04000293 RID: 659
		private readonly List<WeakReference> weakChildren;

		// Token: 0x04000294 RID: 660
		private readonly IPropertyOwner scope;
	}
}
