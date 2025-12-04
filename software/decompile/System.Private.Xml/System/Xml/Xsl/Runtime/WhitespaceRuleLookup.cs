using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Xsl.Qil;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x020004F8 RID: 1272
	internal class WhitespaceRuleLookup
	{
		// Token: 0x060031F2 RID: 12786 RVA: 0x0016F15B File Offset: 0x0016DD5B
		public WhitespaceRuleLookup()
		{
			this._qnames = new Hashtable();
			this._wildcards = new ArrayList();
		}

		// Token: 0x060031F3 RID: 12787 RVA: 0x0016F17C File Offset: 0x0016DD7C
		public WhitespaceRuleLookup(IList<WhitespaceRule> rules) : this()
		{
			for (int i = rules.Count - 1; i >= 0; i--)
			{
				WhitespaceRule whitespaceRule = rules[i];
				WhitespaceRuleLookup.InternalWhitespaceRule internalWhitespaceRule = new WhitespaceRuleLookup.InternalWhitespaceRule(whitespaceRule.LocalName, whitespaceRule.NamespaceName, whitespaceRule.PreserveSpace, -i);
				if (whitespaceRule.LocalName == null || whitespaceRule.NamespaceName == null)
				{
					this._wildcards.Add(internalWhitespaceRule);
				}
				else
				{
					this._qnames[internalWhitespaceRule] = internalWhitespaceRule;
				}
			}
			this._ruleTemp = new WhitespaceRuleLookup.InternalWhitespaceRule();
		}

		// Token: 0x060031F4 RID: 12788 RVA: 0x0016F1FC File Offset: 0x0016DDFC
		public void Atomize(XmlNameTable nameTable)
		{
			if (nameTable != this._nameTable)
			{
				this._nameTable = nameTable;
				foreach (object obj in this._qnames.Values)
				{
					WhitespaceRuleLookup.InternalWhitespaceRule internalWhitespaceRule = (WhitespaceRuleLookup.InternalWhitespaceRule)obj;
					internalWhitespaceRule.Atomize(nameTable);
				}
				foreach (object obj2 in this._wildcards)
				{
					WhitespaceRuleLookup.InternalWhitespaceRule internalWhitespaceRule2 = (WhitespaceRuleLookup.InternalWhitespaceRule)obj2;
					internalWhitespaceRule2.Atomize(nameTable);
				}
			}
		}

		// Token: 0x060031F5 RID: 12789 RVA: 0x0016F2B8 File Offset: 0x0016DEB8
		public bool ShouldStripSpace(string localName, string namespaceName)
		{
			this._ruleTemp.Init(localName, namespaceName, false, 0);
			WhitespaceRuleLookup.InternalWhitespaceRule internalWhitespaceRule = this._qnames[this._ruleTemp] as WhitespaceRuleLookup.InternalWhitespaceRule;
			int count = this._wildcards.Count;
			while (count-- != 0)
			{
				WhitespaceRuleLookup.InternalWhitespaceRule internalWhitespaceRule2 = this._wildcards[count] as WhitespaceRuleLookup.InternalWhitespaceRule;
				if (internalWhitespaceRule != null)
				{
					if (internalWhitespaceRule.Priority > internalWhitespaceRule2.Priority)
					{
						return !internalWhitespaceRule.PreserveSpace;
					}
					if (internalWhitespaceRule.PreserveSpace == internalWhitespaceRule2.PreserveSpace)
					{
						continue;
					}
				}
				if ((internalWhitespaceRule2.LocalName == null || internalWhitespaceRule2.LocalName == localName) && (internalWhitespaceRule2.NamespaceName == null || internalWhitespaceRule2.NamespaceName == namespaceName))
				{
					return !internalWhitespaceRule2.PreserveSpace;
				}
			}
			return internalWhitespaceRule != null && !internalWhitespaceRule.PreserveSpace;
		}

		// Token: 0x04001C83 RID: 7299
		private readonly Hashtable _qnames;

		// Token: 0x04001C84 RID: 7300
		private readonly ArrayList _wildcards;

		// Token: 0x04001C85 RID: 7301
		private readonly WhitespaceRuleLookup.InternalWhitespaceRule _ruleTemp;

		// Token: 0x04001C86 RID: 7302
		private XmlNameTable _nameTable;

		// Token: 0x020004F9 RID: 1273
		private class InternalWhitespaceRule : WhitespaceRule
		{
			// Token: 0x060031F6 RID: 12790 RVA: 0x0016F375 File Offset: 0x0016DF75
			public InternalWhitespaceRule()
			{
			}

			// Token: 0x060031F7 RID: 12791 RVA: 0x0016F37D File Offset: 0x0016DF7D
			public InternalWhitespaceRule(string localName, string namespaceName, bool preserveSpace, int priority)
			{
				this.Init(localName, namespaceName, preserveSpace, priority);
			}

			// Token: 0x060031F8 RID: 12792 RVA: 0x0016F390 File Offset: 0x0016DF90
			public void Init(string localName, string namespaceName, bool preserveSpace, int priority)
			{
				base.Init(localName, namespaceName, preserveSpace);
				this._priority = priority;
				if (localName != null && namespaceName != null)
				{
					this._hashCode = localName.GetHashCode();
				}
			}

			// Token: 0x060031F9 RID: 12793 RVA: 0x0016F3B5 File Offset: 0x0016DFB5
			public void Atomize(XmlNameTable nameTable)
			{
				if (base.LocalName != null)
				{
					base.LocalName = nameTable.Add(base.LocalName);
				}
				if (base.NamespaceName != null)
				{
					base.NamespaceName = nameTable.Add(base.NamespaceName);
				}
			}

			// Token: 0x17000D79 RID: 3449
			// (get) Token: 0x060031FA RID: 12794 RVA: 0x0016F3EB File Offset: 0x0016DFEB
			public int Priority
			{
				get
				{
					return this._priority;
				}
			}

			// Token: 0x060031FB RID: 12795 RVA: 0x0016F3F3 File Offset: 0x0016DFF3
			public override int GetHashCode()
			{
				return this._hashCode;
			}

			// Token: 0x060031FC RID: 12796 RVA: 0x0016F3FC File Offset: 0x0016DFFC
			public override bool Equals(object obj)
			{
				WhitespaceRuleLookup.InternalWhitespaceRule internalWhitespaceRule = obj as WhitespaceRuleLookup.InternalWhitespaceRule;
				return base.LocalName == internalWhitespaceRule.LocalName && base.NamespaceName == internalWhitespaceRule.NamespaceName;
			}

			// Token: 0x04001C87 RID: 7303
			private int _priority;

			// Token: 0x04001C88 RID: 7304
			private int _hashCode;
		}
	}
}
