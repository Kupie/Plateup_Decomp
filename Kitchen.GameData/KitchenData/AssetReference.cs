using System;
using System.Collections.Generic;

namespace KitchenData
{
	// Token: 0x0200001E RID: 30
	public static class AssetReference
	{
		// Token: 0x06000037 RID: 55 RVA: 0x00002CD8 File Offset: 0x00000ED8
		// Note: this type is marked as 'beforefieldinit'.
		static AssetReference()
		{
			int[] array = new int[] { 447437163, 2002876295, -1864906012, 0 };
			array[3] = AssetReference.AutumnSetting;
			AssetReference.SpeedrunSetting = array;
			int[] array2 = new int[] { 447437163, 2002876295, -1864906012, 0, 0 };
			array2[3] = AssetReference.AutumnSetting;
			array2[4] = AssetReference.FebruarySetting;
			AssetReference.FixedRunSetting = array2;
			int[] array3 = new int[] { 222370461, -80202533, 557943155, 0, -2045800810, -80202533, 557943155, 0 };
			array3[3] = AssetReference.HugeLayout;
			array3[7] = AssetReference.HugeLayout;
			AssetReference.FixedRunLayout = array3;
			AssetReference.DefaultUnlockPack = -2020288853;
			AssetReference.WorkshopInputSlot = 268640447;
			AssetReference.WorkshopOutputSlot = -1807971648;
			AssetReference.WorkshopCraftButton = -1425710426;
			AssetReference.WorkshopWall = 1199575543;
			AssetReference.WorkshopGate = -1451048989;
			AssetReference.WorkshopMachine = -1820794030;
			AssetReference.PermanentGarageUpgrade = -1940003639;
			AssetReference.AdvancedBuildModeIndicator = -121110359;
			AssetReference.AdvancedBuildModeIndicatorIngame = -364231730;
			AssetReference.LoadoutPedestal = 310022384;
			AssetReference.GarageShelf = 174737401;
			AssetReference.GarageInbox = 286909233;
			AssetReference.GarageDivider = -342718019;
			AssetReference.GreenhouseInbox = -679488834;
			AssetReference.GreenhouseShelf = 1710403103;
			AssetReference.GreenhouseShelfCapped = 1710403104;
			AssetReference.GreenhouseNurseryShelf = 973562672;
			AssetReference.TestNonCombineItem = -587882643;
			AssetReference.TestCombineItem1 = 1453292775;
			AssetReference.TestCombineItem2 = 1135389096;
			AssetReference.TestItemGroup = 26858422;
			AssetReference.Plate = 793377380;
			AssetReference.FranchiseKitchenTutorial = -626547002;
			AssetReference.Table = 209074140;
			AssetReference.DangerHob = -1448690107;
			AssetReference.GasOverride = -770041014;
			AssetReference.SharpKnife = -670427032;
			AssetReference.AchievementView = -916942203;
			AssetReference.ExperienceView = 345407921;
			AssetReference.UnlockTrackView = 2114150010;
			AssetReference.Belt = 1973114260;
			AssetReference.Buffet = -773196462;
			AssetReference.SettingSelector = 645876063;
		}

		// Token: 0x0400004B RID: 75
		public static int ChiliPlant = 1071144288;

		// Token: 0x0400004C RID: 76
		public static int CleanProcess = 620897674;

		// Token: 0x0400004D RID: 77
		public static List<int> MustHaveOneOfProcesses = new List<int>
		{
			AssetReference.CleanProcess,
			-2048664109
		};

		// Token: 0x0400004E RID: 78
		public static List<int> ProcessesThatCouldStartFiresWhenBad = new List<int> { 2087693779, 1972879238 };

		// Token: 0x0400004F RID: 79
		public static int CoolOffProcess = -1204622729;

		// Token: 0x04000050 RID: 80
		public static int SeededRunIndicator = 477050702;

		// Token: 0x04000051 RID: 81
		public static int InteractionProxy = 834743908;

		// Token: 0x04000052 RID: 82
		public static int Chair = 938247786;

		// Token: 0x04000053 RID: 83
		public static int GhostChair = -1979922052;

		// Token: 0x04000054 RID: 84
		public static int ExpGranter = -1125517450;

		// Token: 0x04000055 RID: 85
		public static int SaveLoader = 1425494045;

		// Token: 0x04000056 RID: 86
		public static int LocationLoader = -509190559;

