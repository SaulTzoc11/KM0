using System;


public static class GameEvents
{
    // Resultado de decisiones del jugador
    public static event Action OnVisitorBoarded;
    public static event Action OnHumanBoarded;
    public static event Action OnCorrectReject;
    public static event Action OnWrongReject;

    // Control de turnos
    public static event Action OnTurnStart;
    public static event Action OnTurnEnd;
    public static event Action OnGameOver;

    // HUD
    public static event Action<float> OnAnxietyChanged;

    // Disparadores
    public static void TriggerVisitorBoarded()             => OnVisitorBoarded?.Invoke();
    public static void TriggerHumanBoarded()               => OnHumanBoarded?.Invoke();
    public static void TriggerCorrectReject()              => OnCorrectReject?.Invoke();
    public static void TriggerWrongReject()                => OnWrongReject?.Invoke();
    public static void TriggerTurnStart()                  => OnTurnStart?.Invoke();
    public static void TriggerTurnEnd()                    => OnTurnEnd?.Invoke();
    public static void TriggerGameOver()                   => OnGameOver?.Invoke();
    public static void TriggerAnxietyChanged(float value)  => OnAnxietyChanged?.Invoke(value);
}