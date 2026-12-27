ScriptName SKPH_Menu Extends SKI_ConfigBase
{One optional menu. The three gameplay quests only know it as a Quest.}

GlobalVariable Property GuildHints Auto
GlobalVariable Property LockTrophies Auto
GlobalVariable Property MaskHints Auto
GlobalVariable Property TotemHints Auto
TGTP_Shelf Property Shelf Auto

Event OnConfigInit()
	ModName = "Skyrim Placeholders"
EndEvent

Event OnPageReset(String asPage)
	SetCursorFillMode(TOP_TO_BOTTOM)
	AddToggleOptionST("Guild", "Thieves Guild - Show hints", GuildHints.GetValue() != 0.0)
	AddToggleOptionST("Taking", "Allow taking trophies back", LockTrophies.GetValue() == 0.0)
	AddToggleOptionST("Masks", "Dragon Priest Masks - Show hints", MaskHints.GetValue() != 0.0)
	AddToggleOptionST("Totems", "Underforge - Show hints", TotemHints.GetValue() != 0.0)
EndEvent

Function SetHints(GlobalVariable akSetting, Bool abShown)
	akSetting.SetValue(abShown as Float)
	SetToggleOptionValueST(abShown)
EndFunction

Function SetTaking(Bool abAllowed)
	LockTrophies.SetValue((!abAllowed) as Float)
	SetToggleOptionValueST(abAllowed)
	Shelf.Watch()
EndFunction

State Guild
	Event OnSelectST()
		SetHints(GuildHints, GuildHints.GetValue() == 0.0)
	EndEvent

	Event OnDefaultST()
		SetHints(GuildHints, True)
	EndEvent

	Event OnHighlightST()
		SetInfoText("On: examining a glass trophy names its quest and tells where to look.\nOff: it only tells that the trophy is missing.")
	EndEvent
EndState

State Taking
	Event OnSelectST()
		SetTaking(LockTrophies.GetValue() != 0.0)
	EndEvent

	Event OnDefaultST()
		SetTaking(False)
	EndEvent

	Event OnHighlightST()
		SetInfoText("On: take back the seven items given to Delvin and activate the glass to put them back.\nOff: they stay on display. The gifts and the crown never leave.")
	EndEvent
EndState

State Masks
	Event OnSelectST()
		SetHints(MaskHints, MaskHints.GetValue() == 0.0)
	EndEvent

	Event OnDefaultST()
		SetHints(MaskHints, True)
	EndEvent

	Event OnHighlightST()
		SetInfoText("On: a bust without its mask tells whose it is, and where to look for it.\nOff: it only tells that you lack the item.")
	EndEvent
EndState

State Totems
	Event OnSelectST()
		SetHints(TotemHints, TotemHints.GetValue() == 0.0)
	EndEvent

	Event OnDefaultST()
		SetHints(TotemHints, True)
	EndEvent

	Event OnHighlightST()
		SetInfoText("On: examining an empty stand tells how to bring its totem back.\nOff: it only tells that the stand is empty.")
	EndEvent
EndState
