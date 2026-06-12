using System;
using UnityEngine;


public class Passengergenerator : MonoBehaviour
{
    [Header("Pools de pasajeros")]
    [SerializeField] private Passengerdata[] humanPool;
    [SerializeField] private Passengerdata[] visitorPool;

    [Header("Probabilidad de que aparezca un visitante (0 a 1)")]
    [Range(0f, 1f)]
    [SerializeField] private float visitorChance = 0.4f;

    // Pasajero activo en este momento, accesible desde otros scripts
    public static Passengerdata Current { get; private set; }

    // Evento al que otros scripts se suscriben
    public static event Action<Passengerdata> OnPassengerGenerated;

    // Se llama automáticamente al iniciar la escena
    private void Start()
    {
        GenerateNextPassenger();
    }

    // Genera el siguiente pasajero y notifica al sistema
    public void GenerateNextPassenger()
    {
        bool spawnVisitor = UnityEngine.Random.value < visitorChance;
        Passengerdata[] pool = spawnVisitor ? visitorPool : humanPool;

        if (pool == null || pool.Length == 0)
        {
            Debug.LogWarning("[PassengerGenerator] El pool de " +
                (spawnVisitor ? "visitantes" : "humanos") + " está vacío.");
            return;
        }

        Current = pool[UnityEngine.Random.Range(0, pool.Length)];

        Debug.Log("[PassengerGenerator] Pasajero: " + Current.passengerName +
                  " | Tipo: " + Current.passengerType);

        OnPassengerGenerated?.Invoke(Current);
    }
}