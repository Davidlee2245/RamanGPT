using System;
using System.Collections.Generic;
using System.Text;
using System.Xaml;
using System.Xaml.MS.Impl;

namespace MS.Internal.Xaml.Context
{
	// Token: 0x020000DA RID: 218
	internal class NameFixupGraph
	{
		// Token: 0x060009A6 RID: 2470 RVA: 0x0003AA78 File Offset: 0x00039878
		public NameFixupGraph()
		{
			ReferenceEqualityComparer instance = ReferenceEqualityComparer.Instance;
			this._dependenciesByChildObject = new Dictionary<object, NameFixupToken>(instance);
			this._dependenciesByName = new Dictionary<string, FrugalObjectList<NameFixupToken>>(StringComparer.Ordinal);
			this._dependenciesByParentObject = new Dictionary<object, FrugalObjectList<NameFixupToken>>(instance);
			this._resolvedTokensPendingProcessing = new Queue<NameFixupToken>();
			this._uninitializedObjectsAtParseEnd = new HashSet<object>(instance);
		}

		// Token: 0x060009A7 RID: 2471 RVA: 0x0003AAD0 File Offset: 0x000398D0
		public void AddDependency(NameFixupToken fixupToken)
		{
			if (fixupToken.Target.Property == null)
			{
				this._deferredRootProvideValue = fixupToken;
				return;
			}
			object instance = fixupToken.Target.Instance;
			NameFixupGraph.AddToMultiDict<object>(this._dependenciesByParentObject, instance, fixupToken);
			if (fixupToken.ReferencedObject != null)
			{
				this._dependenciesByChildObject.Add(fixupToken.ReferencedObject, fixupToken);
				return;
			}
			foreach (string key in fixupToken.NeededNames)
			{
				NameFixupGraph.AddToMultiDict<string>(this._dependenciesByName, key, fixupToken);
			}
		}

		// Token: 0x060009A8 RID: 2472 RVA: 0x0003AB78 File Offset: 0x00039978
		public bool HasUnresolvedChildren(object parent)
		{
			return parent != null && this._dependenciesByParentObject.ContainsKey(parent);
		}

