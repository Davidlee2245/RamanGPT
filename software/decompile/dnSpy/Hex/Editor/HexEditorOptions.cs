using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.Editor
{
	// Token: 0x0200042E RID: 1070
	internal sealed class HexEditorOptions : IEditorOptions
	{
		// Token: 0x17000AAE RID: 2734
		// (get) Token: 0x060023EB RID: 9195 RVA: 0x00095725 File Offset: 0x00093925
		public IEditorOptions GlobalOptions
		{
			get
			{
				return this.service.GlobalOptions;
			}
		}

		// Token: 0x17000AAF RID: 2735
		// (get) Token: 0x060023EC RID: 9196 RVA: 0x00095732 File Offset: 0x00093932
		// (set) Token: 0x060023ED RID: 9197 RVA: 0x0009573C File Offset: 0x0009393C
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
				HexEditorOptions oldParent = this.parent;
				this.parent = (HexEditorOptions)value;
				this.UpdateOptions(oldParent);
			}
		}

		// Token: 0x17000AB0 RID: 2736
		// (get) Token: 0x060023EE RID: 9198 RVA: 0x00095789 File Offset: 0x00093989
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

		// Token: 0x060023EF RID: 9199 RVA: 0x00095799 File Offset: 0x00093999
		public HexEditorOptions(HexEditorOptionsFactoryServiceImpl service, HexEditorOptions parent, IPropertyOwner scope)
		{
			this.service = service;
			this.parent = parent;
			this.dict = new Dictionary<string, object>(StringComparer.Ordinal);
			this.weakChildren = new List<WeakReference>();
			this.scope = scope;
			this.UpdateOptions(null);
		}

		// Token: 0x060023F0 RID: 9200 RVA: 0x000957D8 File Offset: 0x000939D8
		private void UpdateOptions(HexEditorOptions oldParent)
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

		// Token: 0x060023F1 RID: 9201 RVA: 0x000958E8 File Offset: 0x00093AE8
		private bool TryGetValue(string optionId, [NotNullWhen(true)] out object value)
		{
			if (this.scope != null && !this.service.GetOption(optionId).IsApplicableToScope(this.scope))
			{
				throw new InvalidOperationException();
			}
			for (HexEditorOptions p = this; p != null; p = p.parent)
			{
				if (p.dict.TryGetValue(optionId, out value))
				{
					return true;
				}
			}
			value = null;
			return false;
		}

		// Token: 0x060023F2 RID: 9202 RVA: 0x00095940 File Offset: 0x00093B40
		private object GetValueOrDefault(string optionId)
		{
			object value;
			if (!this.TryGetValue(optionId, out value))
			{
				value = this.service.GetOption(optionId).DefaultValue;
			}
			return value;
		}

		// Token: 0x140000A1 RID: 161
		// (add) Token: 0x060023F3 RID: 9203 RVA: 0x0009596C File Offset: 0x00093B6C
		// (remove) Token: 0x060023F4 RID: 9204 RVA: 0x000959A4 File Offset: 0x00093BA4
		public event EventHandler<EditorOptionChangedEventArgs> OptionChanged;

		// Token: 0x060023F5 RID: 9205 RVA: 0x000959DC File Offset: 0x00093BDC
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
				HexEditorOptions child = this.weakChildren[i].Target as HexEditorOptions;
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

		// Token: 0x060023F6 RID: 9206 RVA: 0x00095A77 File Offset: 0x00093C77
		public bool IsOptionDefined<T>(EditorOptionKey<T> key, bool localScopeOnly)
		{
			return this.IsOptionDefined(key.Name, localScopeOnly);
		}

		// Token: 0x060023F7 RID: 9207 RVA: 0x00095A88 File Offset: 0x00093C88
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

		// Token: 0x060023F8 RID: 9208 RVA: 0x00095AE0 File Offset: 0x00093CE0
		public bool ClearOptionValue<T>(EditorOptionKey<T> key)
		{
			return this.ClearOptionValue(key.Name);
		}

		// Token: 0x060023F9 RID: 9209 RVA: 0x00095AF0 File Offset: 0x00093CF0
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

		// Token: 0x060023FA RID: 9210 RVA: 0x00095B4B File Offset: 0x00093D4B
		public T GetOptionValue<T>(string optionId)
		{
			return (T)((object)this.GetOptionValue(optionId));
		}

		// Token: 0x060023FB RID: 9211 RVA: 0x00095B59 File Offset: 0x00093D59
		public T GetOptionValue<T>(EditorOptionKey<T> key)
		{
			return (T)((object)this.GetOptionValue(key.Name));
		}

		// Token: 0x060023FC RID: 9212 RVA: 0x00095B6D File Offset: 0x00093D6D
		public object GetOptionValue(string optionId)
		{
			if (optionId == null)
			{
				throw new ArgumentNullException("optionId");
			}
			return this.GetValueOrDefault(optionId);
		}

		// Token: 0x060023FD RID: 9213 RVA: 0x00095B84 File Offset: 0x00093D84
		public void SetOptionValue<T>(EditorOptionKey<T> key, T value)
		{
			this.SetOptionValue(key.Name, value);
		}

		// Token: 0x060023FE RID: 9214 RVA: 0x00095B9C File Offset: 0x00093D9C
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

		// Token: 0x04000DF4 RID: 3572
		private HexEditorOptions parent;

		// Token: 0x04000DF5 RID: 3573
		private readonly Dictionary<string, object> dict;

		// Token: 0x04000DF6 RID: 3574
		private readonly HexEditorOptionsFactoryServiceImpl service;

		// Token: 0x04000DF7 RID: 3575
		private readonly List<WeakReference> weakChildren;

		// Token: 0x04000DF8 RID: 3576
		private readonly IPropertyOwner scope;
	}
}