		// Token: 0x04000057 RID: 87
		public static int FranchiseMap = 1274763392;

		// Token: 0x04000058 RID: 88
		public static int PracticeModeTrigger = 946079892;

		// Token: 0x04000059 RID: 89
		public static int ShopRerollTrigger = 1171429989;

		// Token: 0x0400005A RID: 90
		public static int TutorialTrigger = 161402590;

		// Token: 0x0400005B RID: 91
		public static int TutorialHob = 805530854;

		// Token: 0x0400005C RID: 92
		public static int TutorialCook = 1972879238;

		// Token: 0x0400005D RID: 93
		public static int TutorialFloor = -1235624607;

		// Token: 0x0400005E RID: 94
		public static int TutorialFishIngredient = 1592653566;

		// Token: 0x0400005F RID: 95
		public static int TutorialPlateIngredient = 793377380;

		// Token: 0x04000060 RID: 96
		public static int TutorialCookedFish = 454058921;

		// Token: 0x04000061 RID: 97
		public static int TutorialPlatedFish = 536781335;

		// Token: 0x04000062 RID: 98
		public static int TutorialPlateDirtyIngredient = 1517992271;

		// Token: 0x04000063 RID: 99
		public static int TutorialPotatoIngredient = -1972529263;

		// Token: 0x04000064 RID: 100
		public static int TutorialRawChipsIngredient = 35611244;

		// Token: 0x04000065 RID: 101
		public static int TutorialCookedChipsIngredient = -259844528;

		// Token: 0x04000066 RID: 102
		public static int TutorialMashPot = -1341614392;

		// Token: 0x04000067 RID: 103
		public static int TutorialMashPortion = 107345299;

		// Token: 0x04000068 RID: 104
		public static int TutorialTable = 209074140;

		// Token: 0x04000069 RID: 105
		public static int TutorialChair = AssetReference.Chair;

		// Token: 0x0400006A RID: 106
		public static int DishSteak = -959076098;

		// Token: 0x0400006B RID: 107
		public static int DishFish = 1743900205;

		// Token: 0x0400006C RID: 108
		public static int DishStirFry = -1653221873;

		// Token: 0x0400006D RID: 109
		public static int DishPie = -133939790;

		// Token: 0x0400006E RID: 110
		public static int DishChristmasMeat = 1551533879;

		// Token: 0x0400006F RID: 111
		public static int DishChristmasVeg = 536093200;

		// Token: 0x04000070 RID: 112
		public static int AlwaysAvailableDish = 0;

		// Token: 0x04000071 RID: 113
		public static int LayoutBasic = 222370461;

		// Token: 0x04000072 RID: 114
		public static int DishPedestal = 564388954;

		// Token: 0x04000073 RID: 115
		public static int DishPaper = -509800267;

		// Token: 0x04000074 RID: 116
		public static int DishCabinet = 509800268;

		// Token: 0x04000075 RID: 117
		public static int ContractPaper = 1778270917;

		// Token: 0x04000076 RID: 118
		public static int ContractSource = -404095277;

		// Token: 0x04000077 RID: 119
		public static int ContractPedestal = -2122624266;

		// Token: 0x04000078 RID: 120
		public static int ContractProjector = -1949016360;

		// Token: 0x04000079 RID: 121
		public static int LayoutPedestal = 1823459359;

		// Token: 0x0400007A RID: 122
		public static int MapItem = -70952701;

		// Token: 0x0400007B RID: 123
		public static int FranchiseCardSet = -1677093775;

		// Token: 0x0400007C RID: 124
		public static int OutdoorMovementBlocker = -2046940874;

		// Token: 0x0400007D RID: 125
		public static int ApplianceCrate = -2065950566;

		// Token: 0x0400007E RID: 126
		public static int ApplianceNonLoadoutCrate = -620886547;

		// Token: 0x0400007F RID: 127
		public static int Blueprint = 1063254979;

		// Token: 0x04000080 RID: 128
		public static int ItemReturnAppliance = -996680732;

		// Token: 0x04000081 RID: 129
		public static int ProfileEditorTrigger = -1260306608;

		// Token: 0x04000082 RID: 130
		public static int Bed = -469149429;

		// Token: 0x04000083 RID: 131
		public static int OutfitStation = -1518462324;

		// Token: 0x04000084 RID: 132
		public static int CosmeticStation = 1636658728;

