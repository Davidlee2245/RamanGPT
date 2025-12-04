using System;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Reflection.Emit;
using System.Xml.Schema;
using System.Xml.XPath;
using System.Xml.Xsl.Qil;
using System.Xml.Xsl.Runtime;

namespace System.Xml.Xsl.IlGen
{
	// Token: 0x02000556 RID: 1366
	internal class GenerateHelper
	{
		// Token: 0x0600376A RID: 14186 RVA: 0x0017DBCD File Offset: 0x0017C7CD
		public GenerateHelper(XmlILModule module, bool isDebug)
		{
			this._isDebug = isDebug;
			this._module = module;
			this._staticData = new StaticDataManager();
		}

		// Token: 0x0600376B RID: 14187 RVA: 0x0017DBF0 File Offset: 0x0017C7F0
		public void MethodBegin(MethodBase methInfo, ISourceLineInfo sourceInfo, bool initWriters)
		{
			this._methInfo = methInfo;
			this._ilgen = XmlILModule.DefineMethodBody(methInfo);
			this._lastSourceInfo = null;
			if (this._isDebug)
			{
				this.DebugStartScope();
				if (sourceInfo != null)
				{
					this.MarkSequencePoint(sourceInfo);
					this.Emit(OpCodes.Nop);
				}
			}
			else if (this._module.EmitSymbols && sourceInfo != null)
			{
				this.MarkSequencePoint(sourceInfo);
				this._lastSourceInfo = null;
			}
			this._initWriters = false;
			if (initWriters)
			{
				this.EnsureWriter();
				this.LoadQueryRuntime();
				this.Call(XmlILMethods.GetOutput);
				this.Emit(OpCodes.Stloc, this._locXOut);
			}
		}

		// Token: 0x0600376C RID: 14188 RVA: 0x0017DC8C File Offset: 0x0017C88C
		public void MethodEnd()
		{
			this.Emit(OpCodes.Ret);
			if (this._isDebug)
			{
				this.DebugEndScope();
			}
		}

		// Token: 0x0600376D RID: 14189 RVA: 0x0017DCA7 File Offset: 0x0017C8A7
		public void CallSyncToNavigator()
		{
			if (this._methSyncToNav == null)
			{
				this._methSyncToNav = this._module.FindMethod("SyncToNavigator");
			}
			this.Call(this._methSyncToNav);
		}

		// Token: 0x17000E1D RID: 3613
		// (get) Token: 0x0600376E RID: 14190 RVA: 0x0017DCD9 File Offset: 0x0017C8D9
		public StaticDataManager StaticData
		{
			get
			{
				return this._staticData;
			}
		}

		// Token: 0x0600376F RID: 14191 RVA: 0x0017DCE1 File Offset: 0x0017C8E1
		public void LoadInteger(int intVal)
		{
			this.Emit(OpCodes.Ldc_I4, intVal);
		}

		// Token: 0x06003770 RID: 14192 RVA: 0x0017DCEF File Offset: 0x0017C8EF
		public void LoadBoolean(bool boolVal)
		{
			this.Emit(boolVal ? OpCodes.Ldc_I4_1 : OpCodes.Ldc_I4_0);
		}

		// Token: 0x06003771 RID: 14193 RVA: 0x0017DD06 File Offset: 0x0017C906
		public void LoadType(Type clrTyp)
		{
			this.Emit(OpCodes.Ldtoken, clrTyp);
			this.Call(XmlILMethods.GetTypeFromHandle);
		}

		// Token: 0x06003772 RID: 14194 RVA: 0x0017DD20 File Offset: 0x0017C920
		public LocalBuilder DeclareLocal(string name, Type type)
		{
			return this._ilgen.DeclareLocal(type);
		}

		// Token: 0x06003773 RID: 14195 RVA: 0x0017DD3B File Offset: 0x0017C93B
		public void LoadQueryRuntime()
		{
			this.Emit(OpCodes.Ldarg_0);
		}

		// Token: 0x06003774 RID: 14196 RVA: 0x0017DD48 File Offset: 0x0017C948
		public void LoadQueryContext()
		{
			this.Emit(OpCodes.Ldarg_0);
			this.Call(XmlILMethods.Context);
		}

		// Token: 0x06003775 RID: 14197 RVA: 0x0017DD60 File Offset: 0x0017C960
		public void LoadXsltLibrary()
		{
			this.Emit(OpCodes.Ldarg_0);
			this.Call(XmlILMethods.XsltLib);
		}