		// Token: 0x060009A9 RID: 2473 RVA: 0x0003AB8C File Offset: 0x0003998C
		public bool HasUnresolvedOrPendingChildren(object instance)
		{
			if (this.HasUnresolvedChildren(instance))
			{
				return true;
			}
			using (Queue<NameFixupToken>.Enumerator enumerator = this._resolvedTokensPendingProcessing.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.Target.Instance == instance)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x060009AA RID: 2474 RVA: 0x0003ABF8 File Offset: 0x000399F8
		public bool WasUninitializedAtEndOfParse(object instance)
		{
			return this._uninitializedObjectsAtParseEnd.Contains(instance);
		}

		// Token: 0x060009AB RID: 2475 RVA: 0x0003AC08 File Offset: 0x00039A08
		public void GetDependentNames(object instance, List<string> result)
		{
			FrugalObjectList<NameFixupToken> frugalObjectList;
			if (!this._dependenciesByParentObject.TryGetValue(instance, out frugalObjectList))
			{
				return;
			}
			for (int i = 0; i < frugalObjectList.Count; i++)
			{
				NameFixupToken nameFixupToken = frugalObjectList[i];
				if (nameFixupToken.FixupType == FixupType.MarkupExtensionFirstRun || nameFixupToken.FixupType == FixupType.UnresolvedChildren)
				{
					this.GetDependentNames(nameFixupToken.ReferencedObject, result);
				}
				else if (nameFixupToken.NeededNames != null)
				{
					foreach (string item in nameFixupToken.NeededNames)
					{
						if (!result.Contains(item))
						{
							result.Add(item);
						}
					}
				}
			}
		}

		// Token: 0x060009AC RID: 2476 RVA: 0x0003ACBC File Offset: 0x00039ABC
		public void ResolveDependenciesTo(object instance, string name)
		{
			NameFixupToken nameFixupToken = null;
			if (instance != null && this._dependenciesByChildObject.TryGetValue(instance, out nameFixupToken))
			{
				this._dependenciesByChildObject.Remove(instance);
				this.RemoveTokenByParent(nameFixupToken);
				this._resolvedTokensPendingProcessing.Enqueue(nameFixupToken);
			}
			FrugalObjectList<NameFixupToken> frugalObjectList;
			if (name != null && this._dependenciesByName.TryGetValue(name, out frugalObjectList))
			{
				int i = 0;
				while (i < frugalObjectList.Count)
				{
					nameFixupToken = frugalObjectList[i];
					object obj = nameFixupToken.ResolveName(name);
					if (instance != obj)
					{
						i++;
					}
					else
					{
						if (nameFixupToken.CanAssignDirectly)
						{
							nameFixupToken.ReferencedObject = instance;
						}
						nameFixupToken.NeededNames.Remove(name);
						frugalObjectList.RemoveAt(i);
						if (frugalObjectList.Count == 0)
						{
							this._dependenciesByName.Remove(name);
						}
						if (nameFixupToken.NeededNames.Count == 0)
						{
							this.RemoveTokenByParent(nameFixupToken);
							this._resolvedTokensPendingProcessing.Enqueue(nameFixupToken);
						}
					}
				}
			}
		}

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x060009AD RID: 2477 RVA: 0x0003AD93 File Offset: 0x00039B93
		public bool HasResolvedTokensPendingProcessing
		{
			get
			{
				return this._resolvedTokensPendingProcessing.Count > 0;
			}
		}

		// Token: 0x060009AE RID: 2478 RVA: 0x0003ADA3 File Offset: 0x00039BA3
		public NameFixupToken GetNextResolvedTokenPendingProcessing()
		{
			return this._resolvedTokensPendingProcessing.Dequeue();
		}

		// Token: 0x060009AF RID: 2479 RVA: 0x0003ADB0 File Offset: 0x00039BB0
		public void IsOffTheStack(object instance, string name, int lineNumber, int linePosition)
		{
			FrugalObjectList<NameFixupToken> frugalObjectList;
			if (this._dependenciesByParentObject.TryGetValue(instance, out frugalObjectList))
			{
				for (int i = 0; i < frugalObjectList.Count; i++)
				{
					frugalObjectList[i].Target.InstanceIsOnTheStack = false;
					frugalObjectList[i].Target.InstanceName = name;
					frugalObjectList[i].Target.EndInstanceLineNumber = lineNumber;
					frugalObjectList[i].Target.EndInstanceLinePosition = linePosition;
				}
			}
		}

		// Token: 0x060009B0 RID: 2480 RVA: 0x0003AE28 File Offset: 0x00039C28
		public void AddEndOfParseDependency(object childThatHasUnresolvedChildren, FixupTarget parentObject)
		{
			NameFixupToken nameFixupToken = new NameFixupToken();
			nameFixupToken.Target = parentObject;
			nameFixupToken.FixupType = FixupType.UnresolvedChildren;
			nameFixupToken.ReferencedObject = childThatHasUnresolvedChildren;
			NameFixupGraph.AddToMultiDict<object>(this._dependenciesByParentObject, parentObject.Instance, nameFixupToken);
		}

		// Token: 0x060009B1 RID: 2481 RVA: 0x0003AE62 File Offset: 0x00039C62
		public IEnumerable<NameFixupToken> GetRemainingSimpleFixups()
		{
			foreach (object item in this._dependenciesByParentObject.Keys)
			{
				this._uninitializedObjectsAtParseEnd.Add(item);
			}
			List<string> list = new List<string>(this._dependenciesByName.Keys);
			foreach (string name in list)
			{
				FrugalObjectList<NameFixupToken> dependencies = this._dependenciesByName[name];
				int i = 0;
				while (i < dependencies.Count)
				{
					NameFixupToken nameFixupToken = dependencies[i];
					if (!nameFixupToken.CanAssignDirectly)
					{
						int num = i;
						i = num + 1;
					}
					else
					{
						dependencies.RemoveAt(i);
						if (dependencies.Count == 0)
						{
							this._dependenciesByName.Remove(name);
						}
						this.RemoveTokenByParent(nameFixupToken);
						yield return nameFixupToken;
					}
				}
				dependencies = null;
				name = null;
			}
			List<string>.Enumerator enumerator2 = default(List<string>.Enumerator);
			yield break;
			yield break;
		}

		// Token: 0x060009B2 RID: 2482 RVA: 0x0003AE72 File Offset: 0x00039C72
		public IEnumerable<NameFixupToken> GetRemainingReparses()
		{
			List<object> list = new List<object>(this._dependenciesByParentObject.Keys);
			foreach (object parentObj in list)
			{
				FrugalObjectList<NameFixupToken> dependencies = this._dependenciesByParentObject[parentObj];
				int i = 0;
				while (i < dependencies.Count)
				{
					NameFixupToken nameFixupToken = dependencies[i];
					if (nameFixupToken.FixupType == FixupType.MarkupExtensionFirstRun || nameFixupToken.FixupType == FixupType.UnresolvedChildren)
					{
						int num = i;
						i = num + 1;
					}
					else
					{
						dependencies.RemoveAt(i);
						if (dependencies.Count == 0)
						{
							this._dependenciesByParentObject.Remove(parentObj);
						}
						foreach (string key in nameFixupToken.NeededNames)
						{
							FrugalObjectList<NameFixupToken> frugalObjectList = this._dependenciesByName[key];
							if (frugalObjectList.Count == 1)
							{
								frugalObjectList.Remove(nameFixupToken);
							}
							else
							{
								this._dependenciesByName.Remove(key);
							}
						}
						yield return nameFixupToken;
					}
				}
				dependencies = null;
				parentObj = null;
			}
			List<object>.Enumerator enumerator = default(List<object>.Enumerator);
			yield break;
			yield break;
		}

		// Token: 0x060009B3 RID: 2483 RVA: 0x0003AE82 File Offset: 0x00039C82
		public IEnumerable<NameFixupToken> GetRemainingObjectDependencies()
		{
			List<NameFixupToken> markupExtensionTokens = new List<NameFixupToken>();
			using (Dictionary<object, NameFixupToken>.ValueCollection.Enumerator enumerator = this._dependenciesByChildObject.Values.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					NameFixupToken nameFixupToken = enumerator.Current;
					if (nameFixupToken.FixupType == FixupType.MarkupExtensionFirstRun)
					{
						markupExtensionTokens.Add(nameFixupToken);
					}
				}
				goto IL_177;
			}
			IL_83:
			bool flag = false;
			int i = 0;
			while (i < markupExtensionTokens.Count)
			{
				NameFixupToken inEdge = markupExtensionTokens[i];
				List<NameFixupToken> dependencies = new List<NameFixupToken>();
				if (!this.FindDependencies(inEdge, dependencies))
				{
					int num = i;
					i = num + 1;
				}
				else
				{
					int num;
					for (int j = dependencies.Count - 1; j >= 0; j = num - 1)
					{
						NameFixupToken nameFixupToken2 = dependencies[j];
						this.RemoveTokenByParent(nameFixupToken2);
						yield return nameFixupToken2;
						num = j;
					}
					flag = true;
					markupExtensionTokens.RemoveAt(i);
					dependencies = null;
				}
			}
			if (!flag)
			{
				NameFixupGraph.ThrowProvideValueCycle(markupExtensionTokens);
			}
			IL_177:
			if (markupExtensionTokens.Count <= 0)
			{
				while (this._dependenciesByParentObject.Count > 0)
				{
					FrugalObjectList<NameFixupToken> startNodeOutEdges = null;
					using (Dictionary<object, FrugalObjectList<NameFixupToken>>.ValueCollection.Enumerator enumerator2 = this._dependenciesByParentObject.Values.GetEnumerator())
					{
						if (enumerator2.MoveNext())
						{
							FrugalObjectList<NameFixupToken> frugalObjectList = enumerator2.Current;
							startNodeOutEdges = frugalObjectList;
						}
					}
					int num;
					for (i = 0; i < startNodeOutEdges.Count; i = num + 1)
					{
						List<NameFixupToken> dependencies = new List<NameFixupToken>();
						this.FindDependencies(startNodeOutEdges[i], dependencies);
						for (int j = dependencies.Count - 1; j >= 0; j = num - 1)
						{
							NameFixupToken nameFixupToken3 = dependencies[j];
							this.RemoveTokenByParent(nameFixupToken3);
							yield return nameFixupToken3;
							num = j;
						}
						dependencies = null;
						num = i;
					}
					startNodeOutEdges = null;
				}
				if (this._deferredRootProvideValue != null)
				{
					yield return this._deferredRootProvideValue;
				}
				yield break;
			}
			goto IL_83;
		}

