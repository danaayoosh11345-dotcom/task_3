
namespace task3.Classes
{
    public class Task_3
    {

        public Dictionary<char, int> CalculateRepeatedChar(string input)

        {
            Dictionary<char, int> counts = new Dictionary<char, int>();

            foreach (var letter in input)
            {
                if (counts.ContainsKey(letter))
                { 
                    counts[letter]++;
                 }
            else
            { 
                 counts[letter] = 1;
            }

        }
            return counts;
       

    }


        }
    }
