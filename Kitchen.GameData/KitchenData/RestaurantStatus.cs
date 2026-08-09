using System;

namespace KitchenData
{
	// Token: 0x020000EB RID: 235
	public enum RestaurantStatus
	{
		// Token: 0x04000453 RID: 1107
		None,
		// Token: 0x04000454 RID: 1108
		OneTableMax,
		// Token: 0x04000455 RID: 1109
		NoQueueReset,
		// Token: 0x04000456 RID: 1110
		StartWithDay4 = 4,
		// Token: 0x04000457 RID: 1111
		CustomersAfterClosingTime = 8,
		// Token: 0x04000458 RID: 1112
		CustomersLosePatienceInRoom = 16,
		// Token: 0x04000459 RID: 1113
		MorningRush = 32,
		// Token: 0x0400045A RID: 1114
		LunchRush = 64,
		// Token: 0x0400045B RID: 1115
		DinnerRush = 128,
		// Token: 0x0400045C RID: 1116
		CustomersSlowPlayers = 256,
		// Token: 0x0400045D RID: 1117
		CustomersOrderImmediately = 512,
		// Token: 0x0400045E RID: 1118
		ClearMoneyAtStartOfDay = 1024,
		// Token: 0x0400045F RID: 1119
		RandomOrderSatisfaction = 2048,
		// Token: 0x04000460 RID: 1120
		MessRangeIncrease = 4096,
		// Token: 0x04000461 RID: 1121
		FreeMoneyOnStart = 8192,
		// Token: 0x04000462 RID: 1122
		HasQueuePatienceBoost = 16384,
		// Token: 0x04000463 RID: 1123
		PreparationTime = 32768,
		// Token: 0x04000464 RID: 1124
		ExtraLivesRegenerate = 65536,
		// Token: 0x04000465 RID: 1125
		HiddenProgressBars = 131072,
		// Token: 0x04000466 RID: 1126
		HiddenPatienceBars = 262144,
		// Token: 0x04000467 RID: 1127
		OrdersOnlyWhenClose = 524288,
		// Token: 0x04000468 RID: 1128
		CustomersAllRush = 1048576,
		// Token: 0x04000469 RID: 1129
		CustomersGetSlowed = 2097152,
		// Token: 0x0400046A RID: 1130
		PayBasedOnPatience = 4194304,
		// Token: 0x0400046B RID: 1131
		LeaveExtendedDirt = 8388608,
		// Token: 0x0400046C RID: 1132
		HalloweenTrickConstantMess,
		// Token: 0x0400046D RID: 1133
		HalloweenTrickRandomFires,
		// Token: 0x0400046E RID: 1134
		HalloweenTrickSlowPlayers = 8388612,
		// Token: 0x0400046F RID: 1135
		HalloweenTrickSoloDining,
		// Token: 0x04000470 RID: 1136
		HalloweenTrickMaxDiningGroups,
		// Token: 0x04000471 RID: 1137
		HalloweenTrickResearchCausesFires,
		// Token: 0x04000472 RID: 1138
		HalloweenTrickSlowConveyors,
		// Token: 0x04000473 RID: 1139
		HalloweenTrickCustomersStartFiresWhenLeaving,
		// Token: 0x04000474 RID: 1140
		HalloweenTrickAutoBookingDesk,
		// Token: 0x04000475 RID: 1141
		HalloweenTrickPlayersSwapPlacesRandomly,
		// Token: 0x04000476 RID: 1142
		HalloweenTrickAllPlayersWearSlippers,
		// Token: 0x04000477 RID: 1143
		HalloweenTreatFreeMoney = 8388623,
		// Token: 0x04000478 RID: 1144
		HalloweenTreatAppliance,
		// Token: 0x04000479 RID: 1145
		HalloweenTreatExtraBlueprints,
		// Token: 0x0400047A RID: 1146
		HalloweenTreatAllOrdersEqual,
		// Token: 0x0400047B RID: 1147
		HalloweenTreatBoostSpeed,
		// Token: 0x0400047C RID: 1148
		HalloweenTreatSpeedyCustomers,
		// Token: 0x0400047D RID: 1149
		HalloweenTreatQuickThinkingCustomers,
		// Token: 0x0400047E RID: 1150
		HalloweenTreatDoubleMoneyFromBookingDesk,
		// Token: 0x0400047F RID: 1151
		HalloweenTreatDoubleProcessSpeed,
		// Token: 0x04000480 RID: 1152
		HalloweenTreatGhostPlayers,
		// Token: 0x04000481 RID: 1153
		HalloweenTreatVIP,
		// Token: 0x04000482 RID: 1154
		HalloweenTreatInvertedSpeedChanges,
		// Token: 0x04000483 RID: 1155
		HalloweenTreatPlatesReturnedClean,
		// Token: 0x04000484 RID: 1156
		HalloweenTreatCustomersAreCats = 8388638,
		// Token: 0x04000485 RID: 1157
		AutumnGroupSizesGroup,
		// Token: 0x04000486 RID: 1158
		ChristmasConveyors,
		// Token: 0x04000487 RID: 1159
		JanuaryRedEnvelopes,
		// Token: 0x04000488 RID: 1160
		ChristmasBuffets,
		// Token: 0x04000489 RID: 1161
		BlockSinkBins,
		// Token: 0x0400048A RID: 1162
		HeatWorseDesks,
		// Token: 0x0400048B RID: 1163
		HeatSlowEatingNearMess,
		// Token: 0x0400048C RID: 1164
		HeatWeakStartingAppliances,
		// Token: 0x0400048D RID: 1165
		HeatHasRent,
		// Token: 0x0400048E RID: 1166
		HeatLessMoney,
		// Token: 0x0400048F RID: 1167
		CannotLose,
		// Token: 0x04000490 RID: 1168
		HeatAllowOverchop,
		// Token: 0x04000491 RID: 1169
		HeatNoChopLinger,
		// Token: 0x04000492 RID: 1170
		HeatFlammableMesses,
		// Token: 0x04000493 RID: 1171
		HeatLowPatienceStartsFires,
		// Token: 0x04000494 RID: 1172
		HeatBadProcessesStartFires
	}
}
