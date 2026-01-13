using System;

namespace LoopOOPIntegration
{
    class ScoreAnalyzer
    {
        private int sum = 0;
        private int count = 0;
        private int maxScore = int.MinValue;

        public void Analyze()
        {
            int score = 0;

            while (score != -1)
            {
                Console.Write("กรอกคะแนนนักเรียน (-1 เพื่อหยุด): ");
                score = int.Parse(Console.ReadLine());

                if (score == -1)
                {
                    break;
                }

                AddScore(score);
            }

            if (count > 0)
            {
                Console.WriteLine("ค่าเฉลี่ยคะแนน = " + CalculateAverage());
                Console.WriteLine("คะแนนสูงสุด = " + GetMaxScore());
            }
            else
            {
                Console.WriteLine("ไม่มีข้อมูลคะแนน");
            }
        }

        private void AddScore(int score)
        {
            sum += score;
            count++;

            if (score > maxScore)
            {
                maxScore = score;
            }
        }

        private double CalculateAverage()
        {
            return (double)sum / count;
        }

        private int GetMaxScore()
        {
            return maxScore;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            ScoreAnalyzer analyzer = new ScoreAnalyzer();
            analyzer.Analyze();
        }
    }
}