		// Token: 0x06003776 RID: 14198 RVA: 0x0017DD78 File Offset: 0x0017C978
		public void LoadQueryOutput()
		{
			this.Emit(OpCodes.Ldloc, this._locXOut);
		}

		// Token: 0x06003777 RID: 14199 RVA: 0x0017DD8B File Offset: 0x0017C98B
		public void LoadParameter(int paramPos)
		{
			if (paramPos <= 65535)
			{
				this.Emit(OpCodes.Ldarg, paramPos);
				return;
			}
			throw new XslTransformException(SR.XmlIl_TooManyParameters);
		}

		// Token: 0x06003778 RID: 14200 RVA: 0x0017DDAC File Offset: 0x0017C9AC
		public void SetParameter(object paramId)
		{
			int num = (int)paramId;
			if (num <= 65535)
			{
				this.Emit(OpCodes.Starg, num);
				return;
			}
			throw new XslTransformException(SR.XmlIl_TooManyParameters);
		}

		// Token: 0x06003779 RID: 14201 RVA: 0x0017DDDF File Offset: 0x0017C9DF
		public void BranchAndMark(Label lblBranch, Label lblMark)
		{
			if (!lblBranch.Equals(lblMark))
			{
				this.EmitUnconditionalBranch(OpCodes.Br, lblBranch);
			}
			this.MarkLabel(lblMark);
		}

		// Token: 0x0600377A RID: 14202 RVA: 0x0017DE00 File Offset: 0x0017CA00
		public void TestAndBranch(int i4, Label lblBranch, OpCode opcodeBranch)
		{
			if (i4 == 0)
			{
				if (opcodeBranch.Value == OpCodes.Beq.Value)
				{
					opcodeBranch = OpCodes.Brfalse;
					goto IL_7A;
				}
				if (opcodeBranch.Value == OpCodes.Beq_S.Value)
				{
					opcodeBranch = OpCodes.Brfalse_S;
					goto IL_7A;
				}
				if (opcodeBranch.Value == OpCodes.Bne_Un.Value)
				{
					opcodeBranch = OpCodes.Brtrue;
					goto IL_7A;
				}
				if (opcodeBranch.Value == OpCodes.Bne_Un_S.Value)
				{
					opcodeBranch = OpCodes.Brtrue_S;
					goto IL_7A;
				}
			}
			this.LoadInteger(i4);
			IL_7A:
			this.Emit(opcodeBranch, lblBranch);
		}

		// Token: 0x0600377B RID: 14203 RVA: 0x0017DE90 File Offset: 0x0017CA90
		public void ConvBranchToBool(Label lblBranch, bool isTrueBranch)
		{
			Label label = this.DefineLabel();
			this.Emit(isTrueBranch ? OpCodes.Ldc_I4_0 : OpCodes.Ldc_I4_1);
			this.EmitUnconditionalBranch(OpCodes.Br_S, label);
			this.MarkLabel(lblBranch);
			this.Emit(isTrueBranch ? OpCodes.Ldc_I4_1 : OpCodes.Ldc_I4_0);
			this.MarkLabel(label);
		}

		// Token: 0x0600377C RID: 14204 RVA: 0x0017DEE8 File Offset: 0x0017CAE8
		public void TailCall(MethodInfo meth)
		{
			this.Emit(OpCodes.Tailcall);
			this.Call(meth);
			this.Emit(OpCodes.Ret);
		}

		// Token: 0x0600377D RID: 14205 RVA: 0x0017DF08 File Offset: 0x0017CB08
		public void Call(MethodInfo meth)
		{
			OpCode opcode = (meth.IsVirtual || meth.IsAbstract) ? OpCodes.Callvirt : OpCodes.Call;
			this._ilgen.Emit(opcode, meth);
			if (this._lastSourceInfo != null)
			{
				this.MarkSequencePoint(SourceLineInfo.NoSource);
			}
		}

		// Token: 0x0600377E RID: 14206 RVA: 0x0017DF52 File Offset: 0x0017CB52
		public void Construct(ConstructorInfo constr)
		{
			this.Emit(OpCodes.Newobj, constr);
		}

