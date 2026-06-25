using System.Security.Cryptography.X509Certificates;

namespace dndStatRolls
{
    public enum CharacterRollType
    {
        Standard,
        Darwin,
        Roll10Drop4,
        NoBalls,
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            // Actual code lol
            Console.WriteLine(Character.BigTest(50000));  // ~30.18 for some reason...
        }
    }
    internal class Stat
    {
        // Contains a number, point buy equivalent, and a built-in rolling system

        // { Stat : point buy value }, with extrapolated values beyond 8 and 15
        public static Dictionary<int, int> PointBuyValues = new Dictionary<int, int>
        {
            {3, -5},
            {4, -4},
            {5, -3},
            {6, -2},
            {7, -1},
            {8, -0},
            {9, 1},
            {10, 2},
            {11, 3},
            {12, 4},
            {13, 5},
            {14, 7},
            {15, 9},
            {16, 11},
            {17, 13},
            {18, 15},
        };
        // The actual stat
        public int number;

        // The point buy score of the number
        public int PointBuy
        {
            get
            {
                if (!PointBuyValues.TryGetValue(number, out int value))
                {
                    return int.MaxValue;
                }
                return value;
            }
        }
        private Random rnd = new Random();
        // Rolls a new stat, default 4d6 drop lowest
        public Stat(CharacterRollType rollType = CharacterRollType.Standard)
        {
            if (rollType == CharacterRollType.Standard)
            {
                List<int> rolls = [];
                int min = int.MaxValue;

                for (int i = 0; i < 4; i++)
                {
                    rolls.Add(rnd.Next(1, 7));  // Why exclusive upper bound? 🥺
                    if (rolls[i] < min)
                    {
                        min = rolls[i];
                    }
                }
                // Drop lowest
                rolls.Remove(min);
                number = rolls.Sum();
            }
        }
        public override string ToString()
        {
            return "Stat with value " + number + ", a Point Buy Equivalent of " + PointBuy;
        }
    }
    internal class Character
    {
        // Contains 6 stats and a point buy sum for the 6 stats
        public List<Stat> stats = [];
        public int pointBuySum = 0;
        public Character(CharacterRollType rollType = CharacterRollType.Standard)
        {
            // Roll 6 stats. Add the point buy totals up
            for (int i = 0; i < 6; i++)
            {
                stats.Add(new Stat(rollType));
                pointBuySum += stats[i].PointBuy;
            }
        }
        public override string ToString()
        {
            string returnString = "Character with stats [";
            foreach (Stat stat in stats)
            {
                returnString += stat.number + " ";
            }
            returnString += "], a Point Buy Equivalent of " + pointBuySum;
            return returnString;
        }
        // Returns an average of the point buy scores for `trials` characters
        public static double BigTest(int trials = 10, CharacterRollType rollType = CharacterRollType.Standard)
        {
            int sumOfPBE = 0;
            for (int i = 0; i < trials; i++)
            {
                sumOfPBE += new Character(rollType).pointBuySum;
            }
            return sumOfPBE / (float)trials;
        }
    }
}
