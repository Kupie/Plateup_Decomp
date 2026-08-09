using System;
using System.Collections.Generic;
using MessagePack;
using MessagePack.Formatters;
using MessagePack.Internal;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200006F RID: 111
	public sealed class IViewDataFormatter : IMessagePackFormatter<IViewData>, IMessagePackFormatter
	{
		// Token: 0x06000144 RID: 324 RVA: 0x0000AC88 File Offset: 0x00008E88
		public IViewDataFormatter()
		{
			this.typeToKeyAndJumpMap = new Dictionary<RuntimeTypeHandle, KeyValuePair<int, int>>(126, RuntimeTypeHandleEqualityComparer.Default)
			{
				{
					typeof(ConveyItemsView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(-2093930176, 0)
				},
				{
					typeof(DiscountDeskView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(-2080829720, 1)
				},
				{
					typeof(CustomerNameSubview.ViewData).TypeHandle,
					new KeyValuePair<int, int>(-2012971365, 2)
				},
				{
					typeof(LimitedItemSourceLightsView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(-1981947763, 3)
				},
				{
					typeof(ISpecificViewData).TypeHandle,
					new KeyValuePair<int, int>(-1975000206, 4)
				},
				{
					typeof(ItemHolderView.ItemHolderData).TypeHandle,
					new KeyValuePair<int, int>(-1970633620, 5)
				},
				{
					typeof(CardSelectorView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(-1953478622, 6)
				},
				{
					typeof(EventIndicatorView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(-1945591696, 7)
				},
				{
					typeof(TeleportItemsView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(-1910957418, 8)
				},
				{
					typeof(DestroyViewData).TypeHandle,
					new KeyValuePair<int, int>(-1907074164, 9)
				},
				{
					typeof(MoneyDisplayView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(-1899607249, 10)
				},
				{
					typeof(InfoManagerViewData).TypeHandle,
					new KeyValuePair<int, int>(-1828042203, 11)
				},
				{
					typeof(ApplianceDecorationView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(-1816102547, 12)
				},
				{
					typeof(HeatSelectorView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(-1811669120, 13)
				},
				{
					typeof(ApplianceView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(-1729164495, 14)
				},
				{
					typeof(ApplianceInfoView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(-1714441944, 15)
				},
				{
					typeof(CreateFranchiseTextView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(-1613354926, 16)
				},
				{
					typeof(WorkshopOutputView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(-1588260273, 17)
				},
				{
					typeof(CardScrapperView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(-1541724795, 18)
				},
				{
					typeof(SetShoesView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(-1535044939, 19)
				},
				{
					typeof(AttachmentView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(-1463046076, 20)
				},
				{
					typeof(SteamRichPresenceView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(-1436683401, 21)
				},
				{
					typeof(SettingSelectorView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(-1419038112, 22)
				},
				{
					typeof(PlantView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(-1417723149, 23)
				},
				{
					typeof(BlueprintView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(-1307597435, 24)
				},
				{
					typeof(TimeDisplayView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(-1290631317, 25)
				},
				{
					typeof(MoneyPopupView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(-1237947197, 26)
				},
				{
					typeof(HeatIncreaseView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(-1237163528, 27)
				},
				{
					typeof(ItemSourceView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(-1230056088, 28)
				},
				{
					typeof(CreateViewData).TypeHandle,
					new KeyValuePair<int, int>(-1161503201, 29)
				},
				{
					typeof(BlueprintDeskView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(-1136125524, 30)
				},
				{
					typeof(DishSelectionIndicator.ViewData).TypeHandle,
					new KeyValuePair<int, int>(-1121798410, 31)
				},
				{
					typeof(SiteView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(-1092042543, 32)
				},
				{
					typeof(LayoutView.InitialViewData).TypeHandle,
					new KeyValuePair<int, int>(-1057704504, 33)
				},
				{
					typeof(StartDayWarningView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(-1057084671, 34)
				},
				{
					typeof(SpeedrunBoardView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(-1040606918, 35)
				},
				{
					typeof(CrateView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(-1002830236, 36)
				},
				{
					typeof(ChairView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(-897512501, 37)
				},
				{
					typeof(SoundEventView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(-844166378, 38)
				},
				{
					typeof(EndOfDayPopupView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(-816935208, 39)
				},
				{
					typeof(PlayerShoeSubview.ViewData).TypeHandle,
					new KeyValuePair<int, int>(-757255403, 40)
				},
				{
					typeof(ItemDrinksView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(-750327590, 41)
				},
				{
					typeof(GameInfoTransferView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(-739507061, 42)
				},
				{
					typeof(TableIndicatorView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(-710271221, 43)
				},
				{
					typeof(WeatherView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(-701062797, 44)
				},
				{
					typeof(WorkshopMachineView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(-656179093, 45)
				},
				{
					typeof(LoadoutPedestalView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(-642502585, 46)
				},
				{
					typeof(FranchiseCardSetBubbleView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(-627399234, 47)
				},
				{
					typeof(ItemStorageView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(-554259660, 48)
				},
				{
					typeof(ApplianceDrinkView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(-523100114, 49)
				},
				{
					typeof(IllusionWallView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(-439077537, 50)
				},
				{
					typeof(MaintainInViewData).TypeHandle,
					new KeyValuePair<int, int>(-414177863, 51)
				},
				{
					typeof(ParametersDisplayView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(-374628542, 52)
				},
				{
					typeof(PlayerHoldingSubview.ViewData).TypeHandle,
					new KeyValuePair<int, int>(-367074599, 53)
				},
				{
					typeof(WorkshopActivatorView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(-326508138, 54)
				},
				{
					typeof(LayoutDecorView.DecorationUpdates).TypeHandle,
					new KeyValuePair<int, int>(-326156388, 55)
				},
				{
					typeof(NewsUIView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(-294980599, 56)
				},
				{
					typeof(NameplateView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(-239892731, 57)
				},
				{
					typeof(CrateInboxView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(-173073770, 58)
				},
				{
					typeof(FranchiseKitchenRecipeView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(-39693602, 59)
				},
				{
					typeof(UpdateViewPositionData).TypeHandle,
					new KeyValuePair<int, int>(-9895294, 60)
				},
				{
					typeof(DishIndicatorView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(137780103, 61)
				},
				{
					typeof(GenericChoiceView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(145637224, 62)
				},
				{
					typeof(AutoPartnerView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(177187202, 63)
				},
				{
					typeof(GenericPopupView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(218938220, 64)
				},
				{
					typeof(DishChoiceView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(236236349, 65)
				},
				{
					typeof(HeldApplianceView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(249281382, 66)
				},
				{
					typeof(UpgradesTrackView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(253176873, 67)
				},
				{
					typeof(TransitionPopupView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(317250950, 68)
				},
				{
					typeof(BlueprintStoreView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(354005288, 69)
				},
				{
					typeof(LayoutChoiceView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(365758950, 70)
				},
				{
					typeof(FranchiseCardSetView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(425145146, 71)
				},
				{
					typeof(ExpTrackView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(450227507, 72)
				},
				{
					typeof(RemoveLayoutDoorsView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(454895924, 73)
				},
				{
					typeof(EndgamePopupView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(508057793, 74)
				},
				{
					typeof(ApplianceInteractorView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(522422840, 75)
				},
				{
					typeof(NewsItemView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(527228359, 76)
				},
				{
					typeof(GhostChairView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(615299660, 77)
				},
				{
					typeof(GenericPromptIndicatorView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(650071014, 78)
				},
				{
					typeof(ProgressView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(664715329, 79)
				},
				{
					typeof(ApplianceProcessView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(737980106, 80)
				},
				{
					typeof(StartGameTextView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(756624327, 81)
				},
				{
					typeof(GrantExpView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(804867717, 82)
				},
				{
					typeof(ContractBubbleView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(861103182, 83)
				},
				{
					typeof(EndPracticeView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(886290766, 84)
				},
				{
					typeof(WaterTankView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(888068973, 85)
				},
				{
					typeof(TutorialBubbleView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(936201831, 86)
				},
				{
					typeof(ItemView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(945462225, 87)
				},
				{
					typeof(OutfitSelectorView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(963332295, 88)
				},
				{
					typeof(LoadLocationView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(974281438, 89)
				},
				{
					typeof(ApplianceInteractionView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(1138322301, 90)
				},
				{
					typeof(DrawPathableGhostView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(1161114074, 91)
				},
				{
					typeof(ApplianceSpeedModifierView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(1161330708, 92)
				},
				{
					typeof(VariableProviderView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(1191563036, 93)
				},
				{
					typeof(ApplianceGhostView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(1210450643, 94)
				},
				{
					typeof(CardPedestalView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(1224416030, 95)
				},
				{
					typeof(TwitchOptionsView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(1319158885, 96)
				},
				{
					typeof(FixedDishView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(1319934173, 97)
				},
				{
					typeof(BinView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(1371434965, 98)
				},
				{
					typeof(SplittableItemView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(1384018213, 99)
				},
				{
					typeof(UnlockSelectPopupView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(1398537634, 100)
				},
				{
					typeof(ProfileEditorView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(1412075494, 101)
				},
				{
					typeof(InstantProcessToolView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(1441285544, 102)
				},
				{
					typeof(LimitedItemSourceView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(1443884678, 103)
				},
				{
					typeof(ContractChoiceView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(1528244500, 104)
				},
				{
					typeof(CostumeChangeIndicator.ViewData).TypeHandle,
					new KeyValuePair<int, int>(1570731739, 105)
				},
				{
					typeof(DayDisplayView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(1594611929, 106)
				},
				{
					typeof(GroupSelectorView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(1628460881, 107)
				},
				{
					typeof(ItemVariableStorageView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(1660987201, 108)
				},
				{
					typeof(CardsSubview.ViewData).TypeHandle,
					new KeyValuePair<int, int>(1694469305, 109)
				},
				{
					typeof(CompostHeapView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(1695734115, 110)
				},
				{
					typeof(SeedInfoView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(1699527801, 111)
				},
				{
					typeof(PlantPotView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(1725234046, 112)
				},
				{
					typeof(RerollBlueprintView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(1742816861, 113)
				},
				{
					typeof(StarIncreaseView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(1815165616, 114)
				},
				{
					typeof(OpenFrontDoorView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(1845914352, 115)
				},
				{
					typeof(AchievementTrackView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(1863912396, 116)
				},
				{
					typeof(AchievementDistributionView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(1882179944, 117)
				},
				{
					typeof(ItemCollectionView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(1953696251, 118)
				},
				{
					typeof(PlayerPingView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(1967614014, 119)
				},
				{
					typeof(PlayerColourView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(1973558834, 120)
				},
				{
					typeof(SeededRunIndicatorView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(2017723735, 121)
				},
				{
					typeof(PlayerView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(2086117907, 122)
				},
				{
					typeof(CustomerView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(2094760762, 123)
				},
				{
					typeof(CustomerIndicatorView.ViewData).TypeHandle,
					new KeyValuePair<int, int>(2113946149, 124)
				},
				{
					typeof(PlayerCosmeticSubview.ViewData).TypeHandle,
					new KeyValuePair<int, int>(2126489073, 125)
				}
			};
			this.keyToJumpMap = new Dictionary<int, int>(126)
			{
				{ -2093930176, 0 },
				{ -2080829720, 1 },
				{ -2012971365, 2 },
				{ -1981947763, 3 },
				{ -1975000206, 4 },
				{ -1970633620, 5 },
				{ -1953478622, 6 },
				{ -1945591696, 7 },
				{ -1910957418, 8 },
				{ -1907074164, 9 },
				{ -1899607249, 10 },
				{ -1828042203, 11 },
				{ -1816102547, 12 },
				{ -1811669120, 13 },
				{ -1729164495, 14 },
				{ -1714441944, 15 },
				{ -1613354926, 16 },
				{ -1588260273, 17 },
				{ -1541724795, 18 },
				{ -1535044939, 19 },
				{ -1463046076, 20 },
				{ -1436683401, 21 },
				{ -1419038112, 22 },
				{ -1417723149, 23 },
				{ -1307597435, 24 },
				{ -1290631317, 25 },
				{ -1237947197, 26 },
				{ -1237163528, 27 },
				{ -1230056088, 28 },
				{ -1161503201, 29 },
				{ -1136125524, 30 },
				{ -1121798410, 31 },
				{ -1092042543, 32 },
				{ -1057704504, 33 },
				{ -1057084671, 34 },
				{ -1040606918, 35 },
				{ -1002830236, 36 },
				{ -897512501, 37 },
				{ -844166378, 38 },
				{ -816935208, 39 },
				{ -757255403, 40 },
				{ -750327590, 41 },
				{ -739507061, 42 },
				{ -710271221, 43 },
				{ -701062797, 44 },
				{ -656179093, 45 },
				{ -642502585, 46 },
				{ -627399234, 47 },
				{ -554259660, 48 },
				{ -523100114, 49 },
				{ -439077537, 50 },
				{ -414177863, 51 },
				{ -374628542, 52 },
				{ -367074599, 53 },
				{ -326508138, 54 },
				{ -326156388, 55 },
				{ -294980599, 56 },
				{ -239892731, 57 },
				{ -173073770, 58 },
				{ -39693602, 59 },
				{ -9895294, 60 },
				{ 137780103, 61 },
				{ 145637224, 62 },
				{ 177187202, 63 },
				{ 218938220, 64 },
				{ 236236349, 65 },
				{ 249281382, 66 },
				{ 253176873, 67 },
				{ 317250950, 68 },
				{ 354005288, 69 },
				{ 365758950, 70 },
				{ 425145146, 71 },
				{ 450227507, 72 },
				{ 454895924, 73 },
				{ 508057793, 74 },
				{ 522422840, 75 },
				{ 527228359, 76 },
				{ 615299660, 77 },
				{ 650071014, 78 },
				{ 664715329, 79 },
				{ 737980106, 80 },
				{ 756624327, 81 },
				{ 804867717, 82 },
				{ 861103182, 83 },
				{ 886290766, 84 },
				{ 888068973, 85 },
				{ 936201831, 86 },
				{ 945462225, 87 },
				{ 963332295, 88 },
				{ 974281438, 89 },
				{ 1138322301, 90 },
				{ 1161114074, 91 },
				{ 1161330708, 92 },
				{ 1191563036, 93 },
				{ 1210450643, 94 },
				{ 1224416030, 95 },
				{ 1319158885, 96 },
				{ 1319934173, 97 },
				{ 1371434965, 98 },
				{ 1384018213, 99 },
				{ 1398537634, 100 },
				{ 1412075494, 101 },
				{ 1441285544, 102 },
				{ 1443884678, 103 },
				{ 1528244500, 104 },
				{ 1570731739, 105 },
				{ 1594611929, 106 },
				{ 1628460881, 107 },
				{ 1660987201, 108 },
				{ 1694469305, 109 },
				{ 1695734115, 110 },
				{ 1699527801, 111 },
				{ 1725234046, 112 },
				{ 1742816861, 113 },
				{ 1815165616, 114 },
				{ 1845914352, 115 },
				{ 1863912396, 116 },
				{ 1882179944, 117 },
				{ 1953696251, 118 },
				{ 1967614014, 119 },
				{ 1973558834, 120 },
				{ 2017723735, 121 },
				{ 2086117907, 122 },
				{ 2094760762, 123 },
				{ 2113946149, 124 },
				{ 2126489073, 125 }
			};
		}

		// Token: 0x06000145 RID: 325 RVA: 0x0000C34C File Offset: 0x0000A54C
		public void Serialize(ref MessagePackWriter writer, IViewData value, MessagePackSerializerOptions options)
		{
			KeyValuePair<int, int> keyValuePair;
			if (value == null || !this.typeToKeyAndJumpMap.TryGetValue(value.GetType().TypeHandle, out keyValuePair))
			{
				writer.WriteNil();
				return;
			}
			writer.WriteArrayHeader(2);
			writer.WriteInt32(keyValuePair.Key);
			switch (keyValuePair.Value)
			{
			case 0:
				options.Resolver.GetFormatterWithVerify<ConveyItemsView.ViewData>().Serialize(ref writer, (ConveyItemsView.ViewData)value, options);
				return;
			case 1:
				options.Resolver.GetFormatterWithVerify<DiscountDeskView.ViewData>().Serialize(ref writer, (DiscountDeskView.ViewData)value, options);
				return;
			case 2:
				options.Resolver.GetFormatterWithVerify<CustomerNameSubview.ViewData>().Serialize(ref writer, (CustomerNameSubview.ViewData)value, options);
				return;
			case 3:
				options.Resolver.GetFormatterWithVerify<LimitedItemSourceLightsView.ViewData>().Serialize(ref writer, (LimitedItemSourceLightsView.ViewData)value, options);
				return;
			case 4:
				options.Resolver.GetFormatterWithVerify<ISpecificViewData>().Serialize(ref writer, (ISpecificViewData)value, options);
				return;
			case 5:
				options.Resolver.GetFormatterWithVerify<ItemHolderView.ItemHolderData>().Serialize(ref writer, (ItemHolderView.ItemHolderData)value, options);
				return;
			case 6:
				options.Resolver.GetFormatterWithVerify<CardSelectorView.ViewData>().Serialize(ref writer, (CardSelectorView.ViewData)value, options);
				return;
			case 7:
				options.Resolver.GetFormatterWithVerify<EventIndicatorView.ViewData>().Serialize(ref writer, (EventIndicatorView.ViewData)value, options);
				return;
			case 8:
				options.Resolver.GetFormatterWithVerify<TeleportItemsView.ViewData>().Serialize(ref writer, (TeleportItemsView.ViewData)value, options);
				return;
			case 9:
				options.Resolver.GetFormatterWithVerify<DestroyViewData>().Serialize(ref writer, (DestroyViewData)value, options);
				return;
			case 10:
				options.Resolver.GetFormatterWithVerify<MoneyDisplayView.ViewData>().Serialize(ref writer, (MoneyDisplayView.ViewData)value, options);
				return;
			case 11:
				options.Resolver.GetFormatterWithVerify<InfoManagerViewData>().Serialize(ref writer, (InfoManagerViewData)value, options);
				return;
			case 12:
				options.Resolver.GetFormatterWithVerify<ApplianceDecorationView.ViewData>().Serialize(ref writer, (ApplianceDecorationView.ViewData)value, options);
				return;
			case 13:
				options.Resolver.GetFormatterWithVerify<HeatSelectorView.ViewData>().Serialize(ref writer, (HeatSelectorView.ViewData)value, options);
				return;
			case 14:
				options.Resolver.GetFormatterWithVerify<ApplianceView.ViewData>().Serialize(ref writer, (ApplianceView.ViewData)value, options);
				return;
			case 15:
				options.Resolver.GetFormatterWithVerify<ApplianceInfoView.ViewData>().Serialize(ref writer, (ApplianceInfoView.ViewData)value, options);
				return;
			case 16:
				options.Resolver.GetFormatterWithVerify<CreateFranchiseTextView.ViewData>().Serialize(ref writer, (CreateFranchiseTextView.ViewData)value, options);
				return;
			case 17:
				options.Resolver.GetFormatterWithVerify<WorkshopOutputView.ViewData>().Serialize(ref writer, (WorkshopOutputView.ViewData)value, options);
				return;
			case 18:
				options.Resolver.GetFormatterWithVerify<CardScrapperView.ViewData>().Serialize(ref writer, (CardScrapperView.ViewData)value, options);
				return;
			case 19:
				options.Resolver.GetFormatterWithVerify<SetShoesView.ViewData>().Serialize(ref writer, (SetShoesView.ViewData)value, options);
				return;
			case 20:
				options.Resolver.GetFormatterWithVerify<AttachmentView.ViewData>().Serialize(ref writer, (AttachmentView.ViewData)value, options);
				return;
			case 21:
				options.Resolver.GetFormatterWithVerify<SteamRichPresenceView.ViewData>().Serialize(ref writer, (SteamRichPresenceView.ViewData)value, options);
				return;
			case 22:
				options.Resolver.GetFormatterWithVerify<SettingSelectorView.ViewData>().Serialize(ref writer, (SettingSelectorView.ViewData)value, options);
				return;
			case 23:
				options.Resolver.GetFormatterWithVerify<PlantView.ViewData>().Serialize(ref writer, (PlantView.ViewData)value, options);
				return;
			case 24:
				options.Resolver.GetFormatterWithVerify<BlueprintView.ViewData>().Serialize(ref writer, (BlueprintView.ViewData)value, options);
				return;
			case 25:
				options.Resolver.GetFormatterWithVerify<TimeDisplayView.ViewData>().Serialize(ref writer, (TimeDisplayView.ViewData)value, options);
				return;
			case 26:
				options.Resolver.GetFormatterWithVerify<MoneyPopupView.ViewData>().Serialize(ref writer, (MoneyPopupView.ViewData)value, options);
				return;
			case 27:
				options.Resolver.GetFormatterWithVerify<HeatIncreaseView.ViewData>().Serialize(ref writer, (HeatIncreaseView.ViewData)value, options);
				return;
			case 28:
				options.Resolver.GetFormatterWithVerify<ItemSourceView.ViewData>().Serialize(ref writer, (ItemSourceView.ViewData)value, options);
				return;
			case 29:
				options.Resolver.GetFormatterWithVerify<CreateViewData>().Serialize(ref writer, (CreateViewData)value, options);
				return;
			case 30:
				options.Resolver.GetFormatterWithVerify<BlueprintDeskView.ViewData>().Serialize(ref writer, (BlueprintDeskView.ViewData)value, options);
				return;
			case 31:
				options.Resolver.GetFormatterWithVerify<DishSelectionIndicator.ViewData>().Serialize(ref writer, (DishSelectionIndicator.ViewData)value, options);
				return;
			case 32:
				options.Resolver.GetFormatterWithVerify<SiteView.ViewData>().Serialize(ref writer, (SiteView.ViewData)value, options);
				return;
			case 33:
				options.Resolver.GetFormatterWithVerify<LayoutView.InitialViewData>().Serialize(ref writer, (LayoutView.InitialViewData)value, options);
				return;
			case 34:
				options.Resolver.GetFormatterWithVerify<StartDayWarningView.ViewData>().Serialize(ref writer, (StartDayWarningView.ViewData)value, options);
				return;
			case 35:
				options.Resolver.GetFormatterWithVerify<SpeedrunBoardView.ViewData>().Serialize(ref writer, (SpeedrunBoardView.ViewData)value, options);
				return;
			case 36:
				options.Resolver.GetFormatterWithVerify<CrateView.ViewData>().Serialize(ref writer, (CrateView.ViewData)value, options);
				return;
			case 37:
				options.Resolver.GetFormatterWithVerify<ChairView.ViewData>().Serialize(ref writer, (ChairView.ViewData)value, options);
				return;
			case 38:
				options.Resolver.GetFormatterWithVerify<SoundEventView.ViewData>().Serialize(ref writer, (SoundEventView.ViewData)value, options);
				return;
			case 39:
				options.Resolver.GetFormatterWithVerify<EndOfDayPopupView.ViewData>().Serialize(ref writer, (EndOfDayPopupView.ViewData)value, options);
				return;
			case 40:
				options.Resolver.GetFormatterWithVerify<PlayerShoeSubview.ViewData>().Serialize(ref writer, (PlayerShoeSubview.ViewData)value, options);
				return;
			case 41:
				options.Resolver.GetFormatterWithVerify<ItemDrinksView.ViewData>().Serialize(ref writer, (ItemDrinksView.ViewData)value, options);
				return;
			case 42:
				options.Resolver.GetFormatterWithVerify<GameInfoTransferView.ViewData>().Serialize(ref writer, (GameInfoTransferView.ViewData)value, options);
				return;
			case 43:
				options.Resolver.GetFormatterWithVerify<TableIndicatorView.ViewData>().Serialize(ref writer, (TableIndicatorView.ViewData)value, options);
				return;
			case 44:
				options.Resolver.GetFormatterWithVerify<WeatherView.ViewData>().Serialize(ref writer, (WeatherView.ViewData)value, options);
				return;
			case 45:
				options.Resolver.GetFormatterWithVerify<WorkshopMachineView.ViewData>().Serialize(ref writer, (WorkshopMachineView.ViewData)value, options);
				return;
			case 46:
				options.Resolver.GetFormatterWithVerify<LoadoutPedestalView.ViewData>().Serialize(ref writer, (LoadoutPedestalView.ViewData)value, options);
				return;
			case 47:
				options.Resolver.GetFormatterWithVerify<FranchiseCardSetBubbleView.ViewData>().Serialize(ref writer, (FranchiseCardSetBubbleView.ViewData)value, options);
				return;
			case 48:
				options.Resolver.GetFormatterWithVerify<ItemStorageView.ViewData>().Serialize(ref writer, (ItemStorageView.ViewData)value, options);
				return;
			case 49:
				options.Resolver.GetFormatterWithVerify<ApplianceDrinkView.ViewData>().Serialize(ref writer, (ApplianceDrinkView.ViewData)value, options);
				return;
			case 50:
				options.Resolver.GetFormatterWithVerify<IllusionWallView.ViewData>().Serialize(ref writer, (IllusionWallView.ViewData)value, options);
				return;
			case 51:
				options.Resolver.GetFormatterWithVerify<MaintainInViewData>().Serialize(ref writer, (MaintainInViewData)value, options);
				return;
			case 52:
				options.Resolver.GetFormatterWithVerify<ParametersDisplayView.ViewData>().Serialize(ref writer, (ParametersDisplayView.ViewData)value, options);
				return;
			case 53:
				options.Resolver.GetFormatterWithVerify<PlayerHoldingSubview.ViewData>().Serialize(ref writer, (PlayerHoldingSubview.ViewData)value, options);
				return;
			case 54:
				options.Resolver.GetFormatterWithVerify<WorkshopActivatorView.ViewData>().Serialize(ref writer, (WorkshopActivatorView.ViewData)value, options);
				return;
			case 55:
				options.Resolver.GetFormatterWithVerify<LayoutDecorView.DecorationUpdates>().Serialize(ref writer, (LayoutDecorView.DecorationUpdates)value, options);
				return;
			case 56:
				options.Resolver.GetFormatterWithVerify<NewsUIView.ViewData>().Serialize(ref writer, (NewsUIView.ViewData)value, options);
				return;
			case 57:
				options.Resolver.GetFormatterWithVerify<NameplateView.ViewData>().Serialize(ref writer, (NameplateView.ViewData)value, options);
				return;
			case 58:
				options.Resolver.GetFormatterWithVerify<CrateInboxView.ViewData>().Serialize(ref writer, (CrateInboxView.ViewData)value, options);
				return;
			case 59:
				options.Resolver.GetFormatterWithVerify<FranchiseKitchenRecipeView.ViewData>().Serialize(ref writer, (FranchiseKitchenRecipeView.ViewData)value, options);
				return;
			case 60:
				options.Resolver.GetFormatterWithVerify<UpdateViewPositionData>().Serialize(ref writer, (UpdateViewPositionData)value, options);
				return;
			case 61:
				options.Resolver.GetFormatterWithVerify<DishIndicatorView.ViewData>().Serialize(ref writer, (DishIndicatorView.ViewData)value, options);
				return;
			case 62:
				options.Resolver.GetFormatterWithVerify<GenericChoiceView.ViewData>().Serialize(ref writer, (GenericChoiceView.ViewData)value, options);
				return;
			case 63:
				options.Resolver.GetFormatterWithVerify<AutoPartnerView.ViewData>().Serialize(ref writer, (AutoPartnerView.ViewData)value, options);
				return;
			case 64:
				options.Resolver.GetFormatterWithVerify<GenericPopupView.ViewData>().Serialize(ref writer, (GenericPopupView.ViewData)value, options);
				return;
			case 65:
				options.Resolver.GetFormatterWithVerify<DishChoiceView.ViewData>().Serialize(ref writer, (DishChoiceView.ViewData)value, options);
				return;
			case 66:
				options.Resolver.GetFormatterWithVerify<HeldApplianceView.ViewData>().Serialize(ref writer, (HeldApplianceView.ViewData)value, options);
				return;
			case 67:
				options.Resolver.GetFormatterWithVerify<UpgradesTrackView.ViewData>().Serialize(ref writer, (UpgradesTrackView.ViewData)value, options);
				return;
			case 68:
				options.Resolver.GetFormatterWithVerify<TransitionPopupView.ViewData>().Serialize(ref writer, (TransitionPopupView.ViewData)value, options);
				return;
			case 69:
				options.Resolver.GetFormatterWithVerify<BlueprintStoreView.ViewData>().Serialize(ref writer, (BlueprintStoreView.ViewData)value, options);
				return;
			case 70:
				options.Resolver.GetFormatterWithVerify<LayoutChoiceView.ViewData>().Serialize(ref writer, (LayoutChoiceView.ViewData)value, options);
				return;
			case 71:
				options.Resolver.GetFormatterWithVerify<FranchiseCardSetView.ViewData>().Serialize(ref writer, (FranchiseCardSetView.ViewData)value, options);
				return;
			case 72:
				options.Resolver.GetFormatterWithVerify<ExpTrackView.ViewData>().Serialize(ref writer, (ExpTrackView.ViewData)value, options);
				return;
			case 73:
				options.Resolver.GetFormatterWithVerify<RemoveLayoutDoorsView.ViewData>().Serialize(ref writer, (RemoveLayoutDoorsView.ViewData)value, options);
				return;
			case 74:
				options.Resolver.GetFormatterWithVerify<EndgamePopupView.ViewData>().Serialize(ref writer, (EndgamePopupView.ViewData)value, options);
				return;
			case 75:
				options.Resolver.GetFormatterWithVerify<ApplianceInteractorView.ViewData>().Serialize(ref writer, (ApplianceInteractorView.ViewData)value, options);
				return;
			case 76:
				options.Resolver.GetFormatterWithVerify<NewsItemView.ViewData>().Serialize(ref writer, (NewsItemView.ViewData)value, options);
				return;
			case 77:
				options.Resolver.GetFormatterWithVerify<GhostChairView.ViewData>().Serialize(ref writer, (GhostChairView.ViewData)value, options);
				return;
			case 78:
				options.Resolver.GetFormatterWithVerify<GenericPromptIndicatorView.ViewData>().Serialize(ref writer, (GenericPromptIndicatorView.ViewData)value, options);
				return;
			case 79:
				options.Resolver.GetFormatterWithVerify<ProgressView.ViewData>().Serialize(ref writer, (ProgressView.ViewData)value, options);
				return;
			case 80:
				options.Resolver.GetFormatterWithVerify<ApplianceProcessView.ViewData>().Serialize(ref writer, (ApplianceProcessView.ViewData)value, options);
				return;
			case 81:
				options.Resolver.GetFormatterWithVerify<StartGameTextView.ViewData>().Serialize(ref writer, (StartGameTextView.ViewData)value, options);
				return;
			case 82:
				options.Resolver.GetFormatterWithVerify<GrantExpView.ViewData>().Serialize(ref writer, (GrantExpView.ViewData)value, options);
				return;
			case 83:
				options.Resolver.GetFormatterWithVerify<ContractBubbleView.ViewData>().Serialize(ref writer, (ContractBubbleView.ViewData)value, options);
				return;
			case 84:
				options.Resolver.GetFormatterWithVerify<EndPracticeView.ViewData>().Serialize(ref writer, (EndPracticeView.ViewData)value, options);
				return;
			case 85:
				options.Resolver.GetFormatterWithVerify<WaterTankView.ViewData>().Serialize(ref writer, (WaterTankView.ViewData)value, options);
				return;
			case 86:
				options.Resolver.GetFormatterWithVerify<TutorialBubbleView.ViewData>().Serialize(ref writer, (TutorialBubbleView.ViewData)value, options);
				return;
			case 87:
				options.Resolver.GetFormatterWithVerify<ItemView.ViewData>().Serialize(ref writer, (ItemView.ViewData)value, options);
				return;
			case 88:
				options.Resolver.GetFormatterWithVerify<OutfitSelectorView.ViewData>().Serialize(ref writer, (OutfitSelectorView.ViewData)value, options);
				return;
			case 89:
				options.Resolver.GetFormatterWithVerify<LoadLocationView.ViewData>().Serialize(ref writer, (LoadLocationView.ViewData)value, options);
				return;
			case 90:
				options.Resolver.GetFormatterWithVerify<ApplianceInteractionView.ViewData>().Serialize(ref writer, (ApplianceInteractionView.ViewData)value, options);
				return;
			case 91:
				options.Resolver.GetFormatterWithVerify<DrawPathableGhostView.ViewData>().Serialize(ref writer, (DrawPathableGhostView.ViewData)value, options);
				return;
			case 92:
				options.Resolver.GetFormatterWithVerify<ApplianceSpeedModifierView.ViewData>().Serialize(ref writer, (ApplianceSpeedModifierView.ViewData)value, options);
				return;
			case 93:
				options.Resolver.GetFormatterWithVerify<VariableProviderView.ViewData>().Serialize(ref writer, (VariableProviderView.ViewData)value, options);
				return;
			case 94:
				options.Resolver.GetFormatterWithVerify<ApplianceGhostView.ViewData>().Serialize(ref writer, (ApplianceGhostView.ViewData)value, options);
				return;
			case 95:
				options.Resolver.GetFormatterWithVerify<CardPedestalView.ViewData>().Serialize(ref writer, (CardPedestalView.ViewData)value, options);
				return;
			case 96:
				options.Resolver.GetFormatterWithVerify<TwitchOptionsView.ViewData>().Serialize(ref writer, (TwitchOptionsView.ViewData)value, options);
				return;
			case 97:
				options.Resolver.GetFormatterWithVerify<FixedDishView.ViewData>().Serialize(ref writer, (FixedDishView.ViewData)value, options);
				return;
			case 98:
				options.Resolver.GetFormatterWithVerify<BinView.ViewData>().Serialize(ref writer, (BinView.ViewData)value, options);
				return;
			case 99:
				options.Resolver.GetFormatterWithVerify<SplittableItemView.ViewData>().Serialize(ref writer, (SplittableItemView.ViewData)value, options);
				return;
			case 100:
				options.Resolver.GetFormatterWithVerify<UnlockSelectPopupView.ViewData>().Serialize(ref writer, (UnlockSelectPopupView.ViewData)value, options);
				return;
			case 101:
				options.Resolver.GetFormatterWithVerify<ProfileEditorView.ViewData>().Serialize(ref writer, (ProfileEditorView.ViewData)value, options);
				return;
			case 102:
				options.Resolver.GetFormatterWithVerify<InstantProcessToolView.ViewData>().Serialize(ref writer, (InstantProcessToolView.ViewData)value, options);
				return;
			case 103:
				options.Resolver.GetFormatterWithVerify<LimitedItemSourceView.ViewData>().Serialize(ref writer, (LimitedItemSourceView.ViewData)value, options);
				return;
			case 104:
				options.Resolver.GetFormatterWithVerify<ContractChoiceView.ViewData>().Serialize(ref writer, (ContractChoiceView.ViewData)value, options);
				return;
			case 105:
				options.Resolver.GetFormatterWithVerify<CostumeChangeIndicator.ViewData>().Serialize(ref writer, (CostumeChangeIndicator.ViewData)value, options);
				return;
			case 106:
				options.Resolver.GetFormatterWithVerify<DayDisplayView.ViewData>().Serialize(ref writer, (DayDisplayView.ViewData)value, options);
				return;
			case 107:
				options.Resolver.GetFormatterWithVerify<GroupSelectorView.ViewData>().Serialize(ref writer, (GroupSelectorView.ViewData)value, options);
				return;
			case 108:
				options.Resolver.GetFormatterWithVerify<ItemVariableStorageView.ViewData>().Serialize(ref writer, (ItemVariableStorageView.ViewData)value, options);
				return;
			case 109:
				options.Resolver.GetFormatterWithVerify<CardsSubview.ViewData>().Serialize(ref writer, (CardsSubview.ViewData)value, options);
				return;
			case 110:
				options.Resolver.GetFormatterWithVerify<CompostHeapView.ViewData>().Serialize(ref writer, (CompostHeapView.ViewData)value, options);
				return;
			case 111:
				options.Resolver.GetFormatterWithVerify<SeedInfoView.ViewData>().Serialize(ref writer, (SeedInfoView.ViewData)value, options);
				return;
			case 112:
				options.Resolver.GetFormatterWithVerify<PlantPotView.ViewData>().Serialize(ref writer, (PlantPotView.ViewData)value, options);
				return;
			case 113:
				options.Resolver.GetFormatterWithVerify<RerollBlueprintView.ViewData>().Serialize(ref writer, (RerollBlueprintView.ViewData)value, options);
				return;
			case 114:
				options.Resolver.GetFormatterWithVerify<StarIncreaseView.ViewData>().Serialize(ref writer, (StarIncreaseView.ViewData)value, options);
				return;
			case 115:
				options.Resolver.GetFormatterWithVerify<OpenFrontDoorView.ViewData>().Serialize(ref writer, (OpenFrontDoorView.ViewData)value, options);
				return;
			case 116:
				options.Resolver.GetFormatterWithVerify<AchievementTrackView.ViewData>().Serialize(ref writer, (AchievementTrackView.ViewData)value, options);
				return;
			case 117:
				options.Resolver.GetFormatterWithVerify<AchievementDistributionView.ViewData>().Serialize(ref writer, (AchievementDistributionView.ViewData)value, options);
				return;
			case 118:
				options.Resolver.GetFormatterWithVerify<ItemCollectionView.ViewData>().Serialize(ref writer, (ItemCollectionView.ViewData)value, options);
				return;
			case 119:
				options.Resolver.GetFormatterWithVerify<PlayerPingView.ViewData>().Serialize(ref writer, (PlayerPingView.ViewData)value, options);
				return;
			case 120:
				options.Resolver.GetFormatterWithVerify<PlayerColourView.ViewData>().Serialize(ref writer, (PlayerColourView.ViewData)value, options);
				return;
			case 121:
				options.Resolver.GetFormatterWithVerify<SeededRunIndicatorView.ViewData>().Serialize(ref writer, (SeededRunIndicatorView.ViewData)value, options);
				return;
			case 122:
				options.Resolver.GetFormatterWithVerify<PlayerView.ViewData>().Serialize(ref writer, (PlayerView.ViewData)value, options);
				return;
			case 123:
				options.Resolver.GetFormatterWithVerify<CustomerView.ViewData>().Serialize(ref writer, (CustomerView.ViewData)value, options);
				return;
			case 124:
				options.Resolver.GetFormatterWithVerify<CustomerIndicatorView.ViewData>().Serialize(ref writer, (CustomerIndicatorView.ViewData)value, options);
				return;
			case 125:
				options.Resolver.GetFormatterWithVerify<PlayerCosmeticSubview.ViewData>().Serialize(ref writer, (PlayerCosmeticSubview.ViewData)value, options);
				return;
			default:
				return;
			}
		}

		// Token: 0x06000146 RID: 326 RVA: 0x0000D1EC File Offset: 0x0000B3EC
		public IViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			if (reader.ReadArrayHeader() != 2)
			{
				throw new InvalidOperationException("Invalid Union data was detected. Type:global::Kitchen.IViewData");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadInt32();
			if (!this.keyToJumpMap.TryGetValue(num, out num))
			{
				num = -1;
			}
			IViewData viewData = null;
			switch (num)
			{
			case 0:
				viewData = options.Resolver.GetFormatterWithVerify<ConveyItemsView.ViewData>().Deserialize(ref reader, options);
				break;
			case 1:
				viewData = options.Resolver.GetFormatterWithVerify<DiscountDeskView.ViewData>().Deserialize(ref reader, options);
				break;
			case 2:
				viewData = options.Resolver.GetFormatterWithVerify<CustomerNameSubview.ViewData>().Deserialize(ref reader, options);
				break;
			case 3:
				viewData = options.Resolver.GetFormatterWithVerify<LimitedItemSourceLightsView.ViewData>().Deserialize(ref reader, options);
				break;
			case 4:
				viewData = options.Resolver.GetFormatterWithVerify<ISpecificViewData>().Deserialize(ref reader, options);
				break;
			case 5:
				viewData = options.Resolver.GetFormatterWithVerify<ItemHolderView.ItemHolderData>().Deserialize(ref reader, options);
				break;
			case 6:
				viewData = options.Resolver.GetFormatterWithVerify<CardSelectorView.ViewData>().Deserialize(ref reader, options);
				break;
			case 7:
				viewData = options.Resolver.GetFormatterWithVerify<EventIndicatorView.ViewData>().Deserialize(ref reader, options);
				break;
			case 8:
				viewData = options.Resolver.GetFormatterWithVerify<TeleportItemsView.ViewData>().Deserialize(ref reader, options);
				break;
			case 9:
				viewData = options.Resolver.GetFormatterWithVerify<DestroyViewData>().Deserialize(ref reader, options);
				break;
			case 10:
				viewData = options.Resolver.GetFormatterWithVerify<MoneyDisplayView.ViewData>().Deserialize(ref reader, options);
				break;
			case 11:
				viewData = options.Resolver.GetFormatterWithVerify<InfoManagerViewData>().Deserialize(ref reader, options);
				break;
			case 12:
				viewData = options.Resolver.GetFormatterWithVerify<ApplianceDecorationView.ViewData>().Deserialize(ref reader, options);
				break;
			case 13:
				viewData = options.Resolver.GetFormatterWithVerify<HeatSelectorView.ViewData>().Deserialize(ref reader, options);
				break;
			case 14:
				viewData = options.Resolver.GetFormatterWithVerify<ApplianceView.ViewData>().Deserialize(ref reader, options);
				break;
			case 15:
				viewData = options.Resolver.GetFormatterWithVerify<ApplianceInfoView.ViewData>().Deserialize(ref reader, options);
				break;
			case 16:
				viewData = options.Resolver.GetFormatterWithVerify<CreateFranchiseTextView.ViewData>().Deserialize(ref reader, options);
				break;
			case 17:
				viewData = options.Resolver.GetFormatterWithVerify<WorkshopOutputView.ViewData>().Deserialize(ref reader, options);
				break;
			case 18:
				viewData = options.Resolver.GetFormatterWithVerify<CardScrapperView.ViewData>().Deserialize(ref reader, options);
				break;
			case 19:
				viewData = options.Resolver.GetFormatterWithVerify<SetShoesView.ViewData>().Deserialize(ref reader, options);
				break;
			case 20:
				viewData = options.Resolver.GetFormatterWithVerify<AttachmentView.ViewData>().Deserialize(ref reader, options);
				break;
			case 21:
				viewData = options.Resolver.GetFormatterWithVerify<SteamRichPresenceView.ViewData>().Deserialize(ref reader, options);
				break;
			case 22:
				viewData = options.Resolver.GetFormatterWithVerify<SettingSelectorView.ViewData>().Deserialize(ref reader, options);
				break;
			case 23:
				viewData = options.Resolver.GetFormatterWithVerify<PlantView.ViewData>().Deserialize(ref reader, options);
				break;
			case 24:
				viewData = options.Resolver.GetFormatterWithVerify<BlueprintView.ViewData>().Deserialize(ref reader, options);
				break;
			case 25:
				viewData = options.Resolver.GetFormatterWithVerify<TimeDisplayView.ViewData>().Deserialize(ref reader, options);
				break;
			case 26:
				viewData = options.Resolver.GetFormatterWithVerify<MoneyPopupView.ViewData>().Deserialize(ref reader, options);
				break;
			case 27:
				viewData = options.Resolver.GetFormatterWithVerify<HeatIncreaseView.ViewData>().Deserialize(ref reader, options);
				break;
			case 28:
				viewData = options.Resolver.GetFormatterWithVerify<ItemSourceView.ViewData>().Deserialize(ref reader, options);
				break;
			case 29:
				viewData = options.Resolver.GetFormatterWithVerify<CreateViewData>().Deserialize(ref reader, options);
				break;
			case 30:
				viewData = options.Resolver.GetFormatterWithVerify<BlueprintDeskView.ViewData>().Deserialize(ref reader, options);
				break;
			case 31:
				viewData = options.Resolver.GetFormatterWithVerify<DishSelectionIndicator.ViewData>().Deserialize(ref reader, options);
				break;
			case 32:
				viewData = options.Resolver.GetFormatterWithVerify<SiteView.ViewData>().Deserialize(ref reader, options);
				break;
			case 33:
				viewData = options.Resolver.GetFormatterWithVerify<LayoutView.InitialViewData>().Deserialize(ref reader, options);
				break;
			case 34:
				viewData = options.Resolver.GetFormatterWithVerify<StartDayWarningView.ViewData>().Deserialize(ref reader, options);
				break;
			case 35:
				viewData = options.Resolver.GetFormatterWithVerify<SpeedrunBoardView.ViewData>().Deserialize(ref reader, options);
				break;
			case 36:
				viewData = options.Resolver.GetFormatterWithVerify<CrateView.ViewData>().Deserialize(ref reader, options);
				break;
			case 37:
				viewData = options.Resolver.GetFormatterWithVerify<ChairView.ViewData>().Deserialize(ref reader, options);
				break;
			case 38:
				viewData = options.Resolver.GetFormatterWithVerify<SoundEventView.ViewData>().Deserialize(ref reader, options);
				break;
			case 39:
				viewData = options.Resolver.GetFormatterWithVerify<EndOfDayPopupView.ViewData>().Deserialize(ref reader, options);
				break;
			case 40:
				viewData = options.Resolver.GetFormatterWithVerify<PlayerShoeSubview.ViewData>().Deserialize(ref reader, options);
				break;
			case 41:
				viewData = options.Resolver.GetFormatterWithVerify<ItemDrinksView.ViewData>().Deserialize(ref reader, options);
				break;
			case 42:
				viewData = options.Resolver.GetFormatterWithVerify<GameInfoTransferView.ViewData>().Deserialize(ref reader, options);
				break;
			case 43:
				viewData = options.Resolver.GetFormatterWithVerify<TableIndicatorView.ViewData>().Deserialize(ref reader, options);
				break;
			case 44:
				viewData = options.Resolver.GetFormatterWithVerify<WeatherView.ViewData>().Deserialize(ref reader, options);
				break;
			case 45:
				viewData = options.Resolver.GetFormatterWithVerify<WorkshopMachineView.ViewData>().Deserialize(ref reader, options);
				break;
			case 46:
				viewData = options.Resolver.GetFormatterWithVerify<LoadoutPedestalView.ViewData>().Deserialize(ref reader, options);
				break;
			case 47:
				viewData = options.Resolver.GetFormatterWithVerify<FranchiseCardSetBubbleView.ViewData>().Deserialize(ref reader, options);
				break;
			case 48:
				viewData = options.Resolver.GetFormatterWithVerify<ItemStorageView.ViewData>().Deserialize(ref reader, options);
				break;
			case 49:
				viewData = options.Resolver.GetFormatterWithVerify<ApplianceDrinkView.ViewData>().Deserialize(ref reader, options);
				break;
			case 50:
				viewData = options.Resolver.GetFormatterWithVerify<IllusionWallView.ViewData>().Deserialize(ref reader, options);
				break;
			case 51:
				viewData = options.Resolver.GetFormatterWithVerify<MaintainInViewData>().Deserialize(ref reader, options);
				break;
			case 52:
				viewData = options.Resolver.GetFormatterWithVerify<ParametersDisplayView.ViewData>().Deserialize(ref reader, options);
				break;
			case 53:
				viewData = options.Resolver.GetFormatterWithVerify<PlayerHoldingSubview.ViewData>().Deserialize(ref reader, options);
				break;
			case 54:
				viewData = options.Resolver.GetFormatterWithVerify<WorkshopActivatorView.ViewData>().Deserialize(ref reader, options);
				break;
			case 55:
				viewData = options.Resolver.GetFormatterWithVerify<LayoutDecorView.DecorationUpdates>().Deserialize(ref reader, options);
				break;
			case 56:
				viewData = options.Resolver.GetFormatterWithVerify<NewsUIView.ViewData>().Deserialize(ref reader, options);
				break;
			case 57:
				viewData = options.Resolver.GetFormatterWithVerify<NameplateView.ViewData>().Deserialize(ref reader, options);
				break;
			case 58:
				viewData = options.Resolver.GetFormatterWithVerify<CrateInboxView.ViewData>().Deserialize(ref reader, options);
				break;
			case 59:
				viewData = options.Resolver.GetFormatterWithVerify<FranchiseKitchenRecipeView.ViewData>().Deserialize(ref reader, options);
				break;
			case 60:
				viewData = options.Resolver.GetFormatterWithVerify<UpdateViewPositionData>().Deserialize(ref reader, options);
				break;
			case 61:
				viewData = options.Resolver.GetFormatterWithVerify<DishIndicatorView.ViewData>().Deserialize(ref reader, options);
				break;
			case 62:
				viewData = options.Resolver.GetFormatterWithVerify<GenericChoiceView.ViewData>().Deserialize(ref reader, options);
				break;
			case 63:
				viewData = options.Resolver.GetFormatterWithVerify<AutoPartnerView.ViewData>().Deserialize(ref reader, options);
				break;
			case 64:
				viewData = options.Resolver.GetFormatterWithVerify<GenericPopupView.ViewData>().Deserialize(ref reader, options);
				break;
			case 65:
				viewData = options.Resolver.GetFormatterWithVerify<DishChoiceView.ViewData>().Deserialize(ref reader, options);
				break;
			case 66:
				viewData = options.Resolver.GetFormatterWithVerify<HeldApplianceView.ViewData>().Deserialize(ref reader, options);
				break;
			case 67:
				viewData = options.Resolver.GetFormatterWithVerify<UpgradesTrackView.ViewData>().Deserialize(ref reader, options);
				break;
			case 68:
				viewData = options.Resolver.GetFormatterWithVerify<TransitionPopupView.ViewData>().Deserialize(ref reader, options);
				break;
			case 69:
				viewData = options.Resolver.GetFormatterWithVerify<BlueprintStoreView.ViewData>().Deserialize(ref reader, options);
				break;
			case 70:
				viewData = options.Resolver.GetFormatterWithVerify<LayoutChoiceView.ViewData>().Deserialize(ref reader, options);
				break;
			case 71:
				viewData = options.Resolver.GetFormatterWithVerify<FranchiseCardSetView.ViewData>().Deserialize(ref reader, options);
				break;
			case 72:
				viewData = options.Resolver.GetFormatterWithVerify<ExpTrackView.ViewData>().Deserialize(ref reader, options);
				break;
			case 73:
				viewData = options.Resolver.GetFormatterWithVerify<RemoveLayoutDoorsView.ViewData>().Deserialize(ref reader, options);
				break;
			case 74:
				viewData = options.Resolver.GetFormatterWithVerify<EndgamePopupView.ViewData>().Deserialize(ref reader, options);
				break;
			case 75:
				viewData = options.Resolver.GetFormatterWithVerify<ApplianceInteractorView.ViewData>().Deserialize(ref reader, options);
				break;
			case 76:
				viewData = options.Resolver.GetFormatterWithVerify<NewsItemView.ViewData>().Deserialize(ref reader, options);
				break;
			case 77:
				viewData = options.Resolver.GetFormatterWithVerify<GhostChairView.ViewData>().Deserialize(ref reader, options);
				break;
			case 78:
				viewData = options.Resolver.GetFormatterWithVerify<GenericPromptIndicatorView.ViewData>().Deserialize(ref reader, options);
				break;
			case 79:
				viewData = options.Resolver.GetFormatterWithVerify<ProgressView.ViewData>().Deserialize(ref reader, options);
				break;
			case 80:
				viewData = options.Resolver.GetFormatterWithVerify<ApplianceProcessView.ViewData>().Deserialize(ref reader, options);
				break;
			case 81:
				viewData = options.Resolver.GetFormatterWithVerify<StartGameTextView.ViewData>().Deserialize(ref reader, options);
				break;
			case 82:
				viewData = options.Resolver.GetFormatterWithVerify<GrantExpView.ViewData>().Deserialize(ref reader, options);
				break;
			case 83:
				viewData = options.Resolver.GetFormatterWithVerify<ContractBubbleView.ViewData>().Deserialize(ref reader, options);
				break;
			case 84:
				viewData = options.Resolver.GetFormatterWithVerify<EndPracticeView.ViewData>().Deserialize(ref reader, options);
				break;
			case 85:
				viewData = options.Resolver.GetFormatterWithVerify<WaterTankView.ViewData>().Deserialize(ref reader, options);
				break;
			case 86:
				viewData = options.Resolver.GetFormatterWithVerify<TutorialBubbleView.ViewData>().Deserialize(ref reader, options);
				break;
			case 87:
				viewData = options.Resolver.GetFormatterWithVerify<ItemView.ViewData>().Deserialize(ref reader, options);
				break;
			case 88:
				viewData = options.Resolver.GetFormatterWithVerify<OutfitSelectorView.ViewData>().Deserialize(ref reader, options);
				break;
			case 89:
				viewData = options.Resolver.GetFormatterWithVerify<LoadLocationView.ViewData>().Deserialize(ref reader, options);
				break;
			case 90:
				viewData = options.Resolver.GetFormatterWithVerify<ApplianceInteractionView.ViewData>().Deserialize(ref reader, options);
				break;
			case 91:
				viewData = options.Resolver.GetFormatterWithVerify<DrawPathableGhostView.ViewData>().Deserialize(ref reader, options);
				break;
			case 92:
				viewData = options.Resolver.GetFormatterWithVerify<ApplianceSpeedModifierView.ViewData>().Deserialize(ref reader, options);
				break;
			case 93:
				viewData = options.Resolver.GetFormatterWithVerify<VariableProviderView.ViewData>().Deserialize(ref reader, options);
				break;
			case 94:
				viewData = options.Resolver.GetFormatterWithVerify<ApplianceGhostView.ViewData>().Deserialize(ref reader, options);
				break;
			case 95:
				viewData = options.Resolver.GetFormatterWithVerify<CardPedestalView.ViewData>().Deserialize(ref reader, options);
				break;
			case 96:
				viewData = options.Resolver.GetFormatterWithVerify<TwitchOptionsView.ViewData>().Deserialize(ref reader, options);
				break;
			case 97:
				viewData = options.Resolver.GetFormatterWithVerify<FixedDishView.ViewData>().Deserialize(ref reader, options);
				break;
			case 98:
				viewData = options.Resolver.GetFormatterWithVerify<BinView.ViewData>().Deserialize(ref reader, options);
				break;
			case 99:
				viewData = options.Resolver.GetFormatterWithVerify<SplittableItemView.ViewData>().Deserialize(ref reader, options);
				break;
			case 100:
				viewData = options.Resolver.GetFormatterWithVerify<UnlockSelectPopupView.ViewData>().Deserialize(ref reader, options);
				break;
			case 101:
				viewData = options.Resolver.GetFormatterWithVerify<ProfileEditorView.ViewData>().Deserialize(ref reader, options);
				break;
			case 102:
				viewData = options.Resolver.GetFormatterWithVerify<InstantProcessToolView.ViewData>().Deserialize(ref reader, options);
				break;
			case 103:
				viewData = options.Resolver.GetFormatterWithVerify<LimitedItemSourceView.ViewData>().Deserialize(ref reader, options);
				break;
			case 104:
				viewData = options.Resolver.GetFormatterWithVerify<ContractChoiceView.ViewData>().Deserialize(ref reader, options);
				break;
			case 105:
				viewData = options.Resolver.GetFormatterWithVerify<CostumeChangeIndicator.ViewData>().Deserialize(ref reader, options);
				break;
			case 106:
				viewData = options.Resolver.GetFormatterWithVerify<DayDisplayView.ViewData>().Deserialize(ref reader, options);
				break;
			case 107:
				viewData = options.Resolver.GetFormatterWithVerify<GroupSelectorView.ViewData>().Deserialize(ref reader, options);
				break;
			case 108:
				viewData = options.Resolver.GetFormatterWithVerify<ItemVariableStorageView.ViewData>().Deserialize(ref reader, options);
				break;
			case 109:
				viewData = options.Resolver.GetFormatterWithVerify<CardsSubview.ViewData>().Deserialize(ref reader, options);
				break;
			case 110:
				viewData = options.Resolver.GetFormatterWithVerify<CompostHeapView.ViewData>().Deserialize(ref reader, options);
				break;
			case 111:
				viewData = options.Resolver.GetFormatterWithVerify<SeedInfoView.ViewData>().Deserialize(ref reader, options);
				break;
			case 112:
				viewData = options.Resolver.GetFormatterWithVerify<PlantPotView.ViewData>().Deserialize(ref reader, options);
				break;
			case 113:
				viewData = options.Resolver.GetFormatterWithVerify<RerollBlueprintView.ViewData>().Deserialize(ref reader, options);
				break;
			case 114:
				viewData = options.Resolver.GetFormatterWithVerify<StarIncreaseView.ViewData>().Deserialize(ref reader, options);
				break;
			case 115:
				viewData = options.Resolver.GetFormatterWithVerify<OpenFrontDoorView.ViewData>().Deserialize(ref reader, options);
				break;
			case 116:
				viewData = options.Resolver.GetFormatterWithVerify<AchievementTrackView.ViewData>().Deserialize(ref reader, options);
				break;
			case 117:
				viewData = options.Resolver.GetFormatterWithVerify<AchievementDistributionView.ViewData>().Deserialize(ref reader, options);
				break;
			case 118:
				viewData = options.Resolver.GetFormatterWithVerify<ItemCollectionView.ViewData>().Deserialize(ref reader, options);
				break;
			case 119:
				viewData = options.Resolver.GetFormatterWithVerify<PlayerPingView.ViewData>().Deserialize(ref reader, options);
				break;
			case 120:
				viewData = options.Resolver.GetFormatterWithVerify<PlayerColourView.ViewData>().Deserialize(ref reader, options);
				break;
			case 121:
				viewData = options.Resolver.GetFormatterWithVerify<SeededRunIndicatorView.ViewData>().Deserialize(ref reader, options);
				break;
			case 122:
				viewData = options.Resolver.GetFormatterWithVerify<PlayerView.ViewData>().Deserialize(ref reader, options);
				break;
			case 123:
				viewData = options.Resolver.GetFormatterWithVerify<CustomerView.ViewData>().Deserialize(ref reader, options);
				break;
			case 124:
				viewData = options.Resolver.GetFormatterWithVerify<CustomerIndicatorView.ViewData>().Deserialize(ref reader, options);
				break;
			case 125:
				viewData = options.Resolver.GetFormatterWithVerify<PlayerCosmeticSubview.ViewData>().Deserialize(ref reader, options);
				break;
			default:
				reader.Skip();
				break;
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return viewData;
		}

		// Token: 0x04000012 RID: 18
		private readonly Dictionary<RuntimeTypeHandle, KeyValuePair<int, int>> typeToKeyAndJumpMap;

		// Token: 0x04000013 RID: 19
		private readonly Dictionary<int, int> keyToJumpMap;
	}
}
