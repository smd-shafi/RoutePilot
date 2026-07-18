using System;
using GTA;

namespace NavAi
{
    public class NavigationManager
    {
        private readonly AudioPlayer audio = new AudioPlayer();

        private int lastTurn = -1;

        public bool HasPreviousTurn => lastTurn != -1;

        private bool announced500;
        private bool announced300;
        private bool announced100;
        private bool announcedTurn;
        private bool isContinueStraightAnnounced;

        private float lastDistance = float.MaxValue;

        public void Update(NavigationInfo info, float speed)
        {
            if (info == null)
                return;

            // Ignore turns that we don't announce (5, 6, etc.)
            if (!IsAnnouncedTurn(info.Turn))
                return;

            // If we're leaving a straight instruction, allow the next
            // straight instruction to be announced.
            if (lastTurn == 2 && info.Turn != 2)
            {
                isContinueStraightAnnounced = false;
            }

            if (info.Turn != lastTurn)
            {
                lastTurn = info.Turn;
                ResetDistanceAnnouncements();
            }

            HandleDistance(info, speed);

            lastDistance = info.Distance;
        }

        private void HandleDistance(NavigationInfo info, float speed)
        {
            string prefix = GetTurnName(info.Turn);

            if (prefix == null)
                return;

            // Prevent repeated "Continue straight"
            if (info.Turn == 2 && isContinueStraightAnnounced)
                return;

            bool hasDistanceAudio =
                prefix == "turn_left" ||
                prefix == "turn_right" ||
                prefix == "u_turn";

            float timeToTurn = info.Distance / Math.Max(speed, 0.1f);

            //
            // TURN NOW
            //
            if (!announcedTurn &&
                (info.Distance <= 30f || timeToTurn <= 1.5f))
            {
                announcedTurn = true;
                audio.Play(prefix);

                if (info.Turn == 2)
                    isContinueStraightAnnounced = true;

                return;
            }

            //
            // 100m
            //
            if (!announced100 &&
                lastDistance > 100f &&
                info.Distance <= 100f)
            {
                announced100 = true;

                audio.Play(hasDistanceAudio
                    ? $"{prefix}_100"
                    : prefix);

                if (info.Turn == 2)
                    isContinueStraightAnnounced = true;

                return;
            }

            //
            // 300m
            //
            if (!announced300 &&
                lastDistance > 300f &&
                info.Distance <= 300f)
            {
                announced300 = true;

                audio.Play(hasDistanceAudio
                    ? $"{prefix}_300"
                    : prefix);

                if (info.Turn == 2)
                    isContinueStraightAnnounced = true;

                return;
            }

            //
            // 500m
            //
            if (!announced500 &&
                lastDistance > 500f &&
                info.Distance <= 500f)
            {
                announced500 = true;

                string clip;

                if (prefix == "u_turn")
                    clip = prefix;
                else if (hasDistanceAudio)
                    clip = $"{prefix}_500";
                else
                    clip = prefix;

                audio.Play(clip);

                if (info.Turn == 2)
                    isContinueStraightAnnounced = true;
            }
        }

        private bool IsAnnouncedTurn(int turn)
        {
            switch (turn)
            {
                case 1: // Return
                case 2: // Straight
                case 3: // Left
                case 4: // Right
                case 7: // Exit Highway
                case 8: // U-turn
                    return true;

                default:
                    return false;
            }
        }

        private string GetTurnName(int turn)
        {
            switch (turn)
            {
                case 1: return "return";
                case 2: return "straight";
                case 3: return "turn_left";
                case 4: return "turn_right";
                case 7: return "exit_the_highway";
                case 8: return "u_turn";
                default: return null;
            }
        }

        private void ResetDistanceAnnouncements()
        {
            announced500 = false;
            announced300 = false;
            announced100 = false;
            announcedTurn = false;

            lastDistance = float.MaxValue;
        }

        public void PlayCalculating()
        {
            audio.Play("calculating");
        }

        public void PlayReCalculating()
        {
            audio.Play("re_calculating");
        }

        public void PlayArrived()
        {
            audio.Play("arrived");
        }

        public void Reset()
        {
            lastTurn = -1;
            isContinueStraightAnnounced = false;
            ResetDistanceAnnouncements();
        }
    }
}