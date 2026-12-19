namespace ArcademiaEngine.Core;

public interface IAchievementsProvider
{
    public class Achievement
    {
        public string Name;
        public string Description;
        public string? IconName;

        public Achievement(string name, string description, string iconName)
        {
            Name = name;
            Description = description;
            IconName = iconName;
        }

        public Achievement(string name, string description)
        {
            Name = name;
            Description = description;
            IconName = null;
        }
    }

    public class AchievementDisplayResult
    {
        public Achievement Achievement;
        public DateTime AchievedAt;

        public AchievementDisplayResult(Achievement achievement, DateTime achievedAt)
        {
            Achievement = achievement;
            AchievedAt = achievedAt;
        }
    }

    public class AchievementSaveRecord
    {
        public string AchievementKey { get; set; }
        public DateTime AchievedAt { get; set; }

        public AchievementSaveRecord(string achievementKey, DateTime achievedAt)
        {
            AchievementKey = achievementKey;
            AchievedAt = achievedAt;
        }

        public AchievementDisplayResult GetDisplayResult()
        {
            return new AchievementDisplayResult(Achievements[AchievementKey], AchievedAt);
        }
    }

    public static Dictionary<string, Achievement> Achievements = new()
    {
        {"SCRAMBLE_LARGE_WORD", new ("Decathlon", "In Scramble mode, create a 10 letter word.")},
        {"SCRAMBLE_MANY_WORDS", new ("Almost A Full Sentence.", "In Scramble mode, finish with 10 words made.")},
        {"SCRAMBLE_ALL_LETTERS", new("Now I Know My ABCs", "In Scramble mode, finish having used every letter of the alphabet at least once.")},
        {"SCRAMBLE_PALINDROME", new ("Mirror Spelling", "In Scramble mode, spell a palindrome (a word that is the same as its reverse).")},
        {"NO_JUMP", new("Grounded", "In any mode, spell a word without jumping.")},
        {"SCRAMBLE_ALLITERATION", new("Double Down", "In Scramble mode, have all your words begin with the same letter (minimum 3).")},
        {"SCRAMBLE_THERE", new("Triple T", "In Scramble mode, spell \"there\", \"theyre\" and \"their\".")},
        {"SCRAMBLE_ROSS", new("Ross Geller", "In Scramble mode, spell \"your\" and \"youre\".")},
        {"SCRAMBLE_SPEED", new("Speedy Spelling", "Attain the power of speed.")},
        {"SCRAMBLE_FLIGHT", new("It's a Bird, It's a Plane", "Attain the power of flight.")},
        {"SCRAMBLE_INVINCIBLE", new("If He's Invincible Then Why Can I See Him", "Attain the power of invincibility.")},
        {"BEE_QUICK", new("Bee's Knees", "Complete a Spelling Bee in 30 seconds.")},
        {"BEE_LITERAL", new("Too Literal", "In Spelling Bee, spell \"bee\".")},
        {"WORDLE", new("Unexpected Crossover", "Spell the daily Wordle.")},
        {"VOWEL", new("EI-EI-O", "Spell a word that has more vowels than consonants (minimum 5 letters).")},
        {"SCRAMBLE_BRAINROT", new("Brainrotted", "In Scramble mode, spell both \"six\" and \"seven\".")},
        {"GOLD_SPELLING", new("Feeling Golden", "In Scramble mode, use every special letter in a single word.")},
        {"WATERFALLS_CANNONBALL", new("CANNONBOOK!!!", "In Word Waterfall, jump into water from a very tall height.")},
        {"DROWN_UNDERWATER", new("Drenched Irony", "In Scramble Mode, while in Word Waterfall, spell \"Drown\" while underwater.")},
        {"GHOST_KILLED", new("He Got Leery", "Slay a ghost and claim its letter in Haunted Haiku.")},
        {"ALL_BAUBLES", new("6 Second Makeover", "Decorate the entire Christmas Tree in one go.")},
        {"FORREST_HILLS_ALL_SPECIAL", new("Fable Forest: Special", "In Scramble mode on Fable Forest, use all special letters.")},
        {"WATERFALLS_ALL_SPECIAL", new("Word Waterfall: Special", "In Scramble mode on Word Waterfall, use all special letters.")},
        {"CONSTRUCTION_ALL_SPECIAL", new("Compound Construction: Special", "In Scramble mode on Compound Construction, use all special letters.")},
        {"HALLOWEEN_ALL_SPECIAL", new("Haunted Haiku: Special", "In Scramble mode on Haunted Haiku, use all special letters.")},
        {"FACTORY_ALL_SPECIAL", new("Fiction Factory: Special", "In Scramble mode on Fiction Factory, use all special letters.")},
        {"CHRISTMAS_ALL_SPECIAL", new("Merry Metaphors: Special", "In Scramble mode on Merry Metaphors, use all special letters.")}
    };

    public bool CanProvideAchievementsCollected();

    public void ViewAchievements();

    public List<AchievementDisplayResult> GetAchivements();

    public void UnlockAchievement(string achievementKey);

    public bool HasAchievement(string achievementKey);
}