		// Token: 0x0600377F RID: 14207 RVA: 0x0017DF60 File Offset: 0x0017CB60
		public void CallConcatStrings(int cStrings)
		{
			switch (cStrings)
			{
			case 0:
				this.Emit(OpCodes.Ldstr, "");
				return;
			case 1:
				break;
			case 2:
				this.Call(XmlILMethods.StrCat2);
				return;
			case 3:
				this.Call(XmlILMethods.StrCat3);
				return;
			case 4:
				this.Call(XmlILMethods.StrCat4);
				break;
			default:
				return;
			}
		}

		// Token: 0x06003780 RID: 14208 RVA: 0x0017DFBC File Offset: 0x0017CBBC
		public void TreatAs(Type clrTypeSrc, Type clrTypeDst)
		{
			if (clrTypeSrc == clrTypeDst)
			{
				return;
			}
			if (clrTypeSrc.IsValueType)
			{
				this.Emit(OpCodes.Box, clrTypeSrc);
				return;
			}
			if (clrTypeDst.IsValueType)
			{
				this.Emit(OpCodes.Unbox, clrTypeDst);
				this.Emit(OpCodes.Ldobj, clrTypeDst);
				return;
			}
			if (clrTypeDst != typeof(object))
			{
				this.Emit(OpCodes.Castclass, clrTypeDst);
			}
		}

		// Token: 0x06003781 RID: 14209 RVA: 0x0017E028 File Offset: 0x0017CC28
		public void ConstructLiteralDecimal(decimal dec)
		{
			if (dec >= -2147483648m && dec <= 2147483647m && decimal.Truncate(dec) == dec)
			{
				this.LoadInteger((int)dec);
				this.Construct(XmlILConstructors.DecFromInt32);
				return;
			}
			int[] bits = decimal.GetBits(dec);
			this.LoadInteger(bits[0]);
			this.LoadInteger(bits[1]);
			this.LoadInteger(bits[2]);
			this.LoadBoolean(bits[3] < 0);
			this.LoadInteger(bits[3] >> 16);
			this.Construct(XmlILConstructors.DecFromParts);
		}

		// Token: 0x06003782 RID: 14210 RVA: 0x0017E0C4 File Offset: 0x0017CCC4
		public void ConstructLiteralQName(string localName, string namespaceName)
		{
			this.Emit(OpCodes.Ldstr, localName);
			this.Emit(OpCodes.Ldstr, namespaceName);
			this.Construct(XmlILConstructors.QName);
		}

		// Token: 0x06003783 RID: 14211 RVA: 0x0017E0EC File Offset: 0x0017CCEC
		public void CallArithmeticOp(QilNodeType opType, XmlTypeCode code)
		{
			MethodInfo meth = null;
			if (code <= XmlTypeCode.Double)
			{
				if (code == XmlTypeCode.Decimal)
				{
					switch (opType)
					{
					case QilNodeType.Negate:
						meth = XmlILMethods.DecNeg;
						break;
					case QilNodeType.Add:
						meth = XmlILMethods.DecAdd;
						break;
					case QilNodeType.Subtract:
						meth = XmlILMethods.DecSub;
						break;
					case QilNodeType.Multiply:
						meth = XmlILMethods.DecMul;
						break;
					case QilNodeType.Divide:
						meth = XmlILMethods.DecDiv;
						break;
					case QilNodeType.Modulo:
						meth = XmlILMethods.DecRem;
						break;
					}
					this.Call(meth);
					return;
				}
				if (code - XmlTypeCode.Float > 1)
				{
					return;
				}
			}
			else if (code != XmlTypeCode.Integer && code != XmlTypeCode.Int)
			{
				return;
			}
			switch (opType)
			{
			case QilNodeType.Negate:
				this.Emit(OpCodes.Neg);
				return;
			case QilNodeType.Add:
				this.Emit(OpCodes.Add);
				return;
			case QilNodeType.Subtract:
				this.Emit(OpCodes.Sub);
				return;
			case QilNodeType.Multiply:
				this.Emit(OpCodes.Mul);
				return;
			case QilNodeType.Divide:
				this.Emit(OpCodes.Div);
				return;
			case QilNodeType.Modulo:
				this.Emit(OpCodes.Rem);
				return;
			default:
				return;
			}
		}

		// Token: 0x06003784 RID: 14212 RVA: 0x0017E1DC File Offset: 0x0017CDDC
		public void CallCompareEquals(XmlTypeCode code)
		{
			MethodInfo meth = null;
			if (code != XmlTypeCode.String)
			{
				if (code != XmlTypeCode.Decimal)
				{
					if (code == XmlTypeCode.QName)
					{
						meth = XmlILMethods.QNameEq;
					}
				}
				else
				{
					meth = XmlILMethods.DecEq;
				}
			}
			else
			{
				meth = XmlILMethods.StrEq;
			}
			this.Call(meth);
		}

