using Firebase;
using Firebase.Analytics;
using Firebase.Extensions;
using UnityEngine;
using System;

namespace BlockPuzzle.Analytics
{
    public class GameAnalytics : MonoBehaviour
    {
        private bool _ready;

        private void Start()
        {
            if (Application.isEditor)
                return;

            FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
            {
                _ready = task.IsCompletedSuccessfully && task.Result == DependencyStatus.Available;

                if (!_ready)
                    Debug.LogWarning("Firebase not available: " + task.Result);
            });
        }

        public void LogGameStart()
        {
            Log("game_start");
        }

        public void LogGameOver(int score, int highScore)
        {
            Log("game_over",
                new Parameter("score", score),
                new Parameter("high_score", highScore));
        }

        public void LogLinesCleared(int lines, int combo)
        {
            Log("lines_cleared",
                new Parameter("lines", lines),
                new Parameter("combo", combo));
        }

        public void LogPowerUp(string name, int price)
        {
            Log(FirebaseAnalytics.EventSpendVirtualCurrency,
                new Parameter(FirebaseAnalytics.ParameterItemName, name),
                new Parameter(FirebaseAnalytics.ParameterValue, price),
                new Parameter(FirebaseAnalytics.ParameterVirtualCurrencyName, "coins"));
        }

        public void LogAdContinue()
        {
            Log("ad_continue");
        }

        public void LogLanguageChange(string language)
        {
            Log("language_change", new Parameter("language", language));
        }

        private void Log(string eventName, params Parameter[] parameters)
        {
            if (!_ready)
                return;

            try
            {
                FirebaseAnalytics.LogEvent(eventName, parameters);
            }
            catch (Exception e)
            {
                _ready = false;
                Debug.LogWarning("Analytics turned off: " + e.Message);
            }
        }
    }
}