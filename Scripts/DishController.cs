using UnityEngine;
using UnityEngine.SceneManagement;

public class DishController : MonoBehaviour
{
    public GameObject[] goals;
    public int[] goalSize;
    public GameObject dishSpawn;
    public GameObject[] dishPrefabs;
    public LayerMask dishes;
    private int dishesLeft = 10;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnDish();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if(dishesLeft <=0){
           SceneManager.LoadScene("Apartment");
        }

        for(int i = 0; i<goals.Length; i++){
            foreach (Collider2D dish in Physics2D.OverlapCircleAll(goals[i].transform.position, goalSize[i], dishes)){
                if(dish.GetComponent<DishMovement>().DishType == i){
                    Destroy(dish.gameObject);
                    dishesLeft --;
                    spawnDish();
                }
            }
        }
    }

    void spawnDish(){
        int select = Random.Range(0,3);
        Instantiate(dishPrefabs[select], dishSpawn.transform.position, Quaternion.identity);
    }

    private void OnDrawGizmos()
    {
        for(int i = 0; i<goals.Length; i++){
            Gizmos.DrawWireSphere(goals[i].transform.position, goalSize[i]);
        }
    }
}
