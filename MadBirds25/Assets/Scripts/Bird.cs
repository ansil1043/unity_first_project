using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;


public class Bird : MonoBehaviour
{
    public SceneLoader SceneLoader;
    [SerializeField] Animator transitionAnim;
    [SerializeField] float launchPower = 320;
    [SerializeField] float maxDragDistance = 4;
    LineRenderer lineRender;
    Vector3 startingPosition;
    void Start()
    {
        lineRender = GetComponent<LineRenderer>();
        lineRender.SetPosition(0, transform.position + new Vector3(1, 0, 0));
        lineRender.enabled = false;
        startingPosition = transform.position;

    }

    void OnMouseUp()
    {
        Vector3 directionAndMagnitude = startingPosition - transform.position;
        GetComponent<Rigidbody2D>().AddForce(directionAndMagnitude * launchPower);
        GetComponent<Rigidbody2D>().gravityScale = 1;
        lineRender.enabled = false;
    }
    void OnMouseDrag()
    {
        Debug.Log("Dragging the bird");
        Vector3 destination = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        destination.z = 0;
        if (Vector2.Distance(destination, startingPosition) > maxDragDistance)
        {
            destination = Vector3.MoveTowards(startingPosition, destination, maxDragDistance);
        }
        transform.position = destination;
        lineRender.SetPosition(1, transform.position);
        lineRender.enabled = true;
    }
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
            GetComponent<Rigidbody2D>().gravityScale = 1;
        // if (FindAnyObjectByType<Enemy>(FindObjectsInactive.Exclude) == null)
        // {
        //     SceneLoader.LoadNextLevel();
        // }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Invoke("ReloadLevel", 5);
    }
    void ReloadLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }


}
