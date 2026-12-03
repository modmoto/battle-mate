using System;
using battle_mate.Pages.BattleResult;
using NUnit.Framework;

namespace battle_mate.Tests;

public class ProbabilityBugs
{
    private const double Precision = 1e-9;

    private static ProbabilityChain Chain(int dice = 24, int hit = 4, int wound = 4, int armor = 4, int ward = 4) => new()
    {
        StartDice = dice,
        ToHit = hit,
        ToWound = wound,
        ToArmorSave = armor,
        ToWardSave = ward,
    };

    [Test]
    public void RerollFailedWounds_WithPoison_RerollsAllFailedWoundRolls()
    {
        var chain = Chain();
        chain.PoisonChecked = true;
        chain.RerollsWound = new RerollDto { RerollFailsChecked = true };

        Assert.AreEqual(10, chain.ExpectedWounds.SuccessResult, Precision);
        Assert.AreEqual(2, chain.ExpectedWounds.RerollCount, Precision);
    }

    [Test]
    public void Reroll1s_WithBattleFocus_DoesNotRerollExtraHits()
    {
        var chain = Chain();
        chain.BattleFocusChecked = true;
        chain.RerollsHit = new RerollDto { Reroll1SChecked = true };

        Assert.AreEqual(2, chain.ExpectedHits.RerollCount, Precision);
    }

    [Test]
    public void RerollFailedHits_WithBattleFocus_DoesNotSubtractExtraHits()
    {
        var chain = Chain();
        chain.BattleFocusChecked = true;
        chain.RerollsHit = new RerollDto { RerollFailsChecked = true };

        Assert.AreEqual(6, chain.ExpectedHits.RerollCount, Precision);
    }

    [Test]
    public void AutoHit_IgnoresRerolls()
    {
        var chain = Chain(hit: 1);
        chain.RerollsHit = new RerollDto { Reroll1SChecked = true };

        Assert.AreEqual(24, chain.ExpectedHits.SuccessResult, Precision);
    }

    [Test]
    public void NoSave_IgnoresRerolls()
    {
        var chain = Chain(armor: 7, ward: 7);
        chain.RerollsArmorSaves = new RerollDto { RerollFailsChecked = true };

        Assert.AreEqual(6, chain.ExpectedFailedWardSaves, Precision);
    }

    [Test]
    public void RerollFailedWardSaves()
    {
        var chain = Chain();
        chain.RerollsWardSaves = new RerollDto { RerollFailsChecked = true };

        Assert.AreEqual(0.75, chain.ExpectedFailedWardSaves, Precision);
        Assert.AreEqual(0.75, chain.ExpectedWardSaves.RerollCount, Precision);
    }

    [Test]
    public void LethalStrike_CountsNaturalSixesOfWoundRolls()
    {
        var chain = Chain(wound: 2);
        chain.LethalStrikeChecked = true;

        Assert.AreEqual(10, chain.ExpectedWounds.SuccessResult, Precision);
        Assert.AreEqual(2, chain.ExpectedArmorSaves.AdditionalFails, Precision);
        Assert.AreEqual(6, chain.ExpectedArmorSaves.FailedResult, Precision);
    }

    [Test]
    public void LethalStrike_DoesNotTriggerOnAutoWounds()
    {
        var chain = Chain(wound: 1);
        chain.LethalStrikeChecked = true;

        Assert.AreEqual(0, chain.ExpectedArmorSaves.AdditionalFails, Precision);
    }

    [Test]
    public void LethalStrike_DoesNotTriggerOnPoisonWounds()
    {
        var chain = Chain();
        chain.PoisonChecked = true;
        chain.LethalStrikeChecked = true;

        Assert.AreEqual(8d / 6d, chain.ExpectedArmorSaves.AdditionalFails, Precision);
    }

    [Test]
    public void LethalStrike_RerolledSixesAreLethalToo()
    {
        var chain = Chain();
        chain.LethalStrikeChecked = true;
        chain.RerollsWound = new RerollDto { RerollFailsChecked = true };

        Assert.AreEqual(9, chain.ExpectedWounds.SuccessResult, Precision);
        Assert.AreEqual(3, chain.ExpectedArmorSaves.AdditionalFails, Precision);
    }