		// Token: 0x06003785 RID: 14213 RVA: 0x0017E21C File Offset: 0x0017CE1C
		public void CallCompare(XmlTypeCode code)
		{
			MethodInfo meth = null;
			if (code != XmlTypeCode.String)
			{
				if (code == XmlTypeCode.Decimal)
				{
					meth = XmlILMethods.DecCmp;
				}
			}
			else
			{
				meth = XmlILMethods.StrCmp;
			}
			this.Call(meth);
		}

		// Token: 0x06003786 RID: 14214 RVA: 0x0017E24C File Offset: 0x0017CE4C
		public void CallStartRtfConstruction(string baseUri)
		{
			this.EnsureWriter();
			this.LoadQueryRuntime();
			this.Emit(OpCodes.Ldstr, baseUri);
			this.Emit(OpCodes.Ldloca, this._locXOut);
			this.Call(XmlILMethods.StartRtfConstr);
		}

		// Token: 0x06003787 RID: 14215 RVA: 0x0017E282 File Offset: 0x0017CE82
		public void CallEndRtfConstruction()
		{
			this.LoadQueryRuntime();
			this.Emit(OpCodes.Ldloca, this._locXOut);
			this.Call(XmlILMethods.EndRtfConstr);
		}

		// Token: 0x06003788 RID: 14216 RVA: 0x0017E2A6 File Offset: 0x0017CEA6
		public void CallStartSequenceConstruction()
		{
			this.EnsureWriter();
			this.LoadQueryRuntime();
			this.Emit(OpCodes.Ldloca, this._locXOut);
			this.Call(XmlILMethods.StartSeqConstr);
		}

		// Token: 0x06003789 RID: 14217 RVA: 0x0017E2D0 File Offset: 0x0017CED0
		public void CallEndSequenceConstruction()
		{
			this.LoadQueryRuntime();
			this.Emit(OpCodes.Ldloca, this._locXOut);
			this.Call(XmlILMethods.EndSeqConstr);
		}

		// Token: 0x0600378A RID: 14218 RVA: 0x0017E2F4 File Offset: 0x0017CEF4
		public void CallGetEarlyBoundObject(int idxObj, Type clrType)
		{
			this.LoadQueryRuntime();
			this.LoadInteger(idxObj);
			this.Call(XmlILMethods.GetEarly);
			this.TreatAs(typeof(object), clrType);
		}

		// Token: 0x0600378B RID: 14219 RVA: 0x0017E31F File Offset: 0x0017CF1F
		public void CallGetAtomizedName(int idxName)
		{
			this.LoadQueryRuntime();
			this.LoadInteger(idxName);
			this.Call(XmlILMethods.GetAtomizedName);
		}

		// Token: 0x0600378C RID: 14220 RVA: 0x0017E339 File Offset: 0x0017CF39
		public void CallGetNameFilter(int idxFilter)
		{
			this.LoadQueryRuntime();
			this.LoadInteger(idxFilter);
			this.Call(XmlILMethods.GetNameFilter);
		}

		// Token: 0x0600378D RID: 14221 RVA: 0x0017E353 File Offset: 0x0017CF53
		public void CallGetTypeFilter(XPathNodeType nodeType)
		{
			this.LoadQueryRuntime();
			this.LoadInteger((int)nodeType);
			this.Call(XmlILMethods.GetTypeFilter);
		}

		// Token: 0x0600378E RID: 14222 RVA: 0x0017E36D File Offset: 0x0017CF6D
		public void CallParseTagName(GenerateNameType nameType)
		{
			if (nameType == GenerateNameType.TagNameAndMappings)
			{
				this.Call(XmlILMethods.TagAndMappings);
				return;
			}
			this.Call(XmlILMethods.TagAndNamespace);
		}

		// Token: 0x0600378F RID: 14223 RVA: 0x0017E38A File Offset: 0x0017CF8A
		public void CallGetGlobalValue(int idxValue, Type clrType)
		{
			this.LoadQueryRuntime();
			this.LoadInteger(idxValue);
			this.Call(XmlILMethods.GetGlobalValue);
			this.TreatAs(typeof(object), clrType);
		}