		// Token: 0x04000085 RID: 133
		public static int ColourStation = -62256073;

		// Token: 0x04000086 RID: 134
		public static int OccupationIndicator = 951367272;

		// Token: 0x04000087 RID: 135
		public static int FoodBowl = 871235082;

		// Token: 0x04000088 RID: 136
		public static int FakeChair = 387240739;

		// Token: 0x04000089 RID: 137
		public static int InfiniteBin = 1159228054;

		// Token: 0x0400008A RID: 138
		public static int Counter = -1248669347;

		// Token: 0x0400008B RID: 139
		public static int Sink = 1083874952;

		// Token: 0x0400008C RID: 140
		public static int WaterItem = 1657174953;

		// Token: 0x0400008D RID: 141
		public static int GarageDecorations = -233558851;

		// Token: 0x0400008E RID: 142
		public static int LoadingBayDecorations = 199496276;

		// Token: 0x0400008F RID: 143
		public static int GreenhouseDecorations = -1616825935;

		// Token: 0x04000090 RID: 144
		public static int GreenhouseTile = -1304047988;

		// Token: 0x04000091 RID: 145
		public static int GreenhouseWindow = 458216451;

		// Token: 0x04000092 RID: 146
		public static int GreenhouseWaterTank = -1094202280;

		// Token: 0x04000093 RID: 147
		public static int GreenhouseCompostHeap = 295017434;

		// Token: 0x04000094 RID: 148
		public static int GreenhouseComposter = -733956586;

		// Token: 0x04000095 RID: 149
		public static int GreenhouseSunEffects = 1127950131;

		// Token: 0x04000096 RID: 150
		public static int GreenhouseAddCompostStation = -896355051;

		// Token: 0x04000097 RID: 151
		public static int GreenhousePruningStation = 1314289638;

		// Token: 0x04000098 RID: 152
		public static int GreenhouseWateringStation = 1861256409;

		// Token: 0x04000099 RID: 153
		public static int OfficeDesk = 1659152562;

		// Token: 0x0400009A RID: 154
		public static int GreenhouseLocked = 1076426452;

		// Token: 0x0400009B RID: 155
		public static int WorkshopLock = 1010867759;

		// Token: 0x0400009C RID: 156
		public static int ContractLock = -148578487;

		// Token: 0x0400009D RID: 157
		public static int StatsLock = -1051912790;

		// Token: 0x0400009E RID: 158
		public static int CustomerMess = -1324288299;

		// Token: 0x0400009F RID: 159
		public static int BuffedFloor = 1630557157;

		// Token: 0x040000A0 RID: 160
		public static int Fire = -897970831;

		// Token: 0x040000A1 RID: 161
		public static int Broken = -101564005;

		// Token: 0x040000A2 RID: 162
		public static int DefaultSetting = 2002876295;

		// Token: 0x040000A3 RID: 163
		public static int Nameplate = -483535085;

		// Token: 0x040000A4 RID: 164
		public static int ResearchExitText = -872135723;

		// Token: 0x040000A5 RID: 165
		public static int ResearchFlask = 56610526;

		// Token: 0x040000A6 RID: 166
		public static int ResearchAppliance = -1879606524;

		// Token: 0x040000A7 RID: 167
		public static int BookingDesk = 238041352;

		// Token: 0x040000A8 RID: 168
		public static int CardViewer = 1771016910;

		// Token: 0x040000A9 RID: 169
		public static int FranchiseShredder = -581219245;

		// Token: 0x040000AA RID: 170
		public static int CardSelector = -1997868587;

		// Token: 0x040000AB RID: 171
		public static int BuilderFloor = -720353319;

		// Token: 0x040000AC RID: 172
		public static int FranchiseBuilderText = -1920103064;

		// Token: 0x040000AD RID: 173
		public static int FixedRunVisual = -1114059052;

		// Token: 0x040000AE RID: 174
		public static int FixedRunPedestal = 1485375733;

		// Token: 0x040000AF RID: 175
		public static int SpeedrunBoardVisual = -1614041568;

		// Token: 0x040000B0 RID: 176
		public static int HalloweenSetting = 82131534;

		// Token: 0x040000B1 RID: 177
		public static int AutumnSetting = -405456638;

		// Token: 0x040000B2 RID: 178
		public static int HugeLayout = 154938708;

