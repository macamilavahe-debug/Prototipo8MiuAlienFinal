using UnityEngine;

// HERENCIA: Hereda de IAEnemigo
public class EnemigoGrande : IAEnemigo
{
    public int danoExtraPesado = 1;

    // POLIMORFISMO: Sobrescribe el comportamiento aumentando el daño del golpe pesado
    protected override void IntentarDanarJugador(GameObject objetivo)
    {
        if (estaAturdido) return;

        if (objetivo.CompareTag("Player"))
        {
            SaludJugador salud = objetivo.GetComponent<SaludJugador>();
            if (salud != null)
            {
                Debug.Log(gameObject.name + " (Enemigo Grande) da golpe pesado.");
                salud.RecibirDano(danoAtaque + danoExtraPesado);
            }
        }
    }
}