		// Token: 0x06003790 RID: 14224 RVA: 0x0017E3B5 File Offset: 0x0017CFB5
		public void CallSetGlobalValue(Type clrType)
		{
			this.TreatAs(clrType, typeof(object));
			this.Call(XmlILMethods.SetGlobalValue);
		}

		// Token: 0x06003791 RID: 14225 RVA: 0x0017E3D3 File Offset: 0x0017CFD3
		public void CallGetCollation(int idxName)
		{
			this.LoadQueryRuntime();
			this.LoadInteger(idxName);
			this.Call(XmlILMethods.GetCollation);
		}

		// Token: 0x06003792 RID: 14226 RVA: 0x0017E3ED File Offset: 0x0017CFED
		[MemberNotNull("_locXOut")]
		private void EnsureWriter()
		{
			if (!this._initWriters)
			{
				this._locXOut = this.DeclareLocal("$$$xwrtChk", typeof(XmlQueryOutput));
				this._initWriters = true;
			}
		}

		// Token: 0x06003793 RID: 14227 RVA: 0x0017E419 File Offset: 0x0017D019
		public void CallGetParameter(string localName, string namespaceUri)
		{
			this.LoadQueryContext();
			this.Emit(OpCodes.Ldstr, localName);
			this.Emit(OpCodes.Ldstr, namespaceUri);
			this.Call(XmlILMethods.GetParam);
		}

		// Token: 0x06003794 RID: 14228 RVA: 0x0017E444 File Offset: 0x0017D044
		public void CallStartTree(XPathNodeType rootType)
		{
			this.LoadQueryOutput();
			this.LoadInteger((int)rootType);
			this.Call(XmlILMethods.StartTree);
		}

		// Token: 0x06003795 RID: 14229 RVA: 0x0017E45E File Offset: 0x0017D05E
		public void CallEndTree()
		{
			this.LoadQueryOutput();
			this.Call(XmlILMethods.EndTree);
		}

		// Token: 0x06003796 RID: 14230 RVA: 0x0017E471 File Offset: 0x0017D071
		public void CallWriteStartRoot()
		{
			this.LoadQueryOutput();
			this.Call(XmlILMethods.StartRoot);
		}

		// Token: 0x06003797 RID: 14231 RVA: 0x0017E484 File Offset: 0x0017D084
		public void CallWriteEndRoot()
		{
			this.LoadQueryOutput();
			this.Call(XmlILMethods.EndRoot);
		}

		// Token: 0x06003798 RID: 14232 RVA: 0x0017E498 File Offset: 0x0017D098
		public void CallWriteStartElement(GenerateNameType nameType, bool callChk)
		{
			MethodInfo meth = null;
			if (callChk)
			{
				switch (nameType)
				{
				case GenerateNameType.LiteralLocalName:
					meth = XmlILMethods.StartElemLocName;
					break;
				case GenerateNameType.LiteralName:
					meth = XmlILMethods.StartElemLitName;
					break;
				case GenerateNameType.CopiedName:
					meth = XmlILMethods.StartElemCopyName;
					break;
				case GenerateNameType.TagNameAndMappings:
					meth = XmlILMethods.StartElemMapName;
					break;
				case GenerateNameType.TagNameAndNamespace:
					meth = XmlILMethods.StartElemNmspName;
					break;
				case GenerateNameType.QName:
					meth = XmlILMethods.StartElemQName;
					break;
				}
			}
			else if (nameType != GenerateNameType.LiteralLocalName)
			{
				if (nameType == GenerateNameType.LiteralName)
				{
					meth = XmlILMethods.StartElemLitNameUn;
				}
			}
			else
			{
				meth = XmlILMethods.StartElemLocNameUn;
			}
			this.Call(meth);
		}

		// Token: 0x06003799 RID: 14233 RVA: 0x0017E518 File Offset: 0x0017D118
		public void CallWriteEndElement(GenerateNameType nameType, bool callChk)
		{
			MethodInfo meth = null;
			if (callChk)
			{
				meth = XmlILMethods.EndElemStackName;
			}
			else if (nameType != GenerateNameType.LiteralLocalName)
			{
				if (nameType == GenerateNameType.LiteralName)
				{
					meth = XmlILMethods.EndElemLitNameUn;
				}
			}
			else
			{
				meth = XmlILMethods.EndElemLocNameUn;
			}
			this.Call(meth);
		}

