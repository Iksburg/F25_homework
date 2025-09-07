using UnityEngine;
public class HelloWorld : MonoBehaviour
{
    [SerializeField] private int value = 2025;
    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("Hello World!");
        Debug.Log($"value={value}");
    }
}