		// Token: 0x060009B4 RID: 2484 RVA: 0x0003AE94 File Offset: 0x00039C94
		private bool FindDependencies(NameFixupToken inEdge, List<NameFixupToken> alreadyTraversed)
		{
			if (alreadyTraversed.Contains(inEdge))
			{
				return true;
			}
			alreadyTraversed.Add(inEdge);
			FrugalObjectList<NameFixupToken> frugalObjectList;
			if (inEdge.ReferencedObject == null || !this._dependenciesByParentObject.TryGetValue(inEdge.ReferencedObject, out frugalObjectList))
			{
				return true;
			}
			for (int i = 0; i < frugalObjectList.Count; i++)
			{
				NameFixupToken nameFixupToken = frugalObjectList[i];
				if (nameFixupToken.FixupType == FixupType.MarkupExtensionFirstRun)
				{
					return false;
				}
				if (!this.FindDependencies(nameFixupToken, alreadyTraversed))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060009B5 RID: 2485 RVA: 0x0003AF04 File Offset: 0x00039D04
		private void RemoveTokenByParent(NameFixupToken token)
		{
			object instance = token.Target.Instance;
			FrugalObjectList<NameFixupToken> frugalObjectList = this._dependenciesByParentObject[instance];
			if (frugalObjectList.Count == 1)
			{
				this._dependenciesByParentObject.Remove(instance);
				return;
			}
			frugalObjectList.Remove(token);
		}

		// Token: 0x060009B6 RID: 2486 RVA: 0x0003AF4C File Offset: 0x00039D4C
		private static void AddToMultiDict<TKey>(Dictionary<TKey, FrugalObjectList<NameFixupToken>> dict, TKey key, NameFixupToken value)
		{
			FrugalObjectList<NameFixupToken> frugalObjectList;
			if (!dict.TryGetValue(key, out frugalObjectList))
			{
				frugalObjectList = new FrugalObjectList<NameFixupToken>(1);
				dict.Add(key, frugalObjectList);
			}
			frugalObjectList.Add(value);
		}

		// Token: 0x060009B7 RID: 2487 RVA: 0x0003AF7C File Offset: 0x00039D7C
		private static void ThrowProvideValueCycle(IEnumerable<NameFixupToken> markupExtensionTokens)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(SR.Get("ProvideValueCycle"));
			foreach (NameFixupToken nameFixupToken in markupExtensionTokens)
			{
				stringBuilder.AppendLine();
				string text = nameFixupToken.ReferencedObject.ToString();
				if (nameFixupToken.LineNumber != 0)
				{
					if (nameFixupToken.LinePosition != 0)
					{
						stringBuilder.Append(SR.Get("LineNumberAndPosition", new object[]
						{
							text,
							nameFixupToken.LineNumber,
							nameFixupToken.LinePosition
						}));
					}
					else
					{
						stringBuilder.Append(SR.Get("LineNumberOnly", new object[]
						{
							text,
							nameFixupToken.LineNumber
						}));
					}
				}
				else
				{
					stringBuilder.Append(text);
				}
			}
			throw new XamlObjectWriterException(stringBuilder.ToString());
		}

		// Token: 0x040004A1 RID: 1185
		private Dictionary<object, FrugalObjectList<NameFixupToken>> _dependenciesByParentObject;

		// Token: 0x040004A2 RID: 1186
		private Dictionary<object, NameFixupToken> _dependenciesByChildObject;

		// Token: 0x040004A3 RID: 1187
		private Dictionary<string, FrugalObjectList<NameFixupToken>> _dependenciesByName;

		// Token: 0x040004A4 RID: 1188
		private Queue<NameFixupToken> _resolvedTokensPendingProcessing;

		// Token: 0x040004A5 RID: 1189
		private NameFixupToken _deferredRootProvideValue;

		// Token: 0x040004A6 RID: 1190
		private HashSet<object> _uninitializedObjectsAtParseEnd;
	}
}
