using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Destroyer : MonoBehaviour
{
    public GameController gameController;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.name == "LastCookie")
        {
            if (gameController == null)
            {
                gameController = FindObjectOfType<GameController>();
            }
            gameController.LastCookieHit = true;
            Invoke(nameof(CallFinishGame), 1f);
        }

        Destroy(collision.gameObject);
    }

    void CallFinishGame()
    {
        gameController.FinishGameCalculate();
    }
}