		// Token: 0x0600379A RID: 14234 RVA: 0x0017E550 File Offset: 0x0017D150
		public void CallStartElementContent()
		{
			this.LoadQueryOutput();
			this.Call(XmlILMethods.StartContentUn);
		}

		// Token: 0x0600379B RID: 14235 RVA: 0x0017E564 File Offset: 0x0017D164
		public void CallWriteStartAttribute(GenerateNameType nameType, bool callChk)
		{
			MethodInfo meth = null;
			if (callChk)
			{
				switch (nameType)
				{
				case GenerateNameType.LiteralLocalName:
					meth = XmlILMethods.StartAttrLocName;
					break;
				case GenerateNameType.LiteralName:
					meth = XmlILMethods.StartAttrLitName;
					break;
				case GenerateNameType.CopiedName:
					meth = XmlILMethods.StartAttrCopyName;
					break;
				case GenerateNameType.TagNameAndMappings:
					meth = XmlILMethods.StartAttrMapName;
					break;
				case GenerateNameType.TagNameAndNamespace:
					meth = XmlILMethods.StartAttrNmspName;
					break;
				case GenerateNameType.QName:
					meth = XmlILMethods.StartAttrQName;
					break;
				}
			}
			else if (nameType != GenerateNameType.LiteralLocalName)
			{
				if (nameType == GenerateNameType.LiteralName)
				{
					meth = XmlILMethods.StartAttrLitNameUn;
				}
			}
			else
			{
				meth = XmlILMethods.StartAttrLocNameUn;
			}
			this.Call(meth);
		}

		// Token: 0x0600379C RID: 14236 RVA: 0x0017E5E4 File Offset: 0x0017D1E4
		public void CallWriteEndAttribute(bool callChk)
		{
			this.LoadQueryOutput();
			if (callChk)
			{
				this.Call(XmlILMethods.EndAttr);
				return;
			}
			this.Call(XmlILMethods.EndAttrUn);
		}

		// Token: 0x0600379D RID: 14237 RVA: 0x0017E606 File Offset: 0x0017D206
		public void CallWriteNamespaceDecl(bool callChk)
		{
			if (callChk)
			{
				this.Call(XmlILMethods.NamespaceDecl);
				return;
			}
			this.Call(XmlILMethods.NamespaceDeclUn);
		}

		// Token: 0x0600379E RID: 14238 RVA: 0x0017E622 File Offset: 0x0017D222
		public void CallWriteString(bool disableOutputEscaping, bool callChk)
		{
			if (callChk)
			{
				if (disableOutputEscaping)
				{
					this.Call(XmlILMethods.NoEntText);
					return;
				}
				this.Call(XmlILMethods.Text);
				return;
			}
			else
			{
				if (disableOutputEscaping)
				{
					this.Call(XmlILMethods.NoEntTextUn);
					return;
				}
				this.Call(XmlILMethods.TextUn);
				return;
			}
		}

		// Token: 0x0600379F RID: 14239 RVA: 0x0017E65C File Offset: 0x0017D25C
		public void CallWriteStartPI()
		{
			this.Call(XmlILMethods.StartPI);
		}

		// Token: 0x060037A0 RID: 14240 RVA: 0x0017E669 File Offset: 0x0017D269
		public void CallWriteEndPI()
		{
			this.LoadQueryOutput();
			this.Call(XmlILMethods.EndPI);
		}

		// Token: 0x060037A1 RID: 14241 RVA: 0x0017E67C File Offset: 0x0017D27C
		public void CallWriteStartComment()
		{
			this.LoadQueryOutput();
			this.Call(XmlILMethods.StartComment);
		}

		// Token: 0x060037A2 RID: 14242 RVA: 0x0017E68F File Offset: 0x0017D28F
		public void CallWriteEndComment()
		{
			this.LoadQueryOutput();
			this.Call(XmlILMethods.EndComment);
		}

		// Token: 0x060037A3 RID: 14243 RVA: 0x0017E6A4 File Offset: 0x0017D2A4
		public void CallCacheCount(Type itemStorageType)
		{
			XmlILStorageMethods xmlILStorageMethods = XmlILMethods.StorageMethods[itemStorageType];
			this.Call(xmlILStorageMethods.IListCount);
		}

		// Token: 0x060037A4 RID: 14244 RVA: 0x0017E6C9 File Offset: 0x0017D2C9
		public void CallCacheItem(Type itemStorageType)
		{
			this.Call(XmlILMethods.StorageMethods[itemStorageType].IListItem);
		}

