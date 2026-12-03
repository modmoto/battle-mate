using System;
using System.Text.Json.Serialization;

namespace battle_mate.Pages.BattleResult;

public class ProbabilityChain
{
    public bool PoisonChecked { get; set; }
    public bool Poison5Checked { get; set; }
    public bool LethalStrikeChecked { get; set; }
    public bool BattleFocusChecked { get; set; }
    
    public RerollDto RerollsHit  { get; set; }
    public RerollDto RerollsWound { get; set; }
    public RerollDto RerollsArmorSaves  { get; set; }
    public RerollDto RerollsWardSaves  { get; set; }
    
    public int StartDice { get; set; }
    public int ToHit { get; set; }
    public int ToWound { get; set; }
    public int ToArmorSave { get; set; }
    public int ToWardSave { get; set; }
    [JsonIgnore]
    public Probability ExpectedHits
    {
        get
        {
            if (BattleFocusChecked)
            {
                var battleFocusHits = StartDice / 6d;
                return new Probability(StartDice, ToHit, RerollsHit, battleFocusHits);
            }
            
            return new(StartDice, ToHit, RerollsHit);
        }
    }

    [JsonIgnore]
    public Probability ExpectedWounds
    {
        get
        {
            var hits = ExpectedHits;
            if (Poison5Checked || PoisonChecked)
            {
                var poisonFace = Poison5Checked ? 5 : 6;
                var poisonWounds = hits.StartResult * (7 - poisonFace) / 6d;
                var poisonedHits = hits.StartResult * (7 - Math.Max(poisonFace, ToHit)) / 6d;
                return new Probability(hits.SuccessResult - poisonedHits, ToWound, RerollsWound, poisonWounds);
            }

            return hits.Append(ToWound, RerollsWound);
        }
    }

    [JsonIgnore]
    public Probability ExpectedArmorSaves
    {
        get
        {
            var wounds = ExpectedWounds;
            if (LethalStrikeChecked)
            {
                var lethalWounds = wounds.NaturalRollsOf(Math.Max(6, ToWound));
                return new Probability(wounds.SuccessResult - lethalWounds, ToArmorSave, RerollsArmorSaves, 0, lethalWounds);
            }

            return wounds.Append(ToArmorSave, RerollsArmorSaves);
        }
    }

    [JsonIgnore]
    public Probability ExpectedWardSaves => ExpectedArmorSaves.NegativeAppend(ToWardSave, RerollsWardSaves);
    [JsonIgnore]
    public double ExpectedFailedWardSaves => ExpectedWardSaves.FailedResult;
    [JsonIgnore]
    public double CurrentWounds
    {
        get
        {
            if (ToWardSave != default)
            {
                return ExpectedFailedWardSaves;
            }
            if (ToArmorSave != default)
            {
                return ExpectedArmorSaves.FailedResult;
            }
            if (ToWound != default)
            {
                return ExpectedWounds.SuccessResult;
            }
            if (ToHit != default)
            {
                return ExpectedHits.SuccessResult;
            }

            return 0;
        }
    }
}

public class RerollDto
{
    public bool IsChecked => Reroll1SChecked || RerollFailsChecked || Reroll1SChecked;
    public bool RerollSuccessChecked { get; set; }
    public bool RerollFailsChecked { get; set; }
    public bool Reroll1SChecked { get; set; }
}