using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private float upForce;

    private Rigidbody2D playerRb;
    private bool isDead = false; // Si el jugador pierde o no  
    private Animator playerAnimator;


    void Start()
    {
        playerRb = GetComponent<Rigidbody2D>();    
        playerAnimator = GetComponent<Animator>();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && !isDead){ // Click izquierdo el 0

            Flap();

        }
    }

    private void Flap()
    {
        playerRb.velocity = Vector2.zero; // Para que al clickar siempre salte a la misma altura 
        playerRb.AddForce(Vector2.up * upForce);

        if (!playerAnimator.GetCurrentAnimatorStateInfo(0).IsName("Flap"))
        {
            playerAnimator.SetTrigger("Flap");
        }
    }

    private void OnCollisionEnter2D()
    {
        isDead = true;
        playerAnimator.SetTrigger("Die");
        GameManager.Instance.GameOver();
    }
}
