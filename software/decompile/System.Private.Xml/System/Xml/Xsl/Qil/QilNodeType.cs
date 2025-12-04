using System;

namespace System.Xml.Xsl.Qil
{
	// Token: 0x0200053E RID: 1342
	internal enum QilNodeType
	{
		// Token: 0x04001D8F RID: 7567
		QilExpression,
		// Token: 0x04001D90 RID: 7568
		FunctionList,
		// Token: 0x04001D91 RID: 7569
		GlobalVariableList,
		// Token: 0x04001D92 RID: 7570
		GlobalParameterList,
		// Token: 0x04001D93 RID: 7571
		ActualParameterList,
		// Token: 0x04001D94 RID: 7572
		FormalParameterList,
		// Token: 0x04001D95 RID: 7573
		SortKeyList,
		// Token: 0x04001D96 RID: 7574
		BranchList,
		// Token: 0x04001D97 RID: 7575
		OptimizeBarrier,
		// Token: 0x04001D98 RID: 7576
		Unknown,
		// Token: 0x04001D99 RID: 7577
		DataSource,
		// Token: 0x04001D9A RID: 7578
		Nop,
		// Token: 0x04001D9B RID: 7579
		Error,
		// Token: 0x04001D9C RID: 7580
		Warning,
		// Token: 0x04001D9D RID: 7581
		For,
		// Token: 0x04001D9E RID: 7582
		Let,
		// Token: 0x04001D9F RID: 7583
		Parameter,
		// Token: 0x04001DA0 RID: 7584
		PositionOf,
		// Token: 0x04001DA1 RID: 7585
		True,
		// Token: 0x04001DA2 RID: 7586
		False,
		// Token: 0x04001DA3 RID: 7587
		LiteralString,
		// Token: 0x04001DA4 RID: 7588
		LiteralInt32,
		// Token: 0x04001DA5 RID: 7589
		LiteralInt64,
		// Token: 0x04001DA6 RID: 7590
		LiteralDouble,
		// Token: 0x04001DA7 RID: 7591
		LiteralDecimal,
		// Token: 0x04001DA8 RID: 7592
		LiteralQName,
		// Token: 0x04001DA9 RID: 7593
		LiteralType,
		// Token: 0x04001DAA RID: 7594
		LiteralObject,
		// Token: 0x04001DAB RID: 7595
		And,
		// Token: 0x04001DAC RID: 7596
		Or,
		// Token: 0x04001DAD RID: 7597
		Not,
		// Token: 0x04001DAE RID: 7598
		Conditional,
		// Token: 0x04001DAF RID: 7599
		Choice,
		// Token: 0x04001DB0 RID: 7600
		Length,
		// Token: 0x04001DB1 RID: 7601
		Sequence,
		// Token: 0x04001DB2 RID: 7602
		Union,
		// Token: 0x04001DB3 RID: 7603
		Intersection,
		// Token: 0x04001DB4 RID: 7604
		Difference,
		// Token: 0x04001DB5 RID: 7605
		Average,
		// Token: 0x04001DB6 RID: 7606
		Sum,
		// Token: 0x04001DB7 RID: 7607
		Minimum,
		// Token: 0x04001DB8 RID: 7608
		Maximum,
		// Token: 0x04001DB9 RID: 7609
		Negate,
		// Token: 0x04001DBA RID: 7610
		Add,
		// Token: 0x04001DBB RID: 7611
		Subtract,
		// Token: 0x04001DBC RID: 7612
		Multiply,
		// Token: 0x04001DBD RID: 7613
		Divide,
		// Token: 0x04001DBE RID: 7614
		Modulo,
		// Token: 0x04001DBF RID: 7615
		StrLength,
		// Token: 0x04001DC0 RID: 7616
		StrConcat,
		// Token: 0x04001DC1 RID: 7617
		StrParseQName,
		// Token: 0x04001DC2 RID: 7618
		Ne,
		// Token: 0x04001DC3 RID: 7619
		Eq,
		// Token: 0x04001DC4 RID: 7620
		Gt,
		// Token: 0x04001DC5 RID: 7621
		Ge,
		// Token: 0x04001DC6 RID: 7622
		Lt,
		// Token: 0x04001DC7 RID: 7623
		Le,
		// Token: 0x04001DC8 RID: 7624
		Is,
		// Token: 0x04001DC9 RID: 7625
		After,
		// Token: 0x04001DCA RID: 7626
		Before,
		// Token: 0x04001DCB RID: 7627
		Loop,
		// Token: 0x04001DCC RID: 7628
		Filter,
		// Token: 0x04001DCD RID: 7629
		Sort,
		// Token: 0x04001DCE RID: 7630
		SortKey,
		// Token: 0x04001DCF RID: 7631
		DocOrderDistinct,
		// Token: 0x04001DD0 RID: 7632
		Function,
		// Token: 0x04001DD1 RID: 7633
		Invoke,
		// Token: 0x04001DD2 RID: 7634
		Content,
		// Token: 0x04001DD3 RID: 7635
		Attribute,
		// Token: 0x04001DD4 RID: 7636
		Parent,
		// Token: 0x04001DD5 RID: 7637
		Root,
		// Token: 0x04001DD6 RID: 7638
		XmlContext,
		// Token: 0x04001DD7 RID: 7639
		Descendant,
		// Token: 0x04001DD8 RID: 7640
		DescendantOrSelf,
		// Token: 0x04001DD9 RID: 7641
		Ancestor,
		// Token: 0x04001DDA RID: 7642
		AncestorOrSelf,
		// Token: 0x04001DDB RID: 7643
		Preceding,
		// Token: 0x04001DDC RID: 7644
		FollowingSibling,
		// Token: 0x04001DDD RID: 7645
		PrecedingSibling,
		// Token: 0x04001DDE RID: 7646
		NodeRange,
		// Token: 0x04001DDF RID: 7647
		Deref,
		// Token: 0x04001DE0 RID: 7648
		ElementCtor,
		// Token: 0x04001DE1 RID: 7649
		AttributeCtor,
		// Token: 0x04001DE2 RID: 7650
		CommentCtor,
		// Token: 0x04001DE3 RID: 7651
		PICtor,
		// Token: 0x04001DE4 RID: 7652
		TextCtor,
		// Token: 0x04001DE5 RID: 7653
		RawTextCtor,
		// Token: 0x04001DE6 RID: 7654
		DocumentCtor,
		// Token: 0x04001DE7 RID: 7655
		NamespaceDecl,
		// Token: 0x04001DE8 RID: 7656
		RtfCtor,
		// Token: 0x04001DE9 RID: 7657
		NameOf,
		// Token: 0x04001DEA RID: 7658
		LocalNameOf,
		// Token: 0x04001DEB RID: 7659
		NamespaceUriOf,
		// Token: 0x04001DEC RID: 7660
		PrefixOf,
		// Token: 0x04001DED RID: 7661
		TypeAssert,
		// Token: 0x04001DEE RID: 7662
		IsType,
		// Token: 0x04001DEF RID: 7663
		IsEmpty,
		// Token: 0x04001DF0 RID: 7664
		XPathNodeValue,
		// Token: 0x04001DF1 RID: 7665
		XPathFollowing,
		// Token: 0x04001DF2 RID: 7666
		XPathPreceding,
		// Token: 0x04001DF3 RID: 7667
		XPathNamespace,
		// Token: 0x04001DF4 RID: 7668
		XsltGenerateId,
		// Token: 0x04001DF5 RID: 7669
		XsltInvokeLateBound,
		// Token: 0x04001DF6 RID: 7670
		XsltInvokeEarlyBound,
		// Token: 0x04001DF7 RID: 7671
		XsltCopy,
		// Token: 0x04001DF8 RID: 7672
		XsltCopyOf,
		// Token: 0x04001DF9 RID: 7673
		XsltConvert
	}
}
