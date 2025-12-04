using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace MS.Internal
{
	// Token: 0x020000D9 RID: 217
	internal class DeferredElementTreeState
	{
		// Token: 0x0600049F RID: 1183 RVA: 0x00090992 File Offset: 0x0008EF92
		public void SetCoreParent(DependencyObject element, DependencyObject parent)
		{
			if (!this._oldCoreParents.ContainsKey(element))
			{
				this._oldCoreParents[element] = parent;
			}
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x000909B0 File Offset: 0x0008EFB0
		public static DependencyObject GetCoreParent(DependencyObject element, DeferredElementTreeState treeState)
		{
			DependencyObject result = null;
			if (treeState != null && treeState._oldCoreParents.ContainsKey(element))
			{
				result = treeState._oldCoreParents[element];
			}
			else
			{
				Visual visual = element as Visual;
				if (visual != null)
				{
					result = VisualTreeHelper.GetParent(visual);
				}
				else
				{
					ContentElement contentElement = element as ContentElement;
					if (contentElement != null)
					{
						result = ContentOperations.GetParent(contentElement);
					}
					else
					{
						Visual3D visual3D = element as Visual3D;
						if (visual3D != null)
						{
							result = VisualTreeHelper.GetParent(visual3D);
						}
					}
				}
			}
			return result;
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x00090A18 File Offset: 0x0008F018
		public static DependencyObject GetInputElementParent(DependencyObject element, DeferredElementTreeState treeState)
		{
			DependencyObject dependencyObject = element;
			do
			{
				dependencyObject = DeferredElementTreeState.GetCoreParent(dependencyObject, treeState);
			}
			while (dependencyObject != null && !InputElement.IsValid(dependencyObject));
			return dependencyObject;
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x00090A3B File Offset: 0x0008F03B
		public void SetLogicalParent(DependencyObject element, DependencyObject parent)
		{
			if (!this._oldLogicalParents.ContainsKey(element))
			{
				this._oldLogicalParents[element] = parent;
			}
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x00090A58 File Offset: 0x0008F058
		public static DependencyObject GetLogicalParent(DependencyObject element, DeferredElementTreeState treeState)
		{
			DependencyObject result = null;
			if (treeState != null && treeState._oldLogicalParents.ContainsKey(element))
			{
				result = treeState._oldLogicalParents[element];
			}
			else
			{
				UIElement uielement = element as UIElement;
				if (uielement != null)
				{
					result = uielement.GetUIParentCore();
				}
				ContentElement contentElement = element as ContentElement;
				if (contentElement != null)
				{
					result = contentElement.GetUIParentCore();
				}
			}
			return result;
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x00090AAA File Offset: 0x0008F0AA
		public void Clear()
		{
			this._oldCoreParents.Clear();
			this._oldLogicalParents.Clear();
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x060004A5 RID: 1189 RVA: 0x00090AC2 File Offset: 0x0008F0C2
		public bool IsEmpty
		{
			get
			{
				return this._oldCoreParents.Count == 0 && this._oldLogicalParents.Count == 0;
			}
		}

		// Token: 0x04000555 RID: 1365
		private Dictionary<DependencyObject, DependencyObject> _oldCoreParents = new Dictionary<DependencyObject, DependencyObject>();

		// Token: 0x04000556 RID: 1366
		private Dictionary<DependencyObject, DependencyObject> _oldLogicalParents = new Dictionary<DependencyObject, DependencyObject>();
	}
}