		// Token: 0x040000B3 RID: 179
		public static int JanuarySetting = 507410699;

		// Token: 0x040000B4 RID: 180
		public static int JanuaryLayout = -1207945624;

		// Token: 0x040000B5 RID: 181
		public static int FebruarySetting = 1766067755;

		// Token: 0x040000B6 RID: 182
		public static int FebruaryLayout = -1017771555;

		// Token: 0x040000B7 RID: 183
		public static int MarchSetting = 1736695492;

		// Token: 0x040000B8 RID: 184
		public static int MarchLayout = -2142472895;

		// Token: 0x040000B9 RID: 185
		public static int JuneSetting = 1970109064;

		// Token: 0x040000BA RID: 186
		public static int JuneLayout = -1203731809;

		// Token: 0x040000BB RID: 187
		public static int BakerySetting = -31920316;

		// Token: 0x040000BC RID: 188
		public static int BakeryLayout = 206333080;

		// Token: 0x040000BD RID: 189
		public static int Halloween23Layout = 394042671;

		// Token: 0x040000BE RID: 190
		public static int Halloween23Setting = 424841351;

		// Token: 0x040000BF RID: 191
		public static int Christmas22Layout = -791067106;

		// Token: 0x040000C0 RID: 192
		public static int Christmas22Setting = -851159532;

		// Token: 0x040000C1 RID: 193
		public static int[] SpeedrunSetting;

		// Token: 0x040000C2 RID: 194
		public static int[] FixedRunSetting;

		// Token: 0x040000C3 RID: 195
		public static int[] FixedRunLayout;

		// Token: 0x040000C4 RID: 196
		public static int DefaultUnlockPack;

		// Token: 0x040000C5 RID: 197
		public static int WorkshopInputSlot;

		// Token: 0x040000C6 RID: 198
		public static int WorkshopOutputSlot;

		// Token: 0x040000C7 RID: 199
		public static int WorkshopCraftButton;

		// Token: 0x040000C8 RID: 200
		public static int WorkshopWall;

		// Token: 0x040000C9 RID: 201
		public static int WorkshopGate;

		// Token: 0x040000CA RID: 202
		public static int WorkshopMachine;

		// Token: 0x040000CB RID: 203
		public static int PermanentGarageUpgrade;

		// Token: 0x040000CC RID: 204
		public static int AdvancedBuildModeIndicator;

		// Token: 0x040000CD RID: 205
		public static int AdvancedBuildModeIndicatorIngame;

		// Token: 0x040000CE RID: 206
		public static int LoadoutPedestal;

		// Token: 0x040000CF RID: 207
		public static int GarageShelf;

		// Token: 0x040000D0 RID: 208
		public static int GarageInbox;

		// Token: 0x040000D1 RID: 209
		public static int GarageDivider;

		// Token: 0x040000D2 RID: 210
		public static int GreenhouseInbox;

		// Token: 0x040000D3 RID: 211
		public static int GreenhouseShelf;

		// Token: 0x040000D4 RID: 212
		public static int GreenhouseShelfCapped;

		// Token: 0x040000D5 RID: 213
		public static int GreenhouseNurseryShelf;

		// Token: 0x040000D6 RID: 214
		public static int TestNonCombineItem;

		// Token: 0x040000D7 RID: 215
		public static int TestCombineItem1;

		// Token: 0x040000D8 RID: 216
		public static int TestCombineItem2;

		// Token: 0x040000D9 RID: 217
		public static int TestItemGroup;

		// Token: 0x040000DA RID: 218
		public static int Plate;

		// Token: 0x040000DB RID: 219
		public static int FranchiseKitchenTutorial;

		// Token: 0x040000DC RID: 220
		public static int Table;

		// Token: 0x040000DD RID: 221
		public static int DangerHob;

		// Token: 0x040000DE RID: 222
		public static int GasOverride;

		// Token: 0x040000DF RID: 223
		public static int SharpKnife;

		// Token: 0x040000E0 RID: 224
		public static int AchievementView;

		// Token: 0x040000E1 RID: 225
		public static int ExperienceView;

		// Token: 0x040000E2 RID: 226
		public static int UnlockTrackView;

		// Token: 0x040000E3 RID: 227
		public static int Belt;

		// Token: 0x040000E4 RID: 228
		public static int Buffet;

		// Token: 0x040000E5 RID: 229
		public static int SettingSelector;
	}
}
