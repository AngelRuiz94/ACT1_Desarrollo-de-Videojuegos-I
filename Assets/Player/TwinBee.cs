using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class TwinBee : MonoBehaviour
{
    //[Header("Movement and camera")]
    //[SerializeField] private float speed = 10f;

    [SerializeField] private int lives = 3;

    [Header("Camera and Animator")]
    [SerializeField] Camera camera;
    [SerializeField] Animator animator;

    [Header("Shot")]
    [SerializeField] GameObject shotPrefab;
    [SerializeField] Transform shotPosition;

    [Header("InputActions")]
    [SerializeField] InputActionReference move;
    [SerializeField] InputActionReference shot;
    [SerializeField] InputActionReference bomb;


    Vector2 rawMovement;
    bool mustShot = false;

    //private Vector2 minLimits;
    //private Vector2 maxLimits;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void OnEnable()
    {
        move.action.Enable();
        shot.action.Enable();
        bomb.action.Enable();

        move.action.started += OnMove;
        move.action.performed += OnMove;
        move.action.canceled += OnMove;

        shot.action.started += OnShot;
    }

    private void OnDisable()
    {
        move.action.Disable();
        shot.action.Disable();
        bomb.action.Disable();

        move.action.started -= OnMove;
        move.action.performed -= OnMove;
        move.action.canceled -= OnMove;

        shot.action.started -= OnShot;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (ScoreManager.scoreManager != null)
        {
            ScoreManager.scoreManager.UpdateLives(lives);
        }
    }

    private void Update()
    {
        if (mustShot)
        {
            mustShot = false;
            Instantiate(shotPrefab, shotPosition.position, Quaternion.identity);
        }

        animator.SetFloat("Move", rawMovement.x);

        //transform.position += (Vector3)(rawMovement * 10f) * Time.deltaTime;

        /*Vector3 newPosition = transform.position + (Vector3)(rawMovement * speed) * Time.deltaTime;

        Vector3 screenPosition = camera.WorldToViewportPoint(transform.position);
        screenPosition.x = Mathf.Clamp01(screenPosition.x);
        screenPosition.y = Mathf.Clamp01(screenPosition.y);

        transform.position = camera.ViewportToWorldPoint(screenPosition);*/
    }


    // Update is called once per frame
    void FixedUpdate()
    {
        transform.position += (Vector3)(rawMovement * 10f) * Time.deltaTime; 
        
        // Check camera limits
        Vector3 screenPosition = Camera.main.WorldToViewportPoint(transform.position);
        screenPosition.x = Mathf.Clamp01(screenPosition.x);
        screenPosition.y = Mathf.Clamp01(screenPosition.y);
        transform.position = Camera.main.ViewportToWorldPoint(screenPosition);
    }

    private void OnMove(InputAction.CallbackContext ctx)
    {
        rawMovement = ctx.ReadValue<Vector2>();
        //Debug.Log($"OnMove {ctx.action} - {ctx.phase}");
    }

    private void OnShot(InputAction.CallbackContext context)
    {
        mustShot = true;
    }

    public void TakeDamage()
    {
        lives -= 1;
        if (lives < 0)
        {
            lives = 0;
        }
        if (ScoreManager.scoreManager != null)
        {
            ScoreManager.scoreManager.UpdateLives(lives);
            if (lives <= 0)
            {
                ScoreManager.scoreManager.ShowGameOver();
                gameObject.SetActive(false);
            }
        }
    }
}
