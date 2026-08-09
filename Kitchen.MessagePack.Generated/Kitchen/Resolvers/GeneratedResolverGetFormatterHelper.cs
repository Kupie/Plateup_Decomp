using System;
using System.Collections.Generic;
using Controllers;
using Huey.Core.Utilities;
using Kitchen.Formatters.Controllers;
using Kitchen.Formatters.Huey.Core.Utilities;
using Kitchen.Formatters.Kitchen;
using Kitchen.Formatters.Kitchen.Layouts;
using Kitchen.Formatters.Kitchen.Layouts.Features;
using Kitchen.Formatters.Kitchen.Modules;
using Kitchen.Formatters.Kitchen.NetworkSupport;
using Kitchen.Formatters.Kitchen.ShopBuilder;
using Kitchen.Formatters.KitchenData;
using Kitchen.Formatters.Platforms;
using Kitchen.Layouts;
using Kitchen.Layouts.Features;
using Kitchen.Modules;
using Kitchen.NetworkSupport;
using Kitchen.ShopBuilder;
using KitchenData;
using MessagePack.Formatters;
using Platforms;
using UnityEngine;

namespace Kitchen.Resolvers
{
	// Token: 0x02000006 RID: 6
	internal static class GeneratedResolverGetFormatterHelper
	{
		// Token: 0x0600000B RID: 11 RVA: 0x00003884 File Offset: 0x00001A84
		internal static object GetFormatter(Type t)
		{
			int num;
			if (!GeneratedResolverGetFormatterHelper.lookup.TryGetValue(t, out num))
			{
				return null;
			}
			switch (num)
			{
			case 0:
				return new ValueTupleFormatter<Vector3, Vector3>();
			case 1:
				return new OptionalFormatter<CModifiers>();
			case 2:
				return new OptionalFormatter<CPersistentItemSlot>();
			case 3:
				return new OptionalFormatter<CPlant>();
			case 4:
				return new OptionalFormatter<CSeedling>();
			case 5:
				return new OptionalFormatter<CUpgrade>();
			case 6:
				return new DictionaryFormatter<LayoutPosition, Room>();
			case 7:
				return new DictionaryFormatter<int, int>();
			case 8:
				return new DictionaryFormatter<string, PlayerProfile>();
			case 9:
				return new DictionaryFormatter<string, string>();
			case 10:
				return new HashSetFormatter<int>();
			case 11:
				return new HashSetFormatter<string>();
			case 12:
				return new ListFormatter<ValueTuple<Vector3, Vector3>>();
			case 13:
				return new ListFormatter<FileSystemInMemory.VFSEntity>();
			case 14:
				return new ListFormatter<INetworkData>();
			case 15:
				return new ListFormatter<InfoManagerPeerDetail>();
			case 16:
				return new ListFormatter<InfoManagerPlayerDetail>();
			case 17:
				return new ListFormatter<InfoManagerResponseUpdate>();
			case 18:
				return new ListFormatter<ISaveObject>();
			case 19:
				return new ListFormatter<ItemCollectionView.ItemData>();
			case 20:
				return new ListFormatter<Feature>();
			case 21:
				return new ListFormatter<PlayerInputData>();
			case 22:
				return new ListFormatter<int>();
			case 23:
				return new ListFormatter<string>();
			case 24:
				return new ListFormatter<Vector3>();
			case 25:
				return new ButtonFormatter();
			case 26:
				return new ButtonStateFormatter();
			case 27:
				return new GameStateRequestFormatter();
			case 28:
				return new CApplianceInfo_ApplianceInfoModeFormatter();
			case 29:
				return new CConveyPushItems_ConveyStateFormatter();
			case 30:
				return new CCustomerState_StateFormatter();
			case 31:
				return new CommandTypeFormatter();
			case 32:
				return new EventTypeFormatter();
			case 33:
				return new FixedDishReasonFormatter();
			case 34:
				return new GenericChoiceDecisionFormatter();
			case 35:
				return new GenericChoiceTypeFormatter();
			case 36:
				return new InputIndicatorMessageFormatter();
			case 37:
				return new KickReasonFormatter();
			case 38:
				return new FeatureTypeFormatter();
			case 39:
				return new RoomTypeFormatter();
			case 40:
				return new LossReasonFormatter();
			case 41:
				return new MessageTypeFormatter();
			case 42:
				return new InputPromptAnimationFormatter();
			case 43:
				return new ConnectionTypeFormatter();
			case 44:
				return new OrientationFormatter();
			case 45:
				return new PlayerOutfitFormatter();
			case 46:
				return new ProfileFlagsFormatter();
			case 47:
				return new SaveStateFormatter();
			case 48:
				return new SceneTypeFormatter();
			case 49:
				return new ShopStapleTypeFormatter();
			case 50:
				return new SLoadoutStatus_RequiredActionsFormatter();
			case 51:
				return new StartDayWarningFormatter();
			case 52:
				return new UnlockRewardTypeFormatter();
			case 53:
				return new UnlockSelectPopupView_ActionsFormatter();
			case 54:
				return new UnlockSelectPopupView_ChoiceFormatter();
			case 55:
				return new ViewModeFormatter();
			case 56:
				return new ViewTypeFormatter();
			case 57:
				return new WarningLevelFormatter();
			case 58:
				return new DecorationTypeFormatter();
			case 59:
				return new DisplayedPatienceFactorFormatter();
			case 60:
				return new NewsItemTypeFormatter();
			case 61:
				return new PatienceReasonFormatter();
			case 62:
				return new PlayerShoeFormatter();
			case 63:
				return new PopupTypeFormatter();
			case 64:
				return new SoundEventFormatter();
			case 65:
				return new TutorialMessageFormatter();
			case 66:
				return new WeatherModeFormatter();
			case 67:
				return new PlatformTypeFormatter();
			case 68:
				return new ICommandDataFormatter();
			case 69:
				return new ICommandUpdateFormatter();
			case 70:
				return new IManagedPopupDataFormatter();
			case 71:
				return new INetworkDataFormatter();
			case 72:
				return new IResponseDataFormatter();
			case 73:
				return new ISaveObjectFormatter();
			case 74:
				return new IViewDataFormatter();
			case 75:
				return new InputStateFormatter();
			case 76:
				return new InputUpdateEventFormatter();
			case 77:
				return new SerializableVector2Formatter();
			case 78:
				return new SourceIdentifierFormatter();
			case 79:
				return new FileSystemInMemoryFormatter();
			case 80:
				return new FileSystemInMemory_VFSEntityFormatter();
			case 81:
				return new AchievementDistributionView_ViewDataFormatter();
			case 82:
				return new AchievementTrackView_ViewDataFormatter();
			case 83:
				return new ApplianceDecorationView_ViewDataFormatter();
			case 84:
				return new ApplianceDrinkView_ViewDataFormatter();
			case 85:
				return new ApplianceGhostView_ViewDataFormatter();
			case 86:
				return new ApplianceInfoView_ViewDataFormatter();
			case 87:
				return new ApplianceInteractionView_ViewDataFormatter();
			case 88:
				return new ApplianceInteractorView_ViewDataFormatter();
			case 89:
				return new ApplianceProcessView_ViewDataFormatter();
			case 90:
				return new ApplianceSpeedModifierView_ViewDataFormatter();
			case 91:
				return new ApplianceView_ViewDataFormatter();
			case 92:
				return new AttachmentView_ViewDataFormatter();
			case 93:
				return new AutoPartnerView_ViewDataFormatter();
			case 94:
				return new BinView_ViewDataFormatter();
			case 95:
				return new BlueprintDeskView_ViewDataFormatter();
			case 96:
				return new BlueprintStoreView_ViewDataFormatter();
			case 97:
				return new BlueprintView_ViewDataFormatter();
			case 98:
				return new CardPedestalView_ViewDataFormatter();
			case 99:
				return new CardScrapperView_ViewDataFormatter();
			case 100:
				return new CardSelectorView_ViewDataFormatter();
			case 101:
				return new CardsSubview_ViewDataFormatter();
			case 102:
				return new CExpChangeFormatter();
			case 103:
				return new CGenericChoicePopupFormatter();
			case 104:
				return new ChairView_ViewDataFormatter();
			case 105:
				return new CInputDataFormatter();
			case 106:
				return new CLocationChoiceFormatter();
			case 107:
				return new CLocationPopupRequestFormatter();
			case 108:
				return new CModifiersFormatter();
			case 109:
				return new CommandUpdateFormatter();
			case 110:
				return new CompostHeapView_ViewDataFormatter();
			case 111:
				return new ContractBubbleView_ViewDataFormatter();
			case 112:
				return new ContractChoiceView_ViewDataFormatter();
			case 113:
				return new ControlCommandFormatter();
			case 114:
				return new ConveyItemsView_ViewDataFormatter();
			case 115:
				return new CostumeChangeIndicator_ResponseDataFormatter();
			case 116:
				return new CostumeChangeIndicator_ViewDataFormatter();
			case 117:
				return new CPersistentItemLocationFormatter();
			case 118:
				return new CPersistentItemSlotFormatter();
			case 119:
				return new CPlantFormatter();
			case 120:
				return new CPopupEndDayDataFormatter();
			case 121:
				return new CPopupFloatFormatter();
			case 122:
				return new CPopupRecipeFormatter();
			case 123:
				return new CPopupSpeedrunCompletedFormatter();
			case 124:
				return new CrateInboxView_ViewDataFormatter();
			case 125:
				return new CrateView_ViewDataFormatter();
			case 126:
				return new CreateFranchiseTextView_ViewDataFormatter();
			case 127:
				return new CreateViewDataFormatter();
			case 128:
				return new CRichPresenceDataFormatter();
			case 129:
				return new CSeedlingFormatter();
			case 130:
				return new CUpgradeFormatter();
			case 131:
				return new CustomerIndicatorView_ViewDataFormatter();
			case 132:
				return new CustomerNameSubview_ViewDataFormatter();
			case 133:
				return new CustomerView_ViewDataFormatter();
			case 134:
				return new DayDisplayView_ViewDataFormatter();
			case 135:
				return new DestroyViewDataFormatter();
			case 136:
				return new DiscountDeskView_ViewDataFormatter();
			case 137:
				return new DishChoiceView_ViewDataFormatter();
			case 138:
				return new DishIndicatorView_ViewDataFormatter();
			case 139:
				return new DishSelectionIndicator_ResponseDataFormatter();
			case 140:
				return new DishSelectionIndicator_ViewDataFormatter();
			case 141:
				return new DrawPathableGhostView_ViewDataFormatter();
			case 142:
				return new DrinkDataFormatter();
			case 143:
				return new EndgamePopupView_ResponseDataFormatter();
			case 144:
				return new EndgamePopupView_ViewDataFormatter();
			case 145:
				return new EndOfDayPopupView_ResponseDataFormatter();
			case 146:
				return new EndOfDayPopupView_ViewDataFormatter();
			case 147:
				return new EndPracticeView_ResponseDataFormatter();
			case 148:
				return new EndPracticeView_ViewDataFormatter();
			case 149:
				return new EntityUpdateFormatter();
			case 150:
				return new EventIndicatorView_ViewDataFormatter();
			case 151:
				return new ExpTrackView_ViewDataFormatter();
			case 152:
				return new FixedDishView_ViewDataFormatter();
			case 153:
				return new FranchiseCardSetBubbleView_ViewDataFormatter();
			case 154:
				return new FranchiseCardSetView_ViewDataFormatter();
			case 155:
				return new FranchiseKitchenRecipeView_ViewDataFormatter();
			case 156:
				return new GameInfoTransferView_ViewDataFormatter();
			case 157:
				return new GenericChoiceView_ResponseDataFormatter();
			case 158:
				return new GenericChoiceView_ViewDataFormatter();
			case 159:
				return new GenericPopupView_ResponseDataFormatter();
			case 160:
				return new GenericPopupView_ViewDataFormatter();
			case 161:
				return new GenericPromptIndicatorView_ViewDataFormatter();
			case 162:
				return new GhostChairView_ViewDataFormatter();
			case 163:
				return new GrantExpView_ViewDataFormatter();
			case 164:
				return new GroupSelectorView_ViewDataFormatter();
			case 165:
				return new HeatIncreaseView_ViewDataFormatter();
			case 166:
				return new HeatSelectorView_ViewDataFormatter();
			case 167:
				return new HeldApplianceView_ViewDataFormatter();
			case 168:
				return new IllusionWallView_ViewDataFormatter();
			case 169:
				return new INetworkDataListFormatter();
			case 170:
				return new InfoManagerPeerDetailFormatter();
			case 171:
				return new InfoManagerPlayerDetailFormatter();
			case 172:
				return new InfoManagerResponseDataFormatter();
			case 173:
				return new InfoManagerResponseUpdateFormatter();
			case 174:
				return new InfoManagerViewDataFormatter();
			case 175:
				return new InstantProcessToolView_ViewDataFormatter();
			case 176:
				return new ItemCollectionView_ItemDataFormatter();
			case 177:
				return new ItemCollectionView_ViewDataFormatter();
			case 178:
				return new ItemDrinksView_ViewDataFormatter();
			case 179:
				return new ItemHolderView_ItemHolderDataFormatter();
			case 180:
				return new ItemSourceView_ViewDataFormatter();
			case 181:
				return new ItemStorageView_ViewDataFormatter();
			case 182:
				return new ItemVariableStorageView_ItemDataFormatter();
			case 183:
				return new ItemVariableStorageView_ViewDataFormatter();
			case 184:
				return new ItemView_ViewDataFormatter();
			case 185:
				return new KickUserDataFormatter();
			case 186:
				return new LayoutChoiceView_ViewDataFormatter();
			case 187:
				return new LayoutDecorMapFormatter();
			case 188:
				return new LayoutDecorView_DecorationUpdatesFormatter();
			case 189:
				return new FeatureFormatter();
			case 190:
				return new LayoutBlueprintFormatter();
			case 191:
				return new LayoutPositionFormatter();
			case 192:
				return new RoomFormatter();
			case 193:
				return new SerialisedLayoutBlueprintFormatter();
			case 194:
				return new LayoutView_InitialViewDataFormatter();
			case 195:
				return new LimitedItemSourceLightsView_ViewDataFormatter();
			case 196:
				return new LimitedItemSourceView_ViewDataFormatter();
			case 197:
				return new LoadLocationView_ViewDataFormatter();
			case 198:
				return new LoadoutPedestalView_ViewDataFormatter();
			case 199:
				return new MaintainInViewDataFormatter();
			case 200:
				return new MoneyDisplayView_ViewDataFormatter();
			case 201:
				return new MoneyPopupView_ViewDataFormatter();
			case 202:
				return new NameplateView_ResponseDataFormatter();
			case 203:
				return new NameplateView_ViewDataFormatter();
			case 204:
				return new NewsItemView_ViewDataFormatter();
			case 205:
				return new NewsUIView_ResponseDataFormatter();
			case 206:
				return new NewsUIView_ViewDataFormatter();
			case 207:
				return new OpenFrontDoorView_ViewDataFormatter();
			case 208:
				return new OutfitSelectorView_ViewDataFormatter();
			case 209:
				return new PackSaveFormatter();
			case 210:
				return new PackSaveAchievements_V1Formatter();
			case 211:
				return new PackSaveCardSets_V1Formatter();
			case 212:
				return new PackSaveCardSets_V2Formatter();
			case 213:
				return new PackSaveCardSets_V4Formatter();
			case 214:
				return new PackSaveCompost_V1Formatter();
			case 215:
				return new PackSaveExpGrants_V1Formatter();
			case 216:
				return new PackSaveHeatGrants_V1Formatter();
			case 217:
				return new PackSaveLevel_V1Formatter();
			case 218:
				return new PackSavePlants_V1Formatter();
			case 219:
				return new PackSaveSpeedrun_V1Formatter();
			case 220:
				return new PackSaveUpgrades_V1Formatter();
			case 221:
				return new PackSaveUpgrades_V2Formatter();
			case 222:
				return new PackSaveUpgrades_V3Formatter();
			case 223:
				return new PackSaveWater_V1Formatter();
			case 224:
				return new ParametersDisplayView_ViewDataFormatter();
			case 225:
				return new PlantPotView_ViewDataFormatter();
			case 226:
				return new PlantView_ViewDataFormatter();
			case 227:
				return new PlayerColourView_ViewDataFormatter();
			case 228:
				return new PlayerCosmeticSubview_ViewDataFormatter();
			case 229:
				return new PlayerHoldingSubview_ViewDataFormatter();
			case 230:
				return new PlayerInfoFormatter();
			case 231:
				return new PlayerInputDataFormatter();
			case 232:
				return new PlayerPingView_ViewDataFormatter();
			case 233:
				return new PlayerProfileFormatter();
			case 234:
				return new PlayerShoeSubview_ViewDataFormatter();
			case 235:
				return new PlayerView_ResponseDataFormatter();
			case 236:
				return new PlayerView_ViewDataFormatter();
			case 237:
				return new ProfileEditorView_ResponseDataFormatter();
			case 238:
				return new ProfileEditorView_ViewDataFormatter();
			case 239:
				return new ProfileIdentifierFormatter();
			case 240:
				return new ProfileSaveFormatter();
			case 241:
				return new ProgressView_ViewDataFormatter();
			case 242:
				return new RemoveLayoutDoorsView_ViewDataFormatter();
			case 243:
				return new RerollBlueprintView_ViewDataFormatter();
			case 244:
				return new ResponseUpdateCommandFormatter();
			case 245:
				return new RestartDayPopup_SPopupFormatter();
			case 246:
				return new SaveCardSets_V1Formatter();
			case 247:
				return new SaveLevel_V1Formatter();
			case 248:
				return new SaveResearch_V1Formatter();
			case 249:
				return new SaveUpgrades_V1Formatter();
			case 250:
				return new SaveUpgrades_V2Formatter();
			case 251:
				return new SeededRunIndicatorView_ResponseDataFormatter();
			case 252:
				return new SeededRunIndicatorView_ViewDataFormatter();
			case 253:
				return new SeedInfoView_ViewDataFormatter();
			case 254:
				return new SerializableColorFormatter();
			case 255:
				return new SerializableQuaternionFormatter();
			case 256:
				return new SerializableVector3Formatter();
			case 257:
				return new SetShoesView_ViewDataFormatter();
			case 258:
				return new SettingSelectorView_ViewDataFormatter();
			case 259:
				return new SiteView_ViewDataFormatter();
			case 260:
				return new SoundEventView_ViewDataFormatter();
			case 261:
				return new SpeedrunBoardView_ViewDataFormatter();
			case 262:
				return new SpeedrunScoreFormatter();
			case 263:
				return new SPlayerLevelFormatter();
			case 264:
				return new SplittableItemView_ViewDataFormatter();
			case 265:
				return new StarIncreaseView_ResponseDataFormatter();
			case 266:
				return new StarIncreaseView_ViewDataFormatter();
			case 267:
				return new StartDayWarningView_ResponseDataFormatter();
			case 268:
				return new StartDayWarningView_ViewDataFormatter();
			case 269:
				return new StartGameTextView_ViewDataFormatter();
			case 270:
				return new StartPracticePopup_CRequestFormatter();
			case 271:
				return new SteamRichPresenceView_ViewDataFormatter();
			case 272:
				return new TableIndicatorView_ViewDataFormatter();
			case 273:
				return new TeleportItemsView_ViewDataFormatter();
			case 274:
				return new TimeDisplayView_ViewDataFormatter();
			case 275:
				return new TransitionPopupView_ResponseDataFormatter();
			case 276:
				return new TransitionPopupView_ViewDataFormatter();
			case 277:
				return new TutorialBubbleView_ViewDataFormatter();
			case 278:
				return new TwitchOptionsView_ViewDataFormatter();
			case 279:
				return new UnlockSelectPopupView_ResponseDataFormatter();
			case 280:
				return new UnlockSelectPopupView_ViewDataFormatter();
			case 281:
				return new UpdateViewPositionDataFormatter();
			case 282:
				return new UpgradesTrackView_ViewDataFormatter();
			case 283:
				return new UserInputUpdateFormatter();
			case 284:
				return new UserJoinDataFormatter();
			case 285:
				return new VariableProviderView_ViewDataFormatter();
			case 286:
				return new ViewIdentifierFormatter();
			case 287:
				return new WaterTankView_ViewDataFormatter();
			case 288:
				return new WeatherView_ViewDataFormatter();
			case 289:
				return new WorkshopActivatorView_ViewDataFormatter();
			case 290:
				return new WorkshopMachineView_ViewDataFormatter();
			case 291:
				return new WorkshopOutputView_ViewDataFormatter();
			case 292:
				return new DecorationValuesFormatter();
			case 293:
				return new PlantStrengthFormatter();
			case 294:
				return new PlatformUserFormatter();
			default:
				return null;
			}
		}

