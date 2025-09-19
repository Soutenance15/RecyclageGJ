using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private Rigidbody2D rb;
    private PlayerActions inputActions;
    public Animator animator;

    private Vector2 moveInput;

    [SerializeField]
    private float speed = 50;

    [SerializeField]
    private float acceleration = 20;

    // Appeler en premier avant meme le Start()
    void Awake()
    {
        // Recupere la réference au rigidbody et désactive la gravité
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0;

        animator = GetComponent<Animator>();

        // Crée un nouveau Player actions, pour pourvoir récuperer les inputs du joueurs
        inputActions = new PlayerActions();
        inputActions.Enable();

        LinkActions();
    }

    void LinkActions()
    {
        // Lie les actions du player input au fonctions correspondantes
        inputActions.PlayerInput.Move.started += OnMove; //started correspond a quand le joueur apuis sur le bouton
        inputActions.PlayerInput.Move.performed += OnMove; //performed correspond a quand la valeur change (surtout utile avec les input de joystick)
        inputActions.PlayerInput.Move.canceled += OnMove; //canceled correspond a quand le joueur relache le bouton
    }

    // Fixed update est appelé a chaque update du moteur physique. Il est preférable de modifier a ce moment les positions des objects physiques
    void FixedUpdate()
    {
        // Calcule de la nouvelle vélocité en fonction de input du joueur
        Vector2 newVelocity = Vector2.Lerp(
            rb.linearVelocity,
            moveInput * speed,
            Time.fixedDeltaTime * acceleration
        );
        rb.linearVelocity = newVelocity;

        // Vérifie si la flèche bas est pressée
        bool downPressed = moveInput.y < -0.1f;
        animator.SetBool("isWalkingDown", downPressed);

        bool upPressed = moveInput.y > 0.1f;
        animator.SetBool("isWalkingUp", upPressed);

        bool leftPressed = moveInput.x < -0.1f;
        animator.SetBool("isWalkingLeft", leftPressed);

        bool rightPressed = moveInput.x > 0.1f;
        animator.SetBool("isWalkingRight", rightPressed);

    }

    void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }
}
