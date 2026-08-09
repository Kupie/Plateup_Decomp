using System;
using System.Runtime.CompilerServices;
using Microsoft.CSharp.RuntimeBinder;
using Platforms;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000046 RID: 70
	public static class ApplianceComponentHelpers
	{
		// Token: 0x060000CD RID: 205 RVA: 0x00004454 File Offset: 0x00002654
		public static void SetDynamic<T>(EntityContext ctx, Entity e, T component) where T : IComponentData
		{
			if (component == null)
			{
				return;
			}
			if (PlatformSettings.AllowsDynamicVariables)
			{
				if (ApplianceComponentHelpers.<>o__0<T>.<>p__0 == null)
				{
					ApplianceComponentHelpers.<>o__0<T>.<>p__0 = CallSite<<>A{00000002}<CallSite, EntityContext, Entity, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "Set", null, typeof(ApplianceComponentHelpers), new CSharpArgumentInfo[]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsRef, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
					}));
				}
				ApplianceComponentHelpers.<>o__0<T>.<>p__0.Target(ApplianceComponentHelpers.<>o__0<T>.<>p__0, ref ctx, e, component);
				return;
			}
			if (component is CAllowPlacingOver)
			{
				CAllowPlacingOver callowPlacingOver = component as CAllowPlacingOver;
				ctx.Set<CAllowPlacingOver>(e, callowPlacingOver);
				return;
			}
			if (component is CDoesNotOccupy)
			{
				CDoesNotOccupy cdoesNotOccupy = component as CDoesNotOccupy;
				ctx.Set<CDoesNotOccupy>(e, cdoesNotOccupy);
				return;
			}
			if (component is CDisableAutomation)
			{
				CDisableAutomation cdisableAutomation = component as CDisableAutomation;
				ctx.Set<CDisableAutomation>(e, cdisableAutomation);
				return;
			}
			if (component is CGivesDecoration)
			{
				CGivesDecoration cgivesDecoration = component as CGivesDecoration;
				ctx.Set<CGivesDecoration>(e, cgivesDecoration);
				return;
			}
			if (component is CProviderFillsOnAccept)
			{
				CProviderFillsOnAccept cproviderFillsOnAccept = component as CProviderFillsOnAccept;
				ctx.Set<CProviderFillsOnAccept>(e, cproviderFillsOnAccept);
				return;
			}
			if (component is CItemProvider)
			{
				CItemProvider citemProvider = component as CItemProvider;
				ctx.Set<CItemProvider>(e, citemProvider);
				return;
			}
			if (component is CFillAtInterval)
			{
				CFillAtInterval cfillAtInterval = component as CFillAtInterval;
				ctx.Set<CFillAtInterval>(e, cfillAtInterval);
				return;
			}
			if (component is CDynamicItemProvider)
			{
				CDynamicItemProvider cdynamicItemProvider = component as CDynamicItemProvider;
				ctx.Set<CDynamicItemProvider>(e, cdynamicItemProvider);
				return;
			}
			if (component is CDestroyApplianceAtNight)
			{
				CDestroyApplianceAtNight cdestroyApplianceAtNight = component as CDestroyApplianceAtNight;
				ctx.Set<CDestroyApplianceAtNight>(e, cdestroyApplianceAtNight);
				return;
			}
			if (component is CDestroyApplianceAtDay)
			{
				CDestroyApplianceAtDay cdestroyApplianceAtDay = component as CDestroyApplianceAtDay;
				ctx.Set<CDestroyApplianceAtDay>(e, cdestroyApplianceAtDay);
				return;
			}
			if (component is CItemStorage)
			{
				CItemStorage citemStorage = component as CItemStorage;
				ctx.Set<CItemStorage>(e, citemStorage);
				return;
			}
			if (component is CAcceptIntoStorage)
			{
				CAcceptIntoStorage cacceptIntoStorage = component as CAcceptIntoStorage;
				ctx.Set<CAcceptIntoStorage>(e, cacceptIntoStorage);
				return;
			}
			if (component is CLockHolderIfStorage)
			{
				CLockHolderIfStorage clockHolderIfStorage = component as CLockHolderIfStorage;
				ctx.Set<CLockHolderIfStorage>(e, clockHolderIfStorage);
				return;
			}
			if (component is CHolderFirstIfStorage)
			{
				CHolderFirstIfStorage cholderFirstIfStorage = component as CHolderFirstIfStorage;
				ctx.Set<CHolderFirstIfStorage>(e, cholderFirstIfStorage);
				return;
			}
			if (component is CDropFromStorage)
			{
				CDropFromStorage cdropFromStorage = component as CDropFromStorage;
				ctx.Set<CDropFromStorage>(e, cdropFromStorage);
				return;
			}
			if (component is CItemTransferRestrictions)
			{
				CItemTransferRestrictions citemTransferRestrictions = component as CItemTransferRestrictions;
				ctx.Set<CItemTransferRestrictions>(e, citemTransferRestrictions);
				return;
			}
			if (component is CMustHaveWall)
			{
				CMustHaveWall cmustHaveWall = component as CMustHaveWall;
				ctx.Set<CMustHaveWall>(e, cmustHaveWall);
				return;
			}
			if (component is CStatic)
			{
				CStatic cstatic = component as CStatic;
				ctx.Set<CStatic>(e, cstatic);
				return;
			}
			if (component is CIsInactive)
			{
				CIsInactive cisInactive = component as CIsInactive;
				ctx.Set<CIsInactive>(e, cisInactive);
				return;
			}
			if (component is CDeactivateAtNight)
			{
				CDeactivateAtNight cdeactivateAtNight = component as CDeactivateAtNight;
				ctx.Set<CDeactivateAtNight>(e, cdeactivateAtNight);
				return;
			}
			if (component is CFixedRotation)
			{
				CFixedRotation cfixedRotation = component as CFixedRotation;
				ctx.Set<CFixedRotation>(e, cfixedRotation);
				return;
			}
			if (component is CDestroyWhenNotHolding)
			{
				CDestroyWhenNotHolding cdestroyWhenNotHolding = component as CDestroyWhenNotHolding;
				ctx.Set<CDestroyWhenNotHolding>(e, cdestroyWhenNotHolding);
				return;
			}
			if (component is CTriggerFullSaveLoad)
			{
				CTriggerFullSaveLoad ctriggerFullSaveLoad = component as CTriggerFullSaveLoad;
				ctx.Set<CTriggerFullSaveLoad>(e, ctriggerFullSaveLoad);
				return;
			}
			if (component is CTriggerPracticeMode)
			{
				CTriggerPracticeMode ctriggerPracticeMode = component as CTriggerPracticeMode;
				ctx.Set<CTriggerPracticeMode>(e, ctriggerPracticeMode);
				return;
			}
			if (component is CTriggerTutorial)
			{
				CTriggerTutorial ctriggerTutorial = component as CTriggerTutorial;
				ctx.Set<CTriggerTutorial>(e, ctriggerTutorial);
				return;
			}
			if (component is CTriggerPlayerSpecificUI)
			{
				CTriggerPlayerSpecificUI ctriggerPlayerSpecificUI = component as CTriggerPlayerSpecificUI;
				ctx.Set<CTriggerPlayerSpecificUI>(e, ctriggerPlayerSpecificUI);
				return;
			}
			if (component is CRequiresGenericInputIndicator)
			{
				CRequiresGenericInputIndicator crequiresGenericInputIndicator = component as CRequiresGenericInputIndicator;
				ctx.Set<CRequiresGenericInputIndicator>(e, crequiresGenericInputIndicator);
				return;
			}
			if (component is CGenericInputIndicatorOffset)
			{
				CGenericInputIndicatorOffset cgenericInputIndicatorOffset = component as CGenericInputIndicatorOffset;
				ctx.Set<CGenericInputIndicatorOffset>(e, cgenericInputIndicatorOffset);
				return;
			}
			if (component is CDemoLock)
			{
				CDemoLock cdemoLock = component as CDemoLock;
				ctx.Set<CDemoLock>(e, cdemoLock);
				return;
			}
			if (component is CLocationChoice)
			{
				CLocationChoice clocationChoice = component as CLocationChoice;
				ctx.Set<CLocationChoice>(e, clocationChoice);
				return;
			}
			if (component is CSettingSelector)
			{
				CSettingSelector csettingSelector = component as CSettingSelector;
				ctx.Set<CSettingSelector>(e, csettingSelector);
				return;
			}
			if (component is SHeatSelector)
			{
				SHeatSelector sheatSelector = component as SHeatSelector;
				ctx.Set<SHeatSelector>(e, sheatSelector);
				return;
			}
			if (component is CAchievementTracker)
			{
				CAchievementTracker cachievementTracker = component as CAchievementTracker;
				ctx.Set<CAchievementTracker>(e, cachievementTracker);
				return;
			}
			if (component is CExpViewer)
			{
				CExpViewer cexpViewer = component as CExpViewer;
				ctx.Set<CExpViewer>(e, cexpViewer);
				return;
			}
			if (component is CUpgradesTracker)
			{
				CUpgradesTracker cupgradesTracker = component as CUpgradesTracker;
				ctx.Set<CUpgradesTracker>(e, cupgradesTracker);
				return;
			}
			if (component is CGrantsCardReroll)
			{
				CGrantsCardReroll cgrantsCardReroll = component as CGrantsCardReroll;
				ctx.Set<CGrantsCardReroll>(e, cgrantsCardReroll);
				return;
			}
			if (component is CGrantsCardSkip)
			{
				CGrantsCardSkip cgrantsCardSkip = component as CGrantsCardSkip;
				ctx.Set<CGrantsCardSkip>(e, cgrantsCardSkip);
				return;
			}
			if (component is CGrantsActionAfterDay)
			{
				CGrantsActionAfterDay cgrantsActionAfterDay = component as CGrantsActionAfterDay;
				ctx.Set<CGrantsActionAfterDay>(e, cgrantsActionAfterDay);
				return;
			}
			if (component is CGrantsFirstDayShop)
			{
				CGrantsFirstDayShop cgrantsFirstDayShop = component as CGrantsFirstDayShop;
				ctx.Set<CGrantsFirstDayShop>(e, cgrantsFirstDayShop);
				return;
			}
			if (component is CMinimumMoney)
			{
				CMinimumMoney cminimumMoney = component as CMinimumMoney;
				ctx.Set<CMinimumMoney>(e, cminimumMoney);
				return;
			}
			if (component is CApplianceSinkBin)
			{
				CApplianceSinkBin capplianceSinkBin = component as CApplianceSinkBin;
				ctx.Set<CApplianceSinkBin>(e, capplianceSinkBin);
				return;
			}
			if (component is CAutomatedInteractor)
			{
				CAutomatedInteractor cautomatedInteractor = component as CAutomatedInteractor;
				ctx.Set<CAutomatedInteractor>(e, cautomatedInteractor);
				return;
			}
			if (component is CAutomatedInteractorProcessRestriction)
			{
				CAutomatedInteractorProcessRestriction cautomatedInteractorProcessRestriction = component as CAutomatedInteractorProcessRestriction;
				ctx.Set<CAutomatedInteractorProcessRestriction>(e, cautomatedInteractorProcessRestriction);
				return;
			}
			if (component is CAutomatedInteractorRandomActiveInterval)
			{
				CAutomatedInteractorRandomActiveInterval cautomatedInteractorRandomActiveInterval = component as CAutomatedInteractorRandomActiveInterval;
				ctx.Set<CAutomatedInteractorRandomActiveInterval>(e, cautomatedInteractorRandomActiveInterval);
				return;
			}
			if (component is CIsInteractive)
			{
				CIsInteractive cisInteractive = component as CIsInteractive;
				ctx.Set<CIsInteractive>(e, cisInteractive);
				return;
			}
			if (component is CInteractionProxy)
			{
				CInteractionProxy cinteractionProxy = component as CInteractionProxy;
				ctx.Set<CInteractionProxy>(e, cinteractionProxy);
				return;
			}
			if (component is CUserGeneratedContentInput)
			{
				CUserGeneratedContentInput cuserGeneratedContentInput = component as CUserGeneratedContentInput;
				ctx.Set<CUserGeneratedContentInput>(e, cuserGeneratedContentInput);
				return;
			}
			if (component is ManageProfileEditors.COpensProfileEditor)
			{
				ManageProfileEditors.COpensProfileEditor copensProfileEditor = component as ManageProfileEditors.COpensProfileEditor;
				ctx.Set<ManageProfileEditors.COpensProfileEditor>(e, copensProfileEditor);
				return;
			}
			if (component is CRequiresSpecificRefresher)
			{
				CRequiresSpecificRefresher crequiresSpecificRefresher = component as CRequiresSpecificRefresher;
				ctx.Set<CRequiresSpecificRefresher>(e, crequiresSpecificRefresher);
				return;
			}
			if (component is CItemHolder)
			{
				CItemHolder citemHolder = component as CItemHolder;
				ctx.Set<CItemHolder>(e, citemHolder);
				return;
			}
			if (component is CItemHolderFilter)
			{
				CItemHolderFilter citemHolderFilter = component as CItemHolderFilter;
				ctx.Set<CItemHolderFilter>(e, citemHolderFilter);
				return;
			}
			if (component is CItemHolderOnlySpecificItem)
			{
				CItemHolderOnlySpecificItem citemHolderOnlySpecificItem = component as CItemHolderOnlySpecificItem;
				ctx.Set<CItemHolderOnlySpecificItem>(e, citemHolderOnlySpecificItem);
				return;
			}
			if (component is CItemHolderPreventMergeIntoHeld)
			{
				CItemHolderPreventMergeIntoHeld citemHolderPreventMergeIntoHeld = component as CItemHolderPreventMergeIntoHeld;
				ctx.Set<CItemHolderPreventMergeIntoHeld>(e, citemHolderPreventMergeIntoHeld);
				return;
			}
			if (component is CItemHolderPreventTransfer)
			{
				CItemHolderPreventTransfer citemHolderPreventTransfer = component as CItemHolderPreventTransfer;
				ctx.Set<CItemHolderPreventTransfer>(e, citemHolderPreventTransfer);
				return;
			}
			if (component is CItemAreaSource)
			{
				CItemAreaSource citemAreaSource = component as CItemAreaSource;
				ctx.Set<CItemAreaSource>(e, citemAreaSource);
				return;
			}
			if (component is CCosmeticSelector)
			{
				CCosmeticSelector ccosmeticSelector = component as CCosmeticSelector;
				ctx.Set<CCosmeticSelector>(e, ccosmeticSelector);
				return;
			}
			if (component is COutfitSelector)
			{
				COutfitSelector coutfitSelector = component as COutfitSelector;
				ctx.Set<COutfitSelector>(e, coutfitSelector);
				return;
			}
			if (component is CColourSelector)
			{
				CColourSelector ccolourSelector = component as CColourSelector;
				ctx.Set<CColourSelector>(e, ccolourSelector);
				return;
			}
			if (component is CShoeSelector)
			{
				CShoeSelector cshoeSelector = component as CShoeSelector;
				ctx.Set<CShoeSelector>(e, cshoeSelector);
				return;
			}
			if (component is CSlowPlayer)
			{
				CSlowPlayer cslowPlayer = component as CSlowPlayer;
				ctx.Set<CSlowPlayer>(e, cslowPlayer);
				return;
			}
			if (component is CSeedlingNursery)
			{
				CSeedlingNursery cseedlingNursery = component as CSeedlingNursery;
				ctx.Set<CSeedlingNursery>(e, cseedlingNursery);
				return;
			}
			if (component is CDisplaysWaterLevel)
			{
				CDisplaysWaterLevel cdisplaysWaterLevel = component as CDisplaysWaterLevel;
				ctx.Set<CDisplaysWaterLevel>(e, cdisplaysWaterLevel);
				return;
			}
			if (component is CDisplaysCompostLevel)
			{
				CDisplaysCompostLevel cdisplaysCompostLevel = component as CDisplaysCompostLevel;
				ctx.Set<CDisplaysCompostLevel>(e, cdisplaysCompostLevel);
				return;
			}
			if (component is CPlantAssignRandomAppliance)
			{
				CPlantAssignRandomAppliance cplantAssignRandomAppliance = component as CPlantAssignRandomAppliance;
				ctx.Set<CPlantAssignRandomAppliance>(e, cplantAssignRandomAppliance);
				return;
			}
			if (component is CAddRunHeat)
			{
				CAddRunHeat caddRunHeat = component as CAddRunHeat;
				ctx.Set<CAddRunHeat>(e, caddRunHeat);
				return;
			}
			if (component is CAcceptsResearchValue)
			{
				CAcceptsResearchValue cacceptsResearchValue = component as CAcceptsResearchValue;
				ctx.Set<CAcceptsResearchValue>(e, cacceptsResearchValue);
				return;
			}
			if (component is CBreakOnFailure)
			{
				CBreakOnFailure cbreakOnFailure = component as CBreakOnFailure;
				ctx.Set<CBreakOnFailure>(e, cbreakOnFailure);
				return;
			}
			if (component is CNoBadProcesses)
			{
				CNoBadProcesses cnoBadProcesses = component as CNoBadProcesses;
				ctx.Set<CNoBadProcesses>(e, cnoBadProcesses);
				return;
			}
			if (component is CPreservesContentsOvernight)
			{
				CPreservesContentsOvernight cpreservesContentsOvernight = component as CPreservesContentsOvernight;
				ctx.Set<CPreservesContentsOvernight>(e, cpreservesContentsOvernight);
				return;
			}
			if (component is CImmovable)
			{
				CImmovable cimmovable = component as CImmovable;
				ctx.Set<CImmovable>(e, cimmovable);
				return;
			}
			if (component is CMobileAppliance)
			{
				CMobileAppliance cmobileAppliance = component as CMobileAppliance;
				ctx.Set<CMobileAppliance>(e, cmobileAppliance);
				return;
			}
			if (component is CSpawnMobileAppliance)
			{
				CSpawnMobileAppliance cspawnMobileAppliance = component as CSpawnMobileAppliance;
				ctx.Set<CSpawnMobileAppliance>(e, cspawnMobileAppliance);
				return;
			}
			if (component is CAllowMobilePathing)
			{
				CAllowMobilePathing callowMobilePathing = component as CAllowMobilePathing;
				ctx.Set<CAllowMobilePathing>(e, callowMobilePathing);
				return;
			}
			if (component is CMobileApplianceResetPoint)
			{
				CMobileApplianceResetPoint cmobileApplianceResetPoint = component as CMobileApplianceResetPoint;
				ctx.Set<CMobileApplianceResetPoint>(e, cmobileApplianceResetPoint);
				return;
			}
			if (component is CCleanAppliance)
			{
				CCleanAppliance ccleanAppliance = component as CCleanAppliance;
				ctx.Set<CCleanAppliance>(e, ccleanAppliance);
				return;
			}
			if (component is CRequiresActivation)
			{
				CRequiresActivation crequiresActivation = component as CRequiresActivation;
				ctx.Set<CRequiresActivation>(e, crequiresActivation);
				return;
			}
			if (component is CRequiresHeldActivation)
			{
				CRequiresHeldActivation crequiresHeldActivation = component as CRequiresHeldActivation;
				ctx.Set<CRequiresHeldActivation>(e, crequiresHeldActivation);
				return;
			}
			if (component is CRestrictProgressVisibility)
			{
				CRestrictProgressVisibility crestrictProgressVisibility = component as CRestrictProgressVisibility;
				ctx.Set<CRestrictProgressVisibility>(e, crestrictProgressVisibility);
				return;
			}
			if (component is CApplianceIngredientSlot)
			{
				CApplianceIngredientSlot capplianceIngredientSlot = component as CApplianceIngredientSlot;
				ctx.Set<CApplianceIngredientSlot>(e, capplianceIngredientSlot);
				return;
			}
			if (component is CApplianceBin)
			{
				CApplianceBin capplianceBin = component as CApplianceBin;
				ctx.Set<CApplianceBin>(e, capplianceBin);
				return;
			}
			if (component is CApplianceExternalBin)
			{
				CApplianceExternalBin capplianceExternalBin = component as CApplianceExternalBin;
				ctx.Set<CApplianceExternalBin>(e, capplianceExternalBin);
				return;
			}
			if (component is CApplianceHostStand)
			{
				CApplianceHostStand capplianceHostStand = component as CApplianceHostStand;
				ctx.Set<CApplianceHostStand>(e, capplianceHostStand);
				return;
			}
			if (component is CApplianceRequiresPathable)
			{
				CApplianceRequiresPathable capplianceRequiresPathable = component as CApplianceRequiresPathable;
				ctx.Set<CApplianceRequiresPathable>(e, capplianceRequiresPathable);
				return;
			}
			if (component is CApplianceTable)
			{
				CApplianceTable capplianceTable = component as CApplianceTable;
				ctx.Set<CApplianceTable>(e, capplianceTable);
				return;
			}
			if (component is CTablePrioritiseCorrectGroups)
			{
				CTablePrioritiseCorrectGroups ctablePrioritiseCorrectGroups = component as CTablePrioritiseCorrectGroups;
				ctx.Set<CTablePrioritiseCorrectGroups>(e, ctablePrioritiseCorrectGroups);
				return;
			}
			if (component is CNoAttachedBonuses)
			{
				CNoAttachedBonuses cnoAttachedBonuses = component as CNoAttachedBonuses;
				ctx.Set<CNoAttachedBonuses>(e, cnoAttachedBonuses);
				return;
			}
			if (component is CApplianceGrabPoint)
			{
				CApplianceGrabPoint capplianceGrabPoint = component as CApplianceGrabPoint;
				ctx.Set<CApplianceGrabPoint>(e, capplianceGrabPoint);
				return;
			}
			if (component is CApplianceOrderMachine)
			{
				CApplianceOrderMachine capplianceOrderMachine = component as CApplianceOrderMachine;
				ctx.Set<CApplianceOrderMachine>(e, capplianceOrderMachine);
				return;
			}
			if (component is CApplianceDumbWaiter)
			{
				CApplianceDumbWaiter capplianceDumbWaiter = component as CApplianceDumbWaiter;
				ctx.Set<CApplianceDumbWaiter>(e, capplianceDumbWaiter);
				return;
			}
			if (component is CChangeProviderAfterDuration)
			{
				CChangeProviderAfterDuration cchangeProviderAfterDuration = component as CChangeProviderAfterDuration;
				ctx.Set<CChangeProviderAfterDuration>(e, cchangeProviderAfterDuration);
				return;
			}
			if (component is CChangeProviderWhenEmpty)
			{
				CChangeProviderWhenEmpty cchangeProviderWhenEmpty = component as CChangeProviderWhenEmpty;
				ctx.Set<CChangeProviderWhenEmpty>(e, cchangeProviderWhenEmpty);
				return;
			}
			if (component is CApplyProcessAfterDuration)
			{
				CApplyProcessAfterDuration capplyProcessAfterDuration = component as CApplyProcessAfterDuration;
				ctx.Set<CApplyProcessAfterDuration>(e, capplyProcessAfterDuration);
				return;
			}
			if (component is CApplianceIllusionWall)
			{
				CApplianceIllusionWall capplianceIllusionWall = component as CApplianceIllusionWall;
				ctx.Set<CApplianceIllusionWall>(e, capplianceIllusionWall);
				return;
			}
			if (component is CBreakIfBadDuration)
			{
				CBreakIfBadDuration cbreakIfBadDuration = component as CBreakIfBadDuration;
				ctx.Set<CBreakIfBadDuration>(e, cbreakIfBadDuration);
				return;
			}
			if (component is CDestroyAfterDuration)
			{
				CDestroyAfterDuration cdestroyAfterDuration = component as CDestroyAfterDuration;
				ctx.Set<CDestroyAfterDuration>(e, cdestroyAfterDuration);
				return;
			}
			if (component is CRerollShopAfterDuration)
			{
				CRerollShopAfterDuration crerollShopAfterDuration = component as CRerollShopAfterDuration;
				ctx.Set<CRerollShopAfterDuration>(e, crerollShopAfterDuration);
				return;
			}
			if (component is CPurchaseAfterDuration)
			{
				CPurchaseAfterDuration cpurchaseAfterDuration = component as CPurchaseAfterDuration;
				ctx.Set<CPurchaseAfterDuration>(e, cpurchaseAfterDuration);
				return;
			}
			if (component is CSetEnabledAfterDuration)
			{
				CSetEnabledAfterDuration csetEnabledAfterDuration = component as CSetEnabledAfterDuration;
				ctx.Set<CSetEnabledAfterDuration>(e, csetEnabledAfterDuration);
				return;
			}
			if (component is CDurationRequiresProvider)
			{
				CDurationRequiresProvider cdurationRequiresProvider = component as CDurationRequiresProvider;
				ctx.Set<CDurationRequiresProvider>(e, cdurationRequiresProvider);
				return;
			}
			if (component is CDurationRequirement)
			{
				CDurationRequirement cdurationRequirement = component as CDurationRequirement;
				ctx.Set<CDurationRequirement>(e, cdurationRequirement);
				return;
			}
			if (component is CTakesDuration)
			{
				CTakesDuration ctakesDuration = component as CTakesDuration;
				ctx.Set<CTakesDuration>(e, ctakesDuration);
				return;
			}
			if (component is CLockDuration)
			{
				CLockDuration clockDuration = component as CLockDuration;
				ctx.Set<CLockDuration>(e, clockDuration);
				return;
			}
			if (component is CDurationInteractionProxy)
			{
				CDurationInteractionProxy cdurationInteractionProxy = component as CDurationInteractionProxy;
				ctx.Set<CDurationInteractionProxy>(e, cdurationInteractionProxy);
				return;
			}
			if (component is CDisplayDuration)
			{
				CDisplayDuration cdisplayDuration = component as CDisplayDuration;
				ctx.Set<CDisplayDuration>(e, cdisplayDuration);
				return;
			}
			if (component is CLockedWhileDuration)
			{
				CLockedWhileDuration clockedWhileDuration = component as CLockedWhileDuration;
				ctx.Set<CLockedWhileDuration>(e, clockedWhileDuration);
				return;
			}
			if (component is CConveyPushItems)
			{
				CConveyPushItems cconveyPushItems = component as CConveyPushItems;
				ctx.Set<CConveyPushItems>(e, cconveyPushItems);
				return;
			}
			if (component is CConveyPushRotatable)
			{
				CConveyPushRotatable cconveyPushRotatable = component as CConveyPushRotatable;
				ctx.Set<CConveyPushRotatable>(e, cconveyPushRotatable);
				return;
			}
			if (component is CConveyCooldown)
			{
				CConveyCooldown cconveyCooldown = component as CConveyCooldown;
				ctx.Set<CConveyCooldown>(e, cconveyCooldown);
				return;
			}
			if (component is CConveyTeleport)
			{
				CConveyTeleport cconveyTeleport = component as CConveyTeleport;
				ctx.Set<CConveyTeleport>(e, cconveyTeleport);
				return;
			}
			if (component is CApplianceChair)
			{
				CApplianceChair capplianceChair = component as CApplianceChair;
				ctx.Set<CApplianceChair>(e, capplianceChair);
				return;
			}
			if (component is CApplianceGhostChair)
			{
				CApplianceGhostChair capplianceGhostChair = component as CApplianceGhostChair;
				ctx.Set<CApplianceGhostChair>(e, capplianceGhostChair);
				return;
			}
			if (component is CVariableProvider)
			{
				CVariableProvider cvariableProvider = component as CVariableProvider;
				ctx.Set<CVariableProvider>(e, cvariableProvider);
				return;
			}
			if (component is COutsideOnly)
			{
				COutsideOnly coutsideOnly = component as COutsideOnly;
				ctx.Set<COutsideOnly>(e, coutsideOnly);
				return;
			}
			if (component is CGardenSpawn)
			{
				CGardenSpawn cgardenSpawn = component as CGardenSpawn;
				ctx.Set<CGardenSpawn>(e, cgardenSpawn);
				return;
			}
			if (component is CPreventGardenDespawn)
			{
				CPreventGardenDespawn cpreventGardenDespawn = component as CPreventGardenDespawn;
				ctx.Set<CPreventGardenDespawn>(e, cpreventGardenDespawn);
				return;
			}
			if (component is CFlowerProvider)
			{
				CFlowerProvider cflowerProvider = component as CFlowerProvider;
				ctx.Set<CFlowerProvider>(e, cflowerProvider);
				return;
			}
			if (component is CAnyFoodProvider)
			{
				CAnyFoodProvider canyFoodProvider = component as CAnyFoodProvider;
				ctx.Set<CAnyFoodProvider>(e, canyFoodProvider);
				return;
			}
			if (component is CCausesSpills)
			{
				CCausesSpills ccausesSpills = component as CCausesSpills;
				ctx.Set<CCausesSpills>(e, ccausesSpills);
				return;
			}
			if (component is CCatchFireOnFailure)
			{
				CCatchFireOnFailure ccatchFireOnFailure = component as CCatchFireOnFailure;
				ctx.Set<CCatchFireOnFailure>(e, ccatchFireOnFailure);
				return;
			}
			if (component is CCatchFireOnProcessComplete)
			{
				CCatchFireOnProcessComplete ccatchFireOnProcessComplete = component as CCatchFireOnProcessComplete;
				ctx.Set<CCatchFireOnProcessComplete>(e, ccatchFireOnProcessComplete);
				return;
			}
			if (component is CCatchFireDuringProcess)
			{
				CCatchFireDuringProcess ccatchFireDuringProcess = component as CCatchFireDuringProcess;
				ctx.Set<CCatchFireDuringProcess>(e, ccatchFireDuringProcess);
				return;
			}
			if (component is CRenameRestaurant)
			{
				CRenameRestaurant crenameRestaurant = component as CRenameRestaurant;
				ctx.Set<CRenameRestaurant>(e, crenameRestaurant);
				return;
			}
			if (component is COrderEncourager)
			{
				COrderEncourager corderEncourager = component as COrderEncourager;
				ctx.Set<COrderEncourager>(e, corderEncourager);
				return;
			}
			if (component is CChristmasShedPlaceholder)
			{
				CChristmasShedPlaceholder cchristmasShedPlaceholder = component as CChristmasShedPlaceholder;
				ctx.Set<CChristmasShedPlaceholder>(e, cchristmasShedPlaceholder);
				return;
			}
			if (component is CCreatesTemporaryAppliances)
			{
				CCreatesTemporaryAppliances ccreatesTemporaryAppliances = component as CCreatesTemporaryAppliances;
				ctx.Set<CCreatesTemporaryAppliances>(e, ccreatesTemporaryAppliances);
				return;
			}
			if (component is CZoneTrigger)
			{
				CZoneTrigger czoneTrigger = component as CZoneTrigger;
				ctx.Set<CZoneTrigger>(e, czoneTrigger);
				return;
			}
			if (component is CBlueprintRefreshChance)
			{
				CBlueprintRefreshChance cblueprintRefreshChance = component as CBlueprintRefreshChance;
				ctx.Set<CBlueprintRefreshChance>(e, cblueprintRefreshChance);
				return;
			}
			if (component is CBlueprintRebuyableChance)
			{
				CBlueprintRebuyableChance cblueprintRebuyableChance = component as CBlueprintRebuyableChance;
				ctx.Set<CBlueprintRebuyableChance>(e, cblueprintRebuyableChance);
				return;
			}
			if (component is CMoneyGrant)
			{
				CMoneyGrant cmoneyGrant = component as CMoneyGrant;
				ctx.Set<CMoneyGrant>(e, cmoneyGrant);
				return;
			}
			if (component is CStackableMess)
			{
				CStackableMess cstackableMess = component as CStackableMess;
				ctx.Set<CStackableMess>(e, cstackableMess);
				return;
			}
			if (component is CMessDetails)
			{
				CMessDetails cmessDetails = component as CMessDetails;
				ctx.Set<CMessDetails>(e, cmessDetails);
				return;
			}
			if (component is CSnapToTile)
			{
				CSnapToTile csnapToTile = component as CSnapToTile;
				ctx.Set<CSnapToTile>(e, csnapToTile);
				return;
			}
			if (component is CPreventGameOver)
			{
				CPreventGameOver cpreventGameOver = component as CPreventGameOver;
				ctx.Set<CPreventGameOver>(e, cpreventGameOver);
				return;
			}
			if (component is CApplianceDeskIterate)
			{
				CApplianceDeskIterate capplianceDeskIterate = component as CApplianceDeskIterate;
				ctx.Set<CApplianceDeskIterate>(e, capplianceDeskIterate);
				return;
			}
			if (component is CGrantsShopDiscount)
			{
				CGrantsShopDiscount cgrantsShopDiscount = component as CGrantsShopDiscount;
				ctx.Set<CGrantsShopDiscount>(e, cgrantsShopDiscount);
				return;
			}
			if (component is CCountsAsBlueprintImprover)
			{
				CCountsAsBlueprintImprover ccountsAsBlueprintImprover = component as CCountsAsBlueprintImprover;
				ctx.Set<CCountsAsBlueprintImprover>(e, ccountsAsBlueprintImprover);
				return;
			}
			if (component is CCabinetModifier)
			{
				CCabinetModifier ccabinetModifier = component as CCabinetModifier;
				ctx.Set<CCabinetModifier>(e, ccabinetModifier);
				return;
			}
			if (component is CDeskTarget)
			{
				CDeskTarget cdeskTarget = component as CDeskTarget;
				ctx.Set<CDeskTarget>(e, cdeskTarget);
				return;
			}
			if (component is CDeskRequiresEnchantment)
			{
				CDeskRequiresEnchantment cdeskRequiresEnchantment = component as CDeskRequiresEnchantment;
				ctx.Set<CDeskRequiresEnchantment>(e, cdeskRequiresEnchantment);
				return;
			}
			if (component is CModifyBlueprintStoreAfterDuration)
			{
				CModifyBlueprintStoreAfterDuration cmodifyBlueprintStoreAfterDuration = component as CModifyBlueprintStoreAfterDuration;
				ctx.Set<CModifyBlueprintStoreAfterDuration>(e, cmodifyBlueprintStoreAfterDuration);
				return;
			}
			if (component is CEnchantBlueprintAfterDuration)
			{
				CEnchantBlueprintAfterDuration cenchantBlueprintAfterDuration = component as CEnchantBlueprintAfterDuration;
				ctx.Set<CEnchantBlueprintAfterDuration>(e, cenchantBlueprintAfterDuration);
				return;
			}
			if (component is CGrantMoneyAfterDuration)
			{
				CGrantMoneyAfterDuration cgrantMoneyAfterDuration = component as CGrantMoneyAfterDuration;
				ctx.Set<CGrantMoneyAfterDuration>(e, cgrantMoneyAfterDuration);
				return;
			}
			if (component is CAccelerateTimeAfterDuration)
			{
				CAccelerateTimeAfterDuration caccelerateTimeAfterDuration = component as CAccelerateTimeAfterDuration;
				ctx.Set<CAccelerateTimeAfterDuration>(e, caccelerateTimeAfterDuration);
				return;
			}
			if (component is CRemovesShopBlueprint)
			{
				CRemovesShopBlueprint cremovesShopBlueprint = component as CRemovesShopBlueprint;
				ctx.Set<CRemovesShopBlueprint>(e, cremovesShopBlueprint);
				return;
			}
			if (component is CGrantsExtraBlueprint)
			{
				CGrantsExtraBlueprint cgrantsExtraBlueprint = component as CGrantsExtraBlueprint;
				ctx.Set<CGrantsExtraBlueprint>(e, cgrantsExtraBlueprint);
				return;
			}
			if (component is CBlueprintStore)
			{
				CBlueprintStore cblueprintStore = component as CBlueprintStore;
				ctx.Set<CBlueprintStore>(e, cblueprintStore);
				return;
			}
			if (component is CDurationRequiresDeskTarget)
			{
				CDurationRequiresDeskTarget cdurationRequiresDeskTarget = component as CDurationRequiresDeskTarget;
				ctx.Set<CDurationRequiresDeskTarget>(e, cdurationRequiresDeskTarget);
				return;
			}
			if (component is CAutoPartner)
			{
				CAutoPartner cautoPartner = component as CAutoPartner;
				ctx.Set<CAutoPartner>(e, cautoPartner);
				return;
			}
			if (component is CPartnerInteractionProxy)
			{
				CPartnerInteractionProxy cpartnerInteractionProxy = component as CPartnerInteractionProxy;
				ctx.Set<CPartnerInteractionProxy>(e, cpartnerInteractionProxy);
				return;
			}
			if (component is CCreateStorageToolAfterDuration)
			{
				CCreateStorageToolAfterDuration ccreateStorageToolAfterDuration = component as CCreateStorageToolAfterDuration;
				ctx.Set<CCreateStorageToolAfterDuration>(e, ccreateStorageToolAfterDuration);
				return;
			}
			if (component is CDestroyHolderAfterDuration)
			{
				CDestroyHolderAfterDuration cdestroyHolderAfterDuration = component as CDestroyHolderAfterDuration;
				ctx.Set<CDestroyHolderAfterDuration>(e, cdestroyHolderAfterDuration);
				return;
			}
			if (component is CDurationRequiresHeldItem)
			{
				CDurationRequiresHeldItem cdurationRequiresHeldItem = component as CDurationRequiresHeldItem;
				ctx.Set<CDurationRequiresHeldItem>(e, cdurationRequiresHeldItem);
				return;
			}
			if (component is CNoTableConsumables)
			{
				CNoTableConsumables cnoTableConsumables = component as CNoTableConsumables;
				ctx.Set<CNoTableConsumables>(e, cnoTableConsumables);
				return;
			}
			if (component is CApplianceSpeedModifierRandomiser)
			{
				CApplianceSpeedModifierRandomiser capplianceSpeedModifierRandomiser = component as CApplianceSpeedModifierRandomiser;
				ctx.Set<CApplianceSpeedModifierRandomiser>(e, capplianceSpeedModifierRandomiser);
				return;
			}
			if (component is CProvidesPrepTime)
			{
				CProvidesPrepTime cprovidesPrepTime = component as CProvidesPrepTime;
				ctx.Set<CProvidesPrepTime>(e, cprovidesPrepTime);
				return;
			}
			if (component is CProvidesBuffet)
			{
				CProvidesBuffet cprovidesBuffet = component as CProvidesBuffet;
				ctx.Set<CProvidesBuffet>(e, cprovidesBuffet);
				return;
			}
			if (component is CPreserveTableConsumables)
			{
				CPreserveTableConsumables cpreserveTableConsumables = component as CPreserveTableConsumables;
				ctx.Set<CPreserveTableConsumables>(e, cpreserveTableConsumables);
				return;
			}
			if (component is CApplyInitialDecor)
			{
				CApplyInitialDecor capplyInitialDecor = component as CApplyInitialDecor;
				ctx.Set<CApplyInitialDecor>(e, capplyInitialDecor);
				return;
			}
			if (component is CApplianceDrinkDispenser)
			{
				CApplianceDrinkDispenser capplianceDrinkDispenser = component as CApplianceDrinkDispenser;
				ctx.Set<CApplianceDrinkDispenser>(e, capplianceDrinkDispenser);
				return;
			}
			if (component is CFireImmune)
			{
				CFireImmune cfireImmune = component as CFireImmune;
				ctx.Set<CFireImmune>(e, cfireImmune);
				return;
			}
			if (component is CHighlyFlammable)
			{
				CHighlyFlammable chighlyFlammable = component as CHighlyFlammable;
				ctx.Set<CHighlyFlammable>(e, chighlyFlammable);
				return;
			}
			if (component is AddCompostToSeed.CAddCompostAfterDuration)
			{
				AddCompostToSeed.CAddCompostAfterDuration caddCompostAfterDuration = component as AddCompostToSeed.CAddCompostAfterDuration;
				ctx.Set<AddCompostToSeed.CAddCompostAfterDuration>(e, caddCompostAfterDuration);
				return;
			}
			if (component is PruneSeed.CPruneSeedAfterDuration)
			{
				PruneSeed.CPruneSeedAfterDuration cpruneSeedAfterDuration = component as PruneSeed.CPruneSeedAfterDuration;
				ctx.Set<PruneSeed.CPruneSeedAfterDuration>(e, cpruneSeedAfterDuration);
				return;
			}
			if (component is TurnPlantToCompost.CTurnPlantToCompostAfterDuration)
			{
				TurnPlantToCompost.CTurnPlantToCompostAfterDuration cturnPlantToCompostAfterDuration = component as TurnPlantToCompost.CTurnPlantToCompostAfterDuration;
				ctx.Set<TurnPlantToCompost.CTurnPlantToCompostAfterDuration>(e, cturnPlantToCompostAfterDuration);
				return;
			}
			if (component is WaterSeed.CWaterSeedAfterDuration)
			{
				WaterSeed.CWaterSeedAfterDuration cwaterSeedAfterDuration = component as WaterSeed.CWaterSeedAfterDuration;
				ctx.Set<WaterSeed.CWaterSeedAfterDuration>(e, cwaterSeedAfterDuration);
				return;
			}
			if (component is CHideHeldProgressIndicator)
			{
				CHideHeldProgressIndicator chideHeldProgressIndicator = component as CHideHeldProgressIndicator;
				ctx.Set<CHideHeldProgressIndicator>(e, chideHeldProgressIndicator);
				return;
			}
			if (component is ManageApplianceIndicators.CHideApplianceIndicator)
			{
				ManageApplianceIndicators.CHideApplianceIndicator chideApplianceIndicator = component as ManageApplianceIndicators.CHideApplianceIndicator;
				ctx.Set<ManageApplianceIndicators.CHideApplianceIndicator>(e, chideApplianceIndicator);
				return;
			}
			if (component is CDishSourceCabinet)
			{
				CDishSourceCabinet cdishSourceCabinet = component as CDishSourceCabinet;
				ctx.Set<CDishSourceCabinet>(e, cdishSourceCabinet);
				return;
			}
			if (component is CDynamicMenuProvider)
			{
				CDynamicMenuProvider cdynamicMenuProvider = component as CDynamicMenuProvider;
				ctx.Set<CDynamicMenuProvider>(e, cdynamicMenuProvider);
			}
		}
	}
}