		// Token: 0x04000005 RID: 5
		private static readonly Dictionary<Type, int> lookup = new Dictionary<Type, int>(295)
		{
			{
				typeof(ValueTuple<Vector3, Vector3>),
				0
			},
			{
				typeof(Optional<CModifiers>),
				1
			},
			{
				typeof(Optional<CPersistentItemSlot>),
				2
			},
			{
				typeof(Optional<CPlant>),
				3
			},
			{
				typeof(Optional<CSeedling>),
				4
			},
			{
				typeof(Optional<CUpgrade>),
				5
			},
			{
				typeof(Dictionary<LayoutPosition, Room>),
				6
			},
			{
				typeof(Dictionary<int, int>),
				7
			},
			{
				typeof(Dictionary<string, PlayerProfile>),
				8
			},
			{
				typeof(Dictionary<string, string>),
				9
			},
			{
				typeof(HashSet<int>),
				10
			},
			{
				typeof(HashSet<string>),
				11
			},
			{
				typeof(List<ValueTuple<Vector3, Vector3>>),
				12
			},
			{
				typeof(List<FileSystemInMemory.VFSEntity>),
				13
			},
			{
				typeof(List<INetworkData>),
				14
			},
			{
				typeof(List<InfoManagerPeerDetail>),
				15
			},
			{
				typeof(List<InfoManagerPlayerDetail>),
				16
			},
			{
				typeof(List<InfoManagerResponseUpdate>),
				17
			},
			{
				typeof(List<ISaveObject>),
				18
			},
			{
				typeof(List<ItemCollectionView.ItemData>),
				19
			},
			{
				typeof(List<Feature>),
				20
			},
			{
				typeof(List<PlayerInputData>),
				21
			},
			{
				typeof(List<int>),
				22
			},
			{
				typeof(List<string>),
				23
			},
			{
				typeof(List<Vector3>),
				24
			},
			{
				typeof(Button),
				25
			},
			{
				typeof(ButtonState),
				26
			},
			{
				typeof(GameStateRequest),
				27
			},
			{
				typeof(CApplianceInfo.ApplianceInfoMode),
				28
			},
			{
				typeof(CConveyPushItems.ConveyState),
				29
			},
			{
				typeof(CCustomerState.State),
				30
			},
			{
				typeof(CommandType),
				31
			},
			{
				typeof(EventType),
				32
			},
			{
				typeof(FixedDishReason),
				33
			},
			{
				typeof(GenericChoiceDecision),
				34
			},
			{
				typeof(GenericChoiceType),
				35
			},
			{
				typeof(InputIndicatorMessage),
				36
			},
			{
				typeof(KickReason),
				37
			},
			{
				typeof(FeatureType),
				38
			},
			{
				typeof(RoomType),
				39
			},
			{
				typeof(LossReason),
				40
			},
			{
				typeof(MessageType),
				41
			},
			{
				typeof(InputPromptAnimation),
				42
			},
			{
				typeof(ConnectionType),
				43
			},
			{
				typeof(Orientation),
				44
			},
			{
				typeof(PlayerOutfit),
				45
			},
			{
				typeof(ProfileFlags),
				46
			},
			{
				typeof(SaveState),
				47
			},
			{
				typeof(SceneType),
				48
			},
			{
				typeof(ShopStapleType),
				49
			},
			{
				typeof(SLoadoutStatus.RequiredActions),
				50
			},
			{
				typeof(StartDayWarning),
				51
			},
			{
				typeof(UnlockRewardType),
				52
			},
			{
				typeof(UnlockSelectPopupView.Actions),
				53
			},
			{
				typeof(UnlockSelectPopupView.Choice),
				54
			},
			{
				typeof(ViewMode),
				55
			},
			{
				typeof(ViewType),
				56
			},
			{
				typeof(WarningLevel),
				57
			},
			{
				typeof(DecorationType),
				58
			},
			{
				typeof(DisplayedPatienceFactor),
				59
			},
			{
				typeof(NewsItemType),
				60
			},
			{
				typeof(PatienceReason),
				61
			},
			{
				typeof(PlayerShoe),
				62
			},
			{
				typeof(PopupType),
				63
			},
			{
				typeof(SoundEvent),
				64
			},
			{
				typeof(TutorialMessage),
				65
			},
			{
				typeof(WeatherMode),
				66
			},
			{
				typeof(PlatformType),
				67
			},
			{
				typeof(ICommandData),
				68
			},
			{
				typeof(ICommandUpdate),
				69
			},
			{
				typeof(IManagedPopupData),
				70
			},
			{
				typeof(INetworkData),
				71
			},
			{
				typeof(IResponseData),
				72
			},
			{
				typeof(ISaveObject),
				73
			},
			{
				typeof(IViewData),
				74
			},
			{
				typeof(InputState),
				75
			},
			{
				typeof(InputUpdateEvent),
				76
			},
			{
				typeof(SerializableVector2),
				77
			},
			{
				typeof(SourceIdentifier),
				78
			},
			{
				typeof(FileSystemInMemory),
				79
			},
			{
				typeof(FileSystemInMemory.VFSEntity),
				80
			},
			{
				typeof(AchievementDistributionView.ViewData),
				81
			},
			{
				typeof(AchievementTrackView.ViewData),
				82
			},
			{
				typeof(ApplianceDecorationView.ViewData),
				83
			},
			{
				typeof(ApplianceDrinkView.ViewData),
				84
			},
			{
				typeof(ApplianceGhostView.ViewData),
				85
			},
			{
				typeof(ApplianceInfoView.ViewData),
				86
			},
			{
				typeof(ApplianceInteractionView.ViewData),
				87
			},
			{
				typeof(ApplianceInteractorView.ViewData),
				88
			},
			{
				typeof(ApplianceProcessView.ViewData),
				89
			},
			{
				typeof(ApplianceSpeedModifierView.ViewData),
				90
			},
			{
				typeof(ApplianceView.ViewData),
				91
			},
			{
				typeof(AttachmentView.ViewData),
				92
			},
			{
				typeof(AutoPartnerView.ViewData),
				93
			},
			{
				typeof(BinView.ViewData),
				94
			},
			{
				typeof(BlueprintDeskView.ViewData),
				95
			},
			{
				typeof(BlueprintStoreView.ViewData),
				96
			},
			{
				typeof(BlueprintView.ViewData),
				97
			},
			{
				typeof(CardPedestalView.ViewData),
				98
			},
			{
				typeof(CardScrapperView.ViewData),
				99
			},
			{
				typeof(CardSelectorView.ViewData),
				100
			},
			{
				typeof(CardsSubview.ViewData),
				101
			},
			{
				typeof(CExpChange),
				102
			},
			{
				typeof(CGenericChoicePopup),
				103
			},
			{
				typeof(ChairView.ViewData),
				104
			},
			{
				typeof(CInputData),
				105
			},
			{
				typeof(CLocationChoice),
				106
			},
			{
				typeof(CLocationPopupRequest),
				107
			},
			{
				typeof(CModifiers),
				108
			},
			{
				typeof(CommandUpdate),
				109
			},
			{
				typeof(CompostHeapView.ViewData),
				110
			},
			{
				typeof(ContractBubbleView.ViewData),
				111
			},
			{
				typeof(ContractChoiceView.ViewData),
				112
			},
			{
				typeof(ControlCommand),
				113
			},
			{
				typeof(ConveyItemsView.ViewData),
				114
			},
			{
				typeof(CostumeChangeIndicator.ResponseData),
				115
			},
			{
				typeof(CostumeChangeIndicator.ViewData),
				116
			},
			{
				typeof(CPersistentItemLocation),
				117
			},
			{
				typeof(CPersistentItemSlot),
				118
			},
			{
				typeof(CPlant),
				119
			},
			{
				typeof(CPopupEndDayData),
				120
			},
			{
				typeof(CPopupFloat),
				121
			},
			{
				typeof(CPopupRecipe),
				122
			},
			{
				typeof(CPopupSpeedrunCompleted),
				123
			},
			{
				typeof(CrateInboxView.ViewData),
				124
			},
			{
				typeof(CrateView.ViewData),
				125
			},
			{
				typeof(CreateFranchiseTextView.ViewData),
				126
			},
			{
				typeof(CreateViewData),
				127
			},
			{
				typeof(CRichPresenceData),
				128
			},
			{
				typeof(CSeedling),
				129
			},
			{
				typeof(CUpgrade),
				130
			},
			{
				typeof(CustomerIndicatorView.ViewData),
				131
			},
			{
				typeof(CustomerNameSubview.ViewData),
				132
			},
			{
				typeof(CustomerView.ViewData),
				133
			},
			{
				typeof(DayDisplayView.ViewData),
				134
			},
			{
				typeof(DestroyViewData),
				135
			},
			{
				typeof(DiscountDeskView.ViewData),
				136
			},
			{
				typeof(DishChoiceView.ViewData),
				137
			},
			{
				typeof(DishIndicatorView.ViewData),
				138
			},
			{
				typeof(DishSelectionIndicator.ResponseData),
				139
			},
			{
				typeof(DishSelectionIndicator.ViewData),
				140
			},
			{
				typeof(DrawPathableGhostView.ViewData),
				141
			},
			{
				typeof(DrinkData),
				142
			},
			{
				typeof(EndgamePopupView.ResponseData),
				143
			},
			{
				typeof(EndgamePopupView.ViewData),
				144
			},
			{
				typeof(EndOfDayPopupView.ResponseData),
				145
			},
			{
				typeof(EndOfDayPopupView.ViewData),
				146
			},
			{
				typeof(EndPracticeView.ResponseData),
				147
			},
			{
				typeof(EndPracticeView.ViewData),
				148
			},
			{
				typeof(EntityUpdate),
				149
			},
			{
				typeof(EventIndicatorView.ViewData),
				150
			},
			{
				typeof(ExpTrackView.ViewData),
				151
			},
			{
				typeof(FixedDishView.ViewData),
				152
			},
			{
				typeof(FranchiseCardSetBubbleView.ViewData),
				153
			},
			{
				typeof(FranchiseCardSetView.ViewData),
				154
			},
			{
				typeof(FranchiseKitchenRecipeView.ViewData),
				155
			},
			{
				typeof(GameInfoTransferView.ViewData),
				156
			},
			{
				typeof(GenericChoiceView.ResponseData),
				157
			},
			{
				typeof(GenericChoiceView.ViewData),
				158
			},
			{
				typeof(GenericPopupView.ResponseData),
				159
			},
			{
				typeof(GenericPopupView.ViewData),
				160
			},
			{
				typeof(GenericPromptIndicatorView.ViewData),
				161
			},
			{
				typeof(GhostChairView.ViewData),
				162
			},
			{
				typeof(GrantExpView.ViewData),
				163
			},
			{
				typeof(GroupSelectorView.ViewData),
				164
			},
			{
				typeof(HeatIncreaseView.ViewData),
				165
			},
			{
				typeof(HeatSelectorView.ViewData),
				166
			},
			{
				typeof(HeldApplianceView.ViewData),
				167
			},
			{
				typeof(IllusionWallView.ViewData),
				168
			},
			{
				typeof(INetworkDataList),
				169
			},
			{
				typeof(InfoManagerPeerDetail),
				170
			},
			{
				typeof(InfoManagerPlayerDetail),
				171
			},
			{
				typeof(InfoManagerResponseData),
				172
			},
			{
				typeof(InfoManagerResponseUpdate),
				173
			},
			{
				typeof(InfoManagerViewData),
				174
			},
			{
				typeof(InstantProcessToolView.ViewData),
				175
			},
			{
				typeof(ItemCollectionView.ItemData),
				176
			},
			{
				typeof(ItemCollectionView.ViewData),
				177
			},
			{
				typeof(ItemDrinksView.ViewData),
				178
			},
			{
				typeof(ItemHolderView.ItemHolderData),
				179
			},
			{
				typeof(ItemSourceView.ViewData),
				180
			},
			{
				typeof(ItemStorageView.ViewData),
				181
			},
			{
				typeof(ItemVariableStorageView.ItemData),
				182
			},
			{
				typeof(ItemVariableStorageView.ViewData),
				183
			},
			{
				typeof(ItemView.ViewData),
				184
			},
			{
				typeof(KickUserData),
				185
			},
			{
				typeof(LayoutChoiceView.ViewData),
				186
			},
			{
				typeof(LayoutDecorMap),
				187
			},
			{
				typeof(LayoutDecorView.DecorationUpdates),
				188
			},
			{
				typeof(Feature),
				189
			},
			{
				typeof(LayoutBlueprint),
				190
			},
			{
				typeof(LayoutPosition),
				191
			},
			{
				typeof(Room),
				192
			},
			{
				typeof(SerialisedLayoutBlueprint),
				193
			},
			{
				typeof(LayoutView.InitialViewData),
				194
			},
			{
				typeof(LimitedItemSourceLightsView.ViewData),
				195
			},
			{
				typeof(LimitedItemSourceView.ViewData),
				196
			},
			{
				typeof(LoadLocationView.ViewData),
				197
			},
			{
				typeof(LoadoutPedestalView.ViewData),
				198
			},
			{
				typeof(MaintainInViewData),
				199
			},
			{
				typeof(MoneyDisplayView.ViewData),
				200
			},
			{
				typeof(MoneyPopupView.ViewData),
				201
			},
			{
				typeof(NameplateView.ResponseData),
				202
			},
			{
				typeof(NameplateView.ViewData),
				203
			},
			{
				typeof(NewsItemView.ViewData),
				204
			},
			{
				typeof(NewsUIView.ResponseData),
				205
			},
			{
				typeof(NewsUIView.ViewData),
				206
			},
			{
				typeof(OpenFrontDoorView.ViewData),
				207
			},
			{
				typeof(OutfitSelectorView.ViewData),
				208
			},
			{
				typeof(PackSave),
				209
			},
			{
				typeof(PackSaveAchievements.V1),
				210
			},
			{
				typeof(PackSaveCardSets.V1),
				211
			},
			{
				typeof(PackSaveCardSets.V2),
				212
			},
			{
				typeof(PackSaveCardSets.V4),
				213
			},
			{
				typeof(PackSaveCompost.V1),
				214
			},
			{
				typeof(PackSaveExpGrants.V1),
				215
			},
			{
				typeof(PackSaveHeatGrants.V1),
				216
			},
			{
				typeof(PackSaveLevel.V1),
				217
			},
			{
				typeof(PackSavePlants.V1),
				218
			},
			{
				typeof(PackSaveSpeedrun.V1),
				219
			},
			{
				typeof(PackSaveUpgrades.V1),
				220
			},
			{
				typeof(PackSaveUpgrades.V2),
				221
			},
			{
				typeof(PackSaveUpgrades.V3),
				222
			},
			{
				typeof(PackSaveWater.V1),
				223
			},
			{
				typeof(ParametersDisplayView.ViewData),
				224
			},
			{
				typeof(PlantPotView.ViewData),
				225
			},
			{
				typeof(PlantView.ViewData),
				226
			},
			{
				typeof(PlayerColourView.ViewData),
				227
			},
			{
				typeof(PlayerCosmeticSubview.ViewData),
				228
			},
			{
				typeof(PlayerHoldingSubview.ViewData),
				229
			},
			{
				typeof(PlayerInfo),
				230
			},
			{
				typeof(PlayerInputData),
				231
			},
			{
				typeof(PlayerPingView.ViewData),
				232
			},
			{
				typeof(PlayerProfile),
				233
			},
			{
				typeof(PlayerShoeSubview.ViewData),
				234
			},
			{
				typeof(PlayerView.ResponseData),
				235
			},
			{
				typeof(PlayerView.ViewData),
				236
			},
			{
				typeof(ProfileEditorView.ResponseData),
				237
			},
			{
				typeof(ProfileEditorView.ViewData),
				238
			},
			{
				typeof(ProfileIdentifier),
				239
			},
			{
				typeof(ProfileSave),
				240
			},
			{
				typeof(ProgressView.ViewData),
				241
			},
			{
				typeof(RemoveLayoutDoorsView.ViewData),
				242
			},
			{
				typeof(RerollBlueprintView.ViewData),
				243
			},
			{
				typeof(ResponseUpdateCommand),
				244
			},
			{
				typeof(RestartDayPopup.SPopup),
				245
			},
			{
				typeof(SaveCardSets.V1),
				246
			},
			{
				typeof(SaveLevel.V1),
				247
			},
			{
				typeof(SaveResearch.V1),
				248
			},
			{
				typeof(SaveUpgrades.V1),
				249
			},
			{
				typeof(SaveUpgrades.V2),
				250
			},
			{
				typeof(SeededRunIndicatorView.ResponseData),
				251
			},
			{
				typeof(SeededRunIndicatorView.ViewData),
				252
			},
			{
				typeof(SeedInfoView.ViewData),
				253
			},
			{
				typeof(SerializableColor),
				254
			},
			{
				typeof(SerializableQuaternion),
				255
			},
			{
				typeof(SerializableVector3),
				256
			},
			{
				typeof(SetShoesView.ViewData),
				257
			},
			{
				typeof(SettingSelectorView.ViewData),
				258
			},
			{
				typeof(SiteView.ViewData),
				259
			},
			{
				typeof(SoundEventView.ViewData),
				260
			},
			{
				typeof(SpeedrunBoardView.ViewData),
				261
			},
			{
				typeof(SpeedrunScore),
				262
			},
			{
				typeof(SPlayerLevel),
				263
			},
			{
				typeof(SplittableItemView.ViewData),
				264
			},
			{
				typeof(StarIncreaseView.ResponseData),
				265
			},
			{
				typeof(StarIncreaseView.ViewData),
				266
			},
			{
				typeof(StartDayWarningView.ResponseData),
				267
			},
			{
				typeof(StartDayWarningView.ViewData),
				268
			},
			{
				typeof(StartGameTextView.ViewData),
				269
			},
			{
				typeof(StartPracticePopup.CRequest),
				270
			},
			{
				typeof(SteamRichPresenceView.ViewData),
				271
			},
			{
				typeof(TableIndicatorView.ViewData),
				272
			},
			{
				typeof(TeleportItemsView.ViewData),
				273
			},
			{
				typeof(TimeDisplayView.ViewData),
				274
			},
			{
				typeof(TransitionPopupView.ResponseData),
				275
			},
			{
				typeof(TransitionPopupView.ViewData),
				276
			},
			{
				typeof(TutorialBubbleView.ViewData),
				277
			},
			{
				typeof(TwitchOptionsView.ViewData),
				278
			},
			{
				typeof(UnlockSelectPopupView.ResponseData),
				279
			},
			{
				typeof(UnlockSelectPopupView.ViewData),
				280
			},
			{
				typeof(UpdateViewPositionData),
				281
			},
			{
				typeof(UpgradesTrackView.ViewData),
				282
			},
			{
				typeof(UserInputUpdate),
				283
			},
			{
				typeof(UserJoinData),
				284
			},
			{
				typeof(VariableProviderView.ViewData),
				285
			},
			{
				typeof(ViewIdentifier),
				286
			},
			{
				typeof(WaterTankView.ViewData),
				287
			},
			{
				typeof(WeatherView.ViewData),
				288
			},
			{
				typeof(WorkshopActivatorView.ViewData),
				289
			},
			{
				typeof(WorkshopMachineView.ViewData),
				290
			},
			{
				typeof(WorkshopOutputView.ViewData),
				291
			},
			{
				typeof(DecorationValues),
				292
			},
			{
				typeof(PlantStrength),
				293
			},
			{
				typeof(PlatformUser),
				294
			}
		};
	}
}
