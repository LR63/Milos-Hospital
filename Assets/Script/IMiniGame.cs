using System;

namespace Assets.Script
{
    public interface IMiniGame
    {
        void InitMiniGame();
        Boolean IsMiniGameWon();
        Boolean IsMiniGameLost();
    }
}
