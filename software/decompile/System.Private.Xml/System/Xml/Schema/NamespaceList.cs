using System;
using System.Collections;
using System.Text;

namespace System.Xml.Schema
{
	// Token: 0x0200032D RID: 813
	internal class NamespaceList
	{
		// Token: 0x0600206E RID: 8302 RVA: 0x000700C8 File Offset: 0x0006ECC8
		public NamespaceList()
		{
		}

		// Token: 0x0600206F RID: 8303 RVA: 0x001119CC File Offset: 0x001105CC
		public NamespaceList(string namespaces, string targetNamespace)
		{
			this._targetNamespace = targetNamespace;
			namespaces = namespaces.Trim();
			if (namespaces == "##any" || namespaces.Length == 0)
			{
				this._type = NamespaceList.ListType.Any;
				return;
			}
			if (namespaces == "##other")
			{
				this._type = NamespaceList.ListType.Other;
				return;
			}
			this._type = NamespaceList.ListType.Set;
			this._set = new Hashtable();
			string[] array = XmlConvert.SplitString(namespaces);
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] == "##local")
				{
					this._set[string.Empty] = string.Empty;
				}
				else if (array[i] == "##targetNamespace")
				{
					this._set[targetNamespace] = targetNamespace;
				}
				else
				{
					XmlConvert.ToUri(array[i]);
					this._set[array[i]] = array[i];
				}
			}
		}

		// Token: 0x06002070 RID: 8304 RVA: 0x00111AA8 File Offset: 0x001106A8
		public NamespaceList Clone()
		{
			NamespaceList namespaceList = (NamespaceList)base.MemberwiseClone();
			if (this._type == NamespaceList.ListType.Set)
			{
				namespaceList._set = (Hashtable)this._set.Clone();
			}
			return namespaceList;
		}

		// Token: 0x170009F6 RID: 2550
		// (get) Token: 0x06002071 RID: 8305 RVA: 0x00111AE1 File Offset: 0x001106E1
		public NamespaceList.ListType Type
		{
			get
			{
				return this._type;
			}
		}

		// Token: 0x170009F7 RID: 2551
		// (get) Token: 0x06002072 RID: 8306 RVA: 0x00111AE9 File Offset: 0x001106E9
		public string Excluded
		{
			get
			{
				return this._targetNamespace;
			}
		}

		// Token: 0x170009F8 RID: 2552
		// (get) Token: 0x06002073 RID: 8307 RVA: 0x00111AF4 File Offset: 0x001106F4
		public ICollection Enumerate
		{
			get
			{
				NamespaceList.ListType type = this._type;
				if (type > NamespaceList.ListType.Other && type == NamespaceList.ListType.Set)
				{
					return this._set.Keys;
				}
				throw new InvalidOperationException();
			}
		}

		// Token: 0x06002074 RID: 8308 RVA: 0x00111B24 File Offset: 0x00110724
		public virtual bool Allows(string ns)
		{
			switch (this._type)
			{
			case NamespaceList.ListType.Any:
				return true;
			case NamespaceList.ListType.Other:
				return ns != this._targetNamespace && ns.Length != 0;
			case NamespaceList.ListType.Set:
				return this._set[ns] != null;
			default:
				return false;
			}
		}

		// Token: 0x06002075 RID: 8309 RVA: 0x00111B79 File Offset: 0x00110779
		public bool Allows(XmlQualifiedName qname)
		{
			return this.Allows(qname.Namespace);
		}

		// Token: 0x06002076 RID: 8310 RVA: 0x00111B88 File Offset: 0x00110788
		public override string ToString()
		{
			switch (this._type)
			{
			case NamespaceList.ListType.Any:
				return "##any";
			case NamespaceList.ListType.Other:
				return "##other";
			case NamespaceList.ListType.Set:
			{
				StringBuilder stringBuilder = new StringBuilder();
				bool flag = true;
				foreach (object obj in this._set.Keys)
				{
					string text = (string)obj;
					if (flag)
					{
						flag = false;
					}
					else
					{
						stringBuilder.Append(' ');
					}
					if (text == this._targetNamespace)
					{
						stringBuilder.Append("##targetNamespace");
					}
					else if (text.Length == 0)
					{
						stringBuilder.Append("##local");
					}
					else
					{
						stringBuilder.Append(text);
					}
				}
				return stringBuilder.ToString();
			}
			default:
				return string.Empty;
			}
		}

		// Token: 0x06002077 RID: 8311 RVA: 0x00111C70 File Offset: 0x00110870
		public static bool IsSubset(NamespaceList sub, NamespaceList super)
		{
			if (super._type == NamespaceList.ListType.Any)
			{
				return true;
			}
			if (sub._type == NamespaceList.ListType.Other && super._type == NamespaceList.ListType.Other)
			{
				return super._targetNamespace == sub._targetNamespace;
			}
			if (sub._type != NamespaceList.ListType.Set)
			{
				return false;
			}
			if (super._type == NamespaceList.ListType.Other)
			{
				return !sub._set.Contains(super._targetNamespace);
			}
			foreach (object obj in sub._set.Keys)
			{
				string key = (string)obj;
				if (!super._set.Contains(key))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06002078 RID: 8312 RVA: 0x00111D34 File Offset: 0x00110934
		public static NamespaceList Union(NamespaceList o1, NamespaceList o2, bool v1Compat)
		{
			NamespaceList namespaceList = null;
			if (o1._type == NamespaceList.ListType.Any)
			{
				namespaceList = new NamespaceList();
			}
			else if (o2._type == NamespaceList.ListType.Any)
			{
				namespaceList = new NamespaceList();
			}
			else
			{
				if (o1._type == NamespaceList.ListType.Set && o2._type == NamespaceList.ListType.Set)
				{
					namespaceList = o1.Clone();
					using (IEnumerator enumerator = o2._set.Keys.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							object obj = enumerator.Current;
							string text = (string)obj;
							namespaceList._set[text] = text;
						}
						return namespaceList;
					}
				}
				if (o1._type == NamespaceList.ListType.Other && o2._type == NamespaceList.ListType.Other)
				{
					if (o1._targetNamespace == o2._targetNamespace)
					{
						namespaceList = o1.Clone();
					}
					else
					{
						namespaceList = new NamespaceList("##other", string.Empty);
					}
				}
				else if (o1._type == NamespaceList.ListType.Set && o2._type == NamespaceList.ListType.Other)
				{
					if (v1Compat)
					{
						if (o1._set.Contains(o2._targetNamespace))
						{
							namespaceList = new NamespaceList();
						}
						else
						{
							namespaceList = o2.Clone();
						}
					}
					else if (o2._targetNamespace != string.Empty)
					{
						namespaceList = o1.CompareSetToOther(o2);
					}
					else if (o1._set.Contains(string.Empty))
					{
						namespaceList = new NamespaceList();
					}
					else
					{
						namespaceList = new NamespaceList("##other", string.Empty);
					}
				}
				else if (o2._type == NamespaceList.ListType.Set && o1._type == NamespaceList.ListType.Other)
				{
					if (v1Compat)
					{
						if (o2._set.Contains(o2._targetNamespace))
						{
							namespaceList = new NamespaceList();
						}
						else
						{
							namespaceList = o1.Clone();
						}
					}
					else if (o1._targetNamespace != string.Empty)
					{
						namespaceList = o2.CompareSetToOther(o1);
					}
					else if (o2._set.Contains(string.Empty))
					{
						namespaceList = new NamespaceList();
					}
					else
					{
						namespaceList = new NamespaceList("##other", string.Empty);
					}
				}
			}
			return namespaceList;
		}

		// Token: 0x06002079 RID: 8313 RVA: 0x00111F34 File Offset: 0x00110B34
		private NamespaceList CompareSetToOther(NamespaceList other)
		{
			NamespaceList result;
			if (this._set.Contains(other._targetNamespace))
			{
				if (this._set.Contains(string.Empty))
				{
					result = new NamespaceList();
				}
				else
				{
					result = new NamespaceList("##other", string.Empty);
				}
			}
			else if (this._set.Contains(string.Empty))
			{
				result = null;
			}
			else
			{
				result = other.Clone();
			}
			return result;
		}

		// Token: 0x0600207A RID: 8314 RVA: 0x00111FA0 File Offset: 0x00110BA0
		public static NamespaceList Intersection(NamespaceList o1, NamespaceList o2, bool v1Compat)
		{
			NamespaceList namespaceList = null;
			if (o1._type == NamespaceList.ListType.Any)
			{
				namespaceList = o2.Clone();
			}
			else if (o2._type == NamespaceList.ListType.Any)
			{
				namespaceList = o1.Clone();
			}
			else if (o1._type == NamespaceList.ListType.Set && o2._type == NamespaceList.ListType.Other)
			{
				namespaceList = o1.Clone();
				namespaceList.RemoveNamespace(o2._targetNamespace);
				if (!v1Compat)
				{
					namespaceList.RemoveNamespace(string.Empty);
				}
			}
			else if (o1._type == NamespaceList.ListType.Other && o2._type == NamespaceList.ListType.Set)
			{
				namespaceList = o2.Clone();
				namespaceList.RemoveNamespace(o1._targetNamespace);
				if (!v1Compat)
				{
					namespaceList.RemoveNamespace(string.Empty);
				}
			}
			else
			{
				if (o1._type == NamespaceList.ListType.Set && o2._type == NamespaceList.ListType.Set)
				{
					namespaceList = o1.Clone();
					namespaceList = new NamespaceList();
					namespaceList._type = NamespaceList.ListType.Set;
					namespaceList._set = new Hashtable();
					using (IEnumerator enumerator = o1._set.Keys.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							object obj = enumerator.Current;
							string text = (string)obj;
							if (o2._set.Contains(text))
							{
								namespaceList._set.Add(text, text);
							}
						}
						return namespaceList;
					}
				}
				if (o1._type == NamespaceList.ListType.Other && o2._type == NamespaceList.ListType.Other)
				{
					if (o1._targetNamespace == o2._targetNamespace)
					{
						namespaceList = o1.Clone();
						return namespaceList;
					}
					if (!v1Compat)
					{
						if (o1._targetNamespace == string.Empty)
						{
							namespaceList = o2.Clone();
						}
						else if (o2._targetNamespace == string.Empty)
						{
							namespaceList = o1.Clone();
						}
					}
				}
			}
			return namespaceList;
		}

		// Token: 0x0600207B RID: 8315 RVA: 0x0011214C File Offset: 0x00110D4C
		private void RemoveNamespace(string tns)
		{
			if (this._set[tns] != null)
			{
				this._set.Remove(tns);
			}
		}

		// Token: 0x04001101 RID: 4353
		private NamespaceList.ListType _type;

		// Token: 0x04001102 RID: 4354
		private Hashtable _set;

		// Token: 0x04001103 RID: 4355
		private readonly string _targetNamespace;

		// Token: 0x0200032E RID: 814
		public enum ListType
		{
			// Token: 0x04001105 RID: 4357
			Any,
			// Token: 0x04001106 RID: 4358
			Other,
			// Token: 0x04001107 RID: 4359
			Set
		}
	}
}
