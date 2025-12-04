using System;
using System.Globalization;
using System.Xml.XPath;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x02000490 RID: 1168
	internal class SortAction : CompiledAction
	{
		// Token: 0x06002FE2 RID: 12258 RVA: 0x00165EC0 File Offset: 0x00164AC0
		private string ParseLang(string value)
		{
			if (value == null)
			{
				return null;
			}
			CultureInfo cultureInfo = new CultureInfo(value);
			if (XmlComplianceUtil.IsValidLanguageID(value.ToCharArray(), 0, value.Length) || (value.Length != 0 && cultureInfo != null))
			{
				return value;
			}
			if (this._forwardCompatibility)
			{
				return null;
			}
			throw XsltException.Create(SR.Xslt_InvalidAttrValue, new string[]
			{
				"lang",
				value
			});
		}

		// Token: 0x06002FE3 RID: 12259 RVA: 0x00165F20 File Offset: 0x00164B20
		private XmlDataType ParseDataType(string value, InputScopeManager manager)
		{
			if (value == null)
			{
				return XmlDataType.Text;
			}
			if (value == "text")
			{
				return XmlDataType.Text;
			}
			if (value == "number")
			{
				return XmlDataType.Number;
			}
			string text;
			string text2;
			PrefixQName.ParseQualifiedName(value, out text, out text2);
			manager.ResolveXmlNamespace(text);
			if (text.Length == 0 && !this._forwardCompatibility)
			{
				throw XsltException.Create(SR.Xslt_InvalidAttrValue, new string[]
				{
					"data-type",
					value
				});
			}
			return XmlDataType.Text;
		}

		// Token: 0x06002FE4 RID: 12260 RVA: 0x00165F90 File Offset: 0x00164B90
		private XmlSortOrder ParseOrder(string value)
		{
			if (value == null)
			{
				return XmlSortOrder.Ascending;
			}
			if (value == "ascending")
			{
				return XmlSortOrder.Ascending;
			}
			if (value == "descending")
			{
				return XmlSortOrder.Descending;
			}
			if (this._forwardCompatibility)
			{
				return XmlSortOrder.Ascending;
			}
			throw XsltException.Create(SR.Xslt_InvalidAttrValue, new string[]
			{
				"order",
				value
			});
		}

		// Token: 0x06002FE5 RID: 12261 RVA: 0x00165FE8 File Offset: 0x00164BE8
		private XmlCaseOrder ParseCaseOrder(string value)
		{
			if (value == null)
			{
				return XmlCaseOrder.None;
			}
			if (value == "upper-first")
			{
				return XmlCaseOrder.UpperFirst;
			}
			if (value == "lower-first")
			{
				return XmlCaseOrder.LowerFirst;
			}
			if (this._forwardCompatibility)
			{
				return XmlCaseOrder.None;
			}
			throw XsltException.Create(SR.Xslt_InvalidAttrValue, new string[]
			{
				"case-order",
				value
			});
		}

		// Token: 0x06002FE6 RID: 12262 RVA: 0x00166040 File Offset: 0x00164C40
		internal override void Compile(Compiler compiler)
		{
			base.CompileAttributes(compiler);
			base.CheckEmpty(compiler);
			if (this._selectKey == -1)
			{
				this._selectKey = compiler.AddQuery(".");
			}
			this._forwardCompatibility = compiler.ForwardCompatibility;
			this._manager = compiler.CloneScopeManager();
			this._lang = this.ParseLang(CompiledAction.PrecalculateAvt(ref this._langAvt));
			this._dataType = this.ParseDataType(CompiledAction.PrecalculateAvt(ref this._dataTypeAvt), this._manager);
			this._order = this.ParseOrder(CompiledAction.PrecalculateAvt(ref this._orderAvt));
			this._caseOrder = this.ParseCaseOrder(CompiledAction.PrecalculateAvt(ref this._caseOrderAvt));
			if (this._langAvt == null && this._dataTypeAvt == null && this._orderAvt == null && this._caseOrderAvt == null)
			{
				this._sort = new Sort(this._selectKey, this._lang, this._dataType, this._order, this._caseOrder);
			}
		}

		// Token: 0x06002FE7 RID: 12263 RVA: 0x00166138 File Offset: 0x00164D38
		internal override bool CompileAttribute(Compiler compiler)
		{
			string localName = compiler.Input.LocalName;
			string value = compiler.Input.Value;
			if (Ref.Equal(localName, compiler.Atoms.Select))
			{
				this._selectKey = compiler.AddQuery(value);
			}
			else if (Ref.Equal(localName, compiler.Atoms.Lang))
			{
				this._langAvt = Avt.CompileAvt(compiler, value);
			}
			else if (Ref.Equal(localName, compiler.Atoms.DataType))
			{
				this._dataTypeAvt = Avt.CompileAvt(compiler, value);
			}
			else if (Ref.Equal(localName, compiler.Atoms.Order))
			{
				this._orderAvt = Avt.CompileAvt(compiler, value);
			}
			else
			{
				if (!Ref.Equal(localName, compiler.Atoms.CaseOrder))
				{
					return false;
				}
				this._caseOrderAvt = Avt.CompileAvt(compiler, value);
			}
			return true;
		}

		// Token: 0x06002FE8 RID: 12264 RVA: 0x00166210 File Offset: 0x00164E10
		internal override void Execute(Processor processor, ActionFrame frame)
		{
			processor.AddSort((this._sort != null) ? this._sort : new Sort(this._selectKey, (this._langAvt == null) ? this._lang : this.ParseLang(this._langAvt.Evaluate(processor, frame)), (this._dataTypeAvt == null) ? this._dataType : this.ParseDataType(this._dataTypeAvt.Evaluate(processor, frame), this._manager), (this._orderAvt == null) ? this._order : this.ParseOrder(this._orderAvt.Evaluate(processor, frame)), (this._caseOrderAvt == null) ? this._caseOrder : this.ParseCaseOrder(this._caseOrderAvt.Evaluate(processor, frame))));
			frame.Finished();
		}

		// Token: 0x04001A94 RID: 6804
		private int _selectKey = -1;

		// Token: 0x04001A95 RID: 6805
		private Avt _langAvt;

		// Token: 0x04001A96 RID: 6806
		private Avt _dataTypeAvt;

		// Token: 0x04001A97 RID: 6807
		private Avt _orderAvt;

		// Token: 0x04001A98 RID: 6808
		private Avt _caseOrderAvt;

		// Token: 0x04001A99 RID: 6809
		private string _lang;

		// Token: 0x04001A9A RID: 6810
		private XmlDataType _dataType = XmlDataType.Text;

		// Token: 0x04001A9B RID: 6811
		private XmlSortOrder _order = XmlSortOrder.Ascending;

		// Token: 0x04001A9C RID: 6812
		private XmlCaseOrder _caseOrder;

		// Token: 0x04001A9D RID: 6813
		private Sort _sort;

		// Token: 0x04001A9E RID: 6814
		private bool _forwardCompatibility;

		// Token: 0x04001A9F RID: 6815
		private InputScopeManager _manager;
	}
}
