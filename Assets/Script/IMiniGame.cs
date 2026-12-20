using System;
using System.Collections.Generic;
using System.Text;

namespace Assets.Script
{
    public interface IMiniGame
    {
        void InitMiniGame();
        Boolean IsMiniGameWon();
        Boolean IsMiniGameLost();
    }
}
