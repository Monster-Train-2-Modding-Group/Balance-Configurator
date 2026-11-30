using BalanceConfigurator.Plugin;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using I2.Loc;
using Malee;
using ShinyShoe;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;
using TMPro;
using TrainworksReloaded.Base;
using TrainworksReloaded.Core;
using UnityEngine;
using static BalanceData;
using static CharacterState;
using static DeckScreen;
using static PoolRewardData;

namespace BalanceConfigurator.Plugin
{
    enum ConfigSortOption
    {
        DoNotOverrideDeckSort,
        Default,
        Name,
        CardType,
        Ember,
        Upgrades,
        Rarity
    }

    class ConfigDescriptionBuilder
    {
        public string English { get; set; } = "";
        public string French { get; set; } = "";
        public string German { get; set; } = "";
        public string Russian { get; set; } = "";
        public string Portuguese { get; set; } = "";
        public string Chinese { get; set; } = "";
        public string Spanish { get; set; } = "";
        public string ChineseTraditional { get; set; } = "";
        public string Korean { get; set; } = "";
        public string Japanese { get; set; } = "";

        public override string ToString()
        {
            StringBuilder builder = new();
            if (!string.IsNullOrEmpty(English)) builder.AppendLine(English);
            if (!string.IsNullOrEmpty(French)) builder.AppendLine(French);
            if (!string.IsNullOrEmpty(German)) builder.AppendLine(German);
            if (!string.IsNullOrEmpty(Russian)) builder.AppendLine(Russian);
            if (!string.IsNullOrEmpty(Portuguese)) builder.AppendLine(Portuguese);
            if (!string.IsNullOrEmpty(Chinese)) builder.AppendLine(Chinese);
            if (!string.IsNullOrEmpty(Spanish)) builder.AppendLine(Spanish);
            if (!string.IsNullOrEmpty(ChineseTraditional)) builder.AppendLine(ChineseTraditional);
            if (!string.IsNullOrEmpty(Korean)) builder.AppendLine(Korean);
            if (!string.IsNullOrEmpty(Japanese)) builder.AppendLine(Japanese);
            return builder.ToString().TrimEnd();
        }
    }

