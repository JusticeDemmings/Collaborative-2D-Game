using System;
using System.Collections.Generic;
using System.Text;

namespace MohawkGame2D
{
    public class Scoreboard
    {
        float currentScore = 0;
        float pointPerPlatform = 10;
        public void AddScore()
        {
            currentScore += pointPerPlatform;
        }
        public void DrawScoreboard()
        {
            Text.Draw($"Score: {currentScore}", 300, 0);
        }
    }
}
