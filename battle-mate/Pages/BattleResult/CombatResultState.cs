using System;
using System.Collections.Generic;

namespace battle_mate.Pages.BattleResult;

public class CombatResultState
{
    public const int PointsPerFlankOrRear = 2;

    public event EventHandler OnLoadFinished;
    public int PointsLeft =>
        WoundsLeft +
        RanksLeft +
        BannersLeft +
        AdditionalPointsLeftActual +
        PossibleChargeValues[ChargingIndexLeft].Points +
        FlankRearLeft * PointsPerFlankOrRear;

    public int AdditionalPointsLeftActual => HasAdditionalPoints ? AdditionalPointsLeft : 0;
    public int PointsDifferenceLeft => PointsLeft - PointsRight > 0 ? 0 : PointsLeft - PointsRight;

    public int PointsRight =>
        WoundsRight +
        RanksRight +
        BannersRight +
        AdditionalPointsRightActual +
        PossibleChargeValues[ChargingIndexRight].Points +
        FlankRearRight * PointsPerFlankOrRear;

    public int AdditionalPointsRightActual => HasAdditionalPoints ? AdditionalPointsRight : 0;
    public int PointsDifferenceRight => PointsRight - PointsLeft > 0 ? 0 : PointsRight - PointsLeft;

    public int WoundsLeft { get; set; }
    public int WoundsRight { get; set; }
    public int RanksLeft { get; set; }
    public int RanksRight { get; set; }
    public int BannersLeft { get; set; }
    public int BannersRight { get; set; }
    public int AdditionalPointsLeft { get; set; }
    public int AdditionalPointsRight { get; set; }

    private int _flankRearLeft;
    public int FlankRearLeft
    {
        get => _flankRearLeft;
        set => _flankRearLeft = Math.Max(0, value);
    }

    private int _flankRearRight;
    public int FlankRearRight
    {
        get => _flankRearRight;
        set => _flankRearRight = Math.Max(0, value);
    }

    public int DefaultRanks { get; set; }
    public int DefaultBanners { get; set; }
    public bool HasAdditionalPoints { get; set; }
    public int ChargingIndexLeft { get; set; }
    public int ChargingIndexRight { get; set; }
    public bool HasResetRanksAndBanners { get; set; }

    public List<PointStrings> PossibleChargeValues => new()
    {
        new PointStrings(0, "not charging"),
        new PointStrings(1, "Charge +1")
    };

    public List<PointStrings> PossibleAdditionalOptions => new()
    {
        new PointStrings(0, "hide additional points"),
        new PointStrings(1, "hide additional points")
    };

    public List<PointStrings> PossibleHasResetRanksAndBannersOptions => new()
    {
        new PointStrings(0, "reset ranks and banners"),
        new PointStrings(1, "reset ranks and banners")
    };

    public void ResetStats(bool isInitializing = false)
    {
        WoundsLeft = 0;
        WoundsRight = 0;
        if (HasResetRanksAndBanners || isInitializing)
        {
            RanksLeft = DefaultRanks;
            RanksRight = DefaultRanks;
            BannersLeft = DefaultBanners;
            BannersRight = DefaultBanners;
        }

        AdditionalPointsLeft = 0;
        AdditionalPointsRight = 0;
        ChargingIndexLeft = 0;
        ChargingIndexRight = 0;
        FlankRearLeft = 0;
        FlankRearRight = 0;
    }

    public void SetOptions(CombatOptions options)
    {
        HasAdditionalPoints = options.HasAdditionalPoints;
        DefaultBanners = options.DefaultBanners;
        DefaultRanks = options.DefaultRanks;
        HasResetRanksAndBanners = options.HasResetRanksAndBanners;
    }

    public void InitOptions(CombatOptions options)
    {
        SetOptions(options);
        ResetStats(true);
        OnLoadFinished?.Invoke(this, EventArgs.Empty);
    }

    public void AddWoundLeft(int woundsForLeft)
    {
        WoundsLeft += woundsForLeft;
    }

    public void AddWoundRight(int woundsForRight)
    {
        WoundsRight += woundsForRight;
    }
}
