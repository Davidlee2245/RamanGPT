using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Xml.XPath;
using System.Xml.Xsl.Runtime;
using MS.Internal.Xml.XPath;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x0200048E RID: 1166
	internal class RootAction : TemplateBaseAction
	{
		// Token: 0x17000D17 RID: 3351
		// (get) Token: 0x06002FB5 RID: 12213 RVA: 0x00164B84 File Offset: 0x00163784
		internal XsltOutput Output
		{
			get
			{
				if (this._output == null)
				{
					this._output = new XsltOutput();
				}
				return this._output;
			}
		}

		// Token: 0x06002FB6 RID: 12214 RVA: 0x00164B9F File Offset: 0x0016379F
		internal override void Compile(Compiler compiler)
		{
			base.CompileDocument(compiler, false);
		}

		// Token: 0x06002FB7 RID: 12215 RVA: 0x00164BA9 File Offset: 0x001637A9
		internal void InsertKey(XmlQualifiedName name, int MatchKey, int UseKey)
		{
			if (this._keyList == null)
			{
				this._keyList = new List<Key>();
			}
			this._keyList.Add(new Key(name, MatchKey, UseKey));
		}

		// Token: 0x06002FB8 RID: 12216 RVA: 0x00164BD4 File Offset: 0x001637D4
		internal AttributeSetAction GetAttributeSet(XmlQualifiedName name)
		{
			AttributeSetAction attributeSetAction = (AttributeSetAction)this._attributeSetTable[name];
			if (attributeSetAction == null)
			{
				throw XsltException.Create(SR.Xslt_NoAttributeSet, new string[]
				{
					name.ToString()
				});
			}
			return attributeSetAction;
		}

		// Token: 0x06002FB9 RID: 12217 RVA: 0x00164C14 File Offset: 0x00163814
		public void PorcessAttributeSets(Stylesheet rootStylesheet)
		{
			this.MirgeAttributeSets(rootStylesheet);
			foreach (object obj in this._attributeSetTable.Values)
			{
				AttributeSetAction attributeSetAction = (AttributeSetAction)obj;
				if (attributeSetAction.containedActions != null)
				{
					attributeSetAction.containedActions.Reverse();
				}
			}
			this.CheckAttributeSets_RecurceInList(new Hashtable(), this._attributeSetTable.Keys);
		}

		// Token: 0x06002FBA RID: 12218 RVA: 0x00164C9C File Offset: 0x0016389C
		private void MirgeAttributeSets(Stylesheet stylesheet)
		{
			if (stylesheet.AttributeSetTable != null)
			{
				foreach (object obj in stylesheet.AttributeSetTable.Values)
				{
					AttributeSetAction attributeSetAction = (AttributeSetAction)obj;
					ArrayList containedActions = attributeSetAction.containedActions;
					AttributeSetAction attributeSetAction2 = (AttributeSetAction)this._attributeSetTable[attributeSetAction.Name];
					if (attributeSetAction2 == null)
					{
						attributeSetAction2 = new AttributeSetAction();
						attributeSetAction2.name = attributeSetAction.Name;
						attributeSetAction2.containedActions = new ArrayList();
						this._attributeSetTable[attributeSetAction.Name] = attributeSetAction2;
					}
					ArrayList containedActions2 = attributeSetAction2.containedActions;
					if (containedActions != null)
					{
						int num = containedActions.Count - 1;
						while (0 <= num)
						{
							containedActions2.Add(containedActions[num]);
							num--;
						}
					}
				}
			}
			foreach (object obj2 in stylesheet.Imports)
			{
				Stylesheet stylesheet2 = (Stylesheet)obj2;
				this.MirgeAttributeSets(stylesheet2);
			}
		}

		// Token: 0x06002FBB RID: 12219 RVA: 0x00164DDC File Offset: 0x001639DC
		private void CheckAttributeSets_RecurceInList(Hashtable markTable, ICollection setQNames)
		{
			foreach (object obj in setQNames)
			{
				XmlQualifiedName xmlQualifiedName = (XmlQualifiedName)obj;
				object obj2 = markTable[xmlQualifiedName];
				if (obj2 == "P")
				{
					throw XsltException.Create(SR.Xslt_CircularAttributeSet, new string[]
					{
						xmlQualifiedName.ToString()
					});
				}
				if (obj2 != "D")
				{
					markTable[xmlQualifiedName] = "P";
					this.CheckAttributeSets_RecurceInContainer(markTable, this.GetAttributeSet(xmlQualifiedName));
					markTable[xmlQualifiedName] = "D";
				}
			}
		}

		// Token: 0x06002FBC RID: 12220 RVA: 0x00164E84 File Offset: 0x00163A84
		private void CheckAttributeSets_RecurceInContainer(Hashtable markTable, ContainerAction container)
		{
			if (container.containedActions == null)
			{
				return;
			}
			foreach (object obj in container.containedActions)
			{
				Action action = (Action)obj;
				if (action is UseAttributeSetsAction)
				{
					this.CheckAttributeSets_RecurceInList(markTable, ((UseAttributeSetsAction)action).UsedSets);
				}
				else if (action is ContainerAction)
				{
					this.CheckAttributeSets_RecurceInContainer(markTable, (ContainerAction)action);
				}
			}
		}

		// Token: 0x06002FBD RID: 12221 RVA: 0x00164F10 File Offset: 0x00163B10
		internal void AddDecimalFormat(XmlQualifiedName name, DecimalFormat formatinfo)
		{
			DecimalFormat decimalFormat = (DecimalFormat)this._decimalFormatTable[name];
			if (decimalFormat != null)
			{
				NumberFormatInfo info = decimalFormat.info;
				NumberFormatInfo info2 = formatinfo.info;
				if (info.NumberDecimalSeparator != info2.NumberDecimalSeparator || info.NumberGroupSeparator != info2.NumberGroupSeparator || info.PositiveInfinitySymbol != info2.PositiveInfinitySymbol || info.NegativeSign != info2.NegativeSign || info.NaNSymbol != info2.NaNSymbol || info.PercentSymbol != info2.PercentSymbol || info.PerMilleSymbol != info2.PerMilleSymbol || decimalFormat.zeroDigit != formatinfo.zeroDigit || decimalFormat.digit != formatinfo.digit || decimalFormat.patternSeparator != formatinfo.patternSeparator)
				{
					throw XsltException.Create(SR.Xslt_DupDecimalFormat, new string[]
					{
						name.ToString()
					});
				}
			}
			this._decimalFormatTable[name] = formatinfo;
		}

		// Token: 0x06002FBE RID: 12222 RVA: 0x0016501F File Offset: 0x00163C1F
		internal DecimalFormat GetDecimalFormat(XmlQualifiedName name)
		{
			return this._decimalFormatTable[name] as DecimalFormat;
		}

		// Token: 0x17000D18 RID: 3352
		// (get) Token: 0x06002FBF RID: 12223 RVA: 0x00165032 File Offset: 0x00163C32
		internal List<Key> KeyList
		{
			get
			{
				return this._keyList;
			}
		}

		// Token: 0x06002FC0 RID: 12224 RVA: 0x0016503C File Offset: 0x00163C3C
		internal override void Execute(Processor processor, ActionFrame frame)
		{
			switch (frame.State)
			{
			case 0:
			{
				frame.AllocateVariables(this.variableCount);
				XPathNavigator xpathNavigator = processor.Document.Clone();
				xpathNavigator.MoveToRoot();
				frame.InitNodeSet(new XPathSingletonIterator(xpathNavigator));
				if (this.containedActions != null && this.containedActions.Count > 0)
				{
					processor.PushActionFrame(frame);
				}
				frame.State = 2;
				return;
			}
			case 1:
				break;
			case 2:
				frame.NextNode(processor);
				if (processor.Debugger != null)
				{
					processor.PopDebuggerStack();
				}
				processor.PushTemplateLookup(frame.NodeSet, null, null);
				frame.State = 3;
				return;
			case 3:
				frame.Finished();
				break;
			default:
				return;
			}
		}

		// Token: 0x04001A7B RID: 6779
		private readonly Hashtable _attributeSetTable = new Hashtable();

		// Token: 0x04001A7C RID: 6780
		private readonly Hashtable _decimalFormatTable = new Hashtable();

		// Token: 0x04001A7D RID: 6781
		private List<Key> _keyList;

		// Token: 0x04001A7E RID: 6782
		private XsltOutput _output;

		// Token: 0x04001A7F RID: 6783
		public Stylesheet builtInSheet;
	}
}
