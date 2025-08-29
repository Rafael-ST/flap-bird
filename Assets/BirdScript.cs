using UnityEngine;

public class BirdScript : MonoBehaviour
{
    public float speed = 5f;
    private Vector3 targetPosition;
    private bool isMoving = false;
    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        // ====== PC (mouse) ======
        if (Input.GetMouseButtonDown(0))
        {
            SetTarget(Camera.main.ScreenToWorldPoint(Input.mousePosition));
        }

        // ====== Mobile (toque) ======
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0); // pega o primeiro toque
            if (touch.phase == TouchPhase.Began) // só quando tocar na tela
            {
                SetTarget(Camera.main.ScreenToWorldPoint(touch.position));
            }
        }

        // ====== Movimento ======
        if (isMoving)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);

            if (Vector3.Distance(transform.position, targetPosition) < 0.1f)
            {
                isMoving = false;
            }
        }
    }

    void SetTarget(Vector3 position)
    {
        position.z = 0f; // trava no plano 2D
        targetPosition = position;
        isMoving = true;
    }
}

    

