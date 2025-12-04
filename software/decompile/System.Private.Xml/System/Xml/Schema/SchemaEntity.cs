using System;

namespace System.Xml.Schema
{
	// Token: 0x0200033E RID: 830
	internal sealed class SchemaEntity : IDtdEntityInfo
	{
		// Token: 0x06002190 RID: 8592 RVA: 0x0011DEF4 File Offset: 0x0011CAF4
		internal SchemaEntity(XmlQualifiedName qname, bool isParameter)
		{
			this._qname = qname;
			this._isParameter = isParameter;
		}

		// Token: 0x17000A32 RID: 2610
		// (get) Token: 0x06002191 RID: 8593 RVA: 0x0011DF15 File Offset: 0x0011CB15
		string IDtdEntityInfo.Name
		{
			get
			{
				return this.Name.Name;
			}
		}

		// Token: 0x17000A33 RID: 2611
		// (get) Token: 0x06002192 RID: 8594 RVA: 0x0011DF22 File Offset: 0x0011CB22
		bool IDtdEntityInfo.IsExternal
		{
			get
			{
				return this.IsExternal;
			}
		}

		// Token: 0x17000A34 RID: 2612
		// (get) Token: 0x06002193 RID: 8595 RVA: 0x0011DF2A File Offset: 0x0011CB2A
		bool IDtdEntityInfo.IsDeclaredInExternal
		{
			get
			{
				return this.DeclaredInExternal;
			}
		}

		// Token: 0x17000A35 RID: 2613
		// (get) Token: 0x06002194 RID: 8596 RVA: 0x0011DF32 File Offset: 0x0011CB32
		bool IDtdEntityInfo.IsUnparsedEntity
		{
			get
			{
				return !this.NData.IsEmpty;
			}
		}

		// Token: 0x17000A36 RID: 2614
		// (get) Token: 0x06002195 RID: 8597 RVA: 0x0011DF42 File Offset: 0x0011CB42
		bool IDtdEntityInfo.IsParameterEntity
		{
			get
			{
				return this._isParameter;
			}
		}

		// Token: 0x17000A37 RID: 2615
		// (get) Token: 0x06002196 RID: 8598 RVA: 0x0011DF4A File Offset: 0x0011CB4A
		string IDtdEntityInfo.BaseUriString
		{
			get
			{
				return this.BaseURI;
			}
		}

		// Token: 0x17000A38 RID: 2616
		// (get) Token: 0x06002197 RID: 8599 RVA: 0x0011DF52 File Offset: 0x0011CB52
		string IDtdEntityInfo.DeclaredUriString
		{
			get
			{
				return this.DeclaredURI;
			}
		}

		// Token: 0x17000A39 RID: 2617
		// (get) Token: 0x06002198 RID: 8600 RVA: 0x0011DF5A File Offset: 0x0011CB5A
		string IDtdEntityInfo.SystemId
		{
			get
			{
				return this.Url;
			}
		}

		// Token: 0x17000A3A RID: 2618
		// (get) Token: 0x06002199 RID: 8601 RVA: 0x0011DF62 File Offset: 0x0011CB62
		string IDtdEntityInfo.PublicId
		{
			get
			{
				return this.Pubid;
			}
		}

		// Token: 0x17000A3B RID: 2619
		// (get) Token: 0x0600219A RID: 8602 RVA: 0x0011DF6A File Offset: 0x0011CB6A
		string IDtdEntityInfo.Text
		{
			get
			{
				return this.Text;
			}
		}

		// Token: 0x17000A3C RID: 2620
		// (get) Token: 0x0600219B RID: 8603 RVA: 0x0011DF72 File Offset: 0x0011CB72
		int IDtdEntityInfo.LineNumber
		{
			get
			{
				return this.Line;
			}
		}

		// Token: 0x17000A3D RID: 2621
		// (get) Token: 0x0600219C RID: 8604 RVA: 0x0011DF7A File Offset: 0x0011CB7A
		int IDtdEntityInfo.LinePosition
		{
			get
			{
				return this.Pos;
			}
		}

		// Token: 0x0600219D RID: 8605 RVA: 0x0011DF84 File Offset: 0x0011CB84
		internal static bool IsPredefinedEntity(string n)
		{
			return n == "lt" || n == "gt" || n == "amp" || n == "apos" || n == "quot";
		}

		// Token: 0x17000A3E RID: 2622
		// (get) Token: 0x0600219E RID: 8606 RVA: 0x0011DFD2 File Offset: 0x0011CBD2
		internal XmlQualifiedName Name
		{
			get
			{
				return this._qname;
			}
		}

		// Token: 0x17000A3F RID: 2623
		// (get) Token: 0x0600219F RID: 8607 RVA: 0x0011DFDA File Offset: 0x0011CBDA
		// (set) Token: 0x060021A0 RID: 8608 RVA: 0x0011DFE2 File Offset: 0x0011CBE2
		internal string Url
		{
			get
			{
				return this._url;
			}
			set
			{
				this._url = value;
				this._isExternal = true;
			}
		}

		// Token: 0x17000A40 RID: 2624
		// (get) Token: 0x060021A1 RID: 8609 RVA: 0x0011DFF2 File Offset: 0x0011CBF2
		// (set) Token: 0x060021A2 RID: 8610 RVA: 0x0011DFFA File Offset: 0x0011CBFA
		internal string Pubid
		{
			get
			{
				return this._pubid;
			}
			set
			{
				this._pubid = value;
			}
		}