    [BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
    public class Plugin : BaseUnityPlugin
    {
        internal static new ManualLogSource Logger = new(MyPluginInfo.PLUGIN_GUID);

        ConfigEntry<int>? startingGold;
        ConfigEntry<int>? maxHandSize;
        ConfigEntry<int>? startOfTurnEnergy;
        ConfigEntry<int>? startOfDeploymentPhaseEnergy;
        ConfigEntry<int>? maxEnergy;
        ConfigEntry<int>? initialDragonsHoardCap;
        ConfigEntry<int>? maxDragonsHoard;
        ConfigEntry<int>? startOfTurnCards;
        ConfigEntry<int>? unitUpgradeSlots;
        ConfigEntry<int>? spellUpgradeSlots;
        ConfigEntry<int>? equipmentUpgradeSlots;
        ConfigEntry<int>? unitMaxUpgradeSlots;
        ConfigEntry<int>? spellMaxUpgradeSlots;
        ConfigEntry<int>? equipmentMaxUpgradeSlots;
        ConfigEntry<int>? numSpawnPointsPerFloor;
        ConfigEntry<int>? characterCapacityPerFloor;
        ConfigEntry<int>? maximumFloorCapacity;
        ConfigEntry<int>? maxMutatorCount;
        ConfigEntry<int>? championUpgradesShown;
        ConfigEntry<float>? mainClanXpFactor;
        ConfigEntry<float>? subClanXpFactor;
        ConfigEntry<int>? alternateChampionUnlockLevel;

        //cardRarityTicketValues
        ConfigEntry<int>? cardRarityTicketCommon;
        ConfigEntry<int>? cardRarityTicketUncommon;
        ConfigEntry<int>? cardRarityTicketRare;
        ConfigEntry<int>? cardRarityTicketChampion;

        //enhancerRarityTicketValues
        ConfigEntry<int>? enhancerRarityTicketCommon;
        ConfigEntry<int>? enhancerRarityTicketUncommon;
        ConfigEntry<int>? enhancerRarityTicketRare;
        ConfigEntry<int>? enhancerRarityTicketChampion;

        //relicRarityTicketValues
        ConfigEntry<int>? relicRarityTicketCommon;
        ConfigEntry<int>? relicRarityTicketUncommon;
        ConfigEntry<int>? relicRarityTicketRare;
        ConfigEntry<int>? relicRarityTicketChampion;

        // goldForSkippingRewards
        ConfigEntry<int>? goldSkipCardDraft;
        ConfigEntry<int>? goldSkipRelicDraft;
        ConfigEntry<int>? goldSkipChampionUpgrade;
        ConfigEntry<int>? goldSkipIndividualRelic;
        ConfigEntry<int>? goldSkipIndividualCard;
        ConfigEntry<int>? goldSkipPurge;
        ConfigEntry<int>? goldSkipLevelUpUnit;

        // new entries
        ConfigEntry<int>? chanceOfOptionalOutpostDialogue;
        ConfigEntry<float>? fastDialogueMultiplier;

        // draft costs
        ConfigEntry<int>? draftCostCommonCardMin;
        ConfigEntry<int>? draftCostCommonCardMax;
        ConfigEntry<int>? draftCostUncommonCardMin;
        ConfigEntry<int>? draftCostUncommonCardMax;
        ConfigEntry<int>? draftCostRareCardMin;
        ConfigEntry<int>? draftCostRareCardMax;

        ConfigEntry<int>? draftCostCommonRelicMin;
        ConfigEntry<int>? draftCostCommonRelicMax;
        ConfigEntry<int>? draftCostUncommonRelicMin;
        ConfigEntry<int>? draftCostUncommonRelicMax;
        ConfigEntry<int>? draftCostRareRelicMin;
        ConfigEntry<int>? draftCostRareRelicMax;
        ConfigEntry<int>? draftCostChampionRelicMin;
        ConfigEntry<int>? draftCostChampionRelicMax;

        ConfigEntry<int>? draftCostCommonEnhancerMin;
        ConfigEntry<int>? draftCostCommonEnhancerMax;
        ConfigEntry<int>? draftCostUncommonEnhancerMin;
        ConfigEntry<int>? draftCostUncommonEnhancerMax;
        ConfigEntry<int>? draftCostRareEnhancerMin;
        ConfigEntry<int>? draftCostRareEnhancerMax;

        // Event ticket counts
        ConfigEntry<int>? balatroEvent;
        ConfigEntry<int>? boneDogTitan;
        ConfigEntry<int>? classPotionsTitan;
        ConfigEntry<int>? classSpikes;
        ConfigEntry<int>? classTomes;
        ConfigEntry<int>? clippedWings;
        ConfigEntry<int>? copier;
        ConfigEntry<int>? corruptedAngels;
        ConfigEntry<int>? cultOfTheLambEvent;
        ConfigEntry<int>? danteReturns;
        ConfigEntry<int>? garfieldBoxes;
        ConfigEntry<int>? inkboundEvent;
        ConfigEntry<int>? inscryptionEvent;
        ConfigEntry<int>? lazarusLeagueLab;
        ConfigEntry<int>? mothersRemnant;
        ConfigEntry<int>? moreOrLessArtifacts;
        ConfigEntry<int>? nonclassCards;
        ConfigEntry<int>? pathOfTheAngel;
        ConfigEntry<int>? penanceFields;
        ConfigEntry<int>? purgeChampion;
        ConfigEntry<int>? purifyingFlame;
        ConfigEntry<int>? pyreHeartUpgrade;
        ConfigEntry<int>? theOldOrder;
        ConfigEntry<int>? titanDominion;
        ConfigEntry<int>? titanEntropy;
        ConfigEntry<int>? titanSavagery;
        ConfigEntry<int>? trainRoomInstall;

        // Banner Drafts
        ConfigEntry<bool>? shatteredHaloAffectsBanners;
        ConfigEntry<uint>? numberOfBannerDraftCards;

        // Soul Savior
        ConfigEntry<int>? unlocksForRunStartSelectButton2;
        ConfigEntry<int>? unlocksForRunStartSelectButton3;
        ConfigEntry<int>? draftRerollCount;
        ConfigEntry<int>? draftRerollUnlocksForBonus1;
        ConfigEntry<int>? draftRerollUnlocksForBonus2;
        ConfigEntry<int>? draftRerollUnlocksForBonus3;

        // Merchant Options
        ConfigEntry<string>? merchantRerollBaseCosts;
        ConfigEntry<string>? merchantEquipmentMergeBaseCosts;
        ConfigEntry<string>? merchantEquipmentDeployableBaseCosts;
        ConfigEntry<string>? merchantLifemotherDuplicatorBaseCosts;
        ConfigEntry<string>? merchantMutatorDuplicatorBaseCosts;
        ConfigEntry<string>? merchantPurgeCov0BaseCosts;
        ConfigEntry<string>? merchantPurgeCov3BaseCosts;
        ConfigEntry<bool>? equipmentMerchantAllowAnyMerge;

        // Class Options

        // Miscellaneous
        ConfigEntry<bool>? eliminateRunRarityFloor;
        ConfigEntry<bool>? eliminateRarityFloorArmsShop;
        //ConfigEntry<bool>? allowPurgingChampionAtUnstableVortex;
        ConfigEntry<bool>? allowCardMasteryForAllRunTypes;
        ConfigEntry<bool>? allowEndlessForAllSinglePlayerRunTypes;
        ConfigEntry<ConfigSortOption>? deckSortDefaultOption;
        ConfigEntry<bool>? persistentDeckSort;
        ConfigEntry<bool>? defaultDeployableSort;
        ConfigEntry<bool>? dualismAffectsAllStatusEffects;
        ConfigEntry<bool>? mt1StrikeTrigger;
        ConfigEntry<int>? maximumStatusEffectStacks;
        ConfigEntry<int>? maximumHpLimit;

        // UI Options
        ConfigEntry<bool>? allowLoreForRelics;
        ConfigEntry<bool>? allowLoreForCharacters;
        ConfigEntry<bool>? allowLoreForCards;

        // QoL
        ConfigEntry<bool>? enableBogwurmPyreRoomStats;
        ConfigEntry<bool>? triggerCountIndicator;
        ConfigEntry<int>? runHistoryMaxEntries;

        // Monolith
        ConfigEntry<int>? monolithDevotionFirstThreshold;
        ConfigEntry<int>? monolithDevotionThresholdIncreasePerLevel;
        ConfigEntry<int>? monolithDevotionPassiveStacksPerLevel;

        const string PURGE_COSTS = "40,50,75,100,125,150,200,225,250";
        const string PURGE_SECONDARY_COSTS = "40,60,90,120,160,200,250,300";
        const string LIFEMOTHER_DUPLICATOR_COSTS = "50,75,100,150,200,250";
        const string DUPLICATOR_COSTS = "75,125,175,225,300,375";

        public void Awake()
        {
            // Plugin startup logic
            Logger = base.Logger;

            FormConfiguration();

            // The action gets called later after all mods are initialized, json parsed, and injected into the game data.
            Railend.ConfigurePostAction(
                c =>
                {
                    // GameDataClient has all of the relevant Provider Objects, We get the instance from the SimpleInjector Container object.
                    var client = c.GetInstance<GameDataClient>();

                    // Get a provider (SaveManager) from GameDataClient.
                    if (!client.TryGetProvider<SaveManager>(out var saveManager))
                    {
                        Logger.LogError("Failed to get SaveManager instance please report this https://github.com/Monster-Train-2-Modding-Group/Balance-Configurator/issues");
                        return;
                    }

                    // Do the magic
                    var allGameData = saveManager.GetAllGameData();
                    ReconfigureBalance(allGameData);
                }
            );


            var harmony = new Harmony(MyPluginInfo.PLUGIN_GUID);
            harmony.PatchAll();

            Logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");
        }

        private void FormConfiguration()
        {
            // Gold
            startingGold = Config.Bind<int>("Gold", "Starting Gold", 50,
                new ConfigDescriptionBuilder
                {
                    English = "Starting Gold in a run.",
                    Chinese = "修改一轮游戏的初始金钱。"
                }.ToString());


            // Hand Size
            startOfTurnCards = Config.Bind<int>("Hand Size", "Initial Hand Size", 5,
                new ConfigDescriptionBuilder
                {
                    English = "Starting hand size.",
                    Chinese = "修改每回合的初始抽牌数量。"
                }.ToString());
            maxHandSize = Config.Bind<int>("Hand Size", "Max Hand Size", 10,
                new ConfigDescriptionBuilder
                {
                    English = "Maximum hand size possible.",
                    Chinese = "修改手牌数量上限。"
                }.ToString());


            // Ember
            startOfTurnEnergy = Config.Bind<int>("Ember", "Starting Ember", 3,
                new ConfigDescriptionBuilder
                {
                    English = "Starting ember gained per turn in a run.",
                    Chinese = "修改每回合获得的初始余烬数量。"
                }.ToString());
            startOfDeploymentPhaseEnergy = Config.Bind<int>("Ember", "Deployment Phase Ember", 1,
                new ConfigDescriptionBuilder
                {
                    English = "Extra ember given during the Deployment Phase.",
                    Chinese = "修改初始部署余烬数量。"
                }.ToString());
            maxEnergy = Config.Bind<int>("Ember", "Maximum Ember", 99,
                new ConfigDescriptionBuilder
                {
                    English = "Maximum ember that is possible during a turn.",
                    Chinese = "修改余烬数量上限。"
                }.ToString());
            

            // Dragons Hoard
            initialDragonsHoardCap = Config.Bind<int>("Dragons Hoard", "Initial Dragons Hoard Cap", 8,
                new ConfigDescriptionBuilder
                {
                    English = "Initial cap on Dragons Hoard.",
                    Chinese = "修改龙族宝藏的初始数量上限。"
                }.ToString());
            maxDragonsHoard = Config.Bind<int>("Dragons Hoard", "Maximum Dragons Hoard Cap", 13,
                new ConfigDescriptionBuilder
                {
                    English = "Maximum cap on Dragons Hoard that's possible in given run.",
                    Chinese = "修改龙族宝藏的最大数量上限。"
                }.ToString());

            // Upgrades and Slots
            unitUpgradeSlots = Config.Bind<int>("Upgrades and Slots", "Unit Initial Upgrade Slots", 2,
                new ConfigDescriptionBuilder
                {
                    English = "Initial amount of unit upgrade slots available.",
                    Chinese = "修改单位的初始升级栏位数量。"
                }.ToString());
            unitMaxUpgradeSlots = Config.Bind<int>("Upgrades and Slots", "Unit Maximum Upgrade Slots", 5,
                new ConfigDescriptionBuilder
                {
                    English = "Maximum amount of unit upgrade slots.",
                    Chinese = "修改单位的最大升级栏位数量。"
                }.ToString());
            spellUpgradeSlots = Config.Bind<int>("Upgrades and Slots", "Spell Initial Upgrade Slots", 2,
                new ConfigDescriptionBuilder
                {
                    English = "Initial amount of spell upgrade slots available.",
                    Chinese = "修改法术的初始升级栏位数量。"
                }.ToString());
            spellMaxUpgradeSlots = Config.Bind<int>("Upgrades and Slots", "Spell Maximum Upgrade Slots", 5,
                new ConfigDescriptionBuilder
                {
                    English = "Maximum amount of spell upgrade slots.",
                    Chinese = "修改法术的最大升级栏位数量。"
                }.ToString());
            equipmentUpgradeSlots = Config.Bind<int>("Upgrades and Slots", "Equipment Initial Upgrade Slots", 2,
                new ConfigDescriptionBuilder
                {
                    English = "Initial amount of equipment upgrade slots available.",
                    Chinese = "修改装备的初始升级栏位数量。"
                }.ToString());
            equipmentMaxUpgradeSlots = Config.Bind<int>("Upgrades and Slots", "Equipment Maximum Upgrade Slots", 4,
                new ConfigDescriptionBuilder
                {
                    English = "Maximum amount of equipment upgrade slots.",
                    Chinese = "修改装备的最大升级栏位数量。"
                }.ToString());
            championUpgradesShown = Config.Bind<int>("Upgrades and Slots", "Champion Upgrades Shown", 2,
                new ConfigDescriptionBuilder
                {
                    English = "Number of champion upgrades shown in the Light Forge.",
                    Chinese = "修改光之锻炉出现的勇者升级数量。"
                }.ToString());

            // Floor Balance
            numSpawnPointsPerFloor = Config.Bind<int>("Floor Balance", "Num Spawn Points Per Floor", 7,
                new ConfigDescriptionBuilder
                {
                    English = "Maximum number of spawn points (characters) that can be present on a side of the floor.",
                    Chinese = "修改每层每方势力的单位数量上限。"
                }.ToString());
            characterCapacityPerFloor = Config.Bind<int>("Floor Balance", "Character Capacity Per Floor", 5,
                new ConfigDescriptionBuilder
                {
                    English = "Initial amount of capacity per floor.",
                    Chinese = "修改每层的初始容量值。"
                }.ToString());
            maximumFloorCapacity = Config.Bind<int>("Floor Balance", "Maximum Capacity", 30,
                new ConfigDescriptionBuilder
                {
                    English = "Maximum capacity per floor (42 is the maximum possible with 7 units at maximum 6 capacity).",
                    Chinese = ""
                }.ToString());
            RoomStateMaximumCapacityPatch.MaximumCapacity = maximumFloorCapacity.Value;

            // Mutators
            maxMutatorCount = Config.Bind<int>("Mutators", "Max Mutator Count", 3,
                new ConfigDescriptionBuilder
                {
                    English = "Maximum amount of mutators that can be applied to a run.",
                    Chinese = "修改一轮游戏的转变器数量上限。"
                }.ToString());

            // XP and Unlocks
            mainClanXpFactor = Config.Bind<float>("XP and Unlocks", "Main Clan Xp Factor", 1.0f,
                new ConfigDescriptionBuilder
                {
                    English = "Scales the base amount of XP amount given to the primary clan at the end of a run.",
                    Chinese = "修改在一轮游戏结束之后，主氏族获得经验的倍率。"
                }.ToString());
            subClanXpFactor = Config.Bind<float>("XP and Unlocks", "Sub Clan Xp Factor", 0.5f,
                new ConfigDescriptionBuilder
                {
                    English = "Scales the base amount of XP amount given to the allied clan at the end of a run.",
                    Chinese = "修改在一轮游戏结束之后，盟友氏族获得经验的倍率。"
                }.ToString());
            alternateChampionUnlockLevel = Config.Bind<int>("XP and Unlocks", "Alternate Champion Unlock Level", 5,
                new ConfigDescription(new ConfigDescriptionBuilder
                {
                    English = "The level at which the alternate champion is available.",
                    Chinese = "修改备选勇者的解锁等级。"
                }.ToString(), new AcceptableValueRange<int>(0, 10)));


            //cardRarityTicketValues
            cardRarityTicketCommon = Config.Bind<int>("Card Rarity Ticket Counts", "Common", 940,
                new ConfigDescriptionBuilder
                {
                    English = "Number of tickets that will produce a common card when drafting a card. (Rings 1 & 2 only, non banner drafts)",
                    Chinese = "修改自选卡牌中，普通卡牌出现的权重。出现的几率为该权重占权重总和中的比例。（仅前2层区域的除战旗以外的自选卡牌）"
                }.ToString());
            cardRarityTicketUncommon = Config.Bind<int>("Card Rarity Ticket Counts", "Uncommon", 55,
                new ConfigDescriptionBuilder
                {
                    English = "Number of tickets that will produce a uncommon card when drafting a card.",
                    Chinese = "修改自选卡牌中，高级卡牌出现的权重。出现的几率为该权重占权重总和中的比例。"
                }.ToString());
            cardRarityTicketRare = Config.Bind<int>("Card Rarity Ticket Counts", "Rare", 5,
                new ConfigDescriptionBuilder
                {
                    English = "Number of tickets that will produce a rare card when drafting a card.",
                    Chinese = "修改自选卡牌中，稀有卡牌出现的权重。出现的几率为该权重占权重总和中的比例。"
                }.ToString());
            cardRarityTicketChampion = Config.Bind<int>("Card Rarity Ticket Counts", "Champion", 0,
                new ConfigDescriptionBuilder
                {
                    English = "(Unused) number of tickets that will produce a champion card in a card draft.",
                    Chinese = "（未使用）修改自选卡牌中，勇者卡牌出现的权重。出现的几率为该权重占权重总和中的比例。"
                }.ToString());


            //enhancerRarityTicketValues
            enhancerRarityTicketCommon = Config.Bind<int>("Enhancer (Shop Upgrade) Rarity Ticket Counts", "Common", 70,
                new ConfigDescriptionBuilder
                {
                    English = "Number of tickets that will produce a common enhancer when finding an enhancer.",
                    Chinese = "修改商店升级中，普通升级石出现的权重。出现的几率为该权重占权重总和中的比例。"
                }.ToString());
            enhancerRarityTicketUncommon = Config.Bind<int>("Enhancer (Shop Upgrade) Rarity Ticket Counts", "Uncommon", 30,
                new ConfigDescriptionBuilder
                {
                    English = "Number of tickets that will produce a uncommon enhancer when finding an enhancer.",
                    Chinese = "修改商店升级中，高级升级石出现的权重。出现的几率为该权重占权重总和中的比例。"
                }.ToString());
            enhancerRarityTicketRare = Config.Bind<int>("Enhancer (Shop Upgrade) Rarity Ticket Counts", "Rare", 0,
                new ConfigDescriptionBuilder
                {
                    English = "Number of tickets that will produce a rare enhancer when finding an enhancer.",
                    Chinese = "修改商店升级中，稀有升级石出现的权重。出现的几率为该权重占权重总和中的比例。"
                }.ToString());
            enhancerRarityTicketChampion = Config.Bind<int>("Enhancer (Shop Upgrade) Rarity Ticket Counts", "Champion", 0,
                new ConfigDescriptionBuilder
                {
                    English = "(Unused) number of tickets that will produce a champion enhancer when finding an enhancer.",
                    Chinese = "（未使用）修改商店升级中，勇者升级石出现的权重。出现的几率为该权重占权重总和中的比例。"
                }.ToString());


            //relicRarityTicketValues
            relicRarityTicketCommon = Config.Bind<int>("Relic Rarity Ticket Counts", "Common", 80,
                new ConfigDescriptionBuilder
                {
                    English = "Number of tickets that will produce a common relic when drafting a relic.",
                    Chinese = "修改自选神器中，普通神器出现的权重。出现的几率为该权重占权重总和中的比例。"
                }.ToString());
            relicRarityTicketUncommon = Config.Bind<int>("Relic Rarity Ticket Counts", "Uncommon", 20,
                new ConfigDescriptionBuilder
                {
                    English = "Number of tickets that will produce a uncommon relic when drafting a relic.",
                    Chinese = "修改自选神器中，高级神器出现的权重。出现的几率为该权重占权重总和中的比例。"
                }.ToString());
            relicRarityTicketRare = Config.Bind<int>("Relic Rarity Ticket Counts", "Rare", 0,
                new ConfigDescriptionBuilder
                {
                    English = "Number of tickets that will produce a rare relic when drafting a relic.",
                    Chinese = "修改自选神器中，稀有神器出现的权重。出现的几率为该权重占权重总和中的比例。"
                }.ToString());
            relicRarityTicketChampion = Config.Bind<int>("Relic Rarity Ticket Counts", "Champion", 0,
                new ConfigDescriptionBuilder
                {
                    English = "Unused no chance of finding a champion relic in a relic draft.",
                    Chinese = "（未使用）修改自选神器中，勇者神器出现的权重。出现的几率为该权重占权重总和中的比例。"
                }.ToString());


            // goldForSkippingRewards
            goldSkipCardDraft = Config.Bind<int>("Gold For Skipping Rewards", "Card Draft", 10,
                new ConfigDescriptionBuilder
                {
                    English = "Gold for skipping a Card Draft.",
                    Chinese = "修改跳过自选卡牌时获得的金钱。"
                }.ToString());
            goldSkipRelicDraft = Config.Bind<int>("Gold For Skipping Rewards", "Relic Draft", 25,
                new ConfigDescriptionBuilder
                {
                    English = "Gold for skipping a Relic Draft.",
                    Chinese = "修改跳过自选神器时获得的金钱。"
                }.ToString());
            goldSkipChampionUpgrade = Config.Bind<int>("Gold For Skipping Rewards", "Champion Upgrade Draft", 0,
                new ConfigDescriptionBuilder
                {
                    English = "Gold for skipping a Champion Upgrade.",
                    Chinese = "修改跳过勇者升级时获得的金钱。"
                }.ToString());
            goldSkipIndividualRelic = Config.Bind<int>("Gold For Skipping Rewards", "Individual Relic", 25,
                new ConfigDescriptionBuilder
                {
                    English = "Gold for skipping a singular Relic Draft.",
                    Chinese = "修改跳过单件神器时获得的金钱。"
                }.ToString());
            goldSkipIndividualCard = Config.Bind<int>("Gold For Skipping Rewards", "Individual Card", 10,
                new ConfigDescriptionBuilder
                {
                    English = "Gold for skipping a singular Card Draft.",
                    Chinese = "修改跳过单张卡牌时获得的金钱。"
                }.ToString());
            goldSkipPurge = Config.Bind<int>("Gold For Skipping Rewards", "Purge", 0,
                new ConfigDescriptionBuilder
                {
                    English = "Gold for skipping a Purge.",
                    Chinese = "修改跳过移除卡牌时获得的金钱。"
                }.ToString());
            goldSkipLevelUpUnit = Config.Bind<int>("Gold For Skipping Rewards", "Level Up Unit", 0,
                new ConfigDescriptionBuilder
                {
                    English = "(Unused) Gold for skipping a Level Up Unit.",
                    Chinese = "（未使用）修改跳过升级单位时获得的金钱。"
                }.ToString());


            chanceOfOptionalOutpostDialogue = Config.Bind<int>("Dialogues", "Chance of Optional Output Dialogue", 30,
                new ConfigDescription(new ConfigDescriptionBuilder
                {
                    English = "Percentage chance of getting an optional outpost dialogue after a run.",
                    Chinese = "修改在一轮游戏结束之后，契约前哨站可选对话的出现概率百分比。"
                }.ToString(), new AcceptableValueRange<int>(0, 100)));
            fastDialogueMultiplier = Config.Bind<float>("Dialogues", "Fast Dialog Multiplier", 2.0f,
                new ConfigDescriptionBuilder
                {
                    English = "Multiplier for fast dialogues.",
                    Chinese = "修改对话的速度倍率。"
                }.ToString());


            draftCostCommonCardMin = Config.Bind<int>("Card Draft Costs", "Minimum Cost Common Card", 20,
                new ConfigDescriptionBuilder
                {
                    English = "Minimum cost of a common card.",
                    Chinese = "修改普通卡牌的最低价格。"
                }.ToString());
            draftCostCommonCardMax = Config.Bind<int>("Card Draft Costs", "Maximum Cost Common Card", 20,
                new ConfigDescriptionBuilder
                {
                    English = "Maximum cost of an common card.",
                    Chinese = "修改普通卡牌的最高价格。"
                }.ToString());
            draftCostUncommonCardMin = Config.Bind<int>("Card Draft Costs", "Minimum Cost Uncommon Card", 40,
                new ConfigDescriptionBuilder
                {
                    English = "Minimum cost of a uncommon card.",
                    Chinese = "修改高级卡牌的最低价格。"
                }.ToString());
            draftCostUncommonCardMax = Config.Bind<int>("Card Draft Costs", "Maximum Cost Uncommon Card", 40,
                new ConfigDescriptionBuilder
                {
                    English = "Maximum cost of an uncommon card.",
                    Chinese = "修改高级卡牌的最高价格。"
                }.ToString());
            draftCostRareCardMin = Config.Bind<int>("Card Draft Costs", "Minimum Cost Rare Card", 90,
                new ConfigDescriptionBuilder
                {
                    English = "Minimum cost of a rare card.",
                    Chinese = "修改稀有卡牌的最低价格。"
                }.ToString());
            draftCostRareCardMax = Config.Bind<int>("Card Draft Costs", "Maximum Cost Rare Card", 90,
                new ConfigDescriptionBuilder
                {
                    English = "Maximum cost of a rare card.",
                    Chinese = "修改稀有卡牌的最高价格。"
                }.ToString());


            draftCostCommonRelicMin = Config.Bind<int>("Relic Draft Costs", "Minimum Cost Common Relic", 125,
                new ConfigDescriptionBuilder
                {
                    English = "Minimum cost of a common artifact.",
                    Chinese = "修改普通神器的最低价格。"
                }.ToString());
            draftCostCommonRelicMax = Config.Bind<int>("Relic Draft Costs", "Maximum Cost Common Relic", 175,
                new ConfigDescriptionBuilder
                {
                    English = "Maximum cost of an common artifact.",
                    Chinese = "修改普通神器的最高价格。"
                }.ToString());
            draftCostUncommonRelicMin = Config.Bind<int>("Relic Draft Costs", "Minimum Cost Uncommon Relic", 125,
                new ConfigDescriptionBuilder
                {
                    English = "Minimum cost of a uncommon artifact.",
                    Chinese = "修改高级神器的最低价格。"
                }.ToString());
            draftCostUncommonRelicMax = Config.Bind<int>("Relic Draft Costs", "Maximum Cost Uncommon Relic", 175,
                new ConfigDescriptionBuilder
                {
                    English = "Maximum cost of an uncommon artifact.",
                    Chinese = "修改高级神器的最高价格。"
                }.ToString());
            draftCostRareRelicMin = Config.Bind<int>("Relic Draft Costs", "Minimum Cost Rare Relic", 999,
                new ConfigDescriptionBuilder
                {
                    English = "(Unused) Minimum cost of a rare shop artifact.",
                    Chinese = "（未使用）修改稀有神器的最低价格。"
                }.ToString());
            draftCostRareRelicMax = Config.Bind<int>("Relic Draft Costs", "Maximum Cost Rare Relic", 999,
                new ConfigDescriptionBuilder
                {
                    English = "(Unused) Maximum cost of a rare artifact.",
                    Chinese = "（未使用）修改稀有神器的最高价格。"
                }.ToString());
            draftCostChampionRelicMin = Config.Bind<int>("Relic Draft Costs", "Minimum Cost Champion Relic", 600,
                new ConfigDescriptionBuilder
                {
                    English = "Minimum cost of a champion artifact (boss relics in soul savior mode).",
                    Chinese = "（灵魂救星模式）修改大首领神器的最低价格。"
                }.ToString());
            draftCostChampionRelicMax = Config.Bind<int>("Relic Draft Costs", "Maximum Cost Champion Relic", 600,
                new ConfigDescriptionBuilder
                {
                    English = "Maximum cost of a champion artifact (boss relics in soul savior mode).",
                    Chinese = "（灵魂救星模式）修改大首领神器的最高价格。"
                }.ToString());



            draftCostCommonEnhancerMin = Config.Bind<int>("Enhancer (Shop Upgrade) Draft Costs", "Minimum Cost Common Enhancer", 15,
                new ConfigDescriptionBuilder
                {
                    English = "Minimum cost of a common shop upgrade.",
                    Chinese = "修改普通升级石的最低价格。"
                }.ToString());
            draftCostCommonEnhancerMax = Config.Bind<int>("Enhancer (Shop Upgrade) Draft Costs", "Maximum Cost Common Enhancer", 25,
                new ConfigDescriptionBuilder
                {
                    English = "Maximum cost of an common shop upgrade.",
                    Chinese = "修改普通升级石的最高价格。"
                }.ToString());
            draftCostUncommonEnhancerMin = Config.Bind<int>("Enhancer (Shop Upgrade) Draft Costs", "Minimum Cost Uncommon Enhancer", 35,
                new ConfigDescriptionBuilder
                {
                    English = "Minimum cost of a uncommon shop upgrade.",
                    Chinese = "修改高级升级石的最低价格。"
                }.ToString());
            draftCostUncommonEnhancerMax = Config.Bind<int>("Enhancer (Shop Upgrade) Draft Costs", "Maximum Cost Uncommon Enhancer", 35,
                new ConfigDescriptionBuilder
                {
                    English = "Maximum cost of an uncommon shop upgrade.",
                    Chinese = "修改高级升级石的最高价格。"
                }.ToString());
            draftCostRareEnhancerMin = Config.Bind<int>("Enhancer (Shop Upgrade) Draft Costs", "Minimum Cost Rare Enhancer", 80,
                new ConfigDescriptionBuilder
                {
                    English = "Minimum cost of a rare shop upgrade.",
                    Chinese = "修改稀有升级石的最低价格。"
                }.ToString());
            draftCostRareEnhancerMax = Config.Bind<int>("Enhancer (Shop Upgrade) Draft Costs", "Maximum Cost Rare Enhancer", 110,
                new ConfigDescriptionBuilder
                {
                    English = "Maximum cost of a rare shop upgrade.",
                    Chinese = "修改稀有升级石的最高价格。"
                }.ToString());

            runHistoryMaxEntries = Config.Bind<int>("Run History Max Entries", "Run History", 100,
                new ConfigDescriptionBuilder
                {
                    English = "Maximum number of entries allowed in Run History.",
                    Chinese = "修改历史记录的条目数量上限。"
                }.ToString());
            PatchRunHistory1.RunHistoryMaxEntries = runHistoryMaxEntries.Value;

            deckSortDefaultOption = Config.Bind<ConfigSortOption>("Deck Options", "Default Sort Option", ConfigSortOption.DoNotOverrideDeckSort,
                new ConfigDescriptionBuilder
                {
                    English = "Default sort option for the Deck. The default does not override the default sorting method of the deck.",
                    Chinese = "修改卡组默认采用哪种排序方式。不会修改游戏本体“默认”选项对应的排序方式。可供选择的选项分别为：该功能不生效、默认、名字、卡牌类型、余烬费用、升级、稀有度。"
                }.ToString());
            PatchDeckScreen.OverrideSortMode = deckSortDefaultOption.Value;

            persistentDeckSort = Config.Bind<bool>("Deck Options", "Persistent Deck Sort", false,
                new ConfigDescriptionBuilder
                {
                    English = "The selected deck sort option persists, the game remembers the last selected deck sort option and will store it in \"Default Sort Option\"",
                    Chinese = "修改游戏本体“默认”选项对应的卡组排序方式。如果启用，则修改为上次选择的卡组排序方式。"
                }.ToString());
            PatchDeckScreenPersistSort.config = deckSortDefaultOption;
            PatchDeckScreenPersistSort.SortOptionShouldPersist = persistentDeckSort.Value;

            defaultDeployableSort = Config.Bind<bool>("Deck Options", "Change Default Sort to Deployment Hand", false,
                new ConfigDescriptionBuilder
                {
                    English = "The \"Default\" (in game) sort option now sorts the deck by Deployment Hand (total attack by each priority) then alphabetically",
                    Chinese = "修改游戏本体“默认”选项对应的卡组排序方式。如果启用，则将修改为可部署卡牌在前。"
                }.ToString());
            DeckScreenHandleDeployableSort.DefaultIsDeployableSort = defaultDeployableSort.Value;

            dualismAffectsAllStatusEffects = Config.Bind<bool>("Characters", "Dualism Affects All Status Effects", false,
              new ConfigDescriptionBuilder
              {
                  English = "Dualism affects all status effects (Enabling this gives the behavior of dualism in the MT2 demo).",
                  Chinese = ""
              }.ToString());
            DualismAffectsAllStatusEffectsPatch.Enable = dualismAffectsAllStatusEffects.Value;

            mt1StrikeTrigger = Config.Bind<bool>("Characters", "Strike Triggers behaves like MT1", false,
              new ConfigDescriptionBuilder
              {
                  English = "Returns MT1s Strike trigger (Strike will trigger off non-status effect damage. i.e. Shadow Eaters Gorge trigger damage would trigger Strike).",
                  Chinese = ""
              }.ToString());
            MT1StrikeTriggerPatch.Enable = mt1StrikeTrigger.Value;

            maximumStatusEffectStacks = Config.Bind<int>("Characters", "Maximum Status Effect Stack Limit", 9999,
              new ConfigDescriptionBuilder
              {
                  English = "Maximum number of status effect stacks.",
                  Chinese = ""
              }.ToString());
            StatusEffectStackLimitPatch.MaximumStacks = maximumStatusEffectStacks.Value;

            maximumHpLimit = Config.Bind<int>("Characters", "Maximum HP", 99999,
              new ConfigDescriptionBuilder
              {
                  English = "Maximum HP Limit for a character.",
                  Chinese = ""
              }.ToString());
            CharacterMaximumHpLimitPatch.MaximumHpLimit = maximumHpLimit.Value;


            // Story ticket counts
            ConfigDescription genericDescription = new ConfigDescription(new ConfigDescriptionBuilder
                {
                    English = $"Number of tickets that will produce this event.",
                    Chinese = "修改这个事件出现的权重。"
                }.ToString(), new AcceptableValueRange<int>(0, 100));

            cultOfTheLambEvent  = Config.Bind<int>("Story Ticket Counts", "Cult of the Lamb",        7, genericDescription);
            pathOfTheAngel      = Config.Bind<int>("Story Ticket Counts", "Path of the Angel",      10, genericDescription);
            penanceFields       = Config.Bind<int>("Story Ticket Counts", "Penitent Suits",         10, genericDescription);
            
            boneDogTitan        = Config.Bind<int>("Story Ticket Counts", "Bone Dog",               10, genericDescription);
            moreOrLessArtifacts = Config.Bind<int>("Story Ticket Counts", "Historian Records",      10, genericDescription);
            pyreHeartUpgrade    = Config.Bind<int>("Story Ticket Counts", "Divine Shards",          10, genericDescription);
            trainRoomInstall    = Config.Bind<int>("Story Ticket Counts", "Heph Blueprints",        10, genericDescription);
            clippedWings        = Config.Bind<int>("Story Ticket Counts", "Clipped Wings",          10, genericDescription);
            danteReturns        = Config.Bind<int>("Story Ticket Counts", "Dante Returns",          10, genericDescription);
            classPotionsTitan   = Config.Bind<int>("Story Ticket Counts", "Gremlin Looter",         10, genericDescription);
            lazarusLeagueLab    = Config.Bind<int>("Story Ticket Counts", "Plague Doctor",          10, genericDescription);
            corruptedAngels     = Config.Bind<int>("Story Ticket Counts", "Archus",                 10, genericDescription);
            classTomes          = Config.Bind<int>("Story Ticket Counts", "Library",                15, genericDescription);
            inscryptionEvent    = Config.Bind<int>("Story Ticket Counts", "Inscryption",            15, genericDescription);
            classSpikes         = Config.Bind<int>("Story Ticket Counts", "Railspikes",             15, genericDescription);
            titanDominion       = Config.Bind<int>("Story Ticket Counts", "Fountain of Dominion",   15, genericDescription);
            titanSavagery       = Config.Bind<int>("Story Ticket Counts", "Savagery Statue",        15, genericDescription);
            titanEntropy        = Config.Bind<int>("Story Ticket Counts", "Entropy Crystals",       15, genericDescription);
            inkboundEvent       = Config.Bind<int>("Story Ticket Counts", "Inkbound",               15, genericDescription);
            nonclassCards       = Config.Bind<int>("Story Ticket Counts", "Wreckage Remains",       20, genericDescription);
            copier              = Config.Bind<int>("Story Ticket Counts", "Mysterious Mirror",      25, genericDescription);
            garfieldBoxes       = Config.Bind<int>("Story Ticket Counts", "Wondrous Boxes",         25, genericDescription);
            balatroEvent        = Config.Bind<int>("Story Ticket Counts", "Balatro",                25, genericDescription);
            mothersRemnant      = Config.Bind<int>("Story Ticket Counts", "Mothers Remnant",        10, genericDescription);
            theOldOrder         = Config.Bind<int>("Story Ticket Counts", "The Old Order",          10, genericDescription);
            purifyingFlame      = Config.Bind<int>("Story Ticket Counts", "Purifying Flame",        10, genericDescription);
            purgeChampion       = Config.Bind<int>("Story Ticket Counts", "Purge Champion",         10, genericDescription);

            // Merchants
            merchantRerollBaseCosts = Config.Bind<string>("Merchant Options", "Merchant Reroll Base Costs", "50",
                new ConfigDescription(new ConfigDescriptionBuilder
                {
                    English = "List of successive costs (comma separated) to reroll at a merchant. Each type of merchant has its own separate purchase counter. Covenant 3 will increase the price by 50% rounded up.",
                    Chinese = "修改刷新商店的基础价格，请输入一个数字或者用英文逗号分隔的一组从小到大排列的数字。（每种商店有各自的购买次数计数器，契约3会使价格提高50%）"
                }.ToString()));
            merchantEquipmentMergeBaseCosts = Config.Bind<string>("Merchant Options", "Equipment Merge Base Costs", "75",
                new ConfigDescription(new ConfigDescriptionBuilder
                {
                    English = "List of successive costs (comma separated) to merge equipment at an equipment merchant.",
                    Chinese = "修改融合装备的基础价格，请输入一个数字或者用英文逗号分隔的一组从小到大排列的数字。"
                }.ToString()));
            merchantEquipmentDeployableBaseCosts = Config.Bind<string>("Merchant Options", "Deployable Base Costs", "75",
                new ConfigDescription(new ConfigDescriptionBuilder
                {
                    English = "List of successive costs (comma separated) to apply Deployable at an equipment merchant.",
                    Chinese = "修改可部署升級的基础价格，请输入一个数字或者用英文逗号分隔的一组从小到大排列的数字。"
                }.ToString()));
            merchantLifemotherDuplicatorBaseCosts = Config.Bind<string>("Merchant Options", "Lifemother Pyre Duplicator Base Costs", LIFEMOTHER_DUPLICATOR_COSTS,
                new ConfigDescription(new ConfigDescriptionBuilder
                {
                    English = "List of successive costs (comma separated) to duplicate a card at a merchant (w/ Lifemother's Pyre).",
                    Chinese = "修改生命之母薪火的复制卡牌的基础价格，请输入一个数字或者用英文逗号分隔的一组从小到大排列的数字。"
                }.ToString()));
            merchantMutatorDuplicatorBaseCosts = Config.Bind<string>("Merchant Options", "Duplicator Base Costs", DUPLICATOR_COSTS,
                new ConfigDescription(new ConfigDescriptionBuilder
                {
                    English = "List of successive costs (comma separated) to duplicate a card at a merchant (w/ Buying Power Mutator).",
                    Chinese = "修改购买力转变器的复制卡牌的基础价格，请输入一个数字或者用英文逗号分隔的一组从小到大排列的数字。"
                }.ToString()));
            merchantPurgeCov0BaseCosts = Config.Bind<string>("Merchant Options", "Purge (Covenant 0-2) Base Costs", PURGE_COSTS,
                new ConfigDescription(new ConfigDescriptionBuilder
                {
                    English = "List of successive costs (comma separated) to purge a card at a merchant (Covenant 0-2).",
                    Chinese = "修改0-2契约移除卡牌的基础价格，请输入一个数字或者用英文逗号分隔的一组从小到大排列的数字。"
                }.ToString()));
            merchantPurgeCov3BaseCosts = Config.Bind<string>("Merchant Options", "Purge (Covenant 3+) Base Costs", PURGE_SECONDARY_COSTS,
                new ConfigDescription(new ConfigDescriptionBuilder
                {
                    English = "List of successive costs (comma separated) to purge a card at a merchant (Covenant 3-10).",
                    Chinese = "修改3-10契约移除卡牌的基础价格，请输入一个数字或者用英文逗号分隔的一组从小到大排列的数字。"
                }.ToString()));

            equipmentMerchantAllowAnyMerge = Config.Bind<bool>("Merchant Options", "Permissive Equipment Merge", false,
                new ConfigDescription(new ConfigDescriptionBuilder
                {
                    English = "Allows more combinations of equipment to be merged. This includes merging with self, \"banned\" combo merge. Does not include (Merged Equipment, Enemy Equipment, Two Equipment with Abilities).",
                    Chinese = "修改融合装备的限制条件。如果启用，则修改为允许融合同种装备、原版中被“禁用”的特殊组合；但是仍然禁用多次融合装备、融合敌方装备、融合两次都带有能力的装备。"
                }.ToString()));
            EquipmentMergeDisableInvalidComboPatch.Enable = equipmentMerchantAllowAnyMerge.Value;

            // Banner Drafts
            shatteredHaloAffectsBanners = Config.Bind<bool>("Unit Banner Drafts", "Shattered Halo Applies To Banner Drafts", false,
                new ConfigDescriptionBuilder
                {
                    English = "Force Shattered Halo to apply to Banner Drafts as well as Card Drafts.",
                    Chinese = "修改破碎光环是否也对自选战旗生效。"
                }.ToString());

            numberOfBannerDraftCards = Config.Bind<uint>("Unit Banner Drafts", "Number of Cards Offered For Unit Banner Drafts", 2,
                new ConfigDescription(new ConfigDescriptionBuilder
                {
                    English = "Number of unit cards offered for a clan banner map node.",
                    Chinese = "修改自选战旗出现的单位数量。"
                }.ToString(), new AcceptableValueRange<uint>(1u, 3u)));

            // Card Drafts
            eliminateRunRarityFloor = Config.Bind<bool>("Card Drafts", "Allow Common Cards After Ring 2", false,
                new ConfigDescriptionBuilder
                {
                    English = "Eliminates the rarity floor for card drafts for battle rewards after ring 2. Highly recommended to adjust the Card Rarity Ticket Counts and lower the common rarity ticket count if you enable this.",
                    Chinese = "修改从3层开始是否会出现普通卡牌。如果启用，强烈建议修改各稀有度卡牌的出现权重，尤其是普通卡牌的出现权重。"
                }.ToString());

            // Arms Shop
            eliminateRarityFloorArmsShop = Config.Bind<bool>("Arms shop", "Allow Sale of Common Cards", false,
                new ConfigDescriptionBuilder
                {
                    English = "Allows common rarity equipment and room cards to be sold at the arms shop.",
                    Chinese = "修改武器商人是否会售卖普通稀有度的装备或房间卡。"
                }.ToString());

            allowCardMasteryForAllRunTypes = Config.Bind<bool>("Card Mastery", "Allow Cards to be Mastered From Any Run Type", false,
                new ConfigDescriptionBuilder
                {
                    English = "Allows cards to be mastered in Dimensional Challenges, Custom Runs, and Community Challenges.",
                    Chinese = "修改位面挑战、自定义游戏和社区挑战是否也会精通卡牌。"
                }.ToString());
            PatchCardMastery.OverrideCardMasteryRuns = allowCardMasteryForAllRunTypes.Value;

            allowEndlessForAllSinglePlayerRunTypes = Config.Bind<bool>("Endless Mode", "Allow Endless from Any Single Player Run", false,
                new ConfigDescriptionBuilder
                {
                    English = "Allow Endless mode to start from any single player non-online run type (Excludes Soul Savior).",
                    Chinese = "修改所有的（带转变器的）单人本地非灵魂救星模式的游戏是否都可以开始无尽模式。"
                }.ToString());
            PatchEndlessMode.OverrideEndlessRuns = allowEndlessForAllSinglePlayerRunTypes.Value;

            unlocksForRunStartSelectButton2 = Config.Bind<int>("Soul Savior Options", "Upgrade Selection 1", 11,
                new ConfigDescription(new ConfigDescriptionBuilder
                {
                    English = "Soul Unlocks Required For 2 At Run Start.",
                    Chinese = "修改解锁第2个初始灵魂选择的灵魂需求数量。"
                }.ToString(), new AcceptableValueRange<int>(2, 33)));

            unlocksForRunStartSelectButton3 = Config.Bind<int>("Soul Savior Options", "Upgrade Selection 2", 33,
                new ConfigDescription(new ConfigDescriptionBuilder
                {
                    English = "Soul Unlocks Required For 3 At Run Start.",
                    Chinese = "修改解锁第3个初始灵魂选择的灵魂需求数量。"
                }.ToString(), new AcceptableValueRange<int>(3, 33)));

            draftRerollCount = Config.Bind<int>("Soul Savior Options", "Draft Reroll Count", 1,
                new ConfigDescription(new ConfigDescriptionBuilder
                {
                    English = "Base number of rerolls for soul drafting.",
                    Chinese = "修改自选灵魂的基础刷新次数。"
                }.ToString()));

            draftRerollUnlocksForBonus1 = Config.Bind<int>("Soul Savior Options", "Upgrade Rerolls 1", 5,
                new ConfigDescription(new ConfigDescriptionBuilder
                {
                    English = "Number of souls unlocked to get 1 extra reroll.",
                    Chinese = "修改解锁第2次自选灵魂刷新的灵魂需求数量。"
                }.ToString()));

            draftRerollUnlocksForBonus2 = Config.Bind<int>("Soul Savior Options", "Upgrade Rerolls 2", 15,
                new ConfigDescription(new ConfigDescriptionBuilder
                {
                    English = "Number of souls unlocked to get 2 extra rerolls.",
                    Chinese = "修改解锁第3次自选灵魂刷新的灵魂需求数量。"
                }.ToString()));

            draftRerollUnlocksForBonus3 = Config.Bind<int>("Soul Savior Options", "Upgrade Rerolls 3", 25,
                new ConfigDescription(new ConfigDescriptionBuilder
                {
                    English = "Number of souls unlocked to get 3 extra rerolls.",
                    Chinese = "修改解锁第4次自选灵魂刷新的灵魂需求数量。"
                }.ToString()));

            allowLoreForRelics = Config.Bind<bool>("Lore Tooltip Options", "Allow Lore in Relic Tooltips", false,
                new ConfigDescription(new ConfigDescriptionBuilder
                {
                    English = "Allow showing lore in Artifact tooltips.",
                    Chinese = "修改是否在神器的提示信息中显示故事。"
                }.ToString()));
            EnableRelicTooltipsPatch.Enable = allowLoreForRelics.Value;

            allowLoreForCharacters = Config.Bind<bool>("Lore Tooltip Options", "Allow Lore in Character Tooltips", false,
                new ConfigDescription(new ConfigDescriptionBuilder
                {
                    English = "Allow showing lore in Character tooltips.",
                    Chinese = "修改是否在单位的提示信息中显示故事。"
                }.ToString()));
            EnableCharacterTooltipsPatch.Enable = allowLoreForCharacters.Value;

            allowLoreForCards = Config.Bind<bool>("Lore Tooltip Options", "Allow Lore in Card Tooltips", false,
                new ConfigDescription(new ConfigDescriptionBuilder
                {
                    English = "Allow showing lore in Card tooltips.",
                    Chinese = "修改是否在卡牌的提示信息中显示故事。"
                }.ToString()));
            EnableCardTooltipsPatch.Enable = allowLoreForCards.Value;

            enableBogwurmPyreRoomStats = Config.Bind<bool>("UI Enhancements", "Display Bogwurm Pyre Room Increasees", false,
                new ConfigDescription(new ConfigDescriptionBuilder
                {
                    English = "Allow Train Stats UI to display Room Capacity Per floor when playing with Bogwurm's Growth Pyre",
                    Chinese = "修改在薪火选择帕格乌的生长时，左上角火车属性UI是否显示每层的容量增加量。"
                }.ToString()));
            BogwurmInfo_TrainStatsUIInitializePatch.Enable = enableBogwurmPyreRoomStats.Value;

            triggerCountIndicator = Config.Bind<bool>("UI Enhancements", "Display Base Fire Count for Triggers", false,
                new ConfigDescription(new ConfigDescriptionBuilder
                {
                    English = "Enabling showing a base fire count with all triggers (Currently Slay only).",
                    Chinese = "修改是否显示触发器的预览触发次数（目前只有杀戮触发器）。"
                }.ToString()));
            SlayIndicator_CharacterState_FireTriggers_Patch.Enable = triggerCountIndicator.Value;

            monolithDevotionFirstThreshold = Config.Bind<int>("Monolith Options", "Devotion First Threshold", 3,
                new ConfigDescription(new ConfigDescriptionBuilder
                {
                    English = "Amount of flat devotion points to get to level 1. (The B in this formula Devotion needed for level = A * level + B)",
                    Chinese = ""
                }.ToString()));

            monolithDevotionThresholdIncreasePerLevel = Config.Bind<int>("Monolith Options", "Devotion Threshold Increase Per Level", 3,
                new ConfigDescription(new ConfigDescriptionBuilder
                {
                    English = "Amount of additional devotion points needed to get to the next level, scales with the level. (The A in this formula Devotion needed for level = A * level + B)",
                    Chinese = ""
                }.ToString()));

            monolithDevotionPassiveStacksPerLevel = Config.Bind<int>("Monolith Options", "Zeal Gain For Devotion Level", 2,
                new ConfigDescription(new ConfigDescriptionBuilder
                {
                    English = "The amount of zeal to gain per devotion level (Zeal Gain * Level)",
                    Chinese = ""
                }.ToString()));

            var cfgVersion = Config.Bind("zzz_Internal", "ConfigVersion", 1,
                new ConfigDescriptionBuilder
                {
                    English = "DO NOT EDIT.",
                    Chinese = "请勿编辑。"
                }.ToString());

            DoConfigUpgrade(cfgVersion);
        }

        private void DoConfigUpgrade(ConfigEntry<int> cfgVersion)
        {
            var value = cfgVersion.Value;
            /* TESTING
            if (value == 100)
            {
                value = 101;
                Plugin.Logger.LogInfo("Updating Monolith Devotion Thresholds from default 3 -> 3");
                if (monolithDevotionThresholdIncreasePerLevel!.Value == 3) monolithDevotionThresholdIncreasePerLevel.Value = 3;
                if (monolithDevotionFirstThreshold!.Value == 3) monolithDevotionFirstThreshold.Value = 3;
            }*/

            cfgVersion.Value = value;
        }

        private void ReconfigureBalance(AllGameData allGameData)
        {
            var balanceData = allGameData.GetBalanceData();

            var cardTicketValues     =  GetRarityTicket(cardRarityTicketCommon!,        cardRarityTicketUncommon!,      cardRarityTicketRare!,      cardRarityTicketChampion!);
            var enhancerTicketValues =  GetRarityTicket(enhancerRarityTicketCommon!,    enhancerRarityTicketUncommon!,  enhancerRarityTicketRare!,  enhancerRarityTicketChampion!);
            var relicTicketValues    =  GetRarityTicket(relicRarityTicketCommon!,       relicRarityTicketUncommon!,     relicRarityTicketRare!,     relicRarityTicketChampion!);
            var skipRewardValues     =  GetGoldForSkippingRewards();

            SafeSetField<BalanceData>(balanceData, "cardRarityTicketValues",                    cardTicketValues);
            SafeSetField<BalanceData>(balanceData, "enhancerRarityTicketValues",                enhancerTicketValues);
            SafeSetField<BalanceData>(balanceData, "relicRarityTicketValues",                   relicTicketValues);
            SafeSetField<BalanceData>(balanceData, "goldForSkippingRewards",                    skipRewardValues);
            SafeSetField<BalanceData>(balanceData, "startingGold",                              startingGold!.Value);
            SafeSetField<BalanceData>(balanceData, "maxHandSize",                               maxHandSize!.Value);
            SafeSetField<BalanceData>(balanceData, "startOfTurnEnergy",                         startOfTurnEnergy!.Value);
            SafeSetField<BalanceData>(balanceData, "startOfDeploymentPhaseEnergy",              startOfDeploymentPhaseEnergy!.Value);
            SafeSetField<BalanceData>(balanceData, "maxEnergy",                                 maxEnergy!.Value);
            SafeSetField<BalanceData>(balanceData, "initialDragonsHoardCap",                    initialDragonsHoardCap!.Value);
            SafeSetField<BalanceData>(balanceData, "maxDragonsHoard",                           maxDragonsHoard!.Value);
            SafeSetField<BalanceData>(balanceData, "startOfTurnCards",                          startOfTurnCards!.Value);
            SafeSetField<BalanceData>(balanceData, "unitUpgradeSlots",                          unitUpgradeSlots!.Value);
            SafeSetField<BalanceData>(balanceData, "unitMaxUpgradeSlots",                       unitMaxUpgradeSlots!.Value);
            SafeSetField<BalanceData>(balanceData, "spellUpgradeSlots",                         spellUpgradeSlots!.Value);
            SafeSetField<BalanceData>(balanceData, "spellMaxUpgradeSlots",                      spellMaxUpgradeSlots!.Value);
            SafeSetField<BalanceData>(balanceData, "equipmentUpgradeSlots",                     equipmentUpgradeSlots!.Value);
            SafeSetField<BalanceData>(balanceData, "equipmentMaxUpgradeSlots",                  equipmentMaxUpgradeSlots!.Value);
            SafeSetField<BalanceData>(balanceData, "numSpawnPointsPerFloor",                    numSpawnPointsPerFloor!.Value);
            SafeSetField<BalanceData>(balanceData, "characterCapacityPerFloor",                 characterCapacityPerFloor!.Value);
            SafeSetField<BalanceData>(balanceData, "maxMutatorCount",                           maxMutatorCount!.Value);
            SafeSetField<BalanceData>(balanceData, "championUpgradesShown",                     championUpgradesShown!.Value);
            SafeSetField<BalanceData>(balanceData, "mainClanXpFactor",                          mainClanXpFactor!.Value);
            SafeSetField<BalanceData>(balanceData, "subClanXpFactor",                           subClanXpFactor!.Value);
            SafeSetField<BalanceData>(balanceData, "alternateChampionUnlockLevel",              alternateChampionUnlockLevel!.Value);
            SafeSetField<BalanceData>(balanceData, "chanceOfOptionalOutpostDialogue",           chanceOfOptionalOutpostDialogue!.Value);
            SafeSetField<BalanceData>(balanceData, "fastDialogueMultiplier",                    fastDialogueMultiplier!.Value);
            SafeSetField<BalanceData>(balanceData, "monolithDevotionFirstThreshold",            monolithDevotionFirstThreshold!.Value);
            SafeSetField<BalanceData>(balanceData, "monolithDevotionThresholdIncreasePerLevel", monolithDevotionThresholdIncreasePerLevel!.Value);
            SafeSetField<BalanceData>(balanceData, "monolithDevotionPassiveStacksPerLevel",     monolithDevotionPassiveStacksPerLevel!.Value);

            DraftCost[]? draftCosts = SafeGetField<BalanceData>(balanceData, "draftCosts") as DraftCost[];
            if (draftCosts != null)
            {
                SafeSetField<DraftCost>(draftCosts[0], "costRange", new Vector2Int(draftCostCommonCardMin!.Value, draftCostCommonCardMax!.Value));
                SafeSetField<DraftCost>(draftCosts[1], "costRange", new Vector2Int(draftCostUncommonCardMin!.Value, draftCostUncommonCardMax!.Value));
                SafeSetField<DraftCost>(draftCosts[2], "costRange", new Vector2Int(draftCostRareCardMin!.Value, draftCostRareCardMax!.Value));
                SafeSetField<DraftCost>(draftCosts[3], "costRange", new Vector2Int(draftCostCommonRelicMin!.Value, draftCostCommonRelicMax!.Value));
                SafeSetField<DraftCost>(draftCosts[4], "costRange", new Vector2Int(draftCostUncommonRelicMin!.Value, draftCostUncommonRelicMax!.Value));
                SafeSetField<DraftCost>(draftCosts[5], "costRange", new Vector2Int(draftCostRareRelicMin!.Value, draftCostRareRelicMax!.Value));
                SafeSetField<DraftCost>(draftCosts[6], "costRange", new Vector2Int(draftCostCommonEnhancerMin!.Value, draftCostCommonEnhancerMax!.Value));
                SafeSetField<DraftCost>(draftCosts[7], "costRange", new Vector2Int(draftCostUncommonEnhancerMin!.Value, draftCostUncommonEnhancerMax!.Value));
                SafeSetField<DraftCost>(draftCosts[8], "costRange", new Vector2Int(draftCostRareEnhancerMin!.Value, draftCostRareEnhancerMax!.Value));
                SafeSetField<DraftCost>(draftCosts[9], "costRange", new Vector2Int(draftCostChampionRelicMin!.Value, draftCostChampionRelicMax!.Value));
            }

            BalanceData.RegionRunSoulOptionsData regionRunSoulOptionsData = new()
            {
                unlocksForRunStartSelectButton2 = unlocksForRunStartSelectButton2!.Value,
                unlocksForRunStartSelectButton3 = unlocksForRunStartSelectButton3!.Value,
                draftRerollCount = draftRerollCount!.Value,
                draftRerollUnlocksForBonus1 = draftRerollUnlocksForBonus1!.Value,
                draftRerollUnlocksForBonus2 = draftRerollUnlocksForBonus2!.Value,
                draftRerollUnlocksForBonus3 = draftRerollUnlocksForBonus3!.Value
            };
            SafeSetField<BalanceData>(balanceData, "regionRunSoulOptions", regionRunSoulOptionsData);

            IReadOnlyDictionary<string, ConfigEntry<int>?> storyConfig = new Dictionary<string, ConfigEntry<int>?> {
                ["CultOfTheLambEvent"] = cultOfTheLambEvent,
                ["PenanceFields"] = penanceFields,
                ["PathOfTheAngel"] = pathOfTheAngel,
                ["BoneDogTitan"] = boneDogTitan,
                ["MoreOrLessArtifacts"] = moreOrLessArtifacts,
                ["PyreHeartUpgrade"] = pyreHeartUpgrade,
                ["TrainRoomInstall"] = trainRoomInstall,
                ["ClippedWings"] = clippedWings,
                ["DanteReturns"] = danteReturns,
                ["ClassPotionsTitan"] = classPotionsTitan,
                ["LazarusLeagueLab"] = lazarusLeagueLab,
                ["CorruptedAngels"] = corruptedAngels,
                ["ClassTomes"] = classTomes,
                ["InscryptionEvent"] = inscryptionEvent,
                ["ClassSpikes"] = classSpikes,
                ["TitanDominion"] = titanDominion,
                ["TitanSavagery"] = titanSavagery,
                ["TitanEntropy"] = titanEntropy,
                ["InkboundEvent"] = inkboundEvent,
                ["NonclassCards"] = nonclassCards,
                ["Copier"] = copier,
                ["GarfieldBoxes"] = garfieldBoxes,
                ["BalatroEvent"] = balatroEvent,
                ["PurifyingFlame"] = purifyingFlame,
                ["TheOldOrder"] = theOldOrder,
                ["MothersRemnant1"] = mothersRemnant,
                ["PurgeChampion"] = purgeChampion,
            };

            foreach (var story_option in storyConfig)
            {
                var storyEvent = allGameData.FindStoryEventDataByName(story_option.Key);
                if (storyEvent == null)
                    continue;
                SafeSetField<StoryEventData>(storyEvent, "priorityTicketCount", story_option.Value!.Value);
            }

            // Change Options for Clan Banner Drafts For the Map Nodes
            // This chunk of code required due to custom clans.
            var clanBannerContainer = allGameData.FindMapNodeData("79d643b3-08e5-4114-8d04-feb8723bd49f") as RandomMapDataContainer;
            if (clanBannerContainer != null)
            {
                var list = SafeGetField<RandomMapDataContainer>(clanBannerContainer, "mapNodeDataList") as ReorderableArray<MapNodeData>;
                if (list != null)
                {
                    foreach (var mapNodeData in list)
                    {
                        var clanBanner = mapNodeData as RewardNodeData;
                        if (clanBanner == null || !clanBanner.GetIsBannerNode())
                            continue;
                        // Do not use GetRewards as its not the same data as of the Echoes update.
                        var rewards = SafeGetField<RewardNodeData>(clanBanner, "rewards") as List<RewardData>;
                        if (rewards == null)
                            continue;
                        foreach (var reward in rewards)
                        {
                            if (reward is not DraftRewardData draftRewardData)
                            {
                                continue;
                            }
                            SafeSetField<DraftRewardData>(draftRewardData, "ignoreRelicRarityOverride", !shatteredHaloAffectsBanners!.Value);
                            SafeSetField<DraftRewardData>(draftRewardData, "draftOptionsCount", numberOfBannerDraftCards!.Value);
                        }
                    }
                }
            }

            // Change Options for Arkion Reward.
            var clanRewardBoss = allGameData.FindRewardDataByName("CardDraftLevelUpUnitMainOrAllied") as DraftRewardData;
            SafeSetField<DraftRewardData>(clanRewardBoss, "ignoreRelicRarityOverride", !shatteredHaloAffectsBanners!.Value);

            // Miscellaneous
            var cardDraftMain = allGameData.FindRewardDataByName("CardDraftMainClassReward") as DraftRewardData;
            SafeSetField<DraftRewardData>(cardDraftMain, "useRunRarityFloors", !eliminateRunRarityFloor!.Value);
            var cardDraftSub = allGameData.FindRewardDataByName("CardDraftSubClassReward") as DraftRewardData;
            SafeSetField<DraftRewardData>(cardDraftSub, "useRunRarityFloors", !eliminateRunRarityFloor!.Value);

            var equipmentMerchant = allGameData.FindMapNodeData(/*EquipmentMerchant*/"e2c67b52-4d52-48b5-b20a-c6f4c12e44fa") as MerchantData;
            var equipmentReward = equipmentMerchant?.GetReward(0).RewardData as CardPoolRewardData;
            var roomReward = equipmentMerchant?.GetReward(1).RewardData as CardPoolRewardData;
            if (eliminateRarityFloorArmsShop!.Value)
            {
                SafeSetField<CardPoolRewardData>(equipmentReward, "rarityFilter", GrantableRarity.Common | GrantableRarity.Uncommon | GrantableRarity.Rare);
                SafeSetField<CardPoolRewardData>(roomReward, "rarityFilter", GrantableRarity.Common | GrantableRarity.Uncommon | GrantableRarity.Rare);
            }
            
            // Merchant options
            // Rerolls
            var reroll1 = allGameData.FindRewardDataByName("RerollSpellMerchantRewardData");
            var reroll2 = allGameData.FindRewardDataByName("RerollUnitMerchantRewardData");
            var reroll3 = allGameData.FindRewardDataByName("RerollMerchantRewardDataArtifactOnly");
            var reroll4 = allGameData.FindRewardDataByName("RerollEquipmentMerchantRewardData");
            SafeSetField<RewardData>(reroll1, "costs", GetIntArray(merchantRerollBaseCosts!));
            SafeSetField<RewardData>(reroll2, "costs", GetIntArray(merchantRerollBaseCosts!));
            SafeSetField<RewardData>(reroll3, "costs", GetIntArray(merchantRerollBaseCosts!));
            SafeSetField<RewardData>(reroll4, "costs", GetIntArray(merchantRerollBaseCosts!));

            // Equipment Merge
            var merge1 = allGameData.FindRewardDataByName("EquipmentMergeRewardMerchant");
            var merge2 = allGameData.FindRewardDataByName("SoulSavior_EquipmentMergeRewardMerchant_Upgraded");
            SafeSetField<RewardData>(merge1, "costs", GetIntArray(merchantEquipmentMergeBaseCosts!));
            SafeSetField<RewardData>(merge2, "costs", GetIntArray(merchantEquipmentMergeBaseCosts!));

            // Deployable
            var deployable1 = allGameData.FindRewardDataByName("FrontlineRewardData");
            var deployable2 = allGameData.FindRewardDataByName("SoulSavior_FrontlineRewardData_Upgraded");
            SafeSetField<RewardData>(deployable1, "costs", GetIntArray(merchantEquipmentDeployableBaseCosts!));
            SafeSetField<RewardData>(deployable2, "costs", GetIntArray(merchantEquipmentDeployableBaseCosts!));
            
            // Duplicator
            var duplicator1 = allGameData.FindRewardDataByName("DuplicatorGenericMerchant");
            var duplicator2 = allGameData.FindRewardDataByName("PyreHeartAddDuplicateReward");
            SafeSetField<RewardData>(duplicator1, "costs", GetIntArray(merchantMutatorDuplicatorBaseCosts!));
            SafeSetField<RewardData>(duplicator2, "costs", GetIntArray(merchantLifemotherDuplicatorBaseCosts!));

            // Purge
            var purgeReward = allGameData.FindRewardDataByName("PurgeRewardMerchant") as PurgeRewardData;
            SafeSetField<RewardData>(purgeReward, "costs", GetIntArray(merchantPurgeCov0BaseCosts!));
            SafeSetField<PurgeRewardData>(purgeReward, "secondaryCosts", GetIntArray(merchantPurgeCov3BaseCosts!));
        }

        /// <summary>
        /// Function to use reflection to set a field on BalanceData without throwing an exception if it fails.
        /// </summary>
        /// <param name="balanceData"></param>
        /// <param name="field"></param>
        /// <param name="obj"></param>
        private void SafeSetField<T>(T? data, string field, object? obj)
        {
            if (data == null)
            {
                Logger.LogError($"Internal Error data is null");
                throw new ArgumentNullException(nameof(data));
            }
            else if (obj == null)
            {
                Logger.LogWarning($"Not setting {typeof(T).Name} field {field} because the value to set is null (value specified may be invalid or field not present)");
                return;
            }
            try
            {
                Logger.LogDebug($"Setting {typeof(T).Name} field {field} to {obj}");
                AccessTools.Field(data.GetType(), field).SetValue(data, obj);
            }
            catch (Exception ex)
            {
                Logger.LogError($"Could not set {typeof(T).Name} field {field} because of an exception {ex.Message}");
            }
        }

        /// Function to use reflection to set a field on BalanceData without throwing an exception if it fails.
        /// </summary>
        /// <param name="balanceData"></param>
        /// <param name="field"></param>
        /// <param name="obj"></param>
        private object? SafeGetField<T>(T? data, string field)
        {
            if (data == null)
            {
                Logger.LogError($"Internal Error data is null");
                throw new ArgumentNullException(nameof(data));
            }
            try
            {
                Logger.LogDebug($"Getting {typeof(T).Name} field {field}");
                return AccessTools.Field(data.GetType(), field).GetValue(data);
            }
            catch (Exception ex)
            {
                Logger.LogError($"Could not get {typeof(T).Name} field {field} because of an exception {ex.Message}");
            }
            return null;
        }

        private List<RarityTicket>? GetRarityTicket(ConfigEntry<int> common, ConfigEntry<int> uncommon, ConfigEntry<int> rare, ConfigEntry<int> champion)
        {
            return [
                new RarityTicket {rarityType = CollectableRarity.Common,    ticketValue = common.Value},
                new RarityTicket {rarityType = CollectableRarity.Uncommon,  ticketValue = uncommon.Value},
                new RarityTicket {rarityType = CollectableRarity.Rare,      ticketValue = rare.Value},
                new RarityTicket {rarityType = CollectableRarity.Champion,  ticketValue = champion.Value},
            ];
        }

        private GoldForSkippingRewardsData? GetGoldForSkippingRewards()
        {
            return new GoldForSkippingRewardsData
            {
                cardDraft            = goldSkipCardDraft!.Value,
                blessingDraft        = goldSkipRelicDraft!.Value,
                championUpgradeDraft = goldSkipChampionUpgrade!.Value,
                individualBlessing   = goldSkipIndividualRelic!.Value,
                individualCard       = goldSkipIndividualCard!.Value,
                purge                = goldSkipPurge!.Value,
                levelUpUnit          = goldSkipLevelUpUnit!.Value
            };
        }

        private int[] GetIntArray(ConfigEntry<string> config)
        {
             
            var values = config.Value.Split(',');
            int[] array = new int[values.Length];

            for (int i = 0; i < values.Length; i++)
            {
                string value = values[i].Trim();
                if (!int.TryParse(value, out var parsed))
                {
                    string context = $"{config.Definition.Section}/{config.Definition.Key}";
                    string fallback = (config.DefaultValue as string)!;
                    Logger.LogError($"Failed to parse option {context}. Invalid integer {value} found in input. Using fallback {fallback}");
                    return [.. fallback.Split(',').Select(int.Parse)];
                }
                array[i] = parsed;
            }

            return array;
        }
    }

    // Patch to increase Run History limit
    [HarmonyPatch(typeof(SteamPlatformServices), nameof(SteamPlatformServices.CreateEmptyRunHistory))]
    class PatchRunHistory1
    {
        public static int RunHistoryMaxEntries;
        public static void Postfix(ref IRunHistoryData __result)
        {
            __result = new RunHistoryDataJson(RunHistoryMaxEntries);
        }
    }

    // This patch is here just in case. SteamPlatformServices patch should be good enough but if for some reason not on Steam then catch that too.
    [HarmonyPatch(typeof(StandalonePlatformServices), nameof(StandalonePlatformServices.CreateEmptyRunHistory))]
    class PatchRunHistory2
    {
        public static void Postfix(ref IRunHistoryData __result)
        {
            __result = new RunHistoryDataJson(PatchRunHistory1.RunHistoryMaxEntries);
        }
    }

    /// <summary>
    /// Card Mastery Patch
    /// </summary>
    [HarmonyPatch(typeof(RunTypeUtil), nameof(RunTypeUtil.AllowCardMastery))]
    class PatchCardMastery
    {
        public static bool OverrideCardMasteryRuns = false;
        public static bool Prefix(ref bool __result)
        {
            if (OverrideCardMasteryRuns)
            {
                __result = true;
                return false;
            }
            return true;
        }
    }

    /// <summary>
    /// Endless Mode Patch
    /// </summary>
    [HarmonyPatch(typeof(RunTypeUtil), nameof(RunTypeUtil.AllowEndless))]
    class PatchEndlessMode
    {
        public static bool OverrideEndlessRuns = false;
        public static bool Prefix(ref bool __result, RunType runType)
        {
            if (OverrideEndlessRuns)
            {
                __result = runType == RunType.Class || runType == RunType.Custom || runType == RunType.MalickaChallenge;
                return false;
            }
            return true;
        }
    }

    [HarmonyPatch(typeof(DeckScreen), "InitSortDropdown")]
    class PatchDeckScreen
    {
        public static ConfigSortOption OverrideSortMode = ConfigSortOption.DoNotOverrideDeckSort;
        private readonly static Dictionary<ConfigSortOption, DeckScreen.SortOrder> SortOrderDictionary = new()
        {
            [ConfigSortOption.Default] = DeckScreen.SortOrder.Default,
            [ConfigSortOption.Name] = DeckScreen.SortOrder.Name,
            [ConfigSortOption.CardType] = DeckScreen.SortOrder.CardType,
            [ConfigSortOption.Ember] = DeckScreen.SortOrder.EmberCost,
            [ConfigSortOption.Upgrades] = DeckScreen.SortOrder.Upgrades,
            [ConfigSortOption.Rarity] = DeckScreen.SortOrder.Rarity
        };

        public static void Prefix(ref DeckScreen.SortOrder ___sortOrder)
        {
            if (OverrideSortMode == ConfigSortOption.DoNotOverrideDeckSort)
                return;

            ___sortOrder = SortOrderDictionary[OverrideSortMode];
        }
    }

    [HarmonyPatch(typeof(DeckScreen), "ChangeSort")]
    class PatchDeckScreenPersistSort
    {
        public static bool SortOptionShouldPersist = false;
        public static ConfigEntry<ConfigSortOption>? config;
        private readonly static Dictionary<DeckScreen.SortOrder, ConfigSortOption> SortOrderDictionary = new()
        {
            [DeckScreen.SortOrder.Default] = ConfigSortOption.Default,
            [DeckScreen.SortOrder.Name] = ConfigSortOption.Name,
            [DeckScreen.SortOrder.CardType] = ConfigSortOption.CardType,
            [DeckScreen.SortOrder.EmberCost] = ConfigSortOption.Ember,
            [DeckScreen.SortOrder.Upgrades] = ConfigSortOption.Upgrades,
            [DeckScreen.SortOrder.Rarity] = ConfigSortOption.Rarity
        };
        public static void Postfix(DeckScreen.SortOrder ___sortOrder)
        {
            if (SortOptionShouldPersist)
            {
                PatchDeckScreen.OverrideSortMode = config!.Value = SortOrderDictionary[___sortOrder];
            }
        }
    }

    [HarmonyPatch(typeof(DeckScreen), "SortCards")]
    class DeckScreenHandleDeployableSort
    {
        public static bool DefaultIsDeployableSort = false;
        public static void Postfix(ref List<DeckScreen.CardInfo> ___cardInfos, RelicManager ___relicManager, SortOrder ___sortOrder)
        {
            if (!DefaultIsDeployableSort)
                return;
            if (___relicManager != null && ___relicManager.GetRelicEffect<ISortDeckRelicEffect>() != null)
                return;
            if (___sortOrder != SortOrder.Default)
                return;

            IOrderedEnumerable<CardInfo> source = ___cardInfos.OrderBy(c =>
                c.purged ? -1 :
                c.cardState.IsChampionCard() ? 0 :
                IsBannerCard(c.cardState) ? 1 :
                IsDeployableCard(c.cardState) ? 2 : 3
            );
            source = source.ThenBy((CardInfo c) => c.cardState.IsCurrentlyDisabled())
             .ThenBy(c => c.cardState.IsChampionCard() ? c.cardState.GetTitle() : null)
             .ThenByDescending(c => IsBannerCard(c.cardState) ? c.cardState.GetTotalAttackDamage() : -1)
             .ThenByDescending(c => IsDeployableCard(c.cardState) ? c.cardState.GetTotalAttackDamage() : -1);

            ___cardInfos = source.ToList();
        }

        public static bool IsBannerCard(CardState card)
        {
            CharacterData? spawnCharacterData = card.GetSpawnCharacterData();
            if (spawnCharacterData != null)
            {
                foreach (SubtypeData subtype in spawnCharacterData.GetSubtypes())
                {
                    if (subtype.Key == "SubtypesData_BannerUnit")
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        public static bool IsDeployableCard(CardState card)
        {
            foreach (CardUpgradeState cardUpgrade in card.GetCardStateModifiers().GetCardUpgrades())
            {
                foreach (CardTraitData traitDataUpgrade in cardUpgrade.GetTraitDataUpgrades())
                {
                    if (traitDataUpgrade.GetDrawInDeploymentPhase())
                    {
                        return true;
                    }
                }
            }
            foreach (CardTraitState traitState in card.GetTraitStates())
            {
                if (traitState.DrawOnDeploymentPhase)
                {
                    return true;
                }
            }
            return false;
        }
    }

    [HarmonyPatch(typeof(TooltipGenerator), "GetRelicTooltips")]
    public static class EnableRelicTooltipsPatch
    {
        public static bool Enable = false;
        public static void Prefix(ref TooltipGenerator.OptionalFlags flags)
        {
            if (!Enable) return;
            flags |= TooltipGenerator.OptionalFlags.ForceLore;
        }
    }

    
    [HarmonyPatch(typeof(CharacterTooltipHelper), "GetTooltipContentsImpl")]
    public static class EnableCharacterTooltipsPatch
    {
        public static bool Enable = false;
        public static IEnumerable<(TooltipContent content, bool allowDuplicates)> Postfix(IEnumerable<(TooltipContent content, bool allowDuplicates)> __result, CharacterState characterState)
        {
            foreach (var item in __result)
            {
                yield return item;
            }
            if (!Enable) yield break;
            var key = characterState.GetCharacterLoreTooltipKeys().FirstOrDefault();
            if (!key.IsNullOrEmpty())
            {
                yield return (new TooltipContent(null, key.Localize(), TooltipDesigner.TooltipDesignType.LoreHerzal, key), false);
            }
        }
    }

    [HarmonyPatch(typeof(TooltipGenerator), nameof(TooltipGenerator.GetCharacterPreviewTooltips))]
    public static class EnableCharacterTooltipsPatch2
    {
        public static void Postfix(List<TooltipContent> __result, CharacterData characterData)
        {
            if (!EnableCharacterTooltipsPatch.Enable) return;
            var key = characterData.GetCharacterLoreTooltipKeys().FirstOrDefault();
            if (!key.IsNullOrEmpty())
            {
                __result.Add(new TooltipContent(null, key.Localize(), TooltipDesigner.TooltipDesignType.LoreHerzal, key));
            }
        }
    }

    /*
    [HarmonyPatch(typeof(CardTooltipContainer), "AddTooltipsForCardState")]
    public static class EnableCardTooltipsPatch
    {
        public static bool Enable = false;
        public static void Prefix(CardTooltipContainer __instance)
        {
            if (!Enable) return;
            __instance.includeLoreTooltips = CardTooltipContainer.LoreTooltipSetting.Always;
        }
    }*/

    [HarmonyPatch(typeof(CardTooltipContainer), "AddTooltipsForCardState")]
    public static class EnableCardTooltipsPatch
    {
        public static bool Enable = false;
        public static void Postfix(CardTooltipContainer __instance, CardState cardState)
        {
            if (!Enable) return;
            var key = cardState.GetCardLoreTooltipKeys().FirstOrDefault();
            if (!key.IsNullOrEmpty())
            {
                TooltipContent tooltipContent = new(null, key.Localize(), TooltipDesigner.TooltipDesignType.LoreHerzal, key);
                __instance.ShowTooltip(tooltipContent);
            }
            CharacterData? spawnCharacterData = cardState.GetSpawnCharacterData();
            if (spawnCharacterData == null)
            {
                return;
            }
            key = spawnCharacterData.GetCharacterLoreTooltipKeys().FirstOrDefault();
            if (!key.IsNullOrEmpty())
            {
                TooltipContent tooltipContent2 = new(null, key.Localize(), TooltipDesigner.TooltipDesignType.LoreHerzal, key);
                __instance.ShowTooltip(tooltipContent2);
            }
        }
    }

    [HarmonyPatch(typeof(TrainStatsUI), "Start")]
    class BogwurmInfo_TrainStatsUIInitializePatch
    {
        public static List<GameObject> CapStats = [];
        public static bool Enable = false;

        public static void Postfix(TrainStatsUI __instance, GameObject ___contentRoot)
        {
            if (!Enable) return;
            char[] vals = ['T', 'M', 'B'];
            int[] offsets = [5, 8, 6];
            var capStat = ___contentRoot.transform.Find("Capacity per floor stat").gameObject;
            for (int i = 0; i < 3; i++)
            {
                var floorStat = GameObject.Instantiate(capStat);
                floorStat.transform.parent = ___contentRoot.transform;
                floorStat.name = $"Capacity per floor {3 - i} stat";
                var label = GameObject.Instantiate(capStat.transform.Find("Capacity per floor label").gameObject, floorStat.transform.Find("Icon"), false);
                label.transform.SetLocalPosition(offsets[i], 0, 0);
                var textLabel = label.GetComponent<TextMeshProUGUI>();
                textLabel.SetText(vals[i].ToString());
                textLabel.fontSize = 22;
                textLabel.fontSizeMin = 22;
                textLabel.fontSizeMax = 22;
                textLabel.color = Color.cyan;

                CapStats.Add(floorStat);
            }
        }
    }

    [HarmonyPatch(typeof(TrainStatsUI), nameof(TrainStatsUI.SetCapacityPerFloor))]
    class BogwurmInfo_TrainStatsUI_SetCapacity_Patch
    {
        static Color defaultTextColor = Color.white;
        static Color increasedTextColor = Color.green;
        static Color decreasedTextColor = new Color32(0xFF, 0x4D, 0x4D, 0xFF);
        static SaveManager? saveManager;

        public static void Prefix(TrainStatsUI __instance, int baseValue, int modifiedValue)
        {
            if (BogwurmInfo_TrainStatsUIInitializePatch.CapStats.IsNullOrEmpty())
                return;

            if (saveManager == null)
            {
                saveManager = AllGameManagers.Instance!.GetSaveManager();
            }
            SetLabel(GetLabel(0), 0, saveManager.GetRelicPersistentState().GetAdditionalCapacity(2));
            SetLabel(GetLabel(1), 0, saveManager.GetRelicPersistentState().GetAdditionalCapacity(1));
            SetLabel(GetLabel(2), 0, saveManager.GetRelicPersistentState().GetAdditionalCapacity(0));
        }

        public static TMP_Text? GetLabel(int i)
        {
            return BogwurmInfo_TrainStatsUIInitializePatch.CapStats[i]?.transform.Find("Capacity per floor label")?.GetComponent<TextMeshProUGUI>();
        }

        private static void SetLabel(TMP_Text? label, int baseValue, int modifiedValue)
        {
            if (label == null) return;
#pragma warning disable Harmony003 // Harmony non-ref patch parameters modified
            label.SetTextSafe(modifiedValue.ToString("+0;-0;0", LocalizationManager.CurrentCulture));
#pragma warning restore Harmony003 // Harmony non-ref patch parameters modified
            Color color = defaultTextColor;
            if (modifiedValue > baseValue)
            {
                color = increasedTextColor;
            }
            else if (modifiedValue < baseValue)
            {
                color = decreasedTextColor;
            }
            label.color = color;
        }
    }

    [HarmonyPatch(typeof(TrainStatsUI), "ToggleVisibility")]
    class BogwurmInfo_TrainStatsUI_ToggleVisibility_Patch
    {
        public static void Prefix(GameObject ___capacityPerFloorLabel, bool show)
        {
            if (!show || BogwurmInfo_TrainStatsUIInitializePatch.CapStats.IsNullOrEmpty()) return;
            var characterId = AllGameManagers.Instance!.GetSaveManager().GetActiveSavePyreCharacterData()?.GetID();
            if (characterId == "c2636669-3937-40a2-8cdc-278e4ff76d87")
            {
                //___capacityPerFloorLabel?.transform.parent.gameObject.SetActive(false);
                BogwurmInfo_TrainStatsUIInitializePatch.CapStats[0].SetActive(true);
                BogwurmInfo_TrainStatsUIInitializePatch.CapStats[1].SetActive(true);
                BogwurmInfo_TrainStatsUIInitializePatch.CapStats[2].SetActive(true);
            }
            else
            {
                //___capacityPerFloorLabel?.transform.parent.gameObject.SetActive(true);
                BogwurmInfo_TrainStatsUIInitializePatch.CapStats[0].SetActive(false);
                BogwurmInfo_TrainStatsUIInitializePatch.CapStats[1].SetActive(false);
                BogwurmInfo_TrainStatsUIInitializePatch.CapStats[2].SetActive(false);
            }
        }
    }

    [HarmonyPatch(typeof(CharacterState), nameof(CharacterState.FireTriggers))]
    public static class SlayIndicator_CharacterState_FireTriggers_Patch
    {
        // Map of CheatID (which is unique) => SlayCount 
        public static IDictionary<int, int> MonsterSlayCount = new Dictionary<int, int>();
        public static IDictionary<int, int> HeroSlayCount = new Dictionary<int, int>();
        public static bool Enable = false;

        public static void Prefix(CharacterState __instance, CharacterTriggerData.Trigger trigger, bool canFireTriggers, int triggerCount, bool fromRunningTriggerQueue, SaveManager ___saveManager, CombatManager ___combatManager)
        {
            if (!Enable)
                return;

            if (___combatManager.CombatPreviewState != CharacterState.CombatPreviewState.Calculating)
                return;

            if (trigger != CharacterTriggerData.Trigger.OnKill || canFireTriggers == false || triggerCount == 0 || (___combatManager.IsRunningTriggerQueue && !fromRunningTriggerQueue))
                return;

            var dict = (__instance.GetTeamType() == Team.Type.Monsters) ? MonsterSlayCount : HeroSlayCount;
            int old = dict.GetValueOrDefault(__instance.CheatId, 0);
            dict[__instance.CheatId] = dict.GetValueOrDefault(__instance.CheatId, 0) + triggerCount;
            __instance.GetCharacterUI().SetTriggersDirty();
        }

        public static int GetSlayCount(this CharacterState character)
        {
            var dict = (character.GetTeamType() == Team.Type.Monsters) ? MonsterSlayCount : HeroSlayCount;
            return dict.GetValueOrDefault(character.CheatId, 0);
        }
    }

    [HarmonyPatch(typeof(CombatManager), "SetCharacterPreviewState")]
    class CombatManager_SetCharacterPreviewState_Patch
    {
        public static void Prefix(CharacterState.CombatPreviewState previewState)
        {
            if (previewState == CombatPreviewState.Calculating)
            {
                SlayIndicator_CharacterState_FireTriggers_Patch.HeroSlayCount.Clear();
                SlayIndicator_CharacterState_FireTriggers_Patch.MonsterSlayCount.Clear();
            }
        }
    }

    [HarmonyPatch(typeof(DisplayIconUI), nameof(DisplayIconUI.Set))]
    class DisplayIconUI_DIsplaySlayCount_Patch
    {
        static TMP_FontAsset? countFont;
        static Material? countMaterial;

        public static void Postfix(DisplayIconUI __instance, StatusEffectsDisplayData.IconDisplayData data, int index = 0)
        {
            if (!SlayIndicator_CharacterState_FireTriggers_Patch.Enable) return;

            if (countFont == null)
            {
                countFont = Resources.FindObjectsOfTypeAll<TMP_FontAsset>().FirstOrDefault(f => f.creationSettings.sourceFontFileGUID == "0278b1f68e1d6494cbe9cf58d1e99df6");
                countMaterial = Resources.FindObjectsOfTypeAll<Material>().FirstOrDefault(m => m.name.StartsWith(countFont.name) && m.name.Contains("Outline"));
            }

            if (data.colorType != ColorDisplayData.ColorType.Trigger &&
                data.colorType != ColorDisplayData.ColorType.StateModifier)
                return;

            var indicatorText = __instance.transform.Find("Indicator Text");
            TextMeshProUGUI? label = indicatorText?.GetComponent<TextMeshProUGUI>();
            if (indicatorText == null)
            {
                var indicatorGO = new GameObject("Indicator Text")
                {
                    layer = LayerMask.NameToLayer("UI")
                };
                indicatorGO.transform.SetParent(__instance.transform, false);
                indicatorText = indicatorGO.transform;

                indicatorGO.AddComponent<Localize>();
                label = indicatorGO.AddComponent<TextMeshProUGUI>();
                label.font = countFont;
                label.fontSharedMaterial = countMaterial;
                label.alignment = TextAlignmentOptions.BottomRight;
                label.enableAutoSizing = true;
                label.fontSize = 0.45f;
                label.fontSizeMin = 0.45f;
                label.fontSizeMax = 0.45f;
                label.vertexBufferAutoSizeReduction = true;
                label.enableWordWrapping = false;

                label.transform.localPosition = new Vector3(0.025f, -0.14f, 0);
                label.color = Color.white;
                label.faceColor = Color.white;
                label.outlineColor = Color.black;
                label.outlineWidth = 0.425f;

                var rectTransform = indicatorGO.GetComponent<RectTransform>();
                rectTransform.anchorMin = Vector2.zero;
                rectTransform.anchorMax = Vector2.one;
                rectTransform.pivot = new Vector2(0.5f, 0.5f);
                rectTransform.sizeDelta = new Vector2(0.05f, 0.08f);
                rectTransform.anchoredPosition = new Vector2(0.025f, -0.14f);
            }

            var characterState = __instance
                .transform?.parent?.parent?.parent?.parent?.parent?
                .GetComponent<CharacterState>();
            int amount = characterState?.GetSlayCount() ?? 0;

            bool isOnKill = data.iconSprite?.name == "OnKill";
            bool shouldShow = AllGameManagers.Instance!.GetCombatManager()!.CombatPreviewState == CharacterState.CombatPreviewState.On
                               && isOnKill
                               && characterState != null && amount > 0;
            if (label == null) return;
            
            label.gameObject.SetActive(shouldShow);

            if (shouldShow)
            {
                label.SetText(amount.ToString());
            }
        }
    }

    [HarmonyPatch(typeof(DeckScreen), nameof(DeckScreen.Setup))]
    class EquipmentMergeDisableInvalidComboPatch
    {
        public static bool Enable = false;
        public static void Prefix(ref Params setParams)
        {
            if (!Enable)
                return;

            if (setParams.mode != Mode.SpellMergeSelection)
                return;

            setParams.filterFunc = ((CardState cardState) => false);
        }
    }

    [HarmonyPatch(typeof(StatusEffectDualityState), nameof(StatusEffectDualityState.IsStatusEffectedByDuality))]
    class DualismAffectsAllStatusEffectsPatch
    {
        public static bool Enable = false;
        public static void Postfix(ref bool __result, string statusId)
        {
            if (!Enable) return;
            if (__result) return;

            var statusEffectManager = AllGameManagers.Instance.OrNull()?.GetStatusEffectManager();
            if (statusEffectManager == null)
            {
                return;
            }
            StatusEffectData? statusEffectDataById = statusEffectManager.GetStatusEffectDataById(statusId);
            if (statusEffectDataById == null)
            {
                return;
            }
            // Prevent surprises. i.e. Iron Tongue attack going to 60. Shackles of Spite doing 3x damage.
            if (statusEffectDataById.IsHidden())
                return;

            __result = true;
        }
    }

    [HarmonyPatch(typeof(Damage), nameof(Damage.CheckTypeCompatibleWithOnAttackingTrigger))]
    class MT1StrikeTriggerPatch
    {
        public static bool Enable = false;
        public static void Postfix(ref bool __result, Damage.Type damageType)
        {
            if (!Enable) return;
            if (damageType == Damage.Type.Default)
                __result = true;
        }
    }
}

[HarmonyPatch(typeof(CharacterState.StatusEffectStack), nameof(CharacterState.StatusEffectStack.Count), MethodType.Setter)]
public static class StatusEffectStackLimitPatch
{
    public static int MaximumStacks = 9999;

    static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        var matcher = new CodeMatcher(instructions);
        matcher.MatchForward(false, new CodeMatch(OpCodes.Ldc_I4, 9999));
        if (matcher.IsValid)
        {
            matcher.SetAndAdvance(OpCodes.Call, AccessTools.Method(typeof(StatusEffectStackLimitPatch), nameof(GetMaximumStacks)));
        }
        return matcher.InstructionEnumeration();
    }

    private static int GetMaximumStacks()
    {
        return MaximumStacks;
    }
}

[HarmonyPatch(typeof(RoomState), nameof(RoomState.CanAdjustCapacity))]
public static class RoomStateMaximumCapacityPatch
{
    public static int MaximumCapacity = 30;
    static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        var matcher = new CodeMatcher(instructions);

        matcher.MatchForward(false, new CodeMatch(OpCodes.Ldc_I4_S, (sbyte)30));

        matcher.Repeat(m =>
        {
            m.SetAndAdvance(OpCodes.Call, AccessTools.Method(typeof(RoomStateMaximumCapacityPatch), nameof(GetMaxCapacity)));
        });

        return matcher.InstructionEnumeration();
    }

    private static int GetMaxCapacity()
    {
        return MaximumCapacity;
    }
}

[HarmonyPatch]
public static class CharacterMaximumHpLimitPatch
{
    internal static int MaximumHpLimit = 99999;
    static IEnumerable<MethodBase> TargetMethods()
    {
        Type innerType = AccessTools.Inner(typeof(CharacterState), "StateInformation");

        yield return AccessTools.PropertySetter(innerType, "Hp");
        yield return AccessTools.PropertySetter(innerType, "MaxHp");
    }

    static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        var matcher = new CodeMatcher(instructions);

        matcher.MatchForward(false, new CodeMatch(OpCodes.Ldc_I4, 99999));

        matcher.Repeat(m =>
        {
            m.SetAndAdvance(OpCodes.Call, AccessTools.Method(typeof(CharacterMaximumHpLimitPatch), nameof(GetMaximumHpLimit)));
        });

        return matcher.InstructionEnumeration();
    }

    private static int GetMaximumHpLimit()
    {
        return MaximumHpLimit;
    }
}