    [Test]
    public void RerollFailedArmorSaves_DoesNotRerollLethalStrikes()
    {
        var chain = Chain();
        chain.LethalStrikeChecked = true;
        chain.RerollsArmorSaves = new RerollDto { RerollFailsChecked = true };

        Assert.AreEqual(3, chain.ExpectedArmorSaves.SuccessResult, Precision);
        Assert.AreEqual(3, chain.ExpectedArmorSaves.FailedResult, Precision);
    }

    [Test]
    public void Poison5_WhenHittingOn6s_NaturalFivesWoundWithoutHitting()
    {
        var chain = Chain(hit: 6);
        chain.Poison5Checked = true;

        Assert.AreEqual(4, chain.ExpectedHits.SuccessResult, Precision);
        Assert.AreEqual(0, chain.ExpectedWounds.StartResult, Precision);
        Assert.AreEqual(8, chain.ExpectedWounds.Additional, Precision);
        Assert.AreEqual(8, chain.ExpectedWounds.SuccessResult, Precision);
    }

    [Test]
    public void Poison5_WithBattleFocus_WhenHittingOn6s_ExtraHitsWoundNormally()
    {
        var chain = Chain(hit: 6);
        chain.Poison5Checked = true;
        chain.BattleFocusChecked = true;

        Assert.AreEqual(4, chain.ExpectedWounds.StartResult, Precision);
        Assert.AreEqual(10, chain.ExpectedWounds.SuccessResult, Precision);
    }

    [Test]
    public void RerollFailedHits_WithBattleFocus_RerolledSixesGiveExtraHits()
    {
        var chain = Chain();
        chain.BattleFocusChecked = true;
        chain.RerollsHit = new RerollDto { RerollFailsChecked = true };

        Assert.AreEqual(6, chain.ExpectedHits.Additional, Precision);
        Assert.AreEqual(24, chain.ExpectedHits.SuccessResult, Precision);
    }

    [Test]
    public void Reroll1s_WithBattleFocus_RerolledSixesGiveExtraHits()
    {
        var chain = Chain();
        chain.BattleFocusChecked = true;
        chain.RerollsHit = new RerollDto { Reroll1SChecked = true };

        Assert.AreEqual(14 + 24 * 7d / 36d, chain.ExpectedHits.SuccessResult, Precision);
    }

    [Test]
    public void RerollSuccessfulHits_WithBattleFocus_OnlyFinalSixesGiveExtraHits()
    {
        var chain = Chain();
        chain.BattleFocusChecked = true;
        chain.RerollsHit = new RerollDto { RerollSuccessChecked = true };

        Assert.AreEqual(2, chain.ExpectedHits.Additional, Precision);
        Assert.AreEqual(8, chain.ExpectedHits.SuccessResult, Precision);
    }

    [Test]
    public void RerollFailedHits_WithPoison_RerolledSixesArePoisoned()
    {
        var chain = Chain();
        chain.PoisonChecked = true;
        chain.RerollsHit = new RerollDto { RerollFailsChecked = true };

        Assert.AreEqual(6, chain.ExpectedWounds.Additional, Precision);
    }

    [Test]
    public void AutoHit_DoesNotTriggerBattleFocusOrPoison()
    {
        var chain = Chain(hit: 1);
        chain.BattleFocusChecked = true;
        chain.PoisonChecked = true;

        Assert.AreEqual(24, chain.ExpectedHits.SuccessResult, Precision);
        Assert.AreEqual(12, chain.ExpectedWounds.SuccessResult, Precision);
    }

    [Test]
    public void RerollDto_IsChecked_IncludesRerollSuccess()
    {
        Assert.IsTrue(new RerollDto { RerollSuccessChecked = true }.IsChecked);
        Assert.IsFalse(new RerollDto().IsChecked);
    }
}