		// Token: 0x060037A5 RID: 14245 RVA: 0x0017E6E4 File Offset: 0x0017D2E4
		public void CallValueAs(Type clrType)
		{
			MethodInfo valueAs = XmlILMethods.StorageMethods[clrType].ValueAs;
			if (valueAs == null)
			{
				this.LoadType(clrType);
				this.Emit(OpCodes.Ldnull);
				this.Call(XmlILMethods.ValueAsAny);
				this.TreatAs(typeof(object), clrType);
				return;
			}
			this.Call(valueAs);
		}

		// Token: 0x060037A6 RID: 14246 RVA: 0x0017E744 File Offset: 0x0017D344
		public void AddSortKey(XmlQueryType keyType)
		{
			MethodInfo meth = null;
			if (keyType == null)
			{
				meth = XmlILMethods.SortKeyEmpty;
			}
			else
			{
				XmlTypeCode typeCode = keyType.TypeCode;
				if (typeCode <= XmlTypeCode.DateTime)
				{
					if (typeCode != XmlTypeCode.None)
					{
						switch (typeCode)
						{
						case XmlTypeCode.AnyAtomicType:
							return;
						case XmlTypeCode.String:
							meth = XmlILMethods.SortKeyString;
							break;
						case XmlTypeCode.Boolean:
							meth = XmlILMethods.SortKeyInt;
							break;
						case XmlTypeCode.Decimal:
							meth = XmlILMethods.SortKeyDecimal;
							break;
						case XmlTypeCode.Double:
							meth = XmlILMethods.SortKeyDouble;
							break;
						case XmlTypeCode.DateTime:
							meth = XmlILMethods.SortKeyDateTime;
							break;
						}
					}
					else
					{
						this.Emit(OpCodes.Pop);
						meth = XmlILMethods.SortKeyEmpty;
					}
				}
				else if (typeCode != XmlTypeCode.Integer)
				{
					if (typeCode == XmlTypeCode.Int)
					{
						meth = XmlILMethods.SortKeyInt;
					}
				}
				else
				{
					meth = XmlILMethods.SortKeyInteger;
				}
			}
			this.Call(meth);
		}

		// Token: 0x060037A7 RID: 14247 RVA: 0x0017E804 File Offset: 0x0017D404
		public void DebugStartScope()
		{
			this._ilgen.BeginScope();
		}

		// Token: 0x060037A8 RID: 14248 RVA: 0x0017E811 File Offset: 0x0017D411
		public void DebugEndScope()
		{
			this._ilgen.EndScope();
		}

		// Token: 0x060037A9 RID: 14249 RVA: 0x0017E81E File Offset: 0x0017D41E
		public void DebugSequencePoint(ISourceLineInfo sourceInfo)
		{
			this.Emit(OpCodes.Nop);
			this.MarkSequencePoint(sourceInfo);
		}

		// Token: 0x060037AA RID: 14250 RVA: 0x0017E834 File Offset: 0x0017D434
		private string GetFileName(ISourceLineInfo sourceInfo)
		{
			string uri = sourceInfo.Uri;
			if (uri == this._lastUriString)
			{
				return this._lastFileName;
			}
			this._lastUriString = uri;
			this._lastFileName = SourceLineInfo.GetFileName(uri);
			return this._lastFileName;
		}

		// Token: 0x060037AB RID: 14251 RVA: 0x0017E874 File Offset: 0x0017D474
		private void MarkSequencePoint(ISourceLineInfo sourceInfo)
		{
			if (sourceInfo.IsNoSource && this._lastSourceInfo != null && this._lastSourceInfo.IsNoSource)
			{
				return;
			}
			string fileName = this.GetFileName(sourceInfo);
			this._lastSourceInfo = sourceInfo;
		}

		// Token: 0x060037AC RID: 14252 RVA: 0x0017E8B0 File Offset: 0x0017D4B0
		public Label DefineLabel()
		{
			return this._ilgen.DefineLabel();
		}

		// Token: 0x060037AD RID: 14253 RVA: 0x0017E8CA File Offset: 0x0017D4CA
		public void MarkLabel(Label lbl)
		{
			if (this._lastSourceInfo != null && !this._lastSourceInfo.IsNoSource)
			{
				this.DebugSequencePoint(SourceLineInfo.NoSource);
			}
			this._ilgen.MarkLabel(lbl);
		}

