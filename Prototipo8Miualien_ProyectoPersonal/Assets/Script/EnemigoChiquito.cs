using UnityEngine;

// HERENCIA: Hereda de IAEnemigo
public class EnemigoChiquito : IAEnemigo
{
    public float multiplicadorVelocidad = 1.3f;

    protected override void Start()
    {
        base.Start();
        if (agente != null)
        {
            agente.speed *= multiplicadorVelocidad;
        }
    }

    // POLIMORFISMO: Sobrescribe el comportamiento al intentar dañar al jugador
    protected override void IntentarDanarJugador(GameObject objetivo)
    {
        if (estaAturdido) return;
        Debug.Log(gameObject.name + " (Enemigo Chiquito) ataca rápido.");
        base.IntentarDanarJugador(objetivo);
    }
}