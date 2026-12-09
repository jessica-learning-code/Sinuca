
using UnityEngine;
using System;

public class PocketDetector : MonoBehaviour
{
    // Avisa o GameManager quando uma bola entra na caçapa.
    public event Action<Ball> OnBallPocketed;

    private void OnTriggerEnter(Collider other)
    {
        // Procura a identificação da bola atingida.
        Ball bola = other.GetComponentInParent<Ball>();

        // Ignora objetos que não sejam bolas.
        if (bola == null)
            return;

        // Impede que uma bola já registrada seja detectada novamente.
        BallController controlador =
            bola.GetComponent<BallController>();

        if (controlador == null)
            return;

        if (!controlador.gameObject.activeInHierarchy)
            return;

        // Para a bola imediatamente.
        controlador.StopBall();

        // A bola branca precisa continuar visível e recuperável.
        if (bola.IsCueBall())
        {
            // O GameManager identificará a falta e reposicionará a bola.
            OnBallPocketed?.Invoke(bola);
            return;
        }

        // As demais bolas podem ser escondidas enquanto
        // o GameManager processa o resultado da tacada.
        Collider[] colisores =
            bola.GetComponentsInChildren<Collider>();

        foreach (Collider colisor in colisores)
        {
            colisor.enabled = false;
        }

        Renderer[] visuais =
            bola.GetComponentsInChildren<Renderer>();

        foreach (Renderer visual in visuais)
        {
            visual.enabled = false;
        }

        // Comunica ao GameManager que a bola foi encaçapada.
        OnBallPocketed?.Invoke(bola);
    }
}