		// Token: 0x060037AE RID: 14254 RVA: 0x0017E8F8 File Offset: 0x0017D4F8
		public void Emit(OpCode opcode)
		{
			this._ilgen.Emit(opcode);
		}

		// Token: 0x060037AF RID: 14255 RVA: 0x0017E906 File Offset: 0x0017D506
		public void Emit(OpCode opcode, ConstructorInfo constrInfo)
		{
			this._ilgen.Emit(opcode, constrInfo);
		}

		// Token: 0x060037B0 RID: 14256 RVA: 0x0017E915 File Offset: 0x0017D515
		public void Emit(OpCode opcode, double dblVal)
		{
			this._ilgen.Emit(opcode, dblVal);
		}

		// Token: 0x060037B1 RID: 14257 RVA: 0x0017E924 File Offset: 0x0017D524
		public void Emit(OpCode opcode, FieldInfo fldInfo)
		{
			this._ilgen.Emit(opcode, fldInfo);
		}

		// Token: 0x060037B2 RID: 14258 RVA: 0x0017E933 File Offset: 0x0017D533
		public void Emit(OpCode opcode, int intVal)
		{
			this._ilgen.Emit(opcode, intVal);
		}

		// Token: 0x060037B3 RID: 14259 RVA: 0x0017E942 File Offset: 0x0017D542
		public void Emit(OpCode opcode, long longVal)
		{
			this._ilgen.Emit(opcode, longVal);
		}

		// Token: 0x060037B4 RID: 14260 RVA: 0x0017E951 File Offset: 0x0017D551
		public void Emit(OpCode opcode, Label lblVal)
		{
			this._ilgen.Emit(opcode, lblVal);
		}

		// Token: 0x060037B5 RID: 14261 RVA: 0x0017E960 File Offset: 0x0017D560
		public void Emit(OpCode opcode, Label[] arrLabels)
		{
			this._ilgen.Emit(opcode, arrLabels);
		}

		// Token: 0x060037B6 RID: 14262 RVA: 0x0017E96F File Offset: 0x0017D56F
		public void Emit(OpCode opcode, LocalBuilder locBldr)
		{
			this._ilgen.Emit(opcode, locBldr);
		}

		// Token: 0x060037B7 RID: 14263 RVA: 0x0017E97E File Offset: 0x0017D57E
		public void Emit(OpCode opcode, string strVal)
		{
			this._ilgen.Emit(opcode, strVal);
		}

		// Token: 0x060037B8 RID: 14264 RVA: 0x0017E98D File Offset: 0x0017D58D
		public void Emit(OpCode opcode, Type typVal)
		{
			this._ilgen.Emit(opcode, typVal);
		}

		// Token: 0x060037B9 RID: 14265 RVA: 0x0017E99C File Offset: 0x0017D59C
		public void EmitUnconditionalBranch(OpCode opcode, Label lblTarget)
		{
			if (!opcode.Equals(OpCodes.Br) && !opcode.Equals(OpCodes.Br_S))
			{
				this.Emit(OpCodes.Ldc_I4_1);
			}
			this._ilgen.Emit(opcode, lblTarget);
			if (this._lastSourceInfo != null && (opcode.Equals(OpCodes.Br) || opcode.Equals(OpCodes.Br_S)))
			{
				this.MarkSequencePoint(SourceLineInfo.NoSource);
			}
		}

		// Token: 0x04001F06 RID: 7942
		private MethodBase _methInfo;

		// Token: 0x04001F07 RID: 7943
		private ILGenerator _ilgen;

		// Token: 0x04001F08 RID: 7944
		private LocalBuilder _locXOut;

		// Token: 0x04001F09 RID: 7945
		private readonly XmlILModule _module;

		// Token: 0x04001F0A RID: 7946
		private readonly bool _isDebug;

		// Token: 0x04001F0B RID: 7947
		private bool _initWriters;

		// Token: 0x04001F0C RID: 7948
		private readonly StaticDataManager _staticData;

		// Token: 0x04001F0D RID: 7949
		private ISourceLineInfo _lastSourceInfo;

		// Token: 0x04001F0E RID: 7950
		private MethodInfo _methSyncToNav;

		// Token: 0x04001F0F RID: 7951
		private string _lastUriString;

		// Token: 0x04001F10 RID: 7952
		private string _lastFileName;
	}
}
