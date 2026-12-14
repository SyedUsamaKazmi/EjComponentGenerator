Option Explicit

'---| NC Confinement |------------------------------------------------------------------------

Function OnLoad_NCCONF(sDivID, oCaseXML, sEventID, bIsNew, oCompInst)
  Call SetPartyCompValNodes(sDivID, Array("sbxNCCONFAwardedTo"))
  Call NCCONFPopulatePartyNames(sDivID, "sbxNCCONFAwardedTo", oCaseXML)
  ' TODO: set defaults and enable or disable controls when the component loads.
End Function

Function ValidateComponent_NCCONF(ContainingDivID)
  Dim aObjectIDs
  Dim sObjectID
  Dim bValid : bValid = True

  aObjectIDs = Array("sbxNCCONFAwardedTo", "dbxNCCONFStart")

  For Each sObjectID In aObjectIDs
    Call eval(ContainingDivID & "_" & sObjectID).Validate(True)
    bValid = bValid And Not eval(ContainingDivID & "_" & sObjectID).ErrorState
  Next

  ValidateComponent_NCCONF = bValid
End Function

Function OnClick_sbxNCCONFAwardedTo(oElement)
  Call NCCONFSelectParties(oElement, "Select Awarded To")
End Function

Function NCCONFSelectParties(oElement, sTitle)
  Dim i
  Dim sText : sText = vbNullString

  With New cSelectCaseParties
    .MultipleSelect = True
    .SelectAttorney = True
    .Title = sTitle
    .oCase = oDF.CaseObject
    .PreSelectedIDs = oElement.Value

    If .LaunchDialog() Then
      oElement.Value = .SelectedPartyIDs
      oElement.ErrorState = False
      For Each i In Split(.SelectedPartyIDs, ",")
        sText = sText & oDF.CaseObject.Parties.ItemByPartyID(i).GetPrimaryFmtdName & "; "
      Next
      If Len(sText) > 0 Then sText = Left(sText, Len(sText) - 2)
      oElement.TextValue = sText
    End If
  End With

  Call SaveComponentValueDataToXML(oElement)
End Function

Function NCCONFPopulatePartyNames(sDivID, sElementName, oCaseXML)
  Dim aPartyIDs
  Dim sNameList : sNameList = vbNullString
  Dim iPartyCounter
  Dim oParty

  aPartyIDs = Split(eval(sDivID & "_" & sElementName).Value, ",")

  For iPartyCounter = UBound(aPartyIDs) To LBound(aPartyIDs) Step -1
    Set oParty = oCaseXML.SelectSingleNode("Case/CaseParties/CaseParty[@PartyID = '" & aPartyIDs(iPartyCounter) & "']/CasePartyNames/CasePartyName[@NameID = ../../@NameID]/DispData")
    If Not oParty Is Nothing Then sNameList = oParty.GetAttribute("FmtdName") & "; " & sNameList
  Next

  If Len(sNameList) > 0 Then sNameList = Left(sNameList, Len(sNameList) - 2)
  eval(sDivID & "_" & sElementName).TextValue = sNameList
End Function

' EnableWhen: enable when set
' Fields: Start
Function NCCONFEnableWhen1(oElement)
  ' TODO: write the rule.
End Function
