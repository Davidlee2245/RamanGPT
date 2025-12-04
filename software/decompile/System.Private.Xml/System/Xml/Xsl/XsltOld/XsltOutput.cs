using System;
using System.Collections;
using System.Text;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x020004B4 RID: 1204
	internal class XsltOutput : CompiledAction
	{
		// Token: 0x17000D39 RID: 3385
		// (get) Token: 0x060030A6 RID: 12454 RVA: 0x001691AA File Offset: 0x00167DAA
		internal XsltOutput.OutputMethod Method
		{
			get
			{
				return this._method;
			}
		}

		// Token: 0x17000D3A RID: 3386
		// (get) Token: 0x060030A7 RID: 12455 RVA: 0x001691B2 File Offset: 0x00167DB2
		internal bool OmitXmlDeclaration
		{
			get
			{
				return this._omitXmlDecl;
			}
		}

		// Token: 0x17000D3B RID: 3387
		// (get) Token: 0x060030A8 RID: 12456 RVA: 0x001691BA File Offset: 0x00167DBA
		internal bool HasStandalone
		{
			get
			{
				return this._standaloneSId != int.MaxValue;
			}
		}

		// Token: 0x17000D3C RID: 3388
		// (get) Token: 0x060030A9 RID: 12457 RVA: 0x001691CC File Offset: 0x00167DCC
		internal bool Standalone
		{
			get
			{
				return this._standalone;
			}
		}

		// Token: 0x17000D3D RID: 3389
		// (get) Token: 0x060030AA RID: 12458 RVA: 0x001691D4 File Offset: 0x00167DD4
		internal string DoctypePublic
		{
			get
			{
				return this._doctypePublic;
			}
		}

		// Token: 0x17000D3E RID: 3390
		// (get) Token: 0x060030AB RID: 12459 RVA: 0x001691DC File Offset: 0x00167DDC
		internal string DoctypeSystem
		{
			get
			{
				return this._doctypeSystem;
			}
		}

		// Token: 0x17000D3F RID: 3391
		// (get) Token: 0x060030AC RID: 12460 RVA: 0x001691E4 File Offset: 0x00167DE4
		internal Hashtable CDataElements
		{
			get
			{
				return this._cdataElements;
			}
		}

		// Token: 0x17000D40 RID: 3392
		// (get) Token: 0x060030AD RID: 12461 RVA: 0x001691EC File Offset: 0x00167DEC
		internal bool Indent
		{
			get
			{
				return this._indent;
			}
		}

		// Token: 0x17000D41 RID: 3393
		// (get) Token: 0x060030AE RID: 12462 RVA: 0x001691F4 File Offset: 0x00167DF4
		internal Encoding Encoding
		{
			get
			{
				return this._encoding;
			}
		}

		// Token: 0x17000D42 RID: 3394
		// (get) Token: 0x060030AF RID: 12463 RVA: 0x001691FC File Offset: 0x00167DFC
		internal string MediaType
		{
			get
			{
				return this._mediaType;
			}
		}

		// Token: 0x060030B0 RID: 12464 RVA: 0x00169204 File Offset: 0x00167E04
		internal XsltOutput CreateDerivedOutput(XsltOutput.OutputMethod method)
		{
			XsltOutput xsltOutput = (XsltOutput)base.MemberwiseClone();
			xsltOutput._method = method;
			if (method == XsltOutput.OutputMethod.Html && this._indentSId == 2147483647)
			{
				xsltOutput._indent = true;
			}
			return xsltOutput;
		}

		// Token: 0x060030B1 RID: 12465 RVA: 0x0016923D File Offset: 0x00167E3D
		internal override void Compile(Compiler compiler)
		{
			base.CompileAttributes(compiler);
			base.CheckEmpty(compiler);
		}

		// Token: 0x060030B2 RID: 12466 RVA: 0x00169250 File Offset: 0x00167E50
		internal override bool CompileAttribute(Compiler compiler)
		{
			string localName = compiler.Input.LocalName;
			string value = compiler.Input.Value;
			if (Ref.Equal(localName, compiler.Atoms.Method))
			{
				if (compiler.Stylesheetid <= this._methodSId)
				{
					this._method = XsltOutput.ParseOutputMethod(value, compiler);
					this._methodSId = compiler.Stylesheetid;
					if (this._indentSId == 2147483647)
					{
						this._indent = (this._method == XsltOutput.OutputMethod.Html);
					}
				}
			}
			else if (Ref.Equal(localName, compiler.Atoms.Version))
			{
				if (compiler.Stylesheetid <= this._versionSId)
				{
					this._version = value;
					this._versionSId = compiler.Stylesheetid;
				}
			}
			else
			{
				if (Ref.Equal(localName, compiler.Atoms.Encoding))
				{
					if (compiler.Stylesheetid > this._encodingSId)
					{
						return true;
					}
					try
					{
						this._encoding = Encoding.GetEncoding(value);
						this._encodingSId = compiler.Stylesheetid;
						return true;
					}
					catch (NotSupportedException)
					{
						return true;
					}
					catch (ArgumentException)
					{
						return true;
					}
				}
				if (Ref.Equal(localName, compiler.Atoms.OmitXmlDeclaration))
				{
					if (compiler.Stylesheetid <= this._omitXmlDeclSId)
					{
						this._omitXmlDecl = compiler.GetYesNo(value);
						this._omitXmlDeclSId = compiler.Stylesheetid;
					}
				}
				else if (Ref.Equal(localName, compiler.Atoms.Standalone))
				{
					if (compiler.Stylesheetid <= this._standaloneSId)
					{
						this._standalone = compiler.GetYesNo(value);
						this._standaloneSId = compiler.Stylesheetid;
					}
				}
				else if (Ref.Equal(localName, compiler.Atoms.DocTypePublic))
				{
					if (compiler.Stylesheetid <= this._doctypePublicSId)
					{
						this._doctypePublic = value;
						this._doctypePublicSId = compiler.Stylesheetid;
					}
				}
				else if (Ref.Equal(localName, compiler.Atoms.DocTypeSystem))
				{
					if (compiler.Stylesheetid <= this._doctypeSystemSId)
					{
						this._doctypeSystem = value;
						this._doctypeSystemSId = compiler.Stylesheetid;
					}
				}
				else if (Ref.Equal(localName, compiler.Atoms.Indent))
				{
					if (compiler.Stylesheetid <= this._indentSId)
					{
						this._indent = compiler.GetYesNo(value);
						this._indentSId = compiler.Stylesheetid;
					}
				}
				else if (Ref.Equal(localName, compiler.Atoms.MediaType))
				{
					if (compiler.Stylesheetid <= this._mediaTypeSId)
					{
						this._mediaType = value;
						this._mediaTypeSId = compiler.Stylesheetid;
					}
				}
				else
				{
					if (!Ref.Equal(localName, compiler.Atoms.CDataSectionElements))
					{
						return false;
					}
					string[] array = XmlConvert.SplitString(value);
					if (this._cdataElements == null)
					{
						this._cdataElements = new Hashtable(array.Length);
					}
					for (int i = 0; i < array.Length; i++)
					{
						XmlQualifiedName xmlQualifiedName = compiler.CreateXmlQName(array[i]);
						this._cdataElements[xmlQualifiedName] = xmlQualifiedName;
					}
				}
			}
			return true;
		}

		// Token: 0x060030B3 RID: 12467 RVA: 0x00070D8A File Offset: 0x0006F98A
		internal override void Execute(Processor processor, ActionFrame frame)
		{
		}

		// Token: 0x060030B4 RID: 12468 RVA: 0x0016954C File Offset: 0x0016814C
		private static XsltOutput.OutputMethod ParseOutputMethod(string value, Compiler compiler)
		{
			XmlQualifiedName xmlQualifiedName = compiler.CreateXPathQName(value);
			if (xmlQualifiedName.Namespace.Length != 0)
			{
				return XsltOutput.OutputMethod.Other;
			}
			string name = xmlQualifiedName.Name;
			if (name == "xml")
			{
				return XsltOutput.OutputMethod.Xml;
			}
			if (name == "html")
			{
				return XsltOutput.OutputMethod.Html;
			}
			if (name == "text")
			{
				return XsltOutput.OutputMethod.Text;
			}
			if (compiler.ForwardCompatibility)
			{
				return XsltOutput.OutputMethod.Unknown;
			}
			throw XsltException.Create(SR.Xslt_InvalidAttrValue, new string[]
			{
				"method",
				value
			});
		}

		// Token: 0x04001AE8 RID: 6888
		private XsltOutput.OutputMethod _method = XsltOutput.OutputMethod.Unknown;

		// Token: 0x04001AE9 RID: 6889
		private int _methodSId = int.MaxValue;

		// Token: 0x04001AEA RID: 6890
		private Encoding _encoding = Encoding.UTF8;

		// Token: 0x04001AEB RID: 6891
		private int _encodingSId = int.MaxValue;

		// Token: 0x04001AEC RID: 6892
		private string _version;

		// Token: 0x04001AED RID: 6893
		private int _versionSId = int.MaxValue;

		// Token: 0x04001AEE RID: 6894
		private bool _omitXmlDecl;

		// Token: 0x04001AEF RID: 6895
		private int _omitXmlDeclSId = int.MaxValue;

		// Token: 0x04001AF0 RID: 6896
		private bool _standalone;

		// Token: 0x04001AF1 RID: 6897
		private int _standaloneSId = int.MaxValue;

		// Token: 0x04001AF2 RID: 6898
		private string _doctypePublic;

		// Token: 0x04001AF3 RID: 6899
		private int _doctypePublicSId = int.MaxValue;

		// Token: 0x04001AF4 RID: 6900
		private string _doctypeSystem;

		// Token: 0x04001AF5 RID: 6901
		private int _doctypeSystemSId = int.MaxValue;

		// Token: 0x04001AF6 RID: 6902
		private bool _indent;

		// Token: 0x04001AF7 RID: 6903
		private int _indentSId = int.MaxValue;

		// Token: 0x04001AF8 RID: 6904
		private string _mediaType = "text/html";

		// Token: 0x04001AF9 RID: 6905
		private int _mediaTypeSId = int.MaxValue;

		// Token: 0x04001AFA RID: 6906
		private Hashtable _cdataElements;

		// Token: 0x020004B5 RID: 1205
		internal enum OutputMethod
		{
			// Token: 0x04001AFC RID: 6908
			Xml,
			// Token: 0x04001AFD RID: 6909
			Html,
			// Token: 0x04001AFE RID: 6910
			Text,
			// Token: 0x04001AFF RID: 6911
			Other,
			// Token: 0x04001B00 RID: 6912
			Unknown
		}
	}
}