		// Token: 0x17000A41 RID: 2625
		// (get) Token: 0x060021A3 RID: 8611 RVA: 0x0011E003 File Offset: 0x0011CC03
		// (set) Token: 0x060021A4 RID: 8612 RVA: 0x0011E00B File Offset: 0x0011CC0B
		internal bool IsExternal
		{
			get
			{
				return this._isExternal;
			}
			set
			{
				this._isExternal = value;
			}
		}

		// Token: 0x17000A42 RID: 2626
		// (get) Token: 0x060021A5 RID: 8613 RVA: 0x0011E014 File Offset: 0x0011CC14
		// (set) Token: 0x060021A6 RID: 8614 RVA: 0x0011E01C File Offset: 0x0011CC1C
		internal bool DeclaredInExternal
		{
			get
			{
				return this._isDeclaredInExternal;
			}
			set
			{
				this._isDeclaredInExternal = value;
			}
		}

		// Token: 0x17000A43 RID: 2627
		// (get) Token: 0x060021A7 RID: 8615 RVA: 0x0011E025 File Offset: 0x0011CC25
		// (set) Token: 0x060021A8 RID: 8616 RVA: 0x0011E02D File Offset: 0x0011CC2D
		internal XmlQualifiedName NData
		{
			get
			{
				return this._ndata;
			}
			set
			{
				this._ndata = value;
			}
		}

		// Token: 0x17000A44 RID: 2628
		// (get) Token: 0x060021A9 RID: 8617 RVA: 0x0011E036 File Offset: 0x0011CC36
		// (set) Token: 0x060021AA RID: 8618 RVA: 0x0011E03E File Offset: 0x0011CC3E
		internal string Text
		{
			get
			{
				return this._text;
			}
			set
			{
				this._text = value;
				this._isExternal = false;
			}
		}

		// Token: 0x17000A45 RID: 2629
		// (get) Token: 0x060021AB RID: 8619 RVA: 0x0011E04E File Offset: 0x0011CC4E
		// (set) Token: 0x060021AC RID: 8620 RVA: 0x0011E056 File Offset: 0x0011CC56
		internal int Line
		{
			get
			{
				return this._lineNumber;
			}
			set
			{
				this._lineNumber = value;
			}
		}

		// Token: 0x17000A46 RID: 2630
		// (get) Token: 0x060021AD RID: 8621 RVA: 0x0011E05F File Offset: 0x0011CC5F
		// (set) Token: 0x060021AE RID: 8622 RVA: 0x0011E067 File Offset: 0x0011CC67
		internal int Pos
		{
			get
			{
				return this._linePosition;
			}
			set
			{
				this._linePosition = value;
			}
		}

		// Token: 0x17000A47 RID: 2631
		// (get) Token: 0x060021AF RID: 8623 RVA: 0x0011E070 File Offset: 0x0011CC70
		// (set) Token: 0x060021B0 RID: 8624 RVA: 0x0011E086 File Offset: 0x0011CC86
		internal string BaseURI
		{
			get
			{
				if (this._baseURI != null)
				{
					return this._baseURI;
				}
				return string.Empty;
			}
			set
			{
				this._baseURI = value;
			}
		}

		// Token: 0x17000A48 RID: 2632
		// (get) Token: 0x060021B1 RID: 8625 RVA: 0x0011E08F File Offset: 0x0011CC8F
		// (set) Token: 0x060021B2 RID: 8626 RVA: 0x0011E097 File Offset: 0x0011CC97
		internal bool ParsingInProgress
		{
			get
			{
				return this._parsingInProgress;
			}
			set
			{
				this._parsingInProgress = value;
			}
		}

		// Token: 0x17000A49 RID: 2633
		// (get) Token: 0x060021B3 RID: 8627 RVA: 0x0011E0A0 File Offset: 0x0011CCA0
		// (set) Token: 0x060021B4 RID: 8628 RVA: 0x0011E0B6 File Offset: 0x0011CCB6
		internal string DeclaredURI
		{
			get
			{
				if (this._declaredURI != null)
				{
					return this._declaredURI;
				}
				return string.Empty;
			}
			set
			{
				this._declaredURI = value;
			}
		}

		// Token: 0x0400117B RID: 4475
		private readonly XmlQualifiedName _qname;

		// Token: 0x0400117C RID: 4476
		private string _url;

		// Token: 0x0400117D RID: 4477
		private string _pubid;

		// Token: 0x0400117E RID: 4478
		private string _text;

		// Token: 0x0400117F RID: 4479
		private XmlQualifiedName _ndata = XmlQualifiedName.Empty;

		// Token: 0x04001180 RID: 4480
		private int _lineNumber;

		// Token: 0x04001181 RID: 4481
		private int _linePosition;

		// Token: 0x04001182 RID: 4482
		private readonly bool _isParameter;

		// Token: 0x04001183 RID: 4483
		private bool _isExternal;

		// Token: 0x04001184 RID: 4484
		private bool _parsingInProgress;

		// Token: 0x04001185 RID: 4485
		private bool _isDeclaredInExternal;

		// Token: 0x04001186 RID: 4486
		private string _baseURI;

		// Token: 0x04001187 RID: 4487
		private string _declaredURI;
	